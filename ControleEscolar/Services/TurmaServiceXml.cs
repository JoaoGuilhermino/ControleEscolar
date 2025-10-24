using ControleEscolar.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ControleEscolar.Services
{
    /// <summary>
    /// Classe para exportar dados de turma
    /// </summary>
    public class TurmaServiceXml : ITurmaService
    {
        public void Exportar(Turma turma)
        {
            //Preparando para exportar um arquivo XML que deverá
            //conter todos os campos (estrutura) da classe Turma
            var xml = new XmlSerializer(typeof(Turma));

            //Criando um arquivo XML na máquina local
            using (var streamWriter = new StreamWriter($"c:\\temp\\turma_{turma.Id}.xml"))
            {
                //Gravar os dados no arquivo
                xml.Serialize(streamWriter, turma);
            }
        }
    }
}



