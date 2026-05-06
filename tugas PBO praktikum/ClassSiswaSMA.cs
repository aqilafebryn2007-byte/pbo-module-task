namespace tugas_PBO_praktikum
{
    class SiswaSMA : Siswa
    {
        public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas) { }
        public void UjianNasional()
        {
            Console.WriteLine($"{Nama} (SiswaSMA) sedang mengerjakan Ujian Nasional.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (SiswaSMA) sedang belajar untuk persiapan ujian.");
        }
    }
}
