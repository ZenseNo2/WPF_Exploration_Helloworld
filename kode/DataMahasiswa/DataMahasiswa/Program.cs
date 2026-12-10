using System;
using System.Collections.Generic;
using System.Globalization;

namespace DataMahasiswa
{
    class Program
    {
        // List untuk menyimpan data mahasiswa
        static List<Mahasiswa> daftarMahasiswa = new List<Mahasiswa>();

        static void Main(string[] args)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Title = "Sistem Data Mahasiswa";
            }

            // Data awal agar menu "Tampilkan" langsung berisi contoh.
            // Hapus atau beri komentar baris ini jika ingin mulai dari data kosong.
            IsiDataContoh();

            int pilihan;

            do
            {
                TampilkanMenu();

                string input = Tampilan.Input("Pilihan [1-5]");

                if (!int.TryParse(input, out pilihan))
                {
                    pilihan = 0;
                }

                switch (pilihan)
                {
                    case 1:
                        TambahMahasiswa();
                        break;

                    case 2:
                        TampilkanMahasiswa();
                        break;

                    case 3:
                        CariMahasiswa();
                        break;

                    case 4:
                        HapusMahasiswa();
                        break;

                    case 5:
                        Console.WriteLine();
                        Tampilan.Sukses("Terima kasih telah menggunakan program.");
                        Console.WriteLine();
                        break;

                    default:
                        Console.WriteLine();
                        Tampilan.Gagal("Pilihan tidak tersedia! Masukkan angka 1 sampai 5.");
                        break;
                }

                if (pilihan != 5)
                {
                    Tampilan.TungguEnter();
                }

            } while (pilihan != 5);
        }


        // =========================================
        // METHOD MENAMPILKAN MENU
        // =========================================

        static void TampilkanMenu()
        {
            Tampilan.Judul("Sistem Data Mahasiswa");

            Tampilan.Info("Jumlah data saat ini: " + daftarMahasiswa.Count + " mahasiswa");
            Console.WriteLine();

            Console.WriteLine("  [1]  Tambah Mahasiswa");
            Console.WriteLine("  [2]  Tampilkan Mahasiswa");
            Console.WriteLine("  [3]  Cari Mahasiswa");
            Console.WriteLine("  [4]  Hapus Mahasiswa");
            Console.WriteLine("  [5]  Keluar");

            Console.WriteLine();
            Tampilan.Garis();
        }


        // =========================================
        // METHOD TAMBAH MAHASISWA
        // =========================================

        static void TambahMahasiswa()
        {
            Tampilan.Judul("Tambah Mahasiswa");

            string nim;
            while (true)
            {
                nim = Tampilan.InputWajib("NIM");

                // NIM harus unik, tidak boleh sama dengan data yang sudah ada
                if (CariBerdasarkanNIM(nim) == null)
                {
                    break;
                }
                Tampilan.Gagal("NIM " + nim + " sudah terdaftar. Gunakan NIM lain.");
            }

            string nama = Tampilan.InputWajib("Nama");
            string prodi = Tampilan.InputWajib("Program Studi");

            double ipk;

            while (true)
            {
                string inputIpk = Tampilan.Input("IPK (0 - 4)");

                // Menerima titik maupun koma sebagai pemisah desimal (3.75 atau 3,75)
                if (double.TryParse(
                        inputIpk.Replace(',', '.'),
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out ipk))
                {
                    if (ipk >= 0 && ipk <= 4)
                    {
                        break;
                    }
                }

                Tampilan.Gagal("IPK harus berupa angka 0 - 4, contoh 3.75");
            }

            Mahasiswa mahasiswa =
                new Mahasiswa(
                    nim,
                    nama,
                    prodi,
                    ipk
                );

            daftarMahasiswa.Add(mahasiswa);

            Console.WriteLine();
            Tampilan.Sukses("Data mahasiswa " + nama + " berhasil ditambahkan.");
        }


        // =========================================
        // METHOD MENAMPILKAN DATA
        // =========================================

        static void TampilkanMahasiswa()
        {
            Tampilan.Judul("Daftar Mahasiswa");

            if (daftarMahasiswa.Count == 0)
            {
                Tampilan.Info("Belum ada data mahasiswa. Tambahkan lewat menu [1].");
                return;
            }

            // Header tabel
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(
                "  {0,-4}{1,-12}{2,-24}{3,-20}{4,5}",
                "No",
                "NIM",
                "Nama",
                "Prodi",
                "IPK"
            );
            Console.ResetColor();

            Tampilan.Garis();

            // Isi tabel
            int nomor = 1;
            double totalIpk = 0;

            foreach (Mahasiswa m in daftarMahasiswa)
            {
                Console.WriteLine(
                    "  {0,-4}{1,-12}{2,-24}{3,-20}{4,5}",
                    nomor + ".",
                    Tampilan.Potong(m.NIM, 11),
                    Tampilan.Potong(m.Nama, 23),
                    Tampilan.Potong(m.Prodi, 19),
                    m.IPK.ToString("F2", CultureInfo.InvariantCulture)
                );

                totalIpk += m.IPK;
                nomor++;
            }

            Tampilan.Garis();

            // Ringkasan di bawah tabel
            double rataRata = totalIpk / daftarMahasiswa.Count;
            Tampilan.Info(
                "Total: " + daftarMahasiswa.Count + " mahasiswa" +
                "   |   Rata-rata IPK: " + rataRata.ToString("F2", CultureInfo.InvariantCulture)
            );
        }


        // =========================================
        // METHOD MENCARI MAHASISWA
        // =========================================

        static void CariMahasiswa()
        {
            Tampilan.Judul("Cari Mahasiswa");

            string nimCari = Tampilan.InputWajib("Masukkan NIM");

            Mahasiswa? mahasiswaDitemukan = CariBerdasarkanNIM(nimCari);

            Console.WriteLine();

            if (mahasiswaDitemukan != null)
            {
                Tampilan.Sukses("Data ditemukan!");
                Console.WriteLine();
                TampilkanDetail(mahasiswaDitemukan);
            }
            else
            {
                Tampilan.Gagal("Mahasiswa dengan NIM " + nimCari + " tidak ditemukan.");
            }
        }


        // =========================================
        // METHOD MENGHAPUS MAHASISWA
        // =========================================

        static void HapusMahasiswa()
        {
            Tampilan.Judul("Hapus Mahasiswa");

            string nimHapus = Tampilan.InputWajib("Masukkan NIM");

            Mahasiswa? mahasiswaDitemukan = CariBerdasarkanNIM(nimHapus);

            Console.WriteLine();

            if (mahasiswaDitemukan == null)
            {
                Tampilan.Gagal("Data mahasiswa dengan NIM " + nimHapus + " tidak ditemukan.");
                return;
            }

            // Tampilkan dulu datanya, lalu minta konfirmasi sebelum menghapus
            TampilkanDetail(mahasiswaDitemukan);
            Console.WriteLine();

            string jawaban = Tampilan.Input("Yakin hapus? (y/n)");

            Console.WriteLine();

            if (jawaban.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                daftarMahasiswa.Remove(mahasiswaDitemukan);
                Tampilan.Sukses("Data mahasiswa berhasil dihapus.");
            }
            else
            {
                Tampilan.Info("Penghapusan dibatalkan.");
            }
        }


        // =========================================
        // METHOD BANTU
        // =========================================

        // Mencari mahasiswa berdasarkan NIM (tidak membedakan huruf besar/kecil).
        // Dipakai oleh menu Tambah (cek NIM ganda), Cari, dan Hapus.
        static Mahasiswa? CariBerdasarkanNIM(string nim)
        {
            foreach (Mahasiswa m in daftarMahasiswa)
            {
                if (m.NIM.Equals(
                        nim,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return m;
                }
            }

            return null;
        }

        static void TampilkanDetail(Mahasiswa m)
        {
            Tampilan.Garis();
            Tampilan.Detail("NIM", m.NIM);
            Tampilan.Detail("Nama", m.Nama);
            Tampilan.Detail("Program Studi", m.Prodi);
            Tampilan.Detail("IPK", m.IPK.ToString("F2", CultureInfo.InvariantCulture));
            Tampilan.Garis();
        }

        static void IsiDataContoh()
        {
            daftarMahasiswa.Add(new Mahasiswa("23001", "Budi Santoso", "Informatika", 3.45));
            daftarMahasiswa.Add(new Mahasiswa("23002", "Siti Aminah", "Sistem Informasi", 3.78));
            daftarMahasiswa.Add(new Mahasiswa("23003", "Andi Wijaya", "Informatika", 3.12));
        }
    }
}
