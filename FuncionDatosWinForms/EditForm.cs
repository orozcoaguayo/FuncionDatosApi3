using System;
using System.Windows.Forms;
using FuncionDatosWinForms.Models;

namespace FuncionDatosWinForms
{
    public partial class EditForm : Form
    {
        public DataItem Item { get; private set; }

        public EditForm()
        {
            InitializeComponent();
            Item = new DataItem();
        }

        public EditForm(DataItem item) : this()
        {
            Item = new DataItem
            {
                Id = item.Id,
                Name = item.Name,
                Category = item.Category,
                Value = item.Value
            };

            txtName.Text = Item.Name;
            txtCategory.Text = Item.Category;
            numValue.Value = (decimal)Item.Value;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Item.Name = txtName.Text;
            Item.Category = txtCategory.Text;
            Item.Value = (double)numValue.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}