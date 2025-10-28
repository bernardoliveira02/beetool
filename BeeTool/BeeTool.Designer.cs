namespace BeeTool
{
	// Token: 0x02000009 RID: 9
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class BeeTool : global::System.Windows.Forms.Form
	{
		// Token: 0x0600004B RID: 75 RVA: 0x0000308C File Offset: 0x0000128C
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

		// Token: 0x0600004C RID: 76 RVA: 0x000030DC File Offset: 0x000012DC
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.BeeTool));
			this.TextBox1 = new global::System.Windows.Forms.TextBox();
			this.TextBox2 = new global::System.Windows.Forms.TextBox();
			this.TextBox3 = new global::System.Windows.Forms.TextBox();
			this.label_atu = new global::System.Windows.Forms.Label();
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.TextBox4 = new global::System.Windows.Forms.TextBox();
			this.TextBox5 = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.bt_Login = new global::System.Windows.Forms.Button();
			this.alt_senha = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
			base.SuspendLayout();
			this.TextBox1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox1.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox1.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox1.Location = new global::System.Drawing.Point(13, 7);
			this.TextBox1.MaxLength = 9;
			this.TextBox1.Name = "TextBox1";
			this.TextBox1.Size = new global::System.Drawing.Size(65, 20);
			this.TextBox1.TabIndex = 0;
			this.TextBox1.Text = "Telefone";
			this.TextBox1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox2.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox2.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox2.Location = new global::System.Drawing.Point(83, 7);
			this.TextBox2.MaxLength = 25;
			this.TextBox2.Name = "TextBox2";
			this.TextBox2.Size = new global::System.Drawing.Size(105, 20);
			this.TextBox2.TabIndex = 1;
			this.TextBox2.Text = "Utilizador";
			this.TextBox2.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox3.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox3.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox3.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox3.Location = new global::System.Drawing.Point(193, 7);
			this.TextBox3.MaxLength = 8;
			this.TextBox3.Name = "TextBox3";
			this.TextBox3.Size = new global::System.Drawing.Size(60, 20);
			this.TextBox3.TabIndex = 2;
			this.TextBox3.Text = "Login";
			this.TextBox3.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label_atu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label_atu.AutoSize = true;
			this.label_atu.Font = new global::System.Drawing.Font("Courier New", 8.25f);
			this.label_atu.Location = new global::System.Drawing.Point(495, 215);
			this.label_atu.Name = "label_atu";
			this.label_atu.Size = new global::System.Drawing.Size(28, 14);
			this.label_atu.TabIndex = 7;
			this.label_atu.Text = "atu";
			this.DataGridView1.AllowUserToAddRows = false;
			this.DataGridView1.AllowUserToDeleteRows = false;
			this.DataGridView1.AllowUserToOrderColumns = true;
			this.DataGridView1.AllowUserToResizeColumns = false;
			this.DataGridView1.AllowUserToResizeRows = false;
			this.DataGridView1.BackgroundColor = global::System.Drawing.Color.WhiteSmoke;
			this.DataGridView1.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.DataGridView1.CellBorderStyle = global::System.Windows.Forms.DataGridViewCellBorderStyle.None;
			DataGridViewCellStyle.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			DataGridViewCellStyle.BackColor = global::System.Drawing.SystemColors.ActiveBorder;
			DataGridViewCellStyle.Font = new global::System.Drawing.Font("Courier New", 8.25f);
			DataGridViewCellStyle.ForeColor = global::System.Drawing.SystemColors.WindowText;
			DataGridViewCellStyle.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			DataGridViewCellStyle.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			DataGridViewCellStyle.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle;
			this.DataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridView1.Location = new global::System.Drawing.Point(12, 42);
			this.DataGridView1.MultiSelect = false;
			this.DataGridView1.Name = "DataGridView1";
			this.DataGridView1.ReadOnly = true;
			this.DataGridView1.RowHeadersVisible = false;
			this.DataGridView1.RowHeadersWidthSizeMode = global::System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.DataGridView1.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(565, 170);
			this.DataGridView1.TabIndex = 9;
			this.TextBox4.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox4.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox4.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox4.Location = new global::System.Drawing.Point(258, 7);
			this.TextBox4.MaxLength = 8;
			this.TextBox4.Name = "TextBox4";
			this.TextBox4.Size = new global::System.Drawing.Size(125, 20);
			this.TextBox4.TabIndex = 3;
			this.TextBox4.Text = "Departamento";
			this.TextBox4.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox5.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox5.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox5.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox5.Location = new global::System.Drawing.Point(389, 7);
			this.TextBox5.MaxLength = 13;
			this.TextBox5.Name = "TextBox5";
			this.TextBox5.Size = new global::System.Drawing.Size(105, 20);
			this.TextBox5.TabIndex = 4;
			this.TextBox5.Text = "Nome do PC";
			this.TextBox5.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.Location = new global::System.Drawing.Point(13, 223);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(45, 16);
			this.Label1.TabIndex = 5;
			this.Label1.Text = "label1";
			this.bt_Login.Image = (global::System.Drawing.Image)resources.GetObject("bt_Login.Image");
			this.bt_Login.Location = new global::System.Drawing.Point(542, 3);
			this.bt_Login.Name = "bt_Login";
			this.bt_Login.Size = new global::System.Drawing.Size(35, 37);
			this.bt_Login.TabIndex = 8;
			this.bt_Login.UseVisualStyleBackColor = true;
			this.alt_senha.Location = new global::System.Drawing.Point(258, 218);
			this.alt_senha.Name = "alt_senha";
			this.alt_senha.Size = new global::System.Drawing.Size(81, 23);
			this.alt_senha.TabIndex = 6;
			this.alt_senha.Text = "Alterar Senha";
			this.alt_senha.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(593, 245);
			base.Controls.Add(this.alt_senha);
			base.Controls.Add(this.Label1);
			base.Controls.Add(this.bt_Login);
			base.Controls.Add(this.TextBox5);
			base.Controls.Add(this.TextBox4);
			base.Controls.Add(this.DataGridView1);
			base.Controls.Add(this.label_atu);
			base.Controls.Add(this.TextBox3);
			base.Controls.Add(this.TextBox2);
			base.Controls.Add(this.TextBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "BeeTool";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BeeTool";
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400000D RID: 13
		private global::System.ComponentModel.IContainer components;
	}
}
