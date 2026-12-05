# Pertemuan 12 – Menu dan MDI Form

## Pendahuluan

Aplikasi desktop yang memiliki banyak fitur membutuhkan sistem navigasi yang baik. Dalam Windows Forms, MenuStrip dan MDI Form dapat digunakan untuk mengatur navigasi serta mengelola beberapa form dalam satu aplikasi.

## MenuStrip

MenuStrip merupakan komponen yang digunakan untuk membuat menu navigasi pada bagian atas aplikasi.

Contoh struktur menu:

- File
  - Baru
  - Simpan
  - Keluar
- Data
  - Data Mahasiswa
  - Data Dosen
- Bantuan
  - Tentang Aplikasi

Setiap menu dapat diberikan event Click untuk menjalankan suatu perintah.

```vb
Private Sub mnuKeluar_Click(sender As Object,
    e As EventArgs) Handles mnuKeluar.Click

    Application.Exit()

End Sub
```

## ContextMenuStrip

ContextMenuStrip merupakan menu yang biasanya ditampilkan ketika pengguna menekan tombol klik kanan pada suatu komponen.

Contoh penggunaannya adalah untuk menyediakan pilihan tambah, ubah, atau hapus data.

## Pengertian MDI Form

Multiple Document Interface (MDI) merupakan konsep antarmuka yang memungkinkan beberapa form ditampilkan dalam satu form utama.

MDI terdiri dari dua bagian:

- MDI Parent: form utama yang menjadi tempat bagi form lainnya.
- MDI Child: form yang ditampilkan di dalam form utama.

## Membuat MDI Parent

Untuk menjadikan suatu form sebagai MDI Parent, properti IsMdiContainer diatur menjadi True.

Pengaturan tersebut dapat dilakukan melalui Properties atau kode berikut:

```vb
Me.IsMdiContainer = True
```

## Menampilkan MDI Child

```vb
Private Sub mnuMahasiswa_Click(sender As Object,
    e As EventArgs) Handles mnuMahasiswa.Click

    Dim formMahasiswa As New FrmMahasiswa()

    formMahasiswa.MdiParent = Me
    formMahasiswa.Show()

End Sub
```

Ketika menu Data Mahasiswa dipilih, FrmMahasiswa akan ditampilkan di dalam form utama.

## Pengaturan Tampilan MDI

VB.NET menyediakan beberapa pilihan untuk mengatur posisi MDI Child.

```vb
Me.LayoutMdi(MdiLayout.Cascade)
```

Jenis pengaturan yang tersedia antara lain:

- Cascade: menampilkan form secara bertumpuk.
- TileHorizontal: menyusun form secara horizontal.
- TileVertical: menyusun form secara vertikal.
- ArrangeIcons: mengatur posisi ikon form yang diminimalkan.

## Manfaat Menu dan MDI Form

MenuStrip mempermudah pengguna berpindah antarfitur, sedangkan MDI Form memungkinkan beberapa form dikelola dalam satu jendela utama.

Kedua komponen tersebut dapat diterapkan pada aplikasi pengelolaan mahasiswa, inventaris, perpustakaan, dan sistem informasi lainnya.

## Kesimpulan

MenuStrip dan MDI Form membantu membangun aplikasi desktop yang memiliki navigasi terstruktur. Pengguna dapat mengakses berbagai fitur dan membuka beberapa form melalui satu jendela utama.
