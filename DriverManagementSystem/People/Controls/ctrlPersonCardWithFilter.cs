using DVLD_Buisness;
using DVLD1_Buisness;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DriverManagementSystem.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        // Custom event handler delegate with parameters
        public event Action<int> OnPersonSelected;

        // Protected method to raise the event safely
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(PersonID);
            }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get { return _ShowAddPerson; }
            set
            {
                _ShowAddPerson = value;
                btnAddNewPerson.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        public int PersonID
        {
          get { return ctrlPersonCard11.PersonID; }
        }

      public clsPerson SelectedPersonInfo
       {
           get { return ctrlPersonCard11.SelectedPersonInfo; }
       }

        public void LoadPersonInfo(int PersonID)
        {
            cbFilterBy.SelectedIndex = 1; // اختيار Person ID
            txtFilterValue.Text = PersonID.ToString();
            FindNow();
        }

        private void FindNow()
        {
            if (string.IsNullOrWhiteSpace(txtFilterValue.Text) && cbFilterBy.Text != "None")
                return;

            switch (cbFilterBy.Text)
            {
                case "Person ID":
                    if (int.TryParse(txtFilterValue.Text.Trim(), out int personID))
                    {
                        ctrlPersonCard11.LoadPersonInfo(personID);
                    }
                    else
                    {
                        ctrlPersonCard11.ResetPersonInfo();
                    }
                    break;

                case "National No.":
                    ctrlPersonCard11.LoadPersonInfo(txtFilterValue.Text.Trim());
                    break;

                default:
                    ctrlPersonCard11.ResetPersonInfo();
                    break;
            }

            // إطلاق الحدث وإرسال رقم الشخص المحدد
            if (FilterEnabled)
            {
                PersonSelected(ctrlPersonCard11.PersonID);
            }
        }
        private void cbFilterBy_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }


        private void btnFind_Click_1(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid! Put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FindNow();
        }

       


        private void btnAddNewPerson_Click_1(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm1 = new frmAddUpdatePerson();
            frm1.DataBack += DataBackEvent;
            frm1.ShowDialog();
        }

        private void DataBackEvent(object sender, int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);

            if (FilterEnabled)
            {
                PersonSelected(ctrlPersonCard1.PersonID);
            }
        }

        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }
        //Under Test////////////////////////////////
        

        private void txtFilterValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterValue, "This field is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFilterValue, null);
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                btnFind.PerformClick();
            }

            if (cbFilterBy.Text == "Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void ctrlPersonCardWithFilter_Load_1(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void ctrlPersonCard11_Load(object sender, EventArgs e)
        {

        }
    }
}

