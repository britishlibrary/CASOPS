using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.WinSvc.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.ADS.CASOPS.WinSvc
{
	public class CASOPSService
	{
		private readonly IConfigurationSection _configuration;
		private readonly EmailSender _emailSender;
		private readonly ILogger<ProcessJob> _logger;
		private readonly CASContext _dbContext;

		public CASOPSService(IConfiguration configuration, EmailSender emailSender,CASContext dbContext)
		{
			_configuration = configuration.GetSection("CASOPSService");
			_emailSender = emailSender;
			_dbContext = dbContext;
			
		}

		public void Start()
		{
			Log.Information("CASOPS Service: Starting Service");

			ProcessJob pJob = new ProcessJob(_configuration,_emailSender,_logger,_dbContext);

			pJob.StartFileSystemWatcher();
			
		}
		public void Stop()
		{
			Log.Information("CASOPS Service: Stopping Service");
		}
	}
}
