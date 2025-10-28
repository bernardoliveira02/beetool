namespace BeeTool
{
	// Token: 0x02000026 RID: 38
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Telef_Pdv : global::System.Windows.Forms.Form
	{
		// Token: 0x060009D5 RID: 2517 RVA: 0x00065880 File Offset: 0x00063A80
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

		// Token: 0x060009D6 RID: 2518 RVA: 0x000658D0 File Offset: 0x00063AD0
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Telef_Pdv));
			this.TextBox1 = new global::System.Windows.Forms.TextBox();
			this.TextBox2 = new global::System.Windows.Forms.TextBox();
			this.TextBox3 = new global::System.Windows.Forms.TextBox();
			this.TextBox4 = new global::System.Windows.Forms.TextBox();
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.TextBox5 = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.ssdminumero = new global::System.Windows.Forms.TextBox();
			this.ptnumero = new global::System.Windows.Forms.TextBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.TextBox6 = new global::System.Windows.Forms.TextBox();
			this.ptnumero2 = new global::System.Windows.Forms.TextBox();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
			base.SuspendLayout();
			this.TextBox1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox1.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox1.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox1.Location = new global::System.Drawing.Point(15, 12);
			this.TextBox1.MaxLength = 6;
			this.TextBox1.Name = "TextBox1";
			this.TextBox1.Size = new global::System.Drawing.Size(60, 20);
			this.TextBox1.TabIndex = 1;
			this.TextBox1.Text = "Nº Pdv";
			this.TextBox1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox2.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox2.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox2.Location = new global::System.Drawing.Point(79, 12);
			this.TextBox2.MaxLength = 2;
			this.TextBox2.Name = "TextBox2";
			this.TextBox2.Size = new global::System.Drawing.Size(65, 20);
			this.TextBox2.TabIndex = 2;
			this.TextBox2.Text = "Insignia";
			this.TextBox2.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox3.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox3.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox3.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox3.Location = new global::System.Drawing.Point(150, 12);
			this.TextBox3.MaxLength = 9;
			this.TextBox3.Name = "TextBox3";
			this.TextBox3.Size = new global::System.Drawing.Size(180, 20);
			this.TextBox3.TabIndex = 3;
			this.TextBox3.Text = "Nome Pdv";
			this.TextBox3.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox4.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox4.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox4.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox4.Location = new global::System.Drawing.Point(336, 12);
			this.TextBox4.MaxLength = 11;
			this.TextBox4.Name = "TextBox4";
			this.TextBox4.Size = new global::System.Drawing.Size(65, 20);
			this.TextBox4.TabIndex = 4;
			this.TextBox4.Text = "Telefone";
			this.TextBox4.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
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
			this.DataGridView1.Location = new global::System.Drawing.Point(12, 38);
			this.DataGridView1.MultiSelect = false;
			this.DataGridView1.Name = "DataGridView1";
			this.DataGridView1.ReadOnly = true;
			this.DataGridView1.RowHeadersVisible = false;
			this.DataGridView1.RowHeadersWidthSizeMode = global::System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.DataGridView1.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(486, 181);
			this.DataGridView1.TabIndex = 7;
			this.TextBox5.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox5.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox5.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox5.Location = new global::System.Drawing.Point(407, 12);
			this.TextBox5.MaxLength = 11;
			this.TextBox5.Name = "TextBox5";
			this.TextBox5.Size = new global::System.Drawing.Size(65, 20);
			this.TextBox5.TabIndex = 5;
			this.TextBox5.Text = "Fax";
			this.TextBox5.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.Label1.AutoSize = true;
			this.Label1.Location = new global::System.Drawing.Point(12, 226);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(47, 13);
			this.Label1.TabIndex = 8;
			this.Label1.Text = "SSDMI -";
			this.ssdminumero.BackColor = global::System.Drawing.Color.Gainsboro;
			this.ssdminumero.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.ssdminumero.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.ssdminumero.Location = new global::System.Drawing.Point(65, 224);
			this.ssdminumero.Name = "ssdminumero";
			this.ssdminumero.ReadOnly = true;
			this.ssdminumero.Size = new global::System.Drawing.Size(72, 14);
			this.ssdminumero.TabIndex = 9;
			this.ssdminumero.Text = "0249810078";
			this.ptnumero.BackColor = global::System.Drawing.Color.Gainsboro;
			this.ptnumero.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.ptnumero.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.ptnumero.Location = new global::System.Drawing.Point(224, 224);
			this.ptnumero.Name = "ptnumero";
			this.ptnumero.ReadOnly = true;
			this.ptnumero.Size = new global::System.Drawing.Size(43, 14);
			this.ptnumero.TabIndex = 11;
			this.ptnumero.Text = "016206";
			this.Label2.AutoSize = true;
			this.Label2.Location = new global::System.Drawing.Point(147, 226);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(71, 13);
			this.Label2.TabIndex = 10;
			this.Label2.Text = "PT (Avarias) -";
			this.TextBox6.BackColor = global::System.Drawing.Color.Gainsboro;
			this.TextBox6.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.TextBox6.Enabled = false;
			this.TextBox6.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox6.Location = new global::System.Drawing.Point(273, 221);
			this.TextBox6.Name = "TextBox6";
			this.TextBox6.ReadOnly = true;
			this.TextBox6.Size = new global::System.Drawing.Size(10, 19);
			this.TextBox6.TabIndex = 12;
			this.TextBox6.Text = "/";
			this.ptnumero2.BackColor = global::System.Drawing.Color.Gainsboro;
			this.ptnumero2.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.ptnumero2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.ptnumero2.Location = new global::System.Drawing.Point(289, 224);
			this.ptnumero2.Name = "ptnumero2";
			this.ptnumero2.ReadOnly = true;
			this.ptnumero2.Size = new global::System.Drawing.Size(77, 14);
			this.ptnumero2.TabIndex = 13;
			this.ptnumero2.Text = "0800206500";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(510, 244);
			base.Controls.Add(this.ptnumero2);
			base.Controls.Add(this.TextBox6);
			base.Controls.Add(this.ptnumero);
			base.Controls.Add(this.Label2);
			base.Controls.Add(this.ssdminumero);
			base.Controls.Add(this.Label1);
			base.Controls.Add(this.TextBox5);
			base.Controls.Add(this.DataGridView1);
			base.Controls.Add(this.TextBox4);
			base.Controls.Add(this.TextBox3);
			base.Controls.Add(this.TextBox2);
			base.Controls.Add(this.TextBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "Telef_Pdv";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Lista de Telefone PDV's";
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400049F RID: 1183
		private global::System.ComponentModel.IContainer components;
	}
}
