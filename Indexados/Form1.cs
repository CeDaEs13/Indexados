using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Indexados
{
    public partial class Form1 : Form
    {
        // Simple record structure
        private class Record
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Carrera { get; set; }
        }

        private List<Record> records = new List<Record>();
        private Dictionary<int, int> index = new Dictionary<int, int>(); // id -> position in list
        private string currentFilePath = null;
        private int nextId = 1;

        public Form1()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            this.dgvRecords.Rows.Clear();
            foreach (var r in records)
            {
                this.dgvRecords.Rows.Add(r.Id, r.Nombre, r.Carrera);
            }
        }

        private void RebuildIndex()
        {
            index.Clear();
            for (int i = 0; i < records.Count; i++)
                index[records[i].Id] = i;
        }

        private void btnCrearArchivo_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Indexed Files|*.idx|All files|*.*";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = sfd.FileName;
                    records.Clear();
                    index.Clear();
                    nextId = 1;
                    File.WriteAllText(currentFilePath, "");
                    RefreshGrid();
                    MessageBox.Show("Archivo creado: " + currentFilePath);
                }
            }
        }

        private void btnAbrirArchivo_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Indexed Files|*.idx|All files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = ofd.FileName;
                    LoadFromFile(currentFilePath);
                }
            }
        }

        private void LoadFromFile(string path)
        {
            records.Clear();
            index.Clear();
            try
            {
                var lines = File.ReadAllLines(path, Encoding.UTF8);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    // format: id|nombre|carrera
                    var parts = line.Split('|');
                    if (parts.Length >= 3 && int.TryParse(parts[0], out int id))
                    {
                        records.Add(new Record { Id = id, Nombre = parts[1], Carrera = parts[2] });
                        nextId = Math.Max(nextId, id + 1);
                    }
                }
                RebuildIndex();
                RefreshGrid();
                MessageBox.Show("Archivo cargado: " + path);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer archivo: " + ex.Message);
            }
        }

        private void btnCrearCarpeta_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    Directory.CreateDirectory(fbd.SelectedPath);
                    MessageBox.Show("Carpeta creada/asegurada: " + fbd.SelectedPath);
                }
            }
        }

        private void btnCopiarArchivo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay archivo abierto para copiar.");
                return;
            }
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Indexed Files|*.idx|All files|*.*";
                sfd.FileName = Path.GetFileNameWithoutExtension(currentFilePath) + "_copy.idx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(currentFilePath, sfd.FileName, overwrite: true);
                    MessageBox.Show("Archivo copiado a: " + sfd.FileName);
                }
            }
        }

        private void btnPropiedades_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("No hay archivo abierto.");
                return;
            }
            var fi = new FileInfo(currentFilePath);
            MessageBox.Show($"Ruta: {fi.FullName}\nTamaño: {fi.Length} bytes\nCreado: {fi.CreationTime}");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var nombre = txtNombre.Text.Trim();
            var carrera = txtCarrera.Text.Trim();
            if (string.IsNullOrEmpty(nombre)) { MessageBox.Show("Nombre requerido"); return; }
            var rec = new Record { Id = nextId++, Nombre = nombre, Carrera = carrera };
            records.Add(rec);
            RebuildIndex();
            RefreshGrid();
            MessageBox.Show("Registro agregado.");
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0) { MessageBox.Show("Seleccione un registro"); return; }
            var row = dgvRecords.SelectedRows[0];
            if (int.TryParse(row.Cells[0].Value?.ToString(), out int id) && index.ContainsKey(id))
            {
                var pos = index[id];
                records[pos].Nombre = txtNombre.Text.Trim();
                records[pos].Carrera = txtCarrera.Text.Trim();
                RefreshGrid();
                MessageBox.Show("Registro modificado.");
            }
        }

        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath)) { MessageBox.Show("Abra un archivo primero."); return; }
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Indexed Files|*.idx|All files|*.*";
                sfd.FileName = Path.GetFileName(currentFilePath);
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.Move(currentFilePath, sfd.FileName);
                        currentFilePath = sfd.FileName;
                        MessageBox.Show("Archivo renombrado a: " + currentFilePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error renombrando: " + ex.Message);
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0) { MessageBox.Show("Seleccione un registro"); return; }
            var row = dgvRecords.SelectedRows[0];
            if (int.TryParse(row.Cells[0].Value?.ToString(), out int id) && index.ContainsKey(id))
            {
                var pos = index[id];
                records.RemoveAt(pos);
                RebuildIndex();
                RefreshGrid();
                MessageBox.Show("Registro eliminado.");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var q = txtBuscar.Text.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(q)) { RefreshGrid(); return; }
            this.dgvRecords.Rows.Clear();
            foreach (var r in records.Where(r => r.Nombre.ToLowerInvariant().Contains(q) || r.Carrera.ToLowerInvariant().Contains(q) || r.Id.ToString() == q))
            {
                this.dgvRecords.Rows.Add(r.Id, r.Nombre, r.Carrera);
            }
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath)) { MessageBox.Show("No hay archivo abierto."); return; }
            try
            {
                var lines = records.Select(r => $"{r.Id}|{r.Nombre}|{r.Carrera}");
                File.WriteAllLines(currentFilePath, lines, Encoding.UTF8);
                MessageBox.Show("Cambios guardados.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void dgvRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvRecords.Rows.Count)
            {
                var row = dgvRecords.Rows[e.RowIndex];
                txtNombre.Text = row.Cells[1].Value?.ToString() ?? "";
                txtCarrera.Text = row.Cells[2].Value?.ToString() ?? "";
            }
        }
    }
}
