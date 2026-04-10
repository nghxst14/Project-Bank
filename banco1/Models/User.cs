using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banco1.Models
{
    public class User
    {
        private string nome;

        public User(string nome)
        {
            this.nome = nome;
        }

        public string GetNome()
        {
            return nome;
        }
    }
}
