using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace BL.ADS.CASOPS.WinSvc
{
	class ProcessJob
	{
		

		public void StartFileSystemWatcher()
		{
			using var watcher = new FileSystemWatcher(@"C:\\CASOPS");

			watcher.NotifyFilter = NotifyFilters.Attributes
								 | NotifyFilters.CreationTime
								 | NotifyFilters.DirectoryName
								 | NotifyFilters.FileName
								 | NotifyFilters.LastAccess
								 | NotifyFilters.LastWrite
								 | NotifyFilters.Security
								 | NotifyFilters.Size;

			watcher.Created += OnCreated;
			watcher.Filter = "Etoc.txt";
			watcher.IncludeSubdirectories = false;
			watcher.EnableRaisingEvents = true;

			Console.WriteLine("Press enter to exit.");
			Console.ReadLine();
		}

		public void OnCreated(object sender, FileSystemEventArgs e)
		{
			string path = $"{e.FullPath}";

			var results = File.ReadAllLines(path).ToList();

			if(Validation(results))
			{
				//update importfile table
				MoveFile(path, "C:\\CASOPSArchive");
			}
			else
			{
				//update importfile table
				MoveFile(path, "C:\\CASOPSArchive\\ErrorFiles");
				return;
			}
			Console.WriteLine(path);
		}

		public string GetTimestamp(DateTime value)
		{
			return value.ToString("yyyyMMddHHmmssffff");
		}
	

		bool Validation(List<string> lines)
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
					
					result = false;

					break;
				}

				if (!rgx.IsMatch(line.Split(',')[0]))
				{
					Console.WriteLine("incorrect shelfmark format at line {0}", lineCount);

					result = false;

					break;
				}

				lineCount++;
			}

			return result;
		}

		public void MoveFile(string filePath, string dest)
		{
			
			var fileNameSplit = filePath.Split('\\');

			var fileName = fileNameSplit[fileNameSplit.Length - 1];

			string timeStamp = GetTimestamp(DateTime.Now);

			File.Move(filePath, dest + "\\" + timeStamp + fileName);

		}
	}
}
