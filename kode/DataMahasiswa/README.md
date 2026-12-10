# Sistem Data Mahasiswa (Console .NET 8)

Aplikasi terminal sederhana untuk menambah, menampilkan, mencari, dan menghapus data mahasiswa.

## Menjalankan
- **Visual Studio 2022**: buka `DataMahasiswa.sln`, tekan F5.
- **Terminal**: dari folder ini jalankan
  ```
  dotnet run --project DataMahasiswa
  ```
Butuh .NET 8 SDK. Tidak memakai package tambahan.

## Isi project
- `Mahasiswa.cs`  : class data mahasiswa (NIM, Nama, Prodi, IPK)
- `Program.cs`    : menu utama dan logika Tambah / Tampilkan / Cari / Hapus
- `Tampilan.cs`   : bantuan tampilan terminal (judul berbingkai, pesan berwarna, input)

Data disimpan di memori (List) dan hilang saat program ditutup.
Program diawali 3 data contoh; hapus pemanggilan `IsiDataContoh()` di `Main` jika ingin mulai kosong.
