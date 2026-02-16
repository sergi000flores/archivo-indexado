using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
namespace archivo_indexado
{
    // DTO concreto para evitar problemas de casting con tipos anónimos
    public class Registro
    {
        public string Clave { get; set; }
        public string Nombre { get; set; }
    }

    public partial class Form1 : Form
    {
        string archivoDatos = "datos.txt";
        string archivoIndice = "indice.txt";
        public Form1()
        {
            InitializeComponent();
            // Asegurar que el archivo de datos exista antes de cualquier operación
            EnsureDataFileExists();
            CargarDatos();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string clave = txtClave.Text;
            string nombre = txtnombre.Text;

            if (clave == "" || nombre == "")
            {
                MessageBox.Show("Complete los campos");
                return;
            }

            try
            {
                EnsureDataFileExists();

                long posicion;
                // Abrir con FileShare.Read para permitir lectores simultáneos
                using (FileStream fs = new FileStream(archivoDatos, FileMode.Append, FileAccess.Write, FileShare.Read))
                {
                    posicion = fs.Position;
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        sw.WriteLine(clave + "|" + nombre);
                    }
                }

                // Actualización incremental del índice (append)
                AgregarEntradaIndice(clave, posicion);

                CargarDatos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }


        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string clave = txtClave.Text;

            if (!File.Exists(archivoIndice))
                return;

            var lineaIndice = File.ReadAllLines(archivoIndice)
                                  .Select(l => l.Split('|'))
                                  .FirstOrDefault(p => p[0] == clave);

            if (lineaIndice == null)
            {
                MessageBox.Show("No encontrado");
                return;
            }

            long posicion = long.Parse(lineaIndice[1]);

            using (FileStream fs = new FileStream(archivoDatos, FileMode.Open, FileAccess.Read))
            {
                fs.Seek(posicion, SeekOrigin.Begin);
                using (StreamReader sr = new StreamReader(fs))
                {
                    string linea = sr.ReadLine();
                    var partes = linea.Split('|');
                    txtnombre.Text = partes[1];
                }
            }
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            string clave = txtClave.Text;
            string nuevoNombre = txtnombre.Text;
            try
            {
                EnsureDataFileExists();

                var registros = File.ReadAllLines(archivoDatos).ToList();

                for (int i = 0; i < registros.Count; i++)
                {
                    var partes = registros[i].Split('|');
                    if (partes.Length < 2) continue; // línea mal formada
                    if (partes[0] == clave)
                    {
                        registros[i] = clave + "|" + nuevoNombre;
                    }
                }

                File.WriteAllLines(archivoDatos, registros);
                // En modificaciones que alteran offsets es necesario reconstruir el índice
                ReconstruirIndice();
                CargarDatos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string clave = txtClave.Text;
            try
            {
                EnsureDataFileExists();

                var registros = File.ReadAllLines(archivoDatos)
                                    .Where(l =>
                                    {
                                        var partes = l.Split('|');
                                        return partes.Length >= 1 && partes[0] != clave;
                                    })
                                    .ToList();

                File.WriteAllLines(archivoDatos, registros);
                ReconstruirIndice();
                CargarDatos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
        private void ReconstruirIndice()
        {
            try
            {
                EnsureDataFileExists();

                string tempIndice = archivoIndice + ".tmp";

                using (FileStream fs = new FileStream(archivoDatos, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (StreamReader sr = new StreamReader(fs))
                using (StreamWriter swIndice = new StreamWriter(tempIndice, false))
                {
                    while (!sr.EndOfStream)
                    {
                        long posicion = fs.Position;
                        string linea = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(linea)) continue;
                        var partes = linea.Split('|');
                        if (partes.Length < 1) continue;
                        string clave = partes[0].Trim();
                        if (string.IsNullOrEmpty(clave)) continue;
                        swIndice.WriteLine(clave + "|" + posicion);
                    }
                }

                // Reemplazo atómico del índice
                if (File.Exists(archivoIndice)) File.Delete(archivoIndice);
                File.Move(tempIndice, archivoIndice);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al reconstruir índice: " + ex.Message);
            }
        }

        // Asegura existencia del archivo de datos
        private void EnsureDataFileExists()
        {
            try
            {
                var dir = Path.GetDirectoryName(archivoDatos);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                if (!File.Exists(archivoDatos))
                    File.WriteAllText(archivoDatos, string.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo asegurar existencia de archivo de datos: " + ex.Message);
            }
        }

        // Añade una entrada al índice de forma incremental (append)
        private void AgregarEntradaIndice(string clave, long posicion)
        {
            try
            {
                var dir = Path.GetDirectoryName(archivoIndice);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                using (var sw = new StreamWriter(archivoIndice, true))
                {
                    sw.WriteLine(clave + "|" + posicion);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo actualizar el índice: " + ex.Message);
            }
        }
            
        private void CargarDatos()
        {
            if (!File.Exists(archivoDatos))
                return;

            var datos = File.ReadAllLines(archivoDatos)
                            .Select(l => l.Split('|'))
                            .Where(p => p.Length >= 2)
                            .Select(p => new Registro { Clave = p[0], Nombre = p[1] })
                            .ToList();

            dataGridView1.DataSource = datos;
        }
        private void Limpiar()
        {
            txtClave.Clear();
            txtnombre.Clear();
        }

        private void txtClave_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtnombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnseleccionararchivo_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de Texto (*.txt)|*.txt|Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
            openFileDialog.Title = "Seleccionar Archivo de Datos";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                archivoDatos = openFileDialog.FileName;

                // evitar que el usuario seleccione el índice como archivo de datos
                if (Path.GetFileName(archivoDatos).Equals("indice.txt", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Seleccione el archivo de datos, no el índice.");
                    return;
                }

                archivoIndice = Path.Combine(Path.GetDirectoryName(archivoDatos), "indice.txt");

                ReconstruirIndice();
                CargarDatos();

                MessageBox.Show("Archivo cargado e índice creado correctamente.");
            }
        }
        private void ImportarCSV(string ruta)
        {
            var datos = File.ReadAllLines(ruta)
                            .Skip(1) // omite encabezado si tiene
                            .Select(l => l.Split(','))
                            .Where(p => p.Length >= 2)
                            .Select(p => new Registro { Clave = p[0], Nombre = p[1] })
                            .ToList();

            dataGridView1.DataSource = datos;

            // Guardarlo como archivo de datos interno
            File.WriteAllLines(archivoDatos,
                datos.Select(d => d.Clave + "|" + d.Nombre));

            ReconstruirIndice();
        }

        private void btnGuardarcomo_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "Archivo de Texto (*.txt)|*.txt|Archivo CSV (*.csv)|*.csv";
            saveFileDialog.Title = "Guardar Archivo";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string ruta = saveFileDialog.FileName;

                var source = dataGridView1.DataSource as IEnumerable<Registro>;
                if (source == null)
                {
                    MessageBox.Show("Sin datos para guardar.");
                    return;
                }

                var lineas = source.Select(d => d.Clave + "|" + d.Nombre).ToList();

                File.WriteAllLines(ruta, lineas);

                MessageBox.Show("Archivo guardado correctamente.");
            }
        }
    }
    

}
