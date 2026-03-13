<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        pbFoto = New PictureBox()
        btnBrowse = New Button()
        lblNama = New Label()
        txtNama = New TextBox()
        txtUmur = New TextBox()
        txtTelp = New TextBox()
        lblUmur = New Label()
        lblTanggal = New Label()
        lblTelp = New Label()
        txtAlamat = New TextBox()
        lblAlamat = New Label()
        dtpTanggal = New DateTimePicker()
        gbKelamin = New GroupBox()
        rbPerempuan = New RadioButton()
        rbLaki = New RadioButton()
        btnCetak = New Button()
        CType(pbFoto, ComponentModel.ISupportInitialize).BeginInit()
        gbKelamin.SuspendLayout()
        SuspendLayout()
        ' 
        ' pbFoto
        ' 
        pbFoto.Location = New Point(49, 22)
        pbFoto.Name = "pbFoto"
        pbFoto.Size = New Size(100, 137)
        pbFoto.TabIndex = 0
        pbFoto.TabStop = False
        ' 
        ' btnBrowse
        ' 
        btnBrowse.Location = New Point(62, 175)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(75, 23)
        btnBrowse.TabIndex = 1
        btnBrowse.Text = "Browse"
        btnBrowse.UseVisualStyleBackColor = True
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(190, 46)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(39, 15)
        lblNama.TabIndex = 2
        lblNama.Text = "Nama"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(326, 38)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(100, 23)
        txtNama.TabIndex = 3
        ' 
        ' txtUmur
        ' 
        txtUmur.Location = New Point(326, 71)
        txtUmur.Name = "txtUmur"
        txtUmur.Size = New Size(100, 23)
        txtUmur.TabIndex = 4
        ' 
        ' txtTelp
        ' 
        txtTelp.Location = New Point(326, 136)
        txtTelp.Name = "txtTelp"
        txtTelp.Size = New Size(100, 23)
        txtTelp.TabIndex = 6
        ' 
        ' lblUmur
        ' 
        lblUmur.AutoSize = True
        lblUmur.Location = New Point(190, 79)
        lblUmur.Name = "lblUmur"
        lblUmur.Size = New Size(37, 15)
        lblUmur.TabIndex = 8
        lblUmur.Text = "Umur"
        ' 
        ' lblTanggal
        ' 
        lblTanggal.AutoSize = True
        lblTanggal.Location = New Point(190, 111)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(75, 15)
        lblTanggal.TabIndex = 9
        lblTanggal.Text = "Tanggal lahir"
        ' 
        ' lblTelp
        ' 
        lblTelp.AutoSize = True
        lblTelp.Location = New Point(190, 144)
        lblTelp.Name = "lblTelp"
        lblTelp.Size = New Size(46, 15)
        lblTelp.TabIndex = 10
        lblTelp.Text = "No telp"
        ' 
        ' txtAlamat
        ' 
        txtAlamat.Location = New Point(326, 175)
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(100, 23)
        txtAlamat.TabIndex = 7
        ' 
        ' lblAlamat
        ' 
        lblAlamat.AutoSize = True
        lblAlamat.Location = New Point(190, 183)
        lblAlamat.Name = "lblAlamat"
        lblAlamat.Size = New Size(45, 15)
        lblAlamat.TabIndex = 11
        lblAlamat.Text = "Alamat"
        ' 
        ' dtpTanggal
        ' 
        dtpTanggal.Location = New Point(326, 103)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(200, 23)
        dtpTanggal.TabIndex = 12
        ' 
        ' gbKelamin
        ' 
        gbKelamin.Controls.Add(rbPerempuan)
        gbKelamin.Controls.Add(rbLaki)
        gbKelamin.Location = New Point(49, 227)
        gbKelamin.Name = "gbKelamin"
        gbKelamin.Size = New Size(182, 131)
        gbKelamin.TabIndex = 13
        gbKelamin.TabStop = False
        gbKelamin.Text = "Jenis kelamin"
        ' 
        ' rbPerempuan
        ' 
        rbPerempuan.AutoSize = True
        rbPerempuan.Location = New Point(13, 66)
        rbPerempuan.Name = "rbPerempuan"
        rbPerempuan.Size = New Size(86, 19)
        rbPerempuan.TabIndex = 1
        rbPerempuan.TabStop = True
        rbPerempuan.Text = "Perempuan"
        rbPerempuan.UseVisualStyleBackColor = True
        ' 
        ' rbLaki
        ' 
        rbLaki.AutoSize = True
        rbLaki.Location = New Point(13, 29)
        rbLaki.Name = "rbLaki"
        rbLaki.Size = New Size(69, 19)
        rbLaki.TabIndex = 0
        rbLaki.TabStop = True
        rbLaki.Text = "Laki-laki"
        rbLaki.UseVisualStyleBackColor = True
        ' 
        ' btnCetak
        ' 
        btnCetak.Location = New Point(95, 382)
        btnCetak.Name = "btnCetak"
        btnCetak.Size = New Size(75, 23)
        btnCetak.TabIndex = 14
        btnCetak.Text = "Cetak"
        btnCetak.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnCetak)
        Controls.Add(gbKelamin)
        Controls.Add(dtpTanggal)
        Controls.Add(lblAlamat)
        Controls.Add(lblTelp)
        Controls.Add(lblTanggal)
        Controls.Add(lblUmur)
        Controls.Add(txtAlamat)
        Controls.Add(txtTelp)
        Controls.Add(txtUmur)
        Controls.Add(txtNama)
        Controls.Add(lblNama)
        Controls.Add(btnBrowse)
        Controls.Add(pbFoto)
        Name = "Form1"
        Text = "Form1"
        CType(pbFoto, ComponentModel.ISupportInitialize).EndInit()
        gbKelamin.ResumeLayout(False)
        gbKelamin.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pbFoto As PictureBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents lblNama As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtUmur As TextBox
    Friend WithEvents txtTelp As TextBox
    Friend WithEvents lblUmur As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents lblTelp As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents lblAlamat As Label
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents gbKelamin As GroupBox
    Friend WithEvents rbPerempuan As RadioButton
    Friend WithEvents rbLaki As RadioButton
    Friend WithEvents btnCetak As Button

End Class
