namespace BeeTool
{
	// Token: 0x02000018 RID: 24
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Login : global::System.Windows.Forms.Form
	{
		// Token: 0x060006F6 RID: 1782 RVA: 0x0004F608 File Offset: 0x0004D808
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

		// Token: 0x060006F7 RID: 1783 RVA: 0x0004F658 File Offset: 0x0004D858
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Login));
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.TextBox1 = new global::System.Windows.Forms.TextBox();
			this.TextBox2 = new global::System.Windows.Forms.TextBox();
			this.Button1 = new global::System.Windows.Forms.Button();
			this.Button2 = new global::System.Windows.Forms.Button();
			this.Button3 = new global::System.Windows.Forms.Button();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.Timer2 = new global::System.Windows.Forms.Timer(this.components);
			this.LogoPictureBox = new global::System.Windows.Forms.PictureBox();
			this.LinkLabel1 = new global::System.Windows.Forms.LinkLabel();
			this.ToolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.LogoPictureBox).BeginInit();
			base.SuspendLayout();
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Comic Sans MS", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.ForeColor = global::System.Drawing.Color.DodgerBlue;
			this.Label1.Location = new global::System.Drawing.Point(221, 66);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(109, 27);
			this.Label1.TabIndex = 7;
			this.Label1.Text = "Utilizador:";
			this.Label2.AutoSize = true;
			this.Label2.Font = new global::System.Drawing.Font("Comic Sans MS", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.ForeColor = global::System.Drawing.Color.DodgerBlue;
			this.Label2.Location = new global::System.Drawing.Point(221, 101);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(102, 27);
			this.Label2.TabIndex = 8;
			this.Label2.Text = "Password:";
			this.TextBox1.AutoCompleteMode = global::System.Windows.Forms.AutoCompleteMode.Suggest;
			this.TextBox1.AutoCompleteSource = global::System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
			this.TextBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox1.Location = new global::System.Drawing.Point(329, 66);
			this.TextBox1.Name = "TextBox1";
			this.TextBox1.Size = new global::System.Drawing.Size(136, 26);
			this.TextBox1.TabIndex = 0;
			this.ToolTip1.SetToolTip(this.TextBox1, "Utilizador Novell");
			this.TextBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox2.Location = new global::System.Drawing.Point(329, 102);
			this.TextBox2.Name = "TextBox2";
			this.TextBox2.PasswordChar = '*';
			this.TextBox2.Size = new global::System.Drawing.Size(136, 26);
			this.TextBox2.TabIndex = 1;
			this.Button1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Button1.Location = new global::System.Drawing.Point(225, 168);
			this.Button1.Name = "Button1";
			this.Button1.Size = new global::System.Drawing.Size(70, 35);
			this.Button1.TabIndex = 3;
			this.Button1.Text = "OK";
			this.Button1.UseVisualStyleBackColor = true;
			this.Button2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Button2.Location = new global::System.Drawing.Point(304, 168);
			this.Button2.Name = "Button2";
			this.Button2.Size = new global::System.Drawing.Size(85, 35);
			this.Button2.TabIndex = 4;
			this.Button2.Text = "LIMPAR";
			this.Button2.UseVisualStyleBackColor = true;
			this.Button3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Button3.Location = new global::System.Drawing.Point(395, 168);
			this.Button3.Name = "Button3";
			this.Button3.Size = new global::System.Drawing.Size(70, 35);
			this.Button3.TabIndex = 5;
			this.Button3.Text = "EXIT";
			this.Button3.UseVisualStyleBackColor = true;
			this.Label3.AutoSize = true;
			this.Label3.Font = new global::System.Drawing.Font("Comic Sans MS", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label3.Location = new global::System.Drawing.Point(221, 26);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(70, 26);
			this.Label3.TabIndex = 6;
			this.Label3.Text = "Label3";
			this.LogoPictureBox.Image = global::BeeTool.My.Resources.Resources.users;
			this.LogoPictureBox.Location = new global::System.Drawing.Point(11, 12);
			this.LogoPictureBox.Name = "LogoPictureBox";
			this.LogoPictureBox.Size = new global::System.Drawing.Size(204, 193);
			this.LogoPictureBox.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.LogoPictureBox.TabIndex = 8;
			this.LogoPictureBox.TabStop = false;
			this.LinkLabel1.AutoSize = true;
			this.LinkLabel1.Location = new global::System.Drawing.Point(223, 140);
			this.LinkLabel1.Name = "LinkLabel1";
			this.LinkLabel1.Size = new global::System.Drawing.Size(222, 13);
			this.LinkLabel1.TabIndex = 2;
			this.LinkLabel1.TabStop = true;
			this.LinkLabel1.Text = "Esqueci-me da senha? Clique para recuperar.";
			this.ToolTip1.AutoPopDelay = 5000;
			this.ToolTip1.InitialDelay = 100;
			this.ToolTip1.ReshowDelay = 100;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			base.ClientSize = new global::System.Drawing.Size(475, 215);
			base.Controls.Add(this.LinkLabel1);
			base.Controls.Add(this.LogoPictureBox);
			base.Controls.Add(this.Label3);
			base.Controls.Add(this.Button3);
			base.Controls.Add(this.Button2);
			base.Controls.Add(this.Button1);
			base.Controls.Add(this.TextBox2);
			base.Controls.Add(this.TextBox1);
			base.Controls.Add(this.Label2);
			base.Controls.Add(this.Label1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "Login";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Login";
			((global::System.ComponentModel.ISupportInitialize)this.LogoPictureBox).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000363 RID: 867
		private global::System.ComponentModel.IContainer components;
	}
}
