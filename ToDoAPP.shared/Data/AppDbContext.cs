using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoAPP.shared.models;

namespace ToDoAPP.shared.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {

        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ToDoDB;Trusted_Connection=True;TrustServerCertificate=True");

        }

        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<ToDoItem> ToDoItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories", "dbo");

                entity.HasKey(c=> c.Id);
                entity.Property(c=> c.Id).ValueGeneratedOnAdd();

                entity.Property(c => c.Name)
                .IsRequired()
                .HasColumnType("nvarchar(100)");

                entity.Property(c => c.Description)
                .HasColumnType("nvarchar(500)")
                .HasDefaultValue("");

                entity.Property(c => c.IsActive).HasDefaultValue(false);

                entity.HasMany(c => c.Items)
                .WithOne(i => i.Category)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasData(
                    new {Id = 1, Name="Personal", Description = "Your Personal Tasks"},
                    new {Id = 2, Name="Work", Description= "Your Work Tasks" },
                    new {Id = 3,  Name="other", Description= "other"},
                    new {Id = 4,  Name="outdoor", Description= "outdoor"}
                    );
            });

            modelBuilder.Entity<ToDoItem>(entity =>
            {
                entity.ToTable("ToDoItems", "dbo");

                entity.HasKey(i => i.Id);
                entity.Property(i => i.Id).ValueGeneratedOnAdd();

                entity.Property(i => i.Title)
                .IsRequired()
                .HasColumnType("nvarchar(100)");
                entity.Property(i => i.Description)
                .HasMaxLength(500);

                entity.Property(i => i.CreateDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

                entity.Property(i => i.UpdateDate)
                .HasColumnType("datetime");

                entity.Property(i => i.Status)
                .HasColumnType("smallint")
                .HasDefaultValue(ToDoItemStatus.New);

            });
        }
    }
}
