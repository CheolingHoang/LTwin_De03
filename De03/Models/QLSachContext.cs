using System.Data.Entity;

namespace De03.Models
{
    public partial class QLSachContext : DbContext
    {
        public QLSachContext()
            : base(DatabaseBootstrapper.GetWorkingConnectionString())
        {
            Database.SetInitializer<QLSachContext>(null);
        }

        public virtual DbSet<Sach> Saches { get; set; }
        public virtual DbSet<TheLoai> TheLoais { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sach>()
                .Property(e => e.MaSach)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<Sach>()
                .Property(e => e.MaTL)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<TheLoai>()
                .Property(e => e.MaTL)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<TheLoai>()
                .HasMany(e => e.Saches)
                .WithRequired(e => e.TheLoai)
                .HasForeignKey(e => e.MaTL)
                .WillCascadeOnDelete(false);
        }
    }
}
