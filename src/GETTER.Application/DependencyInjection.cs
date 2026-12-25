using GETTER.Application.Users.CreateUser;
using GETTER.Application.Users.DeleteUser;
using GETTER.Application.Users.EditUser;
using GETTER.Application.Users.GetUsers;
using GETTER.Application.Warehouses.CreateWarehouse;
using GETTER.Application.Warehouses.DeleteWarehouse;
using GETTER.Application.Warehouses.EditWarehouse;
using GETTER.Application.Warehouses.GetWarehouses;
using Microsoft.Extensions.DependencyInjection;

namespace GETTER.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreateWarehouseCommandHandler>();
            services.AddScoped<GetWarehousesQueryHandler>();
            services.AddScoped<GetWarehouseByIdQueryHandler>();
            services.AddScoped<EditWarehouseCommandHandler>();
            services.AddScoped<DeleteWarehouseCommandHandler>();

            services.AddScoped<CreateUserCommandHandler>();
            services.AddScoped<GetUsersQueryHandler>();
            services.AddScoped<GetUserByIdQueryHandler>();
            services.AddScoped<EditUserCommandHandler>();
            services.AddScoped<DeleteUserCommandHandler>();

            return services;
        }
    }
}
