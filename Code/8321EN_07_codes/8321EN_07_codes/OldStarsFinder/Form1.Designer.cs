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
            this.label1 = new System.Windows.Forms.Label();
            this.tbCount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbTasks = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picStarsBitmap)).BeginInit();
            this.SuspendLayout();
            // 
            // butFindOldStars
            // 
            this.butFindOldStars.BackColor = System.Drawing.Color.White;
            this.butFindOldStars.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butFindOldStars.ForeColor = System.Drawing.Color.Black;
            this.butFindOldStars.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.butFindOldStars.Location = new System.Drawing.Point(596, 12);
            this.butFindOldStars.Name = "butFindOldStars";
            this.butFindOldStars.Size = new System.Drawing.Size(151, 33);
            this.butFindOldStars.TabIndex = 0;
            this.butFindOldStars.Text = "Old Star Finder";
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Old Stars Count:";
            // 
            // tbCount
            // 
            this.tbCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCount.Location = new System.Drawing.Point(151, 63);
            this.tbCount.Name = "tbCount";
            this.tbCount.Size = new System.Drawing.Size(127, 26);
            this.tbCount.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(343, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Number of bitmaps to divide into for processing:";
            // 
            // tbTasks
            // 
            this.tbTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTasks.Location = new System.Drawing.Point(366, 12);
            this.tbTasks.Name = "tbTasks";
            this.tbTasks.Size = new System.Drawing.Size(127, 26);
            this.tbTasks.TabIndex = 5;
            // 
            // frmStarsFinder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(782, 692);
            this.Controls.Add(this.tbTasks);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbCount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picStarsBitmap);
            this.Controls.Add(this.butFindOldStars);
            this.DoubleBuffered = true;
            this.Name = "frmStarsFinder";
            this.Text = "Old stars finder";
            ((System.ComponentModel.ISupportInitialize)(this.picStarsBitmap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butFindOldStars;
        private System.Windows.Forms.PictureBox picStarsBitmap;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbTasks;
    }
}

