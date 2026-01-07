using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Model
{
    public class ServiceResponse <T>
    {
        public T? Dados { get; set; }

        public string mensagem { get; set; } = string.Empty;

        public bool Sucesso { get; set; } = true;

    }
}
