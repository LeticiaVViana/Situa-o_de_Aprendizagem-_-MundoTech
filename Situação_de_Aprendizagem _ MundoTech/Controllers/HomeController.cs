using System.Diagnostics;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Situação_de_Aprendizagem___MundoTech.Models;

namespace Situação_de_Aprendizagem___MundoTech.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Cadastrar()
        {
            return View();
        }
        public IActionResult Deletar()
        {
            return View();
        }
        public IActionResult Editar()
        {
            return View();
        }
        public IActionResult Listar()
        {
            return View();
        }
        public IActionResult CadastrarLocalEntrega()
        {
            return View();
        }
        public IActionResult EditarLocalEntrega()
        {
            return View();
        }
        public IActionResult DeletarLocalEntrega()
        {
            return View();
        }
        public IActionResult ListarLocalEntrega()
        {
            return View();
        }
        public IActionResult CadastrarPagamento()
        {
            return View();
        }
        public IActionResult EditarPagamento()
        {
            return View();
        }
        public IActionResult DeletarPagamento()
        {
            return View();
        }
        public IActionResult ListarPagamento()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(string nome, string sobrenome, int idade, string CPF, int CadTelefone, string CadEmail)
        {
            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(CPF))
            {
                ViewData["Message"] = "O nome e o CPF não podem estar vazios.";
                return View();
            }

            string connectionString = "Server=localhost;Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "INSERT INTO CadPessoa (nome, sobrenome, idade, CPF, CadTelefone, CadEmail) VALUES (@nome, @sobrenome, @idade, @CPF, @CadTelefone, @CadEmail)";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@sobrenome", sobrenome);
                command.Parameters.AddWithValue("@idade", idade);
                command.Parameters.AddWithValue("@CPF", CPF);
                command.Parameters.AddWithValue("@CadTelefone", CadTelefone);
                command.Parameters.AddWithValue("@CadEmail", CadEmail);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                ? "Usuário cadastrado com sucesso!"
                : "Ocorreu um erro e o usuário não foi cadastrado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult Deletar(string CPF)
        {
            string connectionString = "Server=localhost; Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "DELETE FROM CadPessoa WHERE CPF = @CPF";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CPF", CPF);


                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Usuário deletado com sucesso!"
                    : "Ocorreu um erro e o usuário não foi deletado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult Editar(int CadPessoa, string nome, string sobrenome, int idade, int CadTelefone, string CadEmail)
        {
            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(sobrenome))
            {
                ViewData["Message"] = "O nome e o sobrenome não podem estar vazios.";
                return View();
            }
            string connectionString = "Server=localhost; Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "UPDATE CadPessoa SET CadPessoa = @CadPessoa, nome = @nome, sobrenome = @sobrenome, idade = @idade, CadTelefone = @CadTelefone, CadEmail = @CadEmail WHERE CadPessoa = @CadPessoa";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CadPessoa", CadPessoa);
                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("sobrenome", sobrenome);
                command.Parameters.AddWithValue("@idade", idade);
                command.Parameters.AddWithValue("@CadTelefone", CadTelefone);
                command.Parameters.AddWithValue("@CadEmail", CadEmail);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Usuário atualizado com sucesso!"
                    : "Ocorreu um erro e o usuário não foi atualizado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult Listar (int CadPessoa)
        {
            string connectionString = "Server=localhost;Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "SELECT * FROM CadPessoa WHERE CadPessoa = @CadPessoa";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CadPessoa", CadPessoa);
                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["Message"] = "Usuário Encontrado!";
                    ViewData["nomeEncontrado"] = reader["nome"].ToString();
                    ViewData["sobrenomeEncontrado"] = reader["sobrenome"].ToString();
                    ViewData["idadeEncontrada"] = reader["idade"].ToString();
                    ViewData["CadTelefoneEncontrado"] = reader["CadTelefone"].ToString();
                    ViewData["CadEmailEncontrado"] = reader["CadEmail"].ToString();
                }

                else
                {
                    ViewData["Message"] = "Usuário não encontrado!";
                }
            }
            catch (Exception ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult CadastrarLocalEntrega(int NumeroCasa, string bairro, string cidade, string estado, int CEP, string rua)
        {
            if (string.IsNullOrEmpty(bairro) || string.IsNullOrEmpty(cidade))
            {
                ViewData["Message"] = "O bairro e a cidade não podem estar vazios.";
                return View();
            }

            string connectionString = "Server=localhost;Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "INSERT INTO CadEntrega (NumeroCasa, bairro, cidade, estado, CEP, rua) VALUES (@NumeroCasa, @bairro, @cidade, @estado, @CEP, @rua)";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@NumeroCasa", NumeroCasa);
                command.Parameters.AddWithValue("@bairro", bairro);
                command.Parameters.AddWithValue("@cidade", cidade);
                command.Parameters.AddWithValue("@estado", estado);
                command.Parameters.AddWithValue("@CEP", CEP);
                command.Parameters.AddWithValue("@rua", rua);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                ? "Dados de entrega cadastrados!"
                : "Ocorreu um erro e a entrega não foi cadastrado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult EditarLocalEntrega(int CadEntrega, int NumeroCasa, string bairro, string cidade, string estado, int CEP, string rua)
        {
            if (string.IsNullOrEmpty(bairro) || string.IsNullOrEmpty(estado))
            {
                ViewData["Message"] = "O bairro e o estado não podem estar vazios.";
                return View();
            }
            string connectionString = "Server=localhost; Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "UPDATE CadEntrega SET CadEntrega = @CadEntrega, NumeroCasa = @NumeroCasa, bairro = @bairro, cidade = @cidade, estado = @estado, CEP = @CEP, rua = @rua WHERE CadEntrega = @CadEntrega";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CadEntrega", CadEntrega);
                command.Parameters.AddWithValue("@NumeroCasa", NumeroCasa);
                command.Parameters.AddWithValue("bairro", bairro);
                command.Parameters.AddWithValue("@cidade", cidade);
                command.Parameters.AddWithValue("@estado", estado);
                command.Parameters.AddWithValue("@CEP", CEP);
                command.Parameters.AddWithValue("@rua", rua);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Dados de Entrega atualizados com sucesso!"
                    : "Ocorreu um erro e os dados não foi atualizados.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult DeletarLocalEntrega(int CadEntrega)
        {
            string connectionString = "Server=localhost; Database=CadEntrega;Uid=root;Pwd=123456;";
            string query = "DELETE FROM CadEntrega WHERE CadEntrega = @CadEntrega";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CadEntrega", CadEntrega);


                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Entrega deletada com sucesso!"
                    : "Ocorreu um erro e a entrega não foi deletado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult ListarLocalEntrega(int CadEntrega, int NumeroCasa, string bairro, string cidade, string estado, int CEP, string rua)
        {
            string connectionString = "Server=localhost;Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "SELECT * FROM CadEntrega WHERE CadEntrega = @CadEntrega";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CadEntrega", CadEntrega);
                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["Message"] = "Entrega Encontrada!";
                    ViewData["CadEntregaEncontrado"] = reader["CadEntrega"].ToString();
                    ViewData["NumeroCasaEncontrado"] = reader["NumeroCasa"].ToString();
                    ViewData["bairroEncontrado"] = reader["bairro"].ToString();
                    ViewData["cidadeEncontrada"] = reader["cidade"].ToString();
                    ViewData["estadoEncontrado"] = reader["estado"].ToString();
                    ViewData["CEPEncontrado"] = reader["CEP"].ToString();
                    ViewData["ruaEncontrada"] = reader["rua"].ToString();
                }

                else
                {
                    ViewData["Message"] = "Entrega não encontrado!";
                }
            }
            catch (Exception ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public ActionResult CadastrarPagamento(string NomeUsuario, string DataEmissao, string VencimentoCartao, int CVV)
        {
            if (string.IsNullOrEmpty(NomeUsuario) || string.IsNullOrEmpty(DataEmissao))
            {
                ViewData["Message"] = "O nome de usuario e a data de emissão não podem estar vazios.";
                return View();
            }

            string connectionString = "Server=localhost;Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "INSERT INTO CadPagamento (NomeUsuario, DataEmissao, VencimentoCartao, CVV) VALUES (@NomeUsuario, @DataEmissao, @VencimentoCartao, @CVV)";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@NomeUsuario", NomeUsuario);
                command.Parameters.AddWithValue("@DataEmissao", DataEmissao);
                command.Parameters.AddWithValue("@VencimentoCartao", VencimentoCartao);
                command.Parameters.AddWithValue("@CVV", CVV);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                ? "Dados de pagamentos cadastrados!"
                : "Ocorreu um erro e o pagamento não foi cadastrado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult EditarPagamento(int CadPagamento, string NomeUsuario, string DataEmissao, string VencimentoCartao, int CVV)
        {
            if (string.IsNullOrEmpty(NomeUsuario) || string.IsNullOrEmpty(DataEmissao))
            {
                ViewData["Message"] = "O nome e data de emissão não podem estar vazios.";
                return View();
            }
            string connectionString = "Server=localhost; Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "UPDATE CadPagamento SET CadPagamento = @CadPagamento, NomeUsuario = @NomeUsuario, DataEmissao = @DataEmissao, VencimentoCartao = @VencimentoCartao, CVV = @CVV WHERE CadPagamento = @CadPagamento";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CadPagamento", CadPagamento);
                command.Parameters.AddWithValue("@NomeUsuario", NomeUsuario);
                command.Parameters.AddWithValue("DataEmissao", DataEmissao);
                command.Parameters.AddWithValue("@VencimentoCartao", VencimentoCartao);
                command.Parameters.AddWithValue("@CVV", CVV);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Forma de pagamento atualizado com sucesso!"
                    : "Ocorreu um erro e o pagamento não foi atualizado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult DeletarPagamento(int CadPagamento)
        {
            string connectionString = "Server=localhost; Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "DELETE FROM CadPagamento WHERE CadPagamento = @CadPagamento";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CadPagamento", CadPagamento);


                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Pagamento deletado com sucesso!"
                    : "Ocorreu um erro e o pagamento não foi deletado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [HttpPost]
        public IActionResult ListarPagamento(int CadPagamento, string NomeUsuario, string DataEmissao, string VencimentoCartao, int CVV)
        {
            string connectionString = "Server=localhost;Database=LojaMundoTech;Uid=root;Pwd=123456;";
            string query = "SELECT * FROM CadPagamento WHERE CadPagamento = @CadPagamento";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@CadPagamento", CadPagamento);
                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["Message"] = "Pagamento Encontrada!";
                    ViewData["CadPagamentoEncontrado"] = reader["CadPagamento"].ToString();
                    ViewData["NomeUsuarioEncontrado"] = reader["NomeUsuario"].ToString();
                    ViewData["DataEmissaoEncontrada"] = reader["DataEmissao"].ToString();
                    ViewData["VencimentoCartaoEncontrado"] = reader["VencimentoCartao"].ToString();
                    ViewData["CVVEncontrado"] = reader["CVV"].ToString();
                }

                else
                {
                    ViewData["Message"] = "Pagamento não encontrado!";
                }
            }
            catch (Exception ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
