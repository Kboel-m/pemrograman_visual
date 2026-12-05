Option Strict On

Public Class FrmInventaris

    ' DataTable penyimpan data buku di memori
    Private tabelBuku As New DataTable()

    ' Menyiapkan data, binding, kolom grid, dan isi ComboBox saat form dibuka
    Private Sub FrmInventaris_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuatTabel()
        bsBuku.DataSource = tabelBuku
        dgvBuku.DataSource = bsBuku
        RapikanKolom()
        IsiComboBox()
        PerbaruiRingkasan()
    End Sub

    ' Membuat kolom DataTable dan mengisi 10 data awal
    Private Sub BuatTabel()
        tabelBuku.Columns.Add("KodeBuku", GetType(String))
        tabelBuku.Columns.Add("Judul", GetType(String))
        tabelBuku.Columns.Add("Penulis", GetType(String))
        tabelBuku.Columns.Add("Kategori", GetType(String))
        tabelBuku.Columns.Add("Tahun", GetType(Integer))
        tabelBuku.Columns.Add("Stok", GetType(Integer))

        tabelBuku.Rows.Add("BK0001", "Laskar Pelangi", "Andrea Hirata", "Fiksi", 2005, 8)
        tabelBuku.Rows.Add("BK0002", "Bumi Manusia", "Pramoedya Ananta Toer", "Fiksi", 1980, 0)
        tabelBuku.Rows.Add("BK0003", "Negeri 5 Menara", "Ahmad Fuadi", "Fiksi", 2009, 5)
        tabelBuku.Rows.Add("BK0004", "Atomic Habits", "James Clear", "Nonfiksi", 2018, 6)
        tabelBuku.Rows.Add("BK0005", "Sapiens", "Yuval Noah Harari", "Nonfiksi", 2011, 4)
        tabelBuku.Rows.Add("BK0006", "Filosofi Teras", "Henry Manampiring", "Nonfiksi", 2018, 0)
        tabelBuku.Rows.Add("BK0007", "KBBI Edisi V", "Badan Bahasa", "Referensi", 2016, 3)
        tabelBuku.Rows.Add("BK0008", "Atlas Dunia", "Tim Redaksi", "Referensi", 2020, 2)
        tabelBuku.Rows.Add("BK0009", "Tempo Edisi Oktober", "Redaksi Tempo", "Majalah", 2025, 10)
        tabelBuku.Rows.Add("BK0010", "National Geographic", "Redaksi NatGeo", "Majalah", 2024, 0)
    End Sub

    ' Merapikan judul, lebar, dan perataan kolom grid
    Private Sub RapikanKolom()
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBuku.Columns("KodeBuku").HeaderText = "Kode Buku"
        dgvBuku.Columns("Judul").FillWeight = 200
        dgvBuku.Columns("Tahun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvBuku.Columns("Stok").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    ' Mengisi pilihan ComboBox jika belum diisi di Designer
    Private Sub IsiComboBox()
        If cboKategori.Items.Count = 0 Then
            cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        End If
        If cboFilterKategori.Items.Count = 0 Then
            cboFilterKategori.Items.AddRange(New Object() {"Semua", "Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        End If
        If cboUrut.Items.Count = 0 Then
            cboUrut.Items.AddRange(New Object() {"Urutan awal", "Judul A-Z", "Tahun terbaru", "Stok terbanyak"})
        End If
        cboKategori.SelectedIndex = -1
        cboFilterKategori.SelectedIndex = 0
        cboUrut.SelectedIndex = 0
    End Sub

    ' Memeriksa semua isian sekaligus dan menandai yang salah dengan ErrorProvider
    Private Function ValidasiInput() As Boolean
        Dim valid As Boolean = True
        Dim tahun, stok As Integer
        Dim kode As String = txtKodeBuku.Text.Trim().ToUpper()

        errBuku.Clear()

        ' Kode buku: cek format, lalu cek apakah sudah ada di tabel
        If Not KodeBukuValid(kode) Then
            errBuku.SetError(txtKodeBuku, "Kode harus BK diikuti 4 digit, contoh BK0012.")
            valid = False
        Else
            For Each baris As DataRow In tabelBuku.Rows
                If baris("KodeBuku").ToString() = kode Then
                    errBuku.SetError(txtKodeBuku, "Kode buku sudah ada.")
                    valid = False
                End If
            Next
        End If

        If txtJudul.Text.Trim() = "" Then
            errBuku.SetError(txtJudul, "Judul wajib diisi.")
            valid = False
        End If

        If txtPenulis.Text.Trim() = "" Then
            errBuku.SetError(txtPenulis, "Penulis wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errBuku.SetError(cboKategori, "Pilih kategori buku.")
            valid = False
        End If

        If Not Integer.TryParse(txtTahun.Text.Trim(), tahun) OrElse tahun < 1900 OrElse tahun > Date.Today.Year Then
            errBuku.SetError(txtTahun, "Tahun harus bilangan bulat 1900 sampai " & Date.Today.Year & ".")
            valid = False
        End If

        If Not Integer.TryParse(txtStok.Text.Trim(), stok) OrElse stok < 0 Then
            errBuku.SetError(txtStok, "Stok harus bilangan bulat 0 atau lebih.")
            valid = False
        End If

        Return valid
    End Function

    ' Mengosongkan semua isian dan ikon ErrorProvider
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        txtPenulis.Clear()
        cboKategori.SelectedIndex = -1
        txtTahun.Clear()
        txtStok.Clear()
        errBuku.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Menambah buku ke DataTable jika semua isian valid
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidasiInput() Then Return

        tabelBuku.Rows.Add(txtKodeBuku.Text.Trim().ToUpper(), txtJudul.Text.Trim(), txtPenulis.Text.Trim(),
                           cboKategori.Text, Integer.Parse(txtTahun.Text.Trim()), Integer.Parse(txtStok.Text.Trim()))

        PerbaruiRingkasan()
        BersihkanForm()
    End Sub

    ' Mengosongkan isian (CausesValidation tombol ini diatur False di Designer)
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    ' Menambahkan satu syarat ke filter dengan AND hanya jika filter sudah berisi
    Private Function TambahSyarat(filter As String, syarat As String) As String
        If filter = "" Then Return syarat
        Return filter & " AND " & syarat
    End Function

    ' Menyusun filter gabungan teks, kategori, dan stok habis lalu menerapkannya
    Private Sub TerapkanFilter()
        Dim filter As String = ""
        Dim kata As String = AmankanFilter(txtCari.Text.Trim())

        If kata <> "" Then
            filter = TambahSyarat(filter, $"(Judul LIKE '%{kata}%' OR Penulis LIKE '%{kata}%')")
        End If
        If cboFilterKategori.SelectedIndex > 0 Then
            filter = TambahSyarat(filter, $"Kategori = '{cboFilterKategori.Text}'")
        End If
        If chkStokHabis.Checked Then
            filter = TambahSyarat(filter, "Stok = 0")
        End If

        bsBuku.Filter = filter
        PerbaruiRingkasan()
    End Sub

    ' Mengatur urutan tampilan grid sesuai pilihan cboUrut
    Private Sub TerapkanUrutan()
        Select Case cboUrut.SelectedIndex
            Case 1
                bsBuku.Sort = "Judul ASC"
            Case 2
                bsBuku.Sort = "Tahun DESC"
            Case 3
                bsBuku.Sort = "Stok DESC"
            Case Else
                bsBuku.Sort = ""
        End Select
    End Sub

    ' Menghitung jumlah buku tampil dan total stoknya dari baris grid
    Private Sub PerbaruiRingkasan()
        Dim totalStok As Integer = 0
        For Each baris As DataGridViewRow In dgvBuku.Rows
            totalStok += CInt(baris.Cells("Stok").Value)
        Next
        lblJumlah.Text = $"Menampilkan {dgvBuku.Rows.Count} dari {tabelBuku.Rows.Count} buku"
        lblTotalStok.Text = "Total stok: " & totalStok
    End Sub

    ' Pencarian berjalan saat pengguna mengetik
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TerapkanFilter()
    End Sub

    ' Filter diperbarui saat kategori diganti
    Private Sub cboFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged
        TerapkanFilter()
    End Sub

    ' Tantangan 2: filter diperbarui saat CheckBox stok habis diubah
    Private Sub chkStokHabis_CheckedChanged(sender As Object, e As EventArgs) Handles chkStokHabis.CheckedChanged
        TerapkanFilter()
    End Sub

    ' Tantangan 1: urutan diperbarui saat pilihan urut diganti
    Private Sub cboUrut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboUrut.SelectedIndexChanged
        TerapkanUrutan()
    End Sub

End Class