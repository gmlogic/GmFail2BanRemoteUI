Imports Renci.SshNet

Public Class Form1

    Private ssh As SshClient

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ssh = New SshClient(
                My.Settings.Host,
                Integer.Parse(My.Settings.Port),
                My.Settings.User,
                My.Settings.Pass
            )
            ssh.Connect()

            lblStatus.Text = "SSH Connected"
            lblStatus.ForeColor = Color.Green

            LoadJails()

        Catch ex As Exception
            lblStatus.Text = ex.Message
            lblStatus.ForeColor = Color.Red
        End Try
    End Sub

    Private Function RunSSH(cmd As String) As String
        If ssh Is Nothing OrElse Not ssh.IsConnected Then Return ""
        Using c = ssh.CreateCommand(cmd)
            Return c.Execute().Trim()
        End Using
    End Function

    ' -------------------------
    ' Fail2Ban
    ' -------------------------

    Private Sub LoadJails()
        cmbJails.Items.Clear()

        Dim output = RunSSH("fail2ban-client status | grep 'Jail list:'")
        If output = "" Then Exit Sub

        Dim parts = output.Split(":"c)
        If parts.Length < 2 Then Exit Sub

        For Each jail In parts(1).Split(","c)
            cmbJails.Items.Add(jail.Trim())
        Next

        If cmbJails.Items.Count > 0 Then cmbJails.SelectedIndex = 0
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadBannedIPs()
    End Sub

    Private Sub LoadBannedIPs()
        dgvIPs.Rows.Clear()
        dgvIPs.Columns.Clear()

        dgvIPs.Columns.Add("IP", "IP")
        dgvIPs.Columns.Add("Country", "Χώρα")

        If cmbJails.SelectedItem Is Nothing Then Exit Sub

        Dim jail = cmbJails.SelectedItem.ToString()
        Dim output = RunSSH($"fail2ban-client status {jail}")

        For Each line In output.Split(ControlChars.Lf)
            If line.Contains("Banned IP list:") Then
                Dim ips = line.Replace("Banned IP list:", "").Trim().Split(" "c)

                For Each ip In ips
                    If ip.Trim() <> "" Then
                        Dim country = GetCountry(ip.Trim())
                        dgvIPs.Rows.Add(ip.Trim(), country)
                    End If
                Next
            End If
        Next
    End Sub

    Private Function GetCountry(ip As String) As String
        Dim res = RunSSH($"geoiplookup {ip}")

        If res = "" OrElse Not res.Contains(":") Then Return "—"

        ' GeoIP Country Edition: IR, Iran
        Dim p = res.Split(":"c)
        If p.Length < 2 Then Return "—"

        Return p(1).Trim()
    End Function

    Private Sub btnBan_Click(sender As Object, e As EventArgs) Handles btnBan.Click
        If cmbJails.SelectedItem Is Nothing OrElse txtIP.Text.Trim() = "" Then Exit Sub
        RunSSH($"fail2ban-client set {cmbJails.SelectedItem} banip {txtIP.Text.Trim()}")
        LoadBannedIPs()
    End Sub

    Private Sub btnUnban_Click(sender As Object, e As EventArgs) Handles btnUnban.Click
        If cmbJails.SelectedItem Is Nothing OrElse txtIP.Text.Trim() = "" Then Exit Sub
        RunSSH($"fail2ban-client set {cmbJails.SelectedItem} unbanip {txtIP.Text.Trim()}")
        LoadBannedIPs()
    End Sub

End Class
