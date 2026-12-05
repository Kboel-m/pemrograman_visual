# Pertemuan 1 – Pengenalan Pemrograman Visual

## Pengertian Pemrograman Visual

Pemrograman visual merupakan metode pemrograman yang memungkinkan pengembang membuat aplikasi dengan antarmuka grafis atau Graphical User Interface (GUI). Pengguna dapat berinteraksi dengan aplikasi melalui tombol, kotak teks, menu, dan komponen visual lainnya.

Pada praktikum ini, bahasa pemrograman yang digunakan adalah Visual Basic .NET (VB.NET) dengan Visual Studio sebagai lingkungan pengembangan aplikasi.

## Pengenalan VB.NET

Visual Basic .NET adalah bahasa pemrograman yang berjalan pada platform .NET. Bahasa ini memiliki sintaks yang relatif mudah dipahami dan dapat digunakan untuk membuat aplikasi desktop berbasis Windows Forms.

## Bagian-Bagian Visual Studio

- Toolbox: menyediakan berbagai komponen visual.
- Form Designer: digunakan untuk merancang tampilan aplikasi.
- Solution Explorer: menampilkan struktur proyek.
- Properties: digunakan untuk mengatur properti komponen.
- Code Editor: digunakan untuk menulis kode program.
- Error List: menampilkan kesalahan dan peringatan pada program.

## Event-Driven Programming

Pemrograman berbasis event merupakan konsep ketika suatu kode dijalankan berdasarkan tindakan pengguna, seperti menekan tombol atau mengubah isi kotak teks.

Contoh:

```vb
Private Sub btnTampil_Click(sender As Object,
    e As EventArgs) Handles btnTampil.Click

    MessageBox.Show("Hello World!")

End Sub
```

Kode tersebut menampilkan pesan ketika tombol ditekan.

## Kesimpulan

Pemrograman visual mempermudah pembuatan aplikasi dengan menggabungkan desain antarmuka dan logika program. Visual Studio dan VB.NET dapat digunakan untuk membangun aplikasi desktop yang interaktif.
