using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;
using EASportsAnalytics.Shared;

namespace EASportsAnalytics.Desktop;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    public IServiceProvider? Services { get; set; }

    private void InitializeComponent()
    {
        this.Text = "EA Sports Analytics Dashboard";
        this.Size = new Size(1400, 900);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.MinimumSize = new Size(1200, 800);

        var blazorWebView = new BlazorWebView()
        {
            Dock = DockStyle.Fill,
            HostPage = "wwwroot/index.html"
        };

        blazorWebView.RootComponents.Add<App>("#app");
        this.Controls.Add(blazorWebView);

        this.webView = blazorWebView;
    }

    public BlazorWebView webView { get; private set; } = null!;
}

