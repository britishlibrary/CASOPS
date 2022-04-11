using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using BL.ADS.CASOPS.WinSvc.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
//test comment by Peter 5

namespace BL.ADS.CASOPS.WinSvc
{
	public class ProcessJob
	{
		private readonly ILogger<ProcessJob> _logger;
		private readonly CASContext _dbContext;
		private readonly EmailSender _emailSender;
		private readonly IConfigurationSection _configuration;
		private FileSystemWatcher _watcher;

		public ProcessJob(IConfigurationSection configuration, EmailSender emailSender, ILogger<ProcessJob> logger, CASContext dbContext)
		{
			_logger = logger;
			_dbContext = dbContext;
			_emailSender = emailSender;
			_configuration = configuration;
		}

		public void StartFileSystemWatcher()
		{
			Log.Information("FileSystemWatcher started");
			var watchFolder = _configuration.GetValue<string>("WatchFolder");
			_watcher = new FileSystemWatcher(watchFolder);

			_watcher.NotifyFilter = NotifyFilters.Attributes
								 | NotifyFilters.CreationTime
								 | NotifyFilters.DirectoryName
								 | NotifyFilters.FileName
								 | NotifyFilters.LastAccess
								 | NotifyFilters.LastWrite
								 | NotifyFilters.Security
								 | NotifyFilters.Size;

			_watcher.Created += OnCreated;
			_watcher.Filter = _configuration.GetValue<string>("FileName");
			_watcher.IncludeSubdirectories = false;
			_watcher.EnableRaisingEvents = true;
			Console.WriteLine("Press enter to exit.");
			Console.ReadLine();
		}

		public async void OnCreated(object sender, FileSystemEventArgs e)
		{
			try
			{
				Log.Information("Starting Processing File");
				string path = $"{e.FullPath}";

				//This will lock the execution until the file is ready
				//TODO: Add some logic to make it async and cancelable
				while (!IsFileReady(path)) { }

				string destination;

				var results = File.ReadAllLines(path).ToList();
		
				if (ValidateEtocFileByRow(results))
				{
					var rId = await AddRecord("Processing...");
					Log.Information("Loading Etoc....");
					Console.WriteLine("Loading Etoc....");
					await LoadEtocFileTable(results);
					Log.Information("Updating ImportFile table");
					Console.WriteLine("Updating ImportFile table");
					await UpdateRecord(rId);
					destination = _configuration.GetValue<string>("ArchiveFolder");
					Log.Information("Updating MasterList table");
					Console.WriteLine("Updating MasterList table");
					await UPdateMasterListTable();
					Log.Information("Updated MasterList table");
					Console.WriteLine("Updated MasterList table");
					//_emailSender.SendEmailMessage("CASOPS Service","Master list table has been updated");
					Log.Information("CASOPS Service:Email:Master list table has been updated");
				}
				else
				{
					await AddRecord("Failed");
					destination = _configuration.GetValue<string>("ErrorFolder");
					Log.Information("File validation failure");
					Console.WriteLine("File validation failure");
				}

				MoveEtocFile(path, destination);

				if (e.ChangeType != WatcherChangeTypes.Changed)
				{
					return;
				}
				
			}
			catch(Exception ex)
			{
				Log.Error(ex, ex.InnerException.Message);
				//_emailSender.SendErrorEmail(ex.InnerException.Message);
			}
			Console.WriteLine("File processing completed");
			Log.Information("File processing completed");

		}


		public string GetTimestamp(DateTime value)
		{
			return value.ToString("yyyyMMddHHmmssffff");
		}
	
		bool ValidateEtocFileByRow(List<string> lines)
		{
			var rgx = new Regex(@"^\d{10}$");

			var numOfCols = lines[0].Split(',').Count();

			var result = true;

			var lineCount = 1;

			foreach (string line in lines)
			{
				if (numOfCols != line.Split(',').Count())
				{
					Console.WriteLine("Missing comma(s) at line {0}", lineCount);
					Log.Error("Missing comma(s) at line {0}", lineCount);
					result = false;

					break;
				}

				if (!rgx.IsMatch(line.Split(',')[0]))
				{
					Console.WriteLine("incorrect shelfmark format at line {0}", lineCount);
					Log.Error("incorrect shelfmark format at line {0}", lineCount);
					result = false;

					break;
				}

				lineCount++;
			}

			return result;
		}
		public bool IsFileReady(string filename)
		{
			// If the file can be opened for exclusive access it means that the file
			// is no longer locked by another process.
			try
			{
				using (FileStream inputStream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.None))
					return inputStream.Length > 0;
			}
			catch (Exception)
			{
				return false;
			}
		}
		public void MoveEtocFile(string filePath, string dest)
		{
			
			var fileNameSplit = filePath.Split('\\');

			var fileName = fileNameSplit[fileNameSplit.Length - 1];

			string timeStamp = GetTimestamp(DateTime.Now);

			File.Move(filePath, dest + "\\" + timeStamp + fileName);

		}

