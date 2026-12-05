# Aplikasi Data Karyawan (Ulangan WinForms)

Projek latihan/ulangan C# WinForms untuk pengelolaan data karyawan berbasis kelas objek Karyawan.

## Fitur Utama
- **Input & Daftar Karyawan:** Pencatatan informasi karyawan melalui Form1.
- **Pemodelan Objek Karyawan:** Definisi atribut karyawan di Class1.cs.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** In-Memory List
- **Autentikasi & Tools:** Visual Studio

## Struktur Projek
```text
ulangan11/
├── Class1.cs                   # Kelas Karyawan
├── Form1.cs                    # Antarmuka pengelolaan karyawan
├── Program.cs
└── ulangan11.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
