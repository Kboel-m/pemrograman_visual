<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmInventaris
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lblJudulForm = New Label()
        lblKodeBuku = New Label()
        lblJudul = New Label()
        lblPenulis = New Label()
        lblKategori = New Label()
        lblTahun = New Label()
        lblStok = New Label()
        btnTambah = New Button()
        btnBersihkan = New Button()
        txtKodeBuku = New TextBox()
        txtJudul = New TextBox()
        txtPenulis = New TextBox()
        txtTahun = New TextBox()
        txtStok = New TextBox()
        cboKategori = New ComboBox()
        txtCari = New TextBox()
        cboFilterKategori = New ComboBox()
        cboUrut = New ComboBox()
        chkStokHabis = New CheckBox()
        lblCari = New Label()
        lblFilter = New Label()
        lblUrutkan = New Label()
        dgvBuku = New DataGridView()
        lblJumlah = New Label()
        lblTotalStok = New Label()
        errBuku = New ErrorProvider(components)
        bsBuku = New BindingSource(components)
        CType(dgvBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(errBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulForm.Location = New Point(39, 39)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(354, 32)
        lblJudulForm.TabIndex = 0
        lblJudulForm.Text = "Inventaris Buku Perpustakaan"
        ' 
        ' lblKodeBuku
        ' 
        lblKodeBuku.AutoSize = True
        lblKodeBuku.Location = New Point(39, 86)
        lblKodeBuku.Name = "lblKodeBuku"
        lblKodeBuku.Size = New Size(97, 25)
        lblKodeBuku.TabIndex = 1
        lblKodeBuku.Text = "Kode Buku"
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(39, 172)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(97, 25)
        lblJudul.TabIndex = 2
        lblJudul.Text = "Judul Buku"
        ' 
        ' lblPenulis
        ' 
        lblPenulis.AutoSize = True
        lblPenulis.Location = New Point(39, 256)
        lblPenulis.Name = "lblPenulis"
        lblPenulis.Size = New Size(66, 25)
        lblPenulis.TabIndex = 3
        lblPenulis.Text = "Penulis"
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(39, 351)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(78, 25)
        lblKategori.TabIndex = 4
        lblKategori.Text = "Kategori"
        ' 
        ' lblTahun
        ' 
        lblTahun.AutoSize = True
        lblTahun.Location = New Point(39, 446)
        lblTahun.Name = "lblTahun"
        lblTahun.Size = New Size(106, 25)
        lblTahun.TabIndex = 5
        lblTahun.Text = "Tahun Terbit"
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.Location = New Point(39, 538)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(47, 25)
        lblStok.TabIndex = 6
        lblStok.Text = "Stok"
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(39, 653)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(168, 45)
        btnTambah.TabIndex = 7
        btnTambah.Text = "Tambah Buku"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.Location = New Point(242, 653)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(168, 45)
        btnBersihkan.TabIndex = 8
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(39, 127)
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(371, 31)
        txtKodeBuku.TabIndex = 9
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(39, 210)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(371, 31)
        txtJudul.TabIndex = 10
        ' 
        ' txtPenulis
        ' 
        txtPenulis.Location = New Point(39, 302)
        txtPenulis.Name = "txtPenulis"
        txtPenulis.Size = New Size(371, 31)
        txtPenulis.TabIndex = 11
        ' 
        ' txtTahun
        ' 
        txtTahun.Location = New Point(39, 489)
        txtTahun.Name = "txtTahun"
        txtTahun.Size = New Size(371, 31)
        txtTahun.TabIndex = 12
        ' 
        ' txtStok
        ' 
        txtStok.Location = New Point(39, 588)
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(371, 31)
        txtStok.TabIndex = 13
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.Location = New Point(39, 396)
        cboKategori.Name = "cboKategori"
        cboKategori.Size = New Size(371, 33)
        cboKategori.TabIndex = 14
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(447, 127)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(753, 31)
        txtCari.TabIndex = 15
        ' 
        ' cboFilterKategori
        ' 
        cboFilterKategori.FormattingEnabled = True
        cboFilterKategori.Items.AddRange(New Object() {"Semua", "Fiksi", "Non fiksi", "Referensi", "Majalah"})
        cboFilterKategori.Location = New Point(447, 208)
        cboFilterKategori.Name = "cboFilterKategori"
        cboFilterKategori.Size = New Size(262, 33)
        cboFilterKategori.TabIndex = 16
        ' 
        ' cboUrut
        ' 
        cboUrut.FormattingEnabled = True
        cboUrut.Location = New Point(938, 206)
        cboUrut.Name = "cboUrut"
        cboUrut.Size = New Size(262, 33)
        cboUrut.TabIndex = 17
        ' 
        ' chkStokHabis
        ' 
        chkStokHabis.AutoSize = True
        chkStokHabis.Location = New Point(743, 210)
        chkStokHabis.Name = "chkStokHabis"
        chkStokHabis.Size = New Size(178, 29)
        chkStokHabis.TabIndex = 18
        chkStokHabis.Text = "Hanya Stok Habis"
        chkStokHabis.UseVisualStyleBackColor = True
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Location = New Point(447, 86)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(149, 25)
        lblCari.TabIndex = 19
        lblCari.Text = "Cari Judul/Penulis"
        ' 
        ' lblFilter
        ' 
        lblFilter.AutoSize = True
        lblFilter.Location = New Point(447, 172)
        lblFilter.Name = "lblFilter"
        lblFilter.Size = New Size(121, 25)
        lblFilter.TabIndex = 20
        lblFilter.Text = "Filter Kategori"
        ' 
        ' lblUrutkan
        ' 
        lblUrutkan.AutoSize = True
        lblUrutkan.Location = New Point(938, 172)
        lblUrutkan.Name = "lblUrutkan"
        lblUrutkan.Size = New Size(118, 25)
        lblUrutkan.TabIndex = 21
        lblUrutkan.Text = "Urutkan Buku"
        ' 
        ' dgvBuku
        ' 
        dgvBuku.AllowUserToAddRows = False
        dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBuku.Location = New Point(447, 271)
        dgvBuku.MultiSelect = False
        dgvBuku.Name = "dgvBuku"
        dgvBuku.ReadOnly = True
        dgvBuku.RowHeadersWidth = 62
        dgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBuku.Size = New Size(753, 551)
        dgvBuku.TabIndex = 22
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Location = New Point(447, 841)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(230, 25)
        lblJumlah.TabIndex = 23
        lblJumlah.Text = "Menampilkan X dari Y buku"
        ' 
        ' lblTotalStok
        ' 
        lblTotalStok.AutoSize = True
        lblTotalStok.Location = New Point(447, 880)
        lblTotalStok.Name = "lblTotalStok"
        lblTotalStok.Size = New Size(196, 25)
        lblTotalStok.TabIndex = 24
        lblTotalStok.Text = " Total stok yang tampil:"
        ' 
        ' errBuku
        ' 
        errBuku.ContainerControl = Me
        ' 
        ' FrmInventaris
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1230, 936)
        Controls.Add(lblTotalStok)
        Controls.Add(lblJumlah)
        Controls.Add(dgvBuku)
        Controls.Add(lblUrutkan)
        Controls.Add(lblFilter)
        Controls.Add(lblCari)
        Controls.Add(chkStokHabis)
        Controls.Add(cboUrut)
        Controls.Add(cboFilterKategori)
        Controls.Add(txtCari)
        Controls.Add(cboKategori)
        Controls.Add(txtStok)
        Controls.Add(txtTahun)
        Controls.Add(txtPenulis)
        Controls.Add(txtJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(btnBersihkan)
        Controls.Add(btnTambah)
        Controls.Add(lblStok)
        Controls.Add(lblTahun)
        Controls.Add(lblKategori)
        Controls.Add(lblPenulis)
        Controls.Add(lblJudul)
        Controls.Add(lblKodeBuku)
        Controls.Add(lblJudulForm)
        Name = "FrmInventaris"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Inventaris Buku Perpustakaan"
        CType(dgvBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(errBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudulForm As Label
    Friend WithEvents lblKodeBuku As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblPenulis As Label
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblTahun As Label
    Friend WithEvents lblStok As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtPenulis As TextBox
    Friend WithEvents txtTahun As TextBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents txtCari As TextBox
    Friend WithEvents cboFilterKategori As ComboBox
    Friend WithEvents cboUrut As ComboBox
    Friend WithEvents chkStokHabis As CheckBox
    Friend WithEvents lblCari As Label
    Friend WithEvents lblFilter As Label
    Friend WithEvents lblUrutkan As Label
    Friend WithEvents dgvBuku As DataGridView
    Friend WithEvents lblJumlah As Label
    Friend WithEvents lblTotalStok As Label
    Friend WithEvents errBuku As ErrorProvider
    Friend WithEvents bsBuku As BindingSource

End Class
