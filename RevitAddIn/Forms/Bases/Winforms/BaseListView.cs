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
using fileUtils = RevitAddIn.Utilities.File_Utils;

namespace RevitAddIn.Forms.Base
{
    public partial class BaseListView : Form
    {
        private bool MultiSelect;
        private List<string> Keys;
        private List<object> Values;

        public BaseListView(List<string> keys, List<object> values, string title, bool multiSelect = true)
        {
            InitializeComponent();
            fileUtils.SetFormIcon(this);

            this.Text = title;
            this.Keys = keys;
            this.Values = values;

            this.MultiSelect = multiSelect;
            this.listView.MultiSelect = multiSelect;
            this.listView.CheckBoxes = multiSelect;
            this.buttonCheckAll.Enabled = multiSelect;
            this.buttonUncheckAll.Enabled = multiSelect;

            this.DialogResult = DialogResult.Cancel;
            this.Tag = null;

            PopulateListView();
        }

        private void PopulateListView()
        {
            this.listView.Clear();
            this.listView.Columns.Add("Key", 380);

            foreach (var key in this.Keys)
            {
                var listViewItem = new ListViewItem(key);
                listViewItem.Checked = false;
                this.listView.Items.Add(listViewItem);
            }
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (this.MultiSelect && this.listView.CheckedItems.Count > 0)
            {
                this.Tag = this.listView.CheckedItems
                    .Cast<ListViewItem>()
                    .Select(i => this.Values[i.Index])
                    .ToList();

                this.DialogResult = DialogResult.OK;
            }

            if (!this.MultiSelect && this.listView.CheckedItems.Count > 0)
            {
                int idx = this.listView.SelectedItems[0].Index;
                this.Tag = this.Values[idx];
                this.DialogResult = DialogResult.OK;
            }

            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonCheckAll_Click(object sender, EventArgs e)
        {
            if (!this.MultiSelect) { return; }

            foreach (ListViewItem item in this.listView.Items)
            {
                item.Checked = true;
                item.Selected = true;
            }
        }

        private void buttonUncheckAll_Click(object sender, EventArgs e)
        {
            if (!this.MultiSelect) { return; }

            foreach (ListViewItem item in this.listView.Items)
            {
                item.Checked = false;
                item.Selected = false;
            }
        }

        private void textFilter_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
