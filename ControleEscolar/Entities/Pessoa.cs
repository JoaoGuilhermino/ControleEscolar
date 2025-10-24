using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleEscolar.Entities
{
    /// <summary>
    /// Modelo de dados de pessoa
    /// </summary>
    public class Pessoa
    {
        #region Propriedades

        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;

        #endregion
    }
}
