namespace nonogram
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            gridopcija = new ComboBox();
            help = new Button();
            reset = new Button();
            timer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // gridopcija
            // 
            gridopcija.Cursor = Cursors.Hand;
            gridopcija.FormattingEnabled = true;
            gridopcija.Items.AddRange(new object[] { "5x5", "10x10", "15x15" });
            gridopcija.Location = new Point(12, 88);
            gridopcija.Name = "gridopcija";
            gridopcija.Size = new Size(85, 23);
            gridopcija.TabIndex = 0;
            gridopcija.Text = "grid";
            gridopcija.SelectedIndexChanged += gridopcija_SelectedIndexChanged;
            gridopcija.Click += Form1_Load;
            // 
            // help
            // 
            help.Location = new Point(12, 28);
            help.Name = "help";
            help.Size = new Size(85, 24);
            help.TabIndex = 1;
            help.Text = "help";
            help.UseVisualStyleBackColor = true;
            
            reset.Location = new Point(12, 58);
            reset.Name = "reset";
            reset.Size = new Size(85, 24);
            reset.TabIndex = 2;
            reset.Text = "reset";
            reset.UseVisualStyleBackColor = true;
            reset.Click += reset_Click;
             
            timer.Interval = 50;
            timer.Tick += timer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 461);
            Controls.Add(reset);
            Controls.Add(help);
            Controls.Add(gridopcija);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ComboBox gridopcija;
        private Button help;
        private Button reset;
        private System.Windows.Forms.Timer timer;
    }
}
