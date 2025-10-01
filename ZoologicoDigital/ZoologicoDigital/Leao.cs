using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.Serialization;


namespace ZoologicoDigital
{
    internal class Leao : Mamifero
    {
        [DataContract]
        internal class Leao1
        {
            [DataMember]
            public string Nome { get; set; }

            [DataMember]
            public string TempoDeGestacao;

            [DataMember]
            public string TamanhoDaJuba { get; set; }

            public Leao1(string pNome, string pTempoDeGestacao, string pTamanhoDaJuba)
            {
                Nome = pNome;
                TempoDeGestacao = pTempoDeGestacao;
                TamanhoDaJuba = pTamanhoDaJuba;
            }

            public Leao1() { }
        }
    }
}