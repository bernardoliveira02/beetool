using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x02000009 RID: 9
	[DesignerGenerated]
	public partial class BeeTool : Form
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00003034 File Offset: 0x00001234
		public BeeTool()
		{
			base.Load += this.Form1_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.InitializeComponent();
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000039C8 File Offset: 0x00001BC8
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000039D4 File Offset: 0x00001BD4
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
				EventHandler value2 = new EventHandler(this.TextBox1_GotFocus);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.TextBox1_KeyPress);
				KeyEventHandler value4 = new KeyEventHandler(this.TextBox1_KeyUp);
				EventHandler value5 = new EventHandler(this.TextBox1_LostFocus);
				TextBox textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
				}
				this._TextBox1 = value;
				textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
				}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003A74 File Offset: 0x00001C74
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003A80 File Offset: 0x00001C80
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
				EventHandler value2 = new EventHandler(this.TextBox2_GotFocus);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.TextBox2_KeyPress);
				KeyEventHandler value4 = new KeyEventHandler(this.TextBox2_KeyUp);
				EventHandler value5 = new EventHandler(this.TextBox2_LostFocus);
				TextBox textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
				}
				this._TextBox2 = value;
				textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003B20 File Offset: 0x00001D20
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00003B2C File Offset: 0x00001D2C
		internal virtual TextBox TextBox3
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.TextBox3_GotFocus);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.TextBox3_KeyPress);
				KeyEventHandler value4 = new KeyEventHandler(this.TextBox3_KeyUp);
				EventHandler value5 = new EventHandler(this.TextBox3_LostFocus);
				TextBox textBox = this._TextBox3;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
				}
				this._TextBox3 = value;
				textBox = this._TextBox3;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003BCC File Offset: 0x00001DCC
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003BD6 File Offset: 0x00001DD6
		internal virtual Label label_atu { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003BDF File Offset: 0x00001DDF
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003BEC File Offset: 0x00001DEC
		internal virtual DataGridView DataGridView1
		{
			[CompilerGenerated]
			get
			{
				return this._DataGridView1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewBindingCompleteEventHandler value2 = new DataGridViewBindingCompleteEventHandler(this.DataGridView1_DataBindingComplete);
				DataGridViewCellMouseEventHandler value3 = new DataGridViewCellMouseEventHandler(this.DataGridView1_CellmouseClick);
				DataGridView dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.DataBindingComplete -= value2;
					dataGridView.CellMouseClick -= value3;
				}
				this._DataGridView1 = value;
				dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.DataBindingComplete += value2;
					dataGridView.CellMouseClick += value3;
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003C4A File Offset: 0x00001E4A
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003C54 File Offset: 0x00001E54
		internal virtual TextBox TextBox4
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.TextBox4_GotFocus);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.TextBox4_KeyPress);
				KeyEventHandler value4 = new KeyEventHandler(this.TextBox4_KeyUp);
				EventHandler value5 = new EventHandler(this.TextBox4_LostFocus);
				TextBox textBox = this._TextBox4;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
				}
				this._TextBox4 = value;
				textBox = this._TextBox4;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003CF4 File Offset: 0x00001EF4
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003D00 File Offset: 0x00001F00
		internal virtual TextBox TextBox5
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.TextBox5_GotFocus);
				KeyEventHandler value3 = new KeyEventHandler(this.TextBox5_KeyUp);
				EventHandler value4 = new EventHandler(this.TextBox5_LostFocus);
				TextBox textBox = this._TextBox5;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyUp -= value3;
					textBox.LostFocus -= value4;
				}
				this._TextBox5 = value;
				textBox = this._TextBox5;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyUp += value3;
					textBox.LostFocus += value4;
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003D79 File Offset: 0x00001F79
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003D84 File Offset: 0x00001F84
		internal virtual Button bt_Login
		{
			[CompilerGenerated]
			get
			{
				return this._bt_Login;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Login_Click);
				Button bt_Login = this._bt_Login;
				if (bt_Login != null)
				{
					bt_Login.Click -= value2;
				}
				this._bt_Login = value;
				bt_Login = this._bt_Login;
				if (bt_Login != null)
				{
					bt_Login.Click += value2;
				}
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003DC7 File Offset: 0x00001FC7
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003DD1 File Offset: 0x00001FD1
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003DDA File Offset: 0x00001FDA
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003DE4 File Offset: 0x00001FE4
		internal virtual Button alt_senha
		{
			[CompilerGenerated]
			get
			{
				return this._alt_senha;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.alt_senha_Click);
				Button alt_senha = this._alt_senha;
				if (alt_senha != null)
				{
					alt_senha.Click -= value2;
				}
				this._alt_senha = value;
				alt_senha = this._alt_senha;
				if (alt_senha != null)
				{
					alt_senha.Click += value2;
				}
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003E28 File Offset: 0x00002028
		private void Form1_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.AssistênciaToolStripMenuItem.Enabled = false;
			this.Label1.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Login efectuado como ", this.atu_login), "!!!"));
			string strHostName = Dns.GetHostName();
			this.strUser = strHostName.Replace("w3124", "");
			this.label_atu.Text = this.strUser;
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select  telefone, utilizador, USERID, TAG,  NAME, date_format(LASTCOME, '%d-%m-%Y' ) from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id Join ocsweb.utilizadores tab_utilizadores on tab_hardware.USERID = tab_utilizadores.login and tab_accountinfo.tag = tab_utilizadores.departamento where DATE_SUB(CURDATE(),INTERVAL 5 DAY) <= LASTCOME order by telefone";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[2].HeaderText = "login";
			this.DataGridView1.Columns[3].Width = 130;
			this.DataGridView1.Columns[3].HeaderText = "departamento";
			this.DataGridView1.Columns[4].Width = 110;
			this.DataGridView1.Columns[4].HeaderText = "nome do PC";
			this.DataGridView1.Columns[5].Width = 75;
			this.DataGridView1.Columns[5].HeaderText = "Último Login";
			this.DataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000040D4 File Offset: 0x000022D4
		private void TextBox1_GotFocus(object sender, EventArgs e)
		{
			this.TextBox1.Text = "";
			string telefone = this.TextBox1.Text;
			this.pesquisa(telefone);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004108 File Offset: 0x00002308
		private void TextBox2_GotFocus(object sender, EventArgs e)
		{
			this.TextBox2.Text = "";
			string nome_utilizador = this.TextBox2.Text;
			this.pesquisa2(nome_utilizador);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000413C File Offset: 0x0000233C
		private void TextBox3_GotFocus(object sender, EventArgs e)
		{
			this.TextBox3.Text = "";
			string login = this.TextBox3.Text;
			this.pesquisa3(login);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004170 File Offset: 0x00002370
		private void TextBox4_GotFocus(object sender, EventArgs e)
		{
			this.TextBox4.Text = "";
			string departamento = this.TextBox4.Text;
			this.pesquisa4(departamento);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000041A4 File Offset: 0x000023A4
		private void TextBox5_GotFocus(object sender, EventArgs e)
		{
			this.TextBox5.Text = "";
			string nome_do_pc = this.TextBox5.Text;
			this.pesquisa5(nome_do_pc);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000041D8 File Offset: 0x000023D8
		private void TextBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.OkOnly, null);
				e.Handled = true;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004220 File Offset: 0x00002420
		private void TextBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = Strings.Asc(e.KeyChar) != 8;
			if (flag)
			{
				bool flag2 = char.IsDigit(e.KeyChar);
				if (flag2)
				{
					e.KeyChar = '\0';
					e.Handled = true;
					Interaction.MsgBox("Só aceita letras!!!", MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000427C File Offset: 0x0000247C
		private void TextBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = Strings.Asc(e.KeyChar) != 8;
			if (flag)
			{
				bool flag2 = char.IsDigit(e.KeyChar);
				if (flag2)
				{
					e.KeyChar = '\0';
					e.Handled = true;
					Interaction.MsgBox("Só aceita letras!!!", MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000042D8 File Offset: 0x000024D8
		private void TextBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = Strings.Asc(e.KeyChar) != 8;
			if (flag)
			{
				bool flag2 = char.IsDigit(e.KeyChar);
				if (flag2)
				{
					e.KeyChar = '\0';
					e.Handled = true;
					Interaction.MsgBox("Só aceita letras!!!", MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004334 File Offset: 0x00002534
		private void TextBox1_KeyUp(object sender, KeyEventArgs e)
		{
			string telefone = this.TextBox1.Text;
			this.pesquisa(telefone);
			this.DataGridView1.Refresh();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004364 File Offset: 0x00002564
		private void TextBox2_KeyUp(object sender, KeyEventArgs e)
		{
			string nome_utilizador = this.TextBox2.Text;
			this.pesquisa2(nome_utilizador);
			this.DataGridView1.Refresh();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004394 File Offset: 0x00002594
		private void TextBox3_KeyUp(object sender, KeyEventArgs e)
		{
			string login = this.TextBox3.Text;
			this.pesquisa3(login);
			this.DataGridView1.Refresh();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000043C4 File Offset: 0x000025C4
		private void TextBox4_KeyUp(object sender, KeyEventArgs e)
		{
			string departamento = this.TextBox4.Text;
			this.pesquisa4(departamento);
			this.DataGridView1.Refresh();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000043F4 File Offset: 0x000025F4
		private void TextBox5_KeyUp(object sender, KeyEventArgs e)
		{
			string nome_do_pc = this.TextBox5.Text;
			this.pesquisa5(nome_do_pc);
			this.DataGridView1.Refresh();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004424 File Offset: 0x00002624
		public void actualizar()
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select  telefone, utilizador, USERID, TAG,  NAME, date_format(LASTCOME, '%d-%m-%Y' ) from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id Join ocsweb.utilizadores tab_utilizadores on tab_hardware.USERID = tab_utilizadores.login and tab_accountinfo.tag = tab_utilizadores.departamento where DATE_SUB(CURDATE(),INTERVAL 5 DAY) <= LASTCOME order by telefone";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
			this.DataGridView1.Columns[4].Width = 110;
			this.DataGridView1.Columns[5].Width = 65;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000045D8 File Offset: 0x000027D8
		public void pesquisa(string telefone)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, USERID, TAG,  NAME, date_format(LASTCOME, '%d-%m-%Y' )  from ocsweb.hardware tab_hardware join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id join ocsweb.utilizadores tab_utilizadores on tab_hardware.USERID = tab_utilizadores.login and tab_accountinfo.tag = tab_utilizadores.departamento where DATE_SUB(CURDATE(),INTERVAL 5 DAY) <= LASTCOME and telefone like '%" + telefone + "%' order by telefone";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
			this.DataGridView1.Columns[4].Width = 110;
			this.DataGridView1.Columns[5].Width = 65;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004798 File Offset: 0x00002998
		public void pesquisa2(string nome_utilizador)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, USERID, TAG,  NAME, date_format(LASTCOME, '%d-%m-%Y' )  from ocsweb.hardware tab_hardware join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id join ocsweb.utilizadores tab_utilizadores on tab_hardware.USERID = tab_utilizadores.login and tab_accountinfo.tag = tab_utilizadores.departamento where DATE_SUB(CURDATE(),INTERVAL 5 DAY) <= LASTCOME and utilizador like '%" + nome_utilizador + "%' order by utilizador asc, date_format(LASTCOME, '%d-%m-%Y' ) desc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
			this.DataGridView1.Columns[4].Width = 110;
			this.DataGridView1.Columns[5].Width = 65;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004958 File Offset: 0x00002B58
		public void pesquisa3(string login)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, USERID, TAG,  NAME, date_format(LASTCOME, '%d-%m-%Y' )  from ocsweb.hardware tab_hardware join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id join ocsweb.utilizadores tab_utilizadores on tab_hardware.USERID = tab_utilizadores.login and tab_accountinfo.tag = tab_utilizadores.departamento where DATE_SUB(CURDATE(),INTERVAL 5 DAY) <= LASTCOME and USERID like '" + login + "%' order by userid asc, date_format(LASTCOME, '%d-%m-%Y' ) desc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
			this.DataGridView1.Columns[4].Width = 110;
			this.DataGridView1.Columns[5].Width = 65;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004B18 File Offset: 0x00002D18
		public void pesquisa4(string departamento)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, USERID, TAG,  NAME, date_format(LASTCOME, '%d-%m-%Y' )  from ocsweb.hardware tab_hardware join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id join ocsweb.utilizadores tab_utilizadores on tab_hardware.USERID = tab_utilizadores.login where DATE_SUB(CURDATE(),INTERVAL 5 DAY) <= LASTCOME and tag like '" + departamento + "%' order by tag asc, date_format(LASTCOME, '%d-%m-%Y' ) desc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
			this.DataGridView1.Columns[4].Width = 110;
			this.DataGridView1.Columns[5].Width = 65;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004CD8 File Offset: 0x00002ED8
		public void pesquisa5(string nome_do_pc)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, USERID, TAG,  NAME, date_format(LASTCOME, '%d-%m-%Y' )  from ocsweb.hardware tab_hardware join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id join ocsweb.utilizadores tab_utilizadores on tab_hardware.USERID = tab_utilizadores.login where DATE_SUB(CURDATE(),INTERVAL 5 DAY) <= LASTCOME and name like '%" + nome_do_pc + "%' order by name asc, date_format(LASTCOME, '%d-%m-%Y' ) desc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
			this.DataGridView1.Columns[4].Width = 110;
			this.DataGridView1.Columns[5].Width = 65;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004E95 File Offset: 0x00003095
		private void TextBox1_LostFocus(object sender, EventArgs e)
		{
			this.TextBox1.Text = "Telefone";
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004EA9 File Offset: 0x000030A9
		private void TextBox2_LostFocus(object sender, EventArgs e)
		{
			this.TextBox2.Text = "Utilizador";
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004EBD File Offset: 0x000030BD
		private void TextBox3_LostFocus(object sender, EventArgs e)
		{
			this.TextBox3.Text = "Login";
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004ED1 File Offset: 0x000030D1
		private void TextBox4_LostFocus(object sender, EventArgs e)
		{
			this.TextBox4.Text = "Departamento";
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004EE5 File Offset: 0x000030E5
		private void TextBox5_LostFocus(object sender, EventArgs e)
		{
			this.TextBox5.Text = "Nome do PC";
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004EFC File Offset: 0x000030FC
		private void DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			DataGridView gridView = (DataGridView)sender;
			gridView.ClearSelection();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004F18 File Offset: 0x00003118
		public void DataGridView1_CellmouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			bool flag = e.RowIndex == -1;
			if (flag)
			{
				this.resultado = Conversions.ToString(0);
			}
			else
			{
				this.resultado = this.DataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
				this.resultado2 = this.DataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
			}
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = string.Concat(new string[]
			{
				"select IPADDR, departamento from ocsweb.hardware tab_hardware join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id join ocsweb.utilizadores tab_utilizadores on tab_accountinfo.tag = tab_utilizadores.departamento where tab_hardware.USERID = '",
				this.resultado,
				"' and tab_utilizadores.departamento = '",
				this.resultado2,
				"'"
			});
			MySqlCommand cmd = new MySqlCommand(sql, cnn);
			this.ip = Convert.ToString(RuntimeHelpers.GetObjectValue(cmd.ExecuteScalar()));
			bool flag2 = e.Button == MouseButtons.Right;
			if (flag2)
			{
				try
				{
					foreach (object obj in this.DataGridView1.SelectedRows)
					{
						DataGridViewRow row = (DataGridViewRow)obj;
						row.Selected = false;
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				bool flag3 = e.RowIndex == -1;
				if (flag3)
				{
					this.resultado = Conversions.ToString(0);
				}
				else
				{
					this.DataGridView1.Rows[e.RowIndex].Selected = true;
					this.DataGridView1.DefaultCellStyle.BackColor = Color.White;
				}
				ContextMenuStrip cms = new ContextMenuStrip();
				ToolStripItem item = cms.Items.Add("VNC");
				item.Tag = 1;
				item.Click += delegate(object a0, EventArgs a1)
				{
					this.vnc();
				};
				ToolStripItem item2 = cms.Items.Add("RDP");
				item2.Tag = 2;
				item2.Click += delegate(object a0, EventArgs a1)
				{
					this.rdp();
				};
				ToolStripItem item3 = cms.Items.Add("PING");
				item3.Tag = 3;
				item3.Click += delegate(object a0, EventArgs a1)
				{
					this.ping();
				};
				cms.Show(this.DataGridView1, e.Location);
				ToolStripItem item4 = cms.Items.Add("OCS");
				item4.Tag = 4;
				item4.Click += delegate(object a0, EventArgs a1)
				{
					this.ocs();
				};
			}
			else
			{
				this.actualizar();
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000051E0 File Offset: 0x000033E0
		private void log_vnc()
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
				this.ip,
				"','",
				this.resultado,
				"', 'VNC' , LOCALTIME())"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			cnn.Close();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00005268 File Offset: 0x00003468
		private void log_rdp()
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
				this.ip,
				"','",
				this.resultado,
				"', 'RDP' , LOCALTIME())"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			cnn.Close();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000052F0 File Offset: 0x000034F0
		private void log_ping()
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
				this.ip,
				"','",
				this.resultado,
				"', 'PING' , LOCALTIME())"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			cnn.Close();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005378 File Offset: 0x00003578
		private void rdp()
		{
			Interaction.Shell("C:\\WINDOWS\\System32\\mstsc.exe " + ("/v " + this.ip), AppWinStyle.NormalFocus, false, -1);
			this.log_rdp();
			this.actualizar();
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000053AC File Offset: 0x000035AC
		private void ping()
		{
			Interaction.Shell("C:\\WINDOWS\\System32\\cmd.exe /K ping " + this.ip + " -t", AppWinStyle.NormalFocus, false, -1);
			this.log_ping();
			this.actualizar();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000053DC File Offset: 0x000035DC
		private void vnc()
		{
			bool flag = Operators.CompareString(this.ip.ToString(), "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Nenhum Ip associado a este user no OCS!!!", MsgBoxStyle.Critical, "Erro!");
				this.actualizar();
			}
			else
			{
				string senha_vnc = "sip32";
				bool flag2 = File.Exists("G:\\PUBLIC\\vncviewer.exe ");
				if (flag2)
				{
					Interaction.Shell("G:\\PUBLIC\\vncviewer.exe " + this.ip, AppWinStyle.NormalFocus, false, -1);
				}
				else
				{
					Interaction.Shell(MyProject.Computer.FileSystem.CurrentDirectory + "\\vncviewer.exe", AppWinStyle.MinimizedFocus, false, -1);
					SendKeys.Send(this.ip + "{enter}");
				}
				SendKeys.Send(senha_vnc + "{enter}");
				this.actualizar();
				this.log_vnc();
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000054B4 File Offset: 0x000036B4
		private void ocs()
		{
			DataTable ds = new DataTable();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = string.Concat(new string[]
			{
				"select ID, userid from ocsweb.hardware tab_hardware join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id join ocsweb.utilizadores tab_utilizadores on tab_accountinfo.tag = tab_utilizadores.departamento where tab_hardware.USERID = '",
				this.resultado,
				"' and tab_utilizadores.departamento = '",
				this.resultado2,
				"'"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			this.id = Conversions.ToString(ds.Rows[0][0]);
			cnn.Close();
			this.actualizar();
			Process.Start(("http://172.16.43.20/ocsreports/index.php?function=computer&head=1&systemid=" + this.id) ?? "");
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00005570 File Offset: 0x00003770
		private void Login_Click(object sender, EventArgs e)
		{
			Login oform = new Login();
			base.Enabled = false;
			oform.Show();
			oform.BringToFront();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000559A File Offset: 0x0000379A
		private void alt_senha_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Pass_change.Show();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000055AD File Offset: 0x000037AD
		private void fechar()
		{
			MyProject.Forms.Menu_app.AssistênciaToolStripMenuItem.Enabled = true;
		}

		// Token: 0x04000018 RID: 24
		public string strUser;

		// Token: 0x04000019 RID: 25
		public string ip;

		// Token: 0x0400001A RID: 26
		public string id;

		// Token: 0x0400001B RID: 27
		public string resultado;

		// Token: 0x0400001C RID: 28
		public string resultado2;

		// Token: 0x0400001D RID: 29
		private object atu_login;
	}
}
