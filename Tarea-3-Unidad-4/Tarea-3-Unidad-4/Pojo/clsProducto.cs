using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_3_Unidad_4.Pojo
{
    public class clsProducto
    {
        public clsProducto(string codigoBar, string nombre, string descripcion, decimal precio,
            int existencia, string categoria) { 
            
            this.codigoBar=codigoBar;
            this.nombre=nombre;
            this.descripcion=descripcion;
            this.precio=precio;
            this.existencia=existencia;
            this.categoria=categoria;  
        }

        public clsProducto() { }

        public string codigoBar {  get; set; }
        public DateTime fecha_cad { get; set; }
        public string nombre { get; set; }
        public string descripcion {  get; set; }
        public decimal precio { get; set; }
        public int existencia { get; set; }
        public string categoria { get; set;}

        public bool descontinuado { get; set; }


        public override bool Equals(object obj)
        {
            if (obj is clsProducto otro)
            {
                return this.codigoBar == otro.codigoBar;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return codigoBar?.GetHashCode() ?? 0;
        }


    }
}
