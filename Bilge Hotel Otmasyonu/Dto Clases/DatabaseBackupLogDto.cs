namespace Bilge_Hotel_Otmasyonu.Dto_Clases
{
    public class DatabaseBackupLogDto
    {
        public string Filepath { get; set; }// Fiziksel klasör ve dosya yolu
        public string Filename { get; set; } // Yedek dosyasının adı
        public int AppUserId { get; set; }// Yedeklemeyi yapan kullanıcı ID'si
        public string Username { get; set; } // AppUser.UserName (View için doğrudan)
    }
}
