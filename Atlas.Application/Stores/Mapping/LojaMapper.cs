using Atlas.Contracts.Stores.DataTransferObjects;
using Atlas.Contracts.Stores.Requests;
using Atlas.Domain.Stores.Entities;

namespace Atlas.Application.Stores.Mapping
{
    internal static class LojaMapper
    {
        public static Loja ToEntity(SalvarLojaRequest request, Loja currentEntity)
        {
            var entity = currentEntity ?? new Loja();

            entity.CodigoLoja = request.CodigoLoja;
            entity.NomeFantasia = request.NomeFantasia;
            entity.RazaoSocial = request.RazaoSocial;
            entity.Cnpj = request.Cnpj;
            entity.InscricaoEstadual = request.InscricaoEstadual;
            entity.Telefone = request.Telefone;
            entity.Email = request.Email;
            entity.Responsavel = request.Responsavel;
            entity.Endereco = request.Endereco;
            entity.Numero = request.Numero;
            entity.Complemento = request.Complemento;
            entity.Bairro = request.Bairro;
            entity.Cidade = request.Cidade;
            entity.Estado = request.Estado;
            entity.Cep = request.Cep;
            entity.Ativo = request.Ativo;

            return entity;
        }

        public static LojaDto ToDto(Loja entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new LojaDto
            {
                Id = entity.Id,
                CodigoLoja = entity.CodigoLoja,
                NomeFantasia = entity.NomeFantasia,
                RazaoSocial = entity.RazaoSocial,
                Cnpj = entity.Cnpj,
                InscricaoEstadual = entity.InscricaoEstadual,
                Telefone = entity.Telefone,
                Email = entity.Email,
                Responsavel = entity.Responsavel,
                Endereco = entity.Endereco,
                Numero = entity.Numero,
                Complemento = entity.Complemento,
                Bairro = entity.Bairro,
                Cidade = entity.Cidade,
                Estado = entity.Estado,
                Cep = entity.Cep,
                Ativo = entity.Ativo,
                DataCadastro = entity.DataCadastro,
                DataAtualizacao = entity.DataAtualizacao
            };
        }

        public static LojaListItemDto ToListItemDto(Loja entity)
        {
            return new LojaListItemDto
            {
                Id = entity.Id,
                CodigoLoja = entity.CodigoLoja,
                NomeFantasia = entity.NomeFantasia,
                Cidade = entity.Cidade,
                Estado = entity.Estado,
                Telefone = entity.Telefone,
                Ativo = entity.Ativo,
                DataAtualizacao = entity.DataAtualizacao
            };
        }
    }
}


