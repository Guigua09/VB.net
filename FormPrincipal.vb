Imports System.Data.SqlClient

Public Class FormAdmin

    Private IDRegistroAtual As Integer = 0

    Private Sub LimparCampos()
        txtID.Clear()
        txtNome.Clear()
        txtTelefone.Clear()
        txtEndereco.Clear()
        IDRegistroAtual = 0
        txtNome.Focus()
    End Sub

    Private Sub btnNovo_Click(sender As Object, e As EventArgs) Handles btnNovo.Click
        LimparCampos()
    End Sub

    Private Sub FormAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Boas-Vindas
        lblStatus.Text = "Bem-vindo(a), " & ModConexao.UsuarioLogadoNome & " (" & ModConexao.UsuarioLogadoNivel & ")"

        ' 2. Permissões
        ConfigurarPermissoes()

        ' 3. READ
        CarregarDados()
    End Sub

    Private Sub CarregarDados()
        Try
            ' SELECT na nova tabela CLIEENTES
            Dim sql As String = "SELECT IDCliente, Nome, Telefone, Endereco FROM Clientes ORDER BY Nome"
            Dim dt As DataTable = DadosHelper.ExecutarSelect(sql)

            dgvDados.DataSource = dt

            ' Configurações do Grid
            dgvDados.Columns("IDCliente").Visible = False ' Esconde o ID

            LimparCampos()

        Catch ex As Exception
            MessageBox.Show("Erro ao carregar dados de clientes: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' *** LÓGICA DE PERMISSÃO ATUALIZADA (SÓ ADMIN PODE EDITAR/DELETAR/ADICIONAR) ***
    Private Sub ConfigurarPermissoes()
        Dim podeEditar As Boolean = (ModConexao.UsuarioLogadoNivel = "Admin")

        ' Controles de Ação
        btnNovo.Enabled = podeEditar
        btnSalvar.Enabled = podeEditar
        btnExcluir.Enabled = podeEditar

        ' Campos de Edição (ReadOnly)
        txtNome.ReadOnly = Not podeEditar
        txtTelefone.ReadOnly = Not podeEditar
        txtEndereco.ReadOnly = Not podeEditar
        txtID.ReadOnly = True ' O ID sempre deve ser somente leitura
    End Sub

    Private Sub dgvDados_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDados.CellClick
        If e.RowIndex >= 0 Then
            Dim linha As DataGridViewRow = dgvDados.Rows(e.RowIndex)

            ' 1. Armazena o ID (Chave Primária)
            IDRegistroAtual = Convert.ToInt32(linha.Cells("IDCliente").Value)
            txtID.Text = IDRegistroAtual.ToString() ' Exibe o ID no campo, se for visível

            ' 2. Preenche os campos
            txtNome.Text = linha.Cells("Nome").Value.ToString()
            txtTelefone.Text = linha.Cells("Telefone").Value.ToString()
            txtEndereco.Text = linha.Cells("Endereco").Value.ToString()
        End If
    End Sub

    Private Sub btnSalvar_Click(sender As Object, e As EventArgs) Handles btnSalvar.Click
        If String.IsNullOrWhiteSpace(txtNome.Text) Then
            MessageBox.Show("O Nome do Cliente é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sql As String
        Dim parametros As New List(Of SqlParameter)

        ' Adiciona os parâmetros dos campos
        parametros.Add(New SqlParameter("@Nome", txtNome.Text.Trim()))
        parametros.Add(New SqlParameter("@Telefone", txtTelefone.Text.Trim()))
        parametros.Add(New SqlParameter("@Endereco", txtEndereco.Text.Trim()))

        If IDRegistroAtual = 0 Then
            ' CREATE: Novo Cliente
            sql = "INSERT INTO Clientes (Nome, Telefone, Endereco) VALUES (@Nome, @Telefone, @Endereco)"
        Else
            ' UPDATE: Cliente Existente
            sql = "UPDATE Clientes SET Nome = @Nome, Telefone = @Telefone, Endereco = @Endereco WHERE IDCliente = @ID"
            parametros.Add(New SqlParameter("@ID", IDRegistroAtual))
        End If

        Try
            DadosHelper.ExecutarComando(sql, parametros.ToArray())
            MessageBox.Show("Cliente salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CarregarDados() ' Recarrega a lista
        Catch ex As Exception
            MessageBox.Show("Erro ao salvar cliente: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExcluir_Click(sender As Object, e As EventArgs) Handles btnExcluir.Click
        ' A verificação de permissão é feita pelo ConfigurarPermissoes(),
        ' mas a redundância é boa (embora o botão esteja desabilitado)
        If ModConexao.UsuarioLogadoNivel <> "Admin" Then Return

        If IDRegistroAtual = 0 Then
            MessageBox.Show("Selecione um cliente para excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Tem certeza que deseja excluir o cliente ID " & IDRegistroAtual & "?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim sql As String = "DELETE FROM Clientes WHERE IDCliente = @ID"
            Dim parametro As New SqlParameter("@ID", IDRegistroAtual)

            Try
                DadosHelper.ExecutarComando(sql, {parametro})
                MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CarregarDados()
            Catch ex As Exception
                MessageBox.Show("Erro ao excluir cliente: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
End Class