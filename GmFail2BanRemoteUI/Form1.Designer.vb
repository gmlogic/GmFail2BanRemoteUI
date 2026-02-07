<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents cmbJails As ComboBox
    Friend WithEvents txtIP As TextBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnBan As Button
    Friend WithEvents btnUnban As Button
    Friend WithEvents dgvIPs As DataGridView
    Friend WithEvents lblStatus As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.cmbJails = New System.Windows.Forms.ComboBox()
        Me.txtIP = New System.Windows.Forms.TextBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnBan = New System.Windows.Forms.Button()
        Me.btnUnban = New System.Windows.Forms.Button()
        Me.dgvIPs = New System.Windows.Forms.DataGridView()
        Me.lblStatus = New System.Windows.Forms.Label()
        CType(Me.dgvIPs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbJails
        '
        Me.cmbJails.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbJails.Location = New System.Drawing.Point(12, 12)
        Me.cmbJails.Name = "cmbJails"
        Me.cmbJails.Size = New System.Drawing.Size(180, 21)
        Me.cmbJails.TabIndex = 0
        '
        'txtIP
        '
        Me.txtIP.Location = New System.Drawing.Point(210, 12)
        Me.txtIP.Name = "txtIP"
        Me.txtIP.Size = New System.Drawing.Size(150, 20)
        Me.txtIP.TabIndex = 1
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(380, 12)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 25)
        Me.btnRefresh.TabIndex = 2
        Me.btnRefresh.Text = "Refresh"
        '
        'btnBan
        '
        Me.btnBan.Location = New System.Drawing.Point(480, 12)
        Me.btnBan.Name = "btnBan"
        Me.btnBan.Size = New System.Drawing.Size(70, 25)
        Me.btnBan.TabIndex = 3
        Me.btnBan.Text = "Ban"
        '
        'btnUnban
        '
        Me.btnUnban.Location = New System.Drawing.Point(560, 12)
        Me.btnUnban.Name = "btnUnban"
        Me.btnUnban.Size = New System.Drawing.Size(70, 25)
        Me.btnUnban.TabIndex = 4
        Me.btnUnban.Text = "Unban"
        '
        'dgvIPs
        '
        Me.dgvIPs.Location = New System.Drawing.Point(12, 50)
        Me.dgvIPs.Name = "dgvIPs"
        Me.dgvIPs.ReadOnly = True
        Me.dgvIPs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvIPs.Size = New System.Drawing.Size(620, 280)
        Me.dgvIPs.TabIndex = 5
        '
        'lblStatus
        '
        Me.lblStatus.Location = New System.Drawing.Point(12, 340)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(400, 20)
        Me.lblStatus.TabIndex = 6
        Me.lblStatus.Text = "Status"
        '
        'Form1
        '
        Me.ClientSize = New System.Drawing.Size(650, 370)
        Me.Controls.Add(Me.cmbJails)
        Me.Controls.Add(Me.txtIP)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnBan)
        Me.Controls.Add(Me.btnUnban)
        Me.Controls.Add(Me.dgvIPs)
        Me.Controls.Add(Me.lblStatus)
        Me.Name = "Form1"
        Me.Text = "Fail2Ban Remote UI"
        CType(Me.dgvIPs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
End Class
