using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace IdentityService.Services.Email;

<<<<<<<<< Temporary merge branch 1
public class EmailSender( EmailSettings settings) : IEmailSender
=========
public class EmailSender(EmailSettings settings, IHostEnvironment environment) : IEmailSender
>>>>>>>>> Temporary merge branch 2
{
    public async Task SendEmailAsync(string email, string subject,
        string htmlMessage, CancellationToken cancellationToken)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlMessage };

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));

        var token = timeout.Token;
        using var client = new SmtpClient();

        await ConnectAsync(client, token);
        await client.SendAsync(new SmtpSendRequest(message), token);
        await client.DisconnectAsync(quit: true, cancellationToken: token);
    }

    private async Task ConnectAsync(SmtpClient client, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(settings.Host))
            throw new InvalidOperationException("EmailSettings:Host is missing.");

        if (settings.Port is < 1 or > 65535)
            throw new InvalidOperationException("EmailSettings:Port must be between 1 and 65535.");

<<<<<<<<< Temporary merge branch 1
        if (string.IsNullOrWhiteSpace(settings.AppPassword))
            throw new InvalidOperationException("EmailSettings:AppPassword is missing.");

=========
        if (environment.IsDevelopment() && settings.LocalInbox)
        {
            await client.ConnectAsync(settings.Host, settings.Port, SecureSocketOptions.None, token);
            return;
        }

        if (string.IsNullOrWhiteSpace(settings.AppPassword))
            throw new InvalidOperationException("EmailSettings:AppPassword is missing.");

        var security = settings.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        await client.ConnectAsync(settings.Host, settings.Port, security, token);

        var username = string.IsNullOrWhiteSpace(settings.Username)
            ? settings.SenderEmail
            : settings.Username;

        await client.AuthenticateAsync(username, settings.AppPassword, token);
    }
}