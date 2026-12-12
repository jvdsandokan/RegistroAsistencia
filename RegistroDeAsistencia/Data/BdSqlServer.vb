Imports System.Data.SqlClient
Module BdSqlServer
    Public Function fValidaAccesoXClave(pUsuario As String, pClave As String) As clsUsurioHuella
        Dim objDevuelve As New clsUsurioHuella()
        Dim sql As String = "SELECT * FROM vUsuarioEmpleado WHERE Usuario = @Usuario AND Clave = @Clave"
        Using objCNN As New SqlConnection(My.Settings.CNN1)
            objCNN.Open()
            Dim objCmd As New SqlCommand(sql, objCNN)
            objCmd.Parameters.AddWithValue("@Usuario", pUsuario)
            objCmd.Parameters.AddWithValue("@Clave", pClave)
            Try
                Using objDataReader As SqlDataReader = objCmd.ExecuteReader()
                    While objDataReader.Read()
                        objDevuelve.IdUsuario = objDataReader.Item(0)
                        objDevuelve.Usuario = objDataReader.Item(1)
                        objDevuelve.Clave = objDataReader.Item(2)
                        objDevuelve.APaterno = objDataReader.Item(3)
                        objDevuelve.AMaterno = objDataReader.Item(4)
                        objDevuelve.Nombre = objDataReader.Item(5)
                        objDevuelve.IdTipo = objDataReader.Item(6)
                        objDevuelve.Tipo = objDataReader.Item(7)
                        objDevuelve.IdEmpleado = objDataReader.Item(8)
                        objDevuelve.Departamento = objDataReader.Item(9)
                        objDevuelve.Puesto = objDataReader.Item(10)
                        objDevuelve.Foto = objDataReader.Item(11)
                        objDevuelve.dedo = objDataReader.Item(12)
                        objDevuelve.TieneHuella = objDataReader.Item(13)
                        If objDataReader.Item(13) = 1 Then
                            objDevuelve.huella = objDataReader.GetSqlBinary(14).Value
                        End If
                    End While
                End Using
            Catch ex As Exception
                Throw New Exception("Error: " & ex.Message)
            Finally
                objCmd.Dispose()
                objCNN.Close()
                objCNN.Dispose()
            End Try
        End Using
        Return objDevuelve
    End Function

    Public Function ListaHuellas() As List(Of clsUsurioHuella)
        Dim lstDevuelve As New List(Of clsUsurioHuella)
        Dim sql As String = "SELECT * FROM vUsuarioEmpleado WHERE TieneHuella = 1"
        Using objCNN As New SqlConnection(My.Settings.CNN1)
            objCNN.Open()
            Dim objCmd As New SqlCommand(sql, objCNN)
            Try
                Using objDataReader As SqlDataReader = objCmd.ExecuteReader()
                    While objDataReader.Read()
                        Dim objUsuario As New clsUsurioHuella()
                        objUsuario.IdUsuario = objDataReader.Item(0)
                        objUsuario.Usuario = objDataReader.Item(1)
                        objUsuario.Clave = objDataReader.Item(2)
                        objUsuario.APaterno = objDataReader.Item(3)
                        objUsuario.AMaterno = objDataReader.Item(4)
                        objUsuario.Nombre = objDataReader.Item(5)
                        objUsuario.IdTipo = objDataReader.Item(6)
                        objUsuario.Tipo = objDataReader.Item(7)
                        objUsuario.IdEmpleado = objDataReader.Item(8)
                        objUsuario.Departamento = objDataReader.Item(9)
                        objUsuario.Puesto = objDataReader.Item(10)
                        objUsuario.Foto = objDataReader.Item(11)
                        objUsuario.dedo = objDataReader.Item(12)
                        objUsuario.TieneHuella = objDataReader.Item(13)
                        objUsuario.huella = objDataReader.GetSqlBytes(14).Value
                        lstDevuelve.Add(objUsuario)
                    End While
                End Using
            Catch ex As Exception
                Throw New Exception("Error: " & ex.Message)
            Finally
                objCmd.Dispose()
                objCNN.Close()
                objCNN.Dispose()
            End Try
        End Using
        Return lstDevuelve
    End Function

    Public Function RegistraMovimiento(pIdEmpleado As Int32, pIdMovimiento As Int32) As String
        Dim lsDevuelve As String = "El registro fue satisfactorio"
        Dim sql As String = "INSERT INTO RegistroAsistencia (IdEmpleado, IdMovimiento) VALUES (@IdEmpleado, @IdMovimiento)"
        Using objCNN As New SqlConnection(My.Settings.CNN1)
            objCNN.Open()
            Dim objCmd As New SqlCommand(sql, objCNN)
            Try

                objCmd.Parameters.AddWithValue("@IdEmpleado", pIdEmpleado)
                objCmd.Parameters.AddWithValue("@IdMovimiento", pIdMovimiento)
                objCmd.ExecuteNonQuery()
            Catch ex As Exception
                If ex.Message.Contains("idxEmpleadoMovimientoFecha") Then
                    lsDevuelve = "Ya existe un registro previo"
                Else
                    lsDevuelve = String.Format("Error al registrar movimiento: {0}", ex.Message)
                End If
            Finally
                objCmd.Dispose()
                objCNN.Close()
                objCNN.Dispose()
            End Try
        End Using
        Return lsDevuelve
    End Function

    Public Function ListaUsuarios() As List(Of clsUsurioHuella)
        Dim lstDevuelve As New List(Of clsUsurioHuella)
        Dim sql As String = "SELECT * FROM vUsuarioEmpleado"
        Using objCNN As New SqlConnection(My.Settings.CNN1)
            objCNN.Open()
            Dim objCmd As New SqlCommand(sql, objCNN)
            Try
                Using objDataReader As SqlDataReader = objCmd.ExecuteReader()
                    While objDataReader.Read()
                        Dim objUsuario As New clsUsurioHuella()
                        objUsuario.IdUsuario = objDataReader.Item(0)
                        objUsuario.Usuario = objDataReader.Item(1)
                        objUsuario.Clave = objDataReader.Item(2)
                        objUsuario.APaterno = objDataReader.Item(3)
                        objUsuario.AMaterno = objDataReader.Item(4)
                        objUsuario.Nombre = objDataReader.Item(5)
                        objUsuario.IdTipo = objDataReader.Item(6)
                        objUsuario.Tipo = objDataReader.Item(7)
                        objUsuario.IdEmpleado = objDataReader.Item(8)
                        objUsuario.Departamento = objDataReader.Item(9)
                        objUsuario.Puesto = objDataReader.Item(10)
                        objUsuario.Foto = objDataReader.Item(11)
                        objUsuario.dedo = objDataReader.Item(12)
                        objUsuario.TieneHuella = objDataReader.Item(13)
                        If objDataReader.Item(13) = 1 Then
                            objUsuario.huella = objDataReader.Item(14)
                        End If
                        lstDevuelve.Add(objUsuario)
                    End While
                End Using
            Catch ex As Exception
                Throw New Exception("Error: " & ex.Message)
            Finally
                objCmd.Dispose()
                objCNN.Close()
                objCNN.Dispose()
            End Try
        End Using
        Return lstDevuelve
    End Function

    Public Function ListaRoles() As List(Of clsRol)
        Dim lstRoles As New List(Of clsRol)
        Dim objRol = New clsRol()
        objRol.idRol = 0
        objRol.rol = "Seleccine un rol"
        lstRoles.Add(objRol)
        objRol = New clsRol()
        objRol.idRol = 1
        objRol.rol = "Administrador"
        lstRoles.Add(objRol)
        objRol = New clsRol()
        objRol.idRol = 2
        objRol.rol = "Empleado"
        lstRoles.Add(objRol)
        Return lstRoles
    End Function

    'Public Function AgregaHuella(objUsuario As clsUsurioHuella) As String
    '    Dim lsDevuelve As String = ""
    '    Dim sql As String
    '    If objUsuario.TieneHuella Then
    '        lsDevuelve = "La actualización de la huella fue satisfactorio"
    '        sql = "UPDATE UsuarioHuella SET Huella = @Huella WHERE IdEmpleado = @IdEmpleado"
    '    Else
    '        lsDevuelve = "El registro de la huella fue satisfactorio"
    '        sql = "INSERT INTO UsuarioHuella (IdEmpleado, Dedo, Huella) VALUES  (@IdEmpleado, 0, @Huella) "
    '    End If
    '    Using objCNN As New SqlConnection(My.Settings.CNN)
    '        objCNN.Open()
    '        Dim objCmd As New SqlCommand(sql, objCNN)
    '        objCmd.Parameters.AddWithValue("@IdEmpleado", objUsuario.IdEmpleado)
    '        objCmd.Parameters.AddWithValue("@Huella", objUsuario.huella)
    '        Try
    '            objCmd.ExecuteNonQuery()
    '        Catch ex As Exception
    '            lsDevuelve = String.Format("Error al procesar huella: {0}", ex.Message)
    '        Finally
    '            objCNN.Close()
    '            objCmd.Dispose()
    '        End Try
    '    End Using
    '    Return lsDevuelve
    'End Function
    Public Function AgregaHuella(objUsuario As clsUsurioHuella) As String
        If objUsuario Is Nothing OrElse objUsuario.huella Is Nothing OrElse objUsuario.huella.Length = 0 Then
            Return "Error: No se proporcionaron datos válidos de la huella."
        End If

        Dim sql As String
        Dim mensajeExito As String

        If objUsuario.TieneHuella Then
            sql = "UPDATE UsuarioHuella SET Huella = @Huella WHERE IdEmpleado = @IdEmpleado"
            mensajeExito = "La actualización de la huella fue satisfactoria."
        Else
            sql = "INSERT INTO UsuarioHuella (IdEmpleado, Dedo, Huella) VALUES (@IdEmpleado, 0, @Huella)"
            mensajeExito = "El registro de la huella fue satisfactorio."
        End If

        Try
            Using objCNN As New SqlConnection(My.Settings.CNN1),
              objCmd As New SqlCommand(sql, objCNN)

                objCmd.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objUsuario.IdEmpleado
                objCmd.Parameters.Add("@Huella", SqlDbType.VarBinary, -1).Value = objUsuario.huella

                objCNN.Open()
                Dim filasAfectadas As Integer = objCmd.ExecuteNonQuery()

                If filasAfectadas > 0 Then
                    Return mensajeExito
                Else
                    Return "No se encontró el registro del empleado para actualizar la huella."
                End If
            End Using

        Catch ex As SqlException
            Return $"Error de base de datos al procesar huella: {ex.Message}"
        Catch ex As Exception
            Return $"Error inesperado al procesar huella: {ex.Message}"
        End Try
    End Function



End Module
