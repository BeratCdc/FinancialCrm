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
    public partial class FrmSpendings : Form
    {
        public FrmSpendings()
        {
            InitializeComponent();
        }

        FinancialCrmDbEntities2 db= new FinancialCrmDbEntities2();
        private void FrmSpendings_Load(object sender, EventArgs e)
        {
            var values = db.Spendings.Select(x => new
            {
                x.SpendingId,
                x.SpendingTitle,
                x.SpendingAmount,
                x.SpendingDate,         
                x.CategoryId
            }).ToList();
            dataGridView1.DataSource = values;
            var categories = db.Categories.Select(x => new
            {
                x.CategoryId,
                x.CategoryName
            }).ToList();
            cmbCategoryName.DataSource = categories;
            cmbCategoryName.SelectedIndex = -1;
            cmbCategoryName.ValueMember = "CategoryId";
            cmbCategoryName.DisplayMember = "CategoryName";
        }

        private void btnCategorySpendings_Click(object sender, EventArgs e)
        {
            var values = db.Spendings.Select(x => new
            {
                x.SpendingId,
                x.SpendingTitle,
                x.SpendingAmount,
                x.SpendingDate,
                x.CategoryId
            }).ToList();
            dataGridView1.DataSource = values;
        }

        private void btnCreateSpendings_Click(object sender, EventArgs e)
        {
            string title=txtSpendingTitle.Text;
            decimal amount=decimal.Parse(txtSpendingAmount.Text);
            DateTime date = dtpSpendingDate.Value;           
            int categoryId=(int)cmbCategoryName.SelectedValue;
            Spendings spendings = new Spendings
            {
                SpendingDate = date,
                SpendingAmount = amount,
                SpendingTitle = title,
                CategoryId = categoryId
            };
            db.Spendings.Add(spendings);
            MessageBox.Show("Harcama Başarılı Bir Şekilde Sisteme Eklendi", "Harcamalar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            db.SaveChanges();
            var values = db.Spendings.Select(x => new
            {
                x.SpendingId,
                x.SpendingTitle,
                x.SpendingAmount,
                x.SpendingDate,
                x.CategoryId
            }).ToList();
            dataGridView1.DataSource = values;

        }

        private void btnRemoveSpendings_Click(object sender, EventArgs e)
        {
            int spendingId = int.Parse(txtSpendingId.Text);
            var removevalue = db.Spendings.Find(spendingId);
            db.Spendings.Remove(removevalue);
            db.SaveChanges();
            MessageBox.Show("Harcama Başarılı Bir Şekilde Sistemden Silindi", "Harcamalar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var values = db.Spendings.Select(x => new
            {
                x.SpendingId,
                x.SpendingTitle,
                x.SpendingAmount,
                x.SpendingDate,
                x.CategoryId
            }).ToList();
            dataGridView1.DataSource = values;
        }

        private void btnUpdateSpendings_Click(object sender, EventArgs e)
        {
            int spendingId=int.Parse(txtSpendingId.Text);
            string spendingTitle = txtSpendingTitle.Text;
            decimal spendingAmount=decimal.Parse(txtSpendingAmount.Text);
            DateTime date = dtpSpendingDate.Value;
            int categoryId = (int)cmbCategoryName.SelectedValue;
            var updatedValue = db.Spendings.Find(spendingId);
            updatedValue.SpendingTitle = spendingTitle;
            updatedValue.SpendingAmount = spendingAmount;
            updatedValue.SpendingDate = date;
            updatedValue.CategoryId = categoryId;
            db.SaveChanges();
            MessageBox.Show("Harcama Başarılı Bir Şekilde Sistemde Güncellendi", "Harcamalar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var values = db.Spendings.Select(x => new
            {
                x.SpendingId,
                x.SpendingTitle,
                x.SpendingAmount,
                x.SpendingDate,
                x.CategoryId
            }).ToList();
            dataGridView1.DataSource = values;

        }

        private void btnCategoryForm_Click(object sender, EventArgs e)
        {
            FrmCategories frm = new FrmCategories();
            frm.Show();
            this.Hide();
        }

        private void btnBanksForm_Click(object sender, EventArgs e)
        {
            var frm = new FrmBanks();
            frm.Show();
            this.Hide();
        }

        private void btnBillForm_Click(object sender, EventArgs e)
        {
            FrmBilling frm = new FrmBilling();
            frm.Show();
            this.Hide();
        }

        private void btnDashboardForm_Click(object sender, EventArgs e)
        {
            var frm = new FrmDashboard();
            frm.Show();
            this.Hide();
        }

        private void btnQuitForm_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSettingsForm_Click(object sender, EventArgs e)
        {
            var frm = new FrmSettings();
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
