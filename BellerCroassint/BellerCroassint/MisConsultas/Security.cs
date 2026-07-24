using System;
using System.Collections.Generic;
using System.Text;

namespace MisConsultas
{
    public class Security
    {
        public string IdSecurity {  get; set; }

        public string IdUser { get; set; }

        public string IdQuestion { get; set; }

        public string? AnswerHash { get; set; }

    }
}
