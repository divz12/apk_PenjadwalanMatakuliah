<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMenuUtama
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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.AdminToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LoginToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LogoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataJurusanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataHariToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataRuangKelasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataDosenToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataMataKuliahToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataTransaksiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataDosenPengampuToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataPenjadwalanMatakuliahDosenToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DataLaporanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LaporanDataDosenToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LaporanDataMatakuliahPerSemesterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutBoxToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AdminToolStripMenuItem, Me.DataMasterToolStripMenuItem, Me.DataTransaksiToolStripMenuItem, Me.DataLaporanToolStripMenuItem, Me.HelpToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(762, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'AdminToolStripMenuItem
        '
        Me.AdminToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LoginToolStripMenuItem, Me.LogoutToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.AdminToolStripMenuItem.Name = "AdminToolStripMenuItem"
        Me.AdminToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.AdminToolStripMenuItem.Text = "File"
        '
        'LoginToolStripMenuItem
        '
        Me.LoginToolStripMenuItem.Name = "LoginToolStripMenuItem"
        Me.LoginToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.LoginToolStripMenuItem.Text = "Login"
        '
        'LogoutToolStripMenuItem
        '
        Me.LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
        Me.LogoutToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.LogoutToolStripMenuItem.Text = "Logout"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'DataMasterToolStripMenuItem
        '
        Me.DataMasterToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DataJurusanToolStripMenuItem, Me.DataHariToolStripMenuItem, Me.DataRuangKelasToolStripMenuItem, Me.DataDosenToolStripMenuItem, Me.DataMataKuliahToolStripMenuItem})
        Me.DataMasterToolStripMenuItem.Name = "DataMasterToolStripMenuItem"
        Me.DataMasterToolStripMenuItem.Size = New System.Drawing.Size(82, 20)
        Me.DataMasterToolStripMenuItem.Text = "Data Master"
        '
        'DataJurusanToolStripMenuItem
        '
        Me.DataJurusanToolStripMenuItem.Name = "DataJurusanToolStripMenuItem"
        Me.DataJurusanToolStripMenuItem.Size = New System.Drawing.Size(165, 22)
        Me.DataJurusanToolStripMenuItem.Text = "Data Jurusan"
        '
        'DataHariToolStripMenuItem
        '
        Me.DataHariToolStripMenuItem.Name = "DataHariToolStripMenuItem"
        Me.DataHariToolStripMenuItem.Size = New System.Drawing.Size(165, 22)
        Me.DataHariToolStripMenuItem.Text = "Data Hari"
        '
        'DataRuangKelasToolStripMenuItem
        '
        Me.DataRuangKelasToolStripMenuItem.Name = "DataRuangKelasToolStripMenuItem"
        Me.DataRuangKelasToolStripMenuItem.Size = New System.Drawing.Size(165, 22)
        Me.DataRuangKelasToolStripMenuItem.Text = "Data Ruang Kelas"
        '
        'DataDosenToolStripMenuItem
        '
        Me.DataDosenToolStripMenuItem.Name = "DataDosenToolStripMenuItem"
        Me.DataDosenToolStripMenuItem.Size = New System.Drawing.Size(165, 22)
        Me.DataDosenToolStripMenuItem.Text = "Data Dosen"
        '
        'DataMataKuliahToolStripMenuItem
        '
        Me.DataMataKuliahToolStripMenuItem.Name = "DataMataKuliahToolStripMenuItem"
        Me.DataMataKuliahToolStripMenuItem.Size = New System.Drawing.Size(165, 22)
        Me.DataMataKuliahToolStripMenuItem.Text = "Data Mata Kuliah"
        '
        'DataTransaksiToolStripMenuItem
        '
        Me.DataTransaksiToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DataDosenPengampuToolStripMenuItem, Me.DataPenjadwalanMatakuliahDosenToolStripMenuItem})
        Me.DataTransaksiToolStripMenuItem.Name = "DataTransaksiToolStripMenuItem"
        Me.DataTransaksiToolStripMenuItem.Size = New System.Drawing.Size(94, 20)
        Me.DataTransaksiToolStripMenuItem.Text = "Data Transaksi"
        '
        'DataDosenPengampuToolStripMenuItem
        '
        Me.DataDosenPengampuToolStripMenuItem.Name = "DataDosenPengampuToolStripMenuItem"
        Me.DataDosenPengampuToolStripMenuItem.Size = New System.Drawing.Size(266, 22)
        Me.DataDosenPengampuToolStripMenuItem.Text = "Data Dosen Pengampu"
        '
        'DataPenjadwalanMatakuliahDosenToolStripMenuItem
        '
        Me.DataPenjadwalanMatakuliahDosenToolStripMenuItem.Name = "DataPenjadwalanMatakuliahDosenToolStripMenuItem"
        Me.DataPenjadwalanMatakuliahDosenToolStripMenuItem.Size = New System.Drawing.Size(266, 22)
        Me.DataPenjadwalanMatakuliahDosenToolStripMenuItem.Text = "Data Penjadwalan Matakuliah Dosen"
        '
        'DataLaporanToolStripMenuItem
        '
        Me.DataLaporanToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LaporanDataDosenToolStripMenuItem, Me.LaporanDataMatakuliahPerSemesterToolStripMenuItem, Me.LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem, Me.LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem})
        Me.DataLaporanToolStripMenuItem.Name = "DataLaporanToolStripMenuItem"
        Me.DataLaporanToolStripMenuItem.Size = New System.Drawing.Size(89, 20)
        Me.DataLaporanToolStripMenuItem.Text = "Data Laporan"
        '
        'LaporanDataDosenToolStripMenuItem
        '
        Me.LaporanDataDosenToolStripMenuItem.Name = "LaporanDataDosenToolStripMenuItem"
        Me.LaporanDataDosenToolStripMenuItem.Size = New System.Drawing.Size(462, 22)
        Me.LaporanDataDosenToolStripMenuItem.Text = "Laporan Data Dosen"
        '
        'LaporanDataMatakuliahPerSemesterToolStripMenuItem
        '
        Me.LaporanDataMatakuliahPerSemesterToolStripMenuItem.Name = "LaporanDataMatakuliahPerSemesterToolStripMenuItem"
        Me.LaporanDataMatakuliahPerSemesterToolStripMenuItem.Size = New System.Drawing.Size(462, 22)
        Me.LaporanDataMatakuliahPerSemesterToolStripMenuItem.Text = "Laporan Data Matakuliah per semester"
        '
        'LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem
        '
        Me.LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem.Name = "LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem"
        Me.LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem.Size = New System.Drawing.Size(462, 22)
        Me.LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem.Text = "Laporan Data Dosen Pengampu Matakuliah berdasarkan Tahun Akademik"
        '
        'LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem
        '
        Me.LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem.Name = "LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem"
        Me.LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem.Size = New System.Drawing.Size(462, 22)
        Me.LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem.Text = "Laporan Penjadwalan Matakuliah berdasarkan Tahun Akademik"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AboutBoxToolStripMenuItem})
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(44, 20)
        Me.HelpToolStripMenuItem.Text = "Help"
        '
        'AboutBoxToolStripMenuItem
        '
        Me.AboutBoxToolStripMenuItem.Name = "AboutBoxToolStripMenuItem"
        Me.AboutBoxToolStripMenuItem.Size = New System.Drawing.Size(129, 22)
        Me.AboutBoxToolStripMenuItem.Text = "About Box"
        '
        'FrmMenuUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(762, 413)
        Me.ControlBox = False
        Me.Controls.Add(Me.MenuStrip1)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "FrmMenuUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "MENU UTAMA"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AdminToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoginToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataMasterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataJurusanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataHariToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataRuangKelasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataDosenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataMataKuliahToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataTransaksiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataDosenPengampuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataPenjadwalanMatakuliahDosenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataLaporanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LaporanDataDosenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LaporanDataMatakuliahPerSemesterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutBoxToolStripMenuItem As ToolStripMenuItem
End Class
