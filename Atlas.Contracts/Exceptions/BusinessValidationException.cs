using System;
using System.Collections.Generic;
using System.Linq;

namespace Atlas.Contracts.Exceptions
{
    public class BusinessValidationException : Exception
    {
        public BusinessValidationException(IEnumerable<string> errors)
            : base(BuildMessage(errors))
        {
            Errors = new List<string>(errors ?? Enumerable.Empty<string>());
        }

        public IList<string> Errors { get; private set; }

        private static string BuildMessage(IEnumerable<string> errors)
        {
            var items = new List<string>(errors ?? Enumerable.Empty<string>());
            if (items.Count == 0)
            {
                return "Foram encontrados erros de validacao.";
            }

            return string.Join(Environment.NewLine, items.ToArray());
        }
    }
}


