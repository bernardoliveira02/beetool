namespace BeeTool
{
	// Token: 0x02000022 RID: 34
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Pass_change : global::System.Windows.Forms.Form
	{
		// Token: 0x06000918 RID: 2328 RVA: 0x000605D0 File Offset: 0x0005E7D0
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				bool flag = disposing && this.components != null;
				if (flag)
				{
					this.components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x000606F8 File Offset: 0x0005E8F8
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Pass_change));
			this.LogoPictureBox = new global::System.Windows.Forms.PictureBox();
			this.Pass_old = new global::System.Windows.Forms.Label();
			this.TextBox_old = new global::System.Windows.Forms.TextBox();
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			this.Pass_new = new global::System.Windows.Forms.Label();
			this.TextBox_new = new global::System.Windows.Forms.TextBox();
			this.TextBox_new2 = new global::System.Windows.Forms.TextBox();
			((global::System.ComponentModel.ISupportInitialize)this.LogoPictureBox).BeginInit();
			base.SuspendLayout();
			this.LogoPictureBox.Image = (global::System.Drawing.Image)resources.GetObject("LogoPictureBox.Image");
			this.LogoPictureBox.Location = new global::System.Drawing.Point(11, 11);
			this.LogoPictureBox.Name = "LogoPictureBox";
			this.LogoPictureBox.Size = new global::System.Drawing.Size(204, 193);
			this.LogoPictureBox.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.LogoPictureBox.TabIndex = 0;
			this.LogoPictureBox.TabStop = false;
			this.Pass_old.Font = new global::System.Drawing.Font("Comic Sans MS", 14.25f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Pass_old.Location = new global::System.Drawing.Point(231, 11);
			this.Pass_old.Name = "Pass_old";
			this.Pass_old.Size = new global::System.Drawing.Size(155, 25);
			this.Pass_old.TabIndex = 0;
			this.Pass_old.Text = "Password Antiga";
			this.Pass_old.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.TextBox_old.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox_old.Location = new global::System.Drawing.Point(231, 41);
			this.TextBox_old.Name = "TextBox_old";
			this.TextBox_old.PasswordChar = '*';
			this.TextBox_old.Size = new global::System.Drawing.Size(184, 26);
			this.TextBox_old.TabIndex = 1;
			this.OK.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.OK.Location = new global::System.Drawing.Point(231, 169);
			this.OK.Name = "OK";
			this.OK.Size = new global::System.Drawing.Size(70, 35);
			this.OK.TabIndex = 5;
			this.OK.Text = "&OK";
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cancel.Location = new global::System.Drawing.Point(330, 169);
			this.Cancel.Name = "Cancel";
			this.Cancel.Size = new global::System.Drawing.Size(85, 35);
			this.Cancel.TabIndex = 6;
			this.Cancel.Text = "&Cancel";
			this.Pass_new.Font = new global::System.Drawing.Font("Comic Sans MS", 14.25f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Pass_new.Location = new global::System.Drawing.Point(231, 70);
			this.Pass_new.Name = "Pass_new";
			this.Pass_new.Size = new global::System.Drawing.Size(155, 25);
			this.Pass_new.TabIndex = 2;
			this.Pass_new.Text = "Password Nova";
			this.Pass_new.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.TextBox_new.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox_new.Location = new global::System.Drawing.Point(231, 96);
			this.TextBox_new.Name = "TextBox_new";
			this.TextBox_new.PasswordChar = '*';
			this.TextBox_new.Size = new global::System.Drawing.Size(184, 26);
			this.TextBox_new.TabIndex = 3;
			this.TextBox_new2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox_new2.Location = new global::System.Drawing.Point(231, 128);
			this.TextBox_new2.Name = "TextBox_new2";
			this.TextBox_new2.PasswordChar = '*';
			this.TextBox_new2.Size = new global::System.Drawing.Size(184, 26);
			this.TextBox_new2.TabIndex = 4;
			base.AcceptButton = this.OK;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.ClientSize = new global::System.Drawing.Size(435, 215);
			base.Controls.Add(this.TextBox_new2);
			base.Controls.Add(this.TextBox_new);
			base.Controls.Add(this.Pass_new);
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			base.Controls.Add(this.TextBox_old);
			base.Controls.Add(this.Pass_old);
			base.Controls.Add(this.LogoPictureBox);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Pass_change";
			base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Alterar Password";
			((global::System.ComponentModel.ISupportInitialize)this.LogoPictureBox).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000456 RID: 1110
		private global::System.ComponentModel.IContainer components;
	}
}
