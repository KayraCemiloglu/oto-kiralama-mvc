








namespace OtoKiralama.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class Admin
    {
        public int AdminID { get; set; }
        public string KullaniciAdi { get; set; }
        public string SifreHash { get; set; }
    }
}
