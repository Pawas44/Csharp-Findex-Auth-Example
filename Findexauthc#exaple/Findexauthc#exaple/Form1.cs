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
    public partial class Form1 : Form

    {
        // Form1.cs ke top par check karo:
        // Form1.cs ke top par check karo:
        private static string APP_NAME = "Findex Internal";
        private static string OWNER_ID = "8EPQ5RC4KK3AFC6";
        private static string APP_SECRET = "5715b39369d3a6a763992813c037bf335a368f94f9d82287be12389f4d0ba4de";
        private static string APP_VER = "1.0";
        private static string SERVER_URL = "https://findexauth.online";
        // [SECURITY UPGRADE] Add your RSA Public Key here to prevent DNS spoofing (Found in your server console)
        private static string RSA_PUB_KEY = ""; 
        public static api Auth = new api(APP_NAME, OWNER_ID, APP_SECRET, APP_VER, SERVER_URL, RSA_PUB_KEY);
        public Form1()
        {
            InitializeComponent();
            // NOTE: Events already attached in Designer.cs - do NOT add them here again
            // Duplicate event subscription causes double Discord webhooks / double login calls
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // App khulte hi background mein chupke se initialize kar do
                await Task.Run(() => {
                    Auth.init(); //
                });
            }
            catch (Exception ex)
            {
                FindexAuth.api.error($"Auto-Init Error on Load: {ex.Message}"); //
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "LOGGING IN...";

            try
            {
                await Task.Run(() =>
                {
                    // Agar kisi wajah se pehle init fail hua tha, toh yahan backup re-init hoga
                    Auth.init(); //
                    Auth.login(username, password); //
                });

                if (Auth.response.success) //
                {
                    Auth.StartHeartbeat(30); //
                    MessageBox.Show($"Login Successful! Welcome {Auth.user_data.username}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Main mainForm = new Main();
                    mainForm.FormClosed += (s, args) => Application.Exit();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show(Auth.response.message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error); //
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "LOGIN";
            }

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Form2 regForm = new Form2();
            regForm.Show();
            this.Hide();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
