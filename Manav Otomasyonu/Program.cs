using System;
using System.Collections.Generic; // Dictionary kullanmak için gerekli kütüphane

namespace Manav_Otomasyonu
{
    internal class Program
    {
        #region --- Tanımlar ---
        // Haldeki (toptancıdaki) meyve ve sebze listeleri tanımlanıyor.
        // MeyvelerHal adında bir sözlük (Dictionary) oluşturuluyor.
        // Bu sözlükte anahtar (key) meyve ismi (string), değer (value) miktar (double) olacak.
        static Dictionary<string, double> MeyvelerHal = new Dictionary<string, double>()
        {
         { "ELMA", 1000 },
         { "PORTAKAL", 800 },
         { "MANDALINA", 1200 },
         { "ARMUT", 900 },
         { "AYVA", 700 }
        };
        // SebzelerHal adında bir sözlük (Dictionary) oluşturuluyor.
        // Bu sözlükte anahtar (key) sebze ismi (string), değer (value) miktar (double) olacak.
        static Dictionary<string, double> SebzelerHal = new Dictionary<string, double>()
        {
           { "DOMATES", 1500 },
           { "BIBER", 1000 },
           { "PATLICAN", 800 },
           { "KABAK", 1200 },
           { "PATATES", 2000 }
        };

        // Manavın stokları (başlangıçta boş)
        static Dictionary<string, double> ManavMeyveler = new Dictionary<string, double>();
        static Dictionary<string, double> ManavSebzeler = new Dictionary<string, double>();

        // Müşterinin alışveriş listesi (başlangıçta boş)
        static Dictionary<string, double> MusteriListesi = new Dictionary<string, double>();
        #endregion

        #region --- Ana Program ---
        static void Main(string[] args)
        {
            Console.WriteLine("       HALE HOŞGELDİNİZ       "); // Program açılış mesajı
            HALAlim(); // Manavın halden ürün alım işlemi başlatılıyor
            MusteriAlisveris(); // Manav alımı bitince müşteri alışverişi başlatılıyor
        }
        #endregion

        #region --- HAL ALIM METODU (Manav Halden Alım Yapıyor) ---
        static void HALAlim()
        {
            while (true) // Kullanıcı H diyene kadar devam eder
            {
                Console.WriteLine("\nMeyve için M, Sebze için S’ye basınız:");
                string secim = Console.ReadLine().ToUpper(); // Kullanıcıdan seçim alınıyor (büyük/küçük fark etmez)

                if (secim == "M")
                {
                    Console.WriteLine("\nHaldeki Meyveler:");
                    foreach (var meyve in MeyvelerHal) // Haldeki tüm meyveler listeleniyor
                        Console.WriteLine($"{meyve.Key} - {meyve.Value} kg");

                    Console.Write("\nAlmak istediğiniz meyve: ");
                    string urun = Console.ReadLine().ToUpper(); // Girilen ürün adı büyük harfe çevriliyor

                    if (MeyvelerHal.ContainsKey(urun)) // Girilen ürün mevcut mu kontrol ediliyor
                    {
                        Console.Write("Kaç kilo almak istiyorsunuz?: ");
                        double kilo = Convert.ToDouble(Console.ReadLine()); // Alınacak kilo değeri okunuyor

                        if (MeyvelerHal[urun] >= kilo) // Halde yeterli stok var mı kontrolü
                        {
                            MeyvelerHal[urun] -= kilo; // Hal stoktan düşülüyor
                            if (!ManavMeyveler.ContainsKey(urun)) // Eğer manavda yoksa ekleniyor
                                ManavMeyveler[urun] = 0;
                            ManavMeyveler[urun] += kilo; // Manav stoğuna ekleniyor
                            Console.WriteLine($"{kilo} kg {urun} manava eklendi.");
                        }
                        else
                            Console.WriteLine("Halde yeterli miktar yok!");
                    }
                    else
                        Console.WriteLine(" Bu meyve halde bulunmuyor.");
                }

                else if (secim == "S")
                {
                    Console.WriteLine("\nHaldeki Sebzeler:");
                    foreach (var sebze in SebzelerHal) // Haldeki sebzeler listeleniyor
                        Console.WriteLine($"{sebze.Key} - {sebze.Value} kg");

                    Console.Write("\nAlmak istediğiniz sebze: ");
                    string urun = Console.ReadLine().ToUpper();

                    if (SebzelerHal.ContainsKey(urun)) // Halde bu sebze var mı
                    {
                        Console.Write("Kaç kilo almak istiyorsunuz?: ");
                        double kilo = Convert.ToDouble(Console.ReadLine());

                        if (SebzelerHal[urun] >= kilo)
                        {
                            SebzelerHal[urun] -= kilo; // Hal stoktan düşülüyor
                            if (!ManavSebzeler.ContainsKey(urun)) // Manavda yoksa ekleniyor
                                ManavSebzeler[urun] = 0;
                            ManavSebzeler[urun] += kilo; // Manav stoğuna ekleniyor
                            Console.WriteLine($"{kilo} kg {urun} manava eklendi.");
                        }
                        else
                            Console.WriteLine(" Halde yeterli miktar yok!");
                    }
                    else
                        Console.WriteLine(" Bu sebze halde bulunmuyor.");
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim yaptınız.");
                }

                Console.Write("\nBaşka arzunuz var mı? (E/H): ");
                string devam = Console.ReadLine().ToUpper(); // Kullanıcıya devam etmek isteyip istemediği soruluyor

                if (devam == "E")
                {
                    Console.Clear();
                    continue; // Döngü başa döner
                }
                else if (devam == "H")
                {
                    Console.WriteLine("\nManav alımı tamamlandı, müşteri aşamasına geçiliyor...");
                    break; // Döngüden çıkar
                }
            }
        }
        #endregion

