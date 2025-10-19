using MailKit.Net.Smtp;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public class mailLogic
    {
        public static bool SendEmail(string mail, string subject, string content)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress("אתר אירועים", "project.ayala.shira@gmail.com"));
            email.To.Add(new MailboxAddress(mail, mail));

            email.Subject = subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = content
            };

            using (var smtp = new SmtpClient())
            {
                smtp.Connect("smtp.gmail.com", 465, true);

                // Note: only needed if the SMTP server requires authentication
                smtp.Authenticate("project.ayala.shira@gmail.com", "סיסמא");

                smtp.Send(email);
                smtp.Disconnect(true);
            }
            return true;
        }

        public static bool SendEmailInDay(string mail, string subject, string content, DateTime day)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress("אתר אירועים", "project.ayala.shira@gmail.com"));
            email.To.Add(new MailboxAddress(mail, mail));

            email.Subject = subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = content
            };

            using (var smtp = new SmtpClient())
            {
                smtp.Connect("smtp.gmail.com", 465, true);

                // Note: only needed if the SMTP server requires authentication
                smtp.Authenticate("project.ayala.shira@gmail.com", "סיסמא");

                smtp.Send(email);
                smtp.Disconnect(true);
            }
            return true;
        }

    }
}
