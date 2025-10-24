using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleEscolar.Entities
{
    /// <summary>
    /// Modelo de dados de aluno
    /// </summary>
    public class Aluno : Pessoa
    {
        #region Propriedades

        public string Matricula { get; set; } = string.Empty;

        #endregion

        #region Composição

        public List<Turma>? Turmas { get; set; } 

        #endregion
    }
}
