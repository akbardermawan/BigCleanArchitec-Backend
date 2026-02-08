using Infrastructure.Persistance.Entities.Product;
using Microsoft.EntityFrameworkCore;

//dotnet ef migrations add First \
//--project Infrastructure/Infrastructure.csproj \
//--startup-project Presentation/Presentation.csproj \
//--output-dir Persistance/Migrations


//dotnet ef database update \
//--project Infrastructure/Infrastructure.csproj \
//--startup-project Presentation/Presentation.csproj \
//--output-dir Persistance/Migrations






namespace Infrastructure.Persistance.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        public DbSet<ProductEntity> Products => Set<ProductEntity>();


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 🔥 Auto-apply semua konfigurasi Fluent API
            builder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);
        }
    }
}
