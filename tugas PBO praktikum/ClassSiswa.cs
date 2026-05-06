namespace tugas_PBO_praktikum
{
    class Siswa : Orang
    {
        public string Kelas { get; set; }
        public Siswa(string nama, int umur, string kelas) : base(nama, umur)
        {
            Kelas = kelas;
        }
        public void Belajar()
        {
            Console.WriteLine($"{Nama} sedang belajar di kelas {Kelas}.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (Siswa) sedang belajar dan mengerjakan tugas.");
        }
    }
}
