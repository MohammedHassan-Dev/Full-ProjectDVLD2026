using DriverManagementSystem.Applications.Applications_Types;
using DriverManagementSystem.Applications.International_License;
using DriverManagementSystem.Applications.Local_Driving_License;
using DriverManagementSystem.Applications.Releas_Detained_License;
using DriverManagementSystem.Applications.Renew_Local_License;
using DriverManagementSystem.Applications.ReplaceLostOrDamagedLicense;
using DriverManagementSystem.Drivers;
using DriverManagementSystem.Global_Classes;
using DriverManagementSystem.Licenses.Detain_License;
using DriverManagementSystem.Licenses.International_License;
using DriverManagementSystem.Login;
using DriverManagementSystem.People;
using DriverManagementSystem.Tests.Test_Types;
using DriverManagementSystem.User;
using DVLD_Buisness;
using DVLD1_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverManagementSystem
{
    public partial class frmMain : Form
    {
        frmLogin _frmLogin;
        public frmMain(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }
        

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmListPeople();
            frm.ShowDialog();
        }


        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void frmMain_Load(object sender, EventArgs e)
        {

            //Drivers Count For Dashboard
            GetDriversCount();

            //People Count For Dashboard
            GetPeopleCount();

            //Local License Count For Dashboard
            GetAllActiveLocalLicenses();

            //International License Count For Dashboard
            GetActiveInternationalLicenses();

            //All Admins Count For Dashboard
            GetAllUsers();

            // For Central Dashboard
            CenterDashboard();
        }

        private void employeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmListUsers();
            frm.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes frm =new frmListApplicationTypes();
            frm.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestType frm = new frmListTestType();
            frm.ShowDialog();
        }

        private void localDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicesnseApplication frm = new frmAddUpdateLocalDrivingLicesnseApplication();
            frm.ShowDialog();
        }

        private void manageLocalDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicesnseApplications frm = new frmListLocalDrivingLicesnseApplications();
            frm.ShowDialog();
        }

       
        private void renewDriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication frm = new frmRenewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void replacementForLostOrDamageLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication frm = new frmReplaceLostOrDamagedLicenseApplication();
            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

           

            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicesnseApplications frm = new frmListLocalDrivingLicesnseApplications();
            frm.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm = new frmListDrivers();
            frm.ShowDialog();
        }

        private void internationalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicesnseApplications frm = new frmListInternationalLicesnseApplications();
            frm.ShowDialog();
        }


        private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            int borderRadius = 20;
            Rectangle rect = panel1.ClientRectangle;

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel1.Region = new Region(path);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            int borderRadius = 20;
            Rectangle rect = panel2.ClientRectangle;

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel2.Region = new Region(path);
            }
        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {
            int borderRadius = 20;
            Rectangle rect = panel2.ClientRectangle;

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel2.Region = new Region(path);
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            int borderRadius = 20;
            Rectangle rect = panel3.ClientRectangle;

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel3.Region = new Region(path);
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            int borderRadius = 20;
            Rectangle rect = panel4.ClientRectangle;

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel4.Region = new Region(path);
            }
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
            int borderRadius = 20;
            Rectangle rect = panel5.ClientRectangle;

            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, borderRadius, borderRadius, 180, 90);
                path.AddArc(rect.Width - borderRadius, rect.Y, borderRadius, borderRadius, 270, 90);
                path.AddArc(rect.Width - borderRadius, rect.Height - borderRadius, borderRadius, borderRadius, 0, 90);
                path.AddArc(rect.X, rect.Height - borderRadius, borderRadius, borderRadius, 90, 90);
                path.CloseFigure();

                panel5.Region = new Region(path);
            }
        }

        private void CenterDashboard()
        {
            // استبدل panel1 باسم اللوحة الكبيرة الحاوية للكروت لديك
            panel5.Location = new Point(
                (this.ClientSize.Width - panel5.Width) / 2,
                (this.ClientSize.Height - panel5.Height) / 2
            );
        }

        private void frmMain_Resize(object sender, EventArgs e)
        {
            CenterDashboard();
        }

        private void btnViewList1_Click(object sender, EventArgs e)
        {
            frmListDrivers frm = new frmListDrivers();
            frm.ShowDialog();
        }

        private void btnReNewLicense_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication frm = new frmRenewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        

        private void btnAddNewDLApp_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicesnseApplication frm = new frmAddUpdateLocalDrivingLicesnseApplication();
            frm.ShowDialog();
        }

        private void btnAddNewIntApp_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void btnManagePeople_Click(object sender, EventArgs e)
        {
            Form frm = new frmListPeople();
            frm.ShowDialog();
        }

        private void btnAddNewPeople_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmAddUpdatePerson();
            frm1.ShowDialog();
            //_RefreshPeoplList();
        }

        private void GetPeopleCount()
        {
            DataTable dtPeople = clsPerson.GetAllPeople();
            if (dtPeople != null)
            {
                lblTotalPeople.Text = dtPeople.Rows.Count.ToString();
            }
        }

        private void GetDriversCount()
        {
            DataTable _dtAllDrivers = clsDriver.GetAllDrivers();

            if (_dtAllDrivers != null)
            {
                lblTotalDrivers.Text = _dtAllDrivers.Rows.Count.ToString();
            }
        }


        private void GetAllActiveLocalLicenses()
        {
            DataTable _dtAllLocalLicense = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();

            if( _dtAllLocalLicense != null )
            {
                lblActiveLicenses.Text = _dtAllLocalLicense.Rows.Count.ToString();  
            }
        }

        private void GetActiveInternationalLicenses()
        {
            DataTable _dtAllInternationalLicense = clsInternationalLicense.GetAllInternationalLicenses();

            if( _dtAllInternationalLicense != null )
            {
                lblActiveInt.Text = _dtAllInternationalLicense.Rows.Count.ToString();
            }
        }

        private void GetAllUsers()
        {
            DataTable _dtAllUsers = clsUsers.GetAllUsers();

            if (_dtAllUsers != null)
            {
                lblTotalAdmins.Text = _dtAllUsers.Rows.Count.ToString();
            }
        }


        private void btnAddNewAdmin_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser Frm1 = new frmAddUpdateUser();
            Frm1.ShowDialog();
        }

        private void btnViewListUsers_Click(object sender, EventArgs e)
        {
            Form frm = new frmListUsers();
            frm.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
