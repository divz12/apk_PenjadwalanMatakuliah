Imports MySql.Data.MySqlClient

Public Class FormPenjadwalanMatkul

    Dim PosisiHalaman As Integer = 0
    Dim JumlahBarisPerHalaman As Integer = 10
    Dim TotalBaris As Integer = 0
    Dim IsLoading As Boolean = True

    ' =========================
    ' LOAD PRODI (tbl_prodi)
    ' =========================
    Sub TampilkanProdi()
        Try
            Call KoneksiDb()

            Dim sql As String = "SELECT Kd_Prodi, Nm_Prodi FROM tbl_prodi ORDER BY Nm_Prodi ASC"
            Dim DA As New MySqlDataAdapter(sql, DbKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            ' Tambah baris "ALL"
            Dim dr As DataRow = DT.NewRow()
            dr("Kd_Prodi") = "ALL"
            dr("Nm_Prodi") = "ALL"
            DT.Rows.InsertAt(dr, 0)

            CbNmJurusan.DataSource = DT
            CbNmJurusan.DisplayMember = "Nm_Prodi"
            CbNmJurusan.ValueMember = "Kd_Prodi"
            CbNmJurusan.SelectedIndex = 0

        Catch ex As Exception
            MsgBox("Gagal memuat prodi: " & ex.Message)
        End Try
    End Sub

    Private Sub FormPenjadwalanMatkul_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IsLoading = True

        ' Entries per halaman
        CbEntries.Items.Clear()
        CbEntries.Items.AddRange(New Object() {"10", "15", "20", "25"})
        CbEntries.SelectedIndex = 0
        JumlahBarisPerHalaman = 10

        ' Filter Semester (ALL/GANJIL/GENAP)
        CbNmSemester.Items.Clear()
        CbNmSemester.Items.AddRange(New Object() {"ALL", "GANJIL", "GENAP"})
        CbNmSemester.SelectedIndex = 0

        ' Filter Tahun Akademik
        CbThAkademik.Items.Clear()
        CbThAkademik.Items.AddRange(New Object() {"ALL", "2023/2024", "2024/2025", "2025/2026"})
        CbThAkademik.SelectedIndex = 0

        Call TampilkanProdi()

        IsLoading = False
        Call TampilkanDataJadwal()
    End Sub

    ' =========================
    ' SETTING GRID
    ' =========================
    Sub AturGridPenjadwalan()
        If DataGridView1.ColumnCount > 0 Then
            With DataGridView1
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .RowHeadersVisible = False
                .AllowUserToAddRows = False
                .ReadOnly = True
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect

                .Columns(0).HeaderText = "NO"
                .Columns(0).Width = 40

                .Columns(1).HeaderText = "KODE PENGAMPU"
                .Columns(2).HeaderText = "TAHUN AKADEMIK"
                .Columns(3).HeaderText = "HARI"
                .Columns(4).HeaderText = "NAMA SEMESTER"
                .Columns(5).HeaderText = "JAM AWAL"
                .Columns(6).HeaderText = "JAM AKHIR"
                .Columns(7).HeaderText = "NAMA DOSEN"
                .Columns(8).HeaderText = "SEMESTER"
                .Columns(9).HeaderText = "KODE MK"
                .Columns(10).HeaderText = "NAMA MATAKULIAH"
                .Columns(11).HeaderText = "SKS"
                .Columns(12).HeaderText = "SKS TEORI"
                .Columns(13).HeaderText = "SKS PRAKTIK"
                .Columns(14).HeaderText = "NAMA RUANG"
            End With
        End If
    End Sub

    ' =========================
    ' TAMPILKAN DATA (sesuai ERD)
    ' tbl_jadwal_matkul
    ' tbl_pengampu_matakuliah
    ' tbl_dosen
    ' tbl_matakuliah
    ' tbl_hari
    ' tbl_ruangkelas
    ' =========================
    Sub TampilkanDataJadwal()
        If IsLoading Then Exit Sub

        Try
            Call KoneksiDb()

            Dim prodi As String = If(CbNmJurusan.SelectedValue Is Nothing, "ALL", CbNmJurusan.SelectedValue.ToString())
            Dim semFilter As String = CbNmSemester.Text
            Dim ta As String = CbThAkademik.Text
            Dim teksCari As String = "%" & TxtCariNama.Text.Trim() & "%"

            ' Filter utama (Prodi diambil dari tbl_matakuliah.Kd_Prodi sesuai ERD)
            Dim kriteria As String =
                " WHERE (m.Kd_Prodi = @prodi OR @prodi = 'ALL') " &
                " AND (pm.Tahun_Akademik = @ta OR @ta = 'ALL') " &
                " AND (d.Nm_Dosen LIKE @cari) "

            ' Filter Ganjil/Genap dari Semester_Matakuliah
            If semFilter = "GANJIL" Then
                kriteria &= " AND (m.Semester_Matakuliah % 2 <> 0) "
            ElseIf semFilter = "GENAP" Then
                kriteria &= " AND (m.Semester_Matakuliah % 2 = 0) "
            End If

            ' 1) HITUNG TOTAL BARIS
            Dim sqlTotal As String =
                "SELECT COUNT(*) " &
                "FROM tbl_jadwal_matkul j " &
                "JOIN tbl_pengampu_matakuliah pm ON j.KdPengampu = pm.KdPengampu " &
                "JOIN tbl_dosen d ON pm.Kd_Dosen = d.Kd_Dosen " &
                "JOIN tbl_matakuliah m ON pm.Kd_Matakuliah = m.Kd_Matakuliah " &
                "JOIN tbl_hari h ON j.Id_Hari = h.Id_Hari " &
                "JOIN tbl_ruangkelas r ON j.Kd_Ruangan = r.Kd_Ruangan " &
                kriteria

            Using cmdTotal As New MySqlCommand(sqlTotal, DbKoneksi)
                cmdTotal.Parameters.AddWithValue("@prodi", prodi)
                cmdTotal.Parameters.AddWithValue("@ta", ta)
                cmdTotal.Parameters.AddWithValue("@cari", teksCari)
                TotalBaris = Convert.ToInt32(cmdTotal.ExecuteScalar())
            End Using

            If TotalBaris = 0 Then
                If TxtCariNama.Text.Trim() <> "" Then
                    MessageBox.Show("Data dosen '" & TxtCariNama.Text & "' tidak ditemukan.",
                                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                DataGridView1.DataSource = Nothing
                UpdateFooterPagination()
                Exit Sub
            End If

            ' 2) AMBIL DATA (LIMIT/OFFSET)
            Dim sql As String =
                "SELECT " &
                "  j.KdPengampu, " &
                "  pm.Tahun_Akademik, " &
                "  h.Nm_Hari, " &
                "  IF(m.Semester_Matakuliah % 2 = 0, 'GENAP', 'GANJIL') AS Nama_Semester, " &
                "  j.JamAwal, " &
                "  j.JamAkhir, " &
                "  d.Nm_Dosen, " &
                "  m.Semester_Matakuliah AS Sem, " &
                "  m.Kd_Matakuliah, " &
                "  m.Nm_Matakuliah, " &
                "  m.Sks_Matakuliah, " &
                "  m.Teori_Matakuliah, " &
                "  m.Praktek_Matakuliah, " &
                "  r.Nm_Ruangan " &
                "FROM tbl_jadwal_matkul j " &
                "JOIN tbl_pengampu_matakuliah pm ON j.KdPengampu = pm.KdPengampu " &
                "JOIN tbl_dosen d ON pm.Kd_Dosen = d.Kd_Dosen " &
                "JOIN tbl_matakuliah m ON pm.Kd_Matakuliah = m.Kd_Matakuliah " &
                "JOIN tbl_hari h ON j.Id_Hari = h.Id_Hari " &
                "JOIN tbl_ruangkelas r ON j.Kd_Ruangan = r.Kd_Ruangan " &
                kriteria &
                " ORDER BY pm.Tahun_Akademik DESC, h.Id_Hari ASC, j.JamAwal ASC " &
                " LIMIT @limit OFFSET @offset"

            Using CMD As New MySqlCommand(sql, DbKoneksi)
                CMD.Parameters.AddWithValue("@prodi", prodi)
                CMD.Parameters.AddWithValue("@ta", ta)
                CMD.Parameters.AddWithValue("@cari", teksCari)
                CMD.Parameters.AddWithValue("@limit", JumlahBarisPerHalaman)
                CMD.Parameters.AddWithValue("@offset", PosisiHalaman * JumlahBarisPerHalaman)

                Dim DA As New MySqlDataAdapter(CMD)
                Dim DT As New DataTable
                DA.Fill(DT)

                ' Tambah kolom NO di depan
                Dim DTFinal As New DataTable
                DTFinal.Columns.Add("NO", GetType(Integer))
                DTFinal.Merge(DT)

                For i As Integer = 0 To DTFinal.Rows.Count - 1
                    DTFinal.Rows(i)("NO") = (PosisiHalaman * JumlahBarisPerHalaman) + i + 1
                Next

                DataGridView1.DataSource = DTFinal
                AturGridPenjadwalan()
                UpdateFooterPagination()
            End Using

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Sub UpdateFooterPagination()
        Dim totalHalaman As Integer = CInt(Math.Ceiling(CDbl(TotalBaris) / CDbl(JumlahBarisPerHalaman)))
        If totalHalaman <= 0 Then totalHalaman = 1

        Dim halamanSekarang As Integer = PosisiHalaman + 1

        lbTotalHal.Text = TotalBaris.ToString()
        lbJumlahHal.Text = totalHalaman.ToString()
        lbJmlhEntries.Text = DataGridView1.Rows.Count.ToString()

        BindingNavigatorPositionItem.Text = halamanSekarang.ToString()
        BindingNavigatorCountItem.Text = "of " & totalHalaman.ToString()
    End Sub

    ' =========================
    ' EVENT FILTER
    ' =========================
    Private Sub CbNmJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNmJurusan.SelectedIndexChanged
        If IsLoading Then Exit Sub

        If CbNmJurusan.SelectedValue IsNot Nothing AndAlso CbNmJurusan.SelectedValue.ToString() <> "ALL" Then
            Dim kodeFull As String = CbNmJurusan.SelectedValue.ToString()
            lbKdProdi.Text = Microsoft.VisualBasic.Strings.Right(kodeFull, 2)
        Else
            lbKdProdi.Text = "00"
        End If

        PosisiHalaman = 0
        TampilkanDataJadwal()
    End Sub

    Private Sub CbEntries_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbEntries.SelectedIndexChanged
        If IsLoading Then Exit Sub
        If CbEntries.SelectedItem Is Nothing Then Exit Sub

        JumlahBarisPerHalaman = Val(CbEntries.Text)
        PosisiHalaman = 0
        TampilkanDataJadwal()
    End Sub

    Private Sub CbNmSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNmSemester.SelectedIndexChanged
        If IsLoading Then Exit Sub
        PosisiHalaman = 0
        TampilkanDataJadwal()
    End Sub

    Private Sub CbThAkademik_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbThAkademik.SelectedIndexChanged
        If IsLoading Then Exit Sub
        PosisiHalaman = 0
        TampilkanDataJadwal()
    End Sub

    ' =========================
    ' NAVIGATOR PAGING (FIX)
    ' =========================
    Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click
        If (PosisiHalaman + 1) * JumlahBarisPerHalaman < TotalBaris Then
            PosisiHalaman += 1
            TampilkanDataJadwal()
        End If
    End Sub

    Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click
        If PosisiHalaman > 0 Then
            PosisiHalaman -= 1
            TampilkanDataJadwal()
        End If
    End Sub

    Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click
        PosisiHalaman = 0
        TampilkanDataJadwal()
    End Sub

    Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click
        Dim maxHalaman As Integer = CInt(Math.Ceiling(CDbl(TotalBaris) / CDbl(JumlahBarisPerHalaman))) - 1
        If maxHalaman < 0 Then maxHalaman = 0
        PosisiHalaman = maxHalaman
        TampilkanDataJadwal()
    End Sub

    ' =========================
    ' SEARCH
    ' =========================
    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        PosisiHalaman = 0
        TampilkanDataJadwal()
    End Sub

    Private Sub TxtCariNama_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCariNama.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BtnCari.PerformClick()
        End If
    End Sub

    ' =========================
    ' BUTTON LAIN
    ' =========================
    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Dim pesan As DialogResult = MessageBox.Show("Apakah Anda yakin ingin keluar dari form ini?",
                                                    "Konfirmasi Keluar",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question)
        If pesan = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        If CbNmJurusan.Text = "ALL" Or CbNmSemester.Text = "ALL" Or CbThAkademik.Text = "ALL" Then
            MessageBox.Show("Silakan pilih Jurusan, Semester, dan Tahun Akademik yang spesifik terlebih dahulu sebelum menambah data!",
                            "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim frmTambah As New FormBioPenjadwalanMatkul
        frmTambah.ProdiTerpilih = CbNmJurusan.SelectedValue.ToString()
        frmTambah.SemesterTerpilih = CbNmSemester.Text
        frmTambah.TATerpilih = CbThAkademik.Text

        frmTambah.ShowDialog()
        TampilkanDataJadwal()
    End Sub

End Class
