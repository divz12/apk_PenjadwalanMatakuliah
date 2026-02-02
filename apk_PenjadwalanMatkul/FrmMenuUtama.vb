Public Class FrmMenuUtama

    Private Sub FrmMenuUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataMasterToolStripMenuItem.Enabled = False
        DataTransaksiToolStripMenuItem.Enabled = False
        DataLaporanToolStripMenuItem.Enabled = False
        HelpToolStripMenuItem.Enabled = False

        FrmLogin.ShowDialog()
    End Sub

    'Private Sub LoginToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoginToolStripMenuItem.Click
    '    FrmLogin.ShowDialog()
    '    FrmLogin.MdiParent = Me
    'End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        'menutup form login
        FrmLogin.Close()
        LoginToolStripMenuItem.Enabled = True
        LogoutToolStripMenuItem.Enabled = False

        'menonaktifkan menu user
        DataMasterToolStripMenuItem.Enabled = False
        DataTransaksiToolStripMenuItem.Enabled = False
        DataLaporanToolStripMenuItem.Enabled = False
        HelpToolStripMenuItem.Enabled = False
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Pesan = MsgBox("Apakah Anda yakin ingin keluar dari program?", vbQuestion + vbYesNo, "Konfirmasi Keluar")

        If Pesan = vbYes Then
            Me.Close()
        End If
    End Sub

    Private Sub DataJurusanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataJurusanToolStripMenuItem.Click
        FrmDataJurusan.Show()
        FrmDataJurusan.MdiParent = Me
    End Sub

    Private Sub DataHariToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataHariToolStripMenuItem.Click
        FrmDataHari.Show()
        FrmDataHari.MdiParent = Me
    End Sub

    Private Sub DataRuangKelasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataRuangKelasToolStripMenuItem.Click
        FrmDataRuangKelas.Show()
        FrmDataRuangKelas.MdiParent = Me
    End Sub

    Private Sub DataDosenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataDosenToolStripMenuItem.Click
        FrmDataDosen.Show()
        FrmDataDosen.MdiParent = Me
    End Sub

    Private Sub DataMataKuliahToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataMataKuliahToolStripMenuItem.Click
        FrmDataMatkul.Show()
        FrmDataMatkul.MdiParent = Me
    End Sub

    Private Sub DataDosenPengampuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataDosenPengampuToolStripMenuItem.Click
        FrmDataDosenPengampu.Show()
        FrmDataDosenPengampu.MdiParent = Me
    End Sub

    Private Sub DataPenjadwalanMatakuliahDosenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataPenjadwalanMatakuliahDosenToolStripMenuItem.Click
        FrmDataPenjaMatkul.Show()
        FrmDataPenjaMatkul.MdiParent = Me
    End Sub

    Private Sub LaporanDataDosenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LaporanDataDosenToolStripMenuItem.Click
        FrmLapDataDosen.Show()
        FrmLapDataDosen.MdiParent = Me
    End Sub

    Private Sub LaporanDataMatakuliahPerSemesterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LaporanDataMatakuliahPerSemesterToolStripMenuItem.Click
        FrmLapDataMatkul.Show()
        FrmLapDataMatkul.MdiParent = Me
    End Sub

    Private Sub LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LaporanDataDosenPengampuMatakuliahBerdasarkanTahunAkademikToolStripMenuItem.Click
        FrmLapDosenPengampu.Show()
        FrmLapDosenPengampu.MdiParent = Me
    End Sub

    Private Sub LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LaporanPenjadwalanMatakuliahBerdasarkanTahunAkademikToolStripMenuItem.Click
        FrmLapDataPenjadMatkul.Show()
        FrmLapDataPenjadMatkul.MdiParent = Me
    End Sub

    Private Sub AboutBoxToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutBoxToolStripMenuItem.Click
        FrmAboutBox.Show()
        FrmAboutBox.MdiParent = Me
    End Sub

    Private Sub LoginToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoginToolStripMenuItem.Click
        FrmLogin.Show()
        FrmLogin.MdiParent = Me
    End Sub
End Class