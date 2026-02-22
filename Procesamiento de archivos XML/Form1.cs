using System.Data;
using System.Xml;
using System.Xml.Linq;

namespace Procesamiento_de_archivos_XML
{
    public partial class Form1 : Form
    {
        private string? rutaArchivoActual;
        private DataTable? dataTableXml;
        private bool archivoModificado = false;

        public Form1()
        {
            InitializeComponent();
            dataGridViewXml.CellValueChanged += DataGridViewXml_CellValueChanged;
        }

        private void DataGridViewXml_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            archivoModificado = true;
            ActualizarEstadoBotones();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (archivoModificado && !ConfirmarCambiosSinGuardar())
                return;

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Archivos XML (*.xml)|*.xml|Todos los archivos (*.*)|*.*",
                Title = "Seleccionar archivo XML"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                CargarArchivoXml(openFileDialog.FileName);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            if (archivoModificado && !ConfirmarCambiosSinGuardar())
                return;

            Form formNuevo = new Form
            {
                Text = "Crear Nuevo Archivo XML",
                Size = new Size(400, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblNombre = new Label
            {
                Text = "Nombre del elemento raíz:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            TextBox txtNombreRaiz = new TextBox
            {
                Location = new Point(20, 45),
                Width = 340,
                Text = "Datos"
            };

            Label lblColumnas = new Label
            {
                Text = "Columnas (separadas por coma):",
                Location = new Point(20, 75),
                AutoSize = true
            };

            TextBox txtColumnas = new TextBox
            {
                Location = new Point(20, 100),
                Width = 340,
                Text = "ID,Nombre,Valor"
            };

            Button btnCrear = new Button
            {
                Text = "Crear",
                Location = new Point(200, 130),
                DialogResult = DialogResult.OK
            };

            Button btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(285, 130),
                DialogResult = DialogResult.Cancel
            };

            formNuevo.Controls.AddRange(new Control[] { lblNombre, txtNombreRaiz, lblColumnas, txtColumnas, btnCrear, btnCancelar });

            if (formNuevo.ShowDialog() == DialogResult.OK)
            {
                CrearNuevoArchivoXml(txtNombreRaiz.Text, txtColumnas.Text);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridViewXml.DataSource != null)
            {
                dataGridViewXml.ReadOnly = false;
                dataGridViewXml.AllowUserToAddRows = true;
                MessageBox.Show("Modo de edición activado. Puedes modificar, agregar o eliminar filas.", 
                    "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminarArchivo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rutaArchivoActual))
                return;

            DialogResult resultado = MessageBox.Show(
                $"¿Estás seguro de que deseas eliminar el archivo?\n\n{rutaArchivoActual}",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    File.Delete(rutaArchivoActual);
                    MessageBox.Show("Archivo eliminado correctamente.", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarInterfaz();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el archivo: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEliminarRegistro_Click(object sender, EventArgs e)
        {
            if (dataGridViewXml.SelectedRows.Count == 0 && dataGridViewXml.CurrentRow == null)
            {
                MessageBox.Show("Por favor, selecciona un registro para eliminar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de que deseas eliminar el(los) registro(s) seleccionado(s)?",
                "Confirmar eliminación de registro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    // Si hay filas seleccionadas, eliminarlas
                    if (dataGridViewXml.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow fila in dataGridViewXml.SelectedRows)
                        {
                            if (!fila.IsNewRow)
                            {
                                dataGridViewXml.Rows.Remove(fila);
                            }
                        }
                    }
                    // Si no hay filas seleccionadas pero hay una fila actual, eliminarla
                    else if (dataGridViewXml.CurrentRow != null && !dataGridViewXml.CurrentRow.IsNewRow)
                    {
                        dataGridViewXml.Rows.Remove(dataGridViewXml.CurrentRow);
                    }

                    archivoModificado = true;
                    ActualizarEstadoBotones();
                    ActualizarTreeView();

                    MessageBox.Show("Registro(s) eliminado(s) correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el registro: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rutaArchivoActual))
                return;

            string nombreActual = Path.GetFileNameWithoutExtension(rutaArchivoActual);
            string directorio = Path.GetDirectoryName(rutaArchivoActual) ?? "";

            Form formRenombrar = new Form
            {
                Text = "Renombrar Archivo",
                Size = new Size(400, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblNuevoNombre = new Label
            {
                Text = "Nuevo nombre (sin extensión):",
                Location = new Point(20, 20),
                AutoSize = true
            };

            TextBox txtNuevoNombre = new TextBox
            {
                Location = new Point(20, 45),
                Width = 340,
                Text = nombreActual
            };

            Button btnRenombrarOk = new Button
            {
                Text = "Renombrar",
                Location = new Point(200, 80),
                DialogResult = DialogResult.OK
            };

            Button btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(285, 80),
                DialogResult = DialogResult.Cancel
            };

            formRenombrar.Controls.AddRange(new Control[] { lblNuevoNombre, txtNuevoNombre, btnRenombrarOk, btnCancelar });

            if (formRenombrar.ShowDialog() == DialogResult.OK)
            {
                string nuevoNombre = txtNuevoNombre.Text.Trim();
                if (!string.IsNullOrEmpty(nuevoNombre))
                {
                    string nuevaRuta = Path.Combine(directorio, nuevoNombre + ".xml");
                    try
                    {
                        File.Move(rutaArchivoActual, nuevaRuta);
                        rutaArchivoActual = nuevaRuta;
                        lblRutaArchivo.Text = $"Archivo: {rutaArchivoActual}";
                        MessageBox.Show("Archivo renombrado correctamente.", "Éxito", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al renombrar el archivo: {ex.Message}", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rutaArchivoActual))
            {
                GuardarComo();
            }
            else
            {
                GuardarArchivo();
            }
        }

        private void GuardarComo()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Archivos XML (*.xml)|*.xml",
                Title = "Guardar archivo XML"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = saveFileDialog.FileName;
                GuardarArchivo();
            }
        }

        private void GuardarArchivo()
        {
            if (dataTableXml == null || string.IsNullOrEmpty(rutaArchivoActual))
                return;

            try
            {
                XDocument doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"));
                XElement raiz = new XElement("Datos");

                foreach (DataRow fila in dataTableXml.Rows)
                {
                    XElement elemento = new XElement("Item");
                    foreach (DataColumn columna in dataTableXml.Columns)
                    {
                        elemento.Add(new XElement(columna.ColumnName, fila[columna] ?? ""));
                    }
                    raiz.Add(elemento);
                }

                doc.Add(raiz);
                doc.Save(rutaArchivoActual);

                archivoModificado = false;
                ActualizarEstadoBotones();
                MessageBox.Show("Archivo guardado correctamente.", "Éxito", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarArchivoXml(string rutaArchivo)
        {
            try
            {
                XDocument doc = XDocument.Load(rutaArchivo);

                treeViewXml.Nodes.Clear();
                TreeNode nodoRaiz = new TreeNode(doc.Root?.Name.LocalName ?? "Root");
                CargarNodosXml(doc.Root, nodoRaiz);
                treeViewXml.Nodes.Add(nodoRaiz);
                nodoRaiz.Expand();

                dataTableXml = new DataTable();
                var elementos = doc.Root?.Elements().ToList();

                if (elementos != null && elementos.Count > 0)
                {
                    var primeraFila = elementos[0];
                    foreach (var elemento in primeraFila.Elements())
                    {
                        dataTableXml.Columns.Add(elemento.Name.LocalName);
                    }

                    foreach (var elemento in elementos)
                    {
                        DataRow fila = dataTableXml.NewRow();
                        foreach (var hijo in elemento.Elements())
                        {
                            if (dataTableXml.Columns.Contains(hijo.Name.LocalName))
                            {
                                fila[hijo.Name.LocalName] = hijo.Value;
                            }
                        }
                        dataTableXml.Rows.Add(fila);
                    }
                }

                dataGridViewXml.DataSource = dataTableXml;
                dataGridViewXml.ReadOnly = true;
                dataGridViewXml.AllowUserToAddRows = false;

                rutaArchivoActual = rutaArchivo;
                lblRutaArchivo.Text = $"Archivo: {rutaArchivoActual}";
                archivoModificado = false;
                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el archivo XML: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarNodosXml(XElement? elemento, TreeNode nodo)
        {
            if (elemento == null) return;

            foreach (var hijo in elemento.Elements())
            {
                TreeNode nodoHijo = new TreeNode(hijo.Name.LocalName);

                if (!hijo.HasElements && !string.IsNullOrWhiteSpace(hijo.Value))
                {
                    nodoHijo.Text = $"{hijo.Name.LocalName}: {hijo.Value}";
                }

                CargarNodosXml(hijo, nodoHijo);
                nodo.Nodes.Add(nodoHijo);
            }
        }

        private void CrearNuevoArchivoXml(string nombreRaiz, string columnasTexto)
        {
            try
            {
                string[] columnas = columnasTexto.Split(',')
                    .Select(c => c.Trim())
                    .Where(c => !string.IsNullOrEmpty(c))
                    .ToArray();

                if (columnas.Length == 0)
                {
                    MessageBox.Show("Debes especificar al menos una columna.", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dataTableXml = new DataTable();
                foreach (string columna in columnas)
                {
                    dataTableXml.Columns.Add(columna);
                }

                DataRow fila = dataTableXml.NewRow();
                dataTableXml.Rows.Add(fila);

                dataGridViewXml.DataSource = dataTableXml;
                dataGridViewXml.ReadOnly = false;
                dataGridViewXml.AllowUserToAddRows = true;

                treeViewXml.Nodes.Clear();
                TreeNode nodoRaiz = new TreeNode(nombreRaiz);
                treeViewXml.Nodes.Add(nodoRaiz);
                nodoRaiz.Expand();

                rutaArchivoActual = null;
                lblRutaArchivo.Text = "Nuevo archivo (sin guardar)";
                archivoModificado = true;
                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear el archivo: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoBotones()
        {
            bool archivoAbierto = !string.IsNullOrEmpty(rutaArchivoActual) || dataTableXml != null;
            bool hayDatos = dataTableXml != null && dataTableXml.Rows.Count > 0;

            btnEditar.Enabled = archivoAbierto;
            btnEliminarArchivo.Enabled = !string.IsNullOrEmpty(rutaArchivoActual);
            btnEliminarRegistro.Enabled = archivoAbierto && hayDatos;
            btnRenombrar.Enabled = !string.IsNullOrEmpty(rutaArchivoActual);
            btnGuardar.Enabled = archivoModificado || (!string.IsNullOrEmpty(rutaArchivoActual) && archivoAbierto);
        }

        private void ActualizarTreeView()
        {
            if (dataTableXml == null) return;

            treeViewXml.Nodes.Clear();
            TreeNode nodoRaiz = new TreeNode("Datos");

            foreach (DataRow fila in dataTableXml.Rows)
            {
                TreeNode nodoItem = new TreeNode("Item");
                foreach (DataColumn columna in dataTableXml.Columns)
                {
                    string valor = fila[columna]?.ToString() ?? "";
                    TreeNode nodoPropiedad = new TreeNode($"{columna.ColumnName}: {valor}");
                    nodoItem.Nodes.Add(nodoPropiedad);
                }
                nodoRaiz.Nodes.Add(nodoItem);
            }

            treeViewXml.Nodes.Add(nodoRaiz);
            nodoRaiz.Expand();
        }

        private bool ConfirmarCambiosSinGuardar()
        {
            DialogResult resultado = MessageBox.Show(
                "Tienes cambios sin guardar. ¿Deseas continuar sin guardar?",
                "Cambios sin guardar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            return resultado == DialogResult.Yes;
        }

        private void LimpiarInterfaz()
        {
            rutaArchivoActual = null;
            dataTableXml = null;
            archivoModificado = false;

            dataGridViewXml.DataSource = null;
            treeViewXml.Nodes.Clear();
            lblRutaArchivo.Text = "Ningún archivo seleccionado";

            ActualizarEstadoBotones();
        }
    }
}
