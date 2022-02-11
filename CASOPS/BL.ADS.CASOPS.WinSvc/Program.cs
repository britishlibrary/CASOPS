using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using Serilog;
using Topshelf;
using BL.ADS.CASOPS.WinSvc.Services;
using BL.ADS.CASOPS.Data2;


namespace BL.ADS.CASOPS.WinSvc
{
	class Program
	{
		private static IServiceProvider _serviceProvider;

		static void Main(string[] args)
		{
			_serviceProvider = ConfigureServices(new ServiceCollection());

			try 
			{
				HostFactory.Run(hostConfig =>
				{
					hostConfig.Service<CASOPSService>(serviceConfig =>
					{
						var configuration = _serviceProvider.GetRequiredService<IConfiguration>();
						var emailSender = _serviceProvider.GetRequiredService<EmailSender>();
						var dbContext = _serviceProvider.GetRequiredService<CASContext>();
						
						serviceConfig.ConstructUsing(() => new CASOPSService(configuration, emailSender, dbContext));
						serviceConfig.WhenStarted(s => s.Start());
						serviceConfig.WhenStopped(s => s.Stop());
					});
					//Setup Account that window service use to run.  
					hostConfig.RunAsLocalSystem();
					hostConfig.SetServiceName("CASOPSService");
					hostConfig.SetDisplayName("CASOPSService");
					hostConfig.SetDescription("Windows service which imports and processes the CASOPS etoc file");
				});
			}
			catch (Exception ex)
			{
				var emailSender = _serviceProvider.GetRequiredService<EmailSender>();

				emailSender.SendErrorEmail(ex.Message);

				Console.WriteLine("Error {0}",ex.Message);
				
			}
			
		}

		private static IServiceProvider ConfigureServices(IServiceCollection services)
		{
			var config = new ConfigurationBuilder()
					.SetBasePath(Directory.GetCurrentDirectory())
					.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
					.Build();

			Log.Logger = new LoggerConfiguration()
								.ReadFrom.Configuration(config)
								.CreateLogger();

			services.AddLogging(configure => configure.AddSerilog());
			services.AddSingleton<IConfiguration>(config);
			services.AddSingleton<CASOPSService>();
			services.AddSingleton<EmailSender>();
			services.AddSingleton<ProcessJob>();
			services.AddDbContext<CASContext>(opt =>
			  opt.UseSqlServer(config.GetConnectionString("CASOPSConnection")));
			//services.AddDbContext<CASContext>(opt =>
			//opt.UseSqlServer("Data source = LTWX205779\\SQLEXPRESS; Initial Catalog=CAS"));

			var serviceProvider = services.BuildServiceProvider();
			return serviceProvider;
		
		}

	}
}
