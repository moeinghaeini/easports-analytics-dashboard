using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Web.WebView2.WinForms;
using EASportsAnalytics.Data.Services;
using EASportsAnalytics.Shared;
using MudBlazor.Services;

namespace EASportsAnalytics.Desktop;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddWindowsFormsBlazorWebView();
        services.AddMudServices();
        services.AddSingleton<IDataService, DataService>();

        var form = new MainForm();
        form.Services = services.BuildServiceProvider();

        Application.Run(form);
    }
}

