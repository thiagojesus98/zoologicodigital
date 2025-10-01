using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ZoologicoDigital.Leao;
using System.Xml;
using System.Runtime.Serialization;

namespace ZoologicoDigital
{
    [DataContract]
    public class Leao1
    {
        [DataMember]
        public string Nome { get; set; }

        [DataMember]
        public string Idade { get; set; }

        [DataMember]
        public string Porte { get; set; }

        public Leao1(string nome, string idade, string porte)
        {
            Nome = nome;
            Idade = idade;
            Porte = porte;
        }

        public Leao1() { }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Leao1 meuLeao = new Leao1("Simba", "4", "Grande");
            Leao1 meuLeaoDesserializado;

            DataContractSerializer serializador = new DataContractSerializer(typeof(Leao1));

            // Serialização
            XmlWriterSettings xmlConfig = new XmlWriterSettings { Indent = true };
            StringBuilder construtorDeString = new StringBuilder();
            XmlWriter escritorXML = XmlWriter.Create(construtorDeString, xmlConfig);
            serializador.WriteObject(escritorXML, meuLeao);
            escritorXML.Flush();
            escritorXML.Close();

            string objetoSerializado = construtorDeString.ToString();

            // Salvando o arquivo XML
            string caminhoDoArquivoXML = "Leao.xml";
            File.WriteAllText(caminhoDoArquivoXML, objetoSerializado);

            // Desserialização
            string conteudoDoObjetoSerializado = File.ReadAllText(caminhoDoArquivoXML);
            StringReader leitorDeString = new StringReader(conteudoDoObjetoSerializado);
            XmlReader leitorXML = XmlReader.Create(leitorDeString);
            meuLeaoDesserializado = (Leao1)serializador.ReadObject(leitorXML);
            leitorXML.Close();
            leitorDeString.Close();

            // Exibindo os dados do leão desserializado
            Console.WriteLine("Nome: " + meuLeaoDesserializado.Nome);
            Console.WriteLine("Idade: " + meuLeaoDesserializado.Idade);
            Console.WriteLine("Porte: " + meuLeaoDesserializado.Porte);
        }
    }
}