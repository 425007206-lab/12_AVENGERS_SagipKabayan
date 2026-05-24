Imports System.Data
Imports System.Data.SqlClient

Public Class JobManager
    ' Centralized Connection String
    Private Shadows ReadOnly ConnectionString As String = "Server=DESKTOP-QD7KISF\SQLEXPRESS;Database=DB_SagipKabayan;Trusted_Connection=True;"

    ''' <summary>
    ''' Handles business logic rules and secure parameterization for registering employees.
    ''' </summary>
    Public Function RegisterEmployee(fullName As String, sector As String, docNo As String, skills As String, contact As String) As Boolean
        Try
            Using conn As New SqlConnection(ConnectionString)
                ' ====================================================================
                ' ACADEMIC INTEGRITY DISCLOSURE & CITATION:
                ' This query structure and parameter assignment mapping for the 
                ' 'IsActive' field was refactored with code optimization assistance 
                ' from an AI collaborator (Gemini LLM) on May 22, 2026. 
                ' All core business logic, exception handling structures, and 
                ' ADO.NET connection pipelines remain the original work of Group 12.
                ' ====================================================================
                Dim query As String = "INSERT INTO tbl_Employees (FullName, SectorType, VerificationDocNo, SkillsSummary, ContactNumber, IsActive) " &
                                      "VALUES (@Name, @Sector, @DocNo, @Skills, @Contact, @IsActive)"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Name", fullName)
                    cmd.Parameters.AddWithValue("@Sector", sector)
                    cmd.Parameters.AddWithValue("@Skills", skills)
                    cmd.Parameters.AddWithValue("@Contact", If(String.IsNullOrWhiteSpace(contact), DBNull.Value, contact))
                    cmd.Parameters.AddWithValue("@DocNo", If(String.IsNullOrWhiteSpace(docNo), DBNull.Value, docNo))
                    ' FIXED: Pushing a value of 1 (True) for all new registrations
                    cmd.Parameters.AddWithValue("@IsActive", 1)

                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    Return rows > 0
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Database Connection Fault: " & ex.Message)
        Catch ex As Exception
            Throw New Exception("Application Engine Fault: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Validates login credentials against tbl_Users and records the matching session parameters if valid.
    ''' </summary>
    Public Function AuthenticateUser(username As String, password As String) As Boolean
        Dim isValid As Boolean = False

        Try
            Using conn As New SqlConnection(ConnectionString)
                Dim query As String = "SELECT UserRole FROM tbl_Users WHERE Username = @User AND Password = @Pass;"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@User", username)
                    cmd.Parameters.AddWithValue("@Pass", password)

                    conn.Open()
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            UserSession.CurrentUsername = username
                            UserSession.CurrentUserRole = reader("UserRole").ToString()
                            isValid = True
                        End If
                    End Using
                End Using
            End Using
        Catch ex As SqlException
            Throw New Exception("Server Authentication Pipeline Fault: " & ex.Message)
        Catch ex As Exception
            Throw New Exception("Core Application Engine Fault: " & ex.Message)
        End Try

        Return isValid
    End Function

    ''' <summary>
    ''' Queries the database and compiles a structured datatable ready for Report Viewer rendering pipelines.
    ''' </summary>
    Public Function GetWorkboardReportData() As DataTable
        Dim dt As New DataTable("dtJobReport")

        dt.Columns.Add("JobTitle", GetType(String))
        dt.Columns.Add("JobType", GetType(String))
        dt.Columns.Add("JobDescription", GetType(String))
        dt.Columns.Add("Salary", GetType(String))
        dt.Columns.Add("EmployerContact", GetType(String))
        dt.Columns.Add("JobStatus", GetType(String))

        Try
            Using conn As New SqlConnection(ConnectionString)
                Dim query As String = "SELECT QuestTitle, JobType, JobDescription, " &
                                      "CAST(Gantimpala AS VARCHAR) as Salary, " &
                                      "EmployerContact, QuestStatus FROM tbl_Quests;"

                Using cmd As New SqlCommand(query, conn)
                    conn.Open()
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            dt.Rows.Add(
                                reader("QuestTitle").ToString(),
                                reader("JobType").ToString(),
                                reader("JobDescription").ToString(),
                                reader("Salary").ToString(),
                                reader("EmployerContact").ToString(),
                                reader("QuestStatus").ToString()
                            )
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Report compiling connection fault: " & ex.Message)
        End Try

        Return dt
    End Function
End Class