namespace BeeTool
{
	// Token: 0x0200001B RID: 27
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Material_Instalar : global::System.Windows.Forms.Form
	{
		// Token: 0x0600078D RID: 1933 RVA: 0x000547DC File Offset: 0x000529DC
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

		// Token: 0x0600078E RID: 1934 RVA: 0x0005482C File Offset: 0x00052A2C
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Material_Instalar));
			this.ListBox1 = new global::System.Windows.Forms.ListBox();
			this.Lb_material = new global::System.Windows.Forms.Label();
			this.Cb_material = new global::System.Windows.Forms.ComboBox();
			this.ListBox2 = new global::System.Windows.Forms.ListBox();
			base.SuspendLayout();
			this.ListBox1.FormattingEnabled = true;
			this.ListBox1.Location = new global::System.Drawing.Point(12, 40);
			this.ListBox1.Name = "ListBox1";
			this.ListBox1.Size = new global::System.Drawing.Size(323, 212);
			this.ListBox1.TabIndex = 2;
			this.Lb_material.AutoSize = true;
			this.Lb_material.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 15.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Lb_material.Location = new global::System.Drawing.Point(12, 9);
			this.Lb_material.Name = "Lb_material";
			this.Lb_material.Size = new global::System.Drawing.Size(101, 25);
			this.Lb_material.TabIndex = 0;
			this.Lb_material.Text = "Material :";
			this.Cb_material.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.Cb_material.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Cb_material.FormattingEnabled = true;
			this.Cb_material.Items.AddRange(new object[]
			{
				"Por Instalar",
				"Instalado"
			});
			this.Cb_material.Location = new global::System.Drawing.Point(119, 6);
			this.Cb_material.Name = "Cb_material";
			this.Cb_material.Size = new global::System.Drawing.Size(106, 28);
			this.Cb_material.TabIndex = 1;
			this.ListBox2.FormattingEnabled = true;
			this.ListBox2.Location = new global::System.Drawing.Point(279, 40);
			this.ListBox2.Name = "ListBox2";
			this.ListBox2.Size = new global::System.Drawing.Size(56, 212);
			this.ListBox2.TabIndex = 3;
			this.ListBox2.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Gainsboro;
			base.ClientSize = new global::System.Drawing.Size(350, 265);
			base.Controls.Add(this.ListBox2);
			base.Controls.Add(this.Lb_material);
			base.Controls.Add(this.Cb_material);
			base.Controls.Add(this.ListBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "Material_Instalar";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Material a Instalar";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040003A7 RID: 935
		private global::System.ComponentModel.IContainer components;
	}
}
