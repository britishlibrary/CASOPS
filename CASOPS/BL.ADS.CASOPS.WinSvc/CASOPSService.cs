using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.ADS.CASOPS.WinSvc
{
	public class CASOPSService
	{
		//private readonly IConfigurationSection _configuration;

		
		public void Start()
		{
			//Log the start of service
			ProcessJob pJob = new ProcessJob();
			pJob.StartFileSystemWatcher();
			
		}
		public void Stop()
		{ }
	}
}
