using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Form = System.Windows.Forms.Form;
using FormApplication = System.Windows.Forms.Application;

namespace RevitAddIn.Forms
{
    public partial class ProgressBar : Form
    {
        private bool Cancelled;
        private int ProgressCount;
        private int ProgressTotal;
        private bool ShowProgress;
        private bool Cancellable;
        private string TaskName;

        public ProgressBar(string taskName = null, int pbTotal = 100, bool showProgress = true, bool cancellable = true)
        {
            InitializeComponent();

            this.ProgressCount = 0;
            this.ProgressTotal = pbTotal;
            this.progressBarObject.Minimum = 0;
            this.progressBarObject.Maximum = pbTotal;
            this.progressBarObject.Value = 0;

            taskName ??= "Processing task";
            this.TaskName = taskName;
            this.labelProgress.Text = taskName;
            this.ShowProgress = showProgress;

            this.Cancelled = false;
            this.Cancellable = cancellable;
            this.buttonCancel.Enabled = cancellable;

            this.Show();

            FormApplication.DoEvents();
        }

        public void Increment()
        {
            this.ProgressCount++;
            this.progressBarObject.Value = this.ProgressCount;

            // Start: (optional) This part is for the bug that the progress bar starts from one step and not
            // from zero
            if (this.ProgressCount > 1)
            {
                this.progressBarObject.Value = this.ProgressCount - 1;
                this.progressBarObject.Value = this.ProgressCount;
            }
            // End

            if (this.ShowProgress && !this.Cancelled)
            {
                this.labelProgress.Text = $"{this.TaskName} ({this.ProgressCount} of {this.ProgressTotal})";
            }
            
            // To update the progress bar
            FormApplication.DoEvents();
        }

        public bool CancelCheck(Transaction t = null)
        {
            if (this.Cancelled && t is Transaction)
            {
                t.RollBack();
            }

            return this.Cancelled;
        }

        public void Commit(Transaction t)
        {
            if (!this.Cancelled)
            {
                t.Commit();
            }
        }

        private void Cancel()
        {
            if (!this.Cancelled)
            {
                this.Cancelled = true;
                this.labelProgress.Text = "Cancelling task...";
                this.buttonCancel.Enabled = false;
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Cancel();
        }
    }
}
