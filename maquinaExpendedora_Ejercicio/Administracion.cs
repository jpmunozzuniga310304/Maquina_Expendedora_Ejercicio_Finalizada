using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/// <summary>
/// Carrera Universitaria: Ingeniería Informática
/// Curso: Estructura de Datos (INFO-105)
/// Profesor: Alexander Benjamin Curling
/// Proyecto I: Maquina Expendedora
/// Estudiantes: José Pablo Muñoz Zúñiga, Michael Steven Mora Ceas y Eddy Josue Guadamuz Gonzalez
/// </summary>

namespace maquinaExpendedora_Ejercicio
{
    /// <summary>
    /// Esta clase representa el formulario de administración de la máquina expendedora.
    /// Tambien permite visualizar reportes y interectuar con la gentionn de todos los productos de la maquina expendedora.
    /// </summary>
    public partial class Administracion : Form
    {
        /// <summary>
        /// Es el contsructor de la clase Administracion.
        /// Se encarga de inicializar los componentes graficos del formulario.
        public Administracion()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Acto que se ejecuta hacer clic en el botón "button1".
        /// Tambien encagardo de generar un mensaje con el reporte general de la máquina expendedora.
        /// </summary>
        /// <param name="sender"></param> encagardo de recibir el objeto que genera el evento, en este caso el botón "button1".
        /// <param name="e"></param> es el argumento del evento, que contiene información adicional sobre el evento que se ha producido.
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Operaciones.Reporte());// linea que llama al metodo estatico Reporte de la clase Operaciones y muestra el resultado.
        }
        /// <summary>
        /// Este se ejecuta cuando se hace clic en el botón "Agregar".
        /// Se prococede a buscar el producto ingresado en el TextBox "Tproducto" y muestra su cantidad en la etiqueta "lcantidad".
        /// </summary>
        /// <param name="sender"></param> encargado de recibir el objeto que genera el evento, en este caso el botón "Agregar".
        /// <param name="e"></param> parte del argumento 
        private void Agregar_Click(object sender, EventArgs e)
        {
            lcantidad.Text = Operaciones.buscarProducto(Tproducto.Text);// se encarga de buscar el producto ingresado y tambien muestra su cantidad en la etiqueta 'lcantidad'.
        }


    }
}
