
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Configuration;

namespace EventManagementSystem.Services
{
    public class EmailService
    {
        public void SendEmail(string recipient, string subject, string body)
        {
            string smtpHost = ConfigurationManager.AppSettings["SmtpHost"];
            int smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
            string smtpUsername = ConfigurationManager.AppSettings["SmtpUsername"];

            // Retrieve password from environment variable
            string smtpPassword = Environment.GetEnvironmentVariable(
                "EVENTMANAGEMENT_SMTP_PASSWORD");

            if (string.IsNullOrWhiteSpace(smtpPassword))
            {
                throw new InvalidOperationException(
                    "SMTP password is not configured in the environment variables.");
            }

            string fromEmail = ConfigurationManager.AppSettings["FromEmail"];
            string fromName = ConfigurationManager.AppSettings["FromName"];

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(fromName, fromEmail));
            message.To.Add(new MailboxAddress("", recipient));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };

            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                client.Timeout = 30000;

                // Connect using SSL encryption
                client.Connect(
                    smtpHost,
                    smtpPort,
                    SecureSocketOptions.SslOnConnect
                );

                // Authenticate with Gmail
                client.Authenticate(smtpUsername, smtpPassword);

                // Send email
                client.Send(message);

                // Close connection
                client.Disconnect(true);
            }
        }
    }
}
