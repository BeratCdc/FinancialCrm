using FinancialCrm.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinancialCrm
{
    public partial class FrmCategories : Form
    {
        public FrmCategories()
        {
            InitializeComponent();
        }

        private void btnBanksForm_Click(object sender, EventArgs e)
        {
            FrmBanks frm = new FrmBanks();
            frm.Show();
            this.Hide();
        }

        private void btnBillsForm_Click(object sender, EventArgs e)
        {
            FrmBilling frm = new FrmBilling();
            frm.Show();
            this.Hide();
        }

        private void btnDashboardForm_Click(object sender, EventArgs e)
        {
            FrmDashboard frm = new FrmDashboard();
            frm.Show();
            this.Hide();
        }
        FinancialCrmDbEntities2 db = new FinancialCrmDbEntities2();
        private void FrmCategories_Load(object sender, EventArgs e)
        {
            var values =db.Categories
                .Select(x=> new
                {
                    x.CategoryId,
                    x.CategoryName
                }).ToList();
            dataGridView1.DataSource = values;
        }

        private void btnCategoryList_Click(object sender, EventArgs e)
        {
            var values = db.Categories
                .Select(x => new
                {
                    x.CategoryId,
                    x.CategoryName
                }).ToList();
            dataGridView1.DataSource = values;
        }
        private void btnCreateCategory_Click_1(object sender, EventArgs e)
        {
            string category = txtCategoryName.Text;
            Categories categories = new Categories();
            categories.CategoryName = category;
            db.Categories.Add(categories);
            db.SaveChanges();
            MessageBox.Show("Kategori Başarılı Bir Şekilde Sisteme Eklendi", "Kategoriler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var values = db.Categories
                .Select(x => new
                {
                    x.CategoryId,
                    x.CategoryName
                }).ToList();
            dataGridView1.DataSource = values;
        }

        private void btnRemoveCategory_Click(object sender, EventArgs e)
        {
            int id=int.Parse(txtCategoryId.Text);
            var removevalue = db.Categories.Find(id);
            db.Categories.Remove(removevalue);
            db.SaveChanges();
            MessageBox.Show("Kategori Başarılı Bir Şekilde Sistemden Silindi", "Kategoriler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var values = db.Categories.Select(x => new
            {
                x.CategoryId,
                x.CategoryName
            }).ToList();
            dataGridView1.DataSource = values;
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            int categoryId=int.Parse(txtCategoryId.Text);
            var categoryName=txtCategoryName.Text;
            
            var updatevalue=db.Categories.Find(categoryId);
            updatevalue.CategoryName = categoryName;
            db.SaveChanges();
            MessageBox.Show("Kategori Başarılı Bir Şekilde Güncellendi", "Kategoriler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var values = db.Categories.Select(x =>new
            {
                x.CategoryId,
                x.CategoryName
            }).ToList();
            dataGridView1.DataSource= values;

        }

        private void btnQuitForm_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSettingsForm_Click(object sender, EventArgs e)
        {
            FrmSettings frm = new FrmSettings();
            frm.Show();
            this.Hide();
        }

        private void btnCategoryForm_Click(object sender, EventArgs e)
        {

        }

        private void btnSpendingsForm_Click(object sender, EventArgs e)
        {
            FrmCategories frm = new FrmCategories();
            frm.Show();
            this.Hide();
        }

        private void btnBankProcessForm_Click(object sender, EventArgs e)
        {
            FrmBankProcess frm = new FrmBankProcess();
            frm.Show();
            this.Hide();
        }
    }
}
