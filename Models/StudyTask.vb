
Public Class StudyTask

    Public Property Title As String

    Public Property IsCompleted As Boolean

    Public Sub New(taskTitle As String)
        Title = taskTitle
        IsCompleted = False
    End Sub

End Class
