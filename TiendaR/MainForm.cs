using static System.Net.Mime.MediaTypeNames;

namespace LoginDemo
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validar que los campos obligatorios no estén vacíos
            if (string.IsNullOrEmpty(tbProduct.Text) ||
                string.IsNullOrEmpty(tbPrice.Text) ||
                string.IsNullOrEmpty(tbAmount.Text))
            {
                MessageBox.Show("Por favor, llene los campos principales (Producto, Precio y Cantidad).", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Crear el elemento principal (primera columna: Producto)
            ListViewItem item = new ListViewItem(tbProduct.Text);

            // 3. Agregar los sub-elementos (siguientes columnas)
            item.SubItems.Add(tbPrice.Text);
            item.SubItems.Add(tbAmount.Text);
            item.SubItems.Add(tbDescription.Text);

            // 4. Añadir todo el registro al ListView
            ListView.Items.Add(item);

            // 5. Limpiar los TextBox para una nueva entrada
            tbProduct.Clear();
            tbPrice.Clear();
            tbAmount.Clear();
            tbDescription.Clear();

            // Regresar el cursor al primer campo
            tbProduct.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            // Ruta del archivo en una carpeta específica
            string rutaArchivo = @"C:\TuCarpeta\ventas.txt";

            // Formato de la línea: Producto, Precio, Cantidad, Descripción
            string linea = $"{tbProduct.Text}|{tbPrice.Text}|{tbAmount.Text}|{tbDescription.Text}";

            try
            {
                // StreamWriter con 'true' para no borrar lo anterior (flujo de archivos)
                using (StreamWriter sw = new StreamWriter(rutaArchivo, true))
                {
                    sw.WriteLine(linea);
                }
                MessageBox.Show("Datos guardados correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe", @"C:\TuCarpeta\");
        }
    }



}
    

