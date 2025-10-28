using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x0200000A RID: 10
	[DesignerGenerated]
	public partial class BeeTool_Admin : Form
	{
		// Token: 0x0600008C RID: 140 RVA: 0x000055F0 File Offset: 0x000037F0
		public BeeTool_Admin()
		{
			base.Load += this.Beetool_admin_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.inserir_block = false;
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.InitializeComponent();
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00005F04 File Offset: 0x00004104
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00005F10 File Offset: 0x00004110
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
				KeyEventHandler value6 = new KeyEventHandler(this.Escape_keydown);
				KeyEventHandler value7 = new KeyEventHandler(this.Enter_keydown);
				TextBox textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
					textBox.KeyDown -= value6;
					textBox.KeyDown -= value7;
				}
				this._TextBox1 = value;
				textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
					textBox.KeyDown += value6;
					textBox.KeyDown += value7;
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00005FF0 File Offset: 0x000041F0
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00005FFC File Offset: 0x000041FC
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
				KeyEventHandler value6 = new KeyEventHandler(this.Escape_keydown);
				KeyEventHandler value7 = new KeyEventHandler(this.Enter_keydown);
				TextBox textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
					textBox.KeyDown -= value6;
					textBox.KeyDown -= value7;
				}
				this._TextBox2 = value;
				textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
					textBox.KeyDown += value6;
					textBox.KeyDown += value7;
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000060DC File Offset: 0x000042DC
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000060E8 File Offset: 0x000042E8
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
				KeyEventHandler value6 = new KeyEventHandler(this.Escape_keydown);
				KeyEventHandler value7 = new KeyEventHandler(this.Enter_keydown);
				TextBox textBox = this._TextBox3;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
					textBox.KeyDown -= value6;
					textBox.KeyDown -= value7;
				}
				this._TextBox3 = value;
				textBox = this._TextBox3;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
					textBox.KeyDown += value6;
					textBox.KeyDown += value7;
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000061C8 File Offset: 0x000043C8
		// (set) Token: 0x06000096 RID: 150 RVA: 0x000061D2 File Offset: 0x000043D2
		internal virtual Label label_atu { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000061DB File Offset: 0x000043DB
		// (set) Token: 0x06000098 RID: 152 RVA: 0x000061E8 File Offset: 0x000043E8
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
				DataGridViewCellEventHandler value3 = new DataGridViewCellEventHandler(this.DataGridView1_CellContentClick);
				DataGridView dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.DataBindingComplete -= value2;
					dataGridView.CellContentClick -= value3;
				}
				this._DataGridView1 = value;
				dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.DataBindingComplete += value2;
					dataGridView.CellContentClick += value3;
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00006246 File Offset: 0x00004446
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00006250 File Offset: 0x00004450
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
				KeyEventHandler value6 = new KeyEventHandler(this.Escape_keydown);
				KeyEventHandler value7 = new KeyEventHandler(this.Enter_keydown);
				TextBox textBox = this._TextBox4;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
					textBox.KeyDown -= value6;
					textBox.KeyDown -= value7;
				}
				this._TextBox4 = value;
				textBox = this._TextBox4;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
					textBox.KeyDown += value6;
					textBox.KeyDown += value7;
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00006330 File Offset: 0x00004530
		// (set) Token: 0x0600009C RID: 156 RVA: 0x0000633C File Offset: 0x0000453C
		internal virtual Button Inserir
		{
			[CompilerGenerated]
			get
			{
				return this._Inserir;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Inserir_Click);
				Button inserir = this._Inserir;
				if (inserir != null)
				{
					inserir.Click -= value2;
				}
				this._Inserir = value;
				inserir = this._Inserir;
				if (inserir != null)
				{
					inserir.Click += value2;
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009D RID: 157 RVA: 0x0000637F File Offset: 0x0000457F
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000638C File Offset: 0x0000458C
		internal virtual Button Modificar
		{
			[CompilerGenerated]
			get
			{
				return this._Modificar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Modificar_Click);
				Button modificar = this._Modificar;
				if (modificar != null)
				{
					modificar.Click -= value2;
				}
				this._Modificar = value;
				modificar = this._Modificar;
				if (modificar != null)
				{
					modificar.Click += value2;
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000063CF File Offset: 0x000045CF
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x000063DC File Offset: 0x000045DC
		internal virtual Button Eliminar
		{
			[CompilerGenerated]
			get
			{
				return this._Eliminar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Eliminar_Click);
				Button eliminar = this._Eliminar;
				if (eliminar != null)
				{
					eliminar.Click -= value2;
				}
				this._Eliminar = value;
				eliminar = this._Eliminar;
				if (eliminar != null)
				{
					eliminar.Click += value2;
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000641F File Offset: 0x0000461F
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000642C File Offset: 0x0000462C
		internal virtual Button Limpar
		{
			[CompilerGenerated]
			get
			{
				return this._Limpar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = delegate(object a0, EventArgs a1)
				{
					this.Limpar_Click();
				};
				Button limpar = this._Limpar;
				if (limpar != null)
				{
					limpar.Click -= value2;
				}
				this._Limpar = value;
				limpar = this._Limpar;
				if (limpar != null)
				{
					limpar.Click += value2;
				}
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00006470 File Offset: 0x00004670
		private void Beetool_admin_Load(object sender, EventArgs e)
		{
			this.Limpar.Enabled = false;
			this.Block2();
			string strHostName = Dns.GetHostName();
			this.strUser = strHostName.Replace("w3124", "");
			this.label_atu.Text = this.strUser;
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, login, departamento from utilizadores order by utilizador";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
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

		// Token: 0x060000A4 RID: 164 RVA: 0x00006634 File Offset: 0x00004834
		private void TextBox1_GotFocus(object sender, EventArgs e)
		{
			this.Block2();
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.TextBox1.Text = "";
				string telefone = this.TextBox1.Text;
				this.Pesquisa(telefone);
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00006680 File Offset: 0x00004880
		private void TextBox2_GotFocus(object sender, EventArgs e)
		{
			this.Block2();
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.TextBox2.Text = "";
				string nome_utilizador = this.TextBox2.Text;
				this.Pesquisa2(nome_utilizador);
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000066CC File Offset: 0x000048CC
		private void TextBox3_GotFocus(object sender, EventArgs e)
		{
			this.Block2();
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.TextBox3.Text = "";
				string login = this.TextBox3.Text;
				this.Pesquisa3(login);
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00006718 File Offset: 0x00004918
		private void TextBox4_GotFocus(object sender, EventArgs e)
		{
			this.Block2();
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.TextBox4.Text = "";
				string departamento = this.TextBox4.Text;
				this.Pesquisa4(departamento);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00006764 File Offset: 0x00004964
		private void TextBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.OkOnly, null);
				e.Handled = true;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000067AC File Offset: 0x000049AC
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

		// Token: 0x060000AA RID: 170 RVA: 0x00006808 File Offset: 0x00004A08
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

		// Token: 0x060000AB RID: 171 RVA: 0x00006864 File Offset: 0x00004A64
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

		// Token: 0x060000AC RID: 172 RVA: 0x000068C0 File Offset: 0x00004AC0
		private void TextBox1_KeyUp(object sender, KeyEventArgs e)
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				string telefone = this.TextBox1.Text;
				this.Pesquisa(telefone);
				this.DataGridView1.Refresh();
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006900 File Offset: 0x00004B00
		private void TextBox2_KeyUp(object sender, KeyEventArgs e)
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				string nome_utilizador = this.TextBox2.Text;
				this.Pesquisa2(nome_utilizador);
				this.DataGridView1.Refresh();
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00006940 File Offset: 0x00004B40
		private void TextBox3_KeyUp(object sender, KeyEventArgs e)
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				string login = this.TextBox3.Text;
				this.Pesquisa3(login);
				this.DataGridView1.Refresh();
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00006980 File Offset: 0x00004B80
		private void TextBox4_KeyUp(object sender, KeyEventArgs e)
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				string departamento = this.TextBox4.Text;
				this.Pesquisa4(departamento);
				this.DataGridView1.Refresh();
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000069C0 File Offset: 0x00004BC0
		public void Actualizar()
		{
			this.TextBox1.Focus();
			this.Block2();
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, login, departamento from utilizadores order by telefone asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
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

		// Token: 0x060000B1 RID: 177 RVA: 0x00006B54 File Offset: 0x00004D54
		public void Pesquisa(string telefone)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, login, departamento from utilizadores where telefone LIKE '%" + telefone + "%' order by telefone asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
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

		// Token: 0x060000B2 RID: 178 RVA: 0x00006CE0 File Offset: 0x00004EE0
		public void Pesquisa2(string nome_utilizador)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, login, departamento from utilizadores where utilizador LIKE '%" + nome_utilizador + "%' order by utilizador asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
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

		// Token: 0x060000B3 RID: 179 RVA: 0x00006E6C File Offset: 0x0000506C
		public void Pesquisa3(string login)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, login, departamento from utilizadores where login LIKE '" + login + "%' order by login asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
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

		// Token: 0x060000B4 RID: 180 RVA: 0x00006FF8 File Offset: 0x000051F8
		public void Pesquisa4(string departamento)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select telefone, utilizador, login, departamento from utilizadores where departamento LIKE '" + departamento + "%' order by departamento asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 70;
			this.DataGridView1.Columns[1].Width = 110;
			this.DataGridView1.Columns[2].Width = 65;
			this.DataGridView1.Columns[3].Width = 130;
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

		// Token: 0x060000B5 RID: 181 RVA: 0x00007184 File Offset: 0x00005384
		private void TextBox1_LostFocus(object sender, EventArgs e)
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.TextBox1.Text = "Telefone";
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000071B8 File Offset: 0x000053B8
		private void TextBox2_LostFocus(object sender, EventArgs e)
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.TextBox2.Text = "Utilizador";
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000071EC File Offset: 0x000053EC
		private void TextBox3_LostFocus(object sender, EventArgs e)
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.TextBox3.Text = "Login";
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00007220 File Offset: 0x00005420
		private void TextBox4_LostFocus(object sender, EventArgs e)
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.TextBox4.Text = "Departamento";
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00007254 File Offset: 0x00005454
		private void DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			DataGridView gridView = (DataGridView)sender;
			gridView.ClearSelection();
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00007270 File Offset: 0x00005470
		private void Inserir_Click(object sender, EventArgs e)
		{
			this.TextBox1.Focus();
			this.TextBox4.MaxLength = 15;
			bool flag = this.inserir_block;
			if (flag)
			{
				bool flag2 = Operators.CompareString(this.TextBox1.Text, "", false) == 0 | Operators.CompareString(this.TextBox2.Text, "", false) == 0 | Operators.CompareString(this.TextBox3.Text, "", false) == 0 | Operators.CompareString(this.TextBox4.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Todos os campos têm que ser preenchidos!!!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag3 = MessageBox.Show("Deseja inserir dados na Base de Dados?", "Inserir", MessageBoxButtons.YesNo) == DialogResult.Yes;
					if (flag3)
					{
						this.TextBox2.Text = Strings.StrConv(this.TextBox2.Text, VbStrConv.ProperCase, 0);
						string inicial = this.TextBox3.Text.Substring(0, 2);
						string rest = this.TextBox3.Text.Substring(2, checked(this.TextBox3.TextLength - 2));
						this.TextBox3.Text = inicial.ToUpper() + rest.ToLower();
						this.TextBox4.CharacterCasing = CharacterCasing.Upper;
						DataSet ds = new DataSet();
						string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
						MySqlConnection cnn = new MySqlConnection(connectionString);
						cnn.Open();
						string sql = "select telefone,utilizador, login, departamento from utilizadores where telefone LIKE '%" + this.TextBox1.Text + "%' order by telefone asc";
						MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
						dscmd.Fill(ds, "utilizadores");
						bool flag4 = ds.Tables[0].Rows.Count >= 1;
						if (flag4)
						{
							Interaction.MsgBox("Já existe este nº na BD...", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							sql = string.Concat(new string[]
							{
								"insert into utilizadores (telefone, utilizador, login, departamento) values ('",
								this.TextBox1.Text,
								"','",
								this.TextBox2.Text,
								"','",
								this.TextBox3.Text,
								"','",
								this.TextBox4.Text,
								"')"
							});
							MySqlDataAdapter dscmd2 = new MySqlDataAdapter(sql, cnn);
							dscmd2.Fill(ds, "utilizadores");
							cnn.Close();
							Interaction.MsgBox("Inserido com sucesso!!!", MsgBoxStyle.OkOnly, null);
							this.Actualizar();
							this.inserir_block = false;
							this.Limpar_Click();
						}
					}
					else
					{
						this.inserir_block = false;
						this.Limpar_Click();
						this.Actualizar();
						this.Inserir_bloq();
					}
				}
			}
			this.Inserir_bloq();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00007524 File Offset: 0x00005724
		public void Inserir_bloq()
		{
			bool flag = !this.inserir_block;
			if (flag)
			{
				this.inserir_block = true;
				this.DataGridView1.Enabled = false;
				this.Modificar.Enabled = false;
				this.Eliminar.Enabled = false;
				this.Limpar.Enabled = true;
			}
			else
			{
				this.DataGridView1.Enabled = true;
				this.Modificar.Enabled = true;
				this.Eliminar.Enabled = true;
				this.Limpar.Enabled = false;
				this.inserir_block = false;
				this.TextBox2.Text = "Utilizador";
				this.TextBox3.Text = "Login";
				this.TextBox4.Text = "Departamento";
				this.TextBox1.Focus();
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000075FC File Offset: 0x000057FC
		private void Escape_keydown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00007624 File Offset: 0x00005824
		private void Enter_keydown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode == Keys.Return)
			{
				this.Inserir.PerformClick();
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00007654 File Offset: 0x00005854
		private void Modificar_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("Deseja gravar as modificações?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes;
			if (flag)
			{
				this.resultado = this.DataGridView1.CurrentRow.Cells[2].Value.ToString();
				string cell = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
				string cell2 = this.DataGridView1.CurrentRow.Cells[1].Value.ToString();
				string cell3 = this.DataGridView1.CurrentRow.Cells[2].Value.ToString();
				string cell4 = this.DataGridView1.CurrentRow.Cells[3].Value.ToString();
				bool flag2 = Operators.CompareString(cell4, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("O campo DEPARTAMENTO tem ser preenchido como no OCS!", MsgBoxStyle.OkOnly, null);
					this.Actualizar();
				}
				else
				{
					DataSet ds = new DataSet();
					string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
					MySqlConnection cnn = new MySqlConnection(connectionString);
					cnn.Open();
					string sql = string.Concat(new string[]
					{
						"update utilizadores set telefone='",
						cell,
						"',utilizador='",
						cell2,
						"',login='",
						cell3,
						"',departamento='",
						cell4,
						"' where login ='",
						this.resultado,
						"'"
					});
					MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
					dscmd.Fill(ds, "utilizadores");
					cnn.Close();
					this.Actualizar();
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00007800 File Offset: 0x00005A00
		private void Eliminar_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("Deseja mesmo apagar a linha seleccionada???", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes;
			if (flag)
			{
				this.resultado = this.DataGridView1.SelectedRows[0].Cells[2].Value.ToString();
				DataSet ds = new DataSet();
				string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=ocsweb";
				MySqlConnection cnn = new MySqlConnection(connectionString);
				cnn.Open();
				string sql = "delete from utilizadores where login ='" + this.resultado + "' ";
				MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
				dscmd.Fill(ds, "utilizadores");
				cnn.Close();
				this.Actualizar();
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000078AD File Offset: 0x00005AAD
		private void Limpar_Click()
		{
			this.TextBox1.Clear();
			this.TextBox2.Clear();
			this.TextBox3.Clear();
			this.TextBox4.Clear();
			this.TextBox1.Focus();
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000078EC File Offset: 0x00005AEC
		private void Block2()
		{
			this.Eliminar.Enabled = false;
			this.Modificar.Enabled = false;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00007909 File Offset: 0x00005B09
		private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			this.Eliminar.Enabled = true;
			this.Modificar.Enabled = true;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00007926 File Offset: 0x00005B26
		private void Fechar()
		{
			MyProject.Forms.Menu_app.Enabled = true;
		}

		// Token: 0x04000029 RID: 41
		public string strUser;

		// Token: 0x0400002A RID: 42
		public string ip;

		// Token: 0x0400002B RID: 43
		public string resultado;

		// Token: 0x0400002C RID: 44
		public bool inserir_block;

		// Token: 0x0400002D RID: 45
		public string block;

		// Token: 0x0400002E RID: 46
		private object atu_login;
	}
}
