using DGS.UI.Helper.DocumentHelper;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;

namespace DGS.UI.Helper.EmailHelper
{
    public class EmailSender : IEmailSender
    {
        private IDocumentHelper _documentHelper;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        public EmailSender(
            IDocumentHelper documentHelper,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment)
        {
            _settings = settings;
            _environment = environment;
            _documentHelper = documentHelper;
        }

        public async Task SendEmailAsync(string to, string subject, string message, List<string> fileNameList, string type = "general")
        {
            if (type == "newsletter")
            {
                var emailInformation = _settings.Value.NewsletterEmailInformation;

                var emailFolderPath = string.Empty;

                var documentPathList = new List<string>();

                if (fileNameList != null)
                {
                    if (fileNameList.Count() > 0)
                    {
                        emailFolderPath = getEmailFileUploadPath();
                        foreach (var item in fileNameList)
                            documentPathList.Add($"{emailFolderPath}\\{item}");
                    }
                }

                using (var client = new SmtpClient())
                {
                    var Credential = new NetworkCredential
                    {
                        UserName = emailInformation.EmailAddress,
                        Password = emailInformation.EmailPassword,
                    };
                    client.UseDefaultCredentials = false;
                    client.Credentials = Credential;
                    client.Host = emailInformation.Host;
                    client.Port = emailInformation.Port;
                    client.EnableSsl = false;

                    using (var emailMessage = new MailMessage())
                    {
                        emailMessage.To.Add(new MailAddress(to));
                        emailMessage.From = new MailAddress(emailInformation.EmailAddress, "EGA Digital Market");
                        emailMessage.Subject = subject;
                        emailMessage.IsBodyHtml = true;
                        emailMessage.Body = message;

                        if (documentPathList.Count() > 0)
                        {
                            foreach (var item in documentPathList)
                            {
                                var attachment = new Attachment(item);
                                emailMessage.Attachments.Add(attachment);
                            }
                        }

                        client.Send(emailMessage);
                    };
                }
            }
            else
            {
                var emailInformation = _settings.Value.EmailInformation;

                var emailFolderPath = string.Empty;

                var documentPathList = new List<string>();

                if (fileNameList != null)
                {
                    if (fileNameList.Count() > 0)
                    {
                        emailFolderPath = getEmailFileUploadPath();
                        foreach (var item in fileNameList)
                            documentPathList.Add($"{emailFolderPath}\\{item}");
                    }
                }

                using (var client = new SmtpClient())
                {
                    var Credential = new NetworkCredential
                    {
                        UserName = emailInformation.EmailAddress,
                        Password = emailInformation.EmailPassword,
                    };
                    client.UseDefaultCredentials = false;
                    client.Credentials = Credential;
                    client.Host = emailInformation.Host;
                    client.Port = emailInformation.Port;
                    client.EnableSsl = false;

                    using (var emailMessage = new MailMessage())
                    {
                        emailMessage.To.Add(new MailAddress(to));
                        emailMessage.From = new MailAddress(emailInformation.EmailAddress, "EGA Digital Market");
                        emailMessage.Subject = subject;
                        emailMessage.IsBodyHtml = true;
                        emailMessage.Body = message;

                        if (documentPathList.Count() > 0)
                        {
                            foreach (var item in documentPathList)
                            {
                                var attachment = new Attachment(item);
                                emailMessage.Attachments.Add(attachment);
                            }
                        }

                        client.Send(emailMessage);
                    };
                }
            }

            await Task.CompletedTask;
        }

        private string getEmailFileUploadPath()
        {
            var emailPhysicalRootPath = _settings.Value.Document.EmailPhysicalRootPath;
            var emailUploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{emailPhysicalRootPath}");
            if (Directory.Exists(emailUploadsRootFolder))
                return emailUploadsRootFolder;
            else
                return null;
        }
    }
}