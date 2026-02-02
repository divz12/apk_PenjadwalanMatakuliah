Imports MySql.Data.MySqlClient
Public Class FrmDataDosen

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

    Function GEtCacheKey(Page As Integer) As String
        Dim Prodi As String = If(CbNamaJurusan.SelectedValue Is Nothing, "", CbNamaJurusan.SelectedValue.ToString())
        Dim NamaDosen As String = TxtCariNama.Text.Trim()
        Dim Limit As String = ComboBoxEntries.Text
        Return $"{Prodi}|{NamaDosen}|{Limit}|PAGE:{Page}"
    End Function

    Sub ClearPagingCache()
        PageCache.Clear()
        LastCacheKey = ""
    End Sub

    Sub NumberEntriesHalaman()
        ComboBoxEntries.Items.Add("10")
        ComboBoxEntries.Items.Add("15")
        ComboBoxEntries.Items.Add("20")
        ComboBoxEntries.Items.Add("25")
        ComboBoxEntries.Items.Add("50")
        ComboBoxEntries.Items.Add("100")
        ComboBoxEntries.SelectedIndex = 0
    End Sub

    Private isloading As Boolean = True

    '  reset grid
    Private Sub ResetGridDanPagingKosong()
        TotalData = 0
        TotalPage = 0
        Offset = 0

        LbTotalBaris.Text = "Total Baris Halaman: 0"
        LbHasilBagiHalaman.Text = "Jumlah Halaman: 0"
        LbJumlahBaris.Text = "Jumlah Baris Entri: 0"

        DataGridDosen.DataSource = Nothing
        DataGridDosen.Enabled = False

        BindingNavigatorPositionItem.Text = "0"
        BindingNavigatorCountItem.Text = "of 0"

        BindingNavigatorMoveFirstItem.Enabled = False
        BindingNavigatorMovePreviousItem.Enabled = False
        BindingNavigatorMoveNextItem.Enabled = False
        BindingNavigatorMoveLastItem.Enabled = False
    End Sub

    Private Function ProdiSudahDipilih() As Boolean
        Return Not (CbNamaJurusan.SelectedValue Is Nothing OrElse CbNamaJurusan.SelectedIndex < 0)
    End Function

    'menonaktifkan object
    Sub FormNonAktif()
        CbNamaJurusan.Enabled = False
        TxtCariNama.Enabled = False
        BtnCari.Enabled = False
        ComboBoxEntries.Enabled = False

        DataGridDosen.Enabled = False
        DataGridDosen.DataSource = Nothing

        BindingNavigator1.Enabled = False

        BtnTambah.Enabled = True
        BtnTambah.Text = "Aktif Form"

        BtnKeluar.Enabled = True
        BtnKeluar.Text = "Batal"
    End Sub


    'mengaktifkan object
    Sub FormAktif()
        CbNamaJurusan.Enabled = True
        TxtCariNama.Enabled = True
        BtnCari.Enabled = True
        ComboBoxEntries.Enabled = True

        DataGridDosen.Enabled = False

        BindingNavigator1.Enabled = True

        BtnTambah.Enabled = True
        BtnTambah.Text = "Tambah Data"
        BtnTambah.BackColor = Color.White

        BtnKeluar.Enabled = True
        BtnKeluar.Text = "Keluar"
    End Sub


    Sub KosongkanData()
        CbNamaJurusan.SelectedIndex = -1
        TxtCariNama.Text = ""
    End Sub

    Sub FormNormal()
        Call KosongkanData()
        Call FormAktif()
        BtnKeluar.Text = "Keluar"
    End Sub

    'Membuat Nomor Urut pada datagrid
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

    Private Sub DataGridDosen_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles DataGridDosen.DataBindingComplete
        For i As Integer = 0 To DataGridDosen.Rows.Count - 1
            DataGridDosen.Rows(i).HeaderCell.Value = (Offset + i + 1).ToString()
        Next
    End Sub


    Private Sub TampilkanGridDenganNomorDosen()
        If DataGridDosen.DataSource Is Nothing Then Exit Sub

        Offset = (CurrentPage - 1) * PageSize
        FormatRowHeader(DataGridDosen, Offset, PageSize)

        Dim dt As DataTable = TryCast(DataGridDosen.DataSource, DataTable)
        If dt IsNot Nothing Then
            LbJumlahBaris.Text = "Jumlah Baris Entri: " & dt.Rows.Count
        End If

        UpdateNavigatorState()
        AktifDataGridDosen()
    End Sub

    Sub RefreshPaging()
        CurrentPage = 1
        PageCache.Clear()
        HitungTotalData()
        LoadPage()
    End Sub

    'membuat tampilan datagridview'
    Sub AktifDataGridDosen()
        With DataGridDosen
            .EnableHeadersVisualStyles = False
            .Font = New Font(DataGridDosen.Font, FontStyle.Bold)
            DataGridDosen.DefaultCellStyle.Font = New Font("Arial", 9)
            DataGridDosen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
            DataGridDosen.ColumnHeadersHeight = 35

            DataGridDosen.Columns(0).Width = 90
            DataGridDosen.Columns(0).HeaderText = "KODE DOSEN"
            DataGridDosen.Columns(0).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridDosen.Columns(1).Width = 90
            DataGridDosen.Columns(1).HeaderText = "NIDN"
            DataGridDosen.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridDosen.Columns(2).Width = 350
            DataGridDosen.Columns(2).HeaderText = "NAMA DOSEN"
            DataGridDosen.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridDosen.Columns(3).Width = 90
            DataGridDosen.Columns(3).HeaderText = "JENIS KELAMIN"
            DataGridDosen.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridDosen.Columns(4).Width = 100
            DataGridDosen.Columns(4).HeaderText = "NOMOR HP"
            DataGridDosen.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridDosen.Columns(5).Width = 200
            DataGridDosen.Columns(5).HeaderText = "EMAIL"
            DataGridDosen.Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        End With
    End Sub

    Sub HitungTotalData()
        Try
            Call KoneksiDb()

            Dim prodiSelected As Boolean = (CbNamaJurusan.SelectedValue IsNot Nothing AndAlso CbNamaJurusan.SelectedIndex >= 0)

            If prodiSelected Then
                QUERY = "SELECT COUNT(*) FROM tbl_dosen WHERE tbl_dosen.Kd_Prodi = @Kd_Prodi"
            Else
                QUERY = "SELECT COUNT(*) FROM tbl_dosen WHERE 1=1"
            End If

            If TxtCariNama.Text <> "" Then
                QUERY &= " AND Nm_Dosen LIKE @NamaDosen"
            End If

            Using CMD As New MySqlCommand(QUERY, DbKoneksi)

                If prodiSelected Then
                    CMD.Parameters.AddWithValue("@Kd_Prodi", CbNamaJurusan.SelectedValue)
                End If

                If TxtCariNama.Text <> "" Then
                    CMD.Parameters.AddWithValue("@NamaDosen", "%" & TxtCariNama.Text & "%")
                End If

                TotalData = CInt(CMD.ExecuteScalar())
            End Using

            TotalPage = Math.Ceiling(TotalData / PageSize)
            If TotalPage < 1 Then TotalPage = 0

            LbTotalBaris.Text = "Total Baris Halaman: " & TotalData
            LbHasilBagiHalaman.Text = "Jumlah Halaman: " & TotalPage

        Catch ex As Exception
            MessageBox.Show("Error HitungTotalData: " & ex.Message)
        End Try
    End Sub


    Sub LoadPage()
        Offset = (CurrentPage - 1) * PageSize
        Dim cacheKey As String = $"{CurrentPage}-{PageSize}-{CbNamaJurusan.Text}-{TxtCariNama.Text}"

        If PageCache.ContainsKey(cacheKey) Then
            DataGridDosen.DataSource = PageCache(cacheKey)
            Exit Sub
        End If

        Call KoneksiDb()

        Dim prodiSelected As Boolean = (CbNamaJurusan.SelectedValue IsNot Nothing AndAlso CbNamaJurusan.SelectedIndex >= 0)

        QUERY = "SELECT Kd_Dosen, Nidn_Dosen, Nm_Dosen, Jk_Dosen, NoHp_Dosen, Email_Dosen FROM tbl_dosen WHERE 1=1"

        If prodiSelected Then
            QUERY &= " AND Kd_Prodi = @Kd_Prodi"
        End If

        If TxtCariNama.Text <> "" Then
            QUERY &= " AND Nm_Dosen LIKE @NamaDosen"
        End If

        QUERY &= " ORDER BY Kd_Dosen ASC LIMIT @Offset, @Limit"

        Using DA As New MySqlDataAdapter(QUERY, DbKoneksi)
            If prodiSelected Then
                DA.SelectCommand.Parameters.AddWithValue("@Kd_Prodi", CbNamaJurusan.SelectedValue)
            End If

            DA.SelectCommand.Parameters.AddWithValue("@Offset", Offset)
            DA.SelectCommand.Parameters.AddWithValue("@Limit", PageSize)

            If TxtCariNama.Text <> "" Then
                DA.SelectCommand.Parameters.AddWithValue("@NamaDosen", "%" & TxtCariNama.Text & "%")
            End If

            Dim dt As New DataTable
            DA.Fill(dt)

            PageCache(cacheKey) = dt
            DataGridDosen.DataSource = dt
        End Using

        UpdateNavigator()
    End Sub

    Sub TampilkanNamaProdi()
        Try
            Call KoneksiDb()
            QUERY = "SELECT tbl_prodi.Kd_Prodi, tbl_prodi.Nm_Prodi FROM tbl_prodi ORDER BY tbl_prodi.Kd_Prodi"

            DA = New MySqlDataAdapter(QUERY, DbKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            CbNamaJurusan.DataSource = DT
            CbNamaJurusan.DisplayMember = "Nm_Prodi"
            CbNamaJurusan.ValueMember = "Kd_Prodi"
            CbNamaJurusan.SelectedIndex = -1
            LbkdProdi.Text = ""

        Catch ex As Exception
            MsgBox("Gagal memuat data Prodi: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub TampilkanDataGridDosen()
        Try
            PageSize = Val(ComboBoxEntries.Text)
            Offset = (CurrentPage - 1) * PageSize

            Dim CacheKey As String = GEtCacheKey(CurrentPage)

            If PageCache.ContainsKey(CacheKey) Then
                Dim dtCache As DataTable = PageCache(CacheKey)
                DataGridDosen.DataSource = dtCache
                FormatRowHeader(DataGridDosen, Offset, PageSize)
                LbJumlahBaris.Text = "Jumlah Baris Entri: " & dtCache.Rows.Count
                UpdateNavigatorState()
                AktifDataGridDosen()
                Exit Sub
            End If

            Call KoneksiDb()

            QUERY = "SELECT Kd_Dosen, Nidn_Dosen, Nm_Dosen, Jk_Dosen, NoHp_Dosen, Email_Dosen
                 FROM tbl_dosen
                 WHERE 1=1"

            If CbNamaJurusan.SelectedValue IsNot Nothing AndAlso CbNamaJurusan.SelectedIndex >= 0 Then
                QUERY &= " AND Kd_Prodi = @Kd_Prodi"
            End If

            If TxtCariNama.Text.Trim() <> "" Then
                QUERY &= " AND Nm_Dosen LIKE @NamaDosen"
            End If

            QUERY &= " ORDER BY Kd_Dosen ASC LIMIT @Offset, @Limit"

            Using DAx As New MySqlDataAdapter(QUERY, DbKoneksi)
                DAx.SelectCommand.Parameters.AddWithValue("@Offset", Offset)
                DAx.SelectCommand.Parameters.AddWithValue("@Limit", PageSize)

                If CbNamaJurusan.SelectedValue IsNot Nothing AndAlso CbNamaJurusan.SelectedIndex >= 0 Then
                    DAx.SelectCommand.Parameters.AddWithValue("@Kd_Prodi", CbNamaJurusan.SelectedValue)
                End If

                If TxtCariNama.Text.Trim() <> "" Then
                    DAx.SelectCommand.Parameters.AddWithValue("@NamaDosen", "%" & TxtCariNama.Text.Trim() & "%")
                End If

                Dim DT As New DataTable
                DAx.Fill(DT)

                PageCache(CacheKey) = DT
                DataGridDosen.DataSource = DT

                FormatRowHeader(DataGridDosen, Offset, PageSize)
                LbJumlahBaris.Text = "Jumlah Baris Entri: " & DT.Rows.Count
                UpdateNavigatorState()
                DataGridDosen.ReadOnly = True
            End Using

        Catch ex As Exception
            MessageBox.Show("Error TampilkanDataGridDosen: " & ex.Message)
        End Try

        AktifDataGridDosen()
    End Sub

    Sub UpdateNavigator()
        BindingNavigatorPositionItem.Text = CurrentPage.ToString()
        BindingNavigatorCountItem.Text = $"of {TotalPage}"

        BindingNavigatorMoveFirstItem.Enabled = CurrentPage > 1
        BindingNavigatorMovePreviousItem.Enabled = CurrentPage > 1
        BindingNavigatorMoveNextItem.Enabled = CurrentPage < TotalPage
        BindingNavigatorMoveLastItem.Enabled = CurrentPage < TotalPage
    End Sub

    Sub UpdateNavigatorState()
        If TotalPage <= 0 Then
            BindingNavigatorPositionItem.Text = "0"
            BindingNavigatorCountItem.Text = "of 0"

            BindingNavigatorMoveFirstItem.Enabled = False
            BindingNavigatorMovePreviousItem.Enabled = False
            BindingNavigatorMoveNextItem.Enabled = False
            BindingNavigatorMoveLastItem.Enabled = False
            Exit Sub
        End If

        BindingNavigatorMoveFirstItem.Enabled = (CurrentPage > 1)
        BindingNavigatorMovePreviousItem.Enabled = (CurrentPage > 1)
        BindingNavigatorMoveNextItem.Enabled = (CurrentPage < TotalPage)
        BindingNavigatorMoveLastItem.Enabled = (CurrentPage < TotalPage)

        BindingNavigatorPositionItem.Text = CurrentPage.ToString()
        BindingNavigatorCountItem.Text = $"of {TotalPage}"
    End Sub

    Private Sub FrmDataDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not SystemInformation.TerminalServerSession Then
            Dim dgvType As Type = DataGridDosen.GetType
            Dim pi As Reflection.PropertyInfo = dgvType.GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
            pi.SetValue(DataGridDosen, True, Nothing)
        End If

        isloading = True
        Call KoneksiDb()
        Call NumberEntriesHalaman()
        Call TampilkanNamaProdi()
        Call FormNonAktif()

        isloading = False

    End Sub

    Private Sub ComboBoxEntries_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ComboBoxEntries.KeyPress
        e.Handled = True
    End Sub

    Private Sub ComboBoxEntries_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxEntries.SelectedIndexChanged
        If ComboBoxEntries.SelectedIndex = -1 Then Exit Sub
        PageSize = CInt(ComboBoxEntries.Text)
        RefreshPaging()
    End Sub

    Private Sub BindingNavigatorPositionItem_Leave(sender As Object, e As EventArgs) Handles BindingNavigatorPositionItem.Leave
        If Val(BindingNavigatorPositionItem.Text) < 1 Then BindingNavigatorPositionItem.Text = "1"
        If Val(BindingNavigatorPositionItem.Text) > Val(LbHasilBagiHalaman.Text) Then
            BindingNavigatorPositionItem.Text = LbHasilBagiHalaman.Text
        End If
    End Sub

    Private Sub CbNamaJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNamaJurusan.SelectedIndexChanged
        If isloading Then Exit Sub
        If CbNamaJurusan.SelectedIndex < 0 Then Exit Sub
        If CbNamaJurusan.SelectedValue Is Nothing Then Exit Sub

        Try
            Kode_Jurusan = CbNamaJurusan.SelectedValue.ToString()
            LbkdProdi.Text = Microsoft.VisualBasic.Right(Kode_Jurusan, 2)

            If ProdiBelumAdaDosen(Kode_Jurusan) Then
                If MessageBox.Show("Data dosen jurusan " & CbNamaJurusan.Text & " belum ada." & vbCrLf &
                       "Apakah ingin menambahkan data dosen?", "Informasi",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then

                    With FrmDosen
                        .LbkdProdi.Text = Kode_Jurusan
                        .TampilkanFilterNamaProdi()

                        .CbJurusan.Text = CbNamaJurusan.Text
                        .CbJurusan.Enabled = False
                        .BuatKodeDataDosen()

                        .BtnHapus.Enabled = False
                        .BtnKeluar.Text = "Batal"
                        .ShowDialog()
                        .TxtNIDN.Focus()
                    End With

                    isloading = True
                    CbNamaJurusan.SelectedIndex = -1
                    CbNamaJurusan.Text = ""
                    LbkdProdi.Text = ""
                    TxtCariNama.Text = ""
                    isloading = False

                    Call FormAktif()
                    DataGridDosen.Enabled = False

                    CurrentPage = 1
                    ClearPagingCache()
                    RefreshPaging()
                    TampilkanDataGridDosen()

                Else
                    isloading = True
                    CbNamaJurusan.SelectedIndex = -1
                    CbNamaJurusan.Text = ""
                    LbkdProdi.Text = ""
                    TxtCariNama.Text = ""
                    isloading = False

                    Call FormAktif()
                    DataGridDosen.Enabled = False

                    CurrentPage = 1
                    ClearPagingCache()
                    RefreshPaging()
                    TampilkanDataGridDosen()
                End If

                Exit Sub
            End If

            CurrentPage = 1
            ClearPagingCache()
            RefreshPaging()
            LoadPage()
            DataGridDosen.Enabled = False

        Catch ex As Exception
            MsgBox("Error Memilih Prodi: " & ex.Message, vbCritical)
        End Try

    End Sub

    'Private Sub CbNamaJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNamaJurusan.SelectedIndexChanged
    '    If CbNamaJurusan.SelectedIndex = -1 OrElse CbNamaJurusan.Text.Trim() = "" Then Exit Sub

    '    Try
    '        Call KoneksiDb()

    '        'tutup reader lama kalau masih kebuka
    '        If DR IsNot Nothing AndAlso Not DR.IsClosed Then DR.Close()

    '        CMD = New MySqlCommand("SELECT Kd_Prodi FROM tbl_prodi WHERE Nm_Prodi = @nm LIMIT 1", DbKoneksi)
    '        CMD.Parameters.AddWithValue("@nm", CbNamaJurusan.Text.Trim())

    '        DR = CMD.ExecuteReader()

    '        If DR.Read() Then
    '            Kode_Jurusan = DR("Kd_Prodi").ToString()           'FULL kode prodi buat simpan DB
    '            LbkdProdi.Text = Microsoft.VisualBasic.Right(Kode_Jurusan, 2) 'tampil 2 angka terakhir
    '        Else
    '            Kode_Jurusan = ""
    '            LbkdProdi.Text = ""
    '        End If

    '        DR.Close()
    '    Catch ex As Exception
    '        If DR IsNot Nothing AndAlso Not DR.IsClosed Then DR.Close()
    '        MessageBox.Show("Error pilih jurusan: " & ex.Message)
    '    End Try
    'End Sub


    Function ProdiBelumAdaDosen(kdProdi As String) As Boolean
        Try
            Call KoneksiDb()

            Dim sql As String = "SELECT COUNT(*) FROM tbl_dosen WHERE Kd_Prodi = @KdProdi"

            Using cmd As New MySqlCommand(sql, DbKoneksi)
                cmd.Parameters.AddWithValue("@KdProdi", kdProdi)
                Return CInt(cmd.ExecuteScalar()) = 0
            End Using

        Catch ex As Exception
            MessageBox.Show("Error validasi prodi: " & ex.Message)
            Return False
        End Try
    End Function

    Function ProdiAda(KdProdi As String) As Boolean
        Call KoneksiDb()
        QUERY = "SELECT COUNT(*) FROM tbl_dosen WHERE tbl_dosen.Kd_Prodi = @Kd_Prodi"

        Using CMDX As New MySqlCommand(QUERY, DbKoneksi)
            CMDX.Parameters.AddWithValue("@Kd_Prodi", KdProdi)
            Return CInt(CMDX.ExecuteScalar()) > 0
        End Using
    End Function

    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        Try
            Call KoneksiDb()

            If Not ProdiSudahDipilih() Then
                MsgBox("Pilih Prodi terlebih dahulu!", vbExclamation)
                CbNamaJurusan.Focus()
                Exit Sub
            End If

            If TxtCariNama.Text = "" Then
                MsgBox("Silahkan Inputkan nama yang akan dicari dahulu!", vbExclamation)
                TxtCariNama.Focus()
                Exit Sub
            End If

            'reset paging cache supaya hasil cari fresh
            CurrentPage = 1
            ClearPagingCache()

            QUERY = "SELECT DISTINCT 
                      tbl_dosen.Kd_Dosen,
                      tbl_dosen.Nidn_Dosen,
                      tbl_dosen.Nm_Dosen,
                      tbl_dosen.Jk_Dosen,
                      tbl_dosen.NoHp_Dosen,
                      tbl_dosen.Email_Dosen,
                      tbl_prodi.Nm_Prodi
                    FROM tbl_dosen
                    INNER JOIN tbl_prodi ON tbl_dosen.Kd_Prodi = tbl_prodi.Kd_Prodi
                    WHERE tbl_prodi.Nm_Prodi = @NmProdi
                      AND tbl_dosen.Nm_Dosen LIKE @NamaDosen"

            DA = New MySqlDataAdapter(QUERY, DbKoneksi)
            DA.SelectCommand.Parameters.AddWithValue("@NmProdi", CbNamaJurusan.Text)
            DA.SelectCommand.Parameters.AddWithValue("@NamaDosen", "%" & TxtCariNama.Text & "%")

            DS = New DataSet
            DA.Fill(DS)

            DataGridDosen.DataSource = DS.Tables(0)
            DataGridDosen.Enabled = True

            'Validasi jika hasil cari kosong -> balik ke data normal
            If DS.Tables(0).Rows.Count = 0 Then
                MsgBox("Data dosen tidak ditemukan!", vbInformation)

                TxtCariNama.Text = ""
                CurrentPage = 1
                ClearPagingCache()
                RefreshPaging()
                TampilkanDataGridDosen()
                DataGridDosen.Enabled = True
                Exit Sub
            End If

            'rapihin nomor urut + navigator
            PageSize = Val(ComboBoxEntries.Text)
            Offset = (CurrentPage - 1) * PageSize
            FormatRowHeader(DataGridDosen, Offset, PageSize)
            AktifDataGridDosen()

        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat pencarian data: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        Call KoneksiDb()

        If BtnTambah.Text = "Aktif Form" Then
            Call FormAktif()

            CurrentPage = 1
            ClearPagingCache()
            RefreshPaging()
            TampilkanDataGridDosen()
            DataGridDosen.Enabled = False

            Exit Sub
        End If

        If CbNamaJurusan.SelectedIndex = -1 OrElse CbNamaJurusan.SelectedValue Is Nothing Then
            MsgBox("Silahkan Pilih Nama Prodi Terlebih Dahulu!!", vbCritical + vbYes, "Peringatan")
            CbNamaJurusan.Focus()
            Exit Sub
        End If

        With FrmDosen
            .KosongkanData()
            .TampilkanFilterNamaProdi()
            .LbkdProdi.Text = CbNamaJurusan.SelectedValue.ToString()

            Dim nm As String = CbNamaJurusan.Text.Trim()
            .CbJurusan.SelectedIndex = .CbJurusan.FindStringExact(nm)
            If .CbJurusan.SelectedIndex = -1 Then
                .CbJurusan.Text = nm
            End If

            .BuatKodeDataDosen()
            .CbJurusan.Enabled = False

            .BtnHapus.Enabled = False
            .BtnHapus.BackColor = Color.Red

            .BtnKeluar.Text = "Batal"
            .BtnKeluar.BackColor = Color.CornflowerBlue

            .ShowDialog()
        End With

        'setelah tambah, refresh grid
        TxtCariNama.Text = ""
        CurrentPage = 1
        ClearPagingCache()
        RefreshPaging()
        TampilkanDataGridDosen()
        DataGridDosen.Enabled = True
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If BtnKeluar.Text = "Batal" Then
            Me.Close()
            Exit Sub
        End If

        If BtnKeluar.Text = "Keluar" Then
            Pesan = MsgBox("Anda yakin ingin keluar?", vbQuestion + vbYesNo, "Informasi")
            If Pesan = vbYes Then Me.Close()
        End If
    End Sub

    Private Sub TxtCariNama_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCariNama.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BtnCari.PerformClick()
        End If
    End Sub

    Private Sub TxtCariNama_TextChanged(sender As Object, e As EventArgs) Handles TxtCariNama.TextChanged
        If isloading Then Exit Sub

        If TxtCariNama.Text.Trim() = "" Then
            DataGridDosen.Enabled = False

            If ProdiSudahDipilih() Then
                CurrentPage = 1
                ClearPagingCache()
                RefreshPaging()
                TampilkanDataGridDosen()
            Else
                ResetGridDanPagingKosong()
            End If
        End If
    End Sub

    Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click
        CurrentPage = 1
        BindingNavigatorPositionItem.Text = CurrentPage
        UpdateNavigatorState()
        TampilkanDataGridDosen()
    End Sub

    Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click
        If CurrentPage > 1 Then
            CurrentPage -= 1
            BindingNavigatorPositionItem.Text = CurrentPage
            UpdateNavigatorState()
            TampilkanDataGridDosen()
        End If
    End Sub

    Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click
        If CurrentPage < TotalPage Then
            CurrentPage += 1
            BindingNavigatorPositionItem.Text = CurrentPage
            UpdateNavigatorState()
            TampilkanDataGridDosen()
            UpdateNavigatorState()
        End If
    End Sub

    Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click
        CurrentPage = TotalPage
        BindingNavigatorPositionItem.Text = CurrentPage
        UpdateNavigatorState()
        TampilkanDataGridDosen()
    End Sub

    Private Sub DataGridDosen_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridDosen.CellMouseDoubleClick
        Try
            If e.RowIndex < 0 Then Exit Sub
            If DataGridDosen.Rows.Count = 0 Then Exit Sub

            Dim KdDosen As String = DataGridDosen.Rows(e.RowIndex).Cells("Kd_Dosen").Value.ToString()

            FrmDosen.Show()
            Me.Enabled = True

            'TxtCariNama.Text = ""
            'CurrentPage = 1
            'ClearPagingCache()
            'RefreshPaging()
            'TampilkanDataGridDosen()

            'DataGridDosen.Enabled = False

            With FrmDosen
                .BtnSimpan.Text = "Ubah"
                .BtnSimpan.Enabled = True
                .BtnSimpan.BackColor = Color.CornflowerBlue

                .BtnKeluar.Text = "Batal"
                .BtnKeluar.Enabled = True
                .BtnKeluar.BackColor = Color.CornflowerBlue

                .BtnHapus.Enabled = True
                .BtnHapus.BackColor = Color.CornflowerBlue
            End With

            Call KoneksiDb()

            QUERY = "SELECT DISTINCT 
                    tbl_dosen.Kd_Dosen,tbl_dosen.Nidn_Dosen,
                    tbl_dosen.Nm_Dosen,tbl_dosen.Jk_Dosen,
                    tbl_dosen.NoHp_Dosen,tbl_dosen.Email_Dosen,tbl_prodi.Nm_Prodi
                    FROM tbl_dosen 
                    INNER JOIN tbl_prodi ON tbl_dosen.Kd_Prodi = tbl_prodi.Kd_Prodi 
                    WHERE tbl_prodi.Nm_Prodi = @NmProdi 
                    AND tbl_dosen.Kd_Dosen = @KdDosen"

            CMD = New MySqlCommand(QUERY, DbKoneksi)
            CMD.Parameters.AddWithValue("@NmProdi", CbNamaJurusan.Text)
            CMD.Parameters.AddWithValue("@KdDosen", KdDosen)

            DR = CMD.ExecuteReader

            If DR.Read() Then
                With FrmDosen
                    .LbKdDosen.Text = DR("Kd_Dosen").ToString()
                    .TxtNIDN.Text = DR("Nidn_Dosen").ToString()
                    .TxtNama.Text = DR("Nm_Dosen").ToString()
                    .CbJenisKelamin.Text = DR("Jk_Dosen").ToString()
                    .TxtNoHp.Text = If(IsDBNull(DR("NoHp_Dosen")), "", DR("NoHp_Dosen").ToString())
                    .TxtEmail.Text = If(IsDBNull(DR("Email_Dosen")), "", DR("Email_Dosen").ToString())
                    .CbJurusan.Text = CbNamaJurusan.Text
                End With
            Else
                MsgBox("Data Dosen tidak ditemukan!", vbExclamation)
            End If

            DR.Close()

        Catch ex As Exception
            MessageBox.Show("Terjadi Kesalahan Saat menampilkan dari datagrid dosen: " & ex.Message)
        End Try
    End Sub
    Public Sub PindahProdiDanRefresh(namaProdiBaru As String)
        Try
            isloading = True

            Dim nm As String = namaProdiBaru.Trim()

            Dim idx As Integer = CbNamaJurusan.FindStringExact(nm)
            If idx >= 0 Then
                CbNamaJurusan.SelectedIndex = idx
            Else
                CbNamaJurusan.SelectedIndex = -1
                CbNamaJurusan.Text = nm
            End If

            'reset pencarian supaya grid tampil normal
            TxtCariNama.Text = ""

            If CbNamaJurusan.SelectedValue IsNot Nothing AndAlso CbNamaJurusan.SelectedIndex >= 0 Then
                Kode_Jurusan = CbNamaJurusan.SelectedValue.ToString()
                LbkdProdi.Text = Microsoft.VisualBasic.Right(Kode_Jurusan, 2)
            Else
                Kode_Jurusan = ""
                LbkdProdi.Text = ""
            End If

        Finally
            isloading = False
        End Try

        'Paksa refresh data
        CurrentPage = 1
        ClearPagingCache()
        RefreshPaging()
        TampilkanDataGridDosen()

        DataGridDosen.Enabled = True
        Me.Enabled = True
        Me.Activate()
    End Sub
End Class