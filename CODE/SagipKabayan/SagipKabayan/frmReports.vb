Imports System.Data.SqlClient
Imports Microsoft.Reporting.WinForms

Public Class frmReports

    ' Corrected: Enclosed connection string value in double quotes
    Private ConnectionString As String = "Data Source=DESKTOP-QD7KISF\SQLEXPRESS;Initial Catalog=DB_SagipKabayan;Integrated Security=True"

    Private Sub frmReports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadReportData()
    End Sub

    Private Sub LoadReportData()
        Dim conn As New SqlConnection(ConnectionString)

        ' Formatted: Clean multiline SQL string with proper string concatenations
        Dim query As String = "SELECT " &
                              "q.QuestTitle, " &
                              "q.JobType, " &
                              "q.JobDescription, " &
                              "q.Gantimpala, " &
                              "q.EmployerContact, " &
                              "q.QuestStatus, " &
                              "ISNULL(e.ContactNumber, 'No Contact') AS EmployeeNo, " &
                              "e.SectorType AS SectorClassification, " &
                              "e.VerificationDocNo AS VerificationIDNo, " &
                              "ISNULL(e.FullName, 'Unassigned') AS WorkerName " &
                              "FROM tbl_Quests q " &
                              "LEFT JOIN tbl_Employees e ON q.EmployeeID = e.EmployeeID"

        Dim da As New SqlDataAdapter(query, conn)
        Dim dt As New DataTable()

        Try
            conn.Open()
            da.Fill(dt)

            ReportViewer1.LocalReport.DataSources.Clear()
            Dim rds As New ReportDataSource("dsQuests", dt)
            ReportViewer1.LocalReport.DataSources.Add(rds)
            ReportViewer1.RefreshReport()

        Catch ex As Exception
            MessageBox.Show("Error compiling report data logs: " & ex.Message, "Data Pipeline Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            da.Dispose()
            conn.Dispose()
        End Try
    End Sub

End Class
