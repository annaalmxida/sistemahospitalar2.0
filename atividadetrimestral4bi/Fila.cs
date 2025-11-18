using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace atividadetrimestral4bi
{
    internal class Fila
    {
        private string conexaoString = "server=localhost;port=3307;user=root;pwd='';database=quatrocoracoes;";

        public void CadastrarPaciente()
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Idade: ");
            int idade = int.Parse(Console.ReadLine());

            Console.Write("CPF: ");
            string cpf = Console.ReadLine();

            Console.Write("Preferencial (s/n): ");
            bool pref = Console.ReadLine().Trim().ToLower() == "s";

            try
            {
                MySqlConnection conexao = new MySqlConnection(conexaoString);
                conexao.Open();
                Console.WriteLine("Conexão aberta!");

                string sql = "INSERT INTO pacientes (nome, idade, cpf, preferencial) VALUES (@n, @i, @c, @p)";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);

                cmd.Parameters.AddWithValue("@n", nome);
                cmd.Parameters.AddWithValue("@i", idade);
                cmd.Parameters.AddWithValue("@c", cpf);
                cmd.Parameters.AddWithValue("@p", pref);

                cmd.ExecuteNonQuery();

                conexao.Close();
                Console.WriteLine("\nPaciente cadastrado!\n");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Erro ao conectar: {ex.Message}");
            }
        }

        public void ListarFila()
        {
            try
            {
                MySqlConnection conexao = new MySqlConnection(conexaoString);
                conexao.Open();
                Console.WriteLine("Conexão aberta com sucesso!");

                string sql = "SELECT nome, idade, cpf, preferencial FROM pacientes ORDER BY preferencial DESC";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);

                MySqlDataReader reader = cmd.ExecuteReader();

                int posicao = 1;

                while (reader.Read())
                {
                    string nome = reader.GetString("nome");
                    int idade = Convert.ToInt32(reader["idade"]);
                    string cpf = reader.GetString("cpf");
                    bool pref = Convert.ToBoolean(reader["preferencial"]);

                    Console.WriteLine($"{posicao}. {nome} - Idade: {idade} - CPF: {cpf} - {(pref ? "Preferencial" : "Comum")}");
                    posicao++;
                }

                if (posicao == 1)
                    Console.WriteLine("\nFila vazia.\n");

                reader.Close();
                conexao.Close();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Erro ao conectar: {ex.Message}");
            }
        }

        public void AtenderPaciente()
        {
            try
            {
                MySqlConnection conexao = new MySqlConnection(conexaoString);
                conexao.Open();
                Console.WriteLine("Conexão aberta!");

                string sqlBuscar = "SELECT id, nome FROM pacientes ORDER BY preferencial DESC";
                MySqlCommand cmdBuscar = new MySqlCommand(sqlBuscar, conexao);

                MySqlDataReader reader = cmdBuscar.ExecuteReader();

                if (!reader.Read())
                {
                    Console.WriteLine("\nNenhum paciente na fila.\n");
                    return;
                }

                int id = Convert.ToInt32(reader["id"]);
                string nome = reader.GetString("nome");

                reader.Close();

                string sqlDel = "DELETE FROM pacientes WHERE id = @id";
                MySqlCommand cmdDel = new MySqlCommand(sqlDel, conexao);
                cmdDel.Parameters.AddWithValue("@id", id);
                cmdDel.ExecuteNonQuery();

                conexao.Close();

                Console.WriteLine($"\nPaciente atendido: {nome}\n");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Erro ao conectar: {ex.Message}");
            }
        }

        public void AlterarPaciente()
        {
            Console.Write("Nome do paciente: ");
            string nomeBusca = Console.ReadLine();

            try
            {
                MySqlConnection conexao = new MySqlConnection(conexaoString);
                conexao.Open();
                Console.WriteLine("Conexão aberta com sucesso!");

                string sqlBusca = "SELECT id FROM pacientes WHERE LOWER(nome)=LOWER(@n)";
                MySqlCommand cmdBusca = new MySqlCommand(sqlBusca, conexao);
                cmdBusca.Parameters.AddWithValue("@n", nomeBusca);

                MySqlDataReader reader = cmdBusca.ExecuteReader();

                if (!reader.Read())
                {
                    Console.WriteLine("\nPaciente não encontrado.\n");
                    return;
                }

                int id = Convert.ToInt32(reader["id"]);
                reader.Close();

                Console.Write("Novo nome: ");
                string novoNome = Console.ReadLine();

                Console.Write("Nova idade: ");
                int novaIdade = int.Parse(Console.ReadLine());

                Console.Write("Novo CPF: ");
                string novoCpf = Console.ReadLine();

                Console.Write("Preferencial (s/n): ");
                bool novoPref = Console.ReadLine().Trim().ToLower() == "s";

                string sqlAtualizar = "UPDATE pacientes SET nome=@n, idade=@i, cpf=@c, preferencial=@p WHERE id=@id";
                MySqlCommand cmdAlt = new MySqlCommand(sqlAtualizar, conexao);

                cmdAlt.Parameters.AddWithValue("@n", novoNome);
                cmdAlt.Parameters.AddWithValue("@i", novaIdade);
                cmdAlt.Parameters.AddWithValue("@c", novoCpf);
                cmdAlt.Parameters.AddWithValue("@p", novoPref);
                cmdAlt.Parameters.AddWithValue("@id", id);

                cmdAlt.ExecuteNonQuery();

                conexao.Close();

                Console.WriteLine("\nDados atualizados.\n");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Erro ao conectar: {ex.Message}");
            }
        }
    }
}

