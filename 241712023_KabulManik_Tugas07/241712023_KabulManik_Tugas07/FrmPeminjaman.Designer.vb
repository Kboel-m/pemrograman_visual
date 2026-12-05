<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPeminjaman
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
        lblKode = New Label()
        lblJudul = New Label()
        lblKategori = New Label()
        lblNama = New Label()
        lblLama = New Label()
        txtKodeBuku = New TextBox()
        txtJudul = New TextBox()
        txtNamaPeminjam = New TextBox()
        txtLamaPinjam = New TextBox()
        cboKategori = New ComboBox()
        btnPinjam = New Button()
        btnBersihkan = New Button()
        btnEkspor = New Button()
        lblStatus = New Label()
        lstPeminjaman = New ListBox()
        errPinjam = New ErrorProvider(components)
        CType(errPinjam, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulForm.Location = New Point(39, 24)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(198, 30)
        lblJudulForm.TabIndex = 0
        lblJudulForm.Text = "Peminjaman Buku"
        ' 
        ' lblKode
        ' 
        lblKode.AutoSize = True
        lblKode.Location = New Point(39, 79)
        lblKode.Name = "lblKode"
        lblKode.Size = New Size(97, 25)
        lblKode.TabIndex = 1
        lblKode.Text = "Kode Buku"
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(39, 165)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(97, 25)
        lblJudul.TabIndex = 2
        lblJudul.Text = "Judul Buku"
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(39, 262)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(78, 25)
        lblKategori.TabIndex = 3
        lblKategori.Text = "Kategori"
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(39, 358)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(141, 25)
        lblNama.TabIndex = 4
        lblNama.Text = "Nama Peminjam"
        ' 
        ' lblLama
        ' 
        lblLama.AutoSize = True
        lblLama.Location = New Point(39, 461)
        lblLama.Name = "lblLama"
        lblLama.Size = New Size(159, 25)
        lblLama.TabIndex = 5
        lblLama.Text = "Lama Pinjam (Hari)"
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(39, 118)
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(283, 31)
        txtKodeBuku.TabIndex = 6
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(39, 210)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(283, 31)
        txtJudul.TabIndex = 7
        ' 
        ' txtNamaPeminjam
        ' 
        txtNamaPeminjam.Location = New Point(39, 398)
        txtNamaPeminjam.Name = "txtNamaPeminjam"
        txtNamaPeminjam.Size = New Size(283, 31)
        txtNamaPeminjam.TabIndex = 8
        ' 
        ' txtLamaPinjam
        ' 
        txtLamaPinjam.Location = New Point(39, 499)
        txtLamaPinjam.Name = "txtLamaPinjam"
        txtLamaPinjam.Size = New Size(283, 31)
        txtLamaPinjam.TabIndex = 9
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.Location = New Point(39, 302)
        cboKategori.Name = "cboKategori"
        cboKategori.Size = New Size(283, 33)
        cboKategori.TabIndex = 10
        ' 
        ' btnPinjam
        ' 
        btnPinjam.Location = New Point(39, 554)
        btnPinjam.Name = "btnPinjam"
        btnPinjam.Size = New Size(112, 45)
        btnPinjam.TabIndex = 11
        btnPinjam.Text = "Pinjam"
        btnPinjam.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.CausesValidation = False
        btnBersihkan.Location = New Point(210, 554)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(112, 45)
        btnBersihkan.TabIndex = 12
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Location = New Point(353, 554)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.Size = New Size(112, 45)
        btnEkspor.TabIndex = 13
        btnEkspor.Text = "Ekspor CSV"
        btnEkspor.UseVisualStyleBackColor = True
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(39, 624)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(195, 25)
        lblStatus.TabIndex = 14
        lblStatus.Text = "Jumlah Peminjaman : N"
        ' 
        ' lstPeminjaman
        ' 
        lstPeminjaman.FormattingEnabled = True
        lstPeminjaman.Location = New Point(353, 79)
        lstPeminjaman.Name = "lstPeminjaman"
        lstPeminjaman.Size = New Size(516, 454)
        lstPeminjaman.TabIndex = 15
        ' 
        ' errPinjam
        ' 
        errPinjam.ContainerControl = Me
        ' 
        ' FrmPeminjaman
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(903, 677)
        Controls.Add(lstPeminjaman)
        Controls.Add(lblStatus)
        Controls.Add(btnEkspor)
        Controls.Add(btnBersihkan)
        Controls.Add(btnPinjam)
        Controls.Add(cboKategori)
        Controls.Add(txtLamaPinjam)
        Controls.Add(txtNamaPeminjam)
        Controls.Add(txtJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblLama)
        Controls.Add(lblNama)
        Controls.Add(lblKategori)
        Controls.Add(lblJudul)
        Controls.Add(lblKode)
        Controls.Add(lblJudulForm)
        Name = "FrmPeminjaman"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Peminjaman Buku"
        CType(errPinjam, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudulForm As Label
    Friend WithEvents lblKode As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblLama As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtNamaPeminjam As TextBox
    Friend WithEvents txtLamaPinjam As TextBox
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents btnPinjam As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents btnEkspor As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents lstPeminjaman As ListBox
    Friend WithEvents errPinjam As ErrorProvider

End Class
