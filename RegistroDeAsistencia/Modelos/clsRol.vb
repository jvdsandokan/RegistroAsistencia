Public Class clsRol
    Private _idRol As Int32
    Public Property idRol() As Int32
        Get
            Return _idRol
        End Get
        Set(ByVal value As Int32)
            _idRol = value
        End Set
    End Property
    Private _rol As String
    Public Property rol() As String
        Get
            Return _rol
        End Get
        Set(ByVal value As String)
            _rol = value
        End Set
    End Property
End Class
