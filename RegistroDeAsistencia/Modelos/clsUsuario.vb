Public Class clsUsuario
    Private _idUsuario As Int32
    Private _usuario As String
    Private _apaterno As String
    Private _amaterno As String
    Private _nombre As String
    Private _idRol As Int32
    Private _rol As String
    Private _correo As String
    Private _ConHuella As String

    Public Property idUsuario() As Int32
        Get
            Return _idUsuario
        End Get
        Set(ByVal value As Int32)
            _idUsuario = value
        End Set
    End Property
    Public Property usuario() As String
        Get
            Return _usuario
        End Get
        Set(ByVal value As String)
            _usuario = value
        End Set
    End Property
    Public Property apaterno() As String
        Get
            Return _apaterno
        End Get
        Set(ByVal value As String)
            _apaterno = value
        End Set
    End Property
    Public Property amaterno() As String
        Get
            Return _amaterno
        End Get
        Set(ByVal value As String)
            _amaterno = value
        End Set
    End Property
    Public Property nombre() As String
        Get
            Return _nombre
        End Get
        Set(ByVal value As String)
            _nombre = value
        End Set
    End Property
    Public Property idRol() As Int32
        Get
            Return _idRol
        End Get
        Set(ByVal value As Int32)
            _idRol = value
        End Set
    End Property
    Public Property rol() As String
        Get
            Return _rol
        End Get
        Set(ByVal value As String)
            _rol = value
        End Set
    End Property
    Public Property correo() As String
        Get
            Return _correo
        End Get
        Set(ByVal value As String)
            _correo = value
        End Set
    End Property
    Public Property conHuella() As String
        Get
            Return _ConHuella
        End Get
        Set(ByVal value As String)
            _ConHuella = value
        End Set
    End Property
End Class
