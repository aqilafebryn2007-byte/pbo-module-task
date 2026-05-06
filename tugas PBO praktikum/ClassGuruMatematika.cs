namespace tugas_PBO_praktikum
{
    class GuruMatematika : Guru
    {
        public GuruMatematika(string nama, int umur) : base(nama, umur, "Matematika") { }
        public void MengajarHitung()
        {
            Console.WriteLine($"{Nama} (GuruMatematika) sedang mengajarkan cara berhitung dan rumus matematika.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} (GuruMatematika) sedang membuat soal latihan matematika.");
        }
    }
}
