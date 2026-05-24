Imports System.Data.SqlClient

Public Class frmPostQuest

    ' FR1/FR2 STATE ENGINE: Tracks if the form is working on a New Post or an Existing Update
    Private IsEditMode As Boolean = False
    Private TargetQuestID As Integer = 0

    ' FIXED: Points directly to your machine's active SQL Server instance
    Private ReadOnly ConnectionString As String = "Data Source=DESKTOP-QD7KISF\SQLEXPRESS;Initial Catalog=DB_SagipKabayan;Integrated Security=True"

    ' FR1 COMPLIANCE: Public initialization routine to change this form into "Edit Mode"
    Public Sub SetupEditMode(id As Integer, title As String, jobType As String, desc As String, salary As Decimal, contact As String)
        IsEditMode = True
        TargetQuestID = id

        ' Fill the form input fields with the existing database records
        txtTitle.Text = title
        cmbJobType.Text = jobType
        txtDesc.Text = desc
        txtGantimpala.Text = salary.ToString()
        txtContact.Text = contact

        ' Dynamic UI adjustments to reflect the modification state
        Me.Text = "Modify Existing Job Posting - ID: " & id.ToString()
        ' Try-Catch wrapped UI updates in case your design layer lacks an "lblFormHeader" component
        Try
            Dim controls() As Control = Me.Controls.Find("lblFormHeader", True)
            If controls.Length > 0 Then controls(0).Text = "EDIT JOB ENTRY DETAILS"
        Catch
            ' Fallback gracefully if structural label name differs in design viewport
        End Try

        btnSubmit.Text = "Update Posting"
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        ' 1. INPUT VALIDATION: Checks if the user left critical fields empty
        If String.IsNullOrWhiteSpace(txtTitle.Text) OrElse
           String.IsNullOrWhiteSpace(txtGantimpala.Text) OrElse
           String.IsNullOrWhiteSpace(txtContact.Text) Then

            MessageBox.Show("Please fill out all required fields before posting a quest.", "SagipKabayan System", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' NUMERIC CONSTRAINTS: Ensures numbers are typed instead of random text letters
        If Not IsNumeric(txtGantimpala.Text) Then
            MessageBox.Show("The reward value must be a valid numeric amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not IsNumeric(txtContact.Text) Then
            MessageBox.Show("The contact number must contain numbers only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. ADO.NET PERSISTENCE LAYER: Securely structures data to prevent SQL Injection
        Dim conn As New SqlConnection(ConnectionString)
        Dim query As String = ""

        ' COMPLIANCE CHECK: Switch structural query framework depending on Edit vs Insert state
        If IsEditMode Then
            query = "UPDATE tbl_Quests SET QuestTitle = @Title, JobDescription = @Desc, Gantimpala = @Gantimpala, EmployerContact = @Contact, JobType = @JobType WHERE QuestID = @QuestID"
        Else
            query = "INSERT INTO tbl_Quests (QuestTitle, JobDescription, Gantimpala, EmployerContact, QuestStatus, JobType) " &
                     "VALUES (@Title, @Desc, @Gantimpala, @Contact, 'Available', @JobType)"
        End If

        Dim cmd As New SqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim())
        cmd.Parameters.AddWithValue("@Desc", txtDesc.Text.Trim())
        cmd.Parameters.AddWithValue("@Gantimpala", Convert.ToDecimal(txtGantimpala.Text))
        cmd.Parameters.AddWithValue("@Contact", txtContact.Text.Trim())

        ' Safely extracts the chosen text item out of your cmbJobType ComboBox dropdown
        If cmbJobType.SelectedItem IsNot Nothing Then
            cmd.Parameters.AddWithValue("@JobType", cmbJobType.SelectedItem.ToString())
        Else
            cmd.Parameters.AddWithValue("@JobType", cmbJobType.Text.Trim())
        End If

        ' Add the key parameter if executing an update block statement
        If IsEditMode Then
            cmd.Parameters.AddWithValue("@QuestID", TargetQuestID)
        End If

        ' 3. ROBUSTNESS EXCEPTION HANDLING: Prevents the program from breaking if database disconnects
        Try
            conn.Open()
            cmd.ExecuteNonQuery()

            ' Provide role-specific success feedback
            Dim announcement As String = If(IsEditMode, "The job posting changes have been successfully updated!", "The new quest has been successfully published to the Guild Board!")
            MessageBox.Show(announcement, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close() ' Closes this window automatically and drops back to the Main Board

        Catch ex As SqlException
            MessageBox.Show("A database connection error occurred: " & ex.Message, "System Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Safely closes database streaming channels regardless of execution success
            If conn.State = ConnectionState.Open Then conn.Close()
            cmd.Dispose()
            conn.Dispose()
        End Try
    End Sub

    Private Sub frmPostQuest_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Selects "Temporary" automatically on startup if not loading an active edit block!
        If Not IsEditMode AndAlso cmbJobType.Items.Count > 0 Then
            cmbJobType.SelectedIndex = 0
        End If
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint
    End Sub

End Class