namespace BeeTool
{
	// Token: 0x0200000E RID: 14
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Computadores_observ : global::System.Windows.Forms.Form
	{
		// Token: 0x06000202 RID: 514 RVA: 0x000132EC File Offset: 0x000114EC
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

		// Token: 0x06000203 RID: 515 RVA: 0x0001333C File Offset: 0x0001153C
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle3 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Computadores_observ));
			this.Pesquisar = new global::System.Windows.Forms.Button();
			this.Lb_departamento_pc = new global::System.Windows.Forms.Label();
			this.Lb_utilizador_pc = new global::System.Windows.Forms.Label();
			this.Cb_marca = new global::System.Windows.Forms.ComboBox();
			this.Lb_marca_pc = new global::System.Windows.Forms.Label();
			this.Lb_sn_pc = new global::System.Windows.Forms.Label();
			this.Tb_sn = new global::System.Windows.Forms.TextBox();
			this.Cb_modelo = new global::System.Windows.Forms.ComboBox();
			this.Lb_modelo_pc = new global::System.Windows.Forms.Label();
			this.Gb_Pesquisa = new global::System.Windows.Forms.GroupBox();
			this.Cb_departamento = new global::System.Windows.Forms.ComboBox();
			this.Cb_utilizador = new global::System.Windows.Forms.ComboBox();
			this.Limpar = new global::System.Windows.Forms.Button();
			this.Tb_coment = new global::System.Windows.Forms.TextBox();
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.Limpar_coment = new global::System.Windows.Forms.Button();
			this.Gb_Pesquisa.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
			base.SuspendLayout();
			this.Pesquisar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Pesquisar.Location = new global::System.Drawing.Point(12, 140);
			this.Pesquisar.Name = "Pesquisar";
			this.Pesquisar.Size = new global::System.Drawing.Size(126, 35);
			this.Pesquisar.TabIndex = 4;
			this.Pesquisar.Text = "Seleccionar PC";
			this.Pesquisar.UseVisualStyleBackColor = true;
			this.Lb_departamento_pc.AutoSize = true;
			this.Lb_departamento_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_departamento_pc.Location = new global::System.Drawing.Point(6, 53);
			this.Lb_departamento_pc.Name = "Lb_departamento_pc";
			this.Lb_departamento_pc.Size = new global::System.Drawing.Size(159, 25);
			this.Lb_departamento_pc.TabIndex = 8;
			this.Lb_departamento_pc.Text = "Departamento :";
			this.Lb_utilizador_pc.AutoSize = true;
			this.Lb_utilizador_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_utilizador_pc.Location = new global::System.Drawing.Point(6, 16);
			this.Lb_utilizador_pc.Name = "Lb_utilizador_pc";
			this.Lb_utilizador_pc.Size = new global::System.Drawing.Size(114, 25);
			this.Lb_utilizador_pc.TabIndex = 6;
			this.Lb_utilizador_pc.Text = "Utilizador :";
			this.Cb_marca.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_marca.DropDownWidth = 120;
			this.Cb_marca.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_marca.FormattingEnabled = true;
			this.Cb_marca.IntegralHeight = false;
			this.Cb_marca.Location = new global::System.Drawing.Point(438, 13);
			this.Cb_marca.MaxDropDownItems = 25;
			this.Cb_marca.Name = "Cb_marca";
			this.Cb_marca.Size = new global::System.Drawing.Size(182, 28);
			this.Cb_marca.TabIndex = 1;
			this.Lb_marca_pc.AutoSize = true;
			this.Lb_marca_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_marca_pc.Location = new global::System.Drawing.Point(348, 16);
			this.Lb_marca_pc.Name = "Lb_marca_pc";
			this.Lb_marca_pc.Size = new global::System.Drawing.Size(84, 25);
			this.Lb_marca_pc.TabIndex = 0;
			this.Lb_marca_pc.Text = "Marca :";
			this.Lb_sn_pc.AutoSize = true;
			this.Lb_sn_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_sn_pc.Location = new global::System.Drawing.Point(348, 87);
			this.Lb_sn_pc.Name = "Lb_sn_pc";
			this.Lb_sn_pc.Size = new global::System.Drawing.Size(65, 25);
			this.Lb_sn_pc.TabIndex = 4;
			this.Lb_sn_pc.Text = "S /N :";
			this.Tb_sn.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb_sn.Location = new global::System.Drawing.Point(438, 87);
			this.Tb_sn.MaxLength = 45;
			this.Tb_sn.Name = "Tb_sn";
			this.Tb_sn.Size = new global::System.Drawing.Size(121, 31);
			this.Tb_sn.TabIndex = 5;
			this.Cb_modelo.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_modelo.DropDownWidth = 120;
			this.Cb_modelo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_modelo.FormattingEnabled = true;
			this.Cb_modelo.IntegralHeight = false;
			this.Cb_modelo.ItemHeight = 20;
			this.Cb_modelo.Location = new global::System.Drawing.Point(438, 53);
			this.Cb_modelo.MaxDropDownItems = 20;
			this.Cb_modelo.Name = "Cb_modelo";
			this.Cb_modelo.Size = new global::System.Drawing.Size(182, 28);
			this.Cb_modelo.TabIndex = 3;
			this.Lb_modelo_pc.AutoSize = true;
			this.Lb_modelo_pc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_modelo_pc.Location = new global::System.Drawing.Point(348, 53);
			this.Lb_modelo_pc.Name = "Lb_modelo_pc";
			this.Lb_modelo_pc.Size = new global::System.Drawing.Size(95, 25);
			this.Lb_modelo_pc.TabIndex = 2;
			this.Lb_modelo_pc.Text = "Modelo :";
			this.Gb_Pesquisa.Controls.Add(this.Cb_departamento);
			this.Gb_Pesquisa.Controls.Add(this.Cb_utilizador);
			this.Gb_Pesquisa.Controls.Add(this.Limpar);
			this.Gb_Pesquisa.Controls.Add(this.Lb_marca_pc);
			this.Gb_Pesquisa.Controls.Add(this.Cb_marca);
			this.Gb_Pesquisa.Controls.Add(this.Cb_modelo);
			this.Gb_Pesquisa.Controls.Add(this.Lb_modelo_pc);
			this.Gb_Pesquisa.Controls.Add(this.Tb_sn);
			this.Gb_Pesquisa.Controls.Add(this.Lb_sn_pc);
			this.Gb_Pesquisa.Controls.Add(this.Lb_utilizador_pc);
			this.Gb_Pesquisa.Controls.Add(this.Lb_departamento_pc);
			this.Gb_Pesquisa.Location = new global::System.Drawing.Point(13, 181);
			this.Gb_Pesquisa.Name = "Gb_Pesquisa";
			this.Gb_Pesquisa.Size = new global::System.Drawing.Size(629, 128);
			this.Gb_Pesquisa.TabIndex = 5;
			this.Gb_Pesquisa.TabStop = false;
			this.Gb_Pesquisa.Text = "Pesquisa";
			this.Gb_Pesquisa.Visible = false;
			this.Cb_departamento.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_departamento.DropDownWidth = 120;
			this.Cb_departamento.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_departamento.FormattingEnabled = true;
			this.Cb_departamento.IntegralHeight = false;
			this.Cb_departamento.ItemHeight = 20;
			this.Cb_departamento.Location = new global::System.Drawing.Point(160, 54);
			this.Cb_departamento.MaxDropDownItems = 20;
			this.Cb_departamento.Name = "Cb_departamento";
			this.Cb_departamento.Size = new global::System.Drawing.Size(182, 28);
			this.Cb_departamento.TabIndex = 14;
			this.Cb_utilizador.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_utilizador.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_utilizador.FormattingEnabled = true;
			this.Cb_utilizador.IntegralHeight = false;
			this.Cb_utilizador.ItemHeight = 20;
			this.Cb_utilizador.Location = new global::System.Drawing.Point(160, 13);
			this.Cb_utilizador.MaxDropDownItems = 25;
			this.Cb_utilizador.Name = "Cb_utilizador";
			this.Cb_utilizador.Size = new global::System.Drawing.Size(121, 28);
			this.Cb_utilizador.TabIndex = 13;
			this.Limpar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Limpar.Location = new global::System.Drawing.Point(11, 87);
			this.Limpar.Name = "Limpar";
			this.Limpar.Size = new global::System.Drawing.Size(134, 35);
			this.Limpar.TabIndex = 12;
			this.Limpar.Text = "Limpar Pesquisa";
			this.Limpar.UseVisualStyleBackColor = true;
			this.Tb_coment.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Tb_coment.Location = new global::System.Drawing.Point(13, 12);
			this.Tb_coment.Multiline = true;
			this.Tb_coment.Name = "Tb_coment";
			this.Tb_coment.Size = new global::System.Drawing.Size(629, 122);
			this.Tb_coment.TabIndex = 11;
			this.DataGridView1.AllowUserToAddRows = false;
			this.DataGridView1.AllowUserToDeleteRows = false;
			this.DataGridView1.AllowUserToResizeColumns = false;
			this.DataGridView1.AllowUserToResizeRows = false;
			this.DataGridView1.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.DataGridView1.AutoSizeColumnsMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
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
			DataGridViewCellStyle2.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			DataGridViewCellStyle2.BackColor = global::System.Drawing.SystemColors.Window;
			DataGridViewCellStyle2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			DataGridViewCellStyle2.ForeColor = global::System.Drawing.SystemColors.ControlText;
			DataGridViewCellStyle2.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			DataGridViewCellStyle2.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			DataGridViewCellStyle2.WrapMode = global::System.Windows.Forms.DataGridViewTriState.False;
			this.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2;
			this.DataGridView1.EditMode = global::System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.DataGridView1.Location = new global::System.Drawing.Point(30, 321);
			this.DataGridView1.Name = "DataGridView1";
			DataGridViewCellStyle3.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			DataGridViewCellStyle3.BackColor = global::System.Drawing.SystemColors.Control;
			DataGridViewCellStyle3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			DataGridViewCellStyle3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			DataGridViewCellStyle3.SelectionBackColor = global::System.Drawing.SystemColors.ControlLight;
			DataGridViewCellStyle3.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			DataGridViewCellStyle3.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3;
			this.DataGridView1.RowHeadersVisible = false;
			this.DataGridView1.RowHeadersWidthSizeMode = global::System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(595, 184);
			this.DataGridView1.TabIndex = 13;
			this.DataGridView1.Visible = false;
			this.Limpar_coment.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Limpar_coment.Location = new global::System.Drawing.Point(483, 140);
			this.Limpar_coment.Name = "Limpar_coment";
			this.Limpar_coment.Size = new global::System.Drawing.Size(159, 35);
			this.Limpar_coment.TabIndex = 14;
			this.Limpar_coment.Text = "Limpar Comentários";
			this.Limpar_coment.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(654, 516);
			base.Controls.Add(this.Limpar_coment);
			base.Controls.Add(this.DataGridView1);
			base.Controls.Add(this.Tb_coment);
			base.Controls.Add(this.Gb_Pesquisa);
			base.Controls.Add(this.Pesquisar);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "Computadores_observ";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Comentários";
			this.Gb_Pesquisa.ResumeLayout(false);
			this.Gb_Pesquisa.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000AE RID: 174
		private global::System.ComponentModel.IContainer components;
	}
}
