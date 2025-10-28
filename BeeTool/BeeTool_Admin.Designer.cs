namespace BeeTool
{
	// Token: 0x0200000A RID: 10
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class BeeTool_Admin : global::System.Windows.Forms.Form
	{
		// Token: 0x0600008D RID: 141 RVA: 0x00005650 File Offset: 0x00003850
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

		// Token: 0x0600008E RID: 142 RVA: 0x000056A0 File Offset: 0x000038A0
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.BeeTool_Admin));
			this.TextBox1 = new global::System.Windows.Forms.TextBox();
			this.TextBox2 = new global::System.Windows.Forms.TextBox();
			this.TextBox3 = new global::System.Windows.Forms.TextBox();
			this.label_atu = new global::System.Windows.Forms.Label();
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.TextBox4 = new global::System.Windows.Forms.TextBox();
			this.Inserir = new global::System.Windows.Forms.Button();
			this.Modificar = new global::System.Windows.Forms.Button();
			this.Eliminar = new global::System.Windows.Forms.Button();
			this.Limpar = new global::System.Windows.Forms.Button();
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
			this.label_atu.Location = new global::System.Drawing.Point(321, 221);
			this.label_atu.Name = "label_atu";
			this.label_atu.Size = new global::System.Drawing.Size(28, 14);
			this.label_atu.TabIndex = 8;
			this.label_atu.Text = "atu";
			this.DataGridView1.AllowUserToAddRows = false;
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
			this.DataGridView1.RowHeadersVisible = false;
			this.DataGridView1.RowHeadersWidthSizeMode = global::System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.DataGridView1.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(385, 176);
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
			this.Inserir.Location = new global::System.Drawing.Point(13, 234);
			this.Inserir.Name = "Inserir";
			this.Inserir.Size = new global::System.Drawing.Size(75, 23);
			this.Inserir.TabIndex = 4;
			this.Inserir.Text = "Inserir";
			this.Inserir.UseVisualStyleBackColor = true;
			this.Modificar.Location = new global::System.Drawing.Point(94, 234);
			this.Modificar.Name = "Modificar";
			this.Modificar.Size = new global::System.Drawing.Size(75, 23);
			this.Modificar.TabIndex = 5;
			this.Modificar.Text = "Modificar";
			this.Modificar.UseVisualStyleBackColor = true;
			this.Eliminar.Location = new global::System.Drawing.Point(175, 234);
			this.Eliminar.Name = "Eliminar";
			this.Eliminar.Size = new global::System.Drawing.Size(75, 23);
			this.Eliminar.TabIndex = 6;
			this.Eliminar.Text = "Eliminar";
			this.Eliminar.UseVisualStyleBackColor = true;
			this.Limpar.Location = new global::System.Drawing.Point(256, 234);
			this.Limpar.Name = "Limpar";
			this.Limpar.Size = new global::System.Drawing.Size(75, 23);
			this.Limpar.TabIndex = 7;
			this.Limpar.Text = "Limpar";
			this.Limpar.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(419, 275);
			base.Controls.Add(this.Limpar);
			base.Controls.Add(this.Eliminar);
			base.Controls.Add(this.Modificar);
			base.Controls.Add(this.Inserir);
			base.Controls.Add(this.TextBox4);
			base.Controls.Add(this.DataGridView1);
			base.Controls.Add(this.label_atu);
			base.Controls.Add(this.TextBox3);
			base.Controls.Add(this.TextBox2);
			base.Controls.Add(this.TextBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "BeeTool_Admin";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BeeTool_Admin";
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400001E RID: 30
		private global::System.ComponentModel.IContainer components;
	}
}
