using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace El_Amel_Center_Formation.Helpers;

internal static class WebView2Initializer
{
    public static async Task EnsureInitializedAsync(WebView2 webView)
    {
        var userDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "El Amel Center Formation",
            "WebView2");

        Directory.CreateDirectory(userDataFolder);

        var environment = await CoreWebView2Environment.CreateAsync(
            browserExecutableFolder: null,
            userDataFolder: userDataFolder);

        await webView.EnsureCoreWebView2Async(environment);
    }
}
