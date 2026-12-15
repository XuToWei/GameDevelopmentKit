using ET.Server.Admin.Components;
using Cysharp.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using MudBlazor.Services;

namespace ET
{
    /// <summary>
    /// Admin Fiber 入口：启动 Blazor 后台，并给 ET Handler 暴露 DI 里的 Actor 服务。
    /// </summary>
    public class AdminComponent : Singleton<AdminComponent>, ISingletonAwake
    {
        public AdminActorService AdminActorService { get; private set; }

        public AgentActorService AgentActorService { get; private set; }

        private WebApplication app;

        public void Awake()
        {
        }

        public async UniTask StartAsync()
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder();
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.WebHost.UseStaticWebAssets();

            builder.Services.AddRazorComponents().AddInteractiveServerComponents();
            builder.Services.AddCascadingAuthenticationState();

            string dataProtectionPath = Path.Combine(AppContext.BaseDirectory, "Data", "DataProtectionKeys");
            Directory.CreateDirectory(dataProtectionPath);
            IDataProtectionBuilder dataProtection = builder.Services.AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath))
                .SetApplicationName("GameDevelopmentKit.Admin");
            if (OperatingSystem.IsWindows())
            {
                dataProtection.ProtectKeysWithDpapi(protectToLocalMachine: true);
            }

            builder.Services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.ShowCloseIcon = true;
                config.SnackbarConfiguration.VisibleStateDuration = 5000;
            });

            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                })
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, cookieOptions =>
                {
                    cookieOptions.Cookie.Name = "GDK.Admin.Session";
                    cookieOptions.Cookie.HttpOnly = true;
                    cookieOptions.Cookie.SameSite = SameSiteMode.Strict;
                    cookieOptions.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                    cookieOptions.LoginPath = "/login";
                    cookieOptions.AccessDeniedPath = "/login";
                    cookieOptions.ExpireTimeSpan = TimeSpan.FromHours(8);
                    cookieOptions.SlidingExpiration = true;
                });

            builder.Services.AddAuthorization();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddSingleton<AdminActorService>();
            builder.Services.AddSingleton<AgentActorService>();
            builder.Services.AddSingleton<AdminDatabase>();
            builder.Services.AddSingleton<LogService>();
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddSingleton<ConfigService>();
            builder.Services.AddSingleton<ServerService>();
            builder.Services.AddSingleton<ServerMonitorNotifier>();
            builder.Services.AddHostedService<ServerMonitorBackgroundService>();
            builder.Services.AddSingleton<VersionService>();
            builder.Services.AddSingleton<PlayerService>();
            builder.Services.AddSingleton<HotReloadService>();
            builder.Services.AddScoped<AuthenticationStateProvider, AdminAuthStateProvider>();
            builder.Services.AddControllers().AddApplicationPart(typeof(VersionController).Assembly);
            builder.Services.AddHealthChecks();

            this.app = builder.Build();
            if (!this.app.Environment.IsDevelopment())
            {
                this.app.UseExceptionHandler("/Error");
                this.app.UseHsts();
            }

            this.app.UseStaticFiles();
            this.app.UseAntiforgery();
            this.app.UseAuthentication();
            this.app.UseAuthorization();
            this.app.MapControllers();
            this.app.MapHealthChecks("/healthz");
            this.app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

            using (IServiceScope scope = this.app.Services.CreateScope())
            {
                scope.ServiceProvider.GetRequiredService<AuthService>().Initialize();
            }

            this.AdminActorService = this.app.Services.GetRequiredService<AdminActorService>();
            this.AgentActorService = this.app.Services.GetRequiredService<AgentActorService>();
            await this.app.StartAsync();
            Log.Info("Admin web server started");
        }
    }
}
