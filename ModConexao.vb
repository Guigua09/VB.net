Imports System.Data.SqlClient

Module ModConexao
    Public Function TestarConexao() As Boolean
        Try
            Using conn As New SqlConnection(ConexaoString)
                conn.Open() ' Tenta abrir a conexão
                If conn.State = System.Data.ConnectionState.Open Then
                    conn.Close() ' Se abriu, fecha
                    Return True
                End If
            End Using
            Return False
        Catch ex As SqlException
            ' Captura e exibe o erro específico do SQL Server
            MessageBox.Show("Erro de Conexão com o SQL Server:" & Environment.NewLine & ex.Message,
                            "Erro na Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Catch ex As Exception
            ' Captura outros erros
            MessageBox.Show("Erro Geral ao Conectar:" & Environment.NewLine & ex.Message,
                            "Erro na Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function


    Public ConexaoString As String = "Data Source=LAB5-12;Initial Catalog=Acesso_perfil;Integrated Security=True;"

    ' Armazena o ID do usuário após o login
    Public UsuarioLogadoID As Integer

    ' Armazena o Nome de usuário logado
    Public UsuarioLogadoNome As String

    ' Armazena o Nível de Acesso ('Admin' ou 'Comum')
    Public UsuarioLogadoNivel As String

    ' Função para obter uma nova conexão ao BD, reutilizável.
    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(ConexaoString)
    End Function

End Module