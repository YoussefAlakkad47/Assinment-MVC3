using System.Net;

namespace Assinment_MVC3.Services
{
    public static class EmailTemplates
    {
        public static string ResetPassword(string name, string link)
        {
            var safeName = WebUtility.HtmlEncode(name);
            var safeLink = WebUtility.HtmlEncode(link);

            return $"""
                <div style="font-family:Segoe UI,sans-serif;color:#253968;max-width:520px">
                    <p style="letter-spacing:.12em;font-weight:800;margin:0">ROUTE</p>
                    <p style="margin:4px 0 20px;color:#5c6780">Gym Management</p>
                    <h1 style="font-size:22px;margin:0 0 12px">Reset your password</h1>
                    <p>Hi {safeName}, we got a request to reset the password of your staff account.</p>
                    <p>
                        <a href="{safeLink}" style="display:inline-block;background:#253968;color:#fff;text-decoration:none;padding:12px 18px;border-radius:10px;font-weight:700">Reset password</a>
                    </p>
                    <p style="color:#5c6780;font-size:13px">The link works one time and expires in 2 hours. If you didn't ask for this, you can ignore the email.</p>
                </div>
                """;
        }
    }
}
