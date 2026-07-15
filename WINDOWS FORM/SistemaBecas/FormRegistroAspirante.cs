using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaBecas;  
using System.Text.RegularExpressions;

namespace SistemaBecas
{
    public partial class FormRegistroAspirante : Form
    {
        private SistemaBecas.conexion conn;
        private ErrorProvider errorProvider;
        public FormRegistroAspirante()
        {
            InitializeComponent();

            conn = new SistemaBecas.conexion();
            errorProvider = new ErrorProvider();
            CargarTiposBeca();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            //configurar DataTimePicker
            dtpNacimiento.MaxDate = DateTime.Now.AddYears(-15);
            dtpNacimiento.MinDate = new DateTime(1900, 1, 1);

            // Establecer una fecha válida 
            dtpNacimiento.Value = DateTime.Now.AddYears(-18);
        }

        private void CargarTiposBeca()
        {
            try
            {
                using (SqlConnection sqlConn = conn.ObtenerConexion())
                {
                    sqlConn.Open();
                    string query = "SELECT id_tipo, nombre FROM Tipos_Beca WHERE activo = 1 ORDER BY nombre";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, sqlConn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbTipoBeca.DataSource = dt;
                    cmbTipoBeca.DisplayMember = "nombre";
                    cmbTipoBeca.ValueMember = "id_tipo";
                    cmbTipoBeca.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tipos de beca: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos()
        {
            errorProvider.Clear();
            bool valido = true;

            // DUI - 9 digitos
            if (string.IsNullOrWhiteSpace(txtDUI.Text))
            {
                errorProvider.SetError(txtDUI, "El DUI es obligatorio");
                valido = false;
            }
            else if (!Regex.IsMatch(txtDUI.Text.Trim(), @"^\d{9}$"))
            {
                errorProvider.SetError(txtDUI, "El DUI debe tener 9 digitos numericos");
                valido = false;
            }

            // Nombres
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                errorProvider.SetError(txtNombres, "Los nombres son obligatorios");
                valido = false;
            }
            else if (txtNombres.Text.Trim().Length < 2)
            {
                errorProvider.SetError(txtNombres, "Los nombres deben tener al menos 2 caracteres");
                valido = false;
            }

            // Apellidos
            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                errorProvider.SetError(txtApellidos, "Los apellidos son obligatorios");
                valido = false;
            }
            else if (txtApellidos.Text.Trim().Length < 2)
            {
                errorProvider.SetError(txtApellidos, "Los apellidos deben tener al menos 2 caracteres");
                valido = false;
            }

            // Fecha de Nacimiento
          if (dtpNacimiento.Value > DateTime.Now.AddYears(-15))
            {
                errorProvider.SetError(dtpNacimiento, "El aspirante debe tener al menos 18 años");
                valido = false;
            }

            // Sexo 
            if (!rbMasculino.Checked && !rbFemenino.Checked)
            {
                errorProvider.SetError(rbMasculino, "Debe seleccionar el sexo");
                valido = false;
            }

            // Teléfono - 8 dígitos
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                errorProvider.SetError(txtTelefono, "El teléfono es obligatorio");
                valido = false;
            }
            else if (!Regex.IsMatch(txtTelefono.Text.Trim(), @"^\d{8}$"))
            {
                errorProvider.SetError(txtTelefono, "El teléfono debe tener 8 dígitos numéricos");
                valido = false;
            }

            // Correo 
            if (!string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                if (!Regex.IsMatch(txtCorreo.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    errorProvider.SetError(txtCorreo, "El correo no tiene un formato válido");
                    valido = false;
                }
            }

            // Institución
            if (string.IsNullOrWhiteSpace(txtInstitucion.Text))
            {
                errorProvider.SetError(txtInstitucion, "La institución es obligatoria");
                valido = false;
            }

            // Promedio
            if (string.IsNullOrWhiteSpace(txtPromedio.Text))
            {
                errorProvider.SetError(txtPromedio, "El promedio es obligatorio");
                valido = false;
            }
            else if (!decimal.TryParse(txtPromedio.Text, out decimal promedio))
            {
                errorProvider.SetError(txtPromedio, "El promedio debe ser un número válido");
                valido = false;
            }
            else if (promedio < 0 || promedio > 10)
            {
                errorProvider.SetError(txtPromedio, "El promedio debe estar entre 0.00 y 10.00");
                valido = false;
            }

            // Ingreso familiar
            if (string.IsNullOrWhiteSpace(txtIngreso.Text))
            {
                errorProvider.SetError(txtIngreso, "El ingreso familiar es obligatorio");
                valido = false;
            }
            else if (!decimal.TryParse(txtIngreso.Text, out decimal ingreso))
            {
                errorProvider.SetError(txtIngreso, "El ingreso familiar debe ser un número válido");
                valido = false;
            }
            else if (ingreso < 0)
            {
                errorProvider.SetError(txtIngreso, "El ingreso familiar no puede ser negativo");
                valido = false;
            }

            // Tipo de beca
            if (cmbTipoBeca.SelectedIndex == -1)
            {
                errorProvider.SetError(cmbTipoBeca, "Debe seleccionar un tipo de beca");
                valido = false;
            }

            return valido;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtDUI.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            dtpNacimiento.Value = DateTime.Now.AddYears(-18);
            rbMasculino.Checked = true;
            rbFemenino.Checked = false;
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtInstitucion.Clear();
            txtPromedio.Clear();
            txtIngreso.Clear();
            cmbTipoBeca.SelectedIndex = -1;
            errorProvider.Clear();

            txtDUI.Focus();
            ActualizarStatusBar("Formulario limpiado");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                MessageBox.Show("Por favor corrija los errores antes de guardar",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection sqlConn = conn.ObtenerConexion())
                {
                    sqlConn.Open();

                    string query = @"INSERT INTO Aspirantes 
                        (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono, 
                         correo, institucion_estudio, promedio, ingreso_familiar, id_tipo)
                        VALUES 
                        (@dui, @nombres, @apellidos, @fechaNacimiento, @sexo, @telefono,
                         @correo, @institucion, @promedio, @ingresoFamiliar, @idTipo)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConn))
                    {
                        cmd.Parameters.AddWithValue("@dui", txtDUI.Text.Trim());
                        cmd.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim());
                        cmd.Parameters.AddWithValue("@apellidos", txtApellidos.Text.Trim());
                        cmd.Parameters.AddWithValue("@fechaNacimiento", dtpNacimiento.Value.Date);

                        // sexo de los RadioButton
                        string sexo = rbMasculino.Checked ? "M" : "F";
                        cmd.Parameters.AddWithValue("@sexo", sexo);

                        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());

