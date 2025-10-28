using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x02000018 RID: 24
	[DesignerGenerated]
	public partial class Login : Form
	{
		// Token: 0x060006F5 RID: 1781 RVA: 0x0004F5D4 File Offset: 0x0004D7D4
		public Login()
		{
			base.Load += this.Login_Load;
			base.KeyDown += this.Pass_change_KeyDown;
			this.InitializeComponent();
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0004FE1E File Offset: 0x0004E01E
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0004FE28 File Offset: 0x0004E028
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0004FE31 File Offset: 0x0004E031
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0004FE3B File Offset: 0x0004E03B
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0004FE44 File Offset: 0x0004E044
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0004FE50 File Offset: 0x0004E050
		internal virtual TextBox TextBox1
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler value2 = new KeyPressEventHandler(this.TextBox1_KeyPress);
				KeyEventHandler value3 = new KeyEventHandler(this.TextBox2_keydown);
				TextBox textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.KeyPress -= value2;
					textBox.KeyDown -= value3;
				}
				this._TextBox1 = value;
				textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.KeyPress += value2;
					textBox.KeyDown += value3;
				}
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x0004FEAE File Offset: 0x0004E0AE
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x0004FEB8 File Offset: 0x0004E0B8
		internal virtual TextBox TextBox2
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.TextBox2_keydown);
				TextBox textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.KeyDown -= value2;
				}
				this._TextBox2 = value;
				textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.KeyDown += value2;
				}
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x0004FEFB File Offset: 0x0004E0FB
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x0004FF08 File Offset: 0x0004E108
		internal virtual Button Button1
		{
			[CompilerGenerated]
			get
			{
				return this._Button1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button1_Click);
				Button button = this._Button1;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button1 = value;
				button = this._Button1;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0004FF4B File Offset: 0x0004E14B
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x0004FF58 File Offset: 0x0004E158
		internal virtual Button Button2
		{
			[CompilerGenerated]
			get
			{
				return this._Button2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button2_Click);
				Button button = this._Button2;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button2 = value;
				button = this._Button2;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0004FF9B File Offset: 0x0004E19B
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x0004FFA8 File Offset: 0x0004E1A8
		internal virtual Button Button3
		{
			[CompilerGenerated]
			get
			{
				return this._Button3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button3_Click);
				Button button = this._Button3;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button3 = value;
				button = this._Button3;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x0004FFEB File Offset: 0x0004E1EB
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x0004FFF5 File Offset: 0x0004E1F5
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0004FFFE File Offset: 0x0004E1FE
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00050008 File Offset: 0x0004E208
		internal virtual Timer Timer1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x00050011 File Offset: 0x0004E211
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x0005001B File Offset: 0x0004E21B
		internal virtual Timer Timer2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x00050024 File Offset: 0x0004E224
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x0005002E File Offset: 0x0004E22E
		internal virtual PictureBox LogoPictureBox { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x00050037 File Offset: 0x0004E237
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x00050044 File Offset: 0x0004E244
		internal virtual LinkLabel LinkLabel1
		{
			[CompilerGenerated]
			get
			{
				return this._LinkLabel1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				LinkLabelLinkClickedEventHandler value2 = new LinkLabelLinkClickedEventHandler(this.LinkLabel1_LinkClicked);
				LinkLabel linkLabel = this._LinkLabel1;
				if (linkLabel != null)
				{
					linkLabel.LinkClicked -= value2;
				}
				this._LinkLabel1 = value;
				linkLabel = this._LinkLabel1;
				if (linkLabel != null)
				{
					linkLabel.LinkClicked += value2;
				}
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00050087 File Offset: 0x0004E287
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00050091 File Offset: 0x0004E291
		internal virtual ToolTip ToolTip1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06000712 RID: 1810 RVA: 0x0005009C File Offset: 0x0004E29C
		public void fechar_form()
		{
			bool flag = Operators.CompareString(this.TextBox1.Text, "", false) != 0 | Operators.CompareString(this.TextBox2.Text, "", false) != 0;
			if (flag)
			{
				this.TextBox1.Clear();
				this.TextBox2.Clear();
				this.Timer1.Interval = 60000;
			}
			else
			{
				this.Timer1.Stop();
				Application.Exit();
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00050124 File Offset: 0x0004E324
		private void Login_Load(object sender, EventArgs e)
		{
			this.TextBox2.PasswordChar = '*';
			string strHostName = Dns.GetHostName();
			this.strUser = strHostName.Replace("w3124", "");
			bool flag = Operators.CompareString(this.strUser, "W3124TFJ", false) == 0;
			if (flag)
			{
				Process.Start("C:\\Windows\\System32\\OSK.EXE");
			}
			bool flag2 = DateTime.Now.Hour < 12;
			if (flag2)
			{
				this.Label3.Text = "Bom Dia !";
			}
			else
			{
				bool flag3 = DateTime.Now.Hour >= 12 & DateTime.Now.Hour < 20;
				if (flag3)
				{
					this.Label3.Text = "Boa Tarde !";
				}
				else
				{
					bool flag4 = DateTime.Now.Hour >= 20;
					if (flag4)
					{
						this.Label3.Text = "Boa Noite !";
					}
				}
			}
			this.Timer1.Interval = 120000;
			this.Timer1.Enabled = true;
			this.Timer1.Tick += delegate(object a0, EventArgs a1)
			{
				this.fechar_form();
			};
			this.TextBox1.Text = MySettingsProperty.Settings.username;
			Button[] btnArea = new Button[]
			{
				this.Button1,
				this.Button2,
				this.Button3
			};
			foreach (Button btn in btnArea)
			{
				btn.MouseLeave += this.Button_MouseLeave;
				btn.MouseEnter += this.Button_MouseEnter;
			}
			this.TextBox2.Select();
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000502E0 File Offset: 0x0004E4E0
		private void Button_MouseLeave(object sender, EventArgs e)
		{
			((Button)sender).BackColor = Color.Transparent;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000502F4 File Offset: 0x0004E4F4
		private void Button_MouseEnter(object sender, EventArgs e)
		{
			((Button)sender).BackColor = Color.LightBlue;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00050308 File Offset: 0x0004E508
		private void Pass_change_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				base.Close();
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0005032C File Offset: 0x0004E52C
		private void log_login()
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = string.Concat(new string[]
			{
				"insert into logs (atu,ip,utilizador,operacao,data_hora) values ('",
				this.strUser,
				"', '",
				this.meuip,
				"','",
				this.TextBox1.Text,
				"', 'Login' , LOCALTIME())"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			cnn.Close();
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x000503BC File Offset: 0x0004E5BC
		private void log_logout()
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = string.Concat(new string[]
			{
				"insert into logs (atu,ip,utilizador,operacao,data_hora) values ('",
				this.strUser,
				"', '",
				this.meuip,
				"','",
				this.TextBox1.Text,
				"', 'Logout' , LOCALTIME())"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			cnn.Close();
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0005044C File Offset: 0x0004E64C
		private void TextBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = Strings.Asc(e.KeyChar) != 8;
			if (flag)
			{
				bool flag2 = char.IsDigit(e.KeyChar);
				if (flag2)
				{
					e.KeyChar = '\0';
					e.Handled = true;
					Interaction.MsgBox("O Login só aceita letras!!!", MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x000504A8 File Offset: 0x0004E6A8
		private void Button1_Click(object sender, EventArgs e)
		{
			IPHostEntry ip = Dns.GetHostEntry("");
			foreach (IPAddress adr in ip.AddressList)
			{
				bool flag = adr.AddressFamily == AddressFamily.InterNetwork;
				if (flag)
				{
					this.meuip = adr.ToString();
					break;
				}
			}
			string strHostName = Dns.GetHostName();
			this.strUser = strHostName.Replace("w3124", "");
			string strIPAddress = Dns.GetHostEntry(strHostName).AddressList[0].ToString();
			DataTable ds = new DataTable();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			try
			{
				bool flag2 = Operators.CompareString(this.TextBox1.Text, "", false) == 0 | Operators.CompareString(this.TextBox2.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Utilizador ou Password em branco! Preencha-os sff...", MsgBoxStyle.OkOnly, null);
					this.TextBox1.Clear();
					this.TextBox2.Clear();
					this.TextBox1.Focus();
				}
				else
				{
					string sql = string.Concat(new string[]
					{
						"select * from beecloud where atu_login ='",
						this.TextBox1.Text,
						"' and atu_password = '",
						this.TextBox2.Text,
						"'"
					});
					MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
					dscmd.Fill(ds);
					bool flag3 = ds.Rows.Count > 0;
					if (flag3)
					{
						this.tipo_utilizador = Conversions.ToString(ds.Rows[0][4]);
						this.atu_nome = Conversions.ToString(ds.Rows[0][1]);
						this.atu_login = Conversions.ToString(ds.Rows[0][2]);
						this.senha = this.TextBox2.Text;
						BeeTool beetool_lab = new BeeTool();
						MyProject.Forms.Util.ValorRecebido = this.atu_login;
						MyProject.Forms.Chamadas.ValorRecebido = this.atu_login;
						MyProject.Forms.mostrar_chamadas.ValorRecebido = this.atu_login;
						MySettingsProperty.Settings.username = this.atu_login;
						MySettingsProperty.Settings.Save();
						MySettingsProperty.Settings.Reload();
						bool flag4 = Operators.CompareString(this.tipo_utilizador, "Admin", false) == 0;
						if (flag4)
						{
							Interaction.MsgBox("Bem-vindo, " + this.atu_nome + " o seu login é de Administrador ", MsgBoxStyle.OkOnly, null);
							this.TextBox1.Clear();
							this.TextBox2.Clear();
							this.TextBox1.Focus();
							this.Label3.Text = "Bem-vindo, " + this.atu_nome;
							base.Hide();
							MyProject.Forms.BeeTool.Hide();
							MyProject.Forms.BeeTool_Admin.Show();
						}
						else
						{
							bool flag5 = Operators.CompareString(this.tipo_utilizador, "Atu", false) == 0 | Operators.CompareString(this.tipo_utilizador, "Ass", false) == 0;
							if (flag5)
							{
								this.TextBox1.Clear();
								this.TextBox2.Clear();
								this.TextBox1.Focus();
								this.Label3.Text = "Bem-vindo, " + this.atu_nome;
								this.Timer1.Stop();
								base.Hide();
								MyProject.Forms.Menu_app.Show();
							}
							else
							{
								bool flag6 = Operators.CompareString(this.tipo_utilizador, "Sav", false) == 0;
								if (flag6)
								{
									this.TextBox1.Clear();
									this.TextBox2.Clear();
									this.TextBox1.Focus();
									this.Label3.Text = "Bem-vindo, " + this.atu_nome;
									this.Timer1.Stop();
									base.Hide();
									MyProject.Forms.Util.Show();
								}
							}
						}
					}
					else
					{
						Interaction.MsgBox("Utilizador ou Password incorrectos!", MsgBoxStyle.OkOnly, null);
						this.TextBox1.Clear();
						this.TextBox2.Clear();
						this.TextBox1.Focus();
					}
					ds.Dispose();
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00050948 File Offset: 0x0004EB48
		private void TextBox2_keydown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode == Keys.Return)
			{
				this.Button1.PerformClick();
			}
			Keys keyCode2 = e.KeyCode;
			if (keyCode2 == Keys.Escape)
			{
				this.Button3.PerformClick();
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00050994 File Offset: 0x0004EB94
		private void Button2_Click(object sender, EventArgs e)
		{
			this.TextBox1.Clear();
			this.TextBox2.Clear();
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x000509AF File Offset: 0x0004EBAF
		private void Button3_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x000509B8 File Offset: 0x0004EBB8
		private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			DataTable ds = new DataTable();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			try
			{
				bool flag = Operators.CompareString(this.TextBox1.Text, "", false) == 0;
				if (flag)
				{
					Interaction.MsgBox("Utilizador em branco! Preencha-o sff...\r\n(Igual ao login Novell)", MsgBoxStyle.OkOnly, null);
					this.TextBox1.Clear();
					this.TextBox1.Focus();
				}
				else
				{
					string sql = "select * from beecloud where atu_login = '" + this.TextBox1.Text + "'";
					MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
					dscmd.Fill(ds);
					bool flag2 = ds.Rows.Count > 0;
					if (flag2)
					{
						string atu_nome = Conversions.ToString(ds.Rows[0][1]);
						string atu_login = Conversions.ToString(ds.Rows[0][2]);
						string atu_password = Conversions.ToString(ds.Rows[0][3]);
						string email = Conversions.ToString(ds.Rows[0][5]);
						MailMessage mensagem = new MailMessage();
						SmtpClient smtpClient = new SmtpClient("LN203GATE01");
						mensagem = new MailMessage();
						mensagem.From = new MailAddress("BEETOOL@beetool.pt");
						mensagem.To.Add(email);
						mensagem.Subject = "O seu acesso á aplicação Beetool";
						mensagem.IsBodyHtml = false;
						mensagem.Body = string.Concat(new string[]
						{
							"Ex. Sr(a):",
							atu_nome,
							"\r\nconforme solicitado ás ",
							DateAndTime.Now.TimeOfDay.ToString().Substring(0, 5),
							" de ",
							Conversions.ToString(DateTime.Now.Date),
							" segue em baixo as suas credencias para entrar na aplicação BEETOOL; \r\n\r\n ATU: ",
							this.TextBox1.Text,
							"\r\n Password: ",
							atu_password,
							"\r\n\r\nEsta mensagem foi enviada atraves de um sistema automático. Por favor não responda a esta mensagem\r\nCumprimentos,\r\nBEECLOUD - Departamento de Informatica - ALCANENA\r\nTel : 249 880 307"
						});
						smtpClient.UseDefaultCredentials = false;
						smtpClient.Send(mensagem);
						Interaction.MsgBox("O pedido de senha para " + atu_login + " foi processado com sucesso! \r\nReceberá a password na sua caixa de mail.", MsgBoxStyle.Information, "");
						this.TextBox1.Clear();
						this.TextBox1.Focus();
					}
					else
					{
						Interaction.MsgBox("Utilizador incorrecto!", MsgBoxStyle.OkOnly, null);
						this.TextBox1.Clear();
						this.TextBox2.Clear();
						this.TextBox1.Focus();
					}
					ds.Dispose();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000371 RID: 881
		public string strUser;

		// Token: 0x04000372 RID: 882
		public string meuip;

		// Token: 0x04000373 RID: 883
		public string tipo_utilizador;

		// Token: 0x04000374 RID: 884
		public string atu_nome;

		// Token: 0x04000375 RID: 885
		public string atu_login;

		// Token: 0x04000376 RID: 886
		public string senha;

		// Token: 0x04000377 RID: 887
		public string ultimaversao;
	}
}
