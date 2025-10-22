' Arquivo: DadosHelper.vb

Imports System.Data.SqlClient
Imports System.Data ' Para o DataTable

Public Class DadosHelper

    ' Método para executar SELECTs e retornar um DataTable
    Public Shared Function ExecutarSelect(ByVal sql As String) As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(ModConexao.ConexaoString)
            Using cmd As New SqlCommand(sql, conn)
                conn.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    dt.Load(reader)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ' Método para executar INSERT, UPDATE, DELETE (comandos sem retorno de dados)
    Public Shared Sub ExecutarComando(ByVal sql As String, Optional ByVal parametros As SqlParameter() = Nothing)
        Using conn As New SqlConnection(ModConexao.ConexaoString)
            Using cmd As New SqlCommand(sql, conn)
                If parametros IsNot Nothing Then
                    cmd.Parameters.AddRange(parametros)
                End If
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Class