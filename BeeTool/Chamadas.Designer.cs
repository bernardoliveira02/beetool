namespace BeeTool
{
	// Token: 0x0200000B RID: 11
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Chamadas : global::System.Windows.Forms.Form
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x0000796C File Offset: 0x00005B6C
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

		// Token: 0x060000C8 RID: 200 RVA: 0x000079BC File Offset: 0x00005BBC
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Chamadas));
			this.DateTimePicker1 = new global::System.Windows.Forms.DateTimePicker();
			this.Chamadasfechadas = new global::System.Windows.Forms.Button();
			this.Chamadasporfechar = new global::System.Windows.Forms.Button();
			this.Sair = new global::System.Windows.Forms.Button();
			this.FecharChamada = new global::System.Windows.Forms.Button();
			this.CheckedListBox1 = new global::System.Windows.Forms.CheckedListBox();
			this.CheckedListBox2 = new global::System.Windows.Forms.CheckedListBox();
			this.todas_chamadas_fechadas = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.DateTimePicker1.Location = new global::System.Drawing.Point(211, 12);
			this.DateTimePicker1.Name = "DateTimePicker1";
			this.DateTimePicker1.Size = new global::System.Drawing.Size(211, 20);
			this.DateTimePicker1.TabIndex = 1;
			this.Chamadasfechadas.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Chamadasfechadas.Location = new global::System.Drawing.Point(209, 38);
			this.Chamadasfechadas.Name = "Chamadasfechadas";
			this.Chamadasfechadas.Size = new global::System.Drawing.Size(213, 30);
			this.Chamadasfechadas.TabIndex = 2;
			this.Chamadasfechadas.Text = "Chamadas Fechadas";
			this.Chamadasfechadas.UseVisualStyleBackColor = true;
			this.Chamadasporfechar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Chamadasporfechar.Location = new global::System.Drawing.Point(209, 74);
			this.Chamadasporfechar.Name = "Chamadasporfechar";
			this.Chamadasporfechar.Size = new global::System.Drawing.Size(213, 30);
			this.Chamadasporfechar.TabIndex = 3;
			this.Chamadasporfechar.Text = "Chamadas Por Fechar";
			this.Chamadasporfechar.UseVisualStyleBackColor = true;
			this.Sair.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Sair.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Sair.Location = new global::System.Drawing.Point(337, 146);
			this.Sair.Name = "Sair";
			this.Sair.Size = new global::System.Drawing.Size(85, 30);
			this.Sair.TabIndex = 5;
			this.Sair.Text = "Sair";
			this.Sair.UseVisualStyleBackColor = true;
			this.FecharChamada.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.FecharChamada.Location = new global::System.Drawing.Point(209, 110);
			this.FecharChamada.Name = "FecharChamada";
			this.FecharChamada.Size = new global::System.Drawing.Size(213, 30);
			this.FecharChamada.TabIndex = 4;
			this.FecharChamada.Text = "Fechar Chamada";
			this.FecharChamada.UseVisualStyleBackColor = true;
			this.CheckedListBox1.FormattingEnabled = true;
			this.CheckedListBox1.Location = new global::System.Drawing.Point(12, 12);
			this.CheckedListBox1.Name = "CheckedListBox1";
			this.CheckedListBox1.Size = new global::System.Drawing.Size(189, 199);
			this.CheckedListBox1.TabIndex = 7;
			this.CheckedListBox2.FormattingEnabled = true;
			this.CheckedListBox2.Location = new global::System.Drawing.Point(171, 12);
			this.CheckedListBox2.Name = "CheckedListBox2";
			this.CheckedListBox2.Size = new global::System.Drawing.Size(30, 199);
			this.CheckedListBox2.TabIndex = 0;
			this.CheckedListBox2.Visible = false;
			this.todas_chamadas_fechadas.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.todas_chamadas_fechadas.Location = new global::System.Drawing.Point(209, 182);
			this.todas_chamadas_fechadas.Name = "todas_chamadas_fechadas";
			this.todas_chamadas_fechadas.Size = new global::System.Drawing.Size(213, 30);
			this.todas_chamadas_fechadas.TabIndex = 6;
			this.todas_chamadas_fechadas.Text = "Ver Todas As Fechadas";
			this.todas_chamadas_fechadas.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(434, 226);
			base.Controls.Add(this.todas_chamadas_fechadas);
			base.Controls.Add(this.CheckedListBox2);
			base.Controls.Add(this.CheckedListBox1);
			base.Controls.Add(this.FecharChamada);
			base.Controls.Add(this.Sair);
			base.Controls.Add(this.Chamadasporfechar);
			base.Controls.Add(this.Chamadasfechadas);
			base.Controls.Add(this.DateTimePicker1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.Name = "Chamadas";
			this.Text = "Chamadas";
			base.ResumeLayout(false);
		}

		// Token: 0x0400002F RID: 47
		private global::System.ComponentModel.IContainer components;
	}
}
