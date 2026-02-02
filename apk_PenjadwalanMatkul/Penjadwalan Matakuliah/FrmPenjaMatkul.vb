Imports MySql.Data.MySqlClient

Public Class FrmPenjaMatkul

    Private isLoading As Boolean = True

    Private Sub FrmPenjaMatkul_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isLoading = True
        IsiComboHari()
        IsiComboRuang()
        isLoading = False
    End Sub

    Private Sub IsiComboHari()
        Try
            Dim keepText As String = CbNamaHari.Text

            Call KoneksiDb()
            Dim dt As New DataTable
            Using da As New MySqlDataAdapter("SELECT Id_Hari, Nm_Hari FROM tbl_hari ORDER BY Nm_Hari", DbKoneksi)
                da.Fill(dt)
            End Using

            CbNamaHari.DataSource = dt
            CbNamaHari.DisplayMember = "Nm_Hari"
            CbNamaHari.ValueMember = "Id_Hari"
            CbNamaHari.SelectedIndex = -1

            If keepText <> "" Then CbNamaHari.Text = keepText

        Catch ex As Exception
            MsgBox("Gagal load Hari: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub IsiComboRuang()
        Try
            Dim keepText As String = CbRuangKelas.Text

            Call KoneksiDb()
            Dim dt As New DataTable
            Using da As New MySqlDataAdapter("SELECT Kd_Ruangan, Nm_Ruangan FROM tbl_ruangkelas ORDER BY Nm_Ruangan", DbKoneksi)
                da.Fill(dt)
            End Using

            CbRuangKelas.DataSource = dt
            CbRuangKelas.DisplayMember = "Nm_Ruangan"
            CbRuangKelas.ValueMember = "Kd_Ruangan"
            CbRuangKelas.SelectedIndex = -1

            If keepText <> "" Then CbRuangKelas.Text = keepText

        Catch ex As Exception
            MsgBox("Gagal load Ruangan: " & ex.Message, vbCritical)
        End Try
    End Sub

    ' RESET FORM
    Sub ResetForm()
        TxtKdPengampu.Clear()
        TxtKdPengampu.ReadOnly = False
        TxtJamAwal.Clear()
        TxtJamAkhir.Clear()

        TxtKdDosen.Text = ""
        LbNIDN.Text = ""
        LbNamaDosen.Text = ""
        TxtKdMatkul.Text = ""
        LbNamaMatkul.Text = ""
        LbSKS.Text = "0"
        LbSKSTeori.Text = "0"
        LbSKSPraktek.Text = "0"
        LbSMTR.Text = "0"

        Dim combos() As ComboBox = {CbNamaHari, CbRuangKelas, CbTahunAkademik, CbSemester, CbNamaJurusan}
        For Each cb In combos
            cb.SelectedIndex = -1
            cb.Text = ""
        Next

        BtnSimpan.Enabled = False
        BtnSimpan.Text = "Simpam"
        BtnSimpan.BackColor = Color.Red

        BtnKeluar.Text = "Keluar"

        BtnHapus.Enabled = False
        BtnHapus.BackColor = Color.Red
    End Sub

    ' BERSIHKAN DETAIL
    Sub BersihkanKotakBesar()
        TxtKdDosen.Text = ""
        LbNIDN.Text = ""
        LbNamaDosen.Text = ""
        TxtKdMatkul.Text = ""
        LbNamaMatkul.Text = ""
        LbSKS.Text = ""
        LbSKSTeori.Text = ""
        LbSKSPraktek.Text = ""
        LbSMTR.Text = ""
    End Sub

    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        If TxtKdPengampu.Text = "" Then
            MsgBox("Isi dulu Kode Pengampunya!", vbExclamation)
            Exit Sub
        End If

        Try
            Call KoneksiDb()

            Dim sqlCek As String = "SELECT COUNT(*) FROM tbl_jadwal_matkul WHERE KdPengampu = @kd"
            Using cmdCek As New MySqlCommand(sqlCek, DbKoneksi)
                cmdCek.Parameters.AddWithValue("@kd", TxtKdPengampu.Text)

                If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then
                    MsgBox("Kode Ini SUDAH TERJADWAL!", vbInformation, "Informasi")
                    Exit Sub
                End If
            End Using

            Dim sqlAmbil As String =
                "SELECT d.Kd_Dosen, d.Nidn_Dosen, d.Nm_Dosen, " &
                "m.Kd_Matakuliah, m.Nm_Matakuliah, m.Sks_Matakuliah, m.Teori_Matakuliah, " &
                "m.Praktek_Matakuliah, m.Semester_Matakuliah " &
                "FROM tbl_pengampu_matakuliah dp " &
                "JOIN tbl_dosen d ON dp.Kd_Dosen = d.Kd_Dosen " &
                "JOIN tbl_matakuliah m ON dp.Kd_Matakuliah = m.Kd_Matakuliah " &
                "WHERE dp.KdPengampu = @kd"

            Using cmdAmbil As New MySqlCommand(sqlAmbil, DbKoneksi)
                cmdAmbil.Parameters.AddWithValue("@kd", TxtKdPengampu.Text)

                Using dr As MySqlDataReader = cmdAmbil.ExecuteReader()
                    If dr.Read() Then
                        TxtKdDosen.Text = dr("Kd_Dosen").ToString()
                        LbNIDN.Text = dr("Nidn_Dosen").ToString()
                        LbNamaDosen.Text = dr("Nm_Dosen").ToString()
                        TxtKdMatkul.Text = dr("Kd_Matakuliah").ToString()
                        LbNamaMatkul.Text = dr("Nm_Matakuliah").ToString()
                        LbSKS.Text = dr("Sks_Matakuliah").ToString()
                        LbSKSTeori.Text = dr("Teori_Matakuliah").ToString()
                        LbSKSPraktek.Text = dr("Praktek_Matakuliah").ToString()
                        LbSMTR.Text = dr("Semester_Matakuliah").ToString()

                        BtnSimpan.Enabled = True
                        MsgBox("Data Pengampu Ditemukan!", vbInformation)
                    Else
                        MsgBox("Kode Pengampu tidak ditemukan!", vbExclamation)
                        BersihkanKotakBesar()
                    End If
                End Using
            End Using

        Catch ex As Exception
            MsgBox("Error SQL: " & ex.Message, vbCritical)
        End Try
    End Sub

    'cek bentrok jadwal
    Function CekBentrokJadwal() As Boolean
        Try
            ' Validasi jam
            Dim tAwal As TimeSpan
            Dim tAkhir As TimeSpan
            If Not TimeSpan.TryParse(TxtJamAwal.Text, tAwal) OrElse Not TimeSpan.TryParse(TxtJamAkhir.Text, tAkhir) Then
                MsgBox("Format jam salah. Contoh: 08:00", vbExclamation)
                Return True
            End If
            If tAkhir <= tAwal Then
                MsgBox("Jam Akhir harus lebih besar dari Jam Awal.", vbExclamation)
                Return True
            End If

            If CbNamaHari.SelectedIndex = -1 OrElse CbRuangKelas.SelectedIndex = -1 Then
                MsgBox("Pilih Hari dan Ruangan dulu.", vbExclamation)
                Return True
            End If

            Dim idHari As String = CbNamaHari.SelectedValue.ToString()
            Dim kdRuang As String = CbRuangKelas.SelectedValue.ToString()

            Dim kdDosen As Integer = 0
            Integer.TryParse(TxtKdDosen.Text, kdDosen)

            Call KoneksiDb()

            Dim sqlBase As String =
                "SELECT j.JamAwal, j.JamAkhir, m.Nm_Matakuliah, r.Nm_Ruangan " &
                "FROM tbl_jadwal_matkul j " &
                "JOIN tbl_pengampu_matakuliah p ON j.KdPengampu = p.KdPengampu " &
                "JOIN tbl_matakuliah m ON p.Kd_Matakuliah = m.Kd_Matakuliah " &
                "JOIN tbl_ruangkelas r ON j.Kd_Ruangan = r.Kd_Ruangan " &
                "WHERE j.Id_Hari = @idHari " &
                "AND (@awal < j.JamAkhir AND @akhir > j.JamAwal) " &
                "AND j.KdPengampu <> @kd "

            ' A. Bentrok ruangan
            Dim sqlRuang As String = sqlBase & " AND j.Kd_Ruangan = @kdRuang"
            Using cmdR As New MySqlCommand(sqlRuang, DbKoneksi)
                cmdR.Parameters.AddWithValue("@idHari", idHari)
                cmdR.Parameters.Add("@awal", MySqlDbType.Time).Value = tAwal
                cmdR.Parameters.Add("@akhir", MySqlDbType.Time).Value = tAkhir
                cmdR.Parameters.AddWithValue("@kd", TxtKdPengampu.Text)
                cmdR.Parameters.AddWithValue("@kdRuang", kdRuang)

                Using drR As MySqlDataReader = cmdR.ExecuteReader()
                    If drR.Read() Then
                        MsgBox("⚠ RUANGAN BENTROK!" & vbCrLf &
                               "Ruangan: " & CbRuangKelas.Text & vbCrLf &
                               "Dipakai matkul: " & drR("Nm_Matakuliah").ToString(), vbCritical)
                        Return True
                    End If
                End Using
            End Using

            ' B. Bentrok dosen
            If kdDosen > 0 Then
                Dim sqlDosen As String = sqlBase & " AND p.Kd_Dosen = @kdDosen"
                Using cmdD As New MySqlCommand(sqlDosen, DbKoneksi)
                    cmdD.Parameters.AddWithValue("@idHari", idHari)
                    cmdD.Parameters.Add("@awal", MySqlDbType.Time).Value = tAwal
                    cmdD.Parameters.Add("@akhir", MySqlDbType.Time).Value = tAkhir
                    cmdD.Parameters.AddWithValue("@kd", TxtKdPengampu.Text)
                    cmdD.Parameters.AddWithValue("@kdDosen", kdDosen)

                    Using drD As MySqlDataReader = cmdD.ExecuteReader()
                        If drD.Read() Then
                            MsgBox("⚠ DOSEN BENTROK!" & vbCrLf &
                                   "Dosen: " & LbNamaDosen.Text & vbCrLf &
                                   "Sedang mengajar: " & drD("Nm_Matakuliah").ToString(), vbCritical)
                            Return True
                        End If
                    End Using
                End Using
            End If

            Return False

        Catch ex As Exception
            MsgBox("Error Cek Bentrok: " & ex.Message, vbCritical)
            Return True
        End Try
    End Function

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        Try
            If TxtKdPengampu.Text = "" OrElse CbNamaHari.SelectedIndex = -1 OrElse CbRuangKelas.SelectedIndex = -1 Then
                MsgBox("Data belum lengkap, silahkan lengkapi dulu!", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            Dim tAwal As TimeSpan
            Dim tAkhir As TimeSpan
            If Not TimeSpan.TryParse(TxtJamAwal.Text, tAwal) OrElse Not TimeSpan.TryParse(TxtJamAkhir.Text, tAkhir) Then
                MsgBox("Format jam salah. Contoh: 08:00", vbExclamation)
                Exit Sub
            End If
            If tAkhir <= tAwal Then
                MsgBox("Jam Akhir harus lebih besar dari Jam Awal.", vbExclamation)
                Exit Sub
            End If

            If CekBentrokJadwal() Then Exit Sub

            Dim idHari As String = CbNamaHari.SelectedValue.ToString()
            Dim kdRuang As String = CbRuangKelas.SelectedValue.ToString()

            Call KoneksiDb()

            Dim sql As String
            If BtnSimpan.Text = "Simpan" OrElse BtnSimpan.Text = "Simpan" Then
                sql = "INSERT INTO tbl_jadwal_matkul (KdPengampu, Id_Hari, JamAwal, JamAkhir, Kd_Ruangan) " &
                      "VALUES (@kd, @idHari, @awal, @akhir, @kdRuang)"
            Else
                sql = "UPDATE tbl_jadwal_matkul SET " &
                      "Id_Hari = @idHari, JamAwal = @awal, JamAkhir = @akhir, Kd_Ruangan = @kdRuang " &
                      "WHERE KdPengampu = @kd"
            End If

            Using cmd As New MySqlCommand(sql, DbKoneksi)
                cmd.Parameters.AddWithValue("@kd", TxtKdPengampu.Text)
                cmd.Parameters.AddWithValue("@idHari", idHari)
                cmd.Parameters.Add("@awal", MySqlDbType.Time).Value = tAwal
                cmd.Parameters.Add("@akhir", MySqlDbType.Time).Value = tAkhir
                cmd.Parameters.AddWithValue("@kdRuang", kdRuang)

                cmd.ExecuteNonQuery()
            End Using

            MsgBox("Data Berhasil di " & BtnSimpan.Text & "!", vbInformation)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MsgBox("Error Simpan/Ubah: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If BtnKeluar.Text = "Batal" Or BtnKeluar.Text = "Batal" Then
            ResetForm()
            TxtKdPengampu.Focus()
        Else
            If MsgBox("Apakah anda yakin ingin keluar?", vbQuestion + vbYesNo) = vbYes Then
                Me.Close()
            End If
        End If
    End Sub

End Class
