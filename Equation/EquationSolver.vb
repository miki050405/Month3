Public Class EquationSolver
    ' Приватные поля для коэффициентов
    Private ReadOnly a As Double
    Private ReadOnly b As Double
    Private ReadOnly c As Double

    ' Приватные поля для результатов
    Private _discriminant As Double
    Private _root1 As Double?
    Private _root2 As Double?
    Private _hasRealRoots As Boolean

    ' Открытые свойства только для чтения (ReadOnly)
    Public ReadOnly Property Discriminant As Double
        Get
            Return _discriminant
        End Get
    End Property

    Public ReadOnly Property Root1 As Double?
        Get
            Return _root1
        End Get
    End Property

    Public ReadOnly Property Root2 As Double?
        Get
            Return _root2
        End Get
    End Property

    Public ReadOnly Property HasRealRoots As Boolean
        Get
            Return _hasRealRoots
        End Get
    End Property

    ' Свойство для объяснения решения (его можно редактировать при желании)
    Public Property Explanation As String

    ' Конструктор
    Public Sub New(a As Double, b As Double, c As Double)
        Me.a = a
        Me.b = b
        Me.c = c
    End Sub

    ' Метод решения уравнения
    Public Sub Solve()
        ' Проверка: если a = 0, это не квадратное уравнение
        If a = 0 Then
            Explanation = "Коэффициент a = 0, уравнение не является квадратным."
            _hasRealRoots = False
            Return
        End If

        ' Вычисляем дискриминант
        _discriminant = b * b - 4 * a * c

        ' Определяем количество корней
        If _discriminant > 0 Then
            _root1 = (-b + Math.Sqrt(_discriminant)) / (2 * a)
            _root2 = (-b - Math.Sqrt(_discriminant)) / (2 * a)
            _hasRealRoots = True
            Explanation = $"Дискриминант = {_discriminant} > 0. Уравнение имеет два корня: x1 = {_root1}, x2 = {_root2}."
        ElseIf _discriminant = 0 Then
            _root1 = -b / (2 * a)
            _root2 = _root1
            _hasRealRoots = True
            Explanation = $"Дискриминант = 0. Уравнение имеет один корень: x = {_root1}."
        Else
            _root1 = Nothing
            _root2 = Nothing
            _hasRealRoots = False
            Explanation = $"Дискриминант = {_discriminant} < 0. Уравнение не имеет действительных корней."
        End If
    End Sub
End Class
