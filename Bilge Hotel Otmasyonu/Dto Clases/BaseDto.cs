namespace Bilge_Hotel_Otmasyonu.Dto_Clases
{
    public class BaseDto
    {
        public int Id { get; set; }                 // Benzersiz kimlik numarası (Primary Key).
        public DateTime CreatedDate { get; set; }   // Verinin oluşturulma tarihi.
        public DateTime? ModifiedDate { get; set; } // Verinin güncellenme tarihi. Null olabilir.
        public DateTime? DeletedDate { get; set; }  // Verinin silindiği tarih. Null olabilir.
        public DataStatus Status { get; set; }      // Verinin mevcut durumu (Inserted, Updated, Deleted).
    }
}
