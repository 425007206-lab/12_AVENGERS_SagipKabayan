' =========================================================================
' ACADEMIC INTEGRITY CITATION (FR4 / NFR2 Compliance)
' This module utilizes structured layout patterns and role-aware 
' logic refinements developed in collaboration with an AI coding assistant.
' All database structures match the project SDAD specifications.
' =========================================================================

Imports System.Data.SqlClient

Public Class frmMainBoard

    Private ReadOnly ConnectionString As String = "Data Source=DESKTOP-QD7KISF\SQLEXPRESS;Initial Catalog=DB_SagipKabayan;Integrated Security=True"

    ' ROLE-AWARE OPERATIONS: Configures interface tasks and colors based on your division of labor
    Private Sub frmMainBoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Always populate the active work grid data list rows first (READ Operation)
        LoadActiveQuests()

        ' 2. Establish uniform UI Colors 
        Dim activeBlue As Color = Color.FromArgb(100, 149, 237) ' Your custom layout blue
        Dim criticalRed As Color = Color.Crimson               ' Professional deep crimson for data destruction
        Dim lockedGray As Color = Color.DarkGray               ' Clear gray color for disabled actions

        ' 3. Check the global session role and apply your dynamic theme states
        If UserSession.CurrentUserRole = "Standard User" Then
            ' ==========================================================
            ' 📋 STAFF SIDE (Job Management Actions are Protected/Grayed Out)
            ' ==========================================================
            btnOpenPostForm.Enabled = False       ' BLOCKED: Staff cannot create new entries
            btnEditQuest.Enabled = False          ' BLOCKED: Staff cannot modify rows (FIXED)
            btnDeleteQuest.Enabled = False        ' BLOCKED: Staff cannot drop rows

            btnOpenRegisterForm.Enabled = True    ' ALLOWED: Staff registers incoming workers
            btnAcceptQuest.Enabled = True         ' ALLOWED: Staff matches workers to quests
            btnOpenReport.Enabled = True          ' ALLOWED: Staff can view history ledger reports

            ' Color Configurations
            btnOpenPostForm.BackColor = lockedGray
            btnEditQuest.BackColor = lockedGray
            btnDeleteQuest.BackColor = lockedGray

            btnOpenRegisterForm.BackColor = activeBlue
            btnAcceptQuest.BackColor = activeBlue
            btnOpenReport.BackColor = activeBlue

            ' Update header to showcase active role workflow context
            Me.Text = "SagipKabayan Board - [STAFF ROLE: WORKER REGISTRATION & ASSIGNMENTS]"

        ElseIf UserSession.CurrentUserRole = "Admin" Then
            ' ==========================================================
            ' 👑 MANAGER SIDE (Handles back-office Employer Job Postings)
            ' ==========================================================
            btnOpenPostForm.Enabled = True        ' ALLOWED: Manager adds incoming employer jobs
            btnEditQuest.Enabled = True           ' ALLOWED: Manager modifies records (FIXED)
            btnDeleteQuest.Enabled = True         ' ALLOWED: Manager purges records

            btnOpenRegisterForm.Enabled = False   ' BLOCKED: Manager does not encode individual worker profiles
            btnAcceptQuest.Enabled = False        ' BLOCKED: Manager delegates job-matching to front desk staff
            btnOpenReport.Enabled = True          ' ALLOWED: Manager can view history ledger reports

            ' Color Configurations
            btnOpenPostForm.BackColor = activeBlue
            btnEditQuest.BackColor = activeBlue
            btnDeleteQuest.BackColor = criticalRed

            btnOpenRegisterForm.BackColor = lockedGray
            btnAcceptQuest.BackColor = lockedGray
            btnOpenReport.BackColor = activeBlue

            ' Update header to showcase active role workflow context
            Me.Text = "SagipKabayan Board - [MANAGER ROLE: EMPLOYER JOB MANAGEMENT]"
        End If
    End Sub

    ' CREATE Operation Entrypoint
    Private Sub btnOpenPostForm_Click(sender As Object, e As EventArgs) Handles btnOpenPostForm.Click
        Dim postForm As New frmPostQuest()
        postForm.ShowDialog()
        LoadActiveQuests()
    End Sub

    ' ==========================================================
    ' ✏️ UPDATE Operation Entrypoint (Physical Button Triggered)
    ' ==========================================================
    Private Sub btnEditQuest_Click(sender As Object, e As EventArgs) Handles btnEditQuest.Click
        ' Security Validation: Block unexpected click attempts from non-admin roles
        If UserSession.CurrentUserRole <> "Admin" Then Exit Sub

        ' Enforce selection bounds before accessing grid data arrays
        If dgvQuests.SelectedRows.Count = 0 Then
            MessageBox.Show("Please highlight a full job listing row from the table first to update it.", "System Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Extract data rows directly from the selected index tracker
        Dim row As DataGridViewRow = dgvQuests.SelectedRows(0)
        Dim selectedQuestID As Integer = Convert.ToInt32(row.Cells("QuestID").Value)
        Dim currentTitle As String = row.Cells("JobTitle").Value.ToString()
        Dim currentType As String = row.Cells("JobType").Value.ToString()
        Dim currentDesc As String = row.Cells("JobDescription").Value.ToString()
        Dim currentSalary As Decimal = Convert.ToDecimal(row.Cells("Salary").Value)
        Dim currentContact As String = row.Cells("EmployerContact").Value.ToString()

        ' Pass data down to our pre-configured Edit Mode state inside frmPostQuest
        Dim editForm As New frmPostQuest()
        editForm.SetupEditMode(selectedQuestID, currentTitle, currentType, currentDesc, currentSalary, currentContact)
        editForm.ShowDialog()

        ' Force immediate visual refresh of database assets
        LoadActiveQuests()
    End Sub

    ' ==========================================================
    ' 🗑️ DELETE Operation Entrypoint (Physical Button Triggered)
    ' ==========================================================
    Private Sub btnDeleteQuest_Click(sender As Object, e As EventArgs) Handles btnDeleteQuest.Click
        ' Security Validation: Block unexpected click attempts from non-admin roles
        If UserSession.CurrentUserRole <> "Admin" Then Exit Sub

        If dgvQuests.SelectedRows.Count = 0 Then
            MessageBox.Show("Please highlight a full job listing row from the table first to delete it.", "System Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to permanently erase this job listing entry record from the SQL database?",
                                                      "Confirm Core Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If confirm = DialogResult.Yes Then
            Dim selectedQuestID As Integer = Convert.ToInt32(dgvQuests.SelectedRows(0).Cells("QuestID").Value)

            Using conn As New SqlConnection(ConnectionString)
                Dim query As String = "DELETE FROM tbl_Quests WHERE QuestID = @QuestID"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@QuestID", selectedQuestID)

                    Try
                        conn.Open()
                        cmd.ExecuteNonQuery()
                        MessageBox.Show("Selected job record successfully deleted from the database schema.", "System Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadActiveQuests() ' Sync interface grid viewport immediately
                    Catch ex As Exception
                        MessageBox.Show("Error processing transactional deletion statement: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        End If
    End Sub

    ' READ Operation: Pulls dataset collections straight from tbl_Quests
    Private Sub LoadActiveQuests()
        Dim conn As New SqlConnection(ConnectionString)

        Dim query As String = "SELECT " &
                             "QuestID, " &
                             "QuestTitle AS JobTitle, " &
                             "JobType, " &
                             "JobDescription, " &
                             "Gantimpala AS Salary, " &
                             "EmployerContact, " &
                             "QuestStatus AS JobStatus, " &
                             "EmployeeID " &
                             "FROM tbl_Quests WHERE QuestStatus = 'Available'"

        Dim da As New SqlDataAdapter(query, conn)
        Dim dt As New DataTable()

        Try
            da.Fill(dt)
            dgvQuests.DataSource = dt

            If dgvQuests.Columns.Contains("QuestID") Then dgvQuests.Columns("QuestID").Visible = False
            If dgvQuests.Columns.Contains("EmployeeID") Then dgvQuests.Columns("EmployeeID").Visible = False

            If dt.Rows.Count = 0 Then
                MessageBox.Show("The board is currently empty. No active job postings available at the moment.", "Job Board System", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Error reading system data: " & ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            da.Dispose()
            conn.Dispose()
        End Try
    End Sub

    Private Sub btnAcceptQuest_Click(sender As Object, e As EventArgs) Handles btnAcceptQuest.Click
        If dgvQuests.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an active job from the data grid board first.", "System Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedQuestID As Integer = Convert.ToInt32(dgvQuests.SelectedRows(0).Cells("QuestID").Value)
        Dim titleData As String = dgvQuests.SelectedRows(0).Cells("JobTitle").Value.ToString()

        Dim assignForm As New frmAssignJob()
        assignForm.TargetQuestID = selectedQuestID
        assignForm.TargetQuestTitle = titleData

        assignForm.ShowDialog()
        LoadActiveQuests()
    End Sub

    Private Sub btnOpenReport_Click(sender As Object, e As EventArgs) Handles btnOpenReport.Click
        Dim reportWindow As New frmReports()
        reportWindow.ShowDialog()
    End Sub

    Private Sub btnOpenRegisterForm_Click(sender As Object, e As EventArgs) Handles btnOpenRegisterForm.Click
        Dim regForm As New frmRegisterEmployee()
        regForm.ShowDialog()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub

    Private Sub pnlBottomActions_Paint(sender As Object, e As PaintEventArgs) Handles pnlBottomActions.Paint
    End Sub

    ' Automatically shuts down background threads when this dashboard closes to prevent file-locks
    Private Sub frmMainBoard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
End Class