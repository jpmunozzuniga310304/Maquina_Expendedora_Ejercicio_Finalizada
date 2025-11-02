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
    /// Este es el formulario principal de la aplicación de la máquina expendedora.
    /// Formulario principal donde esta la interfaz principal donde el usuario puede realizar
    /// * Viasualizar los productos disponibles con las imágenes correspondientes.
    /// * Ingresar el código del producto y el monto para realizar una compra.
    /// * Puede obsevar un reporte de las compras realizadas y uno general.
    /// * También permite la administración de los productos disponibles en la máquina expendedora.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Es la instancia de la clase Operaciones que maneja la lógica de la máquina expendedora.
        /// Contienen el funcionamiento interno de la máquina expendedora (compra, reporte, gestión de productos, etc.).
        Operaciones op = new Operaciones(); // instancia de la clase operaciones
        public Form1()// es el contructor principal del formulario Form1, encagardo de inicializar los componentes graficos del formulario.
        {
            InitializeComponent();
        }
        /// <summary>
        /// Encargado de ejecutar el formulario principal.
        /// Este asignda imagenes a cada boton del producto y representa los articulos disponibles en la máquina expendedora.
        /// Cada imagen se carga desde una ruta especifica en el sistema de archivos 'Imagenes'.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            //Parte encargada de cargar las imagenes de los productos en los botones correspondientes.
            Image imagen1 = Image.FromFile(@"Imagenes\galletas_de_mantequilla_con_chocolate_55286_orig.jpg");
            bproducto1.Image = imagen1;
            bproducto1.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen2 = Image.FromFile(@"Imagenes\Imagen2.jpg");
            bproducto2.Image = imagen2;
            bproducto2.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen3 = Image.FromFile(@"Imagenes\Imagen3.jpg");
            bproducto3.Image = imagen3;
            bproducto3.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen4 = Image.FromFile(@"Imagenes\Imagen4.png");
            bproducto4.Image = imagen4;
            bproducto4.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen5 = Image.FromFile(@"Imagenes\Imagen5.jpg");
            bproducto5.Image = imagen5;
            bproducto5.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen6 = Image.FromFile(@"Imagenes\Imagen6.jpg");
            bproducto6.Image = imagen6;
            bproducto6.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen7 = Image.FromFile(@"Imagenes\Imagen7.jpg");
            bproducto7.Image = imagen7;
            bproducto7.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen8 = Image.FromFile(@"Imagenes\Imagen8.jpg");
            bproducto8.Image = imagen8;
            bproducto8.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen9 = Image.FromFile(@"Imagenes\Imagen9.jpg");
            bproducto9.Image = imagen9;
            bproducto9.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen10 = Image.FromFile(@"Imagenes\Imagen11.jpg");
            bproducto10.Image = imagen10;
            bproducto10.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen11 = Image.FromFile(@"Imagenes\Imagen12.jpg");
            bproducto11.Image = imagen11;
            bproducto11.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen12 = Image.FromFile(@"Imagenes\Imagen13.jpg");
            bproducto12.Image = imagen12;
            bproducto12.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen13 = Image.FromFile(@"Imagenes\Imagen14.jpg");
            bproducto13.Image = imagen13;
            bproducto13.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen14 = Image.FromFile(@"Imagenes\Imagen15.jpg");
            bproducto14.Image = imagen14;
            bproducto14.BackgroundImageLayout = ImageLayout.Stretch;

            Image imagen15 = Image.FromFile(@"Imagenes\Imagen17.jpg");
            bproducto15.Image = imagen15;
            bproducto15.BackgroundImageLayout = ImageLayout.Zoom;

            Image imagen16 = Image.FromFile(@"Imagenes\Imagen16.jpg");
            bproducto16.Image = imagen16;
            bproducto16.BackgroundImageLayout = ImageLayout.Stretch;

        }
        // Son metodos que se generan automaticamnete por el diseñador.
        
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bproducto1_Click(object sender, EventArgs e)
        {
        }

        private void button5_Click(object sender, EventArgs e)
        {
        }

        private void bproducto2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// Botom de compra
        /// Es encargado que permite al usuario ingresar el código del producto y el monto.
        /// Permite llamar al metodo "comprarProducto" de la clase Operaciones para procesar la compra.
        /// Luego muestra el resultado de la compra en la etiqueta "label1".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = Operaciones.comprarProducto(Tcodigo.Text, Tmonto.Text);
        }
        /// <summary>
        /// Boton que muestra el reporte general de la máquina expendedora.
        /// Encargado de mostrar informacion como el inventario actual, las ventas realizadas y otros datos relevantes.
        /// Se puede realizar gracias al metodo estatico "Reporte" de la clase Operaciones.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Operaciones.Reporte());
        }
        /// <summary>
        /// Menu de "Ingresar Productos"
        /// Encargado de abrir el formulario de administración de productos, de donde se puede agregar, eliminar o modificar productos.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ingresarProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Administracion admin = new Administracion(); // instancia de la ventana administracion
            admin.ShowDialog();
        }
        /// Los siguientes metodos estan asoaicados a eventos de clic en botones y etiquetas.
        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void bproducto3_Click(object sender, EventArgs e)
        {

        }

        private void bproducto4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

        }
    }
}
