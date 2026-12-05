# Pertemuan 11 – Windows API

## Pengertian Windows API

Windows Application Programming Interface (Windows API) merupakan kumpulan fungsi yang disediakan oleh sistem operasi Windows. API ini memungkinkan aplikasi berinteraksi dengan berbagai fitur sistem operasi.

Dengan Windows API, aplikasi VB.NET dapat menggunakan fungsi tertentu yang tidak tersedia secara langsung melalui komponen Windows Forms.

## Fungsi Windows API

Windows API dapat digunakan untuk:

- Mengatur posisi dan tampilan jendela.
- Mendapatkan informasi dari sistem operasi.
- Mengakses fungsi tertentu pada perangkat.
- Mengatur interaksi antara aplikasi dan Windows.
- Menggunakan fungsi yang tersedia pada library Windows.

## Dynamic Link Library (DLL)

DLL merupakan library yang berisi kumpulan fungsi atau sumber daya yang dapat digunakan oleh aplikasi.

Beberapa DLL yang umum digunakan dalam Windows API adalah:

| DLL | Fungsi |
|---|---|
| user32.dll | Mengelola jendela dan antarmuka pengguna |
| kernel32.dll | Mengakses fungsi dasar sistem Windows |
| gdi32.dll | Mengelola fungsi grafis |
| shell32.dll | Mengakses fungsi Windows Shell |

## Platform Invocation

Platform Invocation atau P/Invoke merupakan mekanisme yang memungkinkan aplikasi .NET memanggil fungsi dari library native, termasuk Windows API.

Dalam VB.NET, pemanggilan tersebut dapat dilakukan menggunakan DllImport.

## Contoh Penggunaan Windows API

Contoh berikut menggunakan fungsi MessageBoxW dari user32.dll untuk menampilkan kotak pesan.

```vb
Imports System.Runtime.InteropServices

Public Class Form1

    <DllImport("user32.dll",
        CharSet:=CharSet.Unicode)>
    Private Shared Function MessageBoxW(
        hWnd As IntPtr,
        lpText As String,
        lpCaption As String,
        uType As UInteger) As Integer
    End Function

    Private Sub btnTampil_Click(sender As Object,
        e As EventArgs) Handles btnTampil.Click

        MessageBoxW(IntPtr.Zero,
                    "Belajar Windows API",
                    "Informasi",
                    0UI)

    End Sub

End Class
```

Ketika tombol ditekan, aplikasi akan memanggil fungsi Windows API untuk menampilkan pesan.

## Hal yang Perlu Diperhatikan

Penggunaan Windows API memerlukan ketelitian karena fungsi yang dipanggil berasal dari luar lingkungan .NET. Tipe data, parameter, nama fungsi, dan library harus ditulis dengan benar.

## Kesimpulan

Windows API memungkinkan aplikasi VB.NET mengakses berbagai fungsi sistem operasi Windows. Penggunaan API dapat memperluas kemampuan aplikasi, terutama ketika fitur yang dibutuhkan tidak tersedia secara langsung pada Windows Forms.