                        if (string.IsNullOrWhiteSpace(txtCorreo.Text))
                            cmd.Parameters.AddWithValue("@correo", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());

                        cmd.Parameters.AddWithValue("@institucion", txtInstitucion.Text.Trim());
                        cmd.Parameters.AddWithValue("@promedio", decimal.Parse(txtPromedio.Text));
                        cmd.Parameters.AddWithValue("@ingresoFamiliar", decimal.Parse(txtIngreso.Text));
                        cmd.Parameters.AddWithValue("@idTipo", cmbTipoBeca.SelectedValue);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Aspirante registrado exitosamente",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LimpiarFormulario();
                            ActualizarStatusBar("Registro guardado exitosamente");
                        }
                    }
                }
            }

            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("Ya existe un aspirante con ese DUI",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Error al guardar: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea cancelar? Se perderán los datos no guardados",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpiarFormulario();
            }
        }

        private void ActualizarStatusBar(string mensaje)
        {
            if (statusStrip1.Items.Count > 0)
            {
                statusStrip1.Items[0].Text = mensaje;
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // Validaciones de teclado - números y punto decimal
        private void txtPromedio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
        }

        private void txtIngresoFamiliar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
        }

        private void tsbNuevo_Click(object sender, EventArgs e)
        {

        }

        private void cmbTipoBeca_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}






