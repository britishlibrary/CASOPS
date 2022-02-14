using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BL.ADS.CASOPS.WinSvc
{
	public class DbJob
	{
		
		private readonly CASContext _dbContext;
		
		private readonly IConfigurationSection _configuration;
		public DbJob(IConfigurationSection configuration,  CASContext dbContext)
		{
			_dbContext = dbContext;
			_configuration = configuration;
		}

		public async Task<int> AddRecord(string status)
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

		public async Task UpdateRecord(int Id)
		{
			var mlTotal = _dbContext.MasterLists.Where(x => x.Status == "l").Select(x => x.Shelfmark).ToList();

			var neTotal = _dbContext.NewEtocFiles.Select(x => x.Shelfmark).ToList();

			var deletedTitles = neTotal.Except(mlTotal).Count();

			var newTitles = _dbContext.NewEtocFiles.Where(x => x.Status == "N").Count();

			var totalTitles = _dbContext.NewEtocFiles.Count();

			var record = _dbContext.ImportFiles.Where(x => x.Id == Id)
																				 .Single();

			record.NumberOfDeletedTitles = deletedTitles.ToString();
			record.NumberOfNewTitles = newTitles.ToString();
			record.TotalNumberOfTitles = totalTitles.ToString();
			record.Status = "Loaded";

			_dbContext.ImportFiles.Update(record);

			await _dbContext.SaveChangesAsync();

		}

		public async Task LoadEtocFileTable(List<string> lines)
		{
			//need to delete from NewEtocFileTable first	
			_dbContext.Database.ExecuteSqlRaw("Delete From NewEtocFile", "");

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

		public async Task ClearEtocFileTable()
		{

				_dbContext.Database.ExecuteSqlRaw("Delete From NewEtocFile", "");

				await _dbContext.SaveChangesAsync();
			}
	}
}

