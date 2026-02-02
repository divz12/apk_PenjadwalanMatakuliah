<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPenjaMatkul
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.BtnCari = New System.Windows.Forms.Button()
        Me.LbSMTR = New System.Windows.Forms.Label()
        Me.LbSKSPraktek = New System.Windows.Forms.Label()
        Me.LbSKSTeori = New System.Windows.Forms.Label()
        Me.LbSKS = New System.Windows.Forms.Label()
        Me.LbNamaMatkul = New System.Windows.Forms.Label()
        Me.TxtKdMatkul = New System.Windows.Forms.TextBox()
        Me.LbNamaDosen = New System.Windows.Forms.Label()
        Me.LbNIDN = New System.Windows.Forms.Label()
        Me.TxtKdDosen = New System.Windows.Forms.TextBox()
        Me.TxtJamAkhir = New System.Windows.Forms.TextBox()
        Me.TxtJamAwal = New System.Windows.Forms.TextBox()
        Me.CbNamaHari = New System.Windows.Forms.ComboBox()
        Me.CbRuangKelas = New System.Windows.Forms.ComboBox()
        Me.TxtKdPengampu = New System.Windows.Forms.TextBox()
        Me.CbTahunAkademik = New System.Windows.Forms.ComboBox()
        Me.CbSemester = New System.Windows.Forms.ComboBox()
        Me.CbNamaJurusan = New System.Windows.Forms.ComboBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.BtnKeluar = New System.Windows.Forms.Button()
        Me.BtnHapus = New System.Windows.Forms.Button()
        Me.BtnSimpan = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(477, 46)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "DATA PENJADWALAN MATAKULIAH"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.BtnCari)
        Me.Panel1.Controls.Add(Me.LbSMTR)
        Me.Panel1.Controls.Add(Me.LbSKSPraktek)
        Me.Panel1.Controls.Add(Me.LbSKSTeori)
        Me.Panel1.Controls.Add(Me.LbSKS)
        Me.Panel1.Controls.Add(Me.LbNamaMatkul)
        Me.Panel1.Controls.Add(Me.TxtKdMatkul)
        Me.Panel1.Controls.Add(Me.LbNamaDosen)
        Me.Panel1.Controls.Add(Me.LbNIDN)
        Me.Panel1.Controls.Add(Me.TxtKdDosen)
        Me.Panel1.Controls.Add(Me.TxtJamAkhir)
        Me.Panel1.Controls.Add(Me.TxtJamAwal)
        Me.Panel1.Controls.Add(Me.CbNamaHari)
        Me.Panel1.Controls.Add(Me.CbRuangKelas)
        Me.Panel1.Controls.Add(Me.TxtKdPengampu)
        Me.Panel1.Controls.Add(Me.CbTahunAkademik)
        Me.Panel1.Controls.Add(Me.CbSemester)
        Me.Panel1.Controls.Add(Me.CbNamaJurusan)
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 46)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(477, 566)
        Me.Panel1.TabIndex = 1
        '
        'BtnCari
        '
        Me.BtnCari.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.BtnCari.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCari.Location = New System.Drawing.Point(270, 101)
        Me.BtnCari.Name = "BtnCari"
        Me.BtnCari.Size = New System.Drawing.Size(47, 23)
        Me.BtnCari.TabIndex = 34
        Me.BtnCari.Text = "Cari"
        Me.BtnCari.UseVisualStyleBackColor = False
        '
        'LbSMTR
        '
        Me.LbSMTR.BackColor = System.Drawing.Color.Khaki
        Me.LbSMTR.Location = New System.Drawing.Point(144, 465)
        Me.LbSMTR.Name = "LbSMTR"
        Me.LbSMTR.Size = New System.Drawing.Size(56, 23)
        Me.LbSMTR.TabIndex = 33
        Me.LbSMTR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbSKSPraktek
        '
        Me.LbSKSPraktek.BackColor = System.Drawing.Color.Khaki
        Me.LbSKSPraktek.Location = New System.Drawing.Point(144, 436)
        Me.LbSKSPraktek.Name = "LbSKSPraktek"
        Me.LbSKSPraktek.Size = New System.Drawing.Size(56, 23)
        Me.LbSKSPraktek.TabIndex = 32
        Me.LbSKSPraktek.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbSKSTeori
        '
        Me.LbSKSTeori.BackColor = System.Drawing.Color.Khaki
        Me.LbSKSTeori.Location = New System.Drawing.Point(144, 407)
        Me.LbSKSTeori.Name = "LbSKSTeori"
        Me.LbSKSTeori.Size = New System.Drawing.Size(56, 23)
        Me.LbSKSTeori.TabIndex = 31
        Me.LbSKSTeori.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbSKS
        '
        Me.LbSKS.BackColor = System.Drawing.Color.Khaki
        Me.LbSKS.Location = New System.Drawing.Point(144, 379)
        Me.LbSKS.Name = "LbSKS"
        Me.LbSKS.Size = New System.Drawing.Size(56, 23)
        Me.LbSKS.TabIndex = 30
        Me.LbSKS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbNamaMatkul
        '
        Me.LbNamaMatkul.BackColor = System.Drawing.Color.Khaki
        Me.LbNamaMatkul.Location = New System.Drawing.Point(144, 351)
        Me.LbNamaMatkul.Name = "LbNamaMatkul"
        Me.LbNamaMatkul.Size = New System.Drawing.Size(202, 23)
        Me.LbNamaMatkul.TabIndex = 29
        Me.LbNamaMatkul.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtKdMatkul
        '
        Me.TxtKdMatkul.Location = New System.Drawing.Point(143, 324)
        Me.TxtKdMatkul.Name = "TxtKdMatkul"
        Me.TxtKdMatkul.Size = New System.Drawing.Size(121, 20)
        Me.TxtKdMatkul.TabIndex = 28
        '
        'LbNamaDosen
        '
        Me.LbNamaDosen.BackColor = System.Drawing.Color.Khaki
        Me.LbNamaDosen.Location = New System.Drawing.Point(144, 295)
        Me.LbNamaDosen.Name = "LbNamaDosen"
        Me.LbNamaDosen.Size = New System.Drawing.Size(202, 23)
        Me.LbNamaDosen.TabIndex = 27
        Me.LbNamaDosen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbNIDN
        '
        Me.LbNIDN.BackColor = System.Drawing.Color.Khaki
        Me.LbNIDN.Location = New System.Drawing.Point(144, 265)
        Me.LbNIDN.Name = "LbNIDN"
        Me.LbNIDN.Size = New System.Drawing.Size(120, 23)
        Me.LbNIDN.TabIndex = 26
        Me.LbNIDN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtKdDosen
        '
        Me.TxtKdDosen.Location = New System.Drawing.Point(143, 238)
        Me.TxtKdDosen.Name = "TxtKdDosen"
        Me.TxtKdDosen.Size = New System.Drawing.Size(121, 20)
        Me.TxtKdDosen.TabIndex = 25
        '
        'TxtJamAkhir
        '
        Me.TxtJamAkhir.Location = New System.Drawing.Point(143, 212)
        Me.TxtJamAkhir.Name = "TxtJamAkhir"
        Me.TxtJamAkhir.Size = New System.Drawing.Size(57, 20)
        Me.TxtJamAkhir.TabIndex = 24
        '
        'TxtJamAwal
        '
        Me.TxtJamAwal.Location = New System.Drawing.Point(143, 186)
        Me.TxtJamAwal.Name = "TxtJamAwal"
        Me.TxtJamAwal.Size = New System.Drawing.Size(57, 20)
        Me.TxtJamAwal.TabIndex = 23
        '
        'CbNamaHari
        '
        Me.CbNamaHari.FormattingEnabled = True
        Me.CbNamaHari.Location = New System.Drawing.Point(143, 159)
        Me.CbNamaHari.Name = "CbNamaHari"
        Me.CbNamaHari.Size = New System.Drawing.Size(121, 21)
        Me.CbNamaHari.TabIndex = 22
        '
        'CbRuangKelas
        '
        Me.CbRuangKelas.FormattingEnabled = True
        Me.CbRuangKelas.Location = New System.Drawing.Point(143, 131)
        Me.CbRuangKelas.Name = "CbRuangKelas"
        Me.CbRuangKelas.Size = New System.Drawing.Size(203, 21)
        Me.CbRuangKelas.TabIndex = 21
        '
        'TxtKdPengampu
        '
        Me.TxtKdPengampu.Location = New System.Drawing.Point(143, 104)
        Me.TxtKdPengampu.Name = "TxtKdPengampu"
        Me.TxtKdPengampu.Size = New System.Drawing.Size(121, 20)
        Me.TxtKdPengampu.TabIndex = 20
        '
        'CbTahunAkademik
        '
        Me.CbTahunAkademik.FormattingEnabled = True
        Me.CbTahunAkademik.Location = New System.Drawing.Point(143, 75)
        Me.CbTahunAkademik.Name = "CbTahunAkademik"
        Me.CbTahunAkademik.Size = New System.Drawing.Size(121, 21)
        Me.CbTahunAkademik.TabIndex = 19
        '
        'CbSemester
        '
        Me.CbSemester.FormattingEnabled = True
        Me.CbSemester.Location = New System.Drawing.Point(143, 47)
        Me.CbSemester.Name = "CbSemester"
        Me.CbSemester.Size = New System.Drawing.Size(121, 21)
        Me.CbSemester.TabIndex = 18
        '
        'CbNamaJurusan
        '
        Me.CbNamaJurusan.FormattingEnabled = True
        Me.CbNamaJurusan.Location = New System.Drawing.Point(143, 19)
        Me.CbNamaJurusan.Name = "CbNamaJurusan"
        Me.CbNamaJurusan.Size = New System.Drawing.Size(297, 21)
        Me.CbNamaJurusan.TabIndex = 17
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(26, 468)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(38, 13)
        Me.Label18.TabIndex = 16
        Me.Label18.Text = "SMTR"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(25, 439)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(68, 13)
        Me.Label17.TabIndex = 15
        Me.Label17.Text = "SKS Praktek"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(26, 410)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(55, 13)
        Me.Label16.TabIndex = 14
        Me.Label16.Text = "SKS Teori"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(25, 383)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(28, 13)
        Me.Label15.TabIndex = 13
        Me.Label15.Text = "SKS"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(26, 356)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(90, 13)
        Me.Label14.TabIndex = 12
        Me.Label14.Text = "Nama Matakuliah"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(26, 327)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(87, 13)
        Me.Label13.TabIndex = 11
        Me.Label13.Text = "Kode Matakuliah"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(26, 301)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(69, 13)
        Me.Label12.TabIndex = 10
        Me.Label12.Text = "Nama Dosen"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(26, 270)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(34, 13)
        Me.Label11.TabIndex = 9
        Me.Label11.Text = "NIDN"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(26, 241)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(59, 13)
        Me.Label10.TabIndex = 8
        Me.Label10.Text = "NIK Dosen"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(26, 215)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(53, 13)
        Me.Label9.TabIndex = 7
        Me.Label9.Text = "Jam Akhir"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(26, 189)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(52, 13)
        Me.Label8.TabIndex = 6
        Me.Label8.Text = "Jam Awal"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(26, 162)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(57, 13)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "Nama Hari"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(26, 134)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(68, 13)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Ruang Kelas"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(26, 105)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 13)
        Me.Label5.TabIndex = 3
        Me.Label5.Text = "Kode Pengampu"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(25, 77)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 13)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Tahun Akademik"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(26, 50)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 13)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Semester"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(26, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Jurusan"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel2.Controls.Add(Me.BtnKeluar)
        Me.Panel2.Controls.Add(Me.BtnHapus)
        Me.Panel2.Controls.Add(Me.BtnSimpan)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 549)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(477, 63)
        Me.Panel2.TabIndex = 2
        '
        'BtnKeluar
        '
        Me.BtnKeluar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnKeluar.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnKeluar.Location = New System.Drawing.Point(349, 13)
        Me.BtnKeluar.Name = "BtnKeluar"
        Me.BtnKeluar.Size = New System.Drawing.Size(83, 38)
        Me.BtnKeluar.TabIndex = 2
        Me.BtnKeluar.Text = "Keluar"
        Me.BtnKeluar.UseVisualStyleBackColor = True
        '
        'BtnHapus
        '
        Me.BtnHapus.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.BtnHapus.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnHapus.Location = New System.Drawing.Point(189, 13)
        Me.BtnHapus.Name = "BtnHapus"
        Me.BtnHapus.Size = New System.Drawing.Size(83, 38)
        Me.BtnHapus.TabIndex = 1
        Me.BtnHapus.Text = "Hapus"
        Me.BtnHapus.UseVisualStyleBackColor = True
        '
        'BtnSimpan
        '
        Me.BtnSimpan.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.BtnSimpan.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnSimpan.Location = New System.Drawing.Point(37, 13)
        Me.BtnSimpan.Name = "BtnSimpan"
        Me.BtnSimpan.Size = New System.Drawing.Size(83, 38)
        Me.BtnSimpan.TabIndex = 0
        Me.BtnSimpan.Text = "Simpan"
        Me.BtnSimpan.UseVisualStyleBackColor = True
        '
        'FrmPenjaMatkul
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(477, 612)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FrmPenjaMatkul"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "INPUT DATA PENJADWALAN MATAKULIAH"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents LbSMTR As Label
    Friend WithEvents LbSKSPraktek As Label
    Friend WithEvents LbSKSTeori As Label
    Friend WithEvents LbSKS As Label
    Friend WithEvents LbNamaMatkul As Label
    Friend WithEvents TxtKdMatkul As TextBox
    Friend WithEvents LbNamaDosen As Label
    Friend WithEvents LbNIDN As Label
    Friend WithEvents TxtKdDosen As TextBox
    Friend WithEvents TxtJamAkhir As TextBox
    Friend WithEvents TxtJamAwal As TextBox
    Friend WithEvents CbNamaHari As ComboBox
    Friend WithEvents CbRuangKelas As ComboBox
    Friend WithEvents TxtKdPengampu As TextBox
    Friend WithEvents CbTahunAkademik As ComboBox
    Friend WithEvents CbSemester As ComboBox
    Friend WithEvents CbNamaJurusan As ComboBox
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents BtnKeluar As Button
    Friend WithEvents BtnHapus As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents BtnCari As Button
End Class
