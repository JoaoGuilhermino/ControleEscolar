using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControleEscolar.Entities;

namespace ControleEscolar.Services
{
    public interface ITurmaService
    {
        #region Metodos Abstratos

        public void Exportar(Turma turma);

        #endregion
    }
}
