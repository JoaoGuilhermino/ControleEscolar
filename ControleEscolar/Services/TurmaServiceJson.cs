using ControleEscolar.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ControleEscolar.Services
{
    /// <summary>
    ///  Classe para exportar dados de turma
    /// </summary>
    public class TurmaServiceJson : ITurmaService
    {
        public void Exportar(Turma turma)
        {
            //Serializando os dados da turma para o formato JSON
            var json = JsonSerializer.Serialize(turma);

            using (var streamWriter = new StreamWriter($"c:\\temp\\turma_{turma.Id}.json"))
            {
                streamWriter.Write(json);
            }
        }
    }
}



