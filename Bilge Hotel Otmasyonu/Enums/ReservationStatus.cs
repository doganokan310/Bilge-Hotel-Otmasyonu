namespace Bilge_Hotel_Otmasyonu.Enums
{
    public enum ReservationStatus
    {
        PendingPayment =1,//Beklemede.
        confirmed =2,// Ödeme yapıldı, rezervasyon onaylandı
        cancelled =3,// Rezervasyon iptal edildi

    }
}
