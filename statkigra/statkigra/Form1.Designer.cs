namespace statkigra
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelPlayer;
        private System.Windows.Forms.Panel panelEnemy;
        private System.Windows.Forms.Label labelPlayer;
        private System.Windows.Forms.Label labelEnemy;
        private System.Windows.Forms.Label labelTurn;
        private System.Windows.Forms.Button buttonOrientation;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        private void InitializeComponent()
        {
            this.panelPlayer = new System.Windows.Forms.Panel();
            this.panelEnemy = new System.Windows.Forms.Panel();
            this.labelPlayer = new System.Windows.Forms.Label();
            this.labelEnemy = new System.Windows.Forms.Label();
            this.labelTurn = new System.Windows.Forms.Label();
            this.buttonOrientation = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.panelPlayer.Location = new System.Drawing.Point(20, 50);
            this.panelPlayer.Name = "panelPlayer";
            this.panelPlayer.Size = new System.Drawing.Size(250, 250);
            this.panelPlayer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.panelEnemy.Location = new System.Drawing.Point(300, 50);
            this.panelEnemy.Name = "panelEnemy";
            this.panelEnemy.Size = new System.Drawing.Size(250, 250);
            this.panelEnemy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.labelPlayer.Location = new System.Drawing.Point(20, 20);
            this.labelPlayer.Size = new System.Drawing.Size(250, 20);
            this.labelPlayer.Text = "Twoja plansza";
            this.labelPlayer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.labelEnemy.Location = new System.Drawing.Point(300, 20);
            this.labelEnemy.Size = new System.Drawing.Size(250, 20);
            this.labelEnemy.Text = "Plansza komputera";
            this.labelEnemy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.labelTurn.Location = new System.Drawing.Point(20, 310);
            this.labelTurn.Size = new System.Drawing.Size(400, 20);
            this.labelTurn.Text = "Ustawiasz statki...";

            this.buttonOrientation.Location = new System.Drawing.Point(440, 310);
            this.buttonOrientation.Size = new System.Drawing.Size(110, 25);
            this.buttonOrientation.Text = "Poziomo";
            this.buttonOrientation.Click += new System.EventHandler(this.ButtonOrientation_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 350);
            this.Controls.Add(this.panelPlayer);
            this.Controls.Add(this.panelEnemy);
            this.Controls.Add(this.labelPlayer);
            this.Controls.Add(this.labelEnemy);
            this.Controls.Add(this.labelTurn);
            this.Controls.Add(this.buttonOrientation);
            this.Name = "Form1";
            this.Text = "Gra Statki";
            this.ResumeLayout(false);
        }

        #endregion
    }
}
