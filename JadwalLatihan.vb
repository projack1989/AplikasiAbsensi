Imports MySql.Data.MySqlClient

Public Class JadwalLatihan
    Dim myDB As MySqlConnection
    Public ds As DataSet
    Public da As MySqlDataAdapter
    Dim myCulture As System.Globalization.CultureInfo = Globalization.CultureInfo.CurrentCulture
    Dim dayOfWeek As DayOfWeek = myCulture.Calendar.GetDayOfWeek(Date.Today)
    Dim getHari As String
    Public valueGrid As String
    Dim coloumButton As DataGridViewButtonColumn

    Private Sub JadwalLatihan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call TampilJadwal()
        Call aturDvg()
    End Sub

    Sub TampilJadwal()
        getHari = myCulture.DateTimeFormat.GetDayName(dayOfWeek)

        If getHari = "Sunday" Then
            getHari = "Minggu"
            'Label2.Text = "Minggu"
        ElseIf getHari = "Monday" Then
            getHari = "Senin"
        ElseIf getHari = "Tuesday" Then
            getHari = "Selasa"
        ElseIf getHari = "Wednesday" Then
            getHari = "Rabu"
        ElseIf getHari = "Thursday" Then
            getHari = "Kamis"
        ElseIf getHari = "Friday" Then
            getHari = "Jumat"
        Else
            getHari = "Sabtu"
        End If
        'MessageBox.Show(getHari)
        'Call koneksi()
        myDB = New MySqlConnection
        myDB.ConnectionString = "server=127.0.0.1;user id=root;password=;database=FlexCodeSDK"
        myDB.Open()
        If myDB.State = ConnectionState.Open Then

            Dim sqlCommand As New MySqlCommand
            sqlCommand.Connection = myDB
            da = New MySqlDataAdapter(
            "
            SELECT
                tmphi.s_desc AS desc_hari,
	            tmks.s_desc AS desc_kelas,
                tmrn.s_desc AS desc_ruangan,
	            tmjl.s_jam_mulai,
	            tmjl.s_jam_selesai,
                tmjl.s_id_jadwal
            FROM
	            tm_jadwal_peserta tmjpa
            RIGHT JOIN tm_jadwal tmjl ON tmjl.s_id_jadwal = tmjpa.s_id_jadwal
            JOIN tm_kelas tmks ON tmks.s_id_kelas = tmjl.s_id_kelas
            JOIN tm_param_hari tmphi ON tmphi.s_id_hari = tmjl.s_id_hari
            JOIN tm_ruangan tmrn ON tmrn.s_id_ruangan = tmjl.s_id_ruangan
            WHERE tmphi.s_desc = '" & getHari & "'
            GROUP BY
	            tmjl.s_id_jadwal,
	            tmjl.s_id_kelas,
	            tmjl.s_jam_mulai,
	            tmjl.s_jam_selesai,
	            tmks.s_desc,
	            tmphi.s_desc,
	            tmrn.s_desc,
	            tmjl.s_id_jadwal
            ", myDB
        )
            ds = New DataSet
            da.Fill(ds, "c")
            dgvJadwalLatihan.DataSource = ds.Tables("c")
        Else
            MsgBox("Koneksi ke Server Terputus")
        End If
    End Sub

    Sub aturDvg()
        Try
            Dim btn As New DataGridViewButtonColumn
            'btn.HeaderText = "Jadwal"
            'btn.Text = dgvJadwalLatihan.Columns(5)
            'btn.Name = "btn"
            'btn.UseColumnTextForButtonValue = True
            'dgvJadwalLatihan.Columns.Insert(5, btn)

            dgvJadwalLatihan.Columns(0).Width = 85
            dgvJadwalLatihan.Columns(1).Width = 85
            dgvJadwalLatihan.Columns(2).Width = 85
            dgvJadwalLatihan.Columns(3).Width = 100
            dgvJadwalLatihan.Columns(4).Width = 100
            dgvJadwalLatihan.Columns(5).Width = 100

            dgvJadwalLatihan.Columns(0).HeaderText = "Hari"
            dgvJadwalLatihan.Columns(1).HeaderText = "Kelas"
            dgvJadwalLatihan.Columns(2).HeaderText = "Ruangan"
            dgvJadwalLatihan.Columns(3).HeaderText = "Jam Mulai"
            dgvJadwalLatihan.Columns(4).HeaderText = "Jam Selesai"
            dgvJadwalLatihan.Columns(5).HeaderText = "Absensi"
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvDaftarSiswa_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvJadwalLatihan.CellContentClick
        valueGrid = dgvJadwalLatihan.CurrentCell.Value.ToString
        'MessageBox.Show(valueGrid)
        Form3.Show()
        Me.Hide()
    End Sub

    Private Sub btnRegistrasiJari_Click(sender As Object, e As EventArgs) Handles btnRegistrasiJari.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class