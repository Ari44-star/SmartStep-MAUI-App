using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartStepApp.Models;

namespace SmartStepApp.ViewModels
{
    public class AlertaViewModel
    {
        public Alerta AlertaActual { get; set; }

        public AlertaViewModel()
        {
            // Datos simulados para la Actividad 2
            AlertaActual = new Alerta
            {
                Titulo = "OBSTÁCULO DETECTADO",
                Estado = "Distancia crítica: 10cm",
                ColorHex = "#FF5F1F" // El naranja de tu diseño en Figma
            };
        }
    }
}
