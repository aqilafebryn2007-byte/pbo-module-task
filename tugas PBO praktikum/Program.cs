using System;
using System.Collections.Generic;

namespace tugas_PBO_praktikum
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== SISTEM SEKOLAH ==========\n");

            Sekolah sekolah = new Sekolah();

            SiswaSD qila = new SiswaSD("qila", 9, "3A");
            SiswaSMA reta = new SiswaSMA("reta", 17, "XII IPA 1");
            GuruMatematika pakPuji = new GuruMatematika("Pak Puji", 40);
            GuruBahasa buWidya = new GuruBahasa("Bu Widya", 35);

            sekolah.TambahOrang(qila);
            sekolah.TambahOrang(reta);
            sekolah.TambahOrang(pakPuji);
            sekolah.TambahOrang(buWidya);

            sekolah.DaftarOrang();

            Console.WriteLine("\n===== SOAL 1: Aktivitas() pada Guru dan Siswa =====");
            pakPuji.Aktivitas();
            buWidya.Aktivitas();
            qila.Aktivitas();
            reta.Aktivitas();

            Console.WriteLine("\n===== SOAL 2: MengajarHitung() pada GuruMatematika =====");
            pakPuji.MengajarHitung();

            Console.WriteLine("\n===== SOAL 3: Informasi Lengkap GuruMatematika =====");
            pakPuji.InfoOrang();
            Console.WriteLine($"Mata Pelajaran: {pakPuji.MataPelajaran}");

            Console.WriteLine("\n===== SOAL 4: UjianNasional() pada SiswaSMA =====");
            reta.UjianNasional();

            Console.WriteLine("\n===== SOAL 5: Polymorphism dengan variabel bertipe Orang =====");
            Orang seseorang = new SiswaSD("Febryn", 8, "2B");
            seseorang.Aktivitas();

            Console.WriteLine("\n========== SELESAI ==========");
        }
    }
}
