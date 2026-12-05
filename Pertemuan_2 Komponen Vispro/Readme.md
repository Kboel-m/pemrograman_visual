# Pertemuan 2 – Komponen Pemrograman Visual

## Pendahuluan

Dalam pembuatan aplikasi Windows Forms, terdapat berbagai komponen visual yang digunakan untuk membangun antarmuka pengguna. Setiap komponen memiliki fungsi, properti, dan event yang berbeda.

## Jenis-Jenis Komponen Visual

| Komponen | Fungsi |
|---|---|
| Label | Menampilkan teks atau informasi |
| TextBox | Menerima input teks dari pengguna |
| Button | Menjalankan suatu perintah |
| ComboBox | Menampilkan daftar pilihan |
| ListBox | Menampilkan kumpulan data |
| CheckBox | Memilih satu atau beberapa pilihan |
| RadioButton | Memilih satu pilihan dalam kelompok |
| PictureBox | Menampilkan gambar |
| DateTimePicker | Memilih tanggal dan waktu |
| GroupBox | Mengelompokkan komponen |

## Property, Method, dan Event

### Property

Property merupakan karakteristik dari suatu komponen, seperti:

- Name: nama komponen dalam program.
- Text: teks yang ditampilkan.
- Enabled: menentukan apakah komponen dapat digunakan.
- Visible: menentukan apakah komponen ditampilkan.
- Font: mengatur jenis dan ukuran tulisan.

### Method

Method merupakan tindakan yang dapat dilakukan oleh suatu komponen.

Contoh:

```vb
txtNama.Clear()
txtNama.Focus()
```

### Event

Event merupakan kejadian yang memicu suatu kode untuk dijalankan, seperti Click, Load, dan TextChanged.

## Contoh Penggunaan Komponen

```vb
Private Sub btnTampil_Click(sender As Object,
    e As EventArgs) Handles btnTampil.Click

    lblHasil.Text = "Selamat datang, " & txtNama.Text

End Sub
```

Program mengambil nama dari TextBox dan menampilkan hasilnya melalui Label ketika Button ditekan.

## Kesimpulan

Komponen visual merupakan bagian penting dalam pembuatan aplikasi Windows Forms. Penggunaan komponen yang tepat dapat membuat aplikasi lebih mudah digunakan dan membantu pengguna berinteraksi dengan program.
