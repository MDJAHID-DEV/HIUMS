using Core.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class InfrastructureDI
    {
        public static IServiceCollection AddInfrastuctureDIContainers(this IServiceCollection Services)
        {
            IServiceCollection serviceCollection = Services.AddScoped<ITestRepository, TestRepository>();
            return Services;
        }
    }
}
