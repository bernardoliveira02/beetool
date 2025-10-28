namespace BeeTool
{
	// Token: 0x02000021 RID: 33
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Papel_Hist_Mov : global::System.Windows.Forms.Form
	{
		// Token: 0x06000907 RID: 2311 RVA: 0x0005FDE0 File Offset: 0x0005DFE0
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

		// Token: 0x06000908 RID: 2312 RVA: 0x0005FE30 File Offset: 0x0005E030
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle DataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.DataGridView2 = new global::System.Windows.Forms.DataGridView();
			this.FecharHist = new global::System.Windows.Forms.Button();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Hist_Mov = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			base.SuspendLayout();
			this.DataGridView2.AllowUserToAddRows = false;
			this.DataGridView2.AllowUserToDeleteRows = false;
			this.DataGridView2.AllowUserToResizeColumns = false;
			this.DataGridView2.AllowUserToResizeRows = false;
			this.DataGridView2.BackgroundColor = global::System.Drawing.SystemColors.ButtonFace;
			this.DataGridView2.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			DataGridViewCellStyle.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			DataGridViewCellStyle.BackColor = global::System.Drawing.Color.Gainsboro;
			DataGridViewCellStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			DataGridViewCellStyle.ForeColor = global::System.Drawing.SystemColors.WindowText;
			DataGridViewCellStyle.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			DataGridViewCellStyle.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			DataGridViewCellStyle.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.DataGridView2.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle;
			this.DataGridView2.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.DataGridView2.Cursor = global::System.Windows.Forms.Cursors.Default;
			this.DataGridView2.EditMode = global::System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.DataGridView2.Location = new global::System.Drawing.Point(18, 45);
			this.DataGridView2.Name = "DataGridView2";
			DataGridViewCellStyle2.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			DataGridViewCellStyle2.BackColor = global::System.Drawing.SystemColors.Control;
			DataGridViewCellStyle2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			DataGridViewCellStyle2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			DataGridViewCellStyle2.SelectionBackColor = global::System.Drawing.SystemColors.ControlLight;
			DataGridViewCellStyle2.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			DataGridViewCellStyle2.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.DataGridView2.RowHeadersDefaultCellStyle = DataGridViewCellStyle2;
			this.DataGridView2.RowHeadersVisible = false;
			this.DataGridView2.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.DataGridView2.Size = new global::System.Drawing.Size(391, 241);
			this.DataGridView2.TabIndex = 6;
			this.FecharHist.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.FecharHist.Location = new global::System.Drawing.Point(424, 63);
			this.FecharHist.Name = "FecharHist";
			this.FecharHist.Size = new global::System.Drawing.Size(107, 48);
			this.FecharHist.TabIndex = 0;
			this.FecharHist.Text = "FECHAR HISTÓRICO";
			this.FecharHist.UseVisualStyleBackColor = true;
			this.PictureBox1.BackgroundImage = global::BeeTool.My.Resources.Resources.papel_transparent;
			this.PictureBox1.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.PictureBox1.Location = new global::System.Drawing.Point(502, 126);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(197, 124);
			this.PictureBox1.TabIndex = 12;
			this.PictureBox1.TabStop = false;
			this.Hist_Mov.AutoSize = true;
			this.Hist_Mov.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 18f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Hist_Mov.Location = new global::System.Drawing.Point(13, 13);
			this.Hist_Mov.Name = "Hist_Mov";
			this.Hist_Mov.Size = new global::System.Drawing.Size(393, 29);
			this.Hist_Mov.TabIndex = 13;
			this.Hist_Mov.Text = "Histórico de Movimentos de Papel :";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(711, 305);
			base.Controls.Add(this.Hist_Mov);
			base.Controls.Add(this.FecharHist);
			base.Controls.Add(this.DataGridView2);
			base.Controls.Add(this.PictureBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.Name = "Papel_Hist_Mov";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Papel";
			((global::System.ComponentModel.ISupportInitialize)this.DataGridView2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400044A RID: 1098
		private global::System.ComponentModel.IContainer components;
	}
}
