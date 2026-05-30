using CadParcial2Edc;
using ClnParcial2Edc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClnParcial2Edc
{
    public class CategoriaProgramaCln
    {
        public static List<CategoriaPrograma> listar()
        {
            using (var context = new Parcial2EdcEntities())
            {
                return context.CategoriaPrograma
                    .Where(x => x.estadoRegistro == 1)
                    .OrderBy(x => x.nombre)
                    .ToList();
            }
        }
    }
}
