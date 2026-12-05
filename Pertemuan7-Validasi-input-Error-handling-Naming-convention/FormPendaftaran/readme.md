# Pertemuan 7 – Validasi Input, Error Handling, dan Naming Convention

## Pendahuluan

Aplikasi yang baik tidak hanya memiliki tampilan yang menarik, tetapi juga mampu menangani kesalahan pengguna dan kesalahan saat program dijalankan. Hal tersebut dapat dilakukan melalui validasi input, error handling, dan penggunaan nama komponen yang konsisten.

## Validasi Input

Validasi input merupakan proses pemeriksaan data yang dimasukkan oleh pengguna sebelum data tersebut diproses.

Contoh validasi meliputi:

- Memastikan input tidak kosong.
- Memastikan input angka memiliki format yang benar.
- Memeriksa panjang karakter.
- Memastikan nilai berada dalam batas tertentu.
- Memeriksa kesesuaian format data.

Contoh validasi TextBox:

```vb
If String.IsNullOrWhiteSpace(txtNama.Text) Then
    MessageBox.Show("Nama wajib diisi!")
    txtNama.Focus()
    Exit Sub
End If
```

## Penggunaan TryParse

TryParse digunakan untuk mengubah tipe data dengan aman tanpa menimbulkan exception ketika input tidak sesuai.

```vb
Dim umur As Integer

If Not Integer.TryParse(txtUmur.Text, umur) Then
    MessageBox.Show("Umur harus berupa angka!")
    Exit Sub
End If
```

## ErrorProvider

ErrorProvider merupakan komponen yang digunakan untuk memberikan tanda kesalahan pada kontrol yang memiliki input tidak valid.

```vb
errInput.Clear()

If String.IsNullOrWhiteSpace(txtNama.Text) Then
    errInput.SetError(txtNama, "Nama wajib diisi!")
    Exit Sub
End If
```

## Error Handling

Error handling merupakan mekanisme penanganan kesalahan ketika program dijalankan.

VB.NET menyediakan struktur Try, Catch, dan Finally.

```vb
Try
    Dim jumlah As Integer = Integer.Parse(txtJumlah.Text)
    MessageBox.Show(jumlah.ToString())

Catch ex As FormatException
    MessageBox.Show("Format input tidak valid!")

Finally
    txtJumlah.Focus()

End Try
```

- Try: berisi kode yang berpotensi mengalami kesalahan.
- Catch: menangani kesalahan yang terjadi.
- Finally: berisi kode yang tetap dijalankan setelah Try atau Catch.

## Naming Convention

Naming convention merupakan aturan penamaan yang digunakan agar kode lebih mudah dipahami.

| Komponen | Prefix | Contoh |
|---|---|---|
| Form | Frm | FrmPendaftaran |
| Label | lbl | lblNama |
| TextBox | txt | txtNama |
| Button | btn | btnSimpan |
| ComboBox | cbo | cboKategori |
| ListBox | lst | lstData |
| ErrorProvider | err | errInput |
| DataGridView | dgv | dgvMahasiswa |

## Kesimpulan

Validasi input membantu mencegah data yang tidak sesuai, error handling membantu menangani kesalahan program, dan naming convention membuat kode lebih terstruktur serta mudah dipahami.
