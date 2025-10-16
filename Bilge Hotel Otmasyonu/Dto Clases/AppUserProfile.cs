using System.Reflection;

namespace Bilge_Hotel_Otmasyonu.Dto_Clases
{
    public class AppUserProfile
    {
        public string FirstName { get; set; } //Kullanıcının adı
        public string LastName { get; set; } // Kullanıcının soyadı
        public Gender Gender { get; set; }          // Kullanıcının cinsiyeti
        public string Address { get; set; }         // Kullanıcının adresi
        public string Nationality { get; set; }     // Kullanıcının uyruğu
        public string IdentityNumber { get; set; }  // Kullanıcının kimlik veya pasaport numarası
        public int? AppUserId { get; set; }         // İlgili AppUser ID'si (varsa)
    }
}
