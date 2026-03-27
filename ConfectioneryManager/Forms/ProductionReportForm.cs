using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConfectioneryManager.Forms
{
    public partial class ProductionReportForm : Form
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnResetDates;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblReleasesCount;
        private System.Windows.Forms.Label lblTotalQuantity;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Panel panel1;

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
