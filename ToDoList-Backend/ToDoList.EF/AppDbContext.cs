using Microsoft.EntityFrameworkCore;
using ToDoList.Core.Entities;
using ToDoList.Core.Enums;

namespace ToDoList.EF
{
    public class AppDbContext(DbContextOptions contextOptions):DbContext(contextOptions)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<ToDo> ToDos { get; set; }
        public DbSet<OtpEmail> OtpEmails { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(x =>
            {
                x.HasMany(x => x.Tasks).WithOne(x => x.User).HasForeignKey(x => x.UserId);
                x.HasMany(x => x.RefreshTokens).WithOne(x => x.User).HasForeignKey(x => x.UserId);
                x.HasOne(x => x.OtpEmail).WithOne(x => x.User).HasForeignKey<OtpEmail>(x => x.UserId);
                x.Property(x => x.FullName).HasMaxLength(100);
                x.Property(x => x.Password).HasMaxLength(300);
                x.Property(x => x.Email).HasMaxLength(300).IsUnicode(false);
                x.HasIndex(x => x.Email).IsUnique();


            });
            modelBuilder.Entity<ToDo>(x =>
            {
                x.Property(x => x.Name).HasMaxLength(100);
                x.Property(x => x.Description).HasMaxLength(2000);
                x.Property(x => x.Priority).HasConversion(x=>x.ToString(),x=>Enum.Parse<Priority>(x)).HasMaxLength(100);
            });
            modelBuilder.Entity<RefreshToken>(x =>
            {
                x.Property(x => x.Token).HasMaxLength(300);
                
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
