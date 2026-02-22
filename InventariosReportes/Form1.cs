using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventariosReportes
{
    public partial class Form1 : Form
    {
        List<Producto> inventario = new List<Producto>();
        public Form1()
        {
            InitializeComponent();
            
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Producto p = new Producto()
            {
                ID = int.Parse(txtID.Text),
                Nombre = txtNombre.Text,
                Categoria = txtCategoria.Text,
                Precio = double.Parse(txtPrecio.Text),
                Cantidad = int.Parse(txtCantidad.Text)
            };

            inventario.Add(p);

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = inventario;

            MessageBox.Show("Producto agregado correctamente");

            txtID.Clear();
            txtNombre.Clear();
            txtCategoria.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();

        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Guardar reporte de inventario";
            sfd.Filter = "Archivo de texto (*.txt)|*.txt";
            sfd.FileName = "ReporteInventario.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                double totalInventario = 0;

                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    sw.WriteLine("REPORTE DE INVENTARIO");
                    sw.WriteLine("----------------------");

                    foreach (Producto p in inventario)
                    {
                        double subtotal = p.Precio * p.Cantidad;
                        totalInventario += subtotal;

                        sw.WriteLine($"ID: {p.ID}");
                        sw.WriteLine($"Nombre: {p.Nombre}");
                        sw.WriteLine($"Categoría: {p.Categoria}");
                        sw.WriteLine($"Precio: ${p.Precio}");
                        sw.WriteLine($"Cantidad: {p.Cantidad}");
                        sw.WriteLine($"Subtotal: ${subtotal}");
                        sw.WriteLine("----------------------");
                    }

                    sw.WriteLine("TOTAL DEL INVENTARIO:");
                    sw.WriteLine($"$ {totalInventario}");
                }

                MessageBox.Show("Reporte generado con total incluido");
            }
        }
        }
    }

