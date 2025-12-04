using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace RSAApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void SetKeys(string publicKey, string privateKey)
        {
            txtPublicKey.Text = publicKey;
            txtPrivateKey.Text = privateKey;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            KeyDialog dlg = new KeyDialog(this);
            dlg.ShowDialog();
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(txtPublicKey.Text);

            byte[] data = Encoding.UTF8.GetBytes(txtMessage.Text);
            byte[] encrypted = rsa.Encrypt(data, false);

            txtEncrypted.Text = Convert.ToBase64String(encrypted);
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(txtPrivateKey.Text);

            byte[] encrypted = Convert.FromBase64String(txtEncrypted.Text);
            byte[] decrypted = rsa.Decrypt(encrypted, false);

            txtDecrypted.Text = Encoding.UTF8.GetString(decrypted);
        }
    }
}
