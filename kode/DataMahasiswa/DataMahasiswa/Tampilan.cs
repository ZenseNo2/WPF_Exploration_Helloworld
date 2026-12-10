using System;

namespace DataMahasiswa
{
    // Kumpulan method bantu untuk tampilan terminal:
    // judul berbingkai, pesan berwarna, dan input dengan label rapi.
    static class Tampilan
    {
        // Lebar semua bingkai (judul, garis, tabel)
        public const int Lebar = 68;

        public static void Bersihkan()
        {
            // Console.Clear() error jika output dialihkan ke file, jadi dicek dulu
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }

        // Judul halaman dalam bingkai, teks di tengah
        public static void Judul(string teks)
        {
            Bersihkan();

            string isi = teks.ToUpper();
            int kiri = (Lebar - 2 - isi.Length) / 2;
            int kanan = Lebar - 2 - isi.Length - kiri;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+" + new string('=', Lebar - 2) + "+");
            Console.WriteLine("|" + new string(' ', kiri) + isi + new string(' ', kanan) + "|");
            Console.WriteLine("+" + new string('=', Lebar - 2) + "+");
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void Garis(char karakter = '-')
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string(karakter, Lebar));
            Console.ResetColor();
        }

        public static void Sukses(string pesan)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  [OK] " + pesan);
            Console.ResetColor();
        }

        public static void Gagal(string pesan)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  [!]  " + pesan);
            Console.ResetColor();
        }

        public static void Info(string pesan)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + pesan);
            Console.ResetColor();
        }

        // Menampilkan label (mis. "NIM") lalu membaca input dari pengguna.
        // Jika input berakhir (Ctrl+Z di Windows / Ctrl+D di Linux), program ditutup
        // agar tidak terjebak mengulang pertanyaan yang sama terus-menerus.
        public static string Input(string label)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  " + label.PadRight(14) + ": ");
            Console.ResetColor();

            string? input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine();
                Environment.Exit(0);
            }
            return input.Trim();
        }

        // Input wajib diisi: diulang terus sampai tidak kosong
        public static string InputWajib(string label)
        {
            while (true)
            {
                string input = Input(label);
                if (input.Length > 0)
                {
                    return input;
                }
                Gagal(label + " tidak boleh kosong.");
            }
        }

        // Baris "Label : Nilai" untuk menampilkan detail satu mahasiswa
        public static void Detail(string label, string nilai)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  " + label.PadRight(14) + ": ");
            Console.ResetColor();
            Console.WriteLine(nilai);
        }

        public static void TungguEnter()
        {
            Console.WriteLine();
            Info("Tekan ENTER untuk kembali ke menu...");
            Console.ReadLine();
        }

        // Memotong teks yang terlalu panjang agar kolom tabel tetap lurus
        public static string Potong(string teks, int panjang)
        {
            return teks.Length <= panjang ? teks : teks.Substring(0, panjang - 2) + "..";
        }
    }
}
