using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Application.Interfaces.Services.Email;
using RealStateApp.Core.Domain.Settings;
using RealStateApp.Infrastructre.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealStateApp.Infrastructre.Shared
{
    public static class ServiceRegistration
    {
        public static void AddSharedInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MailSettings>(configuration.GetSection("MailSettings"));
            services.Configure<AzureStorageSettings>(configuration.GetSection("AzureStorage"));
            services.AddTransient<IImageManagerService, ImageManagerService>();
            services.AddTransient<IEmailService, EmailService>();
        }
    }
}
