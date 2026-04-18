using System.Collections.Generic;
using System.Net.Mail;
using Atlas.Contracts.Stores.Requests;
using Atlas.Domain.Stores.Validation;

namespace Atlas.Application.Stores.Validation
{
    internal static class LojaValidator
    {
        public static IList<string> Validate(SalvarLojaRequest request)
        {
            var errors = new List<string>();

            if (request == null)
            {
                errors.Add("Os dados da loja nao foram informados.");
                return errors;
            }

            var normalized = Normalize(request);

            ValidateRequired(normalized.CodigoLoja, "O Codigo da Loja e obrigatorio.", errors);
            ValidateRequired(normalized.NomeFantasia, "O Nome Fantasia e obrigatorio.", errors);

            ValidateLength(normalized.CodigoLoja, LojaFieldLengths.CodigoLoja, "O Codigo da Loja excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.NomeFantasia, LojaFieldLengths.NomeFantasia, "O Nome Fantasia excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.RazaoSocial, LojaFieldLengths.RazaoSocial, "A Razao Social excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Cnpj, LojaFieldLengths.Cnpj, "O CNPJ excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.InscricaoEstadual, LojaFieldLengths.InscricaoEstadual, "A Inscricao Estadual excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Telefone, LojaFieldLengths.Telefone, "O Telefone excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Email, LojaFieldLengths.Email, "O Email excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Responsavel, LojaFieldLengths.Responsavel, "O Responsavel excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Endereco, LojaFieldLengths.Endereco, "O Endereco excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Numero, LojaFieldLengths.Numero, "O Numero excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Complemento, LojaFieldLengths.Complemento, "O Complemento excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Bairro, LojaFieldLengths.Bairro, "O Bairro excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Cidade, LojaFieldLengths.Cidade, "A Cidade excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Estado, LojaFieldLengths.Estado, "O Estado/UF excede o tamanho maximo permitido.", errors);
            ValidateLength(normalized.Cep, LojaFieldLengths.Cep, "O CEP excede o tamanho maximo permitido.", errors);

            if (!string.IsNullOrWhiteSpace(normalized.Email) && !IsValidEmail(normalized.Email))
            {
                errors.Add("O Email informado nao possui um formato valido.");
            }

            return errors;
        }

        public static SalvarLojaRequest Normalize(SalvarLojaRequest request)
        {
            if (request == null)
            {
                return null;
            }

            return new SalvarLojaRequest
            {
                Id = request.Id,
                CodigoLoja = NormalizeText(request.CodigoLoja),
                NomeFantasia = NormalizeText(request.NomeFantasia),
                RazaoSocial = NormalizeText(request.RazaoSocial),
                Cnpj = NormalizeText(request.Cnpj),
                InscricaoEstadual = NormalizeText(request.InscricaoEstadual),
                Telefone = NormalizeText(request.Telefone),
                Email = NormalizeText(request.Email),
                Responsavel = NormalizeText(request.Responsavel),
                Endereco = NormalizeText(request.Endereco),
                Numero = NormalizeText(request.Numero),
                Complemento = NormalizeText(request.Complemento),
                Bairro = NormalizeText(request.Bairro),
                Cidade = NormalizeText(request.Cidade),
                Estado = NormalizeText(request.Estado),
                Cep = NormalizeText(request.Cep),
                Ativo = request.Ativo
            };
        }

        private static string NormalizeText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Trim();
        }

        private static void ValidateRequired(string value, string message, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                errors.Add(message);
            }
        }

        private static void ValidateLength(string value, int maxLength, string message, ICollection<string> errors)
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length > maxLength)
            {
                errors.Add(message);
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var address = new MailAddress(email);
                return address.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}



