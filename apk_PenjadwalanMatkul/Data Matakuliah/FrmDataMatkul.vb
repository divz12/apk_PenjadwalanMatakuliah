Imports MySql.Data.MySqlClient

Public Class FrmDataMatkul

    ''' <summary> 
    ''' Mmbuat variabel untuk pagging
    ''' </summary> 
    Dim CurrentPage As Integer = 1
    Dim PageSize As Integer = 10
    Dim TotalData As Integer = 0
    Dim TotalPage As Integer = 0
    Dim Offset As Integer = 0
    Dim Batas As Integer
    'Cache Paging 
    Dim PageCache As New Dictionary(Of String, DataTable)
    Dim LastCacheKey As String = ""

    Private isloading As Boolean = True

    Function GEtCacheKey(Page As Integer) As String
        Dim Prodi As String = If(CbNamaJurusan.SelectedValue Is Nothing, "", CbNamaJurusan.SelectedValue.ToString())
        Dim NamaMatkul As String = TxtCari.Text.Trim()
        Dim StatusSem As String = CbNamaSemester.Text
        Dim Limit As String = ComboBoxEntries.Text
        Return $"{Prodi}|{NamaMatkul}|{StatusSem}|{Limit}|PAGE:{Page}"
    End Function

    Sub ClearPagingCache()
        PageCache.Clear()
        LastCacheKey = ""
    End Sub

    Sub NumberEntriesHalaman()
        ComboBoxEntries.Items.Clear()
        ComboBoxEntries.Items.AddRange({"10", "15", "20", "25", "50", "100"})
        ComboBoxEntries.SelectedIndex = 0
    End Sub

    Sub RefreshPaging()
        PageSize = Val(ComboBoxEntries.Text)
        If PageSize <= 0 Then PageSize = 10

        CurrentPage = 1
        PageCache.Clear()

        HitungTotalData()
        TampilkanDataGridMatakuliah()
        UpdateNavigatorState()
    End Sub


    Private Sub FormatRowHeader(grid As DataGridView, startIndex As Integer, PageSize As Integer)
        grid.SuspendLayout()
        grid.AllowUserToAddRows = False
        grid.RowHeadersVisible = True
        grid.RowHeadersWidth = 58
        grid.RowHeadersDefaultCellStyle.Font = New Font("Arial", 8, FontStyle.Bold)

        For i As Integer = 0 To grid.Rows.Count - 1
            grid.Rows(i).HeaderCell.Value = (startIndex + i + 1).ToString()
        Next
        grid.ResumeLayout()
    End Sub

    Sub UpdateNavigatorState()
        If TotalPage < 1 Then TotalPage = 1
        If CurrentPage < 1 Then CurrentPage = 1
        If CurrentPage > TotalPage Then CurrentPage = TotalPage

        BindingNavigatorMoveFirstItem.Enabled = (CurrentPage > 1)
        BindingNavigatorMovePreviousItem.Enabled = (CurrentPage > 1)

        BindingNavigatorMoveNextItem.Enabled = (CurrentPage < TotalPage)
        BindingNavigatorMoveLastItem.Enabled = (CurrentPage < TotalPage)

        BindingNavigatorPositionItem.Text = CurrentPage.ToString()
        BindingNavigatorCountItem.Text = $"of {TotalPage}"
    End Sub

    Sub HitungTotalData()
        Try
            ' Validasi: Kalau jurusan belum dipilih
            PageSize = Val(ComboBoxEntries.Text)
            If PageSize <= 0 Then PageSize = 10

            If CbNamaJurusan.SelectedIndex = -1 Then
                TotalData = 0
                TotalPage = 1
                CurrentPage = 1

                LbTotalBaris.Text = "Total Baris: 0"
                LbHasilBagiHalaman.Text = "Jumlah Halaman: 1"
                LbJumlahBaris.Text = "Jumlah Baris: 0"

                UpdateNavigatorState()
                Exit Sub
            End If


            Call KoneksiDb()

            QUERY = "SELECT COUNT(*) FROM tbl_matakuliah WHERE Kd_Prodi = @prodi "

            If CbNamaSemester.Text = "GANJIL" Then
                QUERY &= " AND (Semester_Matakuliah % 2 <> 0) "
            ElseIf CbNamaSemester.Text = "GENAP" Then
                QUERY &= " AND (Semester_Matakuliah % 2 = 0) "
            End If

            If TxtCari.Text <> "" Then QUERY &= " AND Nm_Matakuliah LIKE @Nama "
            If CbSemester.Text <> "" Then QUERY &= " AND Semester_Matakuliah = @Semester "

            Using CMD As New MySqlCommand(QUERY, DbKoneksi)

                CMD.Parameters.AddWithValue("@prodi", CbNamaJurusan.SelectedValue)
                If TxtCari.Text <> "" Then CMD.Parameters.AddWithValue("@Nama", "%" & TxtCari.Text & "%")
                If CbSemester.Text <> "" Then CMD.Parameters.AddWithValue("@Semester", CbSemester.Text)

                TotalData = CInt(CMD.ExecuteScalar())
            End Using

            TotalPage = If(TotalData > 0, Math.Ceiling(TotalData / PageSize), 1)
            LbTotalBaris.Text = "Total Baris: " & TotalData
            LbHasilBagiHalaman.Text = "Jumlah Halaman: " & TotalPage
        Catch ex As Exception
            MsgBox("Gagal hitung data: " & ex.Message)
        End Try
    End Sub

    Sub FormNonAktif()
        ComboBoxEntries.Enabled = False
        CbNamaJurusan.Enabled = False
        CbNamaSemester.Enabled = False
        CbSemester.Enabled = False
        TxtCari.Enabled = False
        BtnCari.Enabled = False
        DataGridMatakuliah.Enabled = False
        BtnTambah.Text = "Aktif Form"
    End Sub

    Sub FormAktif()
        ComboBoxEntries.Enabled = True
        CbNamaJurusan.Enabled = True
        CbNamaSemester.Enabled = True
        CbSemester.Enabled = True
        TxtCari.Enabled = True
        BtnCari.Enabled = True
        BtnTambah.Text = "Tambah Data"
        BtnTambah.BackColor = Color.White
        DataGridMatakuliah.Enabled = False
        DataGridMatakuliah.ReadOnly = True
    End Sub

    Sub KosongkanData()
        CbNamaJurusan.SelectedIndex = -1
        CbNamaSemester.SelectedIndex = -1
        CbSemester.Items.Clear()
        TxtCari.Text = ""
    End Sub

    Sub AktifDataGridMatakuliah()
        With DataGridMatakuliah
            .EnableHeadersVisualStyles = False

            .Font = New Font(DataGridMatakuliah.Font, FontStyle.Bold)
            DataGridMatakuliah.DefaultCellStyle.Font = New Font("Arial", 9)
            DataGridMatakuliah.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
            DataGridMatakuliah.ColumnHeadersHeight = 35

            .Columns(0).Width = 120
            .Columns(0).HeaderText = "KODE"
            .Columns(0).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns(1).Width = 410
            .Columns(1).HeaderText = "NAMA MATAKULIAH"
            .Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns(2).Width = 60
            .Columns(2).HeaderText = "SKS"
            .Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns(3).Width = 70
            .Columns(3).HeaderText = "SKS TEORI"
            .Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns(4).Width = 90
            .Columns(4).HeaderText = "SKS PRAKTEK"
            .Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns(5).Width = 80
            .Columns(5).HeaderText = "SEMESTER"
            .Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns(6).Width = 170
            .Columns(6).HeaderText = "NAMA SEMESTER"
            .Columns(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        End With
    End Sub

    Sub TampilkanDataGridMatakuliah()
        Try
            If TotalData = 0 Then
                DataGridMatakuliah.DataSource = Nothing
                LbJumlahBaris.Text = "Jumlah Baris: 0"

                TotalPage = 1
                CurrentPage = 1
                UpdateNavigatorState()

                Exit Sub
            End If

            PageSize = Val(ComboBoxEntries.Text)
            Offset = (CurrentPage - 1) * PageSize

            Call KoneksiDb()

            Dim sql As String = "SELECT Kd_Matakuliah, Nm_Matakuliah, Sks_Matakuliah, " &
                           "Teori_Matakuliah, Praktek_Matakuliah, Semester_Matakuliah, " &
                           "IF(Semester_Matakuliah % 2 = 0, 'GENAP', 'GANJIL') as Nama_Semester " &
                           "FROM tbl_matakuliah WHERE Kd_Prodi = @prodi "

            If CbNamaSemester.Text = "GANJIL" Then sql &= " AND (Semester_Matakuliah % 2 <> 0) "
            If CbNamaSemester.Text = "GENAP" Then sql &= " AND (Semester_Matakuliah % 2 = 0) "
            If TxtCari.Text <> "" Then sql &= " AND Nm_Matakuliah LIKE @Nama "
            If CbSemester.Text <> "" Then sql &= " AND Semester_Matakuliah = @Semester "

            sql &= " ORDER BY Kd_Matakuliah ASC LIMIT @Offset, @Limit"

            Using DA As New MySqlDataAdapter(sql, DbKoneksi)
                DA.SelectCommand.Parameters.AddWithValue("@prodi", CbNamaJurusan.SelectedValue)
                DA.SelectCommand.Parameters.AddWithValue("@Offset", Offset)
                DA.SelectCommand.Parameters.AddWithValue("@Limit", PageSize)

                If TxtCari.Text <> "" Then DA.SelectCommand.Parameters.AddWithValue("@Nama", "%" & TxtCari.Text & "%")
                If CbSemester.Text <> "" Then DA.SelectCommand.Parameters.AddWithValue("@Semester", CbSemester.Text)

                Dim DT As New DataTable
                DA.Fill(DT)

                DataGridMatakuliah.DataSource = DT
                Call FormatRowHeader(DataGridMatakuliah, Offset, PageSize)

                LbJumlahBaris.Text = "Jumlah Baris Entri: " & DT.Rows.Count
                UpdateNavigatorState()
            End Using

            Call AktifDataGridMatakuliah()

        Catch ex As Exception
            MsgBox("Gagal tampil data matakuliah: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub TampilkanFilterNamaProdi()
        Try
            Call KoneksiDb()
            QUERY = "SELECT Kd_Prodi, Nm_Prodi FROM tbl_prodi ORDER BY Kd_Prodi"
            DA = New MySqlDataAdapter(QUERY, DbKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            RemoveHandler CbNamaJurusan.SelectedIndexChanged, AddressOf CbNamaJurusan_SelectedIndexChanged

            CbNamaJurusan.DataSource = DT
            CbNamaJurusan.DisplayMember = "Nm_Prodi"
            CbNamaJurusan.ValueMember = "Kd_Prodi"
            CbNamaJurusan.SelectedIndex = -1

            AddHandler CbNamaJurusan.SelectedIndexChanged, AddressOf CbNamaJurusan_SelectedIndexChanged
        Catch ex As Exception
            ' MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CbNamaJurusan_SelectedIndexChanged(sender As Object, e As EventArgs)
        If isloading Or CbNamaJurusan.SelectedIndex = -1 Then Exit Sub

        TxtCari.Clear()
        Call HitungTotalData()

        If TotalData = 0 Then
            Dim Pesan As String = "Data Matakuliah pada Jurusan : " & CbNamaJurusan.Text.ToUpper() & " Belum Ada!!" & vbCrLf &
                         "Untuk Menambahkan Status Semester (" & CbNamaSemester.Text & "), Silahkan Klik Tambah Data!!"

            MsgBox(Pesan, vbCritical, "PERINGATAN")

            DataGridMatakuliah.DataSource = Nothing
            LbJumlahBaris.Text = "Jumlah Baris Entri: 0"
            UpdateNavigatorState()
        Else
            RefreshPaging()
        End If
    End Sub

    Sub IsiStatusSemester()
        CbNamaSemester.Items.Clear()
        CbNamaSemester.Items.AddRange({"GANJIL", "GENAP"})
        CbNamaSemester.SelectedIndex = -1
    End Sub

    Sub IsiAngkaSemesterByStatus()
        CbSemester.Items.Clear()
        If CbNamaSemester.Text = "GANJIL" Then
            CbSemester.Items.AddRange({"1", "3", "5", "7"})
        ElseIf CbNamaSemester.Text = "GENAP" Then
            CbSemester.Items.AddRange({"2", "4", "6", "8"})
        End If
        CbSemester.SelectedIndex = -1
        CbSemester.Text = ""
    End Sub

    Private Sub FrmDataMatakuliah_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isloading = True
        Call KoneksiDb()
        Call FormNonAktif()
        Call NumberEntriesHalaman()
        Call TampilkanFilterNamaProdi()
        Call IsiStatusSemester()
        RefreshPaging()
        Me.AcceptButton = BtnCari
        'BtnKeluar.BackColor = Color.CornflowerBlue
        isloading = False
    End Sub

    Private Sub CbNamaSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNamaSemester.SelectedIndexChanged
        If isloading Then Exit Sub

        isloading = True
        CbSemester.SelectedIndex = -1
        CbSemester.Text = ""
        isloading = False

        Call IsiAngkaSemesterByStatus()
        RefreshPaging()
    End Sub

    Private Sub CbSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbSemester.SelectedIndexChanged
        If isloading Then Exit Sub
        RefreshPaging()
    End Sub

    ' Navigator
    Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click
        If CurrentPage < TotalPage Then CurrentPage += 1 : TampilkanDataGridMatakuliah()
    End Sub
    Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click
        If CurrentPage > 1 Then CurrentPage -= 1 : TampilkanDataGridMatakuliah()
    End Sub
    Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click
        CurrentPage = 1 : TampilkanDataGridMatakuliah()
    End Sub
    Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click
        CurrentPage = TotalPage : TampilkanDataGridMatakuliah()
    End Sub

    Private Sub ComboBoxEntries_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxEntries.SelectedIndexChanged
        If isloading Then Exit Sub
        RefreshPaging()
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        If BtnTambah.Text = "Aktif Form" Then
            Call FormAktif()
            Exit Sub
        End If

        If CbNamaJurusan.SelectedIndex = -1 Then
            MsgBox("Silahkan Isi Nama Jurusan Terlebih Dahulu", vbCritical, "Informasi")
            CbNamaJurusan.Focus()
            Exit Sub
        End If

        If CbNamaSemester.SelectedIndex = -1 Then
            MsgBox("Isi Data Semester!", vbCritical, "Informasi")
            CbNamaSemester.Focus()
            Exit Sub
        End If

        FrmMatkul.Show()
        Me.Enabled = False

        With FrmMatkul
            .FormNormal()

            .BtnSimpan.Text = "Simpan"
            .BtnSimpan.BackColor = Color.CornflowerBlue
            .BtnSimpan.ForeColor = Color.White

            .BtnHapus.Enabled = False
            .BtnHapus.BackColor = Color.Red

            .CbNamaJurusan.Items.Clear()
            .CbNamaJurusan.Items.Add(Me.CbNamaJurusan.Text)
            .CbNamaJurusan.SelectedIndex = 0

            .CbNamaSemester.Text = Me.CbNamaSemester.Text
            .IsiAngkaSemesterByStatus()

            If Me.CbSemester.Text <> "" Then
                .CbSemester.Text = Me.CbSemester.Text
            End If
            .CbNamaJurusan.Enabled = False
            .CbNamaSemester.Enabled = False

            .TxtKdMatkul.Focus()
        End With

        DataGridMatakuliah.Enabled = False
    End Sub

    Public Sub TampilData()
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT * FROM vdatamatkul1 WHERE Nm_Prodi = '" & CbNamaJurusan.Text & "' " &
                        "AND Nama_Semester = '" & CbNamaSemester.Text & "'"

            DA = New MySqlDataAdapter(sql, DbKoneksi)

            Dim DT As New DataTable
            DA.Fill(DT)

            DataGridMatakuliah.DataSource = DT
        Catch ex As Exception
            MsgBox("Gagal Refresh: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If MsgBox("Apakah anda yakin ingin keluar?", vbQuestion + vbYesNo) = vbYes Then Me.Close()
    End Sub

    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        If TxtCari.Text.Trim() = "" Then
            MsgBox("Isi dulu nama matakuliah yang mau dicari!", vbExclamation, "Warning")
            TxtCari.Focus()
            Exit Sub
        End If
        Call HitungTotalData()
        If TotalData = 0 Then
            MsgBox("DATA '" & TxtCari.Text & "' TIDAK ADA DISINI .", vbInformation, "IMFOMASI")
            TxtCari.Clear()
            TxtCari.Focus()

            RefreshPaging()
            Exit Sub
        End If

        CurrentPage = 1
        Call TampilkanDataGridMatakuliah()
        DataGridMatakuliah.Enabled = True
    End Sub

    Private Sub TxtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            BtnCari_Click(Nothing, Nothing)
            e.SuppressKeyPress = True

            DataGridMatakuliah.Enabled = True
        End If
    End Sub

    Private Sub DataGridMatakuliah_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridMatakuliah.CellMouseDoubleClick
        Try
            If e.RowIndex < 0 Then Exit Sub
            Dim KdMatkul As String = DataGridMatakuliah.Rows(e.RowIndex).Cells(0).Value.ToString()
            Dim StatusSmt As String = DataGridMatakuliah.Rows(e.RowIndex).Cells(6).Value.ToString()

            FrmMatkul.Show()
            Me.Enabled = False

            With FrmMatkul
                .BtnSimpan.Text = "Ubah"
                .BtnSimpan.BackColor = Color.CornflowerBlue
                .BtnSimpan.ForeColor = Color.White

                .BtnHapus.Enabled = True
                .BtnHapus.BackColor = Color.CornflowerBlue
                .BtnHapus.ForeColor = Color.White

                .BtnKeluar.Text = "Batal"
            End With

            Call KoneksiDb()
            Using CMD_DETAIL As New MySqlCommand("SELECT * FROM tbl_matakuliah WHERE Kd_Matakuliah = @kd", DbKoneksi)
                CMD_DETAIL.Parameters.AddWithValue("@kd", KdMatkul)
                Using DR_DETAIL = CMD_DETAIL.ExecuteReader
                    If DR_DETAIL.Read() Then
                        With FrmMatkul
                            .CbNamaSemester.Items.Clear()
                            .CbNamaSemester.Items.AddRange({"GANJIL", "GENAP"})

                            .TxtKdMatkul.Text = DR_DETAIL("Kd_Matakuliah").ToString()
                            .TxtNamaMatkul.Text = DR_DETAIL("Nm_Matakuliah").ToString()
                            .CbSKS.Text = DR_DETAIL("Sks_Matakuliah").ToString()
                            .TxtTeoriMatkul.Text = DR_DETAIL("Teori_Matakuliah").ToString()
                            .TxtPraktekMatkul.Text = DR_DETAIL("Praktek_Matakuliah").ToString()

                            .CbNamaSemester.Text = StatusSmt
                            IsiAngkaSemesterByStatus()
                            .CbSemester.Text = DR_DETAIL("Semester_Matakuliah").ToString()

                            .CbNamaJurusan.Text = Me.CbNamaJurusan.Text
                        End With
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error Double Click: " & ex.Message)
        End Try
    End Sub

End Class