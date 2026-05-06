namespace tugas_PBO_praktikum
{
    class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur) : base(nama, umur, "Bahasa Indonesia") { }
        public void MengajarBahasa()
        {
            Console.WriteLine($"{Nama} (GuruBahasa) sedang mengajarkan tata bahasa dan menulis.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (GuruBahasa) sedang mengoreksi karangan siswa.");
        }
    }
}
