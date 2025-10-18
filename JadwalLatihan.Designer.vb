<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class JadwalLatihan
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
        Me.btnJadwalLatihan = New System.Windows.Forms.Button()
        Me.btnRegistrasiJari = New System.Windows.Forms.Button()
        Me.dgvJadwalLatihan = New System.Windows.Forms.DataGridView()
        CType(Me.dgvJadwalLatihan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnJadwalLatihan
        '
        Me.btnJadwalLatihan.Location = New System.Drawing.Point(12, 27)
        Me.btnJadwalLatihan.Name = "btnJadwalLatihan"
        Me.btnJadwalLatihan.Size = New System.Drawing.Size(867, 48)
        Me.btnJadwalLatihan.TabIndex = 2
        Me.btnJadwalLatihan.Text = "Jadwal Latihan Strive MMA"
        Me.btnJadwalLatihan.UseVisualStyleBackColor = True
        '
        'btnRegistrasiJari
        '
        Me.btnRegistrasiJari.Location = New System.Drawing.Point(12, 347)
        Me.btnRegistrasiJari.Name = "btnRegistrasiJari"
        Me.btnRegistrasiJari.Size = New System.Drawing.Size(867, 43)
        Me.btnRegistrasiJari.TabIndex = 3
        Me.btnRegistrasiJari.Text = "Absensi Pelatihan"
        Me.btnRegistrasiJari.UseVisualStyleBackColor = True
        '
        'dgvJadwalLatihan
        '
        Me.dgvJadwalLatihan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvJadwalLatihan.Location = New System.Drawing.Point(12, 81)
        Me.dgvJadwalLatihan.Name = "dgvJadwalLatihan"
        Me.dgvJadwalLatihan.RowTemplate.Height = 28
        Me.dgvJadwalLatihan.Size = New System.Drawing.Size(867, 260)
        Me.dgvJadwalLatihan.TabIndex = 4
        '
        'JadwalLatihan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(896, 523)
        Me.Controls.Add(Me.dgvJadwalLatihan)
        Me.Controls.Add(Me.btnRegistrasiJari)
        Me.Controls.Add(Me.btnJadwalLatihan)
        Me.Name = "JadwalLatihan"
        Me.Text = "JadwalLatihan"
        CType(Me.dgvJadwalLatihan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnJadwalLatihan As Button
    Friend WithEvents btnRegistrasiJari As Button
    Friend WithEvents dgvJadwalLatihan As DataGridView
End Class
