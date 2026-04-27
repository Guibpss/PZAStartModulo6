using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace PZAStartExercicios
{
    public class Tarefa
    {
        public int Id { get; set; }

        public string Descricao {  get; set; }

        public bool Concluida { get; set; }

        public void MarcarComoConcluida() 
        {
            Concluida = true;
        }

        public override string ToString()
        {
            string status = Concluida ? "Concluída" : "Pendente";
            return $"{Id} - {Descricao} - {status}";
        }



    }
}
