<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMatkul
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
        Me.CbSemester = New System.Windows.Forms.ComboBox()
        Me.CbNamaJurusan = New System.Windows.Forms.ComboBox()
        Me.TxtKdMatkul = New System.Windows.Forms.TextBox()
        Me.LbStatus = New System.Windows.Forms.Label()
        Me.LbJurusan = New System.Windows.Forms.Label()
        Me.LbNamaMatkul = New System.Windows.Forms.Label()
        Me.LbTmptLahir = New System.Windows.Forms.Label()
        Me.LbNama = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.TxtNamaMatkul = New System.Windows.Forms.TextBox()
        Me.TxtTotalSemua = New System.Windows.Forms.Label()
        Me.TxtHasilPraktek = New System.Windows.Forms.Label()
        Me.TxtPraktekMatkul = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TxtHasilTeori = New System.Windows.Forms.Label()
        Me.TxtTeoriMatkul = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CbSKS = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CbNamaSemester = New System.Windows.Forms.ComboBox()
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
        Me.BtnKeluar.Location = New System.Drawing.Point(346, 16)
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
        Me.BtnSimpan.Location = New System.Drawing.Point(29, 16)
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
        Me.Panel3.Location = New System.Drawing.Point(0, 267)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(461, 68)
        Me.Panel3.TabIndex = 5
        '
        'BtnHapus
        '
        Me.BtnHapus.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.BtnHapus.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnHapus.Location = New System.Drawing.Point(187, 17)
        Me.BtnHapus.Name = "BtnHapus"
        Me.BtnHapus.Size = New System.Drawing.Size(83, 38)
        Me.BtnHapus.TabIndex = 12
        Me.BtnHapus.Text = "Hapus"
        Me.BtnHapus.UseVisualStyleBackColor = True
        '
        'CbSemester
        '
        Me.CbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbSemester.FormattingEnabled = True
        Me.CbSemester.Location = New System.Drawing.Point(124, 129)
        Me.CbSemester.Name = "CbSemester"
        Me.CbSemester.Size = New System.Drawing.Size(59, 22)
        Me.CbSemester.TabIndex = 15
        '
        'CbNamaJurusan
        '
        Me.CbNamaJurusan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbNamaJurusan.FormattingEnabled = True
        Me.CbNamaJurusan.Location = New System.Drawing.Point(124, 21)
        Me.CbNamaJurusan.Name = "CbNamaJurusan"
        Me.CbNamaJurusan.Size = New System.Drawing.Size(288, 22)
        Me.CbNamaJurusan.TabIndex = 14
        '
        'TxtKdMatkul
        '
        Me.TxtKdMatkul.Location = New System.Drawing.Point(124, 76)
        Me.TxtKdMatkul.Name = "TxtKdMatkul"
        Me.TxtKdMatkul.Size = New System.Drawing.Size(90, 20)
        Me.TxtKdMatkul.TabIndex = 11
        '
        'LbStatus
        '
        Me.LbStatus.Location = New System.Drawing.Point(20, 132)
        Me.LbStatus.Name = "LbStatus"
        Me.LbStatus.Size = New System.Drawing.Size(69, 20)
        Me.LbStatus.TabIndex = 6
        Me.LbStatus.Text = "Semester"
        '
        'LbJurusan
        '
        Me.LbJurusan.AutoSize = True
        Me.LbJurusan.Location = New System.Drawing.Point(19, 24)
        Me.LbJurusan.Name = "LbJurusan"
        Me.LbJurusan.Size = New System.Drawing.Size(85, 14)
        Me.LbJurusan.TabIndex = 5
        Me.LbJurusan.Text = "Nama Jurusan"
        '
        'LbNamaMatkul
        '
        Me.LbNamaMatkul.AutoSize = True
        Me.LbNamaMatkul.Location = New System.Drawing.Point(20, 106)
        Me.LbNamaMatkul.Name = "LbNamaMatkul"
        Me.LbNamaMatkul.Size = New System.Drawing.Size(77, 14)
        Me.LbNamaMatkul.TabIndex = 4
        Me.LbNamaMatkul.Text = "Nama Matkul"
        '
        'LbTmptLahir
        '
        Me.LbTmptLahir.AutoSize = True
        Me.LbTmptLahir.Location = New System.Drawing.Point(19, 79)
        Me.LbTmptLahir.Name = "LbTmptLahir"
        Me.LbTmptLahir.Size = New System.Drawing.Size(75, 14)
        Me.LbTmptLahir.TabIndex = 3
        Me.LbTmptLahir.Text = "Kode Matkul"
        '
        'LbNama
        '
        Me.LbNama.AutoSize = True
        Me.LbNama.Location = New System.Drawing.Point(19, 52)
        Me.LbNama.Name = "LbNama"
        Me.LbNama.Size = New System.Drawing.Size(95, 14)
        Me.LbNama.TabIndex = 1
        Me.LbNama.Text = "Nama Semester"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.Control
        Me.Panel2.Controls.Add(Me.TxtNamaMatkul)
        Me.Panel2.Controls.Add(Me.TxtTotalSemua)
        Me.Panel2.Controls.Add(Me.TxtHasilPraktek)
        Me.Panel2.Controls.Add(Me.TxtPraktekMatkul)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.TxtHasilTeori)
        Me.Panel2.Controls.Add(Me.TxtTeoriMatkul)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.CbSKS)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.CbNamaSemester)
        Me.Panel2.Controls.Add(Me.CbSemester)
        Me.Panel2.Controls.Add(Me.CbNamaJurusan)
        Me.Panel2.Controls.Add(Me.TxtKdMatkul)
        Me.Panel2.Controls.Add(Me.LbStatus)
        Me.Panel2.Controls.Add(Me.LbJurusan)
        Me.Panel2.Controls.Add(Me.LbNamaMatkul)
        Me.Panel2.Controls.Add(Me.LbTmptLahir)
        Me.Panel2.Controls.Add(Me.LbNama)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(0, 43)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(461, 292)
        Me.Panel2.TabIndex = 4
        '
        'TxtNamaMatkul
        '
        Me.TxtNamaMatkul.Location = New System.Drawing.Point(124, 103)
        Me.TxtNamaMatkul.Name = "TxtNamaMatkul"
        Me.TxtNamaMatkul.Size = New System.Drawing.Size(288, 20)
        Me.TxtNamaMatkul.TabIndex = 27
        '
        'TxtTotalSemua
        '
        Me.TxtTotalSemua.BackColor = System.Drawing.Color.Khaki
        Me.TxtTotalSemua.Location = New System.Drawing.Point(417, 187)
        Me.TxtTotalSemua.Name = "TxtTotalSemua"
        Me.TxtTotalSemua.Size = New System.Drawing.Size(26, 20)
        Me.TxtTotalSemua.TabIndex = 26
        '
        'TxtHasilPraktek
        '
        Me.TxtHasilPraktek.BackColor = System.Drawing.Color.Khaki
        Me.TxtHasilPraktek.Location = New System.Drawing.Point(386, 187)
        Me.TxtHasilPraktek.Name = "TxtHasilPraktek"
        Me.TxtHasilPraktek.Size = New System.Drawing.Size(26, 20)
        Me.TxtHasilPraktek.TabIndex = 23
        '
        'TxtPraktekMatkul
        '
        Me.TxtPraktekMatkul.Location = New System.Drawing.Point(332, 187)
        Me.TxtPraktekMatkul.Name = "TxtPraktekMatkul"
        Me.TxtPraktekMatkul.Size = New System.Drawing.Size(51, 20)
        Me.TxtPraktekMatkul.TabIndex = 25
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(238, 190)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(90, 14)
        Me.Label5.TabIndex = 24
        Me.Label5.Text = "Praktek Matkul"
        '
        'TxtHasilTeori
        '
        Me.TxtHasilTeori.BackColor = System.Drawing.Color.Khaki
        Me.TxtHasilTeori.Location = New System.Drawing.Point(188, 188)
        Me.TxtHasilTeori.Name = "TxtHasilTeori"
        Me.TxtHasilTeori.Size = New System.Drawing.Size(26, 20)
        Me.TxtHasilTeori.TabIndex = 18
        '
        'TxtTeoriMatkul
        '
        Me.TxtTeoriMatkul.Location = New System.Drawing.Point(124, 188)
        Me.TxtTeoriMatkul.Name = "TxtTeoriMatkul"
        Me.TxtTeoriMatkul.Size = New System.Drawing.Size(59, 20)
        Me.TxtTeoriMatkul.TabIndex = 22
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 191)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 14)
        Me.Label3.TabIndex = 21
        Me.Label3.Text = "Teori Matkul"
        '
        'CbSKS
        '
        Me.CbSKS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbSKS.FormattingEnabled = True
        Me.CbSKS.Location = New System.Drawing.Point(124, 158)
        Me.CbSKS.Name = "CbSKS"
        Me.CbSKS.Size = New System.Drawing.Size(59, 22)
        Me.CbSKS.TabIndex = 20
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(20, 162)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 22)
        Me.Label2.TabIndex = 19
        Me.Label2.Text = "SKS"
        '
        'CbNamaSemester
        '
        Me.CbNamaSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbNamaSemester.FormattingEnabled = True
        Me.CbNamaSemester.Location = New System.Drawing.Point(124, 49)
        Me.CbNamaSemester.Name = "CbNamaSemester"
        Me.CbNamaSemester.Size = New System.Drawing.Size(90, 22)
        Me.CbNamaSemester.TabIndex = 18
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(461, 43)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "DATA MASTER MATAKULIAH"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(461, 43)
        Me.Panel1.TabIndex = 3
        '
        'FrmMatkul
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(461, 335)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FrmMatkul"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "INPUT DATA MATKUL"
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
    Friend WithEvents CbSemester As ComboBox
    Friend WithEvents CbNamaJurusan As ComboBox
    Friend WithEvents TxtKdMatkul As TextBox
    Friend WithEvents LbStatus As Label
    Friend WithEvents LbJurusan As Label
    Friend WithEvents LbNamaMatkul As Label
    Friend WithEvents LbTmptLahir As Label
    Friend WithEvents LbNama As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TxtHasilPraktek As Label
    Friend WithEvents TxtPraktekMatkul As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtHasilTeori As Label
    Friend WithEvents TxtTeoriMatkul As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents CbSKS As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents CbNamaSemester As ComboBox
    Friend WithEvents TxtTotalSemua As Label
    Friend WithEvents TxtNamaMatkul As TextBox
End Class
