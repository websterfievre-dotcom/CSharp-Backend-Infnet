using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support
{
    public class Endereco
    {
        public Endereco()
        {

        }

        public string Logradouro { get; set; } = string.Empty;

        public string TipoLogradouro { get; set; } = string.Empty;

        public string Bairro { get; set; } = string.Empty;

        public string Cidade { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

    }
}
