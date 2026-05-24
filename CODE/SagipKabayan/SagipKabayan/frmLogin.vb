Imports System.Data.SqlClient

Public Class frmLogin

    ' SECURE AUTHENTICATION DIALOG: Processes input credentials against the database schema
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' 1. Basic User Form Verification Input Sanity Checks
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please type your Username and Password credentials.",
                            "Login Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Instantiate our N-Tier Layer Business Logic Worker Object
        Dim manager As New JobManager()

        ' 3. Execute Verification within UI Exception Block
        Try
            ' Pass data down to our secure parameterization database query method
            If manager.AuthenticateUser(txtUsername.Text.Trim(), txtPassword.Text.Trim()) Then

                ' If matches are found, greet the logged-in user with their designated database role
                MessageBox.Show("Welcome back, " & UserSession.CurrentUsername & "! Access granted as " & UserSession.CurrentUserRole & ".",
                                "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Instantiate and launch the dynamic main dashboard panel container
                Dim mainBoard As New frmMainBoard()
                mainBoard.Show()

                ' Hide this login checkpoint safely so it stays alive in the background thread
                Me.Hide()
            Else
                ' Reject bad user entries safely without compromising system state
                MessageBox.Show("Invalid Username or Password combination. Please try again.",
                                "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                txtPassword.Clear()
                txtPassword.Focus()
            End If

        Catch ex As Exception
            ' Displays database connectivity or network errors smoothly without crashing
            MessageBox.Show("An error occurred while attempting authentication: " & ex.Message,
                            "System Interface Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Safe cancellation routine that handles system resource cleanup
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' If they cancel login, shut down the application container safely to prevent background ghost PIDs
        Application.Exit()
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' This event handles form initialization states if needed later
    End Sub

End Class