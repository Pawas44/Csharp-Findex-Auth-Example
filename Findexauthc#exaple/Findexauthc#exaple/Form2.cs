using FindexAuth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Findexauthc_exaple
{
    public partial class Form2 : Form
    {
        private static string APP_NAME = "Findex CHeats External"; // Server par jo app name h wahi hona chahiye
        private static string OWNER_ID = "VXSTVGGB264EBU6";
        private static string APP_SECRET = "f55a808d796e96765b56ac925798f5f82a85b868181140d40dd4f9e7c34b4104";
        private static string APP_VER = "1.1";
        private static string SERVER_URL = "http://localhost:5001"; // Yeh port 5001 hi hona chahiye!
        // [SECURITY UPGRADE] Add your RSA Public Key here to prevent DNS spoofing (Found in your server console)
        private static string RSA_PUB_KEY = ""; 
        public static api Auth = new api(APP_NAME, OWNER_ID, APP_SECRET, APP_VER, SERVER_URL, RSA_PUB_KEY);
        public Form2()
        {
            InitializeComponent();
        }



       
    





      


      
      

     

        private async void Form2_Load_2(object sender, EventArgs e)
        {
            try
            {
                await Task.Run(() => {
                    Form1.Auth.init(); //
                });
            }
            catch { }
        }

        private async void btnRegister_Click_1(object sender, EventArgs e)
        {
            string licenseKey = txtLicenseKey.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(licenseKey) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill all details!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnRegister.Enabled = false;
            btnRegister.Text = "REGISTERING...";

            try
            {
                bool isSuccess = false;
                string errorMessage = "";

                await Task.Run(() =>
                {
                    // Re-verify init state before calls
                    Form1.Auth.init(); //
                    Form1.Auth.license(licenseKey); //

                    if (Form1.Auth.response.success) //
                    {
                        if (Form1.Auth.response.needs_registration) //
                        {
                            Form1.Auth.register_key(Form1.Auth.response.validated_key, username, password); //
                            if (Form1.Auth.response.success) isSuccess = true; //
                            else errorMessage = Form1.Auth.response.message; //
                        }
                        else
                        {
                            isSuccess = true;
                        }
                    }
                    else
                    {
                        errorMessage = Form1.Auth.response.message; //
                    }
                });

                if (isSuccess)
                {
                    Form1.Auth.StartHeartbeat(30); //
                    MessageBox.Show("Registration Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Main mainForm = new Main();
                    mainForm.FormClosed += (s, args) => Application.Exit();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show(!string.IsNullOrEmpty(errorMessage) ? errorMessage : "Invalid License Key!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRegister.Enabled = true;
                btnRegister.Text = "REGISTER";
            }
        }

        private void btnBackToLogin_Click_1(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
