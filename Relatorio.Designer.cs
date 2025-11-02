namespace SistemC
{
    partial class Relatorio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstUsuarios = new ListBox();
            SuspendLayout();
            // 
            // lstUsuarios
            // 
            lstUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstUsuarios.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lstUsuarios.FormattingEnabled = true;
            lstUsuarios.ItemHeight = 25;
            lstUsuarios.Location = new Point(12, 12);
            lstUsuarios.Name = "lstUsuarios";
            lstUsuarios.Size = new Size(820, 379);
            lstUsuarios.TabIndex = 1;
            // 
            // Relatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(844, 416);
            Controls.Add(lstUsuarios);
            Name = "Relatorio";
            Text = "Relatorio";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstUsuarios;
    }
}