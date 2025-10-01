using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ZoologicoDigital
{
    internal class Ave : Animal
    {

            public override string ExibirInfo()
            {
                string palavras = string.Join(", ", VocabularioConhecido);
                return base.ExibirInfo() + $", Vocabulário: {palavras}";
            }
        internal string ExibirInfo()
        {
            throw new NotImplementedException();
        }

        [DataContract]
        [KnownType(typeof(Papagaio))]
        internal class Ave1: Animal
        {
            [DataMember]
            public bool PodeVoar { get; set; }

            public override string ExibirInfo()
            {
                return base.ExibirInfo() + $", Pode Voar: {PodeVoar}";
            }

        }
    }
}
