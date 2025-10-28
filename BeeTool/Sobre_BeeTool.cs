using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x02000023 RID: 35
	[DesignerGenerated]
	public partial class Sobre_BeeTool : Form
	{
		// Token: 0x0600092F RID: 2351 RVA: 0x00060FB0 File Offset: 0x0005F1B0
		public Sobre_BeeTool()
		{
			base.Load += this.Sobre_BeeTool_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.data_do_dia = DateTime.Now.ToString("dd-MM-yyyy");
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.InitializeComponent();
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0006199E File Offset: 0x0005FB9E
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x000619A8 File Offset: 0x0005FBA8
		internal virtual PictureBox PictureBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x000619B1 File Offset: 0x0005FBB1
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x000619BB File Offset: 0x0005FBBB
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x000619C4 File Offset: 0x0005FBC4
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x000619D0 File Offset: 0x0005FBD0
		internal virtual Button Bt_fechar
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_fechar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button1_Click);
				Button bt_fechar = this._Bt_fechar;
				if (bt_fechar != null)
				{
					bt_fechar.Click -= value2;
				}
				this._Bt_fechar = value;
				bt_fechar = this._Bt_fechar;
				if (bt_fechar != null)
				{
					bt_fechar.Click += value2;
				}
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x00061A13 File Offset: 0x0005FC13
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x00061A1D File Offset: 0x0005FC1D
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x00061A26 File Offset: 0x0005FC26
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x00061A30 File Offset: 0x0005FC30
		internal virtual Label Lb_versao { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00061A39 File Offset: 0x0005FC39
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x00061A43 File Offset: 0x0005FC43
		internal virtual Label Label8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00061A4C File Offset: 0x0005FC4C
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x00061A56 File Offset: 0x0005FC56
		internal virtual Label Label9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00061A5F File Offset: 0x0005FC5F
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x00061A69 File Offset: 0x0005FC69
		internal virtual Label Label10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00061A72 File Offset: 0x0005FC72
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x00061A7C File Offset: 0x0005FC7C
		internal virtual TextBox Tb_comment { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x00061A85 File Offset: 0x0005FC85
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x00061A90 File Offset: 0x0005FC90
		internal virtual Button Bt_comment
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_comment;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button2_Click);
				Button bt_comment = this._Bt_comment;
				if (bt_comment != null)
				{
					bt_comment.Click -= value2;
				}
				this._Bt_comment = value;
				bt_comment = this._Bt_comment;
				if (bt_comment != null)
				{
					bt_comment.Click += value2;
				}
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x00061AD3 File Offset: 0x0005FCD3
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x00061AE0 File Offset: 0x0005FCE0
		internal virtual Button Bt_enviar
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_enviar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Bt_enviar_Click);
				Button bt_enviar = this._Bt_enviar;
				if (bt_enviar != null)
				{
					bt_enviar.Click -= value2;
				}
				this._Bt_enviar = value;
				bt_enviar = this._Bt_enviar;
				if (bt_enviar != null)
				{
					bt_enviar.Click += value2;
				}
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00061B23 File Offset: 0x0005FD23
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x00061B30 File Offset: 0x0005FD30
		internal virtual Button Bt_anexo
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_anexo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnIncluiAnexo_Click);
				Button bt_anexo = this._Bt_anexo;
				if (bt_anexo != null)
				{
					bt_anexo.Click -= value2;
				}
				this._Bt_anexo = value;
				bt_anexo = this._Bt_anexo;
				if (bt_anexo != null)
				{
					bt_anexo.Click += value2;
				}
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00061B73 File Offset: 0x0005FD73
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x00061B7D File Offset: 0x0005FD7D
		internal virtual OpenFileDialog OFD { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00061B86 File Offset: 0x0005FD86
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x00061B90 File Offset: 0x0005FD90
		internal virtual CheckedListBox Ckd_listbox { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00061B99 File Offset: 0x0005FD99
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x00061BA4 File Offset: 0x0005FDA4
		internal virtual Button Bt_apagar
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_apagar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Bt_apagar_Click);
				Button bt_apagar = this._Bt_apagar;
				if (bt_apagar != null)
				{
					bt_apagar.Click -= value2;
				}
				this._Bt_apagar = value;
				bt_apagar = this._Bt_apagar;
				if (bt_apagar != null)
				{
					bt_apagar.Click += value2;
				}
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00061BE7 File Offset: 0x0005FDE7
		private void Sobre_BeeTool_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.SobreToolStripMenuItem.Enabled = false;
			this.ver_versao();
			base.Height = 155;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00061C13 File Offset: 0x0005FE13
		private void Button1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00061C20 File Offset: 0x0005FE20
		private void Bt_enviar_Click(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.Tb_comment.Text, "", false) == 0;
			if (flag)
			{
				bool flag2 = MessageBox.Show("Não escreveu qualquer sugestão. Deseja enviar o email mesmo assim?", "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
				if (flag2)
				{
					this.email();
				}
				else
				{
					this.Tb_comment.Select();
					this.Tb_comment.Focus();
				}
			}
			else
			{
				bool flag3 = this.Ckd_listbox.Items.Count == 0;
				if (flag3)
				{
					bool flag4 = MessageBox.Show("Não adicionou nenhum anexo. Deseja enviar o email mesmo assim?", "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
					if (flag4)
					{
						this.email();
					}
				}
				else
				{
					bool flag5 = Operators.CompareString(this.Tb_comment.Text, "", false) != 0 & this.Ckd_listbox.Items.Count != 0;
					if (flag5)
					{
						this.email();
					}
				}
			}
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00061D08 File Offset: 0x0005FF08
		public void email()
		{
			MailMessage mensagem = new MailMessage();
			SmtpClient smtpClient = new SmtpClient("LN203GATE01");
			mensagem = new MailMessage();
			mensagem.From = new MailAddress("\"BeeTool\"BEETOOL@beetool.pt");
			mensagem.To.Add("tgomes@mousquetaires.com");
			mensagem.Subject = Conversions.ToString(Operators.AddObject(Operators.AddObject("Anomalia \\ Sugestão - ", this.data_do_dia), ""));
			mensagem.IsBodyHtml = true;
			checked
			{
				int num = this.Ckd_listbox.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					mensagem.Attachments.Add(new Attachment(Conversions.ToString(this.Ckd_listbox.Items[i])));
				}
				mensagem.Body = Conversions.ToString(Operators.AddObject(Operators.AddObject("<br/>" + this.Tb_comment.Text + "<br/><br/>Anomalia \\ Sugestão - Sugerida por:<br/>", this.atu_login), "<br/><br/>Esta mensagem foi enviada atraves de um sistema automático. Por favor não responda a esta mensagem!<br/>Cumprimentos,<br/>BEECLOUD - Departamento de Informatica - ALCANENA<br/>Tel : 249 880 307"));
				smtpClient.UseDefaultCredentials = false;
				smtpClient.Send(mensagem);
				Interaction.MsgBox("A Anomalia\\Sugestão foi enviada.", MsgBoxStyle.OkOnly, null);
				base.Close();
			}
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00061E24 File Offset: 0x00060024
		private void tamanho_anexos()
		{
			checked
			{
				int num = this.Ckd_listbox.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					FileInfo anexo = new FileInfo(Conversions.ToString(this.Ckd_listbox.Items[i]));
					long tamanho_anexo = anexo.Length;
					bool flag = tamanho_anexo >= 1500000L;
					if (flag)
					{
						this.Ckd_listbox.SetItemChecked(i, true);
					}
				}
				int num2 = this.Ckd_listbox.CheckedItems.Count - 1;
				for (int @checked = num2; @checked >= 0; @checked += -1)
				{
					bool flag2 = MessageBox.Show(Conversions.ToString(Operators.AddObject(Operators.AddObject("O ficheiro ", this.Ckd_listbox.CheckedItems[@checked]), " excede o tamanho permitido de envio! Deseja suprimir este anexo?")), "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
					if (flag2)
					{
						this.Ckd_listbox.Items.Remove(RuntimeHelpers.GetObjectValue(this.Ckd_listbox.CheckedItems[@checked]));
					}
					else
					{
						this.Ckd_listbox.SetItemChecked(@checked, false);
					}
				}
			}
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00061F40 File Offset: 0x00060140
		private void btnIncluiAnexo_Click(object sender, EventArgs e)
		{
			this.OFD.CheckFileExists = true;
			this.OFD.Title = "Selecione um arquivo para anexar";
			this.OFD.FileName = "";
			this.OFD.ShowDialog();
			bool flag = this.Ckd_listbox.Items.Count == 4;
			checked
			{
				if (flag)
				{
					Interaction.MsgBox("Limite Máximo de 4 anexos por email atingido.", MsgBoxStyle.OkOnly, null);
					this.Tb_comment.Select();
				}
				else
				{
					int num = Information.UBound(this.OFD.FileNames, 1);
					for (int Conta = 0; Conta <= num; Conta++)
					{
						bool flag2 = Operators.CompareString(this.OFD.FileName, "", false) == 0;
						if (!flag2)
						{
							FileInfo anexo = new FileInfo(this.OFD.FileNames[Conta]);
							long tamanho_anexo = anexo.Length;
							bool flag3 = tamanho_anexo >= 1500000L;
							if (flag3)
							{
								Interaction.MsgBox("O ficheiro " + this.OFD.FileNames[Conta] + " excede o tamanho permitido de envio! Escolha outro anexo sff.", MsgBoxStyle.Information, "TAMANHO MÁXIMO PERMITIDO 1,5Mb.");
								this.Bt_anexo.PerformClick();
							}
							else
							{
								this.Ckd_listbox.Items.Add(this.OFD.FileNames[Conta]);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00062092 File Offset: 0x00060292
		private void Button2_Click(object sender, EventArgs e)
		{
			base.Height = 340;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x000620A4 File Offset: 0x000602A4
		public void ver_versao()
		{
			bool flag = !MyProject.Computer.FileSystem.FileExists(MyProject.Computer.FileSystem.CurrentDirectory + "\\BeeTool.exe");
			if (flag)
			{
				this.VersaoDessePrograma = Application.ProductVersion;
				this.Lb_versao.Text = "";
			}
			else
			{
				FileVersionInfo myFileVersionInfo = FileVersionInfo.GetVersionInfo(MyProject.Computer.FileSystem.CurrentDirectory + "\\BeeTool.exe");
				this.VersaoDessePrograma = myFileVersionInfo.FileVersion;
				this.Lb_versao.Text = this.VersaoDessePrograma;
			}
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00062140 File Offset: 0x00060340
		public void apagar_anexos()
		{
			bool flag = this.Ckd_listbox.CheckedItems.Count > 0;
			checked
			{
				if (flag)
				{
					int num = this.Ckd_listbox.CheckedItems.Count - 1;
					for (int @checked = num; @checked >= 0; @checked += -1)
					{
						this.Ckd_listbox.Items.Remove(RuntimeHelpers.GetObjectValue(this.Ckd_listbox.CheckedItems[@checked]));
					}
				}
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000621AD File Offset: 0x000603AD
		private void Bt_apagar_Click(object sender, EventArgs e)
		{
			this.apagar_anexos();
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x000621B7 File Offset: 0x000603B7
		private void fechar()
		{
			MyProject.Forms.Menu_app.SobreToolStripMenuItem.Enabled = true;
		}

		// Token: 0x0400046D RID: 1133
		public string ultimaversao;

		// Token: 0x0400046E RID: 1134
		public string VersaoDessePrograma;

		// Token: 0x0400046F RID: 1135
		public object data_do_dia;

		// Token: 0x04000470 RID: 1136
		private object atu_login;
	}
}
