namespace BeeTool
{
	// Token: 0x02000015 RID: 21
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Hist_Entrada_pc : global::System.Windows.Forms.Form
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x0003D4EC File Offset: 0x0003B6EC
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

		// Token: 0x060005AF RID: 1455 RVA: 0x0003D53C File Offset: 0x0003B73C
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Hist_Entrada_pc));
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.Pesquisar = new global::System.Windows.Forms.Button();
			this.Lb_departamento_pc = new global::System.Windows.Forms.Label();
			this.Lb_utilizador_pc = new global::System.Windows.Forms.Label();
			this.Cb_marca = new global::System.Windows.Forms.ComboBox();
			this.Lb_marca_pc = new global::System.Windows.Forms.Label();
			this.Tb_utilizador = new global::System.Windows.Forms.TextBox();
			this.Cb_departamento = new global::System.Windows.Forms.ComboBox();
			this.Lb_sn_pc = new global::System.Windows.Forms.Label();
			this.Tb_sn = new global::System.Windows.Forms.TextBox();
			this.rb_pc = new global::System.Windows.Forms.RadioButton();
			this.rb_periferico = new global::System.Windows.Forms.RadioButton();
			this.rb_monitor = new global::System.Windows.Forms.RadioButton();
			this.Cb_modelo = new global::System.Windows.Forms.ComboBox();
			this.Lb_modelo_pc = new global::System.Windows.Forms.Label();
			this.Lb_empresa_pc = new global::System.Windows.Forms.Label();
			this.Cb_empresa = new global::System.Windows.Forms.ComboBox();
			this.Gb_Pesquisa = new global::System.Windows.Forms.GroupBox();
			this.Limpar = new global::System.Windows.Forms.Button();
			this.Button1 = new global::System.Windows.Forms.Button();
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
			this.DataGridView1.Location = new global::System.Drawing.Point(11, 186);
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
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(714, 192);
			this.DataGridView1.TabIndex = 6;
			this.Pesquisar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Pesquisar.Location = new global::System.Drawing.Point(436, 12);
			this.Pesquisar.Name = "Pesquisar";
			this.Pesquisar.Size = new global::System.Drawing.Size(107, 35);
			this.Pesquisar.TabIndex = 4;
			this.Pesquisar.Text = "Pesquisar";
			this.Pesquisar.UseVisualStyleBackColor = true;
			this.Lb_departamento_pc.AutoSize = true;
			this.Lb_departamento_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_departamento_pc.Location = new global::System.Drawing.Point(223, 53);
			this.Lb_departamento_pc.Name = "Lb_departamento_pc";
			this.Lb_departamento_pc.Size = new global::System.Drawing.Size(159, 25);
			this.Lb_departamento_pc.TabIndex = 8;
			this.Lb_departamento_pc.Text = "Departamento :";
			this.Lb_utilizador_pc.AutoSize = true;
			this.Lb_utilizador_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_utilizador_pc.Location = new global::System.Drawing.Point(223, 16);
			this.Lb_utilizador_pc.Name = "Lb_utilizador_pc";
			this.Lb_utilizador_pc.Size = new global::System.Drawing.Size(114, 25);
			this.Lb_utilizador_pc.TabIndex = 6;
			this.Lb_utilizador_pc.Text = "Utilizador :";
			this.Cb_marca.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_marca.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_marca.FormattingEnabled = true;
			this.Cb_marca.Location = new global::System.Drawing.Point(96, 13);
			this.Cb_marca.Name = "Cb_marca";
			this.Cb_marca.Size = new global::System.Drawing.Size(121, 28);
			this.Cb_marca.TabIndex = 1;
			this.Lb_marca_pc.AutoSize = true;
			this.Lb_marca_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_marca_pc.Location = new global::System.Drawing.Point(6, 16);
			this.Lb_marca_pc.Name = "Lb_marca_pc";
			this.Lb_marca_pc.Size = new global::System.Drawing.Size(84, 25);
			this.Lb_marca_pc.TabIndex = 0;
			this.Lb_marca_pc.Text = "Marca :";
			this.Tb_utilizador.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb_utilizador.Location = new global::System.Drawing.Point(343, 13);
			this.Tb_utilizador.MaxLength = 45;
			this.Tb_utilizador.Name = "Tb_utilizador";
			this.Tb_utilizador.Size = new global::System.Drawing.Size(121, 31);
			this.Tb_utilizador.TabIndex = 7;
			this.Cb_departamento.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_departamento.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_departamento.FormattingEnabled = true;
			this.Cb_departamento.Location = new global::System.Drawing.Point(388, 50);
			this.Cb_departamento.Name = "Cb_departamento";
			this.Cb_departamento.Size = new global::System.Drawing.Size(205, 28);
			this.Cb_departamento.TabIndex = 9;
			this.Lb_sn_pc.AutoSize = true;
			this.Lb_sn_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_sn_pc.Location = new global::System.Drawing.Point(6, 83);
			this.Lb_sn_pc.Name = "Lb_sn_pc";
			this.Lb_sn_pc.Size = new global::System.Drawing.Size(65, 25);
			this.Lb_sn_pc.TabIndex = 4;
			this.Lb_sn_pc.Text = "S /N :";
			this.Tb_sn.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb_sn.Location = new global::System.Drawing.Point(96, 83);
			this.Tb_sn.MaxLength = 45;
			this.Tb_sn.Name = "Tb_sn";
			this.Tb_sn.Size = new global::System.Drawing.Size(121, 31);
			this.Tb_sn.TabIndex = 5;
			this.rb_pc.AutoSize = true;
			this.rb_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rb_pc.Location = new global::System.Drawing.Point(12, 12);
			this.rb_pc.Name = "rb_pc";
			this.rb_pc.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.rb_pc.Size = new global::System.Drawing.Size(159, 29);
			this.rb_pc.TabIndex = 1;
			this.rb_pc.Text = ": Computador";
			this.rb_pc.UseVisualStyleBackColor = true;
			this.rb_periferico.AutoSize = true;
			this.rb_periferico.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rb_periferico.Location = new global::System.Drawing.Point(297, 12);
			this.rb_periferico.Name = "rb_periferico";
			this.rb_periferico.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.rb_periferico.Size = new global::System.Drawing.Size(133, 29);
			this.rb_periferico.TabIndex = 3;
			this.rb_periferico.Text = ": Periferico";
			this.rb_periferico.UseVisualStyleBackColor = true;
			this.rb_monitor.AutoSize = true;
			this.rb_monitor.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rb_monitor.Location = new global::System.Drawing.Point(177, 12);
			this.rb_monitor.Name = "rb_monitor";
			this.rb_monitor.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.rb_monitor.Size = new global::System.Drawing.Size(114, 29);
			this.rb_monitor.TabIndex = 2;
			this.rb_monitor.Text = ": Monitor";
			this.rb_monitor.UseVisualStyleBackColor = true;
			this.Cb_modelo.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_modelo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_modelo.FormattingEnabled = true;
			this.Cb_modelo.Location = new global::System.Drawing.Point(96, 49);
			this.Cb_modelo.Name = "Cb_modelo";
			this.Cb_modelo.Size = new global::System.Drawing.Size(121, 28);
			this.Cb_modelo.TabIndex = 3;
			this.Lb_modelo_pc.AutoSize = true;
			this.Lb_modelo_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_modelo_pc.Location = new global::System.Drawing.Point(6, 49);
			this.Lb_modelo_pc.Name = "Lb_modelo_pc";
			this.Lb_modelo_pc.Size = new global::System.Drawing.Size(95, 25);
			this.Lb_modelo_pc.TabIndex = 2;
			this.Lb_modelo_pc.Text = "Modelo :";
			this.Lb_empresa_pc.AutoSize = true;
			this.Lb_empresa_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_empresa_pc.Location = new global::System.Drawing.Point(223, 83);
			this.Lb_empresa_pc.Name = "Lb_empresa_pc";
			this.Lb_empresa_pc.Size = new global::System.Drawing.Size(109, 25);
			this.Lb_empresa_pc.TabIndex = 10;
			this.Lb_empresa_pc.Text = "Empresa :";
			this.Cb_empresa.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_empresa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_empresa.FormattingEnabled = true;
			this.Cb_empresa.Location = new global::System.Drawing.Point(388, 84);
			this.Cb_empresa.Name = "Cb_empresa";
			this.Cb_empresa.Size = new global::System.Drawing.Size(205, 28);
			this.Cb_empresa.TabIndex = 11;
			this.Gb_Pesquisa.Controls.Add(this.Limpar);
			this.Gb_Pesquisa.Controls.Add(this.Lb_marca_pc);
			this.Gb_Pesquisa.Controls.Add(this.Cb_empresa);
			this.Gb_Pesquisa.Controls.Add(this.Cb_marca);
			this.Gb_Pesquisa.Controls.Add(this.Lb_empresa_pc);
			this.Gb_Pesquisa.Controls.Add(this.Lb_utilizador_pc);
			this.Gb_Pesquisa.Controls.Add(this.Cb_modelo);
			this.Gb_Pesquisa.Controls.Add(this.Lb_departamento_pc);
			this.Gb_Pesquisa.Controls.Add(this.Lb_modelo_pc);
			this.Gb_Pesquisa.Controls.Add(this.Tb_utilizador);
			this.Gb_Pesquisa.Controls.Add(this.Cb_departamento);
			this.Gb_Pesquisa.Controls.Add(this.Tb_sn);
			this.Gb_Pesquisa.Controls.Add(this.Lb_sn_pc);
			this.Gb_Pesquisa.Location = new global::System.Drawing.Point(17, 47);
			this.Gb_Pesquisa.Name = "Gb_Pesquisa";
			this.Gb_Pesquisa.Size = new global::System.Drawing.Size(708, 128);
			this.Gb_Pesquisa.TabIndex = 5;
			this.Gb_Pesquisa.TabStop = false;
			this.Gb_Pesquisa.Text = "Pesquisa";
			this.Gb_Pesquisa.Visible = false;
			this.Limpar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Limpar.Location = new global::System.Drawing.Point(599, 83);
			this.Limpar.Name = "Limpar";
			this.Limpar.Size = new global::System.Drawing.Size(103, 35);
			this.Limpar.TabIndex = 12;
			this.Limpar.Text = "Limpar";
			this.Limpar.UseVisualStyleBackColor = true;
			this.Button1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Button1.Location = new global::System.Drawing.Point(587, 12);
			this.Button1.Name = "Button1";
			this.Button1.Size = new global::System.Drawing.Size(103, 35);
			this.Button1.TabIndex = 50;
			this.Button1.Text = "Button1";
			this.Button1.UseVisualStyleBackColor = true;
			this.Button1.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(737, 390);
			base.Controls.Add(this.Button1);
			base.Controls.Add(this.Gb_Pesquisa);
			base.Controls.Add(this.rb_monitor);
			base.Controls.Add(this.rb_periferico);
			base.Controls.Add(this.rb_pc);
			base.Controls.Add(this.Pesquisar);
			base.Controls.Add(this.DataGridView1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "Hist_Entrada_pc";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Histórico de Entradas";
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			this.Gb_Pesquisa.ResumeLayout(false);
			this.Gb_Pesquisa.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040002C4 RID: 708
		private global::System.ComponentModel.IContainer components;
	}
}
