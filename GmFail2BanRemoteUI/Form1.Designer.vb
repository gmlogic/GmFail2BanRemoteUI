' Fail2BanRemoteUI - Form1.Designer.vb

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    ' Απαιτούμενες μεταβλητές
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

        ' cmbJails
        Me.cmbJails.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbJails.FormattingEnabled = True
        Me.cmbJails.Location = New System.Drawing.Point(20, 20)
        Me.cmbJails.Name = "cmbJails"
        Me.cmbJails.Size = New System.Drawing.Size(180, 24)
        Me.cmbJails.TabIndex = 0

        ' txtIP
        Me.txtIP.Location = New System.Drawing.Point(220, 20)
        Me.txtIP.Name = "txtIP"
        Me.txtIP.Size = New System.Drawing.Size(180, 22)
        Me.txtIP.TabIndex = 1

        ' btnRefresh
        Me.btnRefresh.Location = New System.Drawing.Point(420, 20)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(80, 25)
        Me.btnRefresh.TabIndex = 2
        Me.btnRefresh.Text = "Ανανέωση"
        Me.btnRefresh.UseVisualStyleBackColor = True

        ' btnBan
        Me.btnBan.Location = New System.Drawing.Point(520, 20)
        Me.btnBan.Name = "btnBan"
        Me.btnBan.Size = New System.Drawing.Size(80, 25)
        Me.btnBan.TabIndex = 3
        Me.btnBan.Text = "Ban"
        Me.btnBan.UseVisualStyleBackColor = True

        ' btnUnban
        Me.btnUnban.Location = New System.Drawing.Point(620, 20)
        Me.btnUnban.Name = "btnUnban"
        Me.btnUnban.Size = New System.Drawing.Size(80, 25)
        Me.btnUnban.TabIndex = 4
        Me.btnUnban.Text = "Unban"
        Me.btnUnban.UseVisualStyleBackColor = True

        ' dgvIPs
        Me.dgvIPs.AllowUserToAddRows = False
        Me.dgvIPs.AllowUserToDeleteRows = False
        Me.dgvIPs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvIPs.Location = New System.Drawing.Point(20, 60)
        Me.dgvIPs.Name = "dgvIPs"
        Me.dgvIPs.ReadOnly = True
        Me.dgvIPs.RowTemplate.Height = 24
        Me.dgvIPs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvIPs.Size = New System.Drawing.Size(680, 300)
        Me.dgvIPs.TabIndex = 5

        ' lblStatus
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(20, 380)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(131, 17)
        Me.lblStatus.TabIndex = 6
        Me.lblStatus.Text = "Κατάσταση σύνδεσης"

        ' Form1
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(720, 420)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.dgvIPs)
        Me.Controls.Add(Me.btnUnban)
        Me.Controls.Add(Me.btnBan)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.txtIP)
        Me.Controls.Add(Me.cmbJails)
        Me.Name = "Form1"
        Me.Text = "Fail2Ban Remote UI"
        CType(Me.dgvIPs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
End Class
