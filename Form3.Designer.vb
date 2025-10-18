<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtNamaUser = New System.Windows.Forms.TextBox()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.imgFoto = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnJadwalLatihan = New System.Windows.Forms.Button()
        Me.txtImg = New System.Windows.Forms.TextBox()
        Me.btnInfo = New System.Windows.Forms.Button()
        Me.txtSex = New System.Windows.Forms.TextBox()
        Me.txtStatusPembayaran = New System.Windows.Forms.TextBox()
        Me.lblSex = New System.Windows.Forms.Label()
        Me.lblStatusPembayaran = New System.Windows.Forms.Label()
        Me.lblInfo = New System.Windows.Forms.Label()
        CType(Me.imgFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtNamaUser
        '
        Me.txtNamaUser.Location = New System.Drawing.Point(236, 28)
        Me.txtNamaUser.Name = "txtNamaUser"
        Me.txtNamaUser.Size = New System.Drawing.Size(251, 26)
        Me.txtNamaUser.TabIndex = 1
        '
        'lblNama
        '
        Me.lblNama.AutoSize = True
        Me.lblNama.Location = New System.Drawing.Point(16, 28)
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Size = New System.Drawing.Size(51, 20)
        Me.lblNama.TabIndex = 2
        Me.lblNama.Text = "Nama"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(16, 79)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(48, 20)
        Me.lblEmail.TabIndex = 4
        Me.lblEmail.Text = "Email"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(236, 76)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(251, 26)
        Me.txtEmail.TabIndex = 3
        '
        'imgFoto
        '
        Me.imgFoto.Location = New System.Drawing.Point(549, 25)
        Me.imgFoto.Name = "imgFoto"
        Me.imgFoto.Size = New System.Drawing.Size(485, 239)
        Me.imgFoto.TabIndex = 5
        Me.imgFoto.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(14, 337)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(0, 20)
        Me.Label3.TabIndex = 6
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblInfo)
        Me.GroupBox1.Controls.Add(Me.btnJadwalLatihan)
        Me.GroupBox1.Controls.Add(Me.txtImg)
        Me.GroupBox1.Controls.Add(Me.btnInfo)
        Me.GroupBox1.Controls.Add(Me.txtSex)
        Me.GroupBox1.Controls.Add(Me.txtStatusPembayaran)
        Me.GroupBox1.Controls.Add(Me.lblSex)
        Me.GroupBox1.Controls.Add(Me.lblStatusPembayaran)
        Me.GroupBox1.Controls.Add(Me.txtEmail)
        Me.GroupBox1.Controls.Add(Me.txtNamaUser)
        Me.GroupBox1.Controls.Add(Me.imgFoto)
        Me.GroupBox1.Controls.Add(Me.lblNama)
        Me.GroupBox1.Controls.Add(Me.lblEmail)
        Me.GroupBox1.Location = New System.Drawing.Point(18, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1040, 328)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Absensi Pelatihan"
        '
        'btnJadwalLatihan
        '
        Me.btnJadwalLatihan.Location = New System.Drawing.Point(27, 270)
        Me.btnJadwalLatihan.Name = "btnJadwalLatihan"
        Me.btnJadwalLatihan.Size = New System.Drawing.Size(206, 42)
        Me.btnJadwalLatihan.TabIndex = 13
        Me.btnJadwalLatihan.Text = "Jadwal Latihan"
        Me.btnJadwalLatihan.UseVisualStyleBackColor = True
        '
        'txtImg
        '
        Me.txtImg.Location = New System.Drawing.Point(549, 278)
        Me.txtImg.Name = "txtImg"
        Me.txtImg.Size = New System.Drawing.Size(251, 26)
        Me.txtImg.TabIndex = 12
        '
        'btnInfo
        '
        Me.btnInfo.Location = New System.Drawing.Point(23, 217)
        Me.btnInfo.Name = "btnInfo"
        Me.btnInfo.Size = New System.Drawing.Size(467, 47)
        Me.btnInfo.TabIndex = 10
        Me.btnInfo.Text = "Info : Masukan Sidik Jari Anda"
        Me.btnInfo.UseVisualStyleBackColor = True
        '
        'txtSex
        '
        Me.txtSex.Location = New System.Drawing.Point(236, 124)
        Me.txtSex.Name = "txtSex"
        Me.txtSex.Size = New System.Drawing.Size(251, 26)
        Me.txtSex.TabIndex = 9
        '
        'txtStatusPembayaran
        '
        Me.txtStatusPembayaran.Location = New System.Drawing.Point(236, 168)
        Me.txtStatusPembayaran.Name = "txtStatusPembayaran"
        Me.txtStatusPembayaran.Size = New System.Drawing.Size(251, 26)
        Me.txtStatusPembayaran.TabIndex = 8
        '
        'lblSex
        '
        Me.lblSex.AutoSize = True
        Me.lblSex.Location = New System.Drawing.Point(19, 130)
        Me.lblSex.Name = "lblSex"
        Me.lblSex.Size = New System.Drawing.Size(36, 20)
        Me.lblSex.TabIndex = 7
        Me.lblSex.Text = "Sex"
        '
        'lblStatusPembayaran
        '
        Me.lblStatusPembayaran.AutoSize = True
        Me.lblStatusPembayaran.Location = New System.Drawing.Point(19, 171)
        Me.lblStatusPembayaran.Name = "lblStatusPembayaran"
        Me.lblStatusPembayaran.Size = New System.Drawing.Size(149, 20)
        Me.lblStatusPembayaran.TabIndex = 6
        Me.lblStatusPembayaran.Text = "Status Pembayaran"
        '
        'lblInfo
        '
        Me.lblInfo.AutoSize = True
        Me.lblInfo.Location = New System.Drawing.Point(303, 278)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(56, 20)
        Me.lblInfo.TabIndex = 14
        Me.lblInfo.Text = "Status"
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1069, 350)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label3)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Form3"
        Me.Text = "Fingerprint Verification"
        CType(Me.imgFoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtNamaUser As TextBox
    Friend WithEvents lblNama As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents imgFoto As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblSex As Label
    Friend WithEvents lblStatusPembayaran As Label
    Friend WithEvents txtSex As TextBox
    Friend WithEvents txtStatusPembayaran As TextBox
    Friend WithEvents btnInfo As Button
    Friend WithEvents txtImg As TextBox
    Friend WithEvents btnJadwalLatihan As Button
    Friend WithEvents lblInfo As Label
End Class
