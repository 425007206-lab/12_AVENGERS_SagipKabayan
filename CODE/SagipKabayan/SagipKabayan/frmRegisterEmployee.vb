Imports System.Data.SqlClient

Public Class frmRegisterEmployee

    ' Connects to your active local SQL Express instance
    Private ReadOnly ConnectionString As String = "Data Source=DESKTOP-QD7KISF\SQLEXPRESS;Initial Catalog=DB_SagipKabayan;Integrated Security=True"

    Private Sub frmRegisterEmployee_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Pre-selects the first option so it isn't left blank
        cmbSectorType.SelectedIndex = 0
    End Sub

    Private Sub btnSaveEmployee_Click(sender As Object, e As EventArgs) Handles btnSaveEmployee.Click

        ' 1. CRITICAL INPUT VALIDATION (Mandatory Form Checking)
        If String.IsNullOrWhiteSpace(txtFullName.Text) Then
            MessageBox.Show("Employee Name is strictly required for registration.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFullName.Focus()
            Exit Sub
        End If

        If cmbSectorType.SelectedIndex = -1 Then
            MessageBox.Show("Please select a valid Sector Classification classification.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSectorType.Focus()
            Exit Sub
        End If

        ' 2. ADAPTIVE SOCIAL LOGIC: Verification Document is ONLY required if they are NOT homeless
        Dim selectedSector As String = cmbSectorType.SelectedItem.ToString()
        If selectedSector <> "Homeless" Then
            If String.IsNullOrWhiteSpace(txtDocNo.Text) Then
                MessageBox.Show("Verification Document Number is strictly required for " & selectedSector & " registrants.",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDocNo.Focus()
                Exit Sub
            End If
        End If

        ' 3. INSTANTIATE THE OOP BUSINESS LAYER (Fulfills Code Separation Standards)
        Dim manager As New JobManager()

        ' 4. EXECUTE & RECOVER (Handles Gap 3: Structured Exception Handling on UI Level)
        Try
            ' Safely hand off the form fields to our background worker class function
            Dim isSaved As Boolean = manager.RegisterEmployee(
            txtFullName.Text.Trim(),
            selectedSector,
            txtDocNo.Text.Trim(),
            txtSkills.Text.Trim(),
            txtContact.Text.Trim()
        )

            If isSaved Then
                MessageBox.Show("Employee has been successfully registered and verified in the LGU roster!",
                            "Registration Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Automatically close form window upon successful database commit
                Me.Close()
            Else
                MessageBox.Show("Record creation failed. The transaction dropped without modifying rows.",
                            "Database Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            ' Intercepts and bubble-up displays any server crashes or connection errors safely via prompt alert
            MessageBox.Show("An error occurred while saving to the database: " & ex.Message,
                        "System Error Intercepted", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub txtContact_TextChanged(sender As Object, e As EventArgs) Handles txtContact.TextChanged
        ' Optional text formatting event routine hooks
    End Sub

    Private Sub txtSkills_TextChanged(sender As Object, e As EventArgs) Handles txtSkills.TextChanged

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub
End Class