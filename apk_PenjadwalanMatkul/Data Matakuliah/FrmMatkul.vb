Imports MySql.Data.MySqlClient
Public Class FrmMatkul
    Sub KosongkanData()
        TxtKdMatkul.Clear()
        TxtNamaMatkul.Clear()
        CbSKS.SelectedIndex = -1
        TxtTeoriMatkul.Text = "0"
        TxtPraktekMatkul.Text = "0"
        CbNamaSemester.SelectedIndex = -1
        CbSemester.Items.Clear()
        CbSemester.Text = ""
        CbNamaJurusan.SelectedIndex = -1
        CbNamaJurusan.Text = ""

        TxtHasilTeori.Text = "0"
        TxtHasilPraktek.Text = "0"
        TxtTotalSemua.Text = "0"
    End Sub

    Sub FormNormal()
        Call KosongkanData()
        BtnSimpan.Text = "Simpan"
        BtnSimpan.BackColor = Color.Red
        BtnKeluar.Text = "Keluar"
        BtnKeluar.BackColor = Color.CornflowerBlue
        BtnHapus.Enabled = False
        BtnHapus.BackColor = Color.Red
    End Sub

    Sub HitungMenitOtomatis()
        Try
            Dim teori As Integer = If(IsNumeric(TxtTeoriMatkul.Text), CInt(TxtTeoriMatkul.Text), 0)
            Dim praktek As Integer = If(IsNumeric(TxtPraktekMatkul.Text), CInt(TxtPraktekMatkul.Text), 0)

            Dim mntTeori As Integer = teori * 50
            Dim mntPraktek As Integer = praktek * 120
            Dim total As Integer = mntTeori + mntPraktek

            TxtHasilTeori.Text = mntTeori.ToString()
            TxtHasilPraktek.Text = mntPraktek.ToString()
            TxtTotalSemua.Text = total.ToString()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub FrmMatakuliah_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If CbNamaJurusan.Items.Count = 0 Then CbNamaJurusan.Items.Add("TEKNOLOGI REKAYASA PERANGKAT LUNAK (D4)")
        If CbNamaSemester.Items.Count = 0 Then CbNamaSemester.Items.AddRange(New Object() {"GANJIL", "GENAP"})
        If CbSKS.Items.Count = 0 Then CbSKS.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Call HitungMenitOtomatis()
    End Sub

    Private Sub CbNamaSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNamaSemester.SelectedIndexChanged
        Dim NilaiSkrg As String = CbSemester.Text
        CbSemester.Items.Clear()
        If CbNamaSemester.Text = "GANJIL" Then
            For i As Integer = 1 To 7 Step 2 : CbSemester.Items.Add(i.ToString()) : Next
        ElseIf CbNamaSemester.Text = "GENAP" Then
            For i As Integer = 2 To 8 Step 2 : CbSemester.Items.Add(i.ToString()) : Next
        End If
        If CbSemester.Items.Contains(NilaiSkrg) Then
            CbSemester.Text = NilaiSkrg
        End If
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If BtnKeluar.Text = "Batal" Then
            Call FormNormal()
            TxtKdMatkul.Focus()
        Else
            Me.Close()
            FrmDataMatkul.Enabled = True
        End If
    End Sub

    Private Sub TxtTeoriMatkul_TextChanged(sender As Object, e As EventArgs) Handles TxtTeoriMatkul.TextChanged, TxtPraktekMatkul.TextChanged
        Call HitungMenitOtomatis()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        If TxtKdMatkul.Text.Trim = "" Or TxtNamaMatkul.Text.Trim = "" Then
            MsgBox("Data Masih Kosong Silahkan Isi kembali!", vbExclamation, "Validasi")
            TxtKdMatkul.Focus()
            Exit Sub
        End If

        If CbSemester.Text = "" Or CbSemester.SelectedIndex = -1 Then
            MsgBox("Data Belum Lengkap! Silahkan pilih Semester terlebih dahulu.", vbExclamation, "Informasi")
            CbSemester.Focus()
            Exit Sub
        End If

        If CbSKS.Text = "" Then
            MsgBox("Data Masih Kosong Silahkan Isi kembali!", vbExclamation, "Informasi")
            CbSKS.Focus()
            Exit Sub
        End If

        Try
            Call KoneksiDb()
            If BtnSimpan.Text = "Simpan" Then
                Dim sqlCek As String = "SELECT COUNT(*) FROM tbl_matakuliah WHERE Kd_Matakuliah = @kd"
                Using CMD_CEK As New MySqlCommand(sqlCek, DbKoneksi)
                    CMD_CEK.Parameters.AddWithValue("@kd", TxtKdMatkul.Text)
                    If CInt(CMD_CEK.ExecuteScalar()) > 0 Then
                        MsgBox("Data tidak boleh sama! Kode '" & TxtKdMatkul.Text & "' sudah ada.", vbCritical, "Duplikat")
                        Exit Sub
                    End If
                End Using
            End If

            Dim sql As String = ""
            If BtnSimpan.Text = "Simpan" Then
                sql = "INSERT INTO tbl_matakuliah (Kd_Matakuliah, Nm_Matakuliah, Sks_Matakuliah, Teori_Matakuliah, Praktek_Matakuliah, Semester_Matakuliah, Kd_Prodi) " &
                  "VALUES (@kd, @nm, @sks, @teori, @prak, @sem, @prodi)"
            Else
                sql = "UPDATE tbl_matakuliah SET Nm_Matakuliah=@nm, Sks_Matakuliah=@sks, Teori_Matakuliah=@teori, Praktek_Matakuliah=@prak, Semester_Matakuliah=@sem, Kd_Prodi=@prodi " &
                  "WHERE Kd_Matakuliah=@kd"
            End If

            Using CMD = New MySqlCommand(sql, DbKoneksi)
                CMD.Parameters.AddWithValue("@kd", TxtKdMatkul.Text)
                CMD.Parameters.AddWithValue("@nm", TxtNamaMatkul.Text)
                CMD.Parameters.AddWithValue("@sks", Val(CbSKS.Text))
                CMD.Parameters.AddWithValue("@teori", Val(TxtTeoriMatkul.Text))
                CMD.Parameters.AddWithValue("@prak", Val(TxtPraktekMatkul.Text))
                CMD.Parameters.AddWithValue("@sem", Val(CbSemester.Text))
                CMD.Parameters.AddWithValue("@prodi", FrmDataMatkul.CbNamaJurusan.SelectedValue)
                CMD.ExecuteNonQuery()
            End Using

            MsgBox("Data Berhasil Disimpan!", vbInformation, "SUKSES ")

            With FrmDataMatkul
                .CbNamaSemester.Text = Me.CbNamaSemester.Text
                .IsiAngkaSemesterByStatus()
                .CbSemester.Text = Me.CbSemester.Text
                .RefreshPaging()

                .Enabled = True
            End With
            Me.Close()

        Catch ex As Exception
            MsgBox("Gagal Simpan/Ubah: " & ex.Message, vbCritical)
        Finally
            If DbKoneksi.State = ConnectionState.Open Then DbKoneksi.Close()
        End Try
    End Sub

    Private Sub FrmMatakuliah_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        FrmDataMatkul.Enabled = True
        FrmDataMatkul.BringToFront()
    End Sub

    Public Sub IsiAngkaSemesterByStatus()
        CbSemester.Items.Clear()
        If CbNamaSemester.Text = "GANJIL" Then
            CbSemester.Items.AddRange({"1", "3", "5", "7"})
        ElseIf CbNamaSemester.Text = "GENAP" Then
            CbSemester.Items.AddRange({"2", "4", "6", "8"})
        End If
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If TxtKdMatkul.Text = "" Then
            MsgBox("Pilih terlebih dahulu data yang mau dihapus!", vbExclamation)
            Exit Sub
        End If

        Dim Pesan As DialogResult = MsgBox("Yakin mau hapus data: " & TxtNamaMatkul.Text & "?", vbQuestion + vbYesNo, "Konfirmasi Hapus")

        If Pesan = vbYes Then
            Try
                Call KoneksiDb()
                Dim QUERY As String = "DELETE FROM tbl_matakuliah WHERE Kd_Matakuliah = @kd"
                Using CMD = New MySqlCommand(QUERY, DbKoneksi)
                    CMD.Parameters.AddWithValue("@kd", TxtKdMatkul.Text)
                    CMD.ExecuteNonQuery()
                End Using

                MsgBox("Data berhasil dihapus!", vbInformation)
                'With FrmDataMatkul
                '    .RefreshPaging()
                'End With

                FrmDataMatkul.Enabled = True
                FrmDataMatkul.Show()
                FrmDataMatkul.Activate()

                'Kosongkan pencarian
                FrmDataMatkul.TxtCari.Text = ""

                'Refresh grid terbaru
                FrmDataMatkul.ClearPagingCache()
                FrmDataMatkul.RefreshPaging()
                FrmDataMatkul.TampilkanDataGridMatakuliah()

                Call FormNormal()
            Catch ex As Exception
                MsgBox("Gagal Hapus: " & ex.Message, vbCritical)
            End Try
        End If
    End Sub

End Class