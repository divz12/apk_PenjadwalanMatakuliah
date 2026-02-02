Imports MySql.Data.MySqlClient
Public Class FrmDosen
    Sub FormAktif()
        TxtNIDN.Enabled = True
        TxtNama.Enabled = True
        CbJenisKelamin.Enabled = True
        TxtNoHp.Enabled = True
        TxtEmail.Enabled = True
        CbJurusan.Enabled = True
    End Sub

    Sub FormNonAktif()
        TxtNIDN.Enabled = False
        TxtNama.Enabled = False
        CbJenisKelamin.Enabled = False
        TxtNoHp.Enabled = False
        TxtEmail.Enabled = False
        CbJurusan.Enabled = False
    End Sub

    Sub KosongkanData()
        LbKdDosen.Text = ""
        TxtNIDN.Text = ""
        TxtNama.Text = ""
        CbJenisKelamin.SelectedIndex = -1
        TxtNoHp.Text = ""
        TxtEmail.Text = ""
        CbJurusan.SelectedIndex = -1
        CbJurusan.Text = ""
        LbkdProdi.Text = ""
    End Sub

    Sub FormNormal()
        Call FormAktif()
        BtnHapus.Enabled = False
        BtnSimpan.Text = "Simpan"

        BtnSimpan.Enabled = False
        BtnKeluar.Text = "Keluar"
    End Sub

    Sub KosongkanCombobox()
        CbJenisKelamin.Items.Clear()
        CbJurusan.Items.Clear()
    End Sub

    Sub JenisKelamin()
        CbJenisKelamin.Items.Clear()
        CbJenisKelamin.Items.Add("Laki-Laki")
        CbJenisKelamin.Items.Add("Perempuan")
    End Sub

    Sub TampilkanFilterNamaProdi()
        Call KoneksiDb()
        Kode_Jurusan = ""
        CMD = New MySqlCommand("SELECT tbl_prodi.Nm_Prodi 
                                FROM tbl_prodi 
                                ORDER BY tbl_prodi.Kd_Prodi", DbKoneksi)
        DR = CMD.ExecuteReader
        CbJurusan.Items.Clear()
        Do While DR.Read
            CbJurusan.Items.Add(DR.Item("Nm_Prodi"))
        Loop
        DR.Close()
    End Sub

    Private Sub CbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbJurusan.SelectedIndexChanged
        Call KoneksiDb()
        CMD = New MySqlCommand("SELECT * FROM tbl_prodi WHERE Nm_Prodi = '" & CbJurusan.Text & "'", DbKoneksi)
        DR = CMD.ExecuteReader
        DR.Read()
        If DR.HasRows Then
            Kode_Jurusan = DR.Item("Kd_Prodi")
            LbkdProdi.Text = Microsoft.VisualBasic.Right(Kode_Jurusan, 2)
        End If
        DR.Close()

    End Sub

    Private Sub CbJurusan_DropDown(sender As Object, e As EventArgs) Handles CbJurusan.DropDown
        'CbJurusan.SelectedIndex = -1
    End Sub

    'Sub BuatKodeDosenOtomatis()
    '    Try
    '        Call KoneksiDb()
    '        QUERY = "SELECT IFNULL(MAX(Kd_Dosen), 130000) + 1 AS NextKd FROM tbl_dosen"
    '        CMD = New MySqlCommand(QUERY, DbKoneksi)
    '        Dim nextKd As Object = CMD.ExecuteScalar()
    '        LbKdDosen.Text = nextKd.ToString()

    '    Catch ex As Exception
    '        MessageBox.Show("Error BuatKodeDosenOtomatis: " & ex.Message)
    '    End Try
    'End Sub

    Public Sub BuatKodeDataDosen()
        Call KoneksiDb()

        Try
            Dim prefix As Integer = 13
            Dim last4 As Integer = 0

            'Ambil angka terbesar dari Kd_Dosen.
            'Kalau ada format DSN-xxxxxx -> ambil setelah DSN-
            'Kalau polos angka -> ambil apa adanya
            Dim sql As String =
            "SELECT MAX(CAST(CASE " &
            "WHEN Kd_Dosen LIKE 'DSN-%' THEN SUBSTRING(Kd_Dosen,5) " &
            "ELSE Kd_Dosen END AS UNSIGNED)) " &
            "FROM tbl_dosen"

            Dim maxNum As Long = 0
            Using cmd As New MySqlCommand(sql, DbKoneksi)
                Dim obj = cmd.ExecuteScalar()
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                    Long.TryParse(obj.ToString(), maxNum)
                End If
            End Using

            'Kalau belum ada data, mulai dari 130000 biar jadi 130001
            Dim kodeTerakhir As String = If(maxNum > 0, maxNum.ToString(), "130000")

            'Pastikan panjang minimal 6 digit (2 digit prefix + 4 digit nomor)
            kodeTerakhir = kodeTerakhir.PadLeft(6, "0"c)

            prefix = Convert.ToInt32(kodeTerakhir.Substring(0, 2))
            last4 = Convert.ToInt32(kodeTerakhir.Substring(2, 4))

            If last4 >= 9999 Then
                prefix += 1
                last4 = 1
            Else
                last4 += 1
            End If

            Dim kodeNumeric As String = prefix.ToString("D2") & last4.ToString("D4")

            'Tanpa DSN-
            LbKdDosen.Text = kodeNumeric

        Catch ex As Exception
            MessageBox.Show("Terjadi Kesalahan: " & ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If BtnKeluar.Text = "Keluar" Then
            Pesan = MsgBox("Apakah Anda Yakin Ingin Keluar Dari Data Dosen?!", vbQuestion + vbYesNo, "Informasi")
            If Pesan = vbYes Then
                Me.Close()

                FrmDataDosen.Show()
                FrmDataDosen.Enabled = True
                FrmDataDosen.Activate()
                FrmDataDosen.TampilkanDataGridDosen()
            End If
            Exit Sub
        End If

        If BtnKeluar.Text = "Batal" Then
            Pesan = MsgBox("Batalkan perubahan data ini?", vbQuestion + vbYesNo, "Konfirmasi Batal")

            If Pesan = vbYes Then
                Call FormNormal()
                Call KosongkanData()

                BtnSimpan.Enabled = False
                BtnSimpan.BackColor = Color.Red

                BtnHapus.Enabled = False
                BtnHapus.BackColor = Color.Red

                BtnKeluar.Text = "Keluar"
            End If

            Exit Sub
        End If
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        Call KoneksiDb()
        If TxtNama.Text = "" Then
            MsgBox("Silahkan Isi Semua Datanya Terlebih Dahulu!", vbInformation)
            Exit Sub
        End If

        Dim kdProdi As String = Kode_Jurusan.Trim()
        Dim nidn As String = TxtNIDN.Text.Trim()
        Dim nama As String = TxtNama.Text.Trim()

        If nidn = "" OrElse nama = "" Then
            MsgBox("NIDN dan Nama dosen wajib diisi!", vbExclamation)
            Exit Sub
        End If

        If BtnSimpan.Text = "Simpan" Then
            If DosenSudahAda(nidn, nama, kdProdi) Then
                MsgBox("Data dosen sudah ada (NIDN/Nama sama)!", vbExclamation, "Validasi")
                Exit Sub
            End If
        End If

        If BtnSimpan.Text = "Ubah" Then
            Dim kdDosenSendiri As String = LbKdDosen.Text.Trim()
            If DosenSudahAda(nidn, nama, kdProdi, kdDosenSendiri) Then
                MsgBox("Data dosen sudah ada (NIDN/Nama sama)!", vbExclamation, "Validasi")
                Exit Sub
            End If
        End If


        Try
            If BtnSimpan.Text = "Simpan" Then
                SQLInsert = "INSERT INTO tbl_dosen (Kd_Dosen, Kd_Prodi, Nidn_Dosen, Nm_Dosen, Jk_Dosen, NoHp_Dosen, Email_Dosen) " &
                "VALUES (@kd, @prodi, @nidn, @nama, @jk, @hp, @email)"

                CMD = New MySqlCommand(SQLInsert, DbKoneksi)

                CMD.Parameters.AddWithValue("@kd", LbKdDosen.Text)
                CMD.Parameters.AddWithValue("@prodi", kdProdi)
                CMD.Parameters.AddWithValue("@nidn", TxtNIDN.Text)
                CMD.Parameters.AddWithValue("@nama", TxtNama.Text)
                CMD.Parameters.AddWithValue("@jk", CbJenisKelamin.Text)
                CMD.Parameters.AddWithValue("@hp", TxtNoHp.Text)
                CMD.Parameters.AddWithValue("@email", TxtEmail.Text)

                CMD.ExecuteNonQuery()

                Call FormNormal()
                MsgBox("Data Dosen Berhasil Ditambahkan!", vbInformation)

                Me.Close()
                FrmDataDosen.Show()
                FrmDataDosen.TampilkanDataGridDosen()

            ElseIf BtnSimpan.Text = "Ubah" Then
                SQLUpdate = "UPDATE tbl_dosen SET " &
                            "Nidn_Dosen = @nidn, 
                            Nm_Dosen = @nama, 
                            Jk_Dosen = @jk, 
                            NoHp_Dosen = @hp, 
                            Email_Dosen = @email, 
                            Kd_Prodi = @prodi " &
                            "WHERE Kd_Dosen = @kd"

                CMD = New MySqlCommand(SQLUpdate, DbKoneksi)
                CMD.Parameters.Clear()

                CMD.Parameters.AddWithValue("@kd", LbKdDosen.Text.Trim())
                CMD.Parameters.AddWithValue("@prodi", kdProdi)
                CMD.Parameters.AddWithValue("@nidn", nidn)
                CMD.Parameters.AddWithValue("@nama", nama)
                CMD.Parameters.AddWithValue("@jk", CbJenisKelamin.Text)
                CMD.Parameters.AddWithValue("@hp", TxtNoHp.Text)
                CMD.Parameters.AddWithValue("@email", TxtEmail.Text.Trim())

                CMD.ExecuteNonQuery()

                Call FormNormal()
                MsgBox("Data Dosen Berhasil Diubah!", vbInformation)

                FrmDataDosen.PindahProdiDanRefresh(CbJurusan.Text.Trim())
                Me.Close()
                FrmDataDosen.Show()
                FrmDataDosen.TampilkanDataGridDosen()

                FrmDataDosen.DataGridDosen.Enabled = False
            End If

        Catch ex As Exception
            MsgBox("Terjadi Kesalahan Saat Menyimpan Data: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click

        Dim Konfirmasi As Integer
        Konfirmasi = MsgBox("Anda yakin akan menghapus data ini?", vbYesNo + vbQuestion, "Informasi")

        If Konfirmasi = vbYes Then
            Try
                Call KoneksiDb()

                SQLHapus = "DELETE FROM tbl_dosen WHERE Kd_Dosen = @KdDosen"
                CMD = New MySqlCommand(SQLHapus, DbKoneksi)
                CMD.Parameters.AddWithValue("@KdDosen", LbKdDosen.Text.Trim())
                CMD.ExecuteNonQuery()

                MsgBox("Data berhasil dihapus!", vbInformation, "Sukses")

                'Balik ke FrmDataDosen
                FrmDataDosen.Enabled = True
                FrmDataDosen.Show()
                FrmDataDosen.Activate()

                'Kosongkan pencarian
                FrmDataDosen.TxtCariNama.Text = ""

                'Refresh grid terbaru
                FrmDataDosen.ClearPagingCache()
                FrmDataDosen.RefreshPaging()
                FrmDataDosen.TampilkanDataGridDosen()

                'Karena tidak sedang cari -> grid NONAKTIF
                FrmDataDosen.DataGridDosen.Enabled = False

                Me.Close()

            Catch ex As Exception
                MsgBox("Gagal menghapus data: " & ex.Message, vbCritical, "Error")
            End Try
        Else
            FrmDataDosen.Enabled = True
            Me.Close()
        End If
    End Sub

    Private Sub FrmDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call KoneksiDb()
        Call JenisKelamin()
        Call TampilkanFilterNamaProdi()

        ''paksa pilih item yang sama persis, biar SelectedIndex kebentuk dan event jalan
        'If CbJurusan.Text.Trim() <> "" Then
        '    Dim idx As Integer = CbJurusan.FindStringExact(CbJurusan.Text.Trim())
        '    If idx >= 0 Then
        '        CbJurusan.SelectedIndex = idx   'ini akan memicu SelectedIndexChanged
        '    End If
        'End If

        BtnSimpan.Enabled = True
        BtnSimpan.BackColor = Color.CornflowerBlue

        TxtNIDN.Enabled = True
        TxtNIDN.Focus()

        If CbJurusan.Text.Trim() <> "" Then CbJurusan_SelectedIndexChanged(Nothing, Nothing)
    End Sub

    Private Function DosenSudahAda(nidn As String, nama As String, kdProdi As String, Optional excludeKdDosen As String = "") As Boolean
        Call KoneksiDb()

        Dim sql As String =
        "SELECT COUNT(*) FROM tbl_dosen " &
        "WHERE Kd_Prodi = @Kd_Prodi AND (LOWER(Nidn_Dosen)=LOWER(@nidn) OR LOWER(Nm_Dosen)=LOWER(@nama))"

        If excludeKdDosen <> "" Then
            sql &= " AND Kd_Dosen <> @Kd_Dosen"
        End If

        Using cmd As New MySqlCommand(sql, DbKoneksi)
            cmd.Parameters.AddWithValue("@Kd_Prodi", kdProdi.Trim())
            cmd.Parameters.AddWithValue("@nidn", nidn.Trim())
            cmd.Parameters.AddWithValue("@nama", nama.Trim())
            If excludeKdDosen <> "" Then
                cmd.Parameters.AddWithValue("@Kd_Dosen", excludeKdDosen.Trim())
            End If

            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
        End Using
    End Function


End Class