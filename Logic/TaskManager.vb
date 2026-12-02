
Public Class TaskManager

    Private ReadOnly _tasks As New List(Of StudyTask)

    Public Event TasksChanged As EventHandler

    Public ReadOnly Property TotalTaskCount As Integer
        Get
            Return _tasks.Count
        End Get
    End Property

    Public ReadOnly Property CompletedTaskCount As Integer
        Get
            Return _tasks.Count(Function(task) task.IsCompleted)
        End Get
    End Property

    Public ReadOnly Property PendingTaskCount As Integer
        Get
            Return TotalTaskCount - CompletedTaskCount
        End Get
    End Property

    ' Add a new task to the list.
    Public Function AddTask(title As String) As Boolean

        If String.IsNullOrWhiteSpace(title) Then
            Return False
        End If

        Dim newTask As New StudyTask(title.Trim())
        _tasks.Add(newTask)

        RaiseEvent TasksChanged(Me, EventArgs.Empty)

        Return True

    End Function

    ' Mark a task as completed.
    Public Function CompleteTask(index As Integer) As Boolean

        If index < 0 OrElse index >= _tasks.Count Then
            Return False
        End If

        If _tasks(index).IsCompleted Then
            Return False
        End If

        _tasks(index).IsCompleted = True

        RaiseEvent TasksChanged(Me, EventArgs.Empty)

        Return True

    End Function

    ' Remove a task from the list.
    Public Function DeleteTask(index As Integer) As Boolean

        If index < 0 OrElse index >= _tasks.Count Then
            Return False
        End If

        _tasks.RemoveAt(index)

        RaiseEvent TasksChanged(Me, EventArgs.Empty)

        Return True

    End Function

    ' Return the tasks without exposing the internal collection.
    Public Function GetTasks() As IReadOnlyList(Of StudyTask)

        Return _tasks.AsReadOnly()

    End Function

End Class