		private  async Task<int> AddRecord(string status)
		{
			var dt = DateTime.Now;

			var newRecord = new ImportFile()
			{
				Status = status,
				ImportDate = dt
			};

			 _dbContext.ImportFiles.Add(newRecord);

			await _dbContext.SaveChangesAsync();

			var recordId = _dbContext.ImportFiles.Where(x => x.ImportDate == dt)
																					 .Select(x => x.Id)
																					 .Single();

			return recordId;
		}

		private async Task UpdateRecord(int Id)
		{
			var mlTotal = _dbContext.MasterLists.Where(x => x.Status == "l").Select(x => x.Shelfmark).ToList();

			var neTotal = _dbContext.NewEtocFiles.Select(x => x.Shelfmark).ToList();

			var deletedTitles = neTotal.Except(mlTotal).Count();

			var newTitles = _dbContext.NewEtocFiles.Where(x=>x.Status=="N").Count();

			var totalTitles = _dbContext.NewEtocFiles.Count();

			var record = _dbContext.ImportFiles.Where(x => x.Id == Id)
																				 .Single();

			record.NumberOfDeletedTitles = deletedTitles.ToString(); 
			record.NumberOfNewTitles = newTitles.ToString();
			record.TotalNumberOfTitles = totalTitles.ToString();
			record.Status = "Loaded";

			_dbContext.ImportFiles.Update(record);

			await _dbContext.SaveChangesAsync();

			Log.Information("Updated ImportFile table");

		}

		private async Task LoadEtocFileTable(List<string> lines)
		{
			//need to delete from NewEtocFileTable first		
			_dbContext.Database.ExecuteSqlRaw("Delete From New_Etoc_File", "");

			await _dbContext.SaveChangesAsync();

			//need to reseed NewEtocFileTable	
			//_dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT('New_Etoc_File', RESEED, 0)");

			await _dbContext.SaveChangesAsync();

			var status = "";

			foreach (var line in lines)
			{
				string shelfmark = line.Split(',')[0].Insert(4, ".");

				if (!string.IsNullOrEmpty(shelfmark))
				{
					if (_dbContext.MasterLists.Where(s => s.Shelfmark == shelfmark).Any())
					{
						status = "U";
					}
					else
					{
						status = "N";
					}
					var newRecord = new NewEtocFile()
					{
						Shelfmark = line.Split(',')[0].Insert(4, "."),
						Issn = line.Split(',')[1].Insert(4, "-"),
						Title = line.Split(',')[2],
						Status = status,
						Copy = line.Split(',')[4],
						Copies = line.Split(',')[5],
						Freq = line.Split(',')[6],
						Cty = line.Split(',')[7],
						Rr = line.Split(',')[8],
						Cs = line.Split(',')[9],
					};
					_dbContext.NewEtocFiles.Add(newRecord);
				}
			}
			await _dbContext.SaveChangesAsync();
		}

		private async Task UPdateMasterListTable()
		{
			//var idList = new string[] { "0006.300000", "5070.675000", "5069.099100" };
			//var uResults = _dbContext.NewEtocFiles.Where(f => idList.Contains(f.Shelfmark)).ToList();
			var uResults = _dbContext.NewEtocFiles.Where(x => x.Status == "U").ToList();

			foreach (var uResult in uResults)
			{
				var mResult = _dbContext.MasterLists.Where(x => x.Shelfmark == uResult.Shelfmark).Single();
				mResult.Title = uResult.Title;
				mResult.Status = "l";
				mResult.Copy = uResult.Copy;
				//mResult.Copies = uResult.Copies;
				mResult.Freq = uResult.Freq;
				mResult.Cty = uResult.Cty;
				mResult.Rr = uResult.Rr;
				mResult.Cs = uResult.Cs;

				_dbContext.MasterLists.Update(mResult);
			}
			await _dbContext.SaveChangesAsync();


			var nResults = _dbContext.NewEtocFiles.Where(x => x.Status == "N").ToList();
			
			foreach (var nResult in nResults)
			{
				var ml = new MasterList
				{
					Shelfmark = nResult.Shelfmark,
					Issn = nResult.Issn,
					Title = nResult.Title,
					Status = "l",
					Copy = nResult.Copy,
					Added = DateTime.Now,
					//ml.Copies = (byte)nResult.Copies;
					Freq = nResult.Freq,
					Cty = nResult.Cty,
					Rr = nResult.Rr,
					Cs = nResult.Cs
				};

				_dbContext.MasterLists.Add(ml);
			}
			
			await _dbContext.SaveChangesAsync();

			Log.Information("Updated MasterList table");
		}
	}
}
