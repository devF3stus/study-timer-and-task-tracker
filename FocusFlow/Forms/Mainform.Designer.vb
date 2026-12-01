<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Mainform
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        TableLayoutPanel1 = New TableLayoutPanel()
        pnlHeader = New Panel()
        lblAppSubtitle = New Label()
        lblAppTitle = New Label()
        PnlDashboardHost = New Panel()
        lblDashboardPlaceholder = New Label()
        tlpworkarea = New TableLayoutPanel()
        PnlTimercontrols = New Panel()
        btnResetTimer = New Button()
        btnResumeTimer = New Button()
        btnPauseTimer = New Button()
        btnStartStudy = New Button()
        lbtimerdisplay = New Label()
        lblTimerDisplay = New Label()
        lblBreakDuration = New Label()
        lblStudyDuration = New Label()
        nudBreakDuration = New NumericUpDown()
        nudStudyDuration = New NumericUpDown()
        lblTimerSectionTitle = New Label()
        PnlTaskControls = New Panel()
        Label1 = New Label()
        btnDeleteTask = New Button()
        btnCompleteTask = New Button()
        btnAddTask = New Button()
        lstTasks = New ListBox()
        lblTaskInput = New Label()
        txtTaskTitle = New TextBox()
        lblTaskSectionTitle = New Label()
        TableLayoutPanel1.SuspendLayout()
        pnlHeader.SuspendLayout()
        PnlDashboardHost.SuspendLayout()
        tlpworkarea.SuspendLayout()
        PnlTimercontrols.SuspendLayout()
        CType(nudBreakDuration, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudStudyDuration, ComponentModel.ISupportInitialize).BeginInit()
        PnlTaskControls.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(pnlHeader, 0, 0)
        TableLayoutPanel1.Controls.Add(PnlDashboardHost, 0, 1)
        TableLayoutPanel1.Controls.Add(tlpworkarea, 0, 2)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 58F))
        TableLayoutPanel1.Size = New Size(1078, 694)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' pnlHeader
        ' 
        pnlHeader.Controls.Add(lblAppSubtitle)
        pnlHeader.Controls.Add(lblAppTitle)
        pnlHeader.Dock = DockStyle.Fill
        pnlHeader.Location = New Point(3, 3)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1072, 77)
        pnlHeader.TabIndex = 0
        ' 
        ' lblAppSubtitle
        ' 
        lblAppSubtitle.AutoSize = True
        lblAppSubtitle.Location = New Point(803, 52)
        lblAppSubtitle.Name = "lblAppSubtitle"
        lblAppSubtitle.Size = New Size(260, 25)
        lblAppSubtitle.TabIndex = 1
        lblAppSubtitle.Text = "Smart Study Timer & Task Tracker"
        ' 
        ' lblAppTitle
        ' 
        lblAppTitle.AutoSize = True
        lblAppTitle.Font = New Font("Segoe UI", 22F)
        lblAppTitle.Location = New Point(403, 6)
        lblAppTitle.Name = "lblAppTitle"
        lblAppTitle.Size = New Size(226, 60)
        lblAppTitle.TabIndex = 0
        lblAppTitle.Text = "FocusFlow"
        ' 
        ' PnlDashboardHost
        ' 
        PnlDashboardHost.BorderStyle = BorderStyle.FixedSingle
        PnlDashboardHost.Controls.Add(lblDashboardPlaceholder)
        PnlDashboardHost.Dock = DockStyle.Fill
        PnlDashboardHost.Location = New Point(3, 86)
        PnlDashboardHost.Name = "PnlDashboardHost"
        PnlDashboardHost.Size = New Size(1072, 202)
        PnlDashboardHost.TabIndex = 1
        ' 
        ' lblDashboardPlaceholder
        ' 
        lblDashboardPlaceholder.Anchor = AnchorStyles.None
        lblDashboardPlaceholder.AutoSize = True
        lblDashboardPlaceholder.Location = New Point(32, 19)
        lblDashboardPlaceholder.Name = "lblDashboardPlaceholder"
        lblDashboardPlaceholder.Size = New Size(229, 25)
        lblDashboardPlaceholder.TabIndex = 0
        lblDashboardPlaceholder.Text = "Dashboard will appear here"
        ' 
        ' tlpworkarea
        ' 
        tlpworkarea.ColumnCount = 2
        tlpworkarea.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpworkarea.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpworkarea.Controls.Add(PnlTimercontrols, 0, 0)
        tlpworkarea.Controls.Add(PnlTaskControls, 1, 0)
        tlpworkarea.Dock = DockStyle.Fill
        tlpworkarea.Location = New Point(3, 294)
        tlpworkarea.Name = "tlpworkarea"
        tlpworkarea.RowCount = 1
        tlpworkarea.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpworkarea.Size = New Size(1072, 397)
        tlpworkarea.TabIndex = 2
        ' 
        ' PnlTimercontrols
        ' 
        PnlTimercontrols.Controls.Add(btnResetTimer)
        PnlTimercontrols.Controls.Add(btnResumeTimer)
        PnlTimercontrols.Controls.Add(btnPauseTimer)
        PnlTimercontrols.Controls.Add(btnStartStudy)
        PnlTimercontrols.Controls.Add(lbtimerdisplay)
        PnlTimercontrols.Controls.Add(lblTimerDisplay)
        PnlTimercontrols.Controls.Add(lblBreakDuration)
        PnlTimercontrols.Controls.Add(lblStudyDuration)
        PnlTimercontrols.Controls.Add(nudBreakDuration)
        PnlTimercontrols.Controls.Add(nudStudyDuration)
        PnlTimercontrols.Controls.Add(lblTimerSectionTitle)
        PnlTimercontrols.Dock = DockStyle.Fill
        PnlTimercontrols.Location = New Point(3, 3)
        PnlTimercontrols.Name = "PnlTimercontrols"
        PnlTimercontrols.Size = New Size(530, 391)
        PnlTimercontrols.TabIndex = 0
        ' 
        ' btnResetTimer
        ' 
        btnResetTimer.Location = New Point(415, 289)
        btnResetTimer.Name = "btnResetTimer"
        btnResetTimer.Size = New Size(112, 34)
        btnResetTimer.TabIndex = 10
        btnResetTimer.Text = "Reset"
        btnResetTimer.UseVisualStyleBackColor = True
        ' 
        ' btnResumeTimer
        ' 
        btnResumeTimer.Location = New Point(278, 289)
        btnResumeTimer.Name = "btnResumeTimer"
        btnResumeTimer.Size = New Size(112, 34)
        btnResumeTimer.TabIndex = 9
        btnResumeTimer.Text = "Resume"
        btnResumeTimer.UseVisualStyleBackColor = True
        ' 
        ' btnPauseTimer
        ' 
        btnPauseTimer.Location = New Point(138, 289)
        btnPauseTimer.Name = "btnPauseTimer"
        btnPauseTimer.Size = New Size(112, 34)
        btnPauseTimer.TabIndex = 8
        btnPauseTimer.Text = "Pause"
        btnPauseTimer.UseVisualStyleBackColor = True
        ' 
        ' btnStartStudy
        ' 
        btnStartStudy.Location = New Point(3, 289)
        btnStartStudy.Name = "btnStartStudy"
        btnStartStudy.Size = New Size(112, 34)
        btnStartStudy.TabIndex = 7
        btnStartStudy.Text = "Start"
        btnStartStudy.UseVisualStyleBackColor = True
        ' 
        ' lbtimerdisplay
        ' 
        lbtimerdisplay.AutoSize = True
        lbtimerdisplay.Location = New Point(174, 136)
        lbtimerdisplay.Name = "lbtimerdisplay"
        lbtimerdisplay.Size = New Size(119, 25)
        lbtimerdisplay.TabIndex = 6
        lbtimerdisplay.Text = "Timer Display"
        ' 
        ' lblTimerDisplay
        ' 
        lblTimerDisplay.AutoSize = True
        lblTimerDisplay.Font = New Font("Segoe UI", 32F)
        lblTimerDisplay.Location = New Point(138, 161)
        lblTimerDisplay.Name = "lblTimerDisplay"
        lblTimerDisplay.Size = New Size(191, 86)
        lblTimerDisplay.TabIndex = 5
        lblTimerDisplay.Text = "25:00"
        ' 
        ' lblBreakDuration
        ' 
        lblBreakDuration.AutoSize = True
        lblBreakDuration.Location = New Point(299, 34)
        lblBreakDuration.Name = "lblBreakDuration"
        lblBreakDuration.Size = New Size(207, 25)
        lblBreakDuration.TabIndex = 4
        lblBreakDuration.Text = "Break Duration (minutes)"
        ' 
        ' lblStudyDuration
        ' 
        lblStudyDuration.AutoSize = True
        lblStudyDuration.Location = New Point(15, 34)
        lblStudyDuration.Name = "lblStudyDuration"
        lblStudyDuration.Size = New Size(209, 25)
        lblStudyDuration.TabIndex = 3
        lblStudyDuration.Text = "Study Duration (minutes)"
        ' 
        ' nudBreakDuration
        ' 
        nudBreakDuration.Location = New Point(326, 62)
        nudBreakDuration.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        nudBreakDuration.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudBreakDuration.Name = "nudBreakDuration"
        nudBreakDuration.Size = New Size(180, 31)
        nudBreakDuration.TabIndex = 2
        nudBreakDuration.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' nudStudyDuration
        ' 
        nudStudyDuration.Location = New Point(28, 62)
        nudStudyDuration.Maximum = New Decimal(New Integer() {180, 0, 0, 0})
        nudStudyDuration.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudStudyDuration.Name = "nudStudyDuration"
        nudStudyDuration.Size = New Size(180, 31)
        nudStudyDuration.TabIndex = 1
        nudStudyDuration.Value = New Decimal(New Integer() {25, 0, 0, 0})
        ' 
        ' lblTimerSectionTitle
        ' 
        lblTimerSectionTitle.AutoSize = True
        lblTimerSectionTitle.Font = New Font("Segoe UI", 14F)
        lblTimerSectionTitle.Location = New Point(0, -6)
        lblTimerSectionTitle.Name = "lblTimerSectionTitle"
        lblTimerSectionTitle.Size = New Size(159, 38)
        lblTimerSectionTitle.TabIndex = 0
        lblTimerSectionTitle.Text = "Study timer"
        ' 
        ' PnlTaskControls
        ' 
        PnlTaskControls.Controls.Add(Label1)
        PnlTaskControls.Controls.Add(btnDeleteTask)
        PnlTaskControls.Controls.Add(btnCompleteTask)
        PnlTaskControls.Controls.Add(btnAddTask)
        PnlTaskControls.Controls.Add(lstTasks)
        PnlTaskControls.Controls.Add(lblTaskInput)
        PnlTaskControls.Controls.Add(txtTaskTitle)
        PnlTaskControls.Controls.Add(lblTaskSectionTitle)
        PnlTaskControls.Dock = DockStyle.Fill
        PnlTaskControls.Location = New Point(539, 3)
        PnlTaskControls.Name = "PnlTaskControls"
        PnlTaskControls.Size = New Size(530, 391)
        PnlTaskControls.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14F)
        Label1.Location = New Point(9, 100)
        Label1.Name = "Label1"
        Label1.Size = New Size(118, 38)
        Label1.TabIndex = 7
        Label1.Text = "Task List"
        ' 
        ' btnDeleteTask
        ' 
        btnDeleteTask.Location = New Point(384, 338)
        btnDeleteTask.Name = "btnDeleteTask"
        btnDeleteTask.Size = New Size(112, 34)
        btnDeleteTask.TabIndex = 6
        btnDeleteTask.Text = "Delete Task"
        btnDeleteTask.UseVisualStyleBackColor = True
        ' 
        ' btnCompleteTask
        ' 
        btnCompleteTask.Location = New Point(180, 338)
        btnCompleteTask.Name = "btnCompleteTask"
        btnCompleteTask.Size = New Size(153, 34)
        btnCompleteTask.TabIndex = 5
        btnCompleteTask.Text = "Complete Task"
        btnCompleteTask.UseVisualStyleBackColor = True
        ' 
        ' btnAddTask
        ' 
        btnAddTask.Location = New Point(26, 335)
        btnAddTask.Name = "btnAddTask"
        btnAddTask.Size = New Size(112, 34)
        btnAddTask.TabIndex = 4
        btnAddTask.Text = "Add Task"
        btnAddTask.UseVisualStyleBackColor = True
        ' 
        ' lstTasks
        ' 
        lstTasks.FormattingEnabled = True
        lstTasks.HorizontalScrollbar = True
        lstTasks.Location = New Point(7, 136)
        lstTasks.Name = "lstTasks"
        lstTasks.Size = New Size(523, 179)
        lstTasks.TabIndex = 3
        ' 
        ' lblTaskInput
        ' 
        lblTaskInput.AutoSize = True
        lblTaskInput.Location = New Point(9, 38)
        lblTaskInput.Name = "lblTaskInput"
        lblTaskInput.Size = New Size(144, 25)
        lblTaskInput.TabIndex = 2
        lblTaskInput.Text = "Enter a new task:"
        ' 
        ' txtTaskTitle
        ' 
        txtTaskTitle.Location = New Point(9, 66)
        txtTaskTitle.MaxLength = 200
        txtTaskTitle.Name = "txtTaskTitle"
        txtTaskTitle.Size = New Size(518, 31)
        txtTaskTitle.TabIndex = 1
        ' 
        ' lblTaskSectionTitle
        ' 
        lblTaskSectionTitle.AutoSize = True
        lblTaskSectionTitle.Font = New Font("Segoe UI", 14F)
        lblTaskSectionTitle.Location = New Point(0, 0)
        lblTaskSectionTitle.Name = "lblTaskSectionTitle"
        lblTaskSectionTitle.Size = New Size(187, 38)
        lblTaskSectionTitle.TabIndex = 0
        lblTaskSectionTitle.Text = "Task Manager"
        ' 
        ' Mainform
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1078, 694)
        Controls.Add(TableLayoutPanel1)
        MinimumSize = New Size(900, 650)
        Name = "Mainform"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FocusFlow- Study timer and task tracker"
        TableLayoutPanel1.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        PnlDashboardHost.ResumeLayout(False)
        PnlDashboardHost.PerformLayout()
        tlpworkarea.ResumeLayout(False)
        PnlTimercontrols.ResumeLayout(False)
        PnlTimercontrols.PerformLayout()
        CType(nudBreakDuration, ComponentModel.ISupportInitialize).EndInit()
        CType(nudStudyDuration, ComponentModel.ISupportInitialize).EndInit()
        PnlTaskControls.ResumeLayout(False)
        PnlTaskControls.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents PnlDashboardHost As Panel
    Friend WithEvents tlpworkarea As TableLayoutPanel
    Friend WithEvents PnlTimercontrols As Panel
    Friend WithEvents PnlTaskControls As Panel
    Friend WithEvents lblAppTitle As Label
    Friend WithEvents lblAppSubtitle As Label
    Friend WithEvents lblTimerSectionTitle As Label
    Friend WithEvents lblTaskSectionTitle As Label
    Friend WithEvents nudStudyDuration As NumericUpDown
    Friend WithEvents nudBreakDuration As NumericUpDown
    Friend WithEvents lblStudyDuration As Label
    Friend WithEvents lblBreakDuration As Label
    Friend WithEvents lblTimerDisplay As Label
    Friend WithEvents lbtimerdisplay As Label
    Friend WithEvents btnResumeTimer As Button
    Friend WithEvents btnPauseTimer As Button
    Friend WithEvents btnStartStudy As Button
    Friend WithEvents btnResetTimer As Button
    Friend WithEvents txtTaskTitle As TextBox
    Friend WithEvents lblTaskInput As Label
    Friend WithEvents lstTasks As ListBox
    Friend WithEvents btnAddTask As Button
    Friend WithEvents btnDeleteTask As Button
    Friend WithEvents btnCompleteTask As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblDashboardPlaceholder As Label

End Class
