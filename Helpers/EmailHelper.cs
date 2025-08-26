using MailKit.Net.Smtp;
using MimeKit;

namespace KKESH_ROP.Helpers;

public static class EmailHelper
{
    public static async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("KKESH", "no-reply@kkesh.med.sa"));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            // Connect to mail server on port 25 without SSL and without auth
            await client.ConnectAsync("mail.kkesh.med.sa", 25, MailKit.Security.SecureSocketOptions.None);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Email sending failed: {ex.Message}");
            return false;
        }
    }
}