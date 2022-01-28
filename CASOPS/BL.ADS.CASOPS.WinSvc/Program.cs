using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using Topshelf;

namespace BL.ADS.CASOPS.WinSvc
{
	class Program
	{
		private static IServiceProvider _serviceProvider;

		static void Main(string[] args)
		{
			//_serviceProvider = ConfigureServices(new ServiceCollection());

			try 
			{
				HostFactory.Run(hostConfig =>
				{
					hostConfig.Service<CASOPSService>(serviceConfig =>
					{
						serviceConfig.ConstructUsing(() => new CASOPSService());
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
				Console.WriteLine("Error {0}",ex.Message);
				
			}
			
		}
		
	}
}
