# Pertemuan 5 – Modul, Fungsi, dan Array

## Pendahuluan

Dalam pengembangan aplikasi, kode program perlu disusun dengan baik agar mudah dibaca, digunakan kembali, dan dikembangkan. VB.NET menyediakan Module, Sub, Function, dan Array untuk membantu pengorganisasian kode serta pengolahan data.

## Module

Module merupakan tempat untuk menyimpan variabel, prosedur, atau fungsi yang dapat digunakan oleh bagian lain dalam program.

```vb
Module ModProgram

    Public Sub TampilPesan()
        MessageBox.Show("Selamat datang!")
    End Sub

End Module
```

Prosedur tersebut dapat dipanggil dari Form menggunakan:

```vb
TampilPesan()
```

## Sub

Sub merupakan prosedur yang menjalankan suatu perintah tanpa mengembalikan nilai.

```vb
Private Sub BersihkanForm()
    txtNama.Clear()
    txtNama.Focus()
End Sub
```

Penggunaan Sub membantu menghindari penulisan kode yang sama secara berulang.

## Function

Function merupakan prosedur yang menjalankan suatu proses dan mengembalikan nilai.

```vb
Private Function HitungTotal(harga As Integer,
    jumlah As Integer) As Integer

    Return harga * jumlah

End Function
```

Contoh pemanggilan:

```vb
Dim total As Integer = HitungTotal(5000, 3)
MessageBox.Show(total.ToString())
```

Hasil perhitungan tersebut adalah 15000.

## Array

Array merupakan kumpulan data dengan tipe yang sama dan dapat diakses melalui indeks. Indeks array pada VB.NET dimulai dari 0.

```vb
Dim nama() As String = {"Andi", "Budi", "Sinta"}

MessageBox.Show(nama(0))
```

Hasilnya adalah Andi.

Array juga dapat ditampilkan menggunakan perulangan.

```vb
For Each item As String In nama
    lstData.Items.Add(item)
Next
```

## Perbedaan Sub dan Function

| Sub | Function |
|---|---|
| Tidak mengembalikan nilai | Mengembalikan nilai |
| Digunakan untuk menjalankan tindakan | Digunakan untuk menghasilkan suatu nilai |
| Tidak memiliki tipe nilai kembali | Memiliki tipe nilai kembali |

## Kesimpulan

Module, Sub, dan Function membantu membuat struktur program lebih terorganisasi. Array digunakan untuk menyimpan dan mengolah sekumpulan data dengan tipe yang sama.
