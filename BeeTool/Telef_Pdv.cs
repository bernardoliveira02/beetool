using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x02000026 RID: 38
	[DesignerGenerated]
	public partial class Telef_Pdv : Form
	{
		// Token: 0x060009D4 RID: 2516 RVA: 0x0006584C File Offset: 0x00063A4C
		public Telef_Pdv()
		{
			base.Load += this.Telef_Pdv_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.InitializeComponent();
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x00066380 File Offset: 0x00064580
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x0006638C File Offset: 0x0006458C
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

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0006642C File Offset: 0x0006462C
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x00066438 File Offset: 0x00064638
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

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x000664D8 File Offset: 0x000646D8
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x000664E4 File Offset: 0x000646E4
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

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00066584 File Offset: 0x00064784
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x00066590 File Offset: 0x00064790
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

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00066630 File Offset: 0x00064830
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x0006663A File Offset: 0x0006483A
		internal virtual DataGridView DataGridView1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00066643 File Offset: 0x00064843
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x00066650 File Offset: 0x00064850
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
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.TextBox5_KeyPress);
				KeyEventHandler value4 = new KeyEventHandler(this.TextBox5_KeyUp);
				EventHandler value5 = new EventHandler(this.TextBox5_LostFocus);
				TextBox textBox = this._TextBox5;
				if (textBox != null)
				{
					textBox.GotFocus -= value2;
					textBox.KeyPress -= value3;
					textBox.KeyUp -= value4;
					textBox.LostFocus -= value5;
				}
				this._TextBox5 = value;
				textBox = this._TextBox5;
				if (textBox != null)
				{
					textBox.GotFocus += value2;
					textBox.KeyPress += value3;
					textBox.KeyUp += value4;
					textBox.LostFocus += value5;
				}
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x000666F0 File Offset: 0x000648F0
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x000666FA File Offset: 0x000648FA
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x00066703 File Offset: 0x00064903
		// (set) Token: 0x060009E6 RID: 2534 RVA: 0x00066710 File Offset: 0x00064910
		internal virtual TextBox ssdminumero
		{
			[CompilerGenerated]
			get
			{
				return this._ssdminumero;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ssdminumero_click);
				TextBox ssdminumero = this._ssdminumero;
				if (ssdminumero != null)
				{
					ssdminumero.Click -= value2;
				}
				this._ssdminumero = value;
				ssdminumero = this._ssdminumero;
				if (ssdminumero != null)
				{
					ssdminumero.Click += value2;
				}
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00066753 File Offset: 0x00064953
		// (set) Token: 0x060009E8 RID: 2536 RVA: 0x00066760 File Offset: 0x00064960
		internal virtual TextBox ptnumero
		{
			[CompilerGenerated]
			get
			{
				return this._ptnumero;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ptnumero_click);
				TextBox ptnumero = this._ptnumero;
				if (ptnumero != null)
				{
					ptnumero.Click -= value2;
				}
				this._ptnumero = value;
				ptnumero = this._ptnumero;
				if (ptnumero != null)
				{
					ptnumero.Click += value2;
				}
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x000667A3 File Offset: 0x000649A3
		// (set) Token: 0x060009EA RID: 2538 RVA: 0x000667AD File Offset: 0x000649AD
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x000667B6 File Offset: 0x000649B6
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x000667C0 File Offset: 0x000649C0
		internal virtual TextBox TextBox6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x000667C9 File Offset: 0x000649C9
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x000667D4 File Offset: 0x000649D4
		internal virtual TextBox ptnumero2
		{
			[CompilerGenerated]
			get
			{
				return this._ptnumero2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ptnumero2_click);
				TextBox ptnumero = this._ptnumero2;
				if (ptnumero != null)
				{
					ptnumero.Click -= value2;
				}
				this._ptnumero2 = value;
				ptnumero = this._ptnumero2;
				if (ptnumero != null)
				{
					ptnumero.Click += value2;
				}
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00066818 File Offset: 0x00064A18
		private void Telef_Pdv_Load(object sender, EventArgs e)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT numero,insig,nome,telefone,fax FROM pdvs where encerrado='0' order by numero asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 65;
			this.DataGridView1.Columns[0].HeaderText = "PDV";
			this.DataGridView1.Columns[1].Width = 70;
			this.DataGridView1.Columns[1].HeaderText = "insig.";
			this.DataGridView1.Columns[2].Width = 185;
			this.DataGridView1.Columns[2].HeaderText = "nome";
			this.DataGridView1.Columns[3].Width = 70;
			this.DataGridView1.Columns[3].HeaderText = "telefone";
			this.DataGridView1.Columns[4].Width = 70;
			this.DataGridView1.Columns[4].HeaderText = "fax";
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

		// Token: 0x060009F0 RID: 2544 RVA: 0x00066A40 File Offset: 0x00064C40
		private void TextBox1_GotFocus(object sender, EventArgs e)
		{
			this.TextBox1.Text = "";
			string num_pdv = this.TextBox1.Text;
			this.pesquisa(num_pdv);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00066A74 File Offset: 0x00064C74
		private void TextBox2_GotFocus(object sender, EventArgs e)
		{
			this.TextBox2.Text = "";
			string insignia = this.TextBox2.Text;
			this.pesquisa2(insignia);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00066AA8 File Offset: 0x00064CA8
		private void TextBox3_GotFocus(object sender, EventArgs e)
		{
			this.TextBox3.Text = "";
			string nome_pdv = this.TextBox3.Text;
			this.pesquisa3(nome_pdv);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00066ADC File Offset: 0x00064CDC
		private void TextBox4_GotFocus(object sender, EventArgs e)
		{
			this.TextBox4.Text = "";
			string telefone = this.TextBox4.Text;
			this.pesquisa4(telefone);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00066B10 File Offset: 0x00064D10
		private void TextBox5_GotFocus(object sender, EventArgs e)
		{
			this.TextBox5.Text = "";
			string fax = this.TextBox5.Text;
			this.pesquisa5(fax);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00066B44 File Offset: 0x00064D44
		private void TextBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.OkOnly, null);
				e.Handled = true;
			}
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00066B8C File Offset: 0x00064D8C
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

		// Token: 0x060009F7 RID: 2551 RVA: 0x00066BE8 File Offset: 0x00064DE8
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

		// Token: 0x060009F8 RID: 2552 RVA: 0x00066C44 File Offset: 0x00064E44
		private void TextBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.OkOnly, null);
				e.Handled = true;
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00066C8C File Offset: 0x00064E8C
		private void TextBox5_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.OkOnly, null);
				e.Handled = true;
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00066CD4 File Offset: 0x00064ED4
		private void TextBox1_KeyUp(object sender, KeyEventArgs e)
		{
			string num_pdv = this.TextBox1.Text;
			this.pesquisa(num_pdv);
			this.DataGridView1.Refresh();
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00066D04 File Offset: 0x00064F04
		private void TextBox2_KeyUp(object sender, KeyEventArgs e)
		{
			string insignia = this.TextBox2.Text;
			this.pesquisa2(insignia);
			this.DataGridView1.Refresh();
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00066D34 File Offset: 0x00064F34
		private void TextBox3_KeyUp(object sender, KeyEventArgs e)
		{
			string nome_pdv = this.TextBox3.Text;
			this.pesquisa3(nome_pdv);
			this.DataGridView1.Refresh();
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00066D64 File Offset: 0x00064F64
		private void TextBox4_KeyUp(object sender, KeyEventArgs e)
		{
			string telefone = this.TextBox4.Text;
			this.pesquisa4(telefone);
			this.DataGridView1.Refresh();
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00066D94 File Offset: 0x00064F94
		private void TextBox5_KeyUp(object sender, KeyEventArgs e)
		{
			string fax = this.TextBox5.Text;
			this.pesquisa5(fax);
			this.DataGridView1.Refresh();
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00066DC4 File Offset: 0x00064FC4
		public void pesquisa(string num_pdv)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT numero,insig,nome,telefone,fax FROM pdvs where encerrado='0' and numero like '%" + num_pdv + "%' order by numero asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "pdvs");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 65;
			this.DataGridView1.Columns[0].HeaderText = "PDV";
			this.DataGridView1.Columns[1].Width = 70;
			this.DataGridView1.Columns[1].HeaderText = "insig.";
			this.DataGridView1.Columns[2].Width = 185;
			this.DataGridView1.Columns[2].HeaderText = "nome";
			this.DataGridView1.Columns[3].Width = 70;
			this.DataGridView1.Columns[3].HeaderText = "telefone";
			this.DataGridView1.Columns[4].Width = 70;
			this.DataGridView1.Columns[4].HeaderText = "fax";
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

		// Token: 0x06000A00 RID: 2560 RVA: 0x00066FF4 File Offset: 0x000651F4
		public void pesquisa2(string insignia)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT numero,insig,nome,telefone,fax FROM pdvs where encerrado='0' and insig like '%" + insignia + "%' order by insig asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "pdvs");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 65;
			this.DataGridView1.Columns[0].HeaderText = "PDV";
			this.DataGridView1.Columns[1].Width = 70;
			this.DataGridView1.Columns[1].HeaderText = "insig.";
			this.DataGridView1.Columns[2].Width = 185;
			this.DataGridView1.Columns[2].HeaderText = "nome";
			this.DataGridView1.Columns[3].Width = 70;
			this.DataGridView1.Columns[3].HeaderText = "telefone";
			this.DataGridView1.Columns[4].Width = 70;
			this.DataGridView1.Columns[4].HeaderText = "fax";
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

		// Token: 0x06000A01 RID: 2561 RVA: 0x00067224 File Offset: 0x00065424
		public void pesquisa3(string nome_pdv)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT numero,insig,nome,telefone,fax FROM pdvs where encerrado='0' and nome like '%" + nome_pdv + "%' order by nome asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "pdvs");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 65;
			this.DataGridView1.Columns[0].HeaderText = "PDV";
			this.DataGridView1.Columns[1].Width = 70;
			this.DataGridView1.Columns[1].HeaderText = "insig.";
			this.DataGridView1.Columns[2].Width = 185;
			this.DataGridView1.Columns[2].HeaderText = "nome";
			this.DataGridView1.Columns[3].Width = 70;
			this.DataGridView1.Columns[3].HeaderText = "telefone";
			this.DataGridView1.Columns[4].Width = 70;
			this.DataGridView1.Columns[4].HeaderText = "fax";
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

		// Token: 0x06000A02 RID: 2562 RVA: 0x00067454 File Offset: 0x00065654
		public void pesquisa4(string telefone)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT numero,insig,nome,telefone,fax FROM pdvs where encerrado='0' and telefone like '%" + telefone + "%' order by telefone asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "pdvs");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 65;
			this.DataGridView1.Columns[0].HeaderText = "PDV";
			this.DataGridView1.Columns[1].Width = 70;
			this.DataGridView1.Columns[1].HeaderText = "insig.";
			this.DataGridView1.Columns[2].Width = 185;
			this.DataGridView1.Columns[2].HeaderText = "nome";
			this.DataGridView1.Columns[3].Width = 70;
			this.DataGridView1.Columns[3].HeaderText = "telefone";
			this.DataGridView1.Columns[4].Width = 70;
			this.DataGridView1.Columns[4].HeaderText = "fax";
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

		// Token: 0x06000A03 RID: 2563 RVA: 0x00067684 File Offset: 0x00065884
		public void pesquisa5(string fax)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT numero,insig,nome,telefone,fax FROM pdvs where encerrado='0' and fax like '%" + fax + "%' order by fax asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "pdvs");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Width = 65;
			this.DataGridView1.Columns[0].HeaderText = "PDV";
			this.DataGridView1.Columns[1].Width = 70;
			this.DataGridView1.Columns[1].HeaderText = "insig.";
			this.DataGridView1.Columns[2].Width = 185;
			this.DataGridView1.Columns[2].HeaderText = "nome";
			this.DataGridView1.Columns[3].Width = 70;
			this.DataGridView1.Columns[3].HeaderText = "telefone";
			this.DataGridView1.Columns[4].Width = 70;
			this.DataGridView1.Columns[4].HeaderText = "fax";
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

		// Token: 0x06000A04 RID: 2564 RVA: 0x000678B4 File Offset: 0x00065AB4
		private void TextBox1_LostFocus(object sender, EventArgs e)
		{
			this.TextBox1.Text = "Nº PDV";
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000678C8 File Offset: 0x00065AC8
		private void TextBox2_LostFocus(object sender, EventArgs e)
		{
			this.TextBox2.Text = "Insignia";
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000678DC File Offset: 0x00065ADC
		private void TextBox3_LostFocus(object sender, EventArgs e)
		{
			this.TextBox3.Text = "Nome PDV";
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x000678F0 File Offset: 0x00065AF0
		private void TextBox4_LostFocus(object sender, EventArgs e)
		{
			this.TextBox4.Text = "Telefone";
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00067904 File Offset: 0x00065B04
		private void TextBox5_LostFocus(object sender, EventArgs e)
		{
			this.TextBox5.Text = "Fax";
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00067918 File Offset: 0x00065B18
		private void fechar()
		{
			MyProject.Forms.Util.Enabled = true;
			MyProject.Forms.Util.ComboBox1.Select();
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x00067941 File Offset: 0x00065B41
		private void ssdminumero_click(object sender, EventArgs e)
		{
			this.ssdminumero.SelectAll();
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00067950 File Offset: 0x00065B50
		private void ptnumero_click(object sender, EventArgs e)
		{
			this.ptnumero.SelectAll();
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0006795F File Offset: 0x00065B5F
		private void ptnumero2_click(object sender, EventArgs e)
		{
			this.ptnumero2.SelectAll();
		}
	}
}
