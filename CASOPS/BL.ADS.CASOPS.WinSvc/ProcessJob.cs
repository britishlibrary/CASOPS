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
using LINQtoCSV;
//test comment by Peter 7

namespace BL.ADS.CASOPS.WinSvc
{
	public class ProcessJob
	{
		private readonly ILogger<ProcessJob> _logger;
		private readonly CASContext _dbContext;
		private readonly EmailSender _emailSender;
		private readonly IConfigurationSection _configuration;
		private FileSystemWatcher _watcher;
		private IEnumerable<string> _deletedTitles;
		public  string errMsg;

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
				while (!IsFileReady(path)) { }

				string destination;

				var results = File.ReadAllLines(path).ToList();
		
				if (ValidateEtocFileByRow(results))
				{
					var rId = await AddRecord("Processing...","");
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
					await UpdateImportfile(rId);
					_emailSender.SendEmailMessage("CASOPS Service","Master list table has been updated");
					Log.Information("CASOPS Service:Master list table has been updated");
				}
				else
				{
					await AddRecord("Failed",errMsg);
					destination = _configuration.GetValue<string>("ErrorFolder");
					Log.Information("File validation failure");
					Console.WriteLine("File validation failure");
				}

				MoveEtocFile(path, destination);
				
				Console.WriteLine("File processing completed");
				Log.Information("File processing completed");
			}
			catch(Exception ex)
			{
				Log.Error(ex, ex.InnerException.Message);
				_emailSender.SendErrorEmail(ex.InnerException.Message);
			}


		}


		public string GetTimestamp(DateTime value)
		{
			return value.ToString("yyyyMMddHHmmssffff");
		}
	
		bool ValidateEtocFileByRow(List<string> lines)
		{
			
			var rowCount = lines.Count;

			var MinNumOfRows = _configuration.GetValue<int>("MinNumOfRows");

			var rgx = new Regex(@"^\d{10}$");

			var numOfCols = lines[0].Split(',').Count();

			var result = true;

			var lineCount = 1;

			if (rowCount < MinNumOfRows)
			{
				Console.WriteLine("Etoc file has less than {0} rows", MinNumOfRows);
				Log.Error("Etoc file has less than {0} rows", MinNumOfRows);
				errMsg = "Etoc file has  less than " + MinNumOfRows.ToString() + " rows";
				result = false;
			}
			else
			{
					foreach (string line in lines)
					{
						if (numOfCols != line.Split(',').Count())
						{
							Console.WriteLine("Incorrect number of commas on line {0}", lineCount);
							Log.Error("Incorrect number of commas on line {0}", lineCount);
							errMsg = "Incorrect number of commas on line " + lineCount.ToString();
							result = false;

							break;
						}

						if (!rgx.IsMatch(line.Split(',')[0]))
						{
							Console.WriteLine("Incorrect shelfmark format at line {0}", lineCount);
							Log.Error("Incorrect shelfmark format at line {0}", lineCount);
							errMsg = "Incorrect shelfmark format at line "+ lineCount.ToString();
							result = false;

							break;
						}

						lineCount++;
					}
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

		private  async Task<int> AddRecord(string status,string msg)
		{
			var dt = DateTime.Now;

			var newRecord = new ImportFile()
			{
				Status = status,
				ImportDate = dt,
				ErrorMsg = msg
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

			_deletedTitles = mlTotal.Except(neTotal);

			var deletedTitles = _deletedTitles.Count(); 

			var newTitles = _dbContext.NewEtocFiles.Where(x=>x.Status=="N").Count();

			var totalTitles = _dbContext.NewEtocFiles.Count();

			var record = _dbContext.ImportFiles.Where(x => x.Id == Id)
																				 .Single();

			record.NumberOfDeletedTitles = deletedTitles.ToString(); 
			record.NumberOfNewTitles = newTitles.ToString();
			record.TotalNumberOfTitles = totalTitles.ToString();
			record.Status = "Still Processing...";

			_dbContext.ImportFiles.Update(record);

			await _dbContext.SaveChangesAsync();

		}
		private async Task UpdateImportfile(int Id)
		{
			var record = _dbContext.ImportFiles.Where(x => x.Id == Id)
																			 .Single();
						
			record.Status = "Loaded";

			_dbContext.ImportFiles.Update(record);

			await _dbContext.SaveChangesAsync();

			Log.Information("Updated ImportFile table");

		}

		private async Task GenerateDeletedRecords(IEnumerable<string> Ids)
		{
			CsvContext cc = new CsvContext();

			CsvFileDescription outputFileDescription = new CsvFileDescription
			{
				SeparatorChar = '\t', // tab delimited
				FirstLineHasColumnNames = false, // no column names in first record
			};
			List<string> results = new();
			foreach (var Id in Ids)
			{
				var deletedrecord = _dbContext.MasterLists.Where(x => x.Shelfmark == Id).ToList().Select(x => new
				{
					x.Shelfmark,
					x.Issn,
					x.Title
				});

				//results.Add(deletedrecord);
			}
			//using (var file = System.IO.File.CreateText(@"C:\AOemp\Test.txt"))
			//{
			//	foreach (var result in deletedrecord)
			//	{
			//		file.WriteLine(string.Join("", (result.Shelfmark + "," + result.Issn + "," +
			//			  result.Title )));
			//	}
			//}

			//cc.Write(results, @"C:\AOemp\Test.txt", outputFileDescription);
			await _dbContext.SaveChangesAsync();

		}

			private async Task LoadEtocFileTable(List<string> lines)
			{
			//need to delete from NewEtocFileTable first		
			_dbContext.Database.ExecuteSqlRaw("Delete From New_Etoc_File", "");

			await _dbContext.SaveChangesAsync();

			//need to reseed NewEtocFileTable	
			//_dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT('New_Etoc_File', RESEED, 0)");

			//await _dbContext.SaveChangesAsync();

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
					string _issn = line.Split(',')[1];
					//this comment is a check
					if (Regex.Match(_issn, @"\d+").Success)
					{
						_issn = _issn.Insert(4, "-");
					}
					else 
					{ 
						_issn = _configuration.GetValue<string>("MissingIssn");
					}
					var newRecord = new NewEtocFile()
					{
						Shelfmark = line.Split(',')[0].Insert(4, "."),
						Issn = _issn,
						Title = line.Split(',')[2],
						Status = status,
						Copy = line.Split(',')[4],
						Copies = line.Split(',')[3],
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
			try 
			{
				int _copies;
				
				var uResults = _dbContext.NewEtocFiles
					.Where(x => x.Status == "U")
					.ToList()
					.GroupBy(x => x.Shelfmark)
					.Select(g => g.First())
					.ToList();

				//uResults.Reverse();

				foreach (var uResult in uResults)
				{
					var mResult = _dbContext.MasterLists.Where(x => x.Shelfmark == uResult.Shelfmark).Single();
					//var Ddc = mResult.Ddc;
					//var Sc = mResult.Sc;
					//var Pub = mResult.Sc;
					Log.Information("Before Updated SH : {0}:{1}:{2}:{3}", mResult.Shelfmark, mResult.Ddc, mResult.Sc, mResult.Publisher);
					mResult.Shelfmark = uResult.Shelfmark;
					mResult.Issn = uResult.Issn;
					mResult.Title = uResult.Title;
					mResult.Status = "l";
					mResult.Copy = uResult.Copy;
					var isParsable = int.TryParse(uResult.Copies, out _copies);
					mResult.Copies = isParsable ? (byte?)Convert.ToInt16(uResult.Copies) : null;
					mResult.Freq = uResult.Freq;
					mResult.Cty = uResult.Cty;
					mResult.Rr = uResult.Rr;
					mResult.Cs = uResult.Cs;
					//mResult.Ddc= Ddc;
					//mResult.Sc= Sc ;
					//mResult.Publisher = Pub;
					//_dbContext.MasterLists.Update(mResult);
				}

				await _dbContext.SaveChangesAsync();


				var nResults = _dbContext.NewEtocFiles
					.Where(x => x.Status == "N")
					.ToList()
					.GroupBy(x => x.Shelfmark)
					.Select(g => g.First())
					.ToList();

				foreach (var nResult in nResults)
				{
					var isParsable = int.TryParse(nResult.Copies, out _copies);
					int ncopies = isParsable ? _copies : 0;
					var ml = new MasterList
					{
						Shelfmark = nResult.Shelfmark,
						Issn = nResult.Issn,
						Title = nResult.Title,
						Status = "l",
						Copy = nResult.Copy,
						Added = DateTime.Now,
						Copies = (byte?)ncopies,
						Freq = nResult.Freq,
						Cty = nResult.Cty,
						Rr = nResult.Rr,
						Cs = nResult.Cs
					};

					_dbContext.MasterLists.Add(ml);
					Log.Information("New SH : {0}", nResult.Shelfmark);
				}

				await _dbContext.SaveChangesAsync();

				foreach (var dt in _deletedTitles)
				{
					var dResult = _dbContext.MasterLists.Where(x => x.Shelfmark == dt).Single();
					dResult.Status = "d";
					dResult.Removed = DateTime.Now;
					_dbContext.MasterLists.Update(dResult);
				}
				await _dbContext.SaveChangesAsync();

				Console.WriteLine("MasterList table Updated");

				Log.Information("MasterList table Updated");
			}
			catch(Exception e)
			{
				Console.WriteLine(" error - {0)", e.Message);
				Log.Error(" error - {0)", e.Message);
			}
		
			
		}
	}
}
