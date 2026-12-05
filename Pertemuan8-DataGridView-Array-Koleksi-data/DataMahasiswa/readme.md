# Pertemuan 8 – DataGridView, Array, dan Koleksi Data

## Pendahuluan

Aplikasi sering kali membutuhkan pengolahan data dalam jumlah banyak. VB.NET menyediakan array dan berbagai jenis koleksi untuk menyimpan data, serta DataGridView untuk menampilkannya dalam bentuk tabel.

## DataGridView

DataGridView merupakan komponen Windows Forms yang digunakan untuk menampilkan data dalam bentuk baris dan kolom.

Komponen ini dapat digunakan untuk:

- Menampilkan daftar data.
- Memilih data tertentu.
- Menambahkan dan menghapus baris.
- Menghubungkan tampilan dengan sumber data.

Contoh membuat kolom:

```vb
dgvMahasiswa.Columns.Add("NIM", "NIM")
dgvMahasiswa.Columns.Add("Nama", "Nama Mahasiswa")
```

Contoh menambahkan data:

```vb
dgvMahasiswa.Rows.Add("241712023", "Kabul Manik")
```

## Array

Array digunakan untuk menyimpan sejumlah data dengan tipe yang sama. Jumlah elemennya ditentukan ketika array dibuat.

```vb
Dim nilai() As Integer = {80, 85, 90}

For Each item As Integer In nilai
    lstData.Items.Add(item)
Next
```

## List

List(Of T) merupakan koleksi yang dapat bertambah atau berkurang sesuai kebutuhan.

```vb
Dim mahasiswa As New List(Of String)

mahasiswa.Add("Andi")
mahasiswa.Add("Budi")
mahasiswa.Add("Kabul")
mahasiswa.Remove("Budi")
```

## Dictionary

Dictionary merupakan koleksi yang menyimpan data dalam pasangan key dan value. Setiap key harus unik.

```vb
Dim mahasiswa As New Dictionary(Of String, String)

mahasiswa.Add("241712023", "Kabul Manik")

MessageBox.Show(mahasiswa("241712023"))
```

## Perbedaan Array dan List

| Array | List |
|---|---|
| Panjang tetap setelah dibuat | Jumlah elemen dapat berubah |
| Menggunakan indeks | Menggunakan indeks |
| Cocok untuk jumlah data yang diketahui | Cocok untuk data yang dinamis |

## Data Binding

Data binding merupakan proses menghubungkan suatu sumber data dengan komponen visual.

Contoh menggunakan DataTable:

```vb
Dim tabel As New System.Data.DataTable()

tabel.Columns.Add("NIM")
tabel.Columns.Add("Nama")

tabel.Rows.Add("241712023", "Kabul Manik")

dgvMahasiswa.DataSource = tabel
```

Data yang terdapat pada DataTable akan ditampilkan melalui DataGridView.

## Kesimpulan

Array dan koleksi digunakan untuk menyimpan serta mengolah data dalam program. DataGridView membantu menampilkan data tersebut secara terstruktur sehingga lebih mudah dibaca dan dikelola.
