namespace BeeTool
{
	// Token: 0x02000016 RID: 22
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Hist_Entrada_Software : global::System.Windows.Forms.Form
	{
		// Token: 0x060005F9 RID: 1529 RVA: 0x000456D8 File Offset: 0x000438D8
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

		// Token: 0x060005FA RID: 1530 RVA: 0x00045728 File Offset: 0x00043928
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Hist_Entrada_Software));
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.Lb_departamento_software = new global::System.Windows.Forms.Label();
			this.Lb_utilizador_software = new global::System.Windows.Forms.Label();
			this.Tb_utilizador = new global::System.Windows.Forms.TextBox();
			this.Cb_departamento = new global::System.Windows.Forms.ComboBox();
			this.Lb_sn_software = new global::System.Windows.Forms.Label();
			this.Tb_sn_software = new global::System.Windows.Forms.TextBox();
			this.Lb_empresa_software = new global::System.Windows.Forms.Label();
			this.Cb_empresa = new global::System.Windows.Forms.ComboBox();
			this.Gb_Pesquisa = new global::System.Windows.Forms.GroupBox();
			this.Cb_tipo_software = new global::System.Windows.Forms.ComboBox();
			this.Lb_tipo_software = new global::System.Windows.Forms.Label();
			this.Limpar = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
			this.Gb_Pesquisa.SuspendLayout();
			base.SuspendLayout();
			this.DataGridView1.AllowUserToAddRows = false;
			this.DataGridView1.AllowUserToDeleteRows = false;
			this.DataGridView1.AllowUserToResizeColumns = false;
			this.DataGridView1.AllowUserToResizeRows = false;
			this.DataGridView1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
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
			this.DataGridView1.Location = new global::System.Drawing.Point(12, 155);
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
			this.DataGridView1.RowHeadersWidthSizeMode = global::System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.DataGridView1.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(714, 192);
			this.DataGridView1.TabIndex = 6;
			this.Lb_departamento_software.AutoSize = true;
			this.Lb_departamento_software.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_departamento_software.Location = new global::System.Drawing.Point(322, 53);
			this.Lb_departamento_software.Name = "Lb_departamento_software";
			this.Lb_departamento_software.Size = new global::System.Drawing.Size(159, 25);
			this.Lb_departamento_software.TabIndex = 8;
			this.Lb_departamento_software.Text = "Departamento :";
			this.Lb_utilizador_software.AutoSize = true;
			this.Lb_utilizador_software.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_utilizador_software.Location = new global::System.Drawing.Point(322, 16);
			this.Lb_utilizador_software.Name = "Lb_utilizador_software";
			this.Lb_utilizador_software.Size = new global::System.Drawing.Size(114, 25);
			this.Lb_utilizador_software.TabIndex = 6;
			this.Lb_utilizador_software.Text = "Utilizador :";
			this.Tb_utilizador.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb_utilizador.Location = new global::System.Drawing.Point(442, 13);
			this.Tb_utilizador.MaxLength = 45;
			this.Tb_utilizador.Name = "Tb_utilizador";
			this.Tb_utilizador.Size = new global::System.Drawing.Size(121, 31);
			this.Tb_utilizador.TabIndex = 7;
			this.Cb_departamento.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_departamento.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_departamento.FormattingEnabled = true;
			this.Cb_departamento.Location = new global::System.Drawing.Point(487, 50);
			this.Cb_departamento.Name = "Cb_departamento";
			this.Cb_departamento.Size = new global::System.Drawing.Size(205, 28);
			this.Cb_departamento.TabIndex = 9;
			this.Lb_sn_software.AutoSize = true;
			this.Lb_sn_software.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_sn_software.Location = new global::System.Drawing.Point(7, 47);
			this.Lb_sn_software.Name = "Lb_sn_software";
			this.Lb_sn_software.Size = new global::System.Drawing.Size(65, 25);
			this.Lb_sn_software.TabIndex = 4;
			this.Lb_sn_software.Text = "S /N :";
			this.Tb_sn_software.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb_sn_software.Location = new global::System.Drawing.Point(92, 47);
			this.Tb_sn_software.MaxLength = 45;
			this.Tb_sn_software.Name = "Tb_sn_software";
			this.Tb_sn_software.Size = new global::System.Drawing.Size(121, 31);
			this.Tb_sn_software.TabIndex = 5;
			this.Lb_empresa_software.AutoSize = true;
			this.Lb_empresa_software.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_empresa_software.Location = new global::System.Drawing.Point(322, 83);
			this.Lb_empresa_software.Name = "Lb_empresa_software";
			this.Lb_empresa_software.Size = new global::System.Drawing.Size(109, 25);
			this.Lb_empresa_software.TabIndex = 10;
			this.Lb_empresa_software.Text = "Empresa :";
			this.Cb_empresa.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_empresa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_empresa.FormattingEnabled = true;
			this.Cb_empresa.Location = new global::System.Drawing.Point(487, 84);
			this.Cb_empresa.Name = "Cb_empresa";
			this.Cb_empresa.Size = new global::System.Drawing.Size(205, 28);
			this.Cb_empresa.TabIndex = 11;
			this.Gb_Pesquisa.Controls.Add(this.Cb_tipo_software);
			this.Gb_Pesquisa.Controls.Add(this.Lb_tipo_software);
			this.Gb_Pesquisa.Controls.Add(this.Limpar);
			this.Gb_Pesquisa.Controls.Add(this.Cb_empresa);
			this.Gb_Pesquisa.Controls.Add(this.Lb_empresa_software);
			this.Gb_Pesquisa.Controls.Add(this.Lb_utilizador_software);
			this.Gb_Pesquisa.Controls.Add(this.Lb_departamento_software);
			this.Gb_Pesquisa.Controls.Add(this.Tb_utilizador);
			this.Gb_Pesquisa.Controls.Add(this.Cb_departamento);
			this.Gb_Pesquisa.Controls.Add(this.Tb_sn_software);
			this.Gb_Pesquisa.Controls.Add(this.Lb_sn_software);
			this.Gb_Pesquisa.Location = new global::System.Drawing.Point(12, 12);
			this.Gb_Pesquisa.Name = "Gb_Pesquisa";
			this.Gb_Pesquisa.Size = new global::System.Drawing.Size(708, 130);
			this.Gb_Pesquisa.TabIndex = 5;
			this.Gb_Pesquisa.TabStop = false;
			this.Gb_Pesquisa.Text = "Pesquisa";
			this.Cb_tipo_software.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_tipo_software.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_tipo_software.FormattingEnabled = true;
			this.Cb_tipo_software.Location = new global::System.Drawing.Point(92, 13);
			this.Cb_tipo_software.Name = "Cb_tipo_software";
			this.Cb_tipo_software.Size = new global::System.Drawing.Size(200, 28);
			this.Cb_tipo_software.TabIndex = 15;
			this.Lb_tipo_software.AutoSize = true;
			this.Lb_tipo_software.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_tipo_software.Location = new global::System.Drawing.Point(6, 16);
			this.Lb_tipo_software.Name = "Lb_tipo_software";
			this.Lb_tipo_software.Size = new global::System.Drawing.Size(66, 25);
			this.Lb_tipo_software.TabIndex = 14;
			this.Lb_tipo_software.Text = "Tipo :";
			this.Limpar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Limpar.Location = new global::System.Drawing.Point(11, 84);
			this.Limpar.Name = "Limpar";
			this.Limpar.Size = new global::System.Drawing.Size(103, 35);
			this.Limpar.TabIndex = 12;
			this.Limpar.Text = "Limpar";
			this.Limpar.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(737, 359);
			base.Controls.Add(this.Gb_Pesquisa);
			base.Controls.Add(this.DataGridView1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "Hist_Entrada_Software";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Histórico de Entrada - Software";
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			this.Gb_Pesquisa.ResumeLayout(false);
			this.Gb_Pesquisa.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040002EB RID: 747
		private global::System.ComponentModel.IContainer components;
	}
}
