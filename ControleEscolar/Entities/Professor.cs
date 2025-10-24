using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleEscolar.Entities
{
    /// <summary>
    /// Modelo de dados de professor
    /// </summary>
    public class Professor : Pessoa
    {
        #region Propriedades

        public string Disciplina { get; set; } = string.Empty;

        #endregion
    }
}
