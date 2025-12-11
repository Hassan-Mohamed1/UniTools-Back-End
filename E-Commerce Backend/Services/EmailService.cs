using System.Net.Mail;
using System.Threading.Tasks;

namespace E_Commerce_Backend.Services
{
    public class EmailService
    {
        private readonly string senderEmail = "unitools7@gmail.com";
        private readonly string senderPassword = "epso nmhk rxgq whzh"; 
        public async Task SendOtpAsync(string toEmail, string otp)
        {
            var mail = new MailMessage
            {
                From = new MailAddress(senderEmail.Trim()),
                Subject = "Your OTP Code",
                Body = $"Your OTP is: {otp}"
            };
            mail.To.Add(toEmail.Trim());

            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential(senderEmail, senderPassword);

                await smtp.SendMailAsync(mail);
            }
        }
    }
}
