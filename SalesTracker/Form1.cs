using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalesTracker
{
    public partial class Form1 : Form
    {
        BindingList<Sale> sales = new BindingList<Sale>();
        public Form1()
        {
            InitializeComponent();
        }

        private void UpdateTotal()
        {
            double total = sales.Sum(s => s.Total);
            lblTotal.Text = "Total Revenue: $" + total.ToString("F2");
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvSales.AutoGenerateColumns = false;
            dgvSales.Columns.Clear();

            dgvSales.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Date",
                DataPropertyName = "Date"
            });

            dgvSales.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Item Name",
                DataPropertyName = "ItemName"
            });

            dgvSales.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Price",
                DataPropertyName = "Price"
            });

            dgvSales.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Quantity",
                DataPropertyName = "Quantity"
            });

            dgvSales.DataSource = sales;
        }

        private void btnAddSale_Click(object sender, EventArgs e)
        {
            try
            {
                Sale sale = new Sale
                {
                    ItemName = txtItemName.Text,
                    Price = double.Parse(txtPrice.Text),
                    Quantity = int.Parse(txtQuantity.Text),
                    Date = dtpDate.Value
                };

                sales.Add(sale);

               

                UpdateTotal();

                // Clear inputs
                txtItemName.Clear();
                txtPrice.Clear();
                txtQuantity.Clear();
            }
            catch
            {
                MessageBox.Show("Please enter valid data.");
            }
        }
    }
}
