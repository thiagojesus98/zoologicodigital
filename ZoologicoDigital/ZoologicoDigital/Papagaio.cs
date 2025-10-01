using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace ZoologicoDigital
{
    // Classe base com método virtual
    public class ave1
    {
        public virtual string ExibirInfo()
        {
            return "Informações da ave";
        }
    }

    internal class Papagaio : Ave
    {
        [DataContract]
        internal class Papagaio1 : Ave
        {
            [DataMember]
            public List<string> VocabularioConhecido { get; set; } = new List<string>();

            public Papagaio1() { }

            public Papagaio1(List<string> vocabulario)
            {
                VocabularioConhecido = vocabulario;
            }
        }
    }
}