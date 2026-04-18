using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.Contracts.Stores.Enums;
using Atlas.Contracts.Stores.Repositories;
using Atlas.Contracts.Stores.Requests;
using Atlas.Domain.Stores.Entities;

namespace Atlas.Tests.Stores.Fakes
{
    internal class InMemoryLojaRepository : ILojaRepository
    {
        private readonly List<Loja> _items = new List<Loja>();
        private int _nextId = 1;

        public IList<Loja> ObterTodos(LojaFiltroRequest filtro)
        {
            IEnumerable<Loja> query = _items;
            var request = filtro ?? new LojaFiltroRequest();

            if (!string.IsNullOrWhiteSpace(request.TextoPesquisa))
            {
                var text = request.TextoPesquisa.Trim();
                query = query.Where(x =>
                    Contains(x.CodigoLoja, text) ||
                    Contains(x.NomeFantasia, text) ||
                    Contains(x.RazaoSocial, text) ||
                    Contains(x.Cidade, text));
            }

            if (request.Status == StatusLojaFiltro.Ativos)
            {
                query = query.Where(x => x.Ativo);
            }
            else if (request.Status == StatusLojaFiltro.Inativos)
            {
                query = query.Where(x => !x.Ativo);
            }

            return query
                .OrderBy(x => x.NomeFantasia)
                .ThenBy(x => x.CodigoLoja)
                .Select(Clone)
                .ToList();
        }

        public Loja ObterPorId(int id)
        {
            var entity = _items.FirstOrDefault(x => x.Id == id);
            return entity == null ? null : Clone(entity);
        }

        public bool ExisteCodigoLoja(string codigoLoja, int? lojaIdDesconsiderar)
        {
            return _items.Any(x =>
                string.Equals(x.CodigoLoja, codigoLoja, StringComparison.OrdinalIgnoreCase) &&
                (!lojaIdDesconsiderar.HasValue || x.Id != lojaIdDesconsiderar.Value));
        }

        public int Inserir(Loja loja)
        {
            loja.Id = _nextId++;
            _items.Add(Clone(loja));
            return loja.Id;
        }

        public void Atualizar(Loja loja)
        {
            var current = _items.First(x => x.Id == loja.Id);
            _items.Remove(current);
            _items.Add(Clone(loja));
        }

        public void Excluir(int id)
        {
            var current = _items.FirstOrDefault(x => x.Id == id);
            if (current != null)
            {
                _items.Remove(current);
            }
        }

        private static bool Contains(string source, string value)
        {
            return !string.IsNullOrWhiteSpace(source) &&
                   source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static Loja Clone(Loja loja)
        {
            return new Loja
            {
                Id = loja.Id,
                CodigoLoja = loja.CodigoLoja,
                NomeFantasia = loja.NomeFantasia,
                RazaoSocial = loja.RazaoSocial,
                Cnpj = loja.Cnpj,
                InscricaoEstadual = loja.InscricaoEstadual,
                Telefone = loja.Telefone,
                Email = loja.Email,
                Responsavel = loja.Responsavel,
                Endereco = loja.Endereco,
                Numero = loja.Numero,
                Complemento = loja.Complemento,
                Bairro = loja.Bairro,
                Cidade = loja.Cidade,
                Estado = loja.Estado,
                Cep = loja.Cep,
                Ativo = loja.Ativo,
                DataCadastro = loja.DataCadastro,
                DataAtualizacao = loja.DataAtualizacao
            };
        }
    }
}


