namespace virutolbox
{
    partial class Form1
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
            this.archer = new System.Windows.Forms.Button();
            this.npc = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // archer
            // 
            this.archer.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.archer.Location = new System.Drawing.Point(48, 57);
            this.archer.Name = "archer";
            this.archer.Size = new System.Drawing.Size(179, 78);
            this.archer.TabIndex = 0;
            this.archer.Text = "archer";
            this.archer.UseVisualStyleBackColor = true;
            this.archer.Click += new System.EventHandler(this.archer_Click);
            // 
            // npc
            // 
            this.npc.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.npc.Location = new System.Drawing.Point(48, 153);
            this.npc.Name = "npc";
            this.npc.Size = new System.Drawing.Size(179, 78);
            this.npc.TabIndex = 1;
            this.npc.Text = "npc";
            this.npc.UseVisualStyleBackColor = true;
            this.npc.Click += new System.EventHandler(this.npc_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.npc);
            this.Controls.Add(this.archer);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button archer;
        private System.Windows.Forms.Button npc;
    }
}

