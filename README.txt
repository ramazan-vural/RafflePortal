RafflePortal, ASP.NET Core MVC mimarisi üzerine inşa edilmiş, veri tabanı katmanında Microsoft SQL Server (MSSQL) kullanan, profesyonel ve güvenli bir çekiliş yönetim platformudur. Uygulamanın tüm kritik yapılandırmaları, veri tabanı bağlantı dizesi (connection string) ve yönetici paneli erişim şifresi dahil olmak üzere appsettings.json dosyası üzerinden merkezi bir şekilde yönetilmektedir.

Sistemin sunduğu uçtan uca işleyiş şu şekildedir:

Katılımcı Kaydı ve Doğrulama: Kullanıcılar; isim, telefon ve e-posta bilgileriyle çekilişe dahil olur. Sistem, MSSQL üzerinde gerçekleştirdiği anlık sorgulamalarla aynı telefon veya e-posta ile mükerrer kayıt yapılmasını engeller ve her geçerli katılım için benzersiz bir çekiliş numarası üretir.

Yetkili Yönetici Paneli: Yönetici, appsettings.json dosyasında tanımlı olan güvenli şifre ile sisteme giriş yapar. Bu panel üzerinden tüm katılımcı listesini görüntüleyebilir ve çekiliş sürecini tek tıkla başlatabilir.

Dinamik Çekiliş Mekanizması: Çekiliş başlatılmadan önce yönetici, seçilecek kazanan sayısını ihtiyaç doğrultusunda minimum 3, maksimum 6 kişi olacak şekilde belirler.

Görsel Sonuç Ekranı: Çekiliş başlatıldığında, katılımcılar arasından rastgele seçim yapan animasyonlu bir süreç devreye girer. Belirlenen sayıda kazanan seçildikten sonra sonuçlar, konfeti efektleri eşliğinde kazananların isimleri ve çekiliş numaralarıyla birlikte ekrana yansıtılır.

KVKK uyumluluğu, gelişmiş loglama altyapısı ve modern kullanıcı arayüzü ile RafflePortal; hem kullanıcılar hem de yöneticiler için şeffaf, adil ve teknolojik bir çekiliş deneyimi sunar.