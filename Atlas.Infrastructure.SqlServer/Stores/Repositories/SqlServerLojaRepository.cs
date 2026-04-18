using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Atlas.Contracts.Stores.Enums;
using Atlas.Contracts.Stores.Repositories;
using Atlas.Contracts.Stores.Requests;
using Atlas.Domain.Stores.Entities;
using Atlas.Infrastructure.SqlServer.Data;

namespace Atlas.Infrastructure.SqlServer.Stores.Repositories
{
    public class SqlServerLojaRepository : ILojaRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public SqlServerLojaRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IList<Loja> ObterTodos(LojaFiltroRequest filtro)
        {
            var lojas = new List<Loja>();
            var request = filtro ?? new LojaFiltroRequest();

            using (var connection = _connectionFactory.CreateDatabaseConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT Id, CodigoLoja, NomeFantasia, RazaoSocial, Cnpj, InscricaoEstadual, Telefone, Email, Responsavel, Endereco, Numero, Complemento, Bairro, Cidade, Estado, Cep, Ativo, DataCadastro, DataAtualizacao " +
                    "FROM dbo.Stores " +
                    "WHERE (@TextoPesquisa IS NULL " +
                    "       OR CodigoLoja LIKE @TextoPesquisa " +
                    "       OR NomeFantasia LIKE @TextoPesquisa " +
                    "       OR RazaoSocial LIKE @TextoPesquisa " +
                    "       OR Cnpj LIKE @TextoPesquisa " +
                    "       OR Email LIKE @TextoPesquisa " +
                    "       OR Responsavel LIKE @TextoPesquisa " +
                    "       OR Cidade LIKE @TextoPesquisa) " +
                    "  AND (@Ativo IS NULL OR Ativo = @Ativo) " +
                    "ORDER BY NomeFantasia, CodigoLoja;";

                AddSearchParameter(command, request.TextoPesquisa);
                AddStatusParameter(command, request.Status);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lojas.Add(Map(reader));
                    }
                }
            }

            return lojas;
        }

        public Loja ObterPorId(int id)
        {
            using (var connection = _connectionFactory.CreateDatabaseConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT Id, CodigoLoja, NomeFantasia, RazaoSocial, Cnpj, InscricaoEstadual, Telefone, Email, Responsavel, Endereco, Numero, Complemento, Bairro, Cidade, Estado, Cep, Ativo, DataCadastro, DataAtualizacao " +
                    "FROM dbo.Stores WHERE Id = @Id;";
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return Map(reader);
                    }
                }
            }

            return null;
        }

        public bool ExisteCodigoLoja(string codigoLoja, int? lojaIdDesconsiderar)
        {
            using (var connection = _connectionFactory.CreateDatabaseConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT COUNT(1) FROM dbo.Stores WHERE CodigoLoja = @CodigoLoja AND (@LojaId IS NULL OR Id <> @LojaId);";
                command.Parameters.Add("@CodigoLoja", SqlDbType.NVarChar, 20).Value = codigoLoja;
                command.Parameters.Add("@LojaId", SqlDbType.Int).Value = lojaIdDesconsiderar.HasValue
                    ? (object)lojaIdDesconsiderar.Value
                    : DBNull.Value;

                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        public int Inserir(Loja loja)
        {
            using (var connection = _connectionFactory.CreateDatabaseConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "INSERT INTO dbo.Stores " +
                    "(CodigoLoja, NomeFantasia, RazaoSocial, Cnpj, InscricaoEstadual, Telefone, Email, Responsavel, Endereco, Numero, Complemento, Bairro, Cidade, Estado, Cep, Ativo, DataCadastro, DataAtualizacao) " +
                    "VALUES " +
                    "(@CodigoLoja, @NomeFantasia, @RazaoSocial, @Cnpj, @InscricaoEstadual, @Telefone, @Email, @Responsavel, @Endereco, @Numero, @Complemento, @Bairro, @Cidade, @Estado, @Cep, @Ativo, @DataCadastro, @DataAtualizacao); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);";

                AddParameters(command, loja);

                connection.Open();
                loja.Id = (int)command.ExecuteScalar();
                return loja.Id;
            }
        }

        public void Atualizar(Loja loja)
        {
            using (var connection = _connectionFactory.CreateDatabaseConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "UPDATE dbo.Stores SET " +
                    "CodigoLoja = @CodigoLoja, " +
                    "NomeFantasia = @NomeFantasia, " +
                    "RazaoSocial = @RazaoSocial, " +
                    "Cnpj = @Cnpj, " +
                    "InscricaoEstadual = @InscricaoEstadual, " +
                    "Telefone = @Telefone, " +
                    "Email = @Email, " +
                    "Responsavel = @Responsavel, " +
                    "Endereco = @Endereco, " +
                    "Numero = @Numero, " +
                    "Complemento = @Complemento, " +
                    "Bairro = @Bairro, " +
                    "Cidade = @Cidade, " +
                    "Estado = @Estado, " +
                    "Cep = @Cep, " +
                    "Ativo = @Ativo, " +
                    "DataAtualizacao = @DataAtualizacao " +
                    "WHERE Id = @Id;";

                AddParameters(command, loja);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = loja.Id;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var connection = _connectionFactory.CreateDatabaseConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM dbo.Stores WHERE Id = @Id;";
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void AddSearchParameter(SqlCommand command, string textoPesquisa)
        {
            var search = string.IsNullOrWhiteSpace(textoPesquisa) ? null : "%" + textoPesquisa.Trim() + "%";
            command.Parameters.Add("@TextoPesquisa", SqlDbType.NVarChar, 200).Value = search ?? (object)DBNull.Value;
        }

        private static void AddStatusParameter(SqlCommand command, StatusLojaFiltro status)
        {
            if (status == StatusLojaFiltro.Ativos)
            {
                command.Parameters.Add("@Ativo", SqlDbType.Bit).Value = true;
                return;
            }

            if (status == StatusLojaFiltro.Inativos)
            {
                command.Parameters.Add("@Ativo", SqlDbType.Bit).Value = false;
                return;
            }

            command.Parameters.Add("@Ativo", SqlDbType.Bit).Value = DBNull.Value;
        }

        private static void AddParameters(SqlCommand command, Loja loja)
        {
            AddNullableNVarChar(command, "@CodigoLoja", 20, loja.CodigoLoja);
            AddNullableNVarChar(command, "@NomeFantasia", 150, loja.NomeFantasia);
            AddNullableNVarChar(command, "@RazaoSocial", 150, loja.RazaoSocial);
            AddNullableNVarChar(command, "@Cnpj", 18, loja.Cnpj);
            AddNullableNVarChar(command, "@InscricaoEstadual", 30, loja.InscricaoEstadual);
            AddNullableNVarChar(command, "@Telefone", 20, loja.Telefone);
            AddNullableNVarChar(command, "@Email", 150, loja.Email);
            AddNullableNVarChar(command, "@Responsavel", 100, loja.Responsavel);
            AddNullableNVarChar(command, "@Endereco", 150, loja.Endereco);
            AddNullableNVarChar(command, "@Numero", 20, loja.Numero);
            AddNullableNVarChar(command, "@Complemento", 100, loja.Complemento);
            AddNullableNVarChar(command, "@Bairro", 80, loja.Bairro);
            AddNullableNVarChar(command, "@Cidade", 80, loja.Cidade);
            AddNullableNVarChar(command, "@Estado", 20, loja.Estado);
            AddNullableNVarChar(command, "@Cep", 12, loja.Cep);
            command.Parameters.Add("@Ativo", SqlDbType.Bit).Value = loja.Ativo;
            command.Parameters.Add("@DataCadastro", SqlDbType.DateTime2).Value = loja.DataCadastro;
            command.Parameters.Add("@DataAtualizacao", SqlDbType.DateTime2).Value = loja.DataAtualizacao;
        }

        private static void AddNullableNVarChar(SqlCommand command, string parameterName, int size, string value)
        {
            command.Parameters.Add(parameterName, SqlDbType.NVarChar, size).Value =
                string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value;
        }

        private static Loja Map(IDataRecord record)
        {
            return new Loja
            {
                Id = record.GetInt32(record.GetOrdinal("Id")),
                CodigoLoja = ReadString(record, "CodigoLoja"),
                NomeFantasia = ReadString(record, "NomeFantasia"),
                RazaoSocial = ReadString(record, "RazaoSocial"),
                Cnpj = ReadString(record, "Cnpj"),
                InscricaoEstadual = ReadString(record, "InscricaoEstadual"),
                Telefone = ReadString(record, "Telefone"),
                Email = ReadString(record, "Email"),
                Responsavel = ReadString(record, "Responsavel"),
                Endereco = ReadString(record, "Endereco"),
                Numero = ReadString(record, "Numero"),
                Complemento = ReadString(record, "Complemento"),
                Bairro = ReadString(record, "Bairro"),
                Cidade = ReadString(record, "Cidade"),
                Estado = ReadString(record, "Estado"),
                Cep = ReadString(record, "Cep"),
                Ativo = record.GetBoolean(record.GetOrdinal("Ativo")),
                DataCadastro = record.GetDateTime(record.GetOrdinal("DataCadastro")),
                DataAtualizacao = record.GetDateTime(record.GetOrdinal("DataAtualizacao"))
            };
        }

        private static string ReadString(IDataRecord record, string fieldName)
        {
            var ordinal = record.GetOrdinal(fieldName);
            return record.IsDBNull(ordinal) ? null : record.GetString(ordinal);
        }
    }
}


