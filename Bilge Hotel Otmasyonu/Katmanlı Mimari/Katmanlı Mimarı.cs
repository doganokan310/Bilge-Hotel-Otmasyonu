using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Reflection.Emit;
using System;

namespace Bilge_Hotel_Otmasyonu.Katmanlı_Mimari
{
    public class Katmanlı_Mimarı
    {
        // Bir geliştirici için hayatı proje geliştirmekle, kodlamakla geçiyor.Fakat yazılım dünyasında kodlama yaparken tek amacımız projenin çalışabiliyor olmasıdır.Peki sürekli değişen ve gelişen bir ekosistemde projeyi hazırladığımız bir kurum veya kişinin sonradan eklemek istedikleri olamaz mı?
        // Bu yazımda başarılı bir proje oluşturabilmek için dikkat edilmesi gerekilen hususlar ve mimari yaklaşımından bahsedeceğim.

        //Katmanlı mimaride temel olarak üç katman vardır;

        //Sunum Katmanı(Presentation Layer)
        //İş Katmanı(Business Layer)
        //Veri Katmanı(Data Access Layer)
        //Veri Katmanı’ nda sadece veriye erişim işlemleri gerçekleştirilir.Yani veri tabanı bağlantıları bu katmanda gerçekleştirilir. Veri tabanı bağlantısının yanı sıra ekleme, silme, güncelleme ve veri tabanından veri çekme gibi işlemler bu katmanda yapılmaktadır.Bu katmanda iş kodları, cross-cutting işlemleri gibi işlemler gerçekleştirilmez.
        //İş Katmanı’ nda ise sadece iş kodları yazılır yani iş kuralları burada yazılır.Ancak Business katmanı da Data Access Katmanından yararlanır.Data Access’te çektiğimiz verileri Business katmanda işleriz. Böylelikle projemizde bağımlılıkları ortadan kaldırmış, projenin okunabilirliği ve geliştirilebilirliği daha açık hale getirmiş oluruz.
        // Sunum Katmanı ise MVC uygulaması, Windows Form uygulaması, Android Mobil Uygulama gibi uygulamaların arayüz katmanıdır.Yani kullanıcıyla etkileşime geçilen işlemler bu katmanda gerçekleştirilir.Bu katmanda kullanıcıdan gelen verileri Business ile Data katmanına yönlendirir.

        //Katman sayısı ihtiyaçlara göre değişiklik gösterir. Servis olmayan bir mimari için 4 katman yeterlidir. Fazladan katman olmasının performansla bir alakası yoktur.
        //Katmanlı Mimari Nedir?

        //Katmanlı mimaride sistem genellikle aşağıdaki ana katmanlara ayrılır:
        //1. Sunum Katmanı(Presentation Layer / UI)

        //Kullanıcı ile etkileşimi sağlar.

        //Ekranlar, formlar, HTML sayfaları veya mobil arayüzler bu katmandadır.

        //Görevi: Kullanıcının veriyi görmesini ve girmesini sağlamak.
        //2. İş Mantığı Katmanı(Business Logic Layer / BLL)

        //Uygulamanın kurallarını ve iş süreçlerini içerir.

        //Örneğin: "Bir müşteri sipariş verdiğinde stok kontrolü yapılmalı" gibi kurallar burada yer alır.

        //En önemli katmandır çünkü uygulamanın esas işlevselliği buradadır.

        //Veri Erişim Katmanı(Data Access Layer / DAL)

        //Veritabanı ile doğrudan iletişimi sağlar.





        //Veritabanı sorguları, bağlantıları, insert-update-delete işlemleri bu katmandadır.
        //Veri Katmanı(Database / Data Layer)

//Gerçek verilerin saklandığı yerdir(örneğin, SQL Server, MySQL, PostgreSQL, vb.)
    }
}
