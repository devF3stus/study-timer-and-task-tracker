Imports System
Imports System.Diagnostics

''' <summary>
''' Manages an in-memory Pomodoro countdown. Construct and use on the Windows Forms UI thread.
''' Subscribe to events for display updates; this class does not reference Mainform.
''' </summary>
Public Class TimerManager
    Implements IDisposable

    Private ReadOnly _timer As System.Windows.Forms.Timer
    Private ReadOnly _clock As New Stopwatch()
    Private _studyDuration As TimeSpan = TimeSpan.FromMinutes(25)
    Private _breakDuration As TimeSpan = TimeSpan.FromMinutes(5)
    Private _remaining As TimeSpan = TimeSpan.FromMinutes(25)
    Private _state As SessionState = SessionState.Idle
    Private _pausedFrom As SessionState = SessionState.Idle
    Private _completedSessions As Integer = 0
    Private _disposed As Boolean = False

    ' Event handlers can read the current public properties to update the UI.
    Public Event TimeUpdated As EventHandler
    Public Event StateChanged As EventHandler
    ' Raised once after a study ends and the break has started; not raised after a break.
    Public Event SessionCompleted As EventHandler

    Public Sub New()
        _timer = New System.Windows.Forms.Timer()
        _timer.Interval = 250
        AddHandler _timer.Tick, AddressOf OnTimerTick
    End Sub

    Public ReadOnly Property RemainingTime As TimeSpan
        Get
            Return _remaining
        End Get
    End Property

    Public ReadOnly Property CurrentState As SessionState
        Get
            Return _state
        End Get
    End Property

    Public ReadOnly Property CompletedSessions As Integer
        Get
            Return _completedSessions
        End Get
    End Property

    ' Durations can be changed only while idle. Zero and negative minutes are invalid.
    Public Function SetStudyDuration(minutes As Integer) As Boolean
        If _disposed OrElse _state <> SessionState.Idle OrElse minutes <= 0 Then
            Return False
        End If
        _studyDuration = TimeSpan.FromMinutes(minutes)
        _remaining = _studyDuration
        RaiseEvent TimeUpdated(Me, EventArgs.Empty)
        Return True
    End Function

    Public Function SetBreakDuration(minutes As Integer) As Boolean
        If _disposed OrElse _state <> SessionState.Idle OrElse minutes <= 0 Then
            Return False
        End If
        _breakDuration = TimeSpan.FromMinutes(minutes)
        Return True
    End Function

    Public Function StartStudy() As Boolean
        If _disposed OrElse _state <> SessionState.Idle Then
            Return False
        End If
        _remaining = _studyDuration
        _pausedFrom = SessionState.Idle
        _state = SessionState.Studying
        _clock.Restart()
        _timer.Start()
        RaiseEvent StateChanged(Me, EventArgs.Empty)
        RaiseEvent TimeUpdated(Me, EventArgs.Empty)
        Return True
    End Function

    Public Function PauseTimer() As Boolean
        If _disposed OrElse (_state <> SessionState.Studying AndAlso _state <> SessionState.OnBreak) Then
            Return False
        End If

        Dim stateBeforeUpdate As SessionState = _state
        UpdateCountdown()
        ' If time expired during the pause request, its normal transition already happened.
        If _state <> stateBeforeUpdate Then
            Return False
        End If

        _timer.Stop()
        _clock.Reset()
        _pausedFrom = _state
        _state = SessionState.Paused
        RaiseEvent StateChanged(Me, EventArgs.Empty)
        Return True
    End Function

    Public Function ResumeTimer() As Boolean
        If _disposed OrElse _state <> SessionState.Paused Then
            Return False
        End If
        _state = _pausedFrom
        _pausedFrom = SessionState.Idle
        _clock.Restart()
        _timer.Start()
        RaiseEvent StateChanged(Me, EventArgs.Empty)
        Return True
    End Function

    Public Function ResetTimer() As Boolean
        If _disposed Then
            Return False
        End If
        Dim stateChanged As Boolean = (_state <> SessionState.Idle)
        _timer.Stop()
        _clock.Reset()
        _pausedFrom = SessionState.Idle
        _state = SessionState.Idle
        _remaining = _studyDuration
        ' CompletedSessions is intentionally retained during a reset.
        If stateChanged Then
            RaiseEvent StateChanged(Me, EventArgs.Empty)
        End If
        RaiseEvent TimeUpdated(Me, EventArgs.Empty)
        Return True
    End Function

    Private Sub OnTimerTick(sender As Object, e As EventArgs)
        UpdateCountdown()
    End Sub

    Private Sub UpdateCountdown()
        If _state <> SessionState.Studying AndAlso _state <> SessionState.OnBreak Then
            Return
        End If

        Dim elapsed As TimeSpan = _clock.Elapsed
        _clock.Restart()
        If elapsed < _remaining Then
            _remaining = _remaining.Subtract(elapsed)
            RaiseEvent TimeUpdated(Me, EventArgs.Empty)
            Return
        End If

        _timer.Stop()
        _clock.Reset()
        If _state = SessionState.Studying Then
            _completedSessions += 1
            _state = SessionState.OnBreak
            _remaining = _breakDuration
            _clock.Restart()
            _timer.Start()
            RaiseEvent StateChanged(Me, EventArgs.Empty)
            RaiseEvent TimeUpdated(Me, EventArgs.Empty)
            RaiseEvent SessionCompleted(Me, EventArgs.Empty)
        Else
            _state = SessionState.Idle
            _remaining = _studyDuration
            RaiseEvent StateChanged(Me, EventArgs.Empty)
            RaiseEvent TimeUpdated(Me, EventArgs.Empty)
        End If
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _disposed Then Return
        _disposed = True
        _timer.Stop()
        RemoveHandler _timer.Tick, AddressOf OnTimerTick
        _timer.Dispose()
        _clock.Stop()
    End Sub
End Class
