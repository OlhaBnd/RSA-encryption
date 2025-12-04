namespace RSAApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnGenerate = new System.Windows.Forms.Button();
            this.txtPublicKey = new System.Windows.Forms.TextBox();
            this.txtPrivateKey = new System.Windows.Forms.TextBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.txtEncrypted = new System.Windows.Forms.TextBox();
            this.txtDecrypted = new System.Windows.Forms.TextBox();
            this.btnEncrypt = new System.Windows.Forms.Button();
            this.btnDecrypt = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // btnGenerate
            this.btnGenerate.Text = "Generate Keys";
            this.btnGenerate.Location = new System.Drawing.Point(20, 20);
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // Public key
            this.txtPublicKey.Multiline = true;
            this.txtPublicKey.Location = new System.Drawing.Point(20, 60);
            this.txtPublicKey.Size = new System.Drawing.Size(350, 80);

            // Private key
            this.txtPrivateKey.Multiline = true;
            this.txtPrivateKey.Location = new System.Drawing.Point(20, 150);
            this.txtPrivateKey.Size = new System.Drawing.Size(350, 80);

            // Message
            this.txtMessage.Location = new System.Drawing.Point(20, 250);
            this.txtMessage.Width = 350;

            // Encrypted
            this.txtEncrypted.Multiline = true;
            this.txtEncrypted.Location = new System.Drawing.Point(20, 320);
            this.txtEncrypted.Size = new System.Drawing.Size(350, 60);

            // Decrypted
            this.txtDecrypted.Location = new System.Drawing.Point(20, 400);
            this.txtDecrypted.Width = 350;

            // Encrypt button
            this.btnEncrypt.Text = "Encrypt";
            this.btnEncrypt.Location = new System.Drawing.Point(400, 250);
            this.btnEncrypt.Click += new System.EventHandler(this.btnEncrypt_Click);

            // Decrypt button
            this.btnDecrypt.Text = "Decrypt";
            this.btnDecrypt.Location = new System.Drawing.Point(400, 320);
            this.btnDecrypt.Click += new System.EventHandler(this.btnDecrypt_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(550, 480);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.txtPublicKey);
            this.Controls.Add(this.txtPrivateKey);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.txtEncrypted);
            this.Controls.Add(this.txtDecrypted);
            this.Controls.Add(this.btnEncrypt);
            this.Controls.Add(this.btnDecrypt);
            this.Text = "RSA Encryption System";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnEncrypt;
        private System.Windows.Forms.Button btnDecrypt;

        private System.Windows.Forms.TextBox txtPublicKey;
        private System.Windows.Forms.TextBox txtPrivateKey;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.TextBox txtEncrypted;
        private System.Windows.Forms.TextBox txtDecrypted;
    }
}
