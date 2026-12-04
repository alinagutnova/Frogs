namespace Frogs
{
    partial class FormMain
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
            statusStrip1 = new StatusStrip();
            dataGridViewSwamp = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSwamp).BeginInit();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 151);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // dataGridViewSwamp
            // 
            dataGridViewSwamp.AllowUserToResizeColumns = false;
            dataGridViewSwamp.AllowUserToResizeRows = false;
            dataGridViewSwamp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewSwamp.ColumnHeadersVisible = false;
            dataGridViewSwamp.Dock = DockStyle.Fill;
            dataGridViewSwamp.Location = new Point(0, 0);
            dataGridViewSwamp.Name = "dataGridViewSwamp";
            dataGridViewSwamp.RowHeadersVisible = false;
            dataGridViewSwamp.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewSwamp.Size = new Size(800, 151);
            dataGridViewSwamp.TabIndex = 2;
            dataGridViewSwamp.CellContentClick += dataGridViewSwamp_CellContentClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 173);
            Controls.Add(dataGridViewSwamp);
            Controls.Add(statusStrip1);
            Name = "FormMain";
            Text = "Лягушки";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewSwamp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private StatusStrip statusStrip1;
        private DataGridView dataGridViewSwamp;
    }
}
