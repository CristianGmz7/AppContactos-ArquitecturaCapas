using Microsoft.EntityFrameworkCore;
using ProjectAppContactos.BLL.Services;
using ProjectAppContactos.DAL.DataContext;
using ProjectAppContactos.DAL.Repositories;
using ProjectAppContactos.Models;

namespace ProjectAppContactos.API
{
    public class Startup
    {
        private IConfiguration _configuration;
        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));
            
            //servicios de parte de la capa de logica de negocios y CRUD basico de acceso de datos
            services.AddScoped<IGenericRepository<Contacto>, ContactoRepository>();
            services.AddScoped<IContactoService, ContactoService>();

            //servicios de gateways o midlewares

            //servicios de mapeadores

        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

    }
}
