using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleEscolar.Entities
{
    /// <summary>
    /// Modelo de dados de turma
    /// </summary>
    public class Turma
    {
        #region Propriedades

        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }

        #endregion

        #region Composições

        public Professor Professor { get; set; } = new();
        public List<Aluno> Alunos { get; set; } = new();

        #endregion
    }
}
