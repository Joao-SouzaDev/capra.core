using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace capra.core.domain.Entities
{
    public class Adocao
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int AnimalId { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataConclusao { get; set; }
        public bool Status {  get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Animal Animal { get;set; }


    }
}
