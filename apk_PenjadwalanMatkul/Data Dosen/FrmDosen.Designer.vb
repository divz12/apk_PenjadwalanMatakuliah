<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDosen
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
        Me.BtnKeluar = New System.Windows.Forms.Button()
        Me.BtnSimpan = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.BtnHapus = New System.Windows.Forms.Button()
        Me.LbkdProdi = New System.Windows.Forms.Label()
        Me.CbJurusan = New System.Windows.Forms.ComboBox()
        Me.TxtNoHp = New System.Windows.Forms.TextBox()
        Me.CbJenisKelamin = New System.Windows.Forms.ComboBox()
        Me.TxtNama = New System.Windows.Forms.TextBox()
        Me.LbJurusan = New System.Windows.Forms.Label()
        Me.LbAlamat = New System.Windows.Forms.Label()
        Me.LbTmptLahir = New System.Windows.Forms.Label()
        Me.LbJenisKelamin = New System.Windows.Forms.Label()
        Me.LbNama = New System.Windows.Forms.Label()
        Me.LabelNim = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.TxtNIDN = New System.Windows.Forms.TextBox()
        Me.LbKdDosen = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtEmail = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnKeluar
        '
        Me.BtnKeluar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnKeluar.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnKeluar.Location = New System.Drawing.Point(289, 16)
        Me.BtnKeluar.Name = "BtnKeluar"
        Me.BtnKeluar.Size = New System.Drawing.Size(83, 38)
        Me.BtnKeluar.TabIndex = 13
        Me.BtnKeluar.Text = "Keluar"
        Me.BtnKeluar.UseVisualStyleBackColor = True
        '
        'BtnSimpan
        '
        Me.BtnSimpan.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.BtnSimpan.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnSimpan.Location = New System.Drawing.Point(35, 16)
        Me.BtnSimpan.Name = "BtnSimpan"
        Me.BtnSimpan.Size = New System.Drawing.Size(83, 38)
        Me.BtnSimpan.TabIndex = 11
        Me.BtnSimpan.Text = "Simpan"
        Me.BtnSimpan.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel3.Controls.Add(Me.BtnKeluar)
        Me.Panel3.Controls.Add(Me.BtnHapus)
        Me.Panel3.Controls.Add(Me.BtnSimpan)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 287)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(409, 66)
        Me.Panel3.TabIndex = 5
        '
        'BtnHapus
        '
        Me.BtnHapus.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.BtnHapus.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnHapus.Location = New System.Drawing.Point(160, 16)
        Me.BtnHapus.Name = "BtnHapus"
        Me.BtnHapus.Size = New System.Drawing.Size(83, 38)
        Me.BtnHapus.TabIndex = 12
        Me.BtnHapus.Text = "Hapus"
        Me.BtnHapus.UseVisualStyleBackColor = True
        '
        'LbkdProdi
        '
        Me.LbkdProdi.BackColor = System.Drawing.Color.Khaki
        Me.LbkdProdi.Location = New System.Drawing.Point(107, 188)
        Me.LbkdProdi.Name = "LbkdProdi"
        Me.LbkdProdi.Size = New System.Drawing.Size(37, 20)
        Me.LbkdProdi.TabIndex = 17
        Me.LbkdProdi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'CbJurusan
        '
        Me.CbJurusan.FormattingEnabled = True
        Me.CbJurusan.Location = New System.Drawing.Point(146, 187)
        Me.CbJurusan.Name = "CbJurusan"
        Me.CbJurusan.Size = New System.Drawing.Size(244, 22)
        Me.CbJurusan.TabIndex = 14
        '
        'TxtNoHp
        '
        Me.TxtNoHp.Location = New System.Drawing.Point(107, 131)
        Me.TxtNoHp.Name = "TxtNoHp"
        Me.TxtNoHp.Size = New System.Drawing.Size(103, 20)
        Me.TxtNoHp.TabIndex = 11
        '
        'CbJenisKelamin
        '
        Me.CbJenisKelamin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbJenisKelamin.FormattingEnabled = True
        Me.CbJenisKelamin.Location = New System.Drawing.Point(107, 101)
        Me.CbJenisKelamin.Name = "CbJenisKelamin"
        Me.CbJenisKelamin.Size = New System.Drawing.Size(130, 22)
        Me.CbJenisKelamin.TabIndex = 10
        '
        'TxtNama
        '
        Me.TxtNama.Location = New System.Drawing.Point(107, 73)
        Me.TxtNama.Name = "TxtNama"
        Me.TxtNama.Size = New System.Drawing.Size(283, 20)
        Me.TxtNama.TabIndex = 9
        '
        'LbJurusan
        '
        Me.LbJurusan.AutoSize = True
        Me.LbJurusan.Location = New System.Drawing.Point(19, 191)
        Me.LbJurusan.Name = "LbJurusan"
        Me.LbJurusan.Size = New System.Drawing.Size(52, 14)
        Me.LbJurusan.TabIndex = 5
        Me.LbJurusan.Text = "Jurusan"
        '
        'LbAlamat
        '
        Me.LbAlamat.AutoSize = True
        Me.LbAlamat.Location = New System.Drawing.Point(21, 165)
        Me.LbAlamat.Name = "LbAlamat"
        Me.LbAlamat.Size = New System.Drawing.Size(36, 14)
        Me.LbAlamat.TabIndex = 4
        Me.LbAlamat.Text = "Email"
        '
        'LbTmptLahir
        '
        Me.LbTmptLahir.AutoSize = True
        Me.LbTmptLahir.Location = New System.Drawing.Point(20, 134)
        Me.LbTmptLahir.Name = "LbTmptLahir"
        Me.LbTmptLahir.Size = New System.Drawing.Size(61, 14)
        Me.LbTmptLahir.TabIndex = 3
        Me.LbTmptLahir.Text = "Nomor Hp"
        '
        'LbJenisKelamin
        '
        Me.LbJenisKelamin.AutoSize = True
        Me.LbJenisKelamin.Location = New System.Drawing.Point(18, 104)
        Me.LbJenisKelamin.Name = "LbJenisKelamin"
        Me.LbJenisKelamin.Size = New System.Drawing.Size(84, 14)
        Me.LbJenisKelamin.TabIndex = 2
        Me.LbJenisKelamin.Text = "Jenis Kelamin"
        '
        'LbNama
        '
        Me.LbNama.AutoSize = True
        Me.LbNama.Location = New System.Drawing.Point(19, 78)
        Me.LbNama.Name = "LbNama"
        Me.LbNama.Size = New System.Drawing.Size(37, 14)
        Me.LbNama.TabIndex = 1
        Me.LbNama.Text = "Nama"
        '
        'LabelNim
        '
        Me.LabelNim.AutoSize = True
        Me.LabelNim.Location = New System.Drawing.Point(19, 48)
        Me.LabelNim.Name = "LabelNim"
        Me.LabelNim.Size = New System.Drawing.Size(31, 14)
        Me.LabelNim.TabIndex = 0
        Me.LabelNim.Text = "NIDN"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.Control
        Me.Panel2.Controls.Add(Me.TxtNIDN)
        Me.Panel2.Controls.Add(Me.LbKdDosen)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.TxtEmail)
        Me.Panel2.Controls.Add(Me.LbkdProdi)
        Me.Panel2.Controls.Add(Me.CbJurusan)
        Me.Panel2.Controls.Add(Me.TxtNoHp)
        Me.Panel2.Controls.Add(Me.CbJenisKelamin)
        Me.Panel2.Controls.Add(Me.TxtNama)
        Me.Panel2.Controls.Add(Me.LbJurusan)
        Me.Panel2.Controls.Add(Me.LbAlamat)
        Me.Panel2.Controls.Add(Me.LbTmptLahir)
        Me.Panel2.Controls.Add(Me.LbJenisKelamin)
        Me.Panel2.Controls.Add(Me.LbNama)
        Me.Panel2.Controls.Add(Me.LabelNim)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(0, 55)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(409, 298)
        Me.Panel2.TabIndex = 4
        '
        'TxtNIDN
        '
        Me.TxtNIDN.Location = New System.Drawing.Point(107, 45)
        Me.TxtNIDN.Name = "TxtNIDN"
        Me.TxtNIDN.Size = New System.Drawing.Size(103, 20)
        Me.TxtNIDN.TabIndex = 21
        '
        'LbKdDosen
        '
        Me.LbKdDosen.BackColor = System.Drawing.Color.Khaki
        Me.LbKdDosen.Location = New System.Drawing.Point(107, 17)
        Me.LbKdDosen.Name = "LbKdDosen"
        Me.LbKdDosen.Size = New System.Drawing.Size(130, 20)
        Me.LbKdDosen.TabIndex = 20
        Me.LbKdDosen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(73, 14)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "Kode Dosen"
        '
        'TxtEmail
        '
        Me.TxtEmail.Location = New System.Drawing.Point(107, 159)
        Me.TxtEmail.Name = "TxtEmail"
        Me.TxtEmail.Size = New System.Drawing.Size(283, 20)
        Me.TxtEmail.TabIndex = 18
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(409, 55)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "BIODATA DOSEN"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(409, 55)
        Me.Panel1.TabIndex = 3
        '
        'FrmDosen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(409, 353)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FrmDosen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "INPUT DATA DOSEN"
        Me.Panel3.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BtnKeluar As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents BtnHapus As Button
    Friend WithEvents LbkdProdi As Label
    Friend WithEvents CbJurusan As ComboBox
    Friend WithEvents TxtNoHp As TextBox
    Friend WithEvents CbJenisKelamin As ComboBox
    Friend WithEvents TxtNama As TextBox
    Friend WithEvents LbJurusan As Label
    Friend WithEvents LbAlamat As Label
    Friend WithEvents LbTmptLahir As Label
    Friend WithEvents LbJenisKelamin As Label
    Friend WithEvents LbNama As Label
    Friend WithEvents LabelNim As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtEmail As TextBox
    Friend WithEvents LbKdDosen As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtNIDN As TextBox
    Friend WithEvents Panel1 As Panel
End Class
