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
    public partial class FrmBankProcess : Form
    {
        public FrmBankProcess()
        {
            InitializeComponent();
        }

        FinancialCrmDbEntities2 db=new FinancialCrmDbEntities2();
        private void FrmBankProcess_Load(object sender, EventArgs e)
        {
            var values = db.BankProcesses.Select(x=>new{
                x.BankProcessId,
                x.Description,
                x.ProcessDatte,
                x.ProcessType,
                x.Amount,
                x.BankId
            }).ToList();
            dataGridView1.DataSource = values;

            var flowData=db.BankProcesses.Where(x=>x.ProcessType=="Gelen Havale"||x.ProcessType=="Giden Havale").GroupBy(x => x.BankProcessId).Select(y=>new{
                FlowType = y.Key.ToString(), // Gelen Havale veya Giden Havale
                TotalAmount = y.Sum(p => p.Amount)
            }).ToList();
            chart1.Series.Clear();
            chart1.Titles.Add("Gelen Giden Para Akışı");
            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series("Toplam Miktar");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series.IsValueShownAsLabel = true;
            foreach (var item in flowData)
            {
                series.Points.AddXY(item.FlowType, item.TotalAmount);            
            }
            chart1.Series.Add(series);
        }

        private void btnCategoryForm_Click(object sender, EventArgs e)
        {
            FrmCategories frm = new FrmCategories();
            frm.Show();
            this.Hide();
        }

        private void btnBanksForm_Click(object sender, EventArgs e)
        {
            FrmBanks frm = new FrmBanks();
            frm.Show();
            this.Hide();
        }

        private void btnBillForm_Click(object sender, EventArgs e)
        {
            FrmBilling frm = new FrmBilling();
            frm.Show();
            this.Hide();
        }

        private void btnSpendingsForm_Click(object sender, EventArgs e)
        {
            FrmSpendings frm = new FrmSpendings();
            frm.Show();
            this.Hide();
        }

        private void btnDashboardForm_Click(object sender, EventArgs e)
        {
            FrmDashboard frm = new FrmDashboard();
            frm.Show();
            this.Hide();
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

        private void btnBankProcessForm_Click(object sender, EventArgs e)
        {
            FrmBankProcess frm = new FrmBankProcess();
            frm.Show();
            this.Hide();
        }
    }
}
