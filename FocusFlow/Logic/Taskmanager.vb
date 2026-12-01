Public Class TaskManager

    Private ReadOnly _tasks As New List(Of StudyTask)

    ' Add a new task
    Public Function AddTask(title As String) As Boolean

        If String.IsNullOrWhiteSpace(title) Then
            Return False
        End If

        Dim newTask As New StudyTask(title.Trim())
        _tasks.Add(newTask)

        Return True

    End Function

    ' Mark a task as completed
    Public Sub CompleteTask(index As Integer)

        If index >= 0 AndAlso index < _tasks.Count Then
            _tasks(index).IsCompleted = True
        End If

    End Sub

    ' Delete a task
    Public Sub DeleteTask(index As Integer)

        If index >= 0 AndAlso index < _tasks.Count Then
            _tasks.RemoveAt(index)
        End If

    End Sub

    ' Retrieve all tasks
    Public Function GetTasks() As List(Of StudyTask)

        Return _tasks

    End Function

End Class
