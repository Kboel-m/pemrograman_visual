Option Strict On
Imports System.IO

Public Class FrmPeminjaman

    ' Daftar kode buku yang sedang dipinjam
    Private daftarKode As New List(Of String)

    ' Memeriksa semua isian sekaligus dan menandai yang salah dengan ErrorProvider
    Private Function ValidasiInput() As Boolean
        Dim valid As Boolean = True
        Dim lama As Integer
        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()

        errPinjam.Clear()

        ' Kode buku: format, lalu cek apakah sedang dipinjam
        If Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, "Kode harus BK diikuti 4 digit, contoh BK0012.")
            valid = False
        ElseIf daftarKode.Contains(kode) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
            valid = False
        End If

        ' Judul wajib diisi
        If txtJudul.Text.Trim() = "" Then
            errPinjam.SetError(txtJudul, "Judul buku wajib diisi.")
            valid = False
        End If

        ' Kategori wajib dipilih
        If cboKategori.SelectedIndex = -1 Then
            errPinjam.SetError(cboKategori, "Pilih kategori buku.")
            valid = False
        End If

        ' Nama minimal 3 karakter tanpa spasi awal dan akhir
        If txtNamaPeminjam.Text.Trim().Length < 3 Then
            errPinjam.SetError(txtNamaPeminjam, "Nama minimal 3 karakter.")
            valid = False
        End If

        ' Lama pinjam bilangan bulat 1 sampai 14
        If Not Integer.TryParse(txtLamaPinjam.Text.Trim(), lama) OrElse lama < 1 OrElse lama > 14 Then
            errPinjam.SetError(txtLamaPinjam, "Lama pinjam harus bilangan bulat 1 sampai 14.")
            valid = False
        End If

        Return valid
    End Function

    ' Mengosongkan semua isian dan ikon ErrorProvider
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        cboKategori.SelectedIndex = -1
        txtNamaPeminjam.Clear()
        txtLamaPinjam.Clear()
        errPinjam.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Mencatat peminjaman jika semua isian valid
    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click
        If Not ValidasiInput() Then
            lblStatus.Text = "Periksa isian yang bertanda merah."
            Return
        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()
        Dim lama As Integer = Integer.Parse(txtLamaPinjam.Text.Trim())
        Dim kembali As String = Date.Today.AddDays(lama).ToString("dd/MM/yyyy")

        lstPeminjaman.Items.Add($"{kode} | {txtJudul.Text.Trim()} | {cboKategori.Text} | {txtNamaPeminjam.Text.Trim()} | {lama} hari | kembali {kembali}")
        daftarKode.Add(kode)

        lblStatus.Text = "Jumlah peminjaman: " & lstPeminjaman.Items.Count
        BersihkanForm()
    End Sub

    ' Mengosongkan form (CausesValidation tombol ini diatur False di Designer)
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    ' Mengekspor isi daftar peminjaman ke file CSV di folder Documents
    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If lstPeminjaman.Items.Count = 0 Then
            MessageBox.Show("Daftar peminjaman masih kosong, tidak ada yang diekspor.")
            Return
        End If

        Dim path As String = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "peminjaman.csv")
        Dim writer As StreamWriter = Nothing

        Try
            writer = New StreamWriter(path)
            writer.WriteLine("Kode;Judul;Kategori;Peminjam;Lama Pinjam;Tanggal Kembali")
            For Each item As Object In lstPeminjaman.Items
                writer.WriteLine(item.ToString().Replace(" | ", ";"))
            Next
            MessageBox.Show("Berhasil diekspor ke " & path)
        Catch ex As IOException
            MessageBox.Show("File tidak bisa ditulis karena sedang dibuka program lain. Tutup file peminjaman.csv (misalnya di Excel), lalu coba lagi.")
        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Tidak ada izin menulis ke folder Documents. Periksa izin folder atau jalankan ulang program, lalu coba lagi.")
        Finally
            If writer IsNot Nothing Then writer.Close()
        End Try
    End Sub

    ' Tantangan 1: cek format kode saat fokus pindah, tanpa e.Cancel
    Private Sub txtKodeBuku_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtKodeBuku.Validating
        If KodeBukuValid(txtKodeBuku.Text) Then
            errPinjam.SetError(txtKodeBuku, "")
        Else
            errPinjam.SetError(txtKodeBuku, "Kode harus BK diikuti 4 digit, contoh BK0012.")
        End If
    End Sub

End Class