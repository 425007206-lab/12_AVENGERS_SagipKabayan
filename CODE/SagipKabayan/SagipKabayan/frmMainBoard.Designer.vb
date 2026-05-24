<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMainBoard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.btnOpenPostForm = New System.Windows.Forms.Button()
        Me.btnAcceptQuest = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnOpenReport = New System.Windows.Forms.Button()
        Me.btnOpenRegisterForm = New System.Windows.Forms.Button()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.pnlBottomActions = New System.Windows.Forms.Panel()
        Me.pnlMainContainer = New System.Windows.Forms.Panel()
        Me.pnlGridCard = New System.Windows.Forms.Panel()
        Me.dgvQuests = New System.Windows.Forms.DataGridView()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnDeleteQuest = New System.Windows.Forms.Button()
        Me.btnEditQuest = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBottomActions.SuspendLayout()
        Me.pnlMainContainer.SuspendLayout()
        Me.pnlGridCard.SuspendLayout()
        CType(Me.dgvQuests, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnOpenPostForm
        '
        Me.btnOpenPostForm.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnOpenPostForm.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOpenPostForm.FlatAppearance.BorderSize = 0
        Me.btnOpenPostForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOpenPostForm.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpenPostForm.ForeColor = System.Drawing.Color.White
        Me.btnOpenPostForm.Location = New System.Drawing.Point(32, 18)
        Me.btnOpenPostForm.Name = "btnOpenPostForm"
        Me.btnOpenPostForm.Size = New System.Drawing.Size(141, 45)
        Me.btnOpenPostForm.TabIndex = 2
        Me.btnOpenPostForm.Text = "Post a New Job"
        Me.btnOpenPostForm.UseVisualStyleBackColor = False
        '
        'btnAcceptQuest
        '
        Me.btnAcceptQuest.BackColor = System.Drawing.Color.SteelBlue
        Me.btnAcceptQuest.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAcceptQuest.FlatAppearance.BorderSize = 0
        Me.btnAcceptQuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAcceptQuest.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAcceptQuest.ForeColor = System.Drawing.Color.White
        Me.btnAcceptQuest.Location = New System.Drawing.Point(566, 18)
        Me.btnAcceptQuest.Name = "btnAcceptQuest"
        Me.btnAcceptQuest.Size = New System.Drawing.Size(146, 45)
        Me.btnAcceptQuest.TabIndex = 3
        Me.btnAcceptQuest.Text = "Accept Selected Job"
        Me.btnAcceptQuest.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(78, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(566, 30)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "SAGIPKABAYAN: ACTIVE WORK MANAGEMENT BOARD"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnOpenReport
        '
        Me.btnOpenReport.BackColor = System.Drawing.Color.SteelBlue
        Me.btnOpenReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOpenReport.FlatAppearance.BorderSize = 0
        Me.btnOpenReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOpenReport.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpenReport.ForeColor = System.Drawing.Color.White
        Me.btnOpenReport.Location = New System.Drawing.Point(208, 18)
        Me.btnOpenReport.Name = "btnOpenReport"
        Me.btnOpenReport.Size = New System.Drawing.Size(148, 45)
        Me.btnOpenReport.TabIndex = 5
        Me.btnOpenReport.Text = "Monthly Ledger &" & Global.Microsoft.VisualBasic.ChrW(10) & "Activity History"
        Me.btnOpenReport.UseVisualStyleBackColor = False
        '
        'btnOpenRegisterForm
        '
        Me.btnOpenRegisterForm.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnOpenRegisterForm.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOpenRegisterForm.FlatAppearance.BorderSize = 0
        Me.btnOpenRegisterForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOpenRegisterForm.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpenRegisterForm.ForeColor = System.Drawing.Color.White
        Me.btnOpenRegisterForm.Location = New System.Drawing.Point(395, 18)
        Me.btnOpenRegisterForm.Name = "btnOpenRegisterForm"
        Me.btnOpenRegisterForm.Size = New System.Drawing.Size(156, 45)
        Me.btnOpenRegisterForm.TabIndex = 6
        Me.btnOpenRegisterForm.Text = "Register Worker"
        Me.btnOpenRegisterForm.UseVisualStyleBackColor = False
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.Navy
        Me.pnlHeader.Controls.Add(Me.picLogo)
        Me.pnlHeader.Controls.Add(Me.Label1)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(15, 15)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1004, 70)
        Me.pnlHeader.TabIndex = 7
        '
        'picLogo
        '
        Me.picLogo.Image = Global.SagipKabayan.My.Resources.Resources.Screenshot_2026_05_19_180915
        Me.picLogo.Location = New System.Drawing.Point(12, 12)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(60, 50)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabIndex = 8
        Me.picLogo.TabStop = False
        '
        'pnlBottomActions
        '
        Me.pnlBottomActions.BackColor = System.Drawing.Color.LightCyan
        Me.pnlBottomActions.Controls.Add(Me.btnEditQuest)
        Me.pnlBottomActions.Controls.Add(Me.btnDeleteQuest)
        Me.pnlBottomActions.Controls.Add(Me.btnOpenPostForm)
        Me.pnlBottomActions.Controls.Add(Me.btnOpenReport)
        Me.pnlBottomActions.Controls.Add(Me.btnOpenRegisterForm)
        Me.pnlBottomActions.Controls.Add(Me.btnAcceptQuest)
        Me.pnlBottomActions.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottomActions.Location = New System.Drawing.Point(15, 516)
        Me.pnlBottomActions.Name = "pnlBottomActions"
        Me.pnlBottomActions.Size = New System.Drawing.Size(1004, 80)
        Me.pnlBottomActions.TabIndex = 8
        '
        'pnlMainContainer
        '
        Me.pnlMainContainer.Controls.Add(Me.pnlGridCard)
        Me.pnlMainContainer.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlMainContainer.Location = New System.Drawing.Point(15, 85)
        Me.pnlMainContainer.Name = "pnlMainContainer"
        Me.pnlMainContainer.Padding = New System.Windows.Forms.Padding(20)
        Me.pnlMainContainer.Size = New System.Drawing.Size(760, 431)
        Me.pnlMainContainer.TabIndex = 9
        '
        'pnlGridCard
        '
        Me.pnlGridCard.BackColor = System.Drawing.Color.LightCyan
        Me.pnlGridCard.Controls.Add(Me.dgvQuests)
        Me.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlGridCard.Location = New System.Drawing.Point(20, 20)
        Me.pnlGridCard.Name = "pnlGridCard"
        Me.pnlGridCard.Size = New System.Drawing.Size(740, 391)
        Me.pnlGridCard.TabIndex = 2
        '
        'dgvQuests
        '
        Me.dgvQuests.AllowUserToAddRows = False
        Me.dgvQuests.AllowUserToResizeColumns = False
        Me.dgvQuests.AllowUserToResizeRows = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.Lavender
        Me.dgvQuests.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvQuests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvQuests.BackgroundColor = System.Drawing.Color.White
        Me.dgvQuests.BorderStyle = System.Windows.Forms.BorderStyle.None
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.SteelBlue
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.DodgerBlue
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvQuests.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvQuests.ColumnHeadersHeight = 42
        Me.dgvQuests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvQuests.EnableHeadersVisualStyles = False
        Me.dgvQuests.GridColor = System.Drawing.Color.LightGray
        Me.dgvQuests.Location = New System.Drawing.Point(12, 13)
        Me.dgvQuests.MultiSelect = False
        Me.dgvQuests.Name = "dgvQuests"
        Me.dgvQuests.ReadOnly = True
        Me.dgvQuests.RowHeadersVisible = False
        Me.dgvQuests.RowTemplate.Height = 38
        Me.dgvQuests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvQuests.Size = New System.Drawing.Size(714, 365)
        Me.dgvQuests.TabIndex = 1
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.SagipKabayan.My.Resources.Resources.help
        Me.PictureBox1.Location = New System.Drawing.Point(801, 105)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(215, 391)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 10
        Me.PictureBox1.TabStop = False
        '
        'btnDeleteQuest
        '
        Me.btnDeleteQuest.BackColor = System.Drawing.Color.Crimson
        Me.btnDeleteQuest.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteQuest.ForeColor = System.Drawing.Color.White
        Me.btnDeleteQuest.Location = New System.Drawing.Point(739, 18)
        Me.btnDeleteQuest.Name = "btnDeleteQuest"
        Me.btnDeleteQuest.Size = New System.Drawing.Size(108, 45)
        Me.btnDeleteQuest.TabIndex = 7
        Me.btnDeleteQuest.Text = "Delete Job"
        Me.btnDeleteQuest.UseVisualStyleBackColor = False
        '
        'btnEditQuest
        '
        Me.btnEditQuest.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.btnEditQuest.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditQuest.ForeColor = System.Drawing.Color.White
        Me.btnEditQuest.Location = New System.Drawing.Point(872, 18)
        Me.btnEditQuest.Name = "btnEditQuest"
        Me.btnEditQuest.Size = New System.Drawing.Size(108, 45)
        Me.btnEditQuest.TabIndex = 8
        Me.btnEditQuest.Text = "Edit Job"
        Me.btnEditQuest.UseVisualStyleBackColor = False
        '
        'frmMainBoard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Azure
        Me.ClientSize = New System.Drawing.Size(1034, 611)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.pnlMainContainer)
        Me.Controls.Add(Me.pnlBottomActions)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "frmMainBoard"
        Me.Padding = New System.Windows.Forms.Padding(15)
        Me.Text = "SagipKabayan Management Dashboard"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBottomActions.ResumeLayout(False)
        Me.pnlMainContainer.ResumeLayout(False)
        Me.pnlGridCard.ResumeLayout(False)
        CType(Me.dgvQuests, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnOpenPostForm As Button
    Friend WithEvents btnAcceptQuest As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents btnOpenReport As Button
    Friend WithEvents btnOpenRegisterForm As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents pnlBottomActions As Panel
    Friend WithEvents pnlMainContainer As Panel
    Friend WithEvents pnlGridCard As Panel
    Friend WithEvents dgvQuests As DataGridView
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnDeleteQuest As Button
    Friend WithEvents btnEditQuest As Button
End Class
