namespace RSAApp
{
    partial class KeyDialog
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
            this.btnGenerateKeys = new System.Windows.Forms.Button();
            this.txtPublicKey = new System.Windows.Forms.TextBox();
            this.txtPrivateKey = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // Generate button
            this.btnGenerateKeys.Text = "Generate Keys";
            this.btnGenerateKeys.Location = new System.Drawing.Point(20, 20);
            this.btnGenerateKeys.Click += new System.EventHandler(this.btnGenerateKeys_Click);

            // Public key
            this.txtPublicKey.Location = new System.Drawing.Point(20, 60);
            this.txtPublicKey.Multiline = true;
            this.txtPublicKey.Size = new System.Drawing.Size(350, 80);

            // Private key
            this.txtPrivateKey.Location = new System.Drawing.Point(20, 150);
            this.txtPrivateKey.Multiline = true;
            this.txtPrivateKey.Size = new System.Drawing.Size(350, 80);

            // Dialog
            this.ClientSize = new System.Drawing.Size(400, 260);
            this.Controls.Add(this.btnGenerateKeys);
            this.Controls.Add(this.txtPublicKey);
            this.Controls.Add(this.txtPrivateKey);
            this.Text = "Key Generator";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnGenerateKeys;
        private System.Windows.Forms.TextBox txtPublicKey;
        private System.Windows.Forms.TextBox txtPrivateKey;
    }
}
