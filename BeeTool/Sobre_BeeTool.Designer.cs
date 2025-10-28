namespace BeeTool
{
	// Token: 0x02000023 RID: 35
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class Sobre_BeeTool : global::System.Windows.Forms.Form
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x00061020 File Offset: 0x0005F220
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

		// Token: 0x06000931 RID: 2353 RVA: 0x00061070 File Offset: 0x0005F270
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::BeeTool.Sobre_BeeTool));
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Bt_fechar = new global::System.Windows.Forms.Button();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Lb_versao = new global::System.Windows.Forms.Label();
			this.Label8 = new global::System.Windows.Forms.Label();
			this.Label9 = new global::System.Windows.Forms.Label();
			this.Label10 = new global::System.Windows.Forms.Label();
			this.Tb_comment = new global::System.Windows.Forms.TextBox();
			this.Bt_comment = new global::System.Windows.Forms.Button();
			this.Bt_enviar = new global::System.Windows.Forms.Button();
			this.Bt_anexo = new global::System.Windows.Forms.Button();
			this.OFD = new global::System.Windows.Forms.OpenFileDialog();
			this.Ckd_listbox = new global::System.Windows.Forms.CheckedListBox();
			this.Bt_apagar = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			base.SuspendLayout();
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.Location = new global::System.Drawing.Point(191, 12);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(154, 17);
			this.Label1.TabIndex = 1;
			this.Label1.Text = "BeeTool - Aplicativo";
			this.Bt_fechar.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
			this.Bt_fechar.Location = new global::System.Drawing.Point(359, 117);
			this.Bt_fechar.Name = "Bt_fechar";
			this.Bt_fechar.Size = new global::System.Drawing.Size(75, 23);
			this.Bt_fechar.TabIndex = 4;
			this.Bt_fechar.Text = "Fechar";
			this.Bt_fechar.UseVisualStyleBackColor = true;
			this.Label3.AutoSize = true;
			this.Label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label3.Location = new global::System.Drawing.Point(168, 40);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(46, 13);
			this.Label3.TabIndex = 5;
			this.Label3.Text = "Versão";
			this.PictureBox1.BackgroundImage = global::BeeTool.My.Resources.Resources.Bee_logo_transparent;
			this.PictureBox1.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.PictureBox1.Location = new global::System.Drawing.Point(12, 12);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(128, 128);
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.PictureBox1.TabIndex = 0;
			this.PictureBox1.TabStop = false;
			this.Lb_versao.AutoSize = true;
			this.Lb_versao.Location = new global::System.Drawing.Point(220, 40);
			this.Lb_versao.Name = "Lb_versao";
			this.Lb_versao.Size = new global::System.Drawing.Size(57, 13);
			this.Lb_versao.TabIndex = 7;
			this.Lb_versao.Text = "Lb_versao";
			this.Label8.AutoSize = true;
			this.Label8.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label8.Location = new global::System.Drawing.Point(168, 72);
			this.Label8.Name = "Label8";
			this.Label8.Size = new global::System.Drawing.Size(117, 13);
			this.Label8.TabIndex = 9;
			this.Label8.Text = "Desenvolvido para:";
			this.Label9.AutoSize = true;
			this.Label9.Location = new global::System.Drawing.Point(291, 72);
			this.Label9.Name = "Label9";
			this.Label9.Size = new global::System.Drawing.Size(143, 13);
			this.Label9.TabIndex = 11;
			this.Label9.Text = "Departamento de informática";
			this.Label10.AutoSize = true;
			this.Label10.Location = new global::System.Drawing.Point(341, 95);
			this.Label10.Name = "Label10";
			this.Label10.Size = new global::System.Drawing.Size(65, 13);
			this.Label10.TabIndex = 12;
			this.Label10.Text = "BEECLOUD";
			this.Tb_comment.Location = new global::System.Drawing.Point(12, 155);
			this.Tb_comment.Multiline = true;
			this.Tb_comment.Name = "Tb_comment";
			this.Tb_comment.Size = new global::System.Drawing.Size(440, 83);
			this.Tb_comment.TabIndex = 13;
			this.Bt_comment.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
			this.Bt_comment.Location = new global::System.Drawing.Point(146, 117);
			this.Bt_comment.Name = "Bt_comment";
			this.Bt_comment.Size = new global::System.Drawing.Size(179, 23);
			this.Bt_comment.TabIndex = 14;
			this.Bt_comment.Text = "Reportar anomalia \\ Sugestão";
			this.Bt_comment.UseVisualStyleBackColor = true;
			this.Bt_enviar.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
			this.Bt_enviar.Location = new global::System.Drawing.Point(376, 311);
			this.Bt_enviar.Name = "Bt_enviar";
			this.Bt_enviar.Size = new global::System.Drawing.Size(75, 23);
			this.Bt_enviar.TabIndex = 15;
			this.Bt_enviar.Text = "Enviar";
			this.Bt_enviar.UseVisualStyleBackColor = true;
			this.Bt_anexo.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
			this.Bt_anexo.Location = new global::System.Drawing.Point(376, 247);
			this.Bt_anexo.Name = "Bt_anexo";
			this.Bt_anexo.Size = new global::System.Drawing.Size(75, 23);
			this.Bt_anexo.TabIndex = 16;
			this.Bt_anexo.Text = "Anexo";
			this.Bt_anexo.UseVisualStyleBackColor = true;
			this.OFD.FileName = "OpenFileDialog1";
			this.Ckd_listbox.CheckOnClick = true;
			this.Ckd_listbox.FormattingEnabled = true;
			this.Ckd_listbox.Location = new global::System.Drawing.Point(13, 247);
			this.Ckd_listbox.Name = "Ckd_listbox";
			this.Ckd_listbox.Size = new global::System.Drawing.Size(357, 64);
			this.Ckd_listbox.TabIndex = 17;
			this.Bt_apagar.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
			this.Bt_apagar.Location = new global::System.Drawing.Point(376, 279);
			this.Bt_apagar.Name = "Bt_apagar";
			this.Bt_apagar.Size = new global::System.Drawing.Size(75, 23);
			this.Bt_apagar.TabIndex = 18;
			this.Bt_apagar.Text = "Apagar";
			this.Bt_apagar.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			base.ClientSize = new global::System.Drawing.Size(464, 340);
			base.Controls.Add(this.Bt_apagar);
			base.Controls.Add(this.Ckd_listbox);
			base.Controls.Add(this.Bt_anexo);
			base.Controls.Add(this.Bt_enviar);
			base.Controls.Add(this.Bt_comment);
			base.Controls.Add(this.Tb_comment);
			base.Controls.Add(this.Label10);
			base.Controls.Add(this.Label9);
			base.Controls.Add(this.Label8);
			base.Controls.Add(this.Lb_versao);
			base.Controls.Add(this.Label3);
			base.Controls.Add(this.Bt_fechar);
			base.Controls.Add(this.Label1);
			base.Controls.Add(this.PictureBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Sobre_BeeTool";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Acerca do ToDo HD";
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400045D RID: 1117
		private global::System.ComponentModel.IContainer components;
	}
}
