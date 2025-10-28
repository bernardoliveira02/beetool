namespace BeeTool
{
	// Token: 0x0200001C RID: 28
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Material_Update : global::System.Windows.Forms.Form
	{
		// Token: 0x0600079F RID: 1951 RVA: 0x000559F8 File Offset: 0x00053BF8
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

		// Token: 0x060007A0 RID: 1952 RVA: 0x00055A48 File Offset: 0x00053C48
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Material_Update));
			this.GroupBoxStock = new global::System.Windows.Forms.GroupBox();
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.GroupBoxEntrada = new global::System.Windows.Forms.GroupBox();
			this.Limpar = new global::System.Windows.Forms.Button();
			this.EliminarMaterial = new global::System.Windows.Forms.Button();
			this.ModificarMaterial = new global::System.Windows.Forms.Button();
			this.TextBox1 = new global::System.Windows.Forms.TextBox();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.TextBox2 = new global::System.Windows.Forms.TextBox();
			this.InserirMaterial = new global::System.Windows.Forms.Button();
			this.CheckBox1 = new global::System.Windows.Forms.CheckBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.DateTimePicker1 = new global::System.Windows.Forms.DateTimePicker();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.PictureBox2 = new global::System.Windows.Forms.PictureBox();
			this.PictureBox3 = new global::System.Windows.Forms.PictureBox();
			this.PictureBox4 = new global::System.Windows.Forms.PictureBox();
			this.PictureBox5 = new global::System.Windows.Forms.PictureBox();
			this.GroupBoxStock.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
			this.GroupBoxEntrada.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox4).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox5).BeginInit();
			base.SuspendLayout();
			this.GroupBoxStock.Controls.Add(this.DataGridView1);
			this.GroupBoxStock.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.GroupBoxStock.Location = new global::System.Drawing.Point(12, 12);
			this.GroupBoxStock.Name = "GroupBoxStock";
			this.GroupBoxStock.Size = new global::System.Drawing.Size(490, 459);
			this.GroupBoxStock.TabIndex = 4;
			this.GroupBoxStock.TabStop = false;
			this.GroupBoxStock.Text = "Tipos de Material Existente :";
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
			this.DataGridView1.Location = new global::System.Drawing.Point(23, 30);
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
			this.DataGridView1.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.DataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			this.DataGridView1.Size = new global::System.Drawing.Size(440, 410);
			this.DataGridView1.TabIndex = 0;
			this.GroupBoxEntrada.Controls.Add(this.Limpar);
			this.GroupBoxEntrada.Controls.Add(this.EliminarMaterial);
			this.GroupBoxEntrada.Controls.Add(this.ModificarMaterial);
			this.GroupBoxEntrada.Controls.Add(this.TextBox1);
			this.GroupBoxEntrada.Controls.Add(this.Label4);
			this.GroupBoxEntrada.Controls.Add(this.Label3);
			this.GroupBoxEntrada.Controls.Add(this.TextBox2);
			this.GroupBoxEntrada.Controls.Add(this.InserirMaterial);
			this.GroupBoxEntrada.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.GroupBoxEntrada.Location = new global::System.Drawing.Point(521, 75);
			this.GroupBoxEntrada.Name = "GroupBoxEntrada";
			this.GroupBoxEntrada.Size = new global::System.Drawing.Size(464, 158);
			this.GroupBoxEntrada.TabIndex = 3;
			this.GroupBoxEntrada.TabStop = false;
			this.GroupBoxEntrada.Text = "Introduzir Material :";
			this.Limpar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Limpar.Location = new global::System.Drawing.Point(239, 106);
			this.Limpar.Name = "Limpar";
			this.Limpar.Size = new global::System.Drawing.Size(107, 35);
			this.Limpar.TabIndex = 7;
			this.Limpar.Text = "LIMPAR";
			this.Limpar.UseVisualStyleBackColor = true;
			this.EliminarMaterial.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.EliminarMaterial.Location = new global::System.Drawing.Point(124, 106);
			this.EliminarMaterial.Name = "EliminarMaterial";
			this.EliminarMaterial.Size = new global::System.Drawing.Size(107, 35);
			this.EliminarMaterial.TabIndex = 6;
			this.EliminarMaterial.Text = "ELIMINAR";
			this.EliminarMaterial.UseVisualStyleBackColor = true;
			this.ModificarMaterial.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.ModificarMaterial.Location = new global::System.Drawing.Point(6, 106);
			this.ModificarMaterial.Name = "ModificarMaterial";
			this.ModificarMaterial.Size = new global::System.Drawing.Size(112, 35);
			this.ModificarMaterial.TabIndex = 5;
			this.ModificarMaterial.Text = "MODIFICAR";
			this.ModificarMaterial.UseVisualStyleBackColor = true;
			this.TextBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox1.Location = new global::System.Drawing.Point(6, 60);
			this.TextBox1.MaxLength = 45;
			this.TextBox1.Name = "TextBox1";
			this.TextBox1.Size = new global::System.Drawing.Size(240, 29);
			this.TextBox1.TabIndex = 2;
			this.Label4.AutoSize = true;
			this.Label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label4.Location = new global::System.Drawing.Point(268, 36);
			this.Label4.Name = "Label4";
			this.Label4.Size = new global::System.Drawing.Size(59, 20);
			this.Label4.TabIndex = 1;
			this.Label4.Text = "Código";
			this.Label3.AutoSize = true;
			this.Label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label3.Location = new global::System.Drawing.Point(75, 36);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(99, 20);
			this.Label3.TabIndex = 0;
			this.Label3.Text = "Tipo Material";
			this.TextBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.TextBox2.Location = new global::System.Drawing.Point(252, 60);
			this.TextBox2.MaxLength = 3;
			this.TextBox2.Name = "TextBox2";
			this.TextBox2.Size = new global::System.Drawing.Size(92, 29);
			this.TextBox2.TabIndex = 3;
			this.InserirMaterial.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.InserirMaterial.Location = new global::System.Drawing.Point(350, 58);
			this.InserirMaterial.Name = "InserirMaterial";
			this.InserirMaterial.Size = new global::System.Drawing.Size(107, 35);
			this.InserirMaterial.TabIndex = 4;
			this.InserirMaterial.Text = "INSERIR";
			this.InserirMaterial.UseVisualStyleBackColor = true;
			this.CheckBox1.AutoSize = true;
			this.CheckBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.CheckBox1.Location = new global::System.Drawing.Point(760, 49);
			this.CheckBox1.Name = "CheckBox1";
			this.CheckBox1.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.CheckBox1.Size = new global::System.Drawing.Size(112, 20);
			this.CheckBox1.TabIndex = 2;
			this.CheckBox1.Text = "Modificar data";
			this.CheckBox1.UseVisualStyleBackColor = true;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.Location = new global::System.Drawing.Point(542, 23);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(58, 20);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Data :";
			this.DateTimePicker1.CalendarFont = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.DateTimePicker1.Enabled = false;
			this.DateTimePicker1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.DateTimePicker1.Location = new global::System.Drawing.Point(600, 21);
			this.DateTimePicker1.Name = "DateTimePicker1";
			this.DateTimePicker1.Size = new global::System.Drawing.Size(272, 22);
			this.DateTimePicker1.TabIndex = 1;
			this.PictureBox1.BackgroundImage = global::BeeTool.My.Resources.Resources.cabo_transparent;
			this.PictureBox1.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.PictureBox1.Location = new global::System.Drawing.Point(815, 239);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(165, 115);
			this.PictureBox1.TabIndex = 14;
			this.PictureBox1.TabStop = false;
			this.PictureBox2.BackgroundImage = global::BeeTool.My.Resources.Resources.dvd_transparent;
			this.PictureBox2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.PictureBox2.Location = new global::System.Drawing.Point(815, 356);
			this.PictureBox2.Name = "PictureBox2";
			this.PictureBox2.Size = new global::System.Drawing.Size(165, 115);
			this.PictureBox2.TabIndex = 15;
			this.PictureBox2.TabStop = false;
			this.PictureBox3.BackgroundImage = global::BeeTool.My.Resources.Resources.pilhas_transparent;
			this.PictureBox3.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.PictureBox3.Location = new global::System.Drawing.Point(644, 287);
			this.PictureBox3.Name = "PictureBox3";
			this.PictureBox3.Size = new global::System.Drawing.Size(165, 115);
			this.PictureBox3.TabIndex = 16;
			this.PictureBox3.TabStop = false;
			this.PictureBox4.BackgroundImage = global::BeeTool.My.Resources.Resources.rato_transparent;
			this.PictureBox4.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.PictureBox4.Location = new global::System.Drawing.Point(521, 356);
			this.PictureBox4.Name = "PictureBox4";
			this.PictureBox4.Size = new global::System.Drawing.Size(165, 115);
			this.PictureBox4.TabIndex = 17;
			this.PictureBox4.TabStop = false;
			this.PictureBox5.BackgroundImage = global::BeeTool.My.Resources.Resources.tripla_transparent;
			this.PictureBox5.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.PictureBox5.Location = new global::System.Drawing.Point(521, 239);
			this.PictureBox5.Name = "PictureBox5";
			this.PictureBox5.Size = new global::System.Drawing.Size(165, 115);
			this.PictureBox5.TabIndex = 18;
			this.PictureBox5.TabStop = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(1006, 486);
			base.Controls.Add(this.PictureBox3);
			base.Controls.Add(this.PictureBox5);
			base.Controls.Add(this.PictureBox4);
			base.Controls.Add(this.PictureBox2);
			base.Controls.Add(this.PictureBox1);
			base.Controls.Add(this.CheckBox1);
			base.Controls.Add(this.Label1);
			base.Controls.Add(this.DateTimePicker1);
			base.Controls.Add(this.GroupBoxEntrada);
			base.Controls.Add(this.GroupBoxStock);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "Material_Update";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Material";
			this.GroupBoxStock.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			this.GroupBoxEntrada.ResumeLayout(false);
			this.GroupBoxEntrada.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox4).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox5).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040003AF RID: 943
		private global::System.ComponentModel.IContainer components;
	}
}
