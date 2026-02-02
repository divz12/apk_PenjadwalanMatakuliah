Imports MySql.Data.MySqlClient

Public Class FormBioPenjadwalanMatkul
    Public Property ProdiTerpilih As String
    Public Property SemesterTerpilih As String
    Public Property TATerpilih As String
    Public Property IsEditMode As Boolean
    Public Property Edit_KdPengampu As String

    Private Sub FormBioPenjadwalanMatkul_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call IsiComboHari()
        Call IsiComboRuangan()
        Call TampilkanProdi()

        ' Pastikan combobox semester & TA punya item (kalau di designer belum diisi)
        If CbNamaSemester.Items.Count = 0 Then
            CbNamaSemester.Items.AddRange(New Object() {"GANJIL", "GENAP"})
        End If

        If CbTahunAkademik.Items.Count = 0 Then
            CbTahunAkademik.Items.AddRange(New Object() {"2023/2024", "2024/2025", "2025/2026"})
        End If

        If IsEditMode = False Then
            ' MODE TAMBAH
            CbNamaProdi.SelectedValue = ProdiTerpilih
            CbNamaSemester.Text = SemesterTerpilih
            CbTahunAkademik.Text = TATerpilih

            CbNamaProdi.Enabled = False
            CbNamaSemester.Enabled = False
            CbTahunAkademik.Enabled = False

            BtnHapus.Enabled = False
            BtnHapus.BackColor = Color.Red
        Else
            ' MODE EDIT
            TxtKdPengampu.Text = Edit_KdPengampu
            TxtKdPengampu.ReadOnly = True
            BtnHapus.Enabled = True

            Call LoadDataEdit(Edit_KdPengampu)
        End If
    End Sub

    ' =========================
    ' COMBO HARI (tbl_hari)
    ' =========================
    Sub IsiComboHari()
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT Id_Hari, Nm_Hari FROM tbl_hari ORDER BY Id_Hari ASC"
            Dim DA As New MySqlDataAdapter(sql, DbKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            CbNamaHari.DataSource = DT
            CbNamaHari.DisplayMember = "Nm_Hari"
            CbNamaHari.ValueMember = "Id_Hari"
            CbNamaHari.SelectedIndex = -1
        Catch ex As Exception
            MsgBox("Gagal memuat data hari: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' COMBO RUANG (tbl_ruangkelas)
    ' =========================
    Sub IsiComboRuangan()
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT Kd_Ruangan, Nm_Ruangan FROM tbl_ruangkelas ORDER BY Nm_Ruangan ASC"
            Dim DA As New MySqlDataAdapter(sql, DbKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            CbRuangKelas.DataSource = DT
            CbRuangKelas.DisplayMember = "Nm_Ruangan"
            CbRuangKelas.ValueMember = "Kd_Ruangan"
            CbRuangKelas.SelectedIndex = -1
        Catch ex As Exception
            MsgBox("Gagal memuat data ruangan: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' COMBO PRODI (tbl_prodi)
    ' =========================
    Sub TampilkanProdi()
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT Kd_Prodi, Nm_Prodi FROM tbl_prodi ORDER BY Nm_Prodi ASC"
            Dim DA As New MySqlDataAdapter(sql, DbKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            CbNamaProdi.DataSource = DT
            CbNamaProdi.DisplayMember = "Nm_Prodi"
            CbNamaProdi.ValueMember = "Kd_Prodi"
        Catch ex As Exception
            MsgBox("Gagal memuat data prodi: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' PARSE JAM (HH:mm / HH:mm:ss)
    ' =========================
    Private Function TryParseJam(input As String, ByRef hasil As TimeSpan) As Boolean
        input = input.Trim()
        If TimeSpan.TryParse(input, hasil) Then Return True

        ' fallback: kalau user ngetik "08.00"
        input = input.Replace(".", ":")
        Return TimeSpan.TryParse(input, hasil)
    End Function

    ' =========================
    ' CLEAR DETAIL LABEL
    ' =========================
    Private Sub ClearDetailPengampu()
        lbNikDosen.Text = ""
        lbNidn.Text = ""
        lbNamaDosen.Text = ""
        lbKodeMatkul.Text = ""
        lbNamaMatkul.Text = ""
        LbSks.Text = ""
        lbSksTeori.Text = ""
        lbSksPraktek.Text = ""
        lbSmester.Text = ""
    End Sub

    ' =========================
    ' CARI DETAIL PENGAMPU
    ' tbl_pengampu_matakuliah + tbl_dosen + tbl_matakuliah
    ' =========================
    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        If TxtKdPengampu.Text.Trim() = "" Then Exit Sub

        Try
            Call KoneksiDb()

            Dim sql As String =
                "SELECT pm.Kd_Dosen, d.Nm_Dosen, d.Nidn_Dosen, " &
                "pm.Kd_Matakuliah, m.Nm_Matakuliah, m.Sks_Matakuliah, m.Teori_Matakuliah, m.Praktek_Matakuliah, m.Semester_Matakuliah " &
                "FROM tbl_pengampu_matakuliah pm " &
                "JOIN tbl_dosen d ON pm.Kd_Dosen = d.Kd_Dosen " &
                "JOIN tbl_matakuliah m ON pm.Kd_Matakuliah = m.Kd_Matakuliah " &
                "WHERE pm.KdPengampu = @kd LIMIT 1"

            Using cmd As New MySqlCommand(sql, DbKoneksi)
                cmd.Parameters.AddWithValue("@kd", TxtKdPengampu.Text.Trim())

                Using dr As MySqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        lbNikDosen.Text = dr("Kd_Dosen").ToString()
                        lbNidn.Text = dr("Nidn_Dosen").ToString()
                        lbNamaDosen.Text = dr("Nm_Dosen").ToString()
                        lbKodeMatkul.Text = dr("Kd_Matakuliah").ToString()
                        lbNamaMatkul.Text = dr("Nm_Matakuliah").ToString()
                        LbSks.Text = dr("Sks_Matakuliah").ToString()
                        lbSksTeori.Text = dr("Teori_Matakuliah").ToString()
                        lbSksPraktek.Text = dr("Praktek_Matakuliah").ToString()
                        lbSmester.Text = dr("Semester_Matakuliah").ToString()
                    Else
                        ClearDetailPengampu()
                        MsgBox("Kode Pengampu tidak ditemukan!", vbExclamation)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MsgBox("Error Cari: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' LOAD DATA EDIT (ambil jadwal + detail)
    ' =========================
    Private Sub LoadDataEdit(kd As String)
        Try
            Call KoneksiDb()

            Dim sql As String =
                "SELECT j.Id_Hari, j.JamAwal, j.JamAkhir, j.Kd_Ruangan, " &
                "pm.Tahun_Akademik, m.Kd_Prodi, m.Semester_Matakuliah, " &
                "d.Kd_Dosen, d.Nm_Dosen, d.Nidn_Dosen, " &
                "m.Kd_Matakuliah, m.Nm_Matakuliah, m.Sks_Matakuliah, m.Teori_Matakuliah, m.Praktek_Matakuliah " &
                "FROM tbl_jadwal_matkul j " &
                "JOIN tbl_pengampu_matakuliah pm ON j.KdPengampu = pm.KdPengampu " &
                "JOIN tbl_dosen d ON pm.Kd_Dosen = d.Kd_Dosen " &
                "JOIN tbl_matakuliah m ON pm.Kd_Matakuliah = m.Kd_Matakuliah " &
                "WHERE j.KdPengampu = @kd LIMIT 1"

            Using cmd As New MySqlCommand(sql, DbKoneksi)
                cmd.Parameters.AddWithValue("@kd", kd)

                Using dr As MySqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        ' isi filter (prodi / TA / ganjil-genap)
                        Dim kdProdi As String = dr("Kd_Prodi").ToString()
                        CbNamaProdi.SelectedValue = kdProdi
                        CbTahunAkademik.Text = dr("Tahun_Akademik").ToString()

                        Dim semAngka As Integer = Convert.ToInt32(dr("Semester_Matakuliah"))
                        CbNamaSemester.Text = If(semAngka Mod 2 = 0, "GENAP", "GANJIL")

                        ' lock filter biar konsisten
                        CbNamaProdi.Enabled = False
                        CbNamaSemester.Enabled = False
                        CbTahunAkademik.Enabled = False

                        ' jadwal
                        CbNamaHari.SelectedValue = dr("Id_Hari")
                        TxtJamAwal.Text = dr("JamAwal").ToString()
                        TxtJamAkhir.Text = dr("JamAkhir").ToString()
                        CbRuangKelas.SelectedValue = dr("Kd_Ruangan").ToString()

                        ' detail dosen/mk
                        lbNikDosen.Text = dr("Kd_Dosen").ToString()
                        lbNamaDosen.Text = dr("Nm_Dosen").ToString()
                        lbNidn.Text = dr("Nidn_Dosen").ToString()

                        lbKodeMatkul.Text = dr("Kd_Matakuliah").ToString()
                        lbNamaMatkul.Text = dr("Nm_Matakuliah").ToString()

                        LbSks.Text = dr("Sks_Matakuliah").ToString()
                        lbSksTeori.Text = dr("Teori_Matakuliah").ToString()
                        lbSksPraktek.Text = dr("Praktek_Matakuliah").ToString()
                        lbSmester.Text = semAngka.ToString()
                    Else
                        MsgBox("Data jadwal untuk kode pengampu ini tidak ditemukan.", vbExclamation)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MsgBox("Gagal load data edit: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' SIMPAN (VALIDASI BENTROK + INSERT/UPDATE)
    ' =========================
    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        If TxtKdPengampu.Text.Trim() = "" OrElse CbNamaHari.SelectedIndex = -1 OrElse CbRuangKelas.SelectedIndex = -1 Then
            MsgBox("Lengkapi Kode Pengampu, Hari, dan Ruangan!", vbExclamation)
            Exit Sub
        End If

        ' Pastikan detail pengampu sudah kebaca (dosen + matkul)
        If lbNikDosen.Text.Trim() = "" OrElse lbKodeMatkul.Text.Trim() = "" Then
            MsgBox("Klik tombol CARI dulu untuk memastikan Kode Pengampu valid.", vbExclamation)
            Exit Sub
        End If

        Dim jamAwal As TimeSpan
        Dim jamAkhir As TimeSpan

        If Not TryParseJam(TxtJamAwal.Text, jamAwal) OrElse Not TryParseJam(TxtJamAkhir.Text, jamAkhir) Then
            MsgBox("Format jam tidak valid. Gunakan format HH:mm (contoh 08:00).", vbExclamation)
            Exit Sub
        End If

        If jamAkhir <= jamAwal Then
            MsgBox("Jam akhir harus lebih besar dari jam awal!", vbExclamation)
            Exit Sub
        End If

        Dim detailBentrokDosen As String = ""
        Dim detailBentrokRuangan As String = ""

        Try
            Call KoneksiDb()

            ' Query dasar overlap waktu
            Dim sqlBase As String =
                "SELECT j.KdPengampu, d.Nm_Dosen, m.Nm_Matakuliah, r.Nm_Ruangan, j.JamAwal, j.JamAkhir, h.Nm_Hari " &
                "FROM tbl_jadwal_matkul j " &
                "JOIN tbl_pengampu_matakuliah pm ON j.KdPengampu = pm.KdPengampu " &
                "JOIN tbl_dosen d ON pm.Kd_Dosen = d.Kd_Dosen " &
                "JOIN tbl_matakuliah m ON pm.Kd_Matakuliah = m.Kd_Matakuliah " &
                "JOIN tbl_hari h ON j.Id_Hari = h.Id_Hari " &
                "JOIN tbl_ruangkelas r ON j.Kd_Ruangan = r.Kd_Ruangan " &
                "WHERE j.Id_Hari = @hari " &
                "AND (@jamAwal < j.JamAkhir AND @jamAkhir > j.JamAwal) "

            If IsEditMode Then sqlBase &= " AND j.KdPengampu <> @kdPengampu "

            ' CEK BENTROK DOSEN
            Using cmdDosen As New MySqlCommand(sqlBase & " AND pm.Kd_Dosen = @kdDosen", DbKoneksi)
                cmdDosen.Parameters.AddWithValue("@hari", CbNamaHari.SelectedValue)
                cmdDosen.Parameters.AddWithValue("@kdDosen", lbNikDosen.Text.Trim())

                cmdDosen.Parameters.Add("@jamAwal", MySqlDbType.Time).Value = jamAwal
                cmdDosen.Parameters.Add("@jamAkhir", MySqlDbType.Time).Value = jamAkhir

                If IsEditMode Then cmdDosen.Parameters.AddWithValue("@kdPengampu", TxtKdPengampu.Text.Trim())

                Using drD As MySqlDataReader = cmdDosen.ExecuteReader()
                    While drD.Read()
                        detailBentrokDosen &= "- Matkul: " & drD("Nm_Matakuliah").ToString() &
                                             " (" & drD("JamAwal").ToString() & "-" & drD("JamAkhir").ToString() & ")" & vbCrLf
                    End While
                End Using
            End Using

            ' CEK BENTROK RUANGAN
            Using cmdRuang As New MySqlCommand(sqlBase & " AND j.Kd_Ruangan = @kdRuang", DbKoneksi)
                cmdRuang.Parameters.AddWithValue("@hari", CbNamaHari.SelectedValue)
                cmdRuang.Parameters.AddWithValue("@kdRuang", CbRuangKelas.SelectedValue)

                cmdRuang.Parameters.Add("@jamAwal", MySqlDbType.Time).Value = jamAwal
                cmdRuang.Parameters.Add("@jamAkhir", MySqlDbType.Time).Value = jamAkhir

                If IsEditMode Then cmdRuang.Parameters.AddWithValue("@kdPengampu", TxtKdPengampu.Text.Trim())

                Using drR As MySqlDataReader = cmdRuang.ExecuteReader()
                    While drR.Read()
                        detailBentrokRuangan &= "- Dosen: " & drR("Nm_Dosen").ToString() &
                                               " (" & drR("JamAwal").ToString() & "-" & drR("JamAkhir").ToString() & ")" & vbCrLf
                    End While
                End Using
            End Using

            If detailBentrokDosen <> "" Or detailBentrokRuangan <> "" Then
                Dim pesanHeader As String = "TIDAK DAPAT MENYIMPAN JADWAL!" & vbCrLf &
                                            "--------------------------------" & vbCrLf
                Dim pesanBody As String = ""

                If detailBentrokDosen <> "" Then
                    pesanBody &= "⚠️ JADWAL DOSEN BENTROK (" & lbNamaDosen.Text & "):" & vbCrLf &
                                 detailBentrokDosen & vbCrLf
                End If

                If detailBentrokRuangan <> "" Then
                    pesanBody &= "⚠️ RUANGAN SUDAH DIPAKAI (" & CbRuangKelas.Text & "):" & vbCrLf &
                                 detailBentrokRuangan & vbCrLf
                End If

                Dim frmShowBentrok As New FormInformasi
                frmShowBentrok.PesanBentrok = pesanHeader & pesanBody
                frmShowBentrok.ShowDialog()
                Exit Sub
            End If

            ' =========================
            ' INSERT / UPDATE jadwal
            ' tbl_jadwal_matkul (KdPengampu, Id_Hari, JamAwal, JamAkhir, Kd_Ruangan)
            ' =========================
            If IsEditMode Then
                Dim sqlUpdate As String =
                    "UPDATE tbl_jadwal_matkul " &
                    "SET Id_Hari=@hari, JamAwal=@jamAwal, JamAkhir=@jamAkhir, Kd_Ruangan=@ruang " &
                    "WHERE KdPengampu=@kd"

                Using cmd As New MySqlCommand(sqlUpdate, DbKoneksi)
                    cmd.Parameters.AddWithValue("@hari", CbNamaHari.SelectedValue)
                    cmd.Parameters.Add("@jamAwal", MySqlDbType.Time).Value = jamAwal
                    cmd.Parameters.Add("@jamAkhir", MySqlDbType.Time).Value = jamAkhir
                    cmd.Parameters.AddWithValue("@ruang", CbRuangKelas.SelectedValue)
                    cmd.Parameters.AddWithValue("@kd", TxtKdPengampu.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            Else
                ' Cegah double jadwal untuk pengampu yang sama
                Dim cek As String = "SELECT COUNT(*) FROM tbl_jadwal_matkul WHERE KdPengampu=@kd"
                Using cmdCek As New MySqlCommand(cek, DbKoneksi)
                    cmdCek.Parameters.AddWithValue("@kd", TxtKdPengampu.Text.Trim())
                    Dim ada As Integer = Convert.ToInt32(cmdCek.ExecuteScalar())
                    If ada > 0 Then
                        MsgBox("Jadwal untuk Kode Pengampu ini sudah ada. Silakan edit data, bukan tambah baru.", vbExclamation)
                        Exit Sub
                    End If
                End Using

                Dim sqlInsert As String =
                    "INSERT INTO tbl_jadwal_matkul (KdPengampu, Id_Hari, JamAwal, JamAkhir, Kd_Ruangan) " &
                    "VALUES (@kd, @hari, @jamAwal, @jamAkhir, @ruang)"

                Using cmd As New MySqlCommand(sqlInsert, DbKoneksi)
                    cmd.Parameters.AddWithValue("@kd", TxtKdPengampu.Text.Trim())
                    cmd.Parameters.AddWithValue("@hari", CbNamaHari.SelectedValue)
                    cmd.Parameters.Add("@jamAwal", MySqlDbType.Time).Value = jamAwal
                    cmd.Parameters.Add("@jamAkhir", MySqlDbType.Time).Value = jamAkhir
                    cmd.Parameters.AddWithValue("@ruang", CbRuangKelas.SelectedValue)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            MsgBox("Jadwal Berhasil Disimpan!", vbInformation)
            Me.Close()

        Catch ex As Exception
            MsgBox("Gagal Simpan: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' HAPUS (khusus tbl_jadwal_matkul)
    ' =========================
    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If Not IsEditMode Then Exit Sub

        Dim konfirmasi = MessageBox.Show("Yakin hapus jadwal untuk Kode Pengampu ini?",
                                         "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If konfirmasi <> DialogResult.Yes Then Exit Sub

        Try
            Call KoneksiDb()
            Dim sql As String = "DELETE FROM tbl_jadwal_matkul WHERE KdPengampu=@kd"
            Using cmd As New MySqlCommand(sql, DbKoneksi)
                cmd.Parameters.AddWithValue("@kd", TxtKdPengampu.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using

            MsgBox("Jadwal berhasil dihapus.", vbInformation)
            Me.Close()
        Catch ex As Exception
            MsgBox("Gagal hapus: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Me.Close()
    End Sub
End Class
