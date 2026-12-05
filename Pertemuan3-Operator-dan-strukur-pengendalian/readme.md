# Pertemuan 3 – Operator dan Struktur Pengendalian

## Pengertian Operator

Operator merupakan simbol atau kata kunci yang digunakan untuk melakukan operasi terhadap suatu nilai atau variabel. Operator dapat digunakan untuk melakukan perhitungan, perbandingan, dan pengujian kondisi.

## Jenis-Jenis Operator

### Operator Aritmatika

| Operator | Keterangan |
|---|---|
| + | Penjumlahan |
| - | Pengurangan |
| * | Perkalian |
| / | Pembagian |
| \ | Pembagian bilangan bulat |
| Mod | Sisa pembagian |
| ^ | Perpangkatan |

Contoh:

```vb
Dim a As Integer = 10
Dim b As Integer = 3

Dim hasil As Integer = a Mod b
MessageBox.Show(hasil.ToString())
```

Hasil dari operasi tersebut adalah 1.

### Operator Perbandingan

Operator perbandingan digunakan untuk membandingkan dua nilai dan menghasilkan nilai Boolean, yaitu True atau False.

Operator yang digunakan antara lain =, <>, >, <, >=, dan <=.

### Operator Logika

- And: bernilai True jika kedua kondisi benar.
- Or: bernilai True jika salah satu kondisi benar.
- Not: membalikkan nilai suatu kondisi.
- AndAlso: tidak mengevaluasi kondisi kedua jika kondisi pertama False.
- OrElse: tidak mengevaluasi kondisi kedua jika kondisi pertama True.

## Struktur Pengendalian

Struktur pengendalian digunakan untuk menentukan alur program berdasarkan kondisi tertentu.

### If Else

```vb
Dim nilai As Integer = 80

If nilai >= 75 Then
    MessageBox.Show("Lulus")
Else
    MessageBox.Show("Tidak Lulus")
End If
```

### Select Case

```vb
Dim nilai As Integer = 85

Select Case nilai
    Case 90 To 100
        MessageBox.Show("A")
    Case 80 To 89
        MessageBox.Show("B")
    Case 70 To 79
        MessageBox.Show("C")
    Case Else
        MessageBox.Show("D")
End Select
```

## Kesimpulan

Operator digunakan untuk mengolah dan membandingkan data, sedangkan struktur pengendalian digunakan untuk menentukan keputusan program. Kedua konsep ini menjadi dasar dalam membangun logika aplikasi.
