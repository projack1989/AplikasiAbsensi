Imports MySql.Data.MySqlClient
Imports System.Diagnostics

Public Class Form3
    Dim myDB As MySqlConnection
    Dim WithEvents FpVer As FlexCodeSDK_FTM.FinFPVer
    Dim EmpID As String
    Dim FpIndex As Byte
    Dim MyPgSql As New Odbc.OdbcConnection
    Dim SN As String = "H920J04631"
    Dim VerificationCode As String = "4D03-0F-61A-A7-JNKF"
    Dim ActivationCode As String = "R25C-46CD-DA0C-EAD3-E51B-C32E"
    Dim KeyEncrypt As String = "123456789"
    Dim currDateTime As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    Public getValueGrid As String

    Private Sub Form3_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        disabledForm()
        myDB = New MySqlConnection
        myDB.ConnectionString = "server=127.0.0.1;user id=root;password=;database=FlexCodeSDK"
        myDB.Open()
        If myDB.State = ConnectionState.Open Then
            FpVer = New FlexCodeSDK_FTM.FinFPVer
            'FpVer.AddDeviceInfo("H920J04632", "NYQD-E3-BAF-66-SXUV", "5FRB-A674-CFA1-5B60-1C2B-76PN")
            'FpVer.AddDeviceInfo("H920J04631", "4D03-0F-61A-A7-JNKF", "R25C-46CD-DA0C-EAD3-E51B-C32E")
            FpVer.AddDeviceInfo(SN, VerificationCode, ActivationCode)
            Dim sqlCommand As New MySqlCommand
            sqlCommand.Connection = myDB
            sqlCommand.CommandText = "
            SELECT 
                empt.EmpID,
                empt.EmpName,
                empt.FingerIndex,
                empt.EmpTemplate 
            FROM Emp_T as empt
            join tm_user tmur on tmur.s_email_user = empt.s_email_user
            "
            'MsgBox("No Data")
            Dim rd As MySqlDataReader

            rd = sqlCommand.ExecuteReader
            'Debug.Print(rd)
            While rd.Read
                FpVer.FPLoad(rd.GetString(0), rd.GetString(2), rd.GetString(3), KeyEncrypt & rd.GetString(0))
            End While
            FpVer.FPVerificationStart()
            rd.Close()
        Else
            MsgBox("Please register any finger first!")
        End If
    End Sub

    Private Sub FpVer_FPVerificationID(ByVal ID As String, ByVal FingerNr As FlexCodeSDK_FTM.FingerNumber) Handles FpVer.FPVerificationID
        EmpID = ID
        FpIndex = FingerNr
    End Sub

    Private Sub FpVer_FPVerificationStatus(ByVal Status As FlexCodeSDK_FTM.VerificationStatus) Handles FpVer.FPVerificationStatus
        If Status = FlexCodeSDK_FTM.VerificationStatus.v_OK Then
            'MsgBox("FpVer_FPVerificationStatus")
            getValueGrid = JadwalLatihan.valueGrid
            Dim sqlCommand2 As New MySqlCommand
            sqlCommand2.Connection = myDB
            'sqlCommand2.CommandText = "SELECT EmpName FROM Emp_T WHERE EmpID = '" & EmpID & "'"
            sqlCommand2.CommandText = "
                SELECT 
                empt.EmpID,
                empt.EmpName,
                empt.s_email_user,
                empt.FingerIndex,
                empt.EmpTemplate,
                tmmr.s_foto,
                tmpjk.s_desc as desc_jenis_kelamin,
                tmur.s_nama_user,
                tmmr.n_status_pembayaran
            FROM Emp_T as empt 
            join tm_user tmur on tmur.s_email_user = empt.s_email_user
            join td_user tmmr on tmur.s_id_user = tmmr.s_id_user
            join tm_param_jenis_kelamin tmpjk on tmpjk.s_id_jenis_kelamin = tmmr.s_id_jenis_kelamin
            WHERE EmpID = '" & EmpID & "'"
            'MessageBox.Show(EmpID)
            Dim rd2 As MySqlDataReader
            rd2 = sqlCommand2.ExecuteReader
            If rd2.HasRows Then
                'rd2.Read()
                While rd2.Read
                    'Debug.Print(rd2.GetString(5))
                    'TextBox1.Text = TextBox1.Text & vbNewLine & "ID: " & EmpID & ", Names : " & rd2.GetString(2) & ", Finger Index : " & Str(FpIndex)
                    'MessageBox.Show(rd2.GetString(5))
                    txtNamaUser.Text = rd2.GetString(7)
                    txtEmail.Text = rd2.GetString(2)
                    txtSex.Text = rd2.GetString(6)

                    Dim pathImg As String
                    pathImg = "http://localhost:8080/Pribadi/MMA/assets/user/registrasi/"

                    txtImg.Text = pathImg & rd2.GetString(5)

                    If rd2.GetString(8) = 1 Then
                        txtStatusPembayaran.Text = "Belum Lunas"
                    Else
                        txtStatusPembayaran.Text = "Sudah Lunas"
                    End If

                    Me.imgFoto.SizeMode = PictureBoxSizeMode.StretchImage
                    imgFoto.Image = New System.Drawing.Bitmap(New IO.MemoryStream(New System.Net.WebClient().DownloadData(Me.txtImg.Text)))
                    'Me.Close()
                End While
                rd2.Close()

                sqlCommand2.CommandText = "INSERT INTO tm_data_absensi(s_id_jadwal,  EmpID, d_created_on) VALUES('" & getValueGrid & "','" & EmpID & "','" & currDateTime & "')"
                sqlCommand2.ExecuteNonQuery()
                EmpID = ""
                lblInfo.Text = "Absensi Berhasil"
            Else
                MsgBox("No Data")
            End If
        ElseIf Status = FlexCodeSDK_FTM.VerificationStatus.v_NotMatch Then
            Label3.Text = Label3.Text & vbNewLine & "Not recognized!"
            Label3.Text = ""
        ElseIf Status = FlexCodeSDK_FTM.VerificationStatus.v_VerifyCaptureFingerTouch Then
            Label3.Text = Label3.Text & vbNewLine & "Finger touch"
            Label3.Text = ""
        Else
            Label3.Text = Label3.Text & vbNewLine & "Result Status : " & Str(Status)
            Label3.Text = ""
        End If
    End Sub

    Sub disabledForm()
        txtNamaUser.Enabled = False
        txtEmail.Enabled = False
        txtSex.Enabled = False
        txtStatusPembayaran.Enabled = False
        txtImg.Visible = False
    End Sub

    Sub Bersih()
        txtNamaUser.Clear()
        txtEmail.Clear()
        txtSex.Clear()
        txtStatusPembayaran.Clear()
        txtImg.Clear()
        imgFoto.Image = Nothing
        lblInfo.Text = "Status"
    End Sub

    Private Sub btnJadwalLatihan_Click(sender As Object, e As EventArgs) Handles btnJadwalLatihan.Click
        Call Bersih()
        JadwalLatihan.Show()
        Me.Hide()
    End Sub
End Class