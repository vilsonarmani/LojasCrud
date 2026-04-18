using System;
using System.Collections.Generic;
using Atlas.Application.Stores.Services;
using Atlas.Contracts.Exceptions;
using Atlas.Contracts.Stores.Requests;
using Atlas.Tests.Stores.Fakes;

namespace Atlas.Tests.Stores
{
    internal static class Program
    {
        private static int Main()
        {
            var failures = new List<string>();

            RunTest("Inicializar chama o inicializador", TestInitializer, failures);
            RunTest("Nao grava loja sem campos obrigatorios", TestRequiredFieldsValidation, failures);
            RunTest("Nao grava email invalido", TestInvalidEmailValidation, failures);
            RunTest("Nao permite codigo duplicado", TestDuplicateCodeValidation, failures);
            RunTest("Insere, edita, filtra e exclui com sucesso", TestCrudFlow, failures);

            if (failures.Count == 0)
            {
                Console.WriteLine("Todos os testes passaram.");
                return 0;
            }

            Console.WriteLine("Falhas encontradas:");
            foreach (var failure in failures)
            {
                Console.WriteLine("- " + failure);
            }

            return 1;
        }

        private static void TestInitializer()
        {
            var repository = new InMemoryLojaRepository();
            var initializer = new FakeDatabaseInitializer();
            var service = new LojaAppService(repository, initializer);

            service.Inicializar();

            Assert(initializer.Initialized, "O inicializador nao foi chamado.");
        }

        private static void TestRequiredFieldsValidation()
        {
            var service = CreateService();

            AssertThrowsValidation(
                () => service.Salvar(new SalvarLojaRequest { CodigoLoja = "", NomeFantasia = "" }),
                "O Codigo da Loja e obrigatorio.");
        }

        private static void TestInvalidEmailValidation()
        {
            var service = CreateService();

            AssertThrowsValidation(
                () => service.Salvar(new SalvarLojaRequest { CodigoLoja = "A001", NomeFantasia = "Loja A", Email = "email-invalido" }),
                "O Email informado nao possui um formato valido.");
        }

        private static void TestDuplicateCodeValidation()
        {
            var service = CreateService();
            service.Salvar(new SalvarLojaRequest { CodigoLoja = "DUP01", NomeFantasia = "Loja 1", Ativo = true });

            AssertThrowsValidation(
                () => service.Salvar(new SalvarLojaRequest { CodigoLoja = "DUP01", NomeFantasia = "Loja 2", Ativo = true }),
                "O Codigo da Loja informado ja existe.");
        }

        private static void TestCrudFlow()
        {
            var service = CreateService();
            var id = service.Salvar(new SalvarLojaRequest
            {
                CodigoLoja = "CRUD01",
                NomeFantasia = "Loja Teste",
                Cidade = "Braga",
                Estado = "BR",
                Telefone = "9999-1111",
                Ativo = true
            });

            var inserted = service.ObterPorId(id);
            Assert(inserted != null && inserted.CodigoLoja == "CRUD01", "A loja nao foi inserida corretamente.");

            service.Salvar(new SalvarLojaRequest
            {
                Id = id,
                CodigoLoja = "CRUD01",
                NomeFantasia = "Loja Teste Editada",
                Cidade = "Porto",
                Estado = "PT",
                Telefone = "9999-2222",
                Ativo = false
            });

            var updated = service.ObterPorId(id);
            Assert(updated != null && updated.NomeFantasia == "Loja Teste Editada" && updated.Cidade == "Porto" && !updated.Ativo,
                "A loja nao foi atualizada corretamente.");

            var filtered = service.Listar(new LojaFiltroRequest { TextoPesquisa = "Editada" });
            Assert(filtered.Count == 1 && filtered[0].Id == id, "A pesquisa nao retornou a loja esperada.");

            service.Excluir(id);
            Assert(service.ObterPorId(id) == null, "A loja nao foi excluida.");
        }

        private static LojaAppService CreateService()
        {
            return new LojaAppService(new InMemoryLojaRepository(), new FakeDatabaseInitializer());
        }

        private static void RunTest(string name, Action test, ICollection<string> failures)
        {
            try
            {
                test();
                Console.WriteLine("[OK] " + name);
            }
            catch (Exception ex)
            {
                failures.Add(name + ": " + ex.Message);
                Console.WriteLine("[FAIL] " + name + ": " + ex.Message);
            }
        }

        private static void AssertThrowsValidation(Action action, string expectedMessage)
        {
            try
            {
                action();
                throw new InvalidOperationException("Era esperada uma excecao de validacao.");
            }
            catch (BusinessValidationException ex)
            {
                Assert(ex.Message.IndexOf(expectedMessage, StringComparison.OrdinalIgnoreCase) >= 0,
                    "A mensagem de validacao esperada nao foi encontrada.");
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }
    }
}




