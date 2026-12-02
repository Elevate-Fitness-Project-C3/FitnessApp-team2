namespace IdentityService.Services.Email
{
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;

        public int Port { get; set; }

<<<<<<<<< Temporary merge branch 1
=========
        public bool LocalInbox { get; set; }

>>>>>>>>> Temporary merge branch 2
        public string SenderName { get; set; } = string.Empty;

        public string SenderEmail { get; set; } = string.Empty;

        public string? Username { get; set; }

        public string AppPassword { get; set; } = string.Empty;

    }
}
