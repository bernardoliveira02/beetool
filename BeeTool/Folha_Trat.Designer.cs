namespace BeeTool
{
	// Token: 0x02000010 RID: 16
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Folha_Trat : global::System.Windows.Forms.Form
	{
		// Token: 0x0600024D RID: 589 RVA: 0x000156E4 File Offset: 0x000138E4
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

		// Token: 0x0600024E RID: 590 RVA: 0x00015734 File Offset: 0x00013934
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Folha_Trat));
			this.DataGridView1 = new global::System.Windows.Forms.DataGridView();
			this.Bt_nova = new global::System.Windows.Forms.Button();
			this.rb_j1 = new global::System.Windows.Forms.RadioButton();
			this.rb_n = new global::System.Windows.Forms.RadioButton();
			this.Bt_editar = new global::System.Windows.Forms.Button();
			this.Bt_suprimir = new global::System.Windows.Forms.Button();
			this.rb_j2 = new global::System.Windows.Forms.RadioButton();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
			base.SuspendLayout();
			this.DataGridView1.AllowUserToAddRows = false;
			this.DataGridView1.AllowUserToDeleteRows = false;
			this.DataGridView1.AllowUserToResizeColumns = false;
			this.DataGridView1.AllowUserToResizeRows = false;
			this.DataGridView1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.DataGridView1.AutoSizeColumnsMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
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
			this.DataGridView1.Location = new global::System.Drawing.Point(11, 93);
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
			this.DataGridView1.Size = new global::System.Drawing.Size(491, 258);
			this.DataGridView1.TabIndex = 6;
			this.Bt_nova.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Bt_nova.Location = new global::System.Drawing.Point(11, 47);
			this.Bt_nova.Name = "Bt_nova";
			this.Bt_nova.Size = new global::System.Drawing.Size(107, 35);
			this.Bt_nova.TabIndex = 4;
			this.Bt_nova.Text = "Nova";
			this.Bt_nova.UseVisualStyleBackColor = true;
			this.rb_j1.AutoSize = true;
			this.rb_j1.Checked = true;
			this.rb_j1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rb_j1.Location = new global::System.Drawing.Point(12, 12);
			this.rb_j1.Name = "rb_j1";
			this.rb_j1.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.rb_j1.Size = new global::System.Drawing.Size(136, 29);
			this.rb_j1.TabIndex = 1;
			this.rb_j1.TabStop = true;
			this.rb_j1.Text = ": Folhas J1";
			this.rb_j1.UseVisualStyleBackColor = true;
			this.rb_n.AutoSize = true;
			this.rb_n.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rb_n.Location = new global::System.Drawing.Point(296, 12);
			this.rb_n.Name = "rb_n";
			this.rb_n.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.rb_n.Size = new global::System.Drawing.Size(128, 29);
			this.rb_n.TabIndex = 2;
			this.rb_n.Text = ": Folhas N";
			this.rb_n.UseVisualStyleBackColor = true;
			this.Bt_editar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Bt_editar.Location = new global::System.Drawing.Point(137, 47);
			this.Bt_editar.Name = "Bt_editar";
			this.Bt_editar.Size = new global::System.Drawing.Size(103, 35);
			this.Bt_editar.TabIndex = 50;
			this.Bt_editar.Text = "Editar";
			this.Bt_editar.UseVisualStyleBackColor = true;
			this.Bt_suprimir.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Bt_suprimir.Location = new global::System.Drawing.Point(264, 47);
			this.Bt_suprimir.Name = "Bt_suprimir";
			this.Bt_suprimir.Size = new global::System.Drawing.Size(107, 35);
			this.Bt_suprimir.TabIndex = 51;
			this.Bt_suprimir.Text = "Suprimir";
			this.Bt_suprimir.UseVisualStyleBackColor = true;
			this.rb_j2.AutoSize = true;
			this.rb_j2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rb_j2.Location = new global::System.Drawing.Point(154, 12);
			this.rb_j2.Name = "rb_j2";
			this.rb_j2.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.rb_j2.Size = new global::System.Drawing.Size(136, 29);
			this.rb_j2.TabIndex = 52;
			this.rb_j2.Text = ": Folhas J2";
			this.rb_j2.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(514, 367);
			base.Controls.Add(this.rb_j2);
			base.Controls.Add(this.Bt_suprimir);
			base.Controls.Add(this.Bt_editar);
			base.Controls.Add(this.rb_n);
			base.Controls.Add(this.rb_j1);
			base.Controls.Add(this.Bt_nova);
			base.Controls.Add(this.DataGridView1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "Folha_Trat";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Folhas Tratamento";
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000C9 RID: 201
		private global::System.ComponentModel.IContainer components;
	}
}
