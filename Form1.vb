Imports System.Data.SqlClient

Public Class FormLogin

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Login do Sistema"

        ' 1. TESTE DE CONEXÃO AO CARREGAR O FORMULÁRIO
        If Not ModConexao.TestarConexao() Then
            ' A função TestarConexao() já exibiu a mensagem de erro.
            MessageBox.Show("O sistema não pode prosseguir. Verifique a string de conexão e o SQL Server (LAB5-12).",
                            "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Application.Exit() ' Encerra o aplicativo se a conexão falhar
        Else
            ' Opcional: Remova este MessageBox após os testes iniciais
            ' MessageBox.Show("Conexão com o banco de dados estabelecida com sucesso!", "Pronto", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnEntrar_Click(sender As Object, e As EventArgs) Handles btnEntrar.Click
        Dim usuario As String = txtUsuario.Text.Trim()
        Dim senha As String = txtSenha.Text.Trim()

        If String.IsNullOrWhiteSpace(usuario) OrElse String.IsNullOrWhiteSpace(senha) Then
            MessageBox.Show("Por favor, preencha o nome de usuário e a senha.", "Campos Vazios", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' SQL para buscar o usuário e o nível de acesso
            ' Se, por exemplo, o esquema for 'dev'
            Dim sql As String = "SELECT IDUsuario, NomeUsuario, NivelAcesso FROM dbo.Usuarios WHERE NomeUsuario = @User AND Senha = @Pass"

            Dim dt As New DataTable()

            Using conn As New SqlConnection(ModConexao.ConexaoString)
                Using cmd As New SqlCommand(sql, conn)
                    ' Uso de parâmetros para evitar SQL Injection
                    cmd.Parameters.AddWithValue("@User", usuario)
                    cmd.Parameters.AddWithValue("@Pass", senha)

                    conn.Open()
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        dt.Load(reader)
                    End Using
                End Using
            End Using

            If dt.Rows.Count > 0 Then
                ' *** AUTENTICAÇÃO BEM-SUCEDIDA ***

                ' Armazena as informações globais no Módulo de Conexão
                ModConexao.UsuarioLogadoID = Convert.ToInt32(dt.Rows(0)("IDUsuario"))
                ModConexao.UsuarioLogadoNome = dt.Rows(0)("NomeUsuario").ToString()
                ModConexao.UsuarioLogadoNivel = dt.Rows(0)("NivelAcesso").ToString()

                ' Abrir o formulário principal (FormPrincipal - você criará depois)
                Me.Hide()
                Dim frmPrincipal As New FormAdmin()
                frmPrincipal.ShowDialog()

                Me.Close() ' Fecha o login após o principal ser fechado
            Else
                MessageBox.Show("Usuário ou senha inválidos.", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtSenha.Clear()
                txtUsuario.Focus()
            End If

        Catch ex As Exception
            MessageBox.Show("Erro durante a autenticação: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class