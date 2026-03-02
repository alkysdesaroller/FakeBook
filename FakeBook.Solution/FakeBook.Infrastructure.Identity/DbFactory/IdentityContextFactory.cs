
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;


namespace FakeBook.Infrastructure.Identity.DbFactory;


    public class IdentityContextFactory : IDesignTimeDbContextFactory<IdentityDbCont>
    {
        public IdentityDbCont CreateDbContext(string[] args)
        {
            // Buscar el appsettings.json del proyecto WebApp (1 nivel arriba)
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../FakeBook");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<IdentityDbCont>();
            optionsBuilder.UseSqlServer(connectionString);

            return new IdentityDbCont(optionsBuilder.Options);
        }
    }



