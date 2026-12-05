# Pertemuan 4 – Perulangan

## Pengertian Perulangan

Perulangan atau looping merupakan proses menjalankan suatu blok kode secara berulang. Dengan perulangan, programmer tidak perlu menuliskan perintah yang sama berkali-kali.

Perulangan dapat digunakan untuk menampilkan data, melakukan perhitungan, dan memproses sejumlah nilai secara otomatis.

## Jenis-Jenis Perulangan

### 1. For Next

Digunakan ketika jumlah pengulangan sudah diketahui.

```vb
For i As Integer = 1 To 5
    lstHasil.Items.Add(i)
Next
```

Program akan menampilkan angka 1 sampai 5 pada ListBox.

### 2. While

Digunakan selama kondisi yang diberikan bernilai True.

```vb
Dim i As Integer = 1

While i <= 5
    lstHasil.Items.Add(i)
    i += 1
End While
```

### 3. Do While

Digunakan untuk mengulangi suatu proses selama kondisi masih terpenuhi.

```vb
Dim i As Integer = 1

Do While i <= 5
    lstHasil.Items.Add(i)
    i += 1
Loop
```

### 4. For Each

Digunakan untuk mengakses setiap elemen dalam array atau koleksi data.

```vb
Dim buah() As String = {"Apel", "Mangga", "Jeruk"}

For Each item As String In buah
    lstHasil.Items.Add(item)
Next
```

## Exit dan Continue

Exit digunakan untuk menghentikan perulangan sebelum kondisi akhirnya tercapai. Continue digunakan untuk melewati proses pada satu iterasi dan melanjutkan ke iterasi berikutnya.

```vb
For i As Integer = 1 To 10

    If i = 5 Then
        Continue For
    End If

    lstHasil.Items.Add(i)

Next
```

Program akan menampilkan angka 1 sampai 10, kecuali angka 5.

## Manfaat Perulangan

- Mengurangi penulisan kode yang berulang.
- Mempermudah pengolahan data dalam jumlah banyak.
- Membuat program lebih ringkas.
- Membantu otomatisasi proses dalam aplikasi.

## Kesimpulan

Perulangan memungkinkan program menjalankan perintah secara otomatis dan berulang. Pemilihan jenis perulangan perlu disesuaikan dengan kondisi dan kebutuhan program.
