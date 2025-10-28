namespace BeeTool
{
	// Token: 0x02000014 RID: 20
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Gestao : global::System.Windows.Forms.Form
	{
		// Token: 0x06000573 RID: 1395 RVA: 0x00039A94 File Offset: 0x00037C94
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

		// Token: 0x06000574 RID: 1396 RVA: 0x00039AE4 File Offset: 0x00037CE4
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Gestao));
			this.Gb_valores_bd = new global::System.Windows.Forms.GroupBox();
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.Gb2 = new global::System.Windows.Forms.GroupBox();
			this.Tb3 = new global::System.Windows.Forms.TextBox();
			this.Lb3 = new global::System.Windows.Forms.Label();
			this.Pb1 = new global::System.Windows.Forms.PictureBox();
			this.Pb4 = new global::System.Windows.Forms.PictureBox();
			this.Pb3 = new global::System.Windows.Forms.PictureBox();
			this.Limpar = new global::System.Windows.Forms.Button();
			this.Eliminar = new global::System.Windows.Forms.Button();
			this.Modificar = new global::System.Windows.Forms.Button();
			this.Tb1 = new global::System.Windows.Forms.TextBox();
			this.Lb2 = new global::System.Windows.Forms.Label();
			this.Lb1 = new global::System.Windows.Forms.Label();
			this.Tb2 = new global::System.Windows.Forms.TextBox();
			this.Inserir = new global::System.Windows.Forms.Button();
			this.Pb2 = new global::System.Windows.Forms.PictureBox();
			this.Cb_itens = new global::System.Windows.Forms.ComboBox();
			this.Gb1 = new global::System.Windows.Forms.GroupBox();
			this.Gb_valores_bd.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
			this.Gb2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.Pb1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.Pb4).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.Pb3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.Pb2).BeginInit();
			this.Gb1.SuspendLayout();
			base.SuspendLayout();
			this.Gb_valores_bd.Controls.Add(this.DataGridView1);
			this.Gb_valores_bd.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Gb_valores_bd.Location = new global::System.Drawing.Point(12, 12);
			this.Gb_valores_bd.Name = "Gb_valores_bd";
			this.Gb_valores_bd.Size = new global::System.Drawing.Size(480, 462);
			this.Gb_valores_bd.TabIndex = 4;
			this.Gb_valores_bd.TabStop = false;
			this.Gb_valores_bd.Text = "Existente na BD :";
			this.DataGridView1.AllowUserToAddRows = false;
			this.DataGridView1.AllowUserToDeleteRows = false;
			this.DataGridView1.AllowUserToResizeColumns = false;
			this.DataGridView1.AllowUserToResizeRows = false;
			this.DataGridView1.AutoSizeColumnsMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
			this.DataGridView1.AutoSizeRowsMode = global::System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.DataGridView1.BackgroundColor = global::System.Drawing.SystemColors.ButtonFace;
			this.DataGridView1.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			DataGridViewCellStyle.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			DataGridViewCellStyle.BackColor = global::System.Drawing.Color.Gainsboro;
			DataGridViewCellStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			DataGridViewCellStyle.ForeColor = global::System.Drawing.SystemColors.WindowText;
			DataGridViewCellStyle.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			DataGridViewCellStyle.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			DataGridViewCellStyle.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle;
			this.DataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridView1.Cursor = global::System.Windows.Forms.Cursors.Default;
			this.DataGridView1.EditMode = global::System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.DataGridView1.Location = new global::System.Drawing.Point(22, 30);
			this.DataGridView1.MultiSelect = false;
			this.DataGridView1.Name = "DataGridView1";
			DataGridViewCellStyle2.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			DataGridViewCellStyle2.BackColor = global::System.Drawing.SystemColors.Control;
			DataGridViewCellStyle2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			DataGridViewCellStyle2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			DataGridViewCellStyle2.SelectionBackColor = global::System.Drawing.SystemColors.ControlLight;
			DataGridViewCellStyle2.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			DataGridViewCellStyle2.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle2;
			this.DataGridView1.RowHeadersVisible = false;
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(436, 410);
			this.DataGridView1.TabIndex = 1;
			this.Gb2.Controls.Add(this.Tb3);
			this.Gb2.Controls.Add(this.Lb3);
			this.Gb2.Controls.Add(this.Pb1);
			this.Gb2.Controls.Add(this.Pb4);
			this.Gb2.Controls.Add(this.Pb3);
			this.Gb2.Controls.Add(this.Limpar);
			this.Gb2.Controls.Add(this.Eliminar);
			this.Gb2.Controls.Add(this.Modificar);
			this.Gb2.Controls.Add(this.Tb1);
			this.Gb2.Controls.Add(this.Lb2);
			this.Gb2.Controls.Add(this.Lb1);
			this.Gb2.Controls.Add(this.Tb2);
			this.Gb2.Controls.Add(this.Inserir);
			this.Gb2.Controls.Add(this.Pb2);
			this.Gb2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Gb2.Location = new global::System.Drawing.Point(518, 102);
			this.Gb2.Name = "Gb2";
			this.Gb2.Size = new global::System.Drawing.Size(231, 372);
			this.Gb2.TabIndex = 3;
			this.Gb2.TabStop = false;
			this.Gb2.Text = "Dados :";
			this.Tb3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb3.Location = new global::System.Drawing.Point(6, 190);
			this.Tb3.MaxLength = 45;
			this.Tb3.Name = "Tb3";
			this.Tb3.Size = new global::System.Drawing.Size(219, 29);
			this.Tb3.TabIndex = 13;
			this.Tb3.Visible = false;
			this.Lb3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb3.Location = new global::System.Drawing.Point(56, 157);
			this.Lb3.Name = "Lb3";
			this.Lb3.Size = new global::System.Drawing.Size(130, 30);
			this.Lb3.TabIndex = 12;
			this.Lb3.Text = "Modelo";
			this.Lb3.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.Lb3.Visible = false;
			this.Pb1.Location = new global::System.Drawing.Point(6, 242);
			this.Pb1.Name = "Pb1";
			this.Pb1.Size = new global::System.Drawing.Size(105, 60);
			this.Pb1.TabIndex = 8;
			this.Pb1.TabStop = false;
			this.Pb4.Location = new global::System.Drawing.Point(120, 308);
			this.Pb4.Name = "Pb4";
			this.Pb4.Size = new global::System.Drawing.Size(105, 60);
			this.Pb4.TabIndex = 11;
			this.Pb4.TabStop = false;
			this.Pb3.Location = new global::System.Drawing.Point(6, 308);
			this.Pb3.Name = "Pb3";
			this.Pb3.Size = new global::System.Drawing.Size(105, 60);
			this.Pb3.TabIndex = 10;
			this.Pb3.TabStop = false;
			this.Limpar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Limpar.Location = new global::System.Drawing.Point(115, 225);
			this.Limpar.Name = "Limpar";
			this.Limpar.Size = new global::System.Drawing.Size(110, 35);
			this.Limpar.TabIndex = 7;
			this.Limpar.Text = "LIMPAR";
			this.Limpar.UseVisualStyleBackColor = true;
			this.Eliminar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Eliminar.Location = new global::System.Drawing.Point(6, 266);
			this.Eliminar.Name = "Eliminar";
			this.Eliminar.Size = new global::System.Drawing.Size(110, 35);
			this.Eliminar.TabIndex = 6;
			this.Eliminar.Text = "ELIMINAR";
			this.Eliminar.UseVisualStyleBackColor = true;
			this.Modificar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Modificar.Location = new global::System.Drawing.Point(115, 266);
			this.Modificar.Name = "Modificar";
			this.Modificar.Size = new global::System.Drawing.Size(110, 35);
			this.Modificar.TabIndex = 5;
			this.Modificar.Text = "MODIFICAR";
			this.Modificar.UseVisualStyleBackColor = true;
			this.Tb1.Enabled = false;
			this.Tb1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb1.Location = new global::System.Drawing.Point(6, 60);
			this.Tb1.MaxLength = 45;
			this.Tb1.Name = "Tb1";
			this.Tb1.Size = new global::System.Drawing.Size(219, 29);
			this.Tb1.TabIndex = 2;
			this.Lb2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb2.Location = new global::System.Drawing.Point(56, 92);
			this.Lb2.Name = "Lb2";
			this.Lb2.Size = new global::System.Drawing.Size(130, 30);
			this.Lb2.TabIndex = 1;
			this.Lb2.Text = "Departamento";
			this.Lb2.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.Lb2.Visible = false;
			this.Lb1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb1.Location = new global::System.Drawing.Point(56, 27);
			this.Lb1.Name = "Lb1";
			this.Lb1.Size = new global::System.Drawing.Size(130, 30);
			this.Lb1.TabIndex = 0;
			this.Lb1.Text = "Label1";
			this.Lb1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.Lb1.Visible = false;
			this.Tb2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb2.Location = new global::System.Drawing.Point(6, 125);
			this.Tb2.MaxLength = 45;
			this.Tb2.Name = "Tb2";
			this.Tb2.Size = new global::System.Drawing.Size(219, 29);
			this.Tb2.TabIndex = 3;
			this.Tb2.Visible = false;
			this.Inserir.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Inserir.Location = new global::System.Drawing.Point(6, 225);
			this.Inserir.Name = "Inserir";
			this.Inserir.Size = new global::System.Drawing.Size(110, 35);
			this.Inserir.TabIndex = 4;
			this.Inserir.Text = "INSERIR";
			this.Inserir.UseVisualStyleBackColor = true;
			this.Pb2.Location = new global::System.Drawing.Point(120, 242);
			this.Pb2.Name = "Pb2";
			this.Pb2.Size = new global::System.Drawing.Size(105, 60);
			this.Pb2.TabIndex = 9;
			this.Pb2.TabStop = false;
			this.Cb_itens.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_itens.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_itens.FormattingEnabled = true;
			this.Cb_itens.Items.AddRange(new object[]
			{
				"",
				"Computadores",
				"Grupos",
				"Office",
				"Perifericos",
				"Software"
			});
			this.Cb_itens.Location = new global::System.Drawing.Point(14, 30);
			this.Cb_itens.Name = "Cb_itens";
			this.Cb_itens.Size = new global::System.Drawing.Size(205, 33);
			this.Cb_itens.TabIndex = 23;
			this.Gb1.Controls.Add(this.Cb_itens);
			this.Gb1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Gb1.Location = new global::System.Drawing.Point(518, 12);
			this.Gb1.Name = "Gb1";
			this.Gb1.Size = new global::System.Drawing.Size(231, 74);
			this.Gb1.TabIndex = 24;
			this.Gb1.TabStop = false;
			this.Gb1.Text = "Itens a alterar :";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(764, 486);
			base.Controls.Add(this.Gb1);
			base.Controls.Add(this.Gb2);
			base.Controls.Add(this.Gb_valores_bd);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "Gestao";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Gestão Administrativa";
			this.Gb_valores_bd.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			this.Gb2.ResumeLayout(false);
			this.Gb2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.Pb1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.Pb4).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.Pb3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.Pb2).EndInit();
			this.Gb1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040002A5 RID: 677
		private global::System.ComponentModel.IContainer components;
	}
}
