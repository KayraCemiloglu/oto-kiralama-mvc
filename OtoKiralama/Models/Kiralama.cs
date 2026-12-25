








namespace OtoKiralama.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class Kiralama
    {
        public int KiralamaID { get; set; }
        public System.DateTime AlisTarihi { get; set; }
        public System.DateTime TeslimTarihi { get; set; }
        public int ToplamUcret { get; set; }
        public string Durum { get; set; }
        public int MusteriID { get; set; }
        public int AracID { get; set; }
    
        public virtual Musteri Musteri { get; set; }
        public virtual Arac Arac { get; set; }
    }
}
