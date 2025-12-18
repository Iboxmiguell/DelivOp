using DelivOpApp.Models;
using Microsoft.AspNetCore.Identity;

using Microsoft.EntityFrameworkCore;

namespace DelivOpApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options ): base(options)
        {

        }

        public DbSet<DelivOpEntry> DelivOpEntries { get; set; }
        public DbSet<Client> Clients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DelivOpEntry>().HasData(
                new DelivOpEntry 
                    { 
                        IdPedido = 1, 
                        FechaPedido = new DateTime(2025, 06, 24),
                        IdCliente = 101, 
                        NombreCliente = "Antonio Lopez", 
                        RutCliente = "12345678-9" 
                    },
                new DelivOpEntry 
                    { 
                        IdPedido = 2, 
                        FechaPedido = new DateTime(2025, 09, 07),
                        IdCliente = 102, 
                        NombreCliente = "Maria Perez", 
                        RutCliente = "98765432-1" 
                    },
                new DelivOpEntry 
                    { 
                        IdPedido = 3, 
                        FechaPedido = new DateTime(2025, 11, 11), 
                        IdCliente = 103, 
                        NombreCliente = "Juan Gonzalez", 
                        RutCliente = "11223344-5"
                }

                );

        }

        // Four steps to add a table
        // 1. Create a Model Class
        // 2. Add DB Set
        // 3. add-migration AddDelivOpEntryTable
        // 4. update-database


    }
}
