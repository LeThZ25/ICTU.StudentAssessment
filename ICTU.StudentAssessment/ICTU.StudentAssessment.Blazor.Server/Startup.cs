using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor;
using DevExpress.ExpressApp.Blazor.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor.Services;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using ICTU.StudentAssessment.Blazor.Server.Services;
using ICTU.StudentAssessment.Module;
using ICTU.StudentAssessment.Module.BusinessObjects;
using ICTU.StudentAssessment.Module.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.EntityFrameworkCore;

namespace ICTU.StudentAssessment.Blazor.Server;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        // Required XAF Blazor SignalR + Circuit proxies
        services.AddSingleton(typeof(Microsoft.AspNetCore.SignalR.HubConnectionHandler<>), typeof(ProxyHubConnectionHandler<>));

        services.AddRazorPages();
        services.AddServerSideBlazor();
        services.AddHttpContextAccessor();
        services.AddScoped<CircuitHandler, CircuitHandlerProxy>();

        // Cookie authentication
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        })
        .AddCookie(options =>
        {
            options.LoginPath = "/LoginPage";
        });

        // AI Services — registered as interface for loose coupling (Trụ cột 3)
        services.AddScoped<IAIAgentService, AIAgentService>();
        services.AddScoped<AutoGradeService>();

        // XAF + EF Core + SQLite
        services.AddXaf(Configuration, builder =>
        {
            builder.UseApplication<StudentAssessmentBlazorApplication>();

            builder.Modules
                .AddConditionalAppearance()
                .AddFileAttachments()
                .AddValidation(o => { o.AllowValidationDetailsAccess = false; })
                .AddReports(options =>
                {
                    options.EnableInplaceReports = true;
                    options.ReportDataType = typeof(DevExpress.Persistent.BaseImpl.EF.ReportDataV2);
                })
                .Add<StudentAssessmentModule>()
                .Add<StudentAssessmentBlazorModule>();

            builder.ObjectSpaceProviders
                .AddEFCore(options => options.PreFetchReferenceProperties())
                    .WithDbContext<StudentAssessmentEFCoreDbContext>((serviceProvider, options) =>
                    {
                        string connectionString = Configuration.GetConnectionString("DefaultConnection")!;
                        options.UseSqlite(connectionString);
                        options.UseLazyLoadingProxies();
                        options.UseChangeTrackingProxies();
                    })
                .AddNonPersistent();

            builder.Security
                .UseIntegratedMode(options =>
                {
                    options.Lockout.Enabled = true;
                    options.RoleType = typeof(PermissionPolicyRole);
                    options.UserType = typeof(ApplicationUser);
                    options.UserLoginInfoType = typeof(ApplicationUserLoginInfo);
                    options.Events.OnSecurityStrategyCreated += securityStrategy =>
                    {
                        ((SecurityStrategy)securityStrategy).PermissionsReloadMode =
                            PermissionsReloadMode.NoCache;
                    };
                })
                .AddPasswordAuthentication(options =>
                {
                    options.IsSupportChangePassword = true;
                });
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRequestLocalization(new RequestLocalizationOptions {
            DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("vi-VN"),
            SupportedCultures = new[] { new System.Globalization.CultureInfo("vi-VN") },
            SupportedUICultures = new[] { new System.Globalization.CultureInfo("vi-VN") }
        });
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseXaf();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapXafEndpoints();
            endpoints.MapBlazorHub();
            endpoints.MapFallbackToPage("/_Host");
            endpoints.MapControllers();
        });
    }
}