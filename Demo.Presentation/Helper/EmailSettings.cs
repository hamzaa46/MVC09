using System.Net;
using System.Net.Mail;

namespace Demo.Presentation.Helper
{
    public static class EmailSettings
    {
        public static void SendEmail (Email email)
        {
            // Send email logic here
            var Client = new SmtpClient("smtp.gmail.com", 587);
            Client.EnableSsl = true;
            Client.Credentials = new NetworkCredential("hamzamahana100@gmail.com", "wfqvmlsvkvrgluro");

            Client.Send("hamzamahana100@gmail.com",email.To,email.Subject,email.Body);
           
            
        }
    }
}
