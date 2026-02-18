using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MantenimientoDeAviones.Model
{
    [Table("Avion")]
    public class Avion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Identificación es requerido")]
        public string Identificacion { get; set; }
        [Required(ErrorMessage = "El campo Nombre es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo Apellidos es requerido")]
        public string Modelo { get; set; }
        public Estado Estado { get; set; }
    }
}
