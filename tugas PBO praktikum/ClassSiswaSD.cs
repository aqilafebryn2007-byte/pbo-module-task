namespace tugas_PBO_praktikum
{
    class SiswaSD : Siswa
    {
        public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas) { }
        public void Main()
        {
            Console.WriteLine($"{Nama} (SiswaSD) sedang bermain di lapangan.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (SiswaSD) sedang belajar membaca dan berhitung.");
        }
    }

}
