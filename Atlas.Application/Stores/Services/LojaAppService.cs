using System.Collections.Generic;
using System.Linq;
using Atlas.Application.Stores.Mapping;
using Atlas.Application.Stores.Validation;
using Atlas.Contracts.Stores.DataTransferObjects;
using Atlas.Contracts.Exceptions;
using Atlas.Contracts.Infrastructure;
using Atlas.Contracts.Stores.Repositories;
using Atlas.Contracts.Stores.Requests;
using Atlas.Contracts.Stores.Services;

namespace Atlas.Application.Stores.Services
{
    public class LojaAppService : ILojaAppService
    {
        private readonly ILojaRepository _lojaRepository;
        private readonly IDatabaseInitializer _databaseInitializer;

        public LojaAppService(ILojaRepository lojaRepository, IDatabaseInitializer databaseInitializer)
        {
            _lojaRepository = lojaRepository;
            _databaseInitializer = databaseInitializer;
        }

        public void Inicializar()
        {
            _databaseInitializer.Initialize();
        }

        public IList<LojaListItemDto> Listar(LojaFiltroRequest filtro)
        {
            var entities = _lojaRepository.ObterTodos(filtro ?? new LojaFiltroRequest());
            return entities.Select(LojaMapper.ToListItemDto).ToList();
        }

        public LojaDto ObterPorId(int id)
        {
            return LojaMapper.ToDto(_lojaRepository.ObterPorId(id));
        }

        public int Salvar(SalvarLojaRequest request)
        {
            var errors = LojaValidator.Validate(request);
            if (errors.Count > 0)
            {
                throw new BusinessValidationException(errors);
            }

            var normalizedRequest = LojaValidator.Normalize(request);
            var lojaId = normalizedRequest.Id > 0 ? (int?)normalizedRequest.Id : null;

            if (_lojaRepository.ExisteCodigoLoja(normalizedRequest.CodigoLoja, lojaId))
            {
                throw new BusinessValidationException(new[] { "O Codigo da Loja informado ja existe." });
            }

            if (normalizedRequest.Id <= 0)
            {
                var entity = LojaMapper.ToEntity(normalizedRequest, null);
                entity.DataCadastro = System.DateTime.Now;
                entity.DataAtualizacao = System.DateTime.Now;
                return _lojaRepository.Inserir(entity);
            }

            var currentEntity = _lojaRepository.ObterPorId(normalizedRequest.Id);
            if (currentEntity == null)
            {
                throw new BusinessValidationException(new[] { "A loja selecionada nao foi encontrada para edicao." });
            }

            var updatedEntity = LojaMapper.ToEntity(normalizedRequest, currentEntity);
            updatedEntity.DataCadastro = currentEntity.DataCadastro;
            updatedEntity.DataAtualizacao = System.DateTime.Now;

            _lojaRepository.Atualizar(updatedEntity);
            return updatedEntity.Id;
        }

        public void Excluir(int id)
        {
            if (_lojaRepository.ObterPorId(id) == null)
            {
                throw new BusinessValidationException(new[] { "A loja selecionada nao foi encontrada para exclusao." });
            }

            _lojaRepository.Excluir(id);
        }
    }
}



