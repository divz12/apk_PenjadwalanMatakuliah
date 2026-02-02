Imports MySql.Data.MySqlClient

Public Class FrmDataPenjaMatkul

    Private CurrentPage As Integer = 1
    Private PageSize As Integer = 10
    Private TotalData As Integer = 0
    Private TotalPage As Integer = 1
    Private isloading As Boolean = True

    Public Sub RefreshData()
        If CbNamaJurusan.SelectedIndex < 0 Then Exit Sub
        If CbNamaJurusan.SelectedValue Is Nothing OrElse TypeOf CbNamaJurusan.SelectedValue Is DataRowView Then Exit Sub

        HitungTotalData()
        CurrentPage = 1

        If TotalData = 0 Then
            DataGridPenjaMatkul.DataSource = Nothing
            UpdateNavigatorState()
            MsgBox("Data Jadwal untuk Jurusan '" & CbNamaJurusan.Text & "' Belum Ada!", vbInformation, "Informasi")
            Exit Sub
        End If

        TampilkanDataGridJadwal()
    End Sub


    Private Sub DataGridPenjaMatkul_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DataGridPenjaMatkul.RowPostPaint
        Dim rowNumber As Integer = ((CurrentPage - 1) * PageSize) + (e.RowIndex + 1)
        Dim rowIdx As String = rowNumber.ToString()

        Dim centerFormat As New StringFormat() With {
            .Alignment = StringAlignment.Center,
            .LineAlignment = StringAlignment.Center
        }

        Dim headerBounds As New Rectangle(e.RowBounds.Left, e.RowBounds.Top, DataGridPenjaMatkul.RowHeadersWidth, e.RowBounds.Height)
        e.Graphics.DrawString(rowIdx, Me.Font, SystemBrushes.ControlText, headerBounds, centerFormat)
    End Sub

    Private Sub TampilkanJurusan()
        Call KoneksiDb()

        Dim dt As New DataTable
        QUERY = "SELECT Kd_Prodi, Nm_Prodi FROM tbl_prodi ORDER BY Nm_Prodi"
        Using da As New MySqlDataAdapter(QUERY, DbKoneksi)
            da.Fill(dt)
        End Using

        CbNamaJurusan.DataSource = dt
        CbNamaJurusan.DisplayMember = "Nm_Prodi"
        CbNamaJurusan.ValueMember = "Kd_Prodi"

        CbNamaJurusan.SelectedIndex = -1
        LbKdProdi.Text = ""
    End Sub

    Private Sub IsiComboSemesterPilihan()
        CbNamaSemester.Items.Clear()
        CbNamaSemester.Items.AddRange(New Object() {"ALL", "GANJIL", "GENAP"})
        CbNamaSemester.SelectedIndex = 0
    End Sub

    Private Sub TampilkanTahunAkademik()
        Call KoneksiDb()

        Dim dt As New DataTable
        QUERY = "SELECT DISTINCT Tahun_Akademik FROM tbl_pengampu_matakuliah ORDER BY Tahun_Akademik DESC"
        Using da As New MySqlDataAdapter(QUERY, DbKoneksi)
            da.Fill(dt)
        End Using

        ' pastikan kolom ada
        If dt.Columns.Count = 0 Then
            dt.Columns.Add("Tahun_Akademik", GetType(String))
        End If

        Dim row As DataRow = dt.NewRow()
        row("Tahun_Akademik") = "ALL"
        dt.Rows.InsertAt(row, 0)

        CbTahunAkademik.DataSource = dt
        CbTahunAkademik.DisplayMember = "Tahun_Akademik"
        CbTahunAkademik.ValueMember = "Tahun_Akademik"
        CbTahunAkademik.SelectedIndex = 0
    End Sub

    Private Sub AktifDataGridJadwal()
        With DataGridPenjaMatkul
            .AllowUserToAddRows = False
            .EnableHeadersVisualStyles = False
            .AutoGenerateColumns = True

            If .Columns.Count < 15 Then Exit Sub

            .Font = New Font(DataGridPenjaMatkul.Font, FontStyle.Bold)
            .DefaultCellStyle.Font = New Font("Arial", 9)
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
            .ColumnHeadersHeight = 35

            ' 0. KODE PENGAMPU
            .Columns(0).Width = 110
            .Columns(0).HeaderText = "KODE PENGAMPU"
            .Columns(0).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 1. TAHUN AKADEMIK
            .Columns(1).Width = 100
            .Columns(1).HeaderText = "TAHUN AKADEMIK"
            .Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 2. HARI
            .Columns(2).Width = 80
            .Columns(2).HeaderText = "HARI"
            .Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 3. NAMA SEMESTER (GANJIL/GENAP)
            .Columns(3).Width = 100
            .Columns(3).HeaderText = "NAMA SEMESTER"
            .Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 4. JAM AWAL
            .Columns(4).Width = 70
            .Columns(4).HeaderText = "JAM AWAL"
            .Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 5. JAM AKHIR
            .Columns(5).Width = 70
            .Columns(5).HeaderText = "JAM AKHIR"
            .Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 6. NAMA DOSEN
            .Columns(6).Width = 180
            .Columns(6).HeaderText = "NAMA DOSEN"
            .Columns(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 7. SMT (ANGKA)
            .Columns(7).Width = 50
            .Columns(7).HeaderText = "SMT"
            .Columns(7).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 8. KODE MATAKULIAH
            .Columns(8).Width = 90
            .Columns(8).HeaderText = "KODE"
            .Columns(8).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 9. NAMA MATAKULIAH
            .Columns(9).Width = 220
            .Columns(9).HeaderText = "NAMA MATAKULIAH"
            .Columns(9).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 10. SKS
            .Columns(10).Width = 45
            .Columns(10).HeaderText = "SKS"
            .Columns(10).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 11. TEORI
            .Columns(11).Width = 50
            .Columns(11).HeaderText = "TEORI"
            .Columns(11).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 12. PRAKTIK
            .Columns(12).Width = 60
            .Columns(12).HeaderText = "PRAKTIK"
            .Columns(12).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 13. NAMA RUANG
            .Columns(13).Width = 120
            .Columns(13).HeaderText = "NAMA RUANG"
            .Columns(13).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' 14. STATUS
            .Columns(14).Width = 140
            .Columns(14).HeaderText = "STATUS"
            .Columns(14).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        End With
    End Sub

    Private Sub CbNamaJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNamaJurusan.SelectedIndexChanged
        If isloading Then Exit Sub
        If CbNamaJurusan.SelectedIndex < 0 Then Exit Sub

        If CbNamaJurusan.SelectedValue Is Nothing OrElse TypeOf CbNamaJurusan.SelectedValue Is DataRowView Then Exit Sub

        Dim kodeFull As String = CbNamaJurusan.SelectedValue.ToString()
        LbKdProdi.Text = If(kodeFull.Length >= 2, Microsoft.VisualBasic.Right(kodeFull, 2), kodeFull)

        RefreshData()
    End Sub


    Private Sub HitungTotalData()
        Try
            Call KoneksiDb()

            If CbNamaJurusan.SelectedValue Is Nothing Then
                TotalData = 0 : TotalPage = 1
                Exit Sub
            End If

            Dim cari As String = "%" & TxtCariNama.Text.Trim() & "%"

            Dim sql As String =
                "SELECT COUNT(*) " &
                "FROM tbl_pengampu_matakuliah dp " &
                "JOIN tbl_dosen d ON dp.Kd_Dosen = d.Kd_Dosen " &
                "JOIN tbl_matakuliah m ON dp.Kd_Matakuliah = m.Kd_Matakuliah " &
                "JOIN tbl_jadwal_matkul j ON dp.KdPengampu = j.KdPengampu " &
                "WHERE d.Kd_Prodi = @prodi AND d.Nm_Dosen LIKE @cari "

            If CbTahunAkademik.Text <> "ALL" Then
                sql &= " AND dp.Tahun_Akademik = @thn "
            End If

            If CbNamaSemester.Text = "GANJIL" Then
                sql &= " AND m.Semester_Matakuliah IN (1,3,5,7) "
            ElseIf CbNamaSemester.Text = "GENAP" Then
                sql &= " AND m.Semester_Matakuliah IN (2,4,6,8) "
            End If

            Using cmd As New MySqlCommand(sql, DbKoneksi)
                cmd.Parameters.AddWithValue("@prodi", CbNamaJurusan.SelectedValue)
                cmd.Parameters.AddWithValue("@cari", cari)
                If CbTahunAkademik.Text <> "ALL" Then cmd.Parameters.AddWithValue("@thn", CbTahunAkademik.Text)

                TotalData = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            TotalPage = CInt(Math.Ceiling(TotalData / CDbl(PageSize)))
            If TotalPage <= 0 Then TotalPage = 1

        Catch ex As Exception
            MsgBox("Error Hitung: " & ex.Message, vbCritical)
            TotalData = 0 : TotalPage = 1
        End Try
    End Sub

    Private Sub TampilkanDataGridJadwal()
        Try
            Call KoneksiDb()

            If CbNamaJurusan.SelectedValue Is Nothing Then
                DataGridPenjaMatkul.DataSource = Nothing
                UpdateNavigatorState()
                Exit Sub
            End If

            Dim offset As Integer = (CurrentPage - 1) * PageSize
            Dim cari As String = "%" & TxtCariNama.Text.Trim() & "%"

            Dim sql As String =
                "SELECT " &
                "dp.KdPengampu AS KdPengampu, " &
                "dp.Tahun_Akademik AS Tahun_Akademik, " &
                "COALESCE(h.Nm_Hari, j.Id_Hari) AS Hari, " &
                "IF(m.Semester_Matakuliah % 2 = 0, 'GENAP', 'GANJIL') AS Nama_Semester, " &
                "j.JamAwal AS JamAwal, " &
                "j.JamAkhir AS JamAkhir, " &
                "d.Nm_Dosen AS Nm_Dosen, " &
                "m.Semester_Matakuliah AS Semester_Matakuliah, " &
                "m.Kd_Matakuliah AS Kd_Matakuliah, " &
                "m.Nm_Matakuliah AS Nm_Matakuliah, " &
                "m.Sks_Matakuliah AS Sks_Matakuliah, " &
                "m.Teori_Matakuliah AS Teori_Matakuliah, " &
                "m.Praktek_Matakuliah AS Praktek_Matakuliah, " &
                "r.Nm_Ruangan AS Nm_Ruangan, " &
                "'SUDAH TERJADWAL' AS STATUS " &
                "FROM tbl_pengampu_matakuliah dp " &
                "JOIN tbl_dosen d ON dp.Kd_Dosen = d.Kd_Dosen " &
                "JOIN tbl_matakuliah m ON dp.Kd_Matakuliah = m.Kd_Matakuliah " &
                "JOIN tbl_jadwal_matkul j ON dp.KdPengampu = j.KdPengampu " &
                "LEFT JOIN tbl_hari h ON j.Id_Hari = h.Id_Hari " &
                "JOIN tbl_ruangkelas r ON j.Kd_Ruangan = r.Kd_Ruangan " &
                "WHERE d.Kd_Prodi = @prodi AND d.Nm_Dosen LIKE @cari "

            If CbTahunAkademik.Text <> "ALL" Then
                sql &= " AND dp.Tahun_Akademik = @thn "
            End If

            If CbNamaSemester.Text = "GANJIL" Then
                sql &= " AND m.Semester_Matakuliah IN (1,3,5,7) "
            ElseIf CbNamaSemester.Text = "GENAP" Then
                sql &= " AND m.Semester_Matakuliah IN (2,4,6,8) "
            End If

            sql &= " ORDER BY dp.Tahun_Akademik DESC, j.Id_Hari, j.JamAwal "
            sql &= " LIMIT @off, @lim "

            Dim dt As New DataTable
            Using da As New MySqlDataAdapter(sql, DbKoneksi)
                da.SelectCommand.Parameters.AddWithValue("@prodi", CbNamaJurusan.SelectedValue)
                da.SelectCommand.Parameters.AddWithValue("@cari", cari)
                If CbTahunAkademik.Text <> "ALL" Then da.SelectCommand.Parameters.AddWithValue("@thn", CbTahunAkademik.Text)
                da.SelectCommand.Parameters.AddWithValue("@off", offset)
                da.SelectCommand.Parameters.AddWithValue("@lim", PageSize)
                da.Fill(dt)
            End Using

            DataGridPenjaMatkul.DataSource = dt
            AktifDataGridJadwal()
            UpdateNavigatorState()

            LbTotalBaris.Text = "Total Data: " & TotalData.ToString()
            LbHasilBagiHalaman.Text = "Total Hal: " & TotalPage.ToString()
            LbJumlahBaris.Text = "Jumlah Baris Halaman: " & DataGridPenjaMatkul.Rows.Count.ToString()

        Catch ex As Exception
            MsgBox("Gagal Tampilkan Data: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub FrmDataPenjaMatkul_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isloading = True

        Try
            If Not SystemInformation.TerminalServerSession Then
                Dim dgvType As Type = DataGridPenjaMatkul.GetType()
                Dim pi As Reflection.PropertyInfo = dgvType.GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
                pi.SetValue(DataGridPenjaMatkul, True, Nothing)
            End If
        Catch
        End Try

        Try
            isloading = True
            TampilkanJurusan()
            IsiComboSemesterPilihan()
            TampilkanTahunAkademik()
            CbNamaJurusan.SelectedIndex = -1
            DataGridPenjaMatkul.DataSource = Nothing
            isloading = False


        Catch ex As Exception
            MsgBox("Gagal Load Form: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub ComboBoxEntries_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxEntries.SelectedIndexChanged
        If isloading Then Exit Sub

        Dim ps As Integer
        If Integer.TryParse(ComboBoxEntries.Text, ps) Then
            PageSize = ps
        Else
            PageSize = 10
        End If

        RefreshData()
    End Sub

    Private Sub CbNamaSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNamaSemester.SelectedIndexChanged
        If Not isloading Then RefreshData()
    End Sub

    Private Sub CbTahunAkademik_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbTahunAkademik.SelectedIndexChanged
        If Not isloading Then RefreshData()
    End Sub

    Private Sub TxtCariNama_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCariNama.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BtnCari.PerformClick()
        End If
    End Sub

    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        If CbNamaJurusan.SelectedIndex < 0 Then
            MsgBox("Pilih Jurusan terlebih dahulu!", vbExclamation)
            Exit Sub
        End If

        RefreshData()
    End Sub

    Private Sub UpdateNavigatorState()
        BindingNavigatorMoveFirstItem.Enabled = (CurrentPage > 1)
        BindingNavigatorMovePreviousItem.Enabled = (CurrentPage > 1)
        BindingNavigatorMoveNextItem.Enabled = (CurrentPage < TotalPage)
        BindingNavigatorMoveLastItem.Enabled = (CurrentPage < TotalPage)

        BindingNavigatorPositionItem.Text = CurrentPage.ToString()
        BindingNavigatorCountItem.Text = "of " & TotalPage.ToString()
    End Sub

    Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click
        If CurrentPage < TotalPage Then
            CurrentPage += 1
            TampilkanDataGridJadwal()
        End If
    End Sub

    Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click
        If CurrentPage > 1 Then
            CurrentPage -= 1
            TampilkanDataGridJadwal()
        End If
    End Sub

    Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click
        CurrentPage = 1
        TampilkanDataGridJadwal()
    End Sub

    Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click
        CurrentPage = TotalPage
        TampilkanDataGridJadwal()
    End Sub

    Private Sub PrepareComboHariRuang(target As FrmPenjaMatkul)
        Call KoneksiDb()

        ' Hari
        Dim dtHari As New DataTable
        Using daH As New MySqlDataAdapter("SELECT Id_Hari, Nm_Hari FROM tbl_hari ORDER BY Nm_Hari", DbKoneksi)
            daH.Fill(dtHari)
        End Using
        target.CbNamaHari.DataSource = dtHari
        target.CbNamaHari.DisplayMember = "Nm_Hari"
        target.CbNamaHari.ValueMember = "Id_Hari"
        target.CbNamaHari.SelectedIndex = -1

        ' Ruang
        Dim dtRuang As New DataTable
        Using daR As New MySqlDataAdapter("SELECT Kd_Ruangan, Nm_Ruangan FROM tbl_ruangkelas ORDER BY Nm_Ruangan", DbKoneksi)
            daR.Fill(dtRuang)
        End Using
        target.CbRuangKelas.DataSource = dtRuang
        target.CbRuangKelas.DisplayMember = "Nm_Ruangan"
        target.CbRuangKelas.ValueMember = "Kd_Ruangan"
        target.CbRuangKelas.SelectedIndex = -1
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        If CbNamaJurusan.SelectedIndex = -1 Then
            MsgBox("Pilih Jurusan terlebih dahulu!", vbExclamation)
            Exit Sub
        End If

        With FrmPenjaMatkul
            ' styling tombol
            .BtnKeluar.BackColor = Color.CornflowerBlue
            .BtnSimpan.BackColor = Color.CornflowerBlue
            .BtnHapus.BackColor = Color.Red
            .BtnHapus.Enabled = False

            ' sinkron filter
            .CbNamaJurusan.Text = Me.CbNamaJurusan.Text
            .CbSemester.Text = If(Me.CbNamaSemester.Text = "ALL", "", Me.CbNamaSemester.Text)
            .CbTahunAkademik.Text = If(Me.CbTahunAkademik.Text = "ALL", "", Me.CbTahunAkademik.Text)
            .CbNamaJurusan.Enabled = False

            ' reset input
            .TxtKdPengampu.Clear()
            .BersihkanKotakBesar()

            PrepareComboHariRuang(FrmPenjaMatkul)

            Dim hasil As DialogResult = .ShowDialog()
            If hasil = DialogResult.OK Then
                RefreshData()
            End If
        End With

        RefreshData()
    End Sub

    Private Sub DataGridPenjaMatkul_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridPenjaMatkul.CellMouseDoubleClick
        Try
            If e.RowIndex < 0 Then Exit Sub
            Dim row As DataGridViewRow = DataGridPenjaMatkul.Rows(e.RowIndex)

            Dim kdKey As String = row.Cells(0).Value.ToString()

            With FrmPenjaMatkul
                ' load combo hari & ruang dulu
                PrepareComboHariRuang(FrmPenjaMatkul)

                .TxtKdPengampu.Text = kdKey
                .CbTahunAkademik.Text = row.Cells(1).Value.ToString()
                .CbNamaHari.Text = row.Cells(2).Value.ToString()
                .CbSemester.Text = row.Cells(3).Value.ToString()
                .TxtJamAwal.Text = row.Cells(4).Value.ToString()
                .TxtJamAkhir.Text = row.Cells(5).Value.ToString()
                .CbNamaJurusan.Text = Me.CbNamaJurusan.Text
                .CbNamaJurusan.Enabled = False

                .CbRuangKelas.Text = row.Cells(13).Value.ToString()

                Call KoneksiDb()
                Dim sqlDetail As String =
                    "SELECT d.Kd_Dosen, d.Nidn_Dosen, d.Nm_Dosen, " &
                    "m.Kd_Matakuliah, m.Nm_Matakuliah, m.Sks_Matakuliah, " &
                    "m.Teori_Matakuliah, m.Praktek_Matakuliah, m.Semester_Matakuliah " &
                    "FROM tbl_pengampu_matakuliah pm " &
                    "JOIN tbl_dosen d ON pm.Kd_Dosen = d.Kd_Dosen " &
                    "JOIN tbl_matakuliah m ON pm.Kd_Matakuliah = m.Kd_Matakuliah " &
                    "WHERE pm.KdPengampu = @kd"

                Using cmd As New MySqlCommand(sqlDetail, DbKoneksi)
                    cmd.Parameters.AddWithValue("@kd", kdKey)
                    Using dr = cmd.ExecuteReader()
                        If dr.Read() Then
                            .TxtKdDosen.Text = dr("Kd_Dosen").ToString()
                            .LbNIDN.Text = dr("Nidn_Dosen").ToString()
                            .LbNamaDosen.Text = dr("Nm_Dosen").ToString()
                            .TxtKdMatkul.Text = dr("Kd_Matakuliah").ToString()
                            .LbNamaMatkul.Text = dr("Nm_Matakuliah").ToString()
                            .LbSKS.Text = dr("Sks_Matakuliah").ToString()
                            .LbSKSTeori.Text = dr("Teori_Matakuliah").ToString()
                            .LbSKSPraktek.Text = dr("Praktek_Matakuliah").ToString()
                            .LbSMTR.Text = dr("Semester_Matakuliah").ToString()
                        End If
                    End Using
                End Using

                ' mode edit
                .BtnSimpan.Text = "Ubah"
                .BtnSimpan.Enabled = True
                .BtnSimpan.BackColor = Color.CornflowerBlue

                .BtnHapus.Enabled = True
                .BtnHapus.BackColor = Color.CornflowerBlue

                .BtnKeluar.Text = "Batal"
                .BtnKeluar.BackColor = Color.CornflowerBlue

                Dim hasil As DialogResult = .ShowDialog()
                If hasil = DialogResult.OK Then
                    RefreshData()
                End If

            End With

            RefreshData()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        Finally
            If DbKoneksi IsNot Nothing AndAlso DbKoneksi.State = ConnectionState.Open Then DbKoneksi.Close()
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If MsgBox("Apakah anda yakin ingin keluar?", vbQuestion + vbYesNo) = vbYes Then
            Me.Close()
        End If
    End Sub

End Class
