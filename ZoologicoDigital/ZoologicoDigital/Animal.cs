using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ZoologicoDigital
{
    internal class Animal
    {
        [DataContract]
        [KnownType(typeof(Mamifero))]
        [KnownType(typeof(Ave))]
        internal class Animal1
        {
            [DataMember]
            public string Nome { get; set; }

            public virtual string ExibirInfo()
            {
                return $"Nome: {Nome}";

            }
        }
    }
}
