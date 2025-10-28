namespace BeeTool
{
	// Token: 0x02000028 RID: 40
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Util_sav_edit : global::System.Windows.Forms.Form
	{
		// Token: 0x06000A9A RID: 2714 RVA: 0x0006B940 File Offset: 0x00069B40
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

		// Token: 0x06000A9B RID: 2715 RVA: 0x0006B990 File Offset: 0x00069B90
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Util_sav_edit));
			this.TextBox1 = new global::System.Windows.Forms.TextBox();
			this.TextBox2 = new global::System.Windows.Forms.TextBox();
			this.TextBox3 = new global::System.Windows.Forms.TextBox();
			this.label_atu = new global::System.Windows.Forms.Label();
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.Inserir = new global::System.Windows.Forms.Button();
			this.Modificar = new global::System.Windows.Forms.Button();
			this.Eliminar = new global::System.Windows.Forms.Button();
			this.Limpar = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
			base.SuspendLayout();
			this.TextBox1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox1.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox1.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox1.Location = new global::System.Drawing.Point(13, 194);
			this.TextBox1.MaxLength = 30;
			this.TextBox1.Name = "TextBox1";
			this.TextBox1.Size = new global::System.Drawing.Size(148, 20);
			this.TextBox1.TabIndex = 0;
			this.TextBox1.Text = "Exemplos";
			this.TextBox1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox2.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox2.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox2.Location = new global::System.Drawing.Point(163, 194);
			this.TextBox2.MaxLength = 545;
			this.TextBox2.Name = "TextBox2";
			this.TextBox2.Size = new global::System.Drawing.Size(228, 20);
			this.TextBox2.TabIndex = 1;
			this.TextBox2.Text = "Problema";
			this.TextBox2.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox3.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.TextBox3.Font = new global::System.Drawing.Font("Courier New", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox3.ForeColor = global::System.Drawing.SystemColors.ControlDarkDark;
			this.TextBox3.Location = new global::System.Drawing.Point(393, 194);
			this.TextBox3.MaxLength = 545;
			this.TextBox3.Name = "TextBox3";
			this.TextBox3.Size = new global::System.Drawing.Size(228, 20);
			this.TextBox3.TabIndex = 2;
			this.TextBox3.Text = "Solução";
			this.TextBox3.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label_atu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label_atu.AutoSize = true;
			this.label_atu.Font = new global::System.Drawing.Font("Courier New", 8.25f);
			this.label_atu.Location = new global::System.Drawing.Point(537, 221);
			this.label_atu.Name = "label_atu";
			this.label_atu.Size = new global::System.Drawing.Size(28, 14);
			this.label_atu.TabIndex = 7;
			this.label_atu.Text = "atu";
			this.DataGridView1.AllowDrop = true;
			this.DataGridView1.AllowUserToAddRows = false;
			this.DataGridView1.AllowUserToDeleteRows = false;
			this.DataGridView1.AllowUserToOrderColumns = true;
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
			this.DataGridView1.Location = new global::System.Drawing.Point(12, 12);
			this.DataGridView1.MultiSelect = false;
			this.DataGridView1.Name = "DataGridView1";
			this.DataGridView1.ReadOnly = true;
			this.DataGridView1.RowHeadersVisible = false;
			this.DataGridView1.RowHeadersWidthSizeMode = global::System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.DataGridView1.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(610, 176);
			this.DataGridView1.TabIndex = 8;
			this.Inserir.Location = new global::System.Drawing.Point(13, 221);
			this.Inserir.Name = "Inserir";
			this.Inserir.Size = new global::System.Drawing.Size(75, 23);
			this.Inserir.TabIndex = 3;
			this.Inserir.Text = "Inserir";
			this.Inserir.UseVisualStyleBackColor = true;
			this.Modificar.Location = new global::System.Drawing.Point(94, 221);
			this.Modificar.Name = "Modificar";
			this.Modificar.Size = new global::System.Drawing.Size(75, 23);
			this.Modificar.TabIndex = 4;
			this.Modificar.Text = "Modificar";
			this.Modificar.UseVisualStyleBackColor = true;
			this.Eliminar.Location = new global::System.Drawing.Point(175, 221);
			this.Eliminar.Name = "Eliminar";
			this.Eliminar.Size = new global::System.Drawing.Size(75, 23);
			this.Eliminar.TabIndex = 5;
			this.Eliminar.Text = "Eliminar";
			this.Eliminar.UseVisualStyleBackColor = true;
			this.Limpar.Location = new global::System.Drawing.Point(256, 221);
			this.Limpar.Name = "Limpar";
			this.Limpar.Size = new global::System.Drawing.Size(75, 23);
			this.Limpar.TabIndex = 6;
			this.Limpar.Text = "Limpar";
			this.Limpar.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(635, 252);
			base.Controls.Add(this.Limpar);
			base.Controls.Add(this.Eliminar);
			base.Controls.Add(this.Modificar);
			base.Controls.Add(this.Inserir);
			base.Controls.Add(this.DataGridView1);
			base.Controls.Add(this.label_atu);
			base.Controls.Add(this.TextBox3);
			base.Controls.Add(this.TextBox2);
			base.Controls.Add(this.TextBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "Util_sav_edit";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Sav Util Exemplos Edit";
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040004DF RID: 1247
		private global::System.ComponentModel.IContainer components;
	}
}
