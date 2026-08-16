using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tekrar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("1. açıyı giriniz");
            //byte aciBir = Convert.ToByte(Console.ReadLine());

            //Console.WriteLine("2. açıyı giriniz");
            //byte aciiki = Convert.ToByte(Console.ReadLine());

            //int aciüc = 180 - (aciBir + aciiki);

            //if ((aciiki + aciBir + aciüc) <= 180 | (aciiki + aciBir + aciüc)<0)
            //{

            //    if (aciBir == 60 & aciiki == aciBir  )
            //    {
            //        Console.WriteLine("eşkenar");
            //    }
            //    else if (aciiki == 90 | aciBir == 90 | aciüc == 90)
            //    {
            //        Console.WriteLine("dik kenar üçgen");
            //    }

            //    else if (aciiki == aciBir | aciiki == aciüc | aciBir == aciiki | aciBir == aciüc)
            //    {
            //        Console.WriteLine("ikizkenar");
            //    }
            //    else
            //    {
            //        Console.WriteLine("üçgen");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("hatalı giriş");
            //}

            /*
            for (int i = 2; i >= 0; i--)
            {
                Console.Write("kullanıcı adınızı giriniz: ");
                string kullanici_adi_kontrol = Console.ReadLine();

                if ("sefasekerr" == kullanici_adi_kontrol)
                {
                    Console.Write("şifrenizi giriniz: ");
                    string sifre_kontrol = Console.ReadLine();

                    if ("Pekmez_23!" == sifre_kontrol)
                    {
                        Console.WriteLine("helal be");
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"şifre yanlış kalan hak {i}");
                    }
                }
                else
                {
                    Console.WriteLine($"kullanıcı adı yanlış kalan hak {i}");
                }
            }
            */
            //int baslangic = 0, son = 1, sonuc = 0;

            //int deger = int.Parse(Console.ReadLine());
            //for (int i = 0; i < deger; i++)
            //{
            //    sonuc = son + baslangic;
            //    Console.Write($"-{baslangic}-");
            //    baslangic = son;
            //    son = sonuc;
            //}
            //for (int i = 5; i >0; i--)
            //{
            //    for (int j = 0; j < 5; j++)
            //    {

            //    Console.WriteLine(new string(' ' ,j));
            //    Console.Write(new string('*',i));
            //    }

            //}
            /*
             *   *
             *  ***
             * *****
             *  ***
             *   *
             */

            //int taban = int.Parse(Console.ReadLine());

            //int ust = int.Parse(Console.ReadLine());

            //int sonuc = 1;

            //for (int i = 0; i < ust; i++)
            //{
            //     sonuc *= taban;

            //}
            //Console.WriteLine(sonuc);
            //for (int i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine($"{i}. ürünün fiyatını giriniz");

            //    double fiyat = Convert.ToDouble(Console.ReadLine());
            //    if (fiyat >= 2500)
            //    {
            //        fiyat = (fiyat * 0.8);
            //    }
            //    else if (fiyat >= 1000)
            //    {
            //        fiyat = (fiyat * 0.9);

            //    }
            //    else
            //    {
            //        fiyat = fiyat;

            //    }
            //    Console.WriteLine(fiyat);


            //}


            //double  giderler = 0, gelirler = 0;

            //for (int i = 1; i < 8; i++)
            //{                
            //    Console.Write($"{i}. gün giderler: ");
            //    giderler += Convert.ToDouble(Console.ReadLine());
            //    Console.Write($"{i}. gün gelirler: ");
            //    gelirler += Convert.ToDouble(Console.ReadLine());
            //}

            //Console.WriteLine($"toplam gelirimiz : {gelirler}");
            //Console.WriteLine($"toplam giderimiz : {giderler}");
            //Console.WriteLine($"toplam kar veya zararımız : {gelirler - giderler}");

            //decimal a6_sedan_fiyat = 3606560 ;

            //for (int ay = 0; ay < 12; ay++)
            //{
            //    decimal odenen_taksit = 0;
            //        Console.WriteLine($"kalan borç {a6_sedan_fiyat}");
            //        Console.Write("ne kadar ödeme yapacaksınız: ");
            //        odenen_taksit += Convert.ToDecimal(Console.ReadLine());
            //        if (a6_sedan_fiyat<odenen_taksit)

            //        {
            //            Console.WriteLine("kalan borçtan fazlasını ödeyemezsiniz");
            //        }
            //        else
            //        {
            //        a6_sedan_fiyat -= odenen_taksit;

            //        }

            //}

            //int[] notlar = { 70, 80, 90, 100, 11 };
            //for (int i = 0; i < notlar.Length; i++)
            //{
            //    for (int j = 0; j < notlar.Length - 1; j++)
            //    {
            //        if (notlar[j] > notlar[j + 1])
            //        {
            //            int gecici = notlar[j];
            //            notlar[j] = notlar[j + 1];
            //            notlar[j + 1] = gecici;

            //        }
            //    }

            //}

            //for (int i = 0; i < notlar.Length; i++)
            //{
            //    Console.WriteLine(notlar[i]);
            //}

            //string[] kulllaniciBilgileri =
            //{
            //    "sefasekerr-Pekmez123",
            //    "sefasekerr-Pekmez123",
            //    "sefasekerr-Pekmez123",
            //    "ahmet-ceviz123",
            //    "sefasekerr-Pekmez123"
            //};

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write("kullanıcı adınızı girin: ");
            //    string kullanici_adi = Console.ReadLine();
            //    Console.Write("kullanıcı şifrenizi girin: ");
            //    string kullanici_sifre = Console.ReadLine();

            //    bool dogrumu = false;
            //    foreach (var kullanici in kulllaniciBilgileri)
            //    {
            //        string[] adsifre = kullanici.Split('-');

            //        if (kullanici_adi == adsifre[0] && kullanici_sifre == adsifre[1])
            //        {
            //            dogrumu = true;
            //            break;
            //        }
            //    }
            //    if (dogrumu)
            //    {
            //        Console.WriteLine("doğru");
            //        break;
            //    }
            //    else
            //    {
            //        Console.WriteLine("yanlış");
            //    }
            //}

            //int toplam = 0;
            //int deger = 1;
            //while (!(deger == 0))
            //{
            //    Console.Write("sayı giriniz: ");
            //    deger = Convert.ToInt32(Console.ReadLine());
            //    toplam += deger;
            //Console.WriteLine(toplam);
            //}
            string username = "sefasekerr", password = "5753";
            double bakiye = 16000.15;
            double ek_hesap = 110300.15;
            string kullanıcı_bilgiler = "sefa şeker";
            List<string> hareketler = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("kullanıcı adınızı giriniz: ");
                string kullanici_giris = Console.ReadLine();
                Console.WriteLine("şifre giriniz: ");
                string pass_giris = Console.ReadLine();

                if (kullanici_giris == username && pass_giris == password)
                {
                    bool durum = true;
                    while (durum)
                    {

                        Console.WriteLine("---Sefa Bankasına Hoşgeldiniz----");
                        Console.WriteLine($"hoşgeldiniz {kullanıcı_bilgiler}");
                        Console.WriteLine("1-bakiye görüntüle");
                        Console.WriteLine("2-para çek");
                        Console.WriteLine("3-para yatır");
                        Console.WriteLine("4-son hareketler");

                        Console.WriteLine("5-çıkış yapın ");

                        int islem = Convert.ToInt32(Console.ReadLine());

                        switch (islem)
                        {

                            case 1:
                                Console.WriteLine($"sayın {kullanıcı_bilgiler} {bakiye} bakiyeniz {ek_hesap} ek hesap limitiniz bulunmakta");
                                hareketler.Add("bakiye görüntülndi");
                                break;
                            case 2:
                                Console.WriteLine("çekmek istediğiniz tutarı giriniz: ");
                                double tutar = Convert.ToDouble(Console.ReadLine());
                                if (tutar > (bakiye + ek_hesap))
                                {
                                    Console.WriteLine("çekmek istediğiniz tutar kullanabileceğiniz limitten fazla düzgün bir sayı giriniz");
                                }
                                else if (tutar > bakiye)
                                {
                                    Console.WriteLine("çekmek istediğiniz tutar bakiyeden büyük ek hesap kullanılsın mı ? ");
                                    string sonuc = Console.ReadLine();
                                    if (sonuc == "e")
                                    {
                                        bakiye = 0;
                                        tutar -= bakiye;
                                        ek_hesap -= tutar;
                                        Console.WriteLine($"sayın {kullanıcı_bilgiler} {bakiye} bakiyeniz {ek_hesap} ek hesap limitiniz bulunmakta");
                                        hareketler.Add($"para çekildi {-tutar}");


                                    }
                                    else if (sonuc == "h")
                                    {
                                        Console.WriteLine($"çekebileceğiniz tutar {bakiye} bu kadar veriliyor...");
                                        bakiye = 0;
                                        Console.WriteLine($"sayın {kullanıcı_bilgiler} {bakiye} bakiyeniz {ek_hesap} ek hesap limitiniz bulunmakta");
                                        hareketler.Add($"para çekildi {-tutar}");


                                    }
                                }
                                else
                                {
                                    bakiye -= tutar;
                                    Console.WriteLine($"sayın {kullanıcı_bilgiler} {bakiye} bakiyeniz {ek_hesap} ek hesap limitiniz bulunmakta");
                                    hareketler.Add($"para çekildi {-tutar}");
                                }


                                break;
                            case 3:
                                Console.WriteLine("ne kadar yatıracaksınız: ");
                                double yatirmak_tutar = Convert.ToDouble(Console.ReadLine());
                                bakiye += yatirmak_tutar;
                                Console.WriteLine($"sayın {kullanıcı_bilgiler} {bakiye} bakiyeniz {ek_hesap} ek hesap limitiniz bulunmakta");
                                hareketler.Add($"para yatırıldı {+yatirmak_tutar}");


                                break;
                            case 4:
                                foreach (var item in hareketler)
                                {
                                    Console.WriteLine(item);
                                }
                                break;
                            case 5:
                                Console.WriteLine("güle güle ");
                                hareketler.Add("bakiye görüntülndi");

                                durum = false;
                                break;


                        }
                    }
                    break;

                }
                else
                {
                    Console.WriteLine("hatalı giriş yaptınız");
                }
            }




        }
    }
}
