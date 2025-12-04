using System;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace RSAApp
{
    public partial class KeyDialog : Form
    {
        private Form1 mainForm;

        public KeyDialog(Form1 form)
        {
            InitializeComponent();
            mainForm = form;
        }

        private void btnGenerateKeys_Click(object sender, EventArgs e)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();

            string publicKey = rsa.ToXmlString(false);
            string privateKey = rsa.ToXmlString(true);

            txtPublicKey.Text = publicKey;
            txtPrivateKey.Text = privateKey;

            mainForm.SetKeys(publicKey, privateKey);
        }
    }
}
