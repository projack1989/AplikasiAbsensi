Imports MySql.Data.MySqlClient
Public Class Form1
    Dim myDB As MySqlConnection
    Dim WithEvents FpVer As FlexCodeSDK_FTM.FinFPVer
    Dim WithEvents FpReg As FlexCodeSDK_FTM.FinFPReg
    Dim Template As String
    Dim EmpID As String
    Dim FpIndex As Byte
    Dim ItIsUniqueTemplate As Boolean
    Dim SN As String = "H920J04631"
    Dim VerificationCode As String = "4D03-0F-61A-A7-JNKF"
    Dim ActivationCode As String = "R25C-46CD-DA0C-EAD3-E51B-C32E"
    Dim KeyEncrypt As String = "123456789"
    Dim randomString As String

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        randomString = GenerateRandomString(20, False)
        'MessageBox.Show(randomString)
        TextBox1.Text = randomString
        TextBox1.Visible = False
        myDB = New MySqlConnection
        myDB.ConnectionString = "server=127.0.0.1;user id=root;password=;database=FlexCodeSDK"
        myDB.Open()
        If myDB.State = ConnectionState.Open Then
            Button1.Enabled = True
            Dim sqlCommand As New MySqlCommand
            sqlCommand.Connection = myDB
            sqlCommand.CommandText = "
            SELECT
	            tmur.s_id_user,
	            tmmr.s_id_member,
	            tmmr.s_nik,
	            tmur.s_nama_user AS s_nama,
	            tmmr.s_tempat_lahir,
	            tmmr.d_tgl_lahir,
	            tmmr.s_id_jenis_kelamin,
	            tmpjk.s_desc AS desc_jenis_kelamin,
	            tmmr.s_id_golongan_darah,
	            tmpgd.s_desc AS desc_golongan_darah,
	            tmmr.s_alamat,
	            tmmr.s_no_hp,
	            tmmr.s_pekerjaan,
	            tmmr.s_id_kewarganegaraan,
	            tmpkn.s_desc AS desc_kewarganegaraan,
	            tmmr.s_foto,
	            tmmr.n_tinggi_badan,
	            tmmr.n_berat_badan,
	            tmur.s_email_user AS s_email,
	            tmgur.s_desc AS desc_group_user,
	            tmgur.s_id_group_user
            FROM
	            td_user tmmr
            JOIN tm_user tmur ON tmur.s_id_user = tmmr.s_id_user
            JOIN tm_param_golongan_darah tmpgd ON tmpgd.s_id_golongan_darah = tmmr.s_id_golongan_darah
            JOIN tm_param_jenis_kelamin tmpjk ON tmpjk.s_id_jenis_kelamin = tmmr.s_id_jenis_kelamin
            JOIN tm_param_kewarganegaraan tmpkn ON tmpkn.s_id_kewarganegaraan = tmmr.s_id_kewarganegaraan
            JOIN tm_group_user tmgur ON tmgur.s_id_group_user = tmur.s_id_group_user
            WHERE
	            tmmr.n_istatus IN ('1')
            "
            Dim rd As MySqlDataReader
            rd = sqlCommand.ExecuteReader
            If rd.HasRows Then
                Do While rd.Read
                    idMember.Items.Add(rd("s_email"))
                Loop
            End If
            rd.Close()
        Else
            Button1.Enabled = False
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Then
            MsgBox("Please enter ID and name!")
        Else
            Button1.Enabled = False
            FpReg = New FlexCodeSDK_FTM.FinFPReg
            'FpReg.DeviceInfo("H920J04632", "NYQD-E3-BAF-66-SXUV", "5FRB-A674-CFA1-5B60-1C2B-76PN")
            FpReg.DeviceInfo(SN, VerificationCode, ActivationCode)
            FpReg.FPRegistrationStart(KeyEncrypt & TextBox1.Text)
            ItIsUniqueTemplate = False
        End If
    End Sub

    Private Sub FpReg_FPRegistrationStatus(ByVal Status As FlexCodeSDK_FTM.RegistrationStatus) Handles FpReg.FPRegistrationStatus
        If Status = FlexCodeSDK_FTM.RegistrationStatus.r_OK Then
            Button2.Enabled = True
        End If
    End Sub

    Private Sub FpReg_FPRegistrationTemplate(ByVal FPTemplate As String) Handles FpReg.FPRegistrationTemplate
        Template = FPTemplate
    End Sub

    Private Sub FpReg_FPSamplesNeeded(ByVal Samples As Short) Handles FpReg.FPSamplesNeeded
        Label1.Text = Str(Samples) & "x"
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If ItIsUniqueTemplate Then
            Dim sqlCommand As New MySqlCommand
            sqlCommand.Connection = myDB
            sqlCommand.CommandText = "INSERT INTO Emp_T(EmpID,  FingerIndex, EmpTemplate,s_email_user) VALUES('" & TextBox1.Text & "'," & Str(ComboBox1.SelectedIndex) & ",'" & Template & "','" & idMember.Text & "')"
            sqlCommand.ExecuteNonQuery()
            MsgBox("OK!")

            TextBox1.Text = ""
            'TextBox2.Text = ""
            TextBox3.Text = ""
            Button1.Enabled = True
            Button3.Enabled = False
            idMember.SelectedIndex = -1
            ComboBox1.SelectedIndex = -1
            Label1.Text = "Samples Needed :"
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FpVer = New FlexCodeSDK_FTM.FinFPVer
        'FpVer.AddDeviceInfo("H920J04631", "4D03-0F-61A-A7-JNKF", "R25C-46CD-DA0C-EAD3-E51B-C32E")
        FpVer.AddDeviceInfo(SN, VerificationCode, ActivationCode)

        Dim sqlCommand As New MySqlCommand
        sqlCommand.Connection = myDB
        'sqlCommand.CommandText = "SELECT * FROM Emp_T"
        sqlCommand.CommandText = "
            SELECT 
                empt.EmpID,
                empt.EmpName,
                empt.FingerIndex,
                empt.EmpTemplate 
            FROM Emp_T as empt 
            join tm_user tmur on tmur.s_email_user = empt.s_email_user
            "
        Dim rd As MySqlDataReader
        rd = sqlCommand.ExecuteReader
        While rd.Read
            'FpVer.FPLoad(rd.GetString(0), rd.GetString(2), rd.GetString(3), "123456789" & rd.GetString(0))
            FpVer.FPLoad(rd.GetString(0), rd.GetString(2), rd.GetString(3), KeyEncrypt & rd.GetString(0))
        End While
        FpVer.FPVerificationStart()
        rd.Close()

        Button2.Enabled = False
    End Sub

    Private Sub FpVer_FPVerificationID(ByVal ID As String, ByVal FingerNr As FlexCodeSDK_FTM.FingerNumber) Handles FpVer.FPVerificationID
        EmpID = ID
        FpIndex = FingerNr
    End Sub

    Private Sub FpVer_FPVerificationStatus(ByVal Status As FlexCodeSDK_FTM.VerificationStatus) Handles FpVer.FPVerificationStatus
        FpVer.FPVerificationStop()

        If Status = FlexCodeSDK_FTM.VerificationStatus.v_OK Then
            TextBox3.Text = TextBox3.Text & "This finger already registered as ID: " & EmpID & " and Finger Index: " & Str(FpIndex) & vbNewLine & "Please register other finger"
            TextBox1.Text = ""
            'TextBox2.Text = ""
            Button1.Enabled = True
            Button3.Enabled = False
            Label1.Text = "Samples Needed :"
        ElseIf Status = FlexCodeSDK_FTM.VerificationStatus.v_NotMatch Or Status = FlexCodeSDK_FTM.VerificationStatus.v_FPListEmpty Then
            TextBox3.Text = TextBox3.Text & "Your finger is unique! Now you can save the template to database."
            ItIsUniqueTemplate = True
            Button3.Enabled = True
        ElseIf Status = FlexCodeSDK_FTM.VerificationStatus.v_VerifyCaptureFingerTouch Then
            TextBox3.Text = TextBox3.Text & vbNewLine & "Finger touch"
        ElseIf Status =
            MsgBox(Status) Then
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        JadwalLatihan.Show()
        Me.Hide()
    End Sub

    Public Function GenerateRandomString(ByRef len As Integer, ByRef upper As Boolean) As String
        Dim rand As New Random()
        Dim allowableChars() As Char = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLOMNOPQRSTUVWXYZ0123456789".ToCharArray()
        Dim final As String = String.Empty
        For i As Integer = 0 To len - 1
            final += allowableChars(rand.Next(allowableChars.Length - 1))
        Next

        Return IIf(upper, final.ToUpper(), final)
    End Function
End Class