        #region --- MÜŞTERİ ALIŞVERİŞ METODU ---
        static void MusteriAlisveris()
        {
            Console.Clear(); // Ekran temizlenir
            Console.WriteLine("      MANAVA HOŞGELDİNİZ!      ");

            while (true)
            {
                Console.WriteLine("\nMeyve için M, Sebze için S’ye basınız:");
                string secim = Console.ReadLine().ToUpper(); // Kullanıcıdan seçim alınır

                if (secim == "M")
                {
                    Console.WriteLine("\nManavdaki Meyveler:");
                    foreach (var meyve in ManavMeyveler) // Manav stoğu listelenir
                        Console.WriteLine($"{meyve.Key} - {meyve.Value} kg");

                    Console.Write("\nAlmak istediğiniz meyve: ");
                    string urun = Console.ReadLine().ToUpper();

                    if (ManavMeyveler.ContainsKey(urun))
                    {
                        Console.Write("Kaç kilo almak istiyorsunuz?: ");
                        double kilo = Convert.ToDouble(Console.ReadLine());

                        if (ManavMeyveler[urun] >= kilo) // Yeterli stok varsa
                        {
                            ManavMeyveler[urun] -= kilo; // Manav stoktan düşülür
                            if (!MusteriListesi.ContainsKey(urun)) // Müşteri listesine eklenir
                                MusteriListesi[urun] = 0;
                            MusteriListesi[urun] += kilo;
                            Console.WriteLine($"{kilo} kg {urun} satın alındı.");
                        }
                        else
                            Console.WriteLine("Yeterli stok yok!");
                    }
                    else
                        Console.WriteLine("Bu meyve manavda yok!");
                }

                else if (secim == "S")
                {
                    Console.WriteLine("\nManavdaki Sebzeler:");
                    foreach (var sebze in ManavSebzeler)
                        Console.WriteLine($"{sebze.Key} - {sebze.Value} kg");

                    Console.Write("\nAlmak istediğiniz sebze: ");
                    string urun = Console.ReadLine().ToUpper();

                    if (ManavSebzeler.ContainsKey(urun))
                    {
                        Console.Write("Kaç kilo almak istiyorsunuz?: ");
                        double kilo = Convert.ToDouble(Console.ReadLine());

                        if (ManavSebzeler[urun] >= kilo)
                        {
                            ManavSebzeler[urun] -= kilo;
                            if (!MusteriListesi.ContainsKey(urun))
                                MusteriListesi[urun] = 0;
                            MusteriListesi[urun] += kilo;
                            Console.WriteLine($"{kilo} kg {urun} satın alındı.");
                        }
                        else
                            Console.WriteLine("Yeterli stok yok!");
                    }
                    else
                        Console.WriteLine("Bu sebze manavda yok!");
                }

                else
                    Console.WriteLine("Geçersiz seçim yaptınız!");

                Console.Write("\nBaşka arzunuz var mı? (E/H): ");
                string devam = Console.ReadLine().ToUpper();

                if (devam == "E")
                {
                    Console.Clear();
                    continue;
                }
                else if (devam == "H")
                {
                    Console.WriteLine("\nAlışverişiniz tamamlandı! Satın aldıklarınız:");
                    foreach (var urun in MusteriListesi) // Müşteri alışveriş listesi ekrana yazılır
                        Console.WriteLine($"{urun.Key} - {urun.Value} kg");

                    Console.WriteLine("\nBizi tercih ettiğiniz için teşekkür ederiz!");
                    break; // Program sonlandırılır
                }
            }
        }
        #endregion
    }
}

