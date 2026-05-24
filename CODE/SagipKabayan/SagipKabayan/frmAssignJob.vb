Imports System.Data.SqlClient

Public Class frmAssignJob
    Private ReadOnly ConnectionString As String = "Data Source=DESKTOP-QD7KISF\SQLEXPRESS;Initial Catalog=DB_SagipKabayan;Integrated Security=True"

    ' Conduits to receive data from the Main Board
    Public Property TargetQuestID As Integer
    Public Property TargetQuestTitle As String

    Private Sub frmAssignJob_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set the UI visual label header text dynamically
        lblJobTitle.Text = TargetQuestTitle

        ' Load verified workers from the database table into the ComboBox
        LoadRegisteredEmployees()
    End Sub

    Private Sub LoadRegisteredEmployees()
        Dim conn As New SqlConnection(ConnectionString)
        ' Pulls ONLY employees who are active (IsActive = 1) so removed ones vanish from view
        Dim query As String = "SELECT EmployeeID, FullName FROM tbl_Employees WHERE IsActive = 1 ORDER BY FullName ASC"
        Dim cmd As New SqlCommand(query, conn)
        Dim dt As New DataTable()

        Try
            conn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using

            ' Map the dropdown menu properties
            cmbEmployees.DataSource = dt
            cmbEmployees.DisplayMember = "FullName"    ' What the operator sees on screen
            cmbEmployees.ValueMember = "EmployeeID"      ' The hidden unique primary key ID 

            ' Clear labels if no employees exist
            If dt.Rows.Count = 0 Then
                MessageBox.Show("No active workers available in the roster.", "System Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
            Else
                ' Trigger initial display for the first employee in the list
                UpdateEmployeeDetailsDisplay()
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading employee index: " & ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Dispose()
        End Try
    End Sub

    ' AUTOMATED TRIGGER: Fires instantly whenever a different employee name is selected in the dropdown
    Private Sub cmbEmployees_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbEmployees.SelectedIndexChanged
        UpdateEmployeeDetailsDisplay()
    End Sub

    ' DATABASE QUERY ROUTINE: Fetches the highlighted worker's complete profile
    Private Sub UpdateEmployeeDetailsDisplay()
        ' Guard clause: Exit if the list is still loading or empty
        If cmbEmployees.SelectedValue Is Nothing OrElse Not IsNumeric(cmbEmployees.SelectedValue.ToString()) Then Return

        Dim currentEmployeeID As Integer = Convert.ToInt32(cmbEmployees.SelectedValue)

        Using conn As New SqlConnection(ConnectionString)
            Dim query As String = "SELECT SectorType, VerificationDocNo, SkillsSummary, ContactNumber FROM tbl_Employees WHERE EmployeeID = @EmpID"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@EmpID", currentEmployeeID)

                Try
                    conn.Open()
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Push the database values straight into your UI labels!
                            lblSector.Text = reader("SectorType").ToString()
                            lblDocNo.Text = reader("VerificationDocNo").ToString()
                            lblSkills.Text = reader("SkillsSummary").ToString()

                            ' OPTIONAL CHECK: Verifies if the control variable matches your UI label
                            If reader("ContactNumber") Is DBNull.Value OrElse String.IsNullOrWhiteSpace(reader("ContactNumber").ToString()) Then
                                lblContactNo.Text = "None Provided"
                            Else
                                lblContactNo.Text = reader("ContactNumber").ToString()
                            End If
                        End If
                    End Using
                Catch ex As Exception
                    ' Fail silently during loading transitions
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        If cmbEmployees.SelectedValue Is Nothing Then Return

        Dim selectedEmployeeID As Integer = Convert.ToInt32(cmbEmployees.SelectedValue)
        Dim employeeName As String = cmbEmployees.Text

        Dim conn As New SqlConnection(ConnectionString)
        Dim query As String = "UPDATE tbl_Quests SET EmployeeID = @EmployeeID, QuestStatus = 'Ongoing' WHERE QuestID = @QuestID"
        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@EmployeeID", selectedEmployeeID)
        cmd.Parameters.AddWithValue("@QuestID", TargetQuestID)

        Try
            conn.Open()
            cmd.ExecuteNonQuery()

            ' Confirmation banner showing exactly who took what specific job placement!
            MessageBox.Show("Placement successful!" & vbCrLf & vbCrLf &
                            "Worker: " & employeeName & vbCrLf &
                            "Assigned Job: " & TargetQuestTitle & vbCrLf &
                            "Status: Deployed (Ongoing)",
                            "Deployment Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Database assignment routine failed: " & ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            cmd.Dispose()
            conn.Dispose()
        End Try
    End Sub

    ' =========================================================================
    ' 🗑️ SOFT-DELETE: Hides worker from ComboBox selection lists safely
    ' =========================================================================
    Private Sub btnDeleteAssignment_Click(sender As Object, e As EventArgs) Handles btnDeleteAssignment.Click
        If cmbEmployees.SelectedValue Is Nothing OrElse Not IsNumeric(cmbEmployees.SelectedValue.ToString()) Then
            MessageBox.Show("Please select a valid worker from the dropdown list first to remove them.", "System Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedEmployeeID As Integer = Convert.ToInt32(cmbEmployees.SelectedValue)
        Dim selectedEmployeeName As String = cmbEmployees.Text

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to remove '" & selectedEmployeeName & "' from the active selection roster?",
                                                      "Confirm Worker Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If confirm = DialogResult.Yes Then
            Using conn As New SqlConnection(ConnectionString)
                ' Updates IsActive to 0 so they disappear from selection lists, keeping FK references safe
                Dim query As String = "UPDATE tbl_Employees SET IsActive = 0 WHERE EmployeeID = @EmpID"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@EmpID", selectedEmployeeID)

                    Try
                        conn.Open()
                        cmd.ExecuteNonQuery()

                        MessageBox.Show("Worker '" & selectedEmployeeName & "' has been removed from the active selection list.",
                                        "Removal Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' Instantly reload the ComboBox list so they disappear on screen
                        LoadRegisteredEmployees()

                    Catch ex As Exception
                        MessageBox.Show("Error updating worker visibility flag: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        End If
    End Sub

    ' empty click/paint events kept intact for designer compatibility
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
    End Sub

    Private Sub lblDocNo_Click(sender As Object, e As EventArgs) Handles lblDocNo.Click
    End Sub

    Private Sub lblSkills_Click(sender As Object, e As EventArgs) Handles lblSkills.Click
    End Sub

    Private Sub Panel5_Paint(sender As Object, e As PaintEventArgs) Handles Panel5.Paint
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    End Sub
End Class