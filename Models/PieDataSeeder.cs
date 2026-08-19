using Microsoft.EntityFrameworkCore;

namespace DessertWeb.Models
{
    public static class PieDataSeeder
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                context.Database.EnsureCreated();

                if (context.Pies.Any())
                {
                    return;
                }

                context.Pies.AddRange(StaticPieData.GetAllPies());

                context.SaveChanges();
            }
        }
    }
}