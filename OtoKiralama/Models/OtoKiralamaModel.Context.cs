








namespace OtoKiralama.Models
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;
    
    public partial class OtoKiralamaEntities : DbContext
    {
        public OtoKiralamaEntities()
            : base("name=OtoKiralamaEntities")
        {
        }
    
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }
    
        public virtual DbSet<Admin> Adminler { get; set; }
        public virtual DbSet<Musteri> Musteriler { get; set; }
        public virtual DbSet<Arac> Araclar { get; set; }
        public virtual DbSet<Kiralama> Kiralamalar { get; set; }
    }
}
