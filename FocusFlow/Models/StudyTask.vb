Public Class StudyTask

    Public Property Title As String

    Public Property IsCompleted As Boolean

    Public Sub New(title As String)
        Me.Title = title
        Me.IsCompleted = False
    End Sub

End Class
