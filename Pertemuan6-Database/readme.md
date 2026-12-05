# Pertemuan 6 – Database

## Pengertian Database

Database merupakan kumpulan data yang disimpan secara terstruktur sehingga dapat diakses, dikelola, dan diperbarui dengan mudah.

Dalam aplikasi VB.NET, database digunakan agar data yang dimasukkan oleh pengguna dapat disimpan secara permanen dan digunakan kembali ketika aplikasi dijalankan.

## Komponen Database

- Table: tempat penyimpanan data.
- Field: kolom yang berisi atribut data.
- Record: baris yang berisi satu kesatuan data.
- Primary Key: identitas unik setiap record.
- Foreign Key: atribut yang menghubungkan satu tabel dengan tabel lainnya.

## Operasi CRUD

CRUD merupakan empat operasi dasar dalam pengelolaan database.

| Operasi | Fungsi | Perintah SQL |
|---|---|---|
| Create | Menambahkan data | INSERT |
| Read | Menampilkan data | SELECT |
| Update | Memperbarui data | UPDATE |
| Delete | Menghapus data | DELETE |

## Koneksi Database dengan VB.NET

ADO.NET merupakan teknologi yang dapat digunakan untuk menghubungkan aplikasi .NET dengan database.

Beberapa komponen yang umum digunakan adalah:

- Connection: membuka koneksi database.
- Command: menjalankan perintah SQL.
- DataReader: membaca hasil query.
- DataAdapter: mengambil dan mengirim data.
- DataTable: menyimpan data dalam bentuk tabel di memori.

## Contoh Perintah SQL

Menambahkan data:

```sql
INSERT INTO Mahasiswa (NIM, Nama)
VALUES ('241712023', 'Kabul Manik');
```

Menampilkan data:

```sql
SELECT * FROM Mahasiswa;
```

Memperbarui data:

```sql
UPDATE Mahasiswa
SET Nama = 'Kabul Manik'
WHERE NIM = '241712023';
```

Menghapus data:

```sql
DELETE FROM Mahasiswa
WHERE NIM = '241712023';
```

## Alur Penggunaan Database

1. Membuat database dan tabel.
2. Membuat koneksi dari aplikasi.
3. Menerima input dari pengguna.
4. Melakukan validasi data.
5. Menjalankan perintah SQL.
6. Menampilkan hasil pengolahan data.
7. Menutup koneksi database.

Dalam penerapannya, parameterized query sebaiknya digunakan untuk menghindari SQL Injection dan menangani input pengguna dengan lebih aman.

## Kesimpulan

Database membantu aplikasi menyimpan dan mengelola data secara permanen. Dengan menghubungkan VB.NET dan database, aplikasi dapat melakukan operasi penambahan, pencarian, perubahan, dan penghapusan data.
