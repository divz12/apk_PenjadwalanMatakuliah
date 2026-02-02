Imports MySql.Data.MySqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Public Class FrmLapDataPenjadMatkul

    Private isloading As Boolean = True

    Private Function BuatParam(nama As String, nilai As String) As ParameterField
        Dim pf As New ParameterField()
        pf.Name = nama

        Dim dv As New ParameterDiscreteValue()
        dv.Value = nilai

        pf.CurrentValues.Clear()
        pf.CurrentValues.Add(dv)

        Return pf
    End Function

    Sub TampilkanFilterNamaProdi()
        Call KoneksiDb()
        Kode_Jurusan = ""

        CMD = New MySqlCommand("SELECT tbl_prodi.Nm_Prodi
                                FROM tbl_prodi
                                ORDER BY tbl_prodi.Kd_Prodi", DbKoneksi)

        DR = CMD.ExecuteReader
        CbNamaJurusan.Items.Clear()
        Do While DR.Read
            CbNamaJurusan.Items.Add(DR.Item("Nm_Prodi"))
        Loop
        DR.Close()
    End Sub

    Sub TampilkanFilterTahunAkademik()
        Call KoneksiDb()

        If CbNamaJurusan.SelectedIndex < 0 OrElse CbNamaJurusan.Text.Trim() = "" Then Exit Sub

        CMD = New MySqlCommand("SELECT DISTINCT Tahun_Akademik
                                FROM vlappenjadwalan
                                WHERE Nm_Prodi = @prodi
                                ORDER BY Tahun_Akademik DESC", DbKoneksi)
        CMD.Parameters.Clear()
        CMD.Parameters.AddWithValue("@prodi", CbNamaJurusan.Text.Trim())

        DR = CMD.ExecuteReader
        CbTahunAkademik.Items.Clear()
        Do While DR.Read
            CbTahunAkademik.Items.Add(DR.Item("Tahun_Akademik"))
        Loop
        DR.Close()

        CbTahunAkademik.SelectedIndex = -1
    End Sub

    Sub TampilkanFilterKelas()
        Call KoneksiDb()

        If CbNamaJurusan.Text.Trim() = "" Then Exit Sub
        If CbTahunAkademik.Text.Trim() = "" Then Exit Sub
        If CbSemester.Text.Trim() = "" Then Exit Sub

        CMD = New MySqlCommand("SELECT DISTINCT Nama_Kelas
                                FROM vlappenjadwalan
                                WHERE Nm_Prodi = @prodi
                                  AND Tahun_Akademik = @tahun
                                  AND Nama_Semester = @sem
                                ORDER BY Nama_Kelas", DbKoneksi)
        CMD.Parameters.Clear()
        CMD.Parameters.AddWithValue("@prodi", CbNamaJurusan.Text.Trim())
        CMD.Parameters.AddWithValue("@tahun", CbTahunAkademik.Text.Trim())
        CMD.Parameters.AddWithValue("@sem", CbSemester.Text.Trim())

        DR = CMD.ExecuteReader
        CbKelas.Items.Clear()
        Do While DR.Read
            CbKelas.Items.Add(DR.Item("Nama_Kelas"))
        Loop
        DR.Close()

        CbKelas.SelectedIndex = -1
    End Sub

    Private Sub FrmLapDataPenjadMatkul_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isloading = True

        Call TampilkanFilterNamaProdi()

        CbSemester.Items.Clear()
        CbSemester.Items.Add("GANJIL")
        CbSemester.Items.Add("GENAP")
        CbSemester.SelectedIndex = -1

        CbTahunAkademik.Items.Clear()
        CbKelas.Items.Clear()

        isloading = False

        'CrystalReportViewer1.EnableParameterPrompt = False
        'CrystalReportViewer1.ShowParameterPanelButton = False
    End Sub

    Private Sub CbNamaJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNamaJurusan.SelectedIndexChanged
        If isloading Then Exit Sub
        If CbNamaJurusan.SelectedIndex < 0 Then Exit Sub

        Call KoneksiDb()

        CMD = New MySqlCommand("SELECT Kd_Prodi FROM tbl_prodi WHERE Nm_Prodi = @Nm", DbKoneksi)
        CMD.Parameters.Clear()
        CMD.Parameters.AddWithValue("@Nm", CbNamaJurusan.Text.Trim())

        DR = CMD.ExecuteReader
        If DR.Read() Then
            Kode_Jurusan = DR("Kd_Prodi").ToString()
        End If
        DR.Close()

        CbTahunAkademik.Items.Clear()
        CbKelas.Items.Clear()
        Call TampilkanFilterTahunAkademik()
    End Sub

    Private Sub CbTahunAkademik_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbTahunAkademik.SelectedIndexChanged
        If isloading Then Exit Sub
        If CbTahunAkademik.SelectedIndex < 0 Then Exit Sub

        CbKelas.Items.Clear()
        If CbSemester.Text.Trim() <> "" Then
            Call TampilkanFilterKelas()
        End If
    End Sub

    Private Sub CbSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbSemester.SelectedIndexChanged
        If isloading Then Exit Sub
        If CbSemester.SelectedIndex < 0 Then Exit Sub

        CbKelas.Items.Clear()
        If CbTahunAkademik.Text.Trim() <> "" Then
            Call TampilkanFilterKelas()
        End If
    End Sub

    Function ValidasiDataLaporan() As Boolean
        Try
            Call KoneksiDb()

            QUERY = "SELECT COUNT(*)
                     FROM vlappenjadwalan
                     WHERE Nm_Prodi = @prodi
                       AND Nama_Semester = @sem
                       AND Tahun_Akademik = @tahun
                       AND Nama_Kelas = @kelas"

            CMD = New MySqlCommand(QUERY, DbKoneksi)
            CMD.Parameters.Clear()
            CMD.Parameters.AddWithValue("@prodi", CbNamaJurusan.Text.Trim())
            CMD.Parameters.AddWithValue("@sem", CbSemester.Text.Trim())
            CMD.Parameters.AddWithValue("@tahun", CbTahunAkademik.Text.Trim())
            CMD.Parameters.AddWithValue("@kelas", CbKelas.Text.Trim())

            Dim jumlah As Integer = Convert.ToInt32(CMD.ExecuteScalar())
            Return (jumlah > 0)

        Catch ex As Exception
            MsgBox("Kesalahan Validasi Laporan: " & ex.Message, vbCritical)
            Return False
        End Try
    End Function

    Private Sub BtnCetak_Click(sender As Object, e As EventArgs) Handles BtnCetak.Click
        Try
            If CbNamaJurusan.Text.Trim() = "" Then MsgBox("Pilih Jurusan!", vbExclamation) : Exit Sub
            If CbSemester.Text.Trim() = "" Then MsgBox("Pilih Semester!", vbExclamation) : Exit Sub
            If CbTahunAkademik.Text.Trim() = "" Then MsgBox("Pilih Tahun Akademik!", vbExclamation) : Exit Sub
            If CbKelas.Text.Trim() = "" Then MsgBox("Pilih Kelas!", vbExclamation) : Exit Sub

            Dim rptPath As String = Application.StartupPath & "\Laporan\CryPenjadwalan.rpt"

            Dim rpt As New ReportDocument
            rpt.Load(rptPath)

            Dim prodi As String = CbNamaJurusan.Text.Trim().Replace("'", "''").ToUpper()
            Dim sem As String = CbSemester.Text.Trim().Replace("'", "''").ToUpper()
            Dim tahun As String = CbTahunAkademik.Text.Trim().Replace("'", "''")
            Dim kelas As String = CbKelas.Text.Trim().Replace("'", "''").ToUpper()

            CrystalReportViewer1.SelectionFormula =
                "UpperCase(Trim({vlappenjadwalan1.Nm_Prodi})) = '" & prodi & "' AND " &
                "UpperCase(Trim({vlappenjadwalan1.Nama_Semester})) = '" & sem & "' AND " &
                "Trim({vlappenjadwalan1.Tahun_Akademik}) = '" & tahun & "' AND " &
                "UpperCase(Trim({vlappenjadwalan1.Nama_Kelas})) = '" & kelas & "'"

            CrystalReportViewer1.ReportSource = rpt
            CrystalReportViewer1.RefreshReport()


        Catch ex As Exception
            MsgBox("Gagal cetak: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If BtnKeluar.Text = "Keluar" Then
            If MsgBox("Apakah anda yakin ingin keluar?!", vbQuestion + vbYesNo, "Informasi") = vbYes Then
                Me.Close()
            End If
        End If
    End Sub

End Class
