using ITAutomationRequestMgt.Core.Interfaces.Managers;
using ITAutomationRequestMgt.Core.Interfaces.Repositories;
using ITAutomationRequestMgt.Core.Interfaces.Services;
using ITAutomationRequestMgt.Core.Managers;
//using ITAutomationRequestMgt.Core.Managers;
using ITAutomationRequestMgt.Core.Models;
using ITAutomationRequestMgt.Data;
using ITAutomationRequestMgt.Data.Repositories;

//using ITAutomationRequestMgt.Data.Repositories;
using ITAutomationRequestMgt.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Net.Http;
using ITAutomationRequestMgt.Data.Entities;
using ITAutomationRequestMgt.Core.Interfaces.Managers;
using ITAutomationRequestMgt.Core.Interfaces.Repositories;
using ITAutomationRequestMgt.Core.Interfaces.Services;
using ITAutomationRequestMgt.Core.Managers;
using ITAutomationRequestMgt.Core.Models;
using ITAutomationRequestMgt.Data.Repositories;
using ITAutomationRequestMgt.Data;
using ITAutomationRequestMgt.Infrastructure.Services;

namespace ITAutomationRequestMgt.Infrastructure.Configuration
{
    public static class ServicesConfiguration
    {
        public static void AppServicesConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient();
            services.AddHttpClient<IHttpService>("http", c => { })
                .ConfigurePrimaryHttpMessageHandler(h =>
                {

                    var handler = new HttpClientHandler();
                    handler.ClientCertificateOptions = ClientCertificateOption.Manual;
                    handler.ServerCertificateCustomValidationCallback = (httpRequestMessage, cert, cetChain, policyErrors) => { return true; };
                    return handler;
                });
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            //config
            //services.AddSingleton(configuration.GetSection("SuperAppUser").Get<AppUserDto>());
            services.AddSingleton(configuration.GetSection(nameof(AppUrl)).Get<AppUrl>());
            services.AddSingleton(configuration.GetSection(nameof(MailConfiguration)).Get<MailConfiguration>());
            services.AddScoped<IDapperContext, DapperContext>();
            services.AddSingleton(configuration.GetSection(nameof(UtilityConfig)).Get<UtilityConfig>());

            //services
            services.AddScoped(typeof(ILoggerService<>), typeof(LoggerService<>));
            services.AddSingleton<IHttpService, HttpService>();
            services.AddSingleton<IHttpContextService, HttpContextService>();
            services.AddScoped<IUtilityService, UtilityService>();
            services.AddScoped<IEmailService, EmailService>();

            services.AddScoped<IJWTService, JWTService>();


            // services.AddScoped<ICsvService, CsvService>();

            //Manager
            services.AddScoped<IUnitManager, UnitManager>();
            services.AddScoped<IFunctionManager, FunctionManager>();
            services.AddScoped<ILocationManager, LocationManager>();
            services.AddScoped<IRoleManager, RoleManager>();
            services.AddScoped<IPermissionManager, PermissionManager>();
            services.AddScoped<IRolePermissionManager, RolePermissionManager>();
            services.AddScoped<IUserRoleManager, UserRoleManager>();

            services.AddScoped<IAccountManager, AccountManager>();
            services.AddScoped<IUserManager, UserManager>();
   
            services.AddScoped<IEmailManager, EmailManager>();
            services.AddScoped<IApplicationManager, ApplicationManagers>();











            //Repository
            services.AddScoped<IFunctionRepository, FunctionRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IUnitRepository, UnitRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IEmailLogRepository, EmailLogRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPasswordHistoryRepository, PasswordHistoryRepository>();

            services.AddScoped<ILoginAttemptLogRepository, LoginAttemptLogRepository>();
            services.AddScoped<IConfirmationTokenRepository, ConfirmationTokenRepository>();
            services.AddScoped<IApplicationRepository, ApplicationRepository>();
   
            services.AddScoped<ILoginTokenRepository, LoginTokenRepository>();
    







        }
        public static void SchedulerServicesConfiguration(this IServiceCollection services, IConfiguration configuration)
        {

            // services.AddHostedService<PaymentProcessingJob>();

        }
    }
}

