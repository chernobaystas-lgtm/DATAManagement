using System;
using Lesson5TPH_TPT_TPC.Models;

class Program
{
    static void Main(string[] args)
    {
        using (MobileContext db = new MobileContext())
        {
            try
            {
                db.Devices.AddRange(
                    new Device
                    {
                        Name = "Apple Watch Ultra 2",
                        Company = "Apple",
                        Price = 36999
                    },
                    new Device
                    {
                        Name = "Sony WH-1000XM5",
                        Company = "Sony",
                        Price = 14999
                    },
                    new Device
                    {
                        Name = "Kindle Paperwhite 11",
                        Company = "Amazon",
                        Price = 7499
                    }
                );

                db.Phones.AddRange(
                    new Phone
                    {
                        Name = "Panasonic KX-TG1611UA Black",
                        Company = "Panasonic",
                        Price = 1199,
                        Phonenumber = "+380442345678"
                    },
                    new Phone
                    {
                        Name = "Gigaset A170 Duo",
                        Company = "Gigaset",
                        Price = 1799,
                        Phonenumber = "+380449876543"
                    },
                    new Phone
                    {
                        Name = "Philips D1601B/51",
                        Company = "Philips",
                        Price = 1099,
                        Phonenumber = "+380322112233"
                    },
                    new Phone
                    {
                        Name = "Nokia 3310 (2017)",
                        Company = "Nokia",
                        Price = 2199,
                        Phonenumber = "+380671234567"
                    }
                );

                db.Smarts.AddRange(
                    new Smartphone
                    {
                        Name = "Apple iPhone 16 Pro Max",
                        Company = "Apple",
                        Price = 72999,
                        OS = "iOS 18",
                        Phonenumber = "+380501112233"
                    },
                    new Smartphone
                    {
                        Name = "Samsung Galaxy S24 Ultra",
                        Company = "Samsung",
                        Price = 64999,
                        OS = "Android 14",
                        Phonenumber = "+380634445566"
                    },
                    new Smartphone
                    {
                        Name = "Google Pixel 9 Pro",
                        Company = "Google",
                        Price = 51999,
                        OS = "Android 15",
                        Phonenumber = "+380977778899"
                    },
                    new Smartphone
                    {
                        Name = "OnePlus 12",
                        Company = "OnePlus",
                        Price = 38999,
                        OS = "OxygenOS (Android)",
                        Phonenumber = "+380930001122"
                    }
                );

                db.SaveChanges();

                Console.WriteLine("\n--- ALL DEVICES  ---\n");
                foreach (Device d in db.Devices)
                {
                    Console.WriteLine(d);
                }

                Console.WriteLine("\n--- PHONES  ---\n");
                foreach (Phone ph in db.Phones)
                {
                    Console.WriteLine(ph);
                }

                Console.WriteLine("\n--- SMARTPHONES ---\n");
                foreach (Smartphone sp in db.Smarts)
                {
                    Console.WriteLine(sp);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}