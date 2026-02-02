Imports MySql.Data.MySqlClient
Module MdDbKoneksi
    'membuat variabel koneksi'
    Public DbKoneksi As MySqlConnection
    Public DA As MySqlDataAdapter
    Public DS As DataSet
    Public CMD As MySqlCommand
    Public DR As MySqlDataReader
    Public Hitung As Integer = 1
    Public Kode_Jurusan As String
    Public Kode_JurusanMhs As String
    Public Kode_semester As String
    Public KodeJurusan As String
    Public KodeTahunAkademik As String
    Public Nomor As Integer
    Public Pesan As String
    Public PesanMkl As String
    Public PesanSmtr As String

    'membuat variabel perintah SQL dan lokasi database'
    Public LokasiDatabase As String
    Public SQLInsert As String
    Public SQLUpdate As String
    Public SQLHapus As String
    Public QUERY As String

    'membuat prosedur koneksi database'
    Public Sub KoneksiDb()
        Try
            'lokasi database' 
            LokasiDatabase = "Server=localhost;uid=root;Database=dbpenjadwalanmatkul;"
            DbKoneksi = New MySqlConnection(LokasiDatabase)
            If DbKoneksi.State = ConnectionState.Closed Then
                DbKoneksi.Open()
            End If
        Catch ex As Exception
            MsgBox("koneksi gagal", vbExclamation, "koneksi ke database gagal")
        End Try
    End Sub
    Function Diskonek()
        DbKoneksi.Close()
        Return DbKoneksi
    End Function

    'untuk mengatasi error karena input kutip satu / singel quoted ( ' )
    'dengan cara memanggil yaitu rep(txtnama.text)
    Public Function Rep(ByVal kata As String) As String
        Rep = Replace(kata, "'", "''")
    End Function

End Module
