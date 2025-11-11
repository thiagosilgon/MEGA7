using Mega7.Data;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Mega7
{
    public partial class Principal : Form
    {
        private string _pastaProjeto;
        private string _caminhoBanco;

        private readonly SqliteHelper db;
        public Principal()
        {
            InitializeComponent();

            _pastaProjeto = AppDomain.CurrentDomain.BaseDirectory;
            _caminhoBanco = System.IO.Path.Combine(_pastaProjeto, "..\\..\\..\\bancoMega7.db");

            db = new SqliteHelper(_caminhoBanco);

            CarregarGrupos();
        }

        private void btnCriar_Click_Click(object sender, EventArgs e)
        {
            db.ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS Pessoas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nome TEXT NOT NULL,
                    Idade INTEGER
                );
            ");
            MessageBox.Show("Tabela criada com sucesso!");
        }

        private void btnInserir_Click_Click(object sender, EventArgs e)
        {
            db.ExecuteNonQuery(
                "INSERT INTO Pessoas (Nome, Idade) VALUES (@nome, @idade)",
                new Dictionary<string, object> {
                    {"@nome", "Thiago"},
                    {"@idade", 35}
                }
            );
            MessageBox.Show("Registro inserido com sucesso!");
        }

        private void btnListar_Click_Click(object sender, EventArgs e)
        {
            var tabela = db.ExecuteQuery("SELECT * FROM tJogador");
            dataGridView1.DataSource = tabela;
            CarregarApostas();

            // Buscar automaticamente os números sorteados do banco
            var numerosSorteados = ObterNumerosSorteados();

            // Destacar no grid os números que foram sorteados
            DestacarNumerosSorteados(numerosSorteados);

            //TesteGrid();
        }

        private void CarregarGrupos()
        {
            var tabela = db.ExecuteQuery("SELECT Id, Nome FROM tGrupo ORDER BY Nome");

            cbxGrupo.DataSource = tabela;
            cbxGrupo.DisplayMember = "Nome"; // mostra o nome
            cbxGrupo.ValueMember = "Id";     // armazena o Id
        }




        private void CarregarApostas()
        {
            string connectionString = $"Data Source={_caminhoBanco};Version=3;";

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = @"
            SELECT j.Nome, a.Numeros
            FROM tJogador j
            INNER JOIN tGrupo g ON j.IdGrupo = g.Id
            INNER JOIN tApostas a ON j.IdAposta = a.Id
            INNER JOIN tTipo t ON j.IdTipo = t.Id
            INNER JOIN tAtivo atv ON j.IdAtivo = atv.Id
            WHERE g.Nome = 'GRUPO 1'
            AND t.Descricao = 'Adminstrador'
            AND atv.Descricao = 'Ativo'
            ORDER BY j.Id;";

                DataTable dt = new DataTable();
                dt.Columns.Add("Nome");
                for (int i = 1; i <= 6; i++)
                    dt.Columns.Add($"N{i}");

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string nome = reader["Nome"].ToString();

                        // Lê o campo "Numeros" corretamente como string
                        string numeros;
                        if (reader["Numeros"] is byte[] bytes)
                            numeros = System.Text.Encoding.UTF8.GetString(bytes);
                        else
                            numeros = reader["Numeros"].ToString();

                        // Divide os números (ex: "1;2;3;4;5;6")
                        string[] listaNumeros = numeros.Split(';');

                        object[] linha = new object[7];
                        linha[0] = nome;

                        for (int i = 0; i < 6; i++)
                        {
                            if (i < listaNumeros.Length)
                                linha[i + 1] = listaNumeros[i];
                            else
                                linha[i + 1] = "";
                        }

                        dt.Rows.Add(linha);
                    }
                }

                dataGridView1.DataSource = dt;

                // Ajustes visuais
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void CarregarApostasPorGrupo(int idGrupo)
        {
            string connectionString = $"Data Source={_caminhoBanco};Version=3;";

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = $@"
            SELECT j.Nome, a.Numeros
            FROM tJogador j
            INNER JOIN tGrupo g ON j.IdGrupo = g.Id
            INNER JOIN tApostas a ON j.IdAposta = a.Id
            INNER JOIN tTipo t ON j.IdTipo = t.Id
            INNER JOIN tAtivo atv ON j.IdAtivo = atv.Id
            WHERE g.Id = {idGrupo}
            AND t.Descricao = 'Adminstrador'
            AND atv.Descricao = 'Ativo'
            ORDER BY j.Id;";

                DataTable dt = new DataTable();
                dt.Columns.Add("Nome");
                for (int i = 1; i <= 6; i++)
                    dt.Columns.Add($"N{i}");

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string nome = reader["Nome"].ToString();

                        // Lê o campo "Numeros" corretamente como string
                        string numeros;
                        if (reader["Numeros"] is byte[] bytes)
                            numeros = System.Text.Encoding.UTF8.GetString(bytes);
                        else
                            numeros = reader["Numeros"].ToString();

                        // Divide os números (ex: "1;2;3;4;5;6")
                        string[] listaNumeros = numeros.Split(';');

                        object[] linha = new object[7];
                        linha[0] = nome;

                        for (int i = 0; i < 6; i++)
                        {
                            if (i < listaNumeros.Length)
                                linha[i + 1] = listaNumeros[i];
                            else
                                linha[i + 1] = "";
                        }

                        dt.Rows.Add(linha);
                    }
                }

                dataGridView1.DataSource = dt;

                // Ajustes visuais
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private List<string> ObterNumerosSorteados()
        {
            string connectionString = $"Data Source={_caminhoBanco};Version=3;";

            var listaNumeros = new List<string>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Numeros FROM tSorteio;";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string numeros = reader["Numeros"].ToString();
                        var separados = numeros.Split(';', ',', ' ');
                        foreach (var num in separados)
                        {
                            string n = num.Trim();
                            if (!string.IsNullOrEmpty(n) && !listaNumeros.Contains(n))
                                listaNumeros.Add(n);
                        }
                    }
                }
            }

            return listaNumeros;
        }

        private void DestacarNumerosSorteados(List<string> numerosSorteados)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                for (int col = 1; col <= 6; col++)
                {
                    var cell = row.Cells[col];
                    string valor = cell.Value?.ToString()?.Trim();

                    if (numerosSorteados.Contains(valor))
                    {
                        cell.Style.BackColor = Color.LightGreen;
                        cell.Style.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                    }
                    else
                    {
                        cell.Style.BackColor = Color.White;
                    }
                }
            }
        }

        private void btnBuscarGrupo_Click(object sender, EventArgs e)
        {
            int idSelecionado = Convert.ToInt32(cbxGrupo.SelectedValue);
            string nomeSelecionado = cbxGrupo.Text;


            CarregarApostasPorGrupo(idSelecionado);

            var numerosSorteados = ObterNumerosSorteados();

            // Destacar no grid os números que foram sorteados
            DestacarNumerosSorteados(numerosSorteados);

        }
    }
}
