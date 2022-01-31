using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace BL.ADS.CASOPS.WinSvc.Services
{
	public class EmailSender
	{
    private readonly bool _emailNotification;
    private readonly string _host;
    private readonly int _port;
    private readonly string _emailTo;
    private readonly string _emailFrom;

    public EmailSender(IConfiguration configuration)
    {
      var cmonConfiguration = configuration.GetSection("CASOPSService");

      _emailNotification = cmonConfiguration.GetValue<bool>("EmailNotification");
      _host = cmonConfiguration.GetValue<string>("EmailHost");
      _port = cmonConfiguration.GetValue<int>("EmailPort");
      _emailTo = cmonConfiguration.GetValue<string>("EmailTo");
      _emailFrom = cmonConfiguration.GetValue<string>("EmailFrom");
    }
    public void SendEmail(string emailTo, string subject, string htmlMessage)
    {
      var client = new SmtpClient(_host, _port);

      var mailMessage = new MailMessage();

      foreach (var email in emailTo.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
      {
        mailMessage.To.Add(email);
      }

      mailMessage.From = new MailAddress(_emailFrom);
      mailMessage.Subject = subject;
      mailMessage.Body = htmlMessage;
      mailMessage.IsBodyHtml = false;

      client.SendMailAsync(mailMessage);
    }

    public void SendErrorEmail(string message)
    {
      if (!_emailNotification)
      {
        return;
      }

      SendEmail(_emailTo, "CASOPS Service Failure", message);
    }

    public void SendEmailMessage(string subject, string message)
    {
      if (!_emailNotification)
      {
        return;
      }

      SendEmail(_emailTo, subject, message);
    }
  }
}
