Imports Renci.SshNet
Imports System.Web.Script.Serialization

Public Class Form1
    Private ssh As SshClient
    Private jailList As List(Of String)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim host = My.Settings.Host
            Dim port = Convert.ToInt32(My.Settings.Port)
            Dim user = My.Settings.User
            Dim pass = My.Settings.Pass

            ssh = New SshClient(host, port, user, pass)
            ssh.Connect()
            lblStatus.Text = "✅ Συνδέθηκε"

            jailList = New List(Of String) From {"sshd", "postfix-sasl", "pure-ftpd", "dovecot"}
            cmbJails.Items.AddRange(jailList.ToArray())
            If cmbJails.Items.Count > 0 Then cmbJails.SelectedIndex = 0

            RefreshBanList()
        Catch ex As Exception
            lblStatus.Text = "❌ Σφάλμα: " & ex.Message
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshBanList()
    End Sub

    Private Sub RefreshBanList()
        If ssh Is Nothing OrElse Not ssh.IsConnected Then Return
        If cmbJails.SelectedItem Is Nothing Then Return

        Dim jail = cmbJails.SelectedItem.ToString()
        Dim cmd = ssh.CreateCommand("fail2ban-client status " & jail)
        Dim result = cmd.Execute()

        dgvIPs.Columns.Clear()
        dgvIPs.Rows.Clear()
        dgvIPs.Columns.Add("ip", "IP")
        dgvIPs.Columns.Add("country", "Χώρα")

        Dim lines = result.Split({vbLf}, StringSplitOptions.RemoveEmptyEntries)

        For Each line In lines
            If line.Trim().Contains("Banned IP list:") Then
                Try
                    Dim colonIndex = line.IndexOf("Banned IP list:")
                    Dim ipListString = line.Substring(colonIndex + "Banned IP list:".Length).Trim()
                    Dim ipList = ipListString.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)

                    For Each ip In ipList
                        dgvIPs.Rows.Add(ip, GetGeoIP(ip))
                    Next
                Catch ex As Exception
                    lblStatus.Text = "Σφάλμα parsing IP: " & ex.Message
                End Try
            End If
        Next
    End Sub


    Private Sub btnBan_Click(sender As Object, e As EventArgs) Handles btnBan.Click
        BanOrUnban(True)
    End Sub

    Private Sub btnUnban_Click(sender As Object, e As EventArgs) Handles btnUnban.Click
        BanOrUnban(False)
    End Sub

    Private Sub BanOrUnban(isBan As Boolean)
        If ssh Is Nothing OrElse Not ssh.IsConnected Then Return
        If cmbJails.SelectedItem Is Nothing Then Return
        If String.IsNullOrWhiteSpace(txtIP.Text) Then Return

        Dim jail = cmbJails.SelectedItem.ToString()
        Dim command = $"fail2ban-client set {jail} {(If(isBan, "banip", "unbanip"))} {txtIP.Text}"

        Try
            ssh.CreateCommand(command).Execute()
            lblStatus.Text = If(isBan, "✅ Αποκλεισμός επιτυχής", "✅ Κατάργηση αποκλεισμού επιτυχής")
            RefreshBanList()
        Catch ex As Exception
            lblStatus.Text = "❌ Σφάλμα: " & ex.Message
        End Try
    End Sub

    Private cacheGeo As New Dictionary(Of String, String)

    Private Function GetGeoIP(ip As String) As String
        If cacheGeo.ContainsKey(ip) Then Return cacheGeo(ip)
        Try
            Using client As New Net.WebClient()
                Dim json = client.DownloadString($"http://ip-api.com/json/{ip}?fields=country")
                Dim js As New JavaScriptSerializer()
                Dim dict = js.Deserialize(Of Dictionary(Of String, String))(json)
                If dict.ContainsKey("country") Then
                    cacheGeo(ip) = dict("country")
                    Return dict("country")
                End If
            End Using
        Catch
            Return "Άγνωστη"
        End Try
        Return "Άγνωστη"
    End Function
End Class
