namespace OldStarsFinder
{
    partial class frmStarsFinder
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
            this.butFindOldStars = new System.Windows.Forms.Button();
            this.picStarsBitmap = new System.Windows.Forms.PictureBox();
            this.butRunBatch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbCount = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picStarsBitmap)).BeginInit();
            this.SuspendLayout();
            // 
            // butFindOldStars
            // 
            this.butFindOldStars.BackColor = System.Drawing.Color.White;
            this.butFindOldStars.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butFindOldStars.ForeColor = System.Drawing.Color.Black;
            this.butFindOldStars.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.butFindOldStars.Location = new System.Drawing.Point(12, 12);
            this.butFindOldStars.Name = "butFindOldStars";
            this.butFindOldStars.Size = new System.Drawing.Size(128, 85);
            this.butFindOldStars.TabIndex = 0;
            this.butFindOldStars.Text = "Old Star Finder";
            this.butFindOldStars.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.butFindOldStars.UseVisualStyleBackColor = false;
            this.butFindOldStars.Click += new System.EventHandler(this.butFindOldStars_Click);
            // 
            // picStarsBitmap
            // 
            this.picStarsBitmap.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picStarsBitmap.Image = global::OldStarsFinder.Properties.Resources.NASA_STARTS_01;
            this.picStarsBitmap.Location = new System.Drawing.Point(-5, 112);
            this.picStarsBitmap.Name = "picStarsBitmap";
            this.picStarsBitmap.Size = new System.Drawing.Size(775, 572);
            this.picStarsBitmap.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picStarsBitmap.TabIndex = 1;
            this.picStarsBitmap.TabStop = false;
            // 
            // butRunBatch
            // 
            this.butRunBatch.BackColor = System.Drawing.Color.White;
            this.butRunBatch.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butRunBatch.ForeColor = System.Drawing.Color.Black;
            this.butRunBatch.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.butRunBatch.Location = new System.Drawing.Point(146, 12);
            this.butRunBatch.Name = "butRunBatch";
            this.butRunBatch.Size = new System.Drawing.Size(128, 85);
            this.butRunBatch.TabIndex = 0;
            this.butRunBatch.Text = "Old Star Finder Batch";
            this.butRunBatch.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.butRunBatch.UseVisualStyleBackColor = false;
            this.butRunBatch.Visible = false;
            this.butRunBatch.Click += new System.EventHandler(this.butRunBatch_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(377, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "Old Stars Count";
            // 
            // tbCount
            // 
            this.tbCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCount.Location = new System.Drawing.Point(647, 26);
            this.tbCount.Name = "tbCount";
            this.tbCount.Size = new System.Drawing.Size(105, 44);
            this.tbCount.TabIndex = 3;
            // 
            // frmStarsFinder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(782, 692);
            this.Controls.Add(this.tbCount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picStarsBitmap);
            this.Controls.Add(this.butRunBatch);
            this.Controls.Add(this.butFindOldStars);
            this.DoubleBuffered = true;
            this.Name = "frmStarsFinder";
            this.Text = "Old stars finder";
            this.Load += new System.EventHandler(this.frmStarsFinder_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picStarsBitmap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butFindOldStars;
        private System.Windows.Forms.PictureBox picStarsBitmap;
        private System.Windows.Forms.Button butRunBatch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbCount;
    }
}

