namespace tugas_PBO_praktikum
{
    class Sekolah
    {
        private List<Orang> daftarOrang = new List<Orang>();

        public void TambahOrang(Orang orang)
        {
            daftarOrang.Add(orang);
            Console.WriteLine($"{orang.Nama} berhasil ditambahkan ke sekolah.");
        }

        public void DaftarOrang()
        {
            Console.WriteLine("\n===== DAFTAR SEMUA ORANG DI SEKOLAH =====");
            foreach (var orang in daftarOrang)
            {
                orang.InfoOrang();
                orang.Aktivitas(); // Polymorphism: setiap objek panggil Aktivitas() miliknya sendiri
                Console.WriteLine("---");
            }
        }
    }

}
