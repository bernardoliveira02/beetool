using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x02000020 RID: 32
	[DesignerGenerated]
	public partial class Papel : Form
	{
		// Token: 0x060008C8 RID: 2248 RVA: 0x0005D93C File Offset: 0x0005BB3C
		public Papel()
		{
			base.Load += this.Papel_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.tipo_utilizador = MyProject.Forms.Login.tipo_utilizador;
			this.sqlstr = "select tipo_papel, quantidade from papel";
			this.sqlstr2 = "select tipo_papel, quantidade, operacao, atu, data_hora from papel_logs";
			this.InitializeComponent();
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x0005EC4A File Offset: 0x0005CE4A
		// (set) Token: 0x060008CC RID: 2252 RVA: 0x0005EC54 File Offset: 0x0005CE54
		internal virtual DataGridView DataGridView2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x0005EC5D File Offset: 0x0005CE5D
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x0005EC68 File Offset: 0x0005CE68
		internal virtual Button FecharHist
		{
			[CompilerGenerated]
			get
			{
				return this._FecharHist;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.FecharHist_Click);
				Button fecharHist = this._FecharHist;
				if (fecharHist != null)
				{
					fecharHist.Click -= value2;
				}
				this._FecharHist = value;
				fecharHist = this._FecharHist;
				if (fecharHist != null)
				{
					fecharHist.Click += value2;
				}
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0005ECAB File Offset: 0x0005CEAB
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0005ECB5 File Offset: 0x0005CEB5
		internal virtual PictureBox PictureBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0005ECBE File Offset: 0x0005CEBE
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x0005ECC8 File Offset: 0x0005CEC8
		internal virtual DataGridView DataGridView1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0005ECD1 File Offset: 0x0005CED1
		// (set) Token: 0x060008D4 RID: 2260 RVA: 0x0005ECDB File Offset: 0x0005CEDB
		internal virtual GroupBox GroupBoxStock { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0005ECE4 File Offset: 0x0005CEE4
		// (set) Token: 0x060008D6 RID: 2262 RVA: 0x0005ECEE File Offset: 0x0005CEEE
		protected virtual ComboBox ComboBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x0005ECF7 File Offset: 0x0005CEF7
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x0005ED04 File Offset: 0x0005CF04
		internal virtual Button InserirPapel
		{
			[CompilerGenerated]
			get
			{
				return this._InserirPapel;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirPapel_Click);
				Button inserirPapel = this._InserirPapel;
				if (inserirPapel != null)
				{
					inserirPapel.Click -= value2;
				}
				this._InserirPapel = value;
				inserirPapel = this._InserirPapel;
				if (inserirPapel != null)
				{
					inserirPapel.Click += value2;
				}
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0005ED47 File Offset: 0x0005CF47
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x0005ED54 File Offset: 0x0005CF54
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
				TextBox textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.KeyPress -= value2;
				}
				this._TextBox1 = value;
				textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.KeyPress += value2;
				}
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x0005ED97 File Offset: 0x0005CF97
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x0005EDA4 File Offset: 0x0005CFA4
		internal virtual Button HistEntradas
		{
			[CompilerGenerated]
			get
			{
				return this._HistEntradas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.HistEntradas_Click);
				Button histEntradas = this._HistEntradas;
				if (histEntradas != null)
				{
					histEntradas.Click -= value2;
				}
				this._HistEntradas = value;
				histEntradas = this._HistEntradas;
				if (histEntradas != null)
				{
					histEntradas.Click += value2;
				}
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x0005EDE7 File Offset: 0x0005CFE7
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x0005EDF1 File Offset: 0x0005CFF1
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x0005EDFA File Offset: 0x0005CFFA
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x0005EE04 File Offset: 0x0005D004
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0005EE0D File Offset: 0x0005D00D
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x0005EE17 File Offset: 0x0005D017
		internal virtual GroupBox GroupBoxEntrada { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0005EE20 File Offset: 0x0005D020
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x0005EE2A File Offset: 0x0005D02A
		internal virtual DateTimePicker DateTimePicker1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x0005EE33 File Offset: 0x0005D033
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x0005EE3D File Offset: 0x0005D03D
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x0005EE46 File Offset: 0x0005D046
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x0005EE50 File Offset: 0x0005D050
		internal virtual CheckBox CheckBox1
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CheckBox1_CheckedChanged);
				CheckBox checkBox = this._CheckBox1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= value2;
				}
				this._CheckBox1 = value;
				checkBox = this._CheckBox1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0005EE93 File Offset: 0x0005D093
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x0005EE9D File Offset: 0x0005D09D
		protected virtual ComboBox ComboBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x0005EEA6 File Offset: 0x0005D0A6
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x0005EEB0 File Offset: 0x0005D0B0
		internal virtual Button RetirarPapel
		{
			[CompilerGenerated]
			get
			{
				return this._RetirarPapel;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.RetirarPapel_Click);
				Button retirarPapel = this._RetirarPapel;
				if (retirarPapel != null)
				{
					retirarPapel.Click -= value2;
				}
				this._RetirarPapel = value;
				retirarPapel = this._RetirarPapel;
				if (retirarPapel != null)
				{
					retirarPapel.Click += value2;
				}
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0005EEF3 File Offset: 0x0005D0F3
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x0005EF00 File Offset: 0x0005D100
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
				KeyPressEventHandler value2 = new KeyPressEventHandler(this.TextBox2_KeyPress);
				TextBox textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.KeyPress -= value2;
				}
				this._TextBox2 = value;
				textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.KeyPress += value2;
				}
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x0005EF43 File Offset: 0x0005D143
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x0005EF4D File Offset: 0x0005D14D
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x0005EF56 File Offset: 0x0005D156
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x0005EF60 File Offset: 0x0005D160
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x0005EF69 File Offset: 0x0005D169
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x0005EF74 File Offset: 0x0005D174
		internal virtual Button HistSaidas
		{
			[CompilerGenerated]
			get
			{
				return this._HistSaidas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.HistSaidas_Click);
				Button histSaidas = this._HistSaidas;
				if (histSaidas != null)
				{
					histSaidas.Click -= value2;
				}
				this._HistSaidas = value;
				histSaidas = this._HistSaidas;
				if (histSaidas != null)
				{
					histSaidas.Click += value2;
				}
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x0005EFB7 File Offset: 0x0005D1B7
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x0005EFC1 File Offset: 0x0005D1C1
		internal virtual GroupBox GroupBoxSaida { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x060008F7 RID: 2295 RVA: 0x0005EFCC File Offset: 0x0005D1CC
		private void Papel_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.EntradaDePapelToolStripMenuItem.Enabled = false;
			MyProject.Forms.Menu_app.SaídaDePapelToolStripMenuItem.Enabled = false;
			base.Height = 275;
			ComboBox comboBox = this.ComboBox1;
			this.carrega_lista(ref comboBox, "select tipo_papel from papel", "tipo_papel");
			this.ComboBox1 = comboBox;
			comboBox = this.ComboBox2;
			this.carrega_lista(ref comboBox, "select tipo_papel from papel", "tipo_papel");
			this.ComboBox2 = comboBox;
			this.actualizar(this.sqlstr);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0005F064 File Offset: 0x0005D264
		public void carrega_lista(ref ComboBox obj_cb, string sql_select, string tabela)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select, tabela);
			checked
			{
				int num = ds.Tables[tabela].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					obj_cb.Items.Insert(i, ds.Tables[0].Rows[i][0].ToString());
				}
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0005F0D8 File Offset: 0x0005D2D8
		public void actualizar(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " order by idpapel;", "idpapel");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].HeaderText = "Tipo";
			this.DataGridView1.Columns[1].HeaderText = "Quantidade";
			this.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			this.DataGridView1.AutoResizeColumns();
			this.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.DataGridView1.AutoResizeRows();
			try
			{
				foreach (object obj in ((IEnumerable)this.DataGridView1.Rows))
				{
					DataGridViewRow row = (DataGridViewRow)obj;
					bool flag = Conversions.ToDouble(row.Cells[1].Value.ToString()) == 2.0 | Conversions.ToDouble(row.Cells[1].Value.ToString()) == 1.0;
					if (flag)
					{
						string tipo_papel = row.Cells[0].Value.ToString();
						MailMessage mensagem = new MailMessage();
						SmtpClient smtpClient = new SmtpClient("LN203GATE01");
						mensagem = new MailMessage();
						mensagem.From = new MailAddress("BEETOOL@beetool.pt");
						mensagem.To.Add("a_vieira@mousquetaires.com");
						mensagem.Subject = "Stock de Papel Baixo!!!";
						mensagem.IsBodyHtml = true;
						mensagem.Body = "<br/>Ex. Sr(a):Ana Vieira.<br/>Neste momento só temos disponiveis 2 caixas ou menos de <b>" + tipo_papel + "</b>.<br/>Encomende sff mais material do acima descrito!<br/><br/><br/>Esta mensagem foi enviada atraves de um sistema automático. Por favor não responda a esta mensagem.<br/>Cumprimentos,<br/>BEECLOUD - Departamento de Informatica - ALCANENA<br/>Tel : 249 880 307";
						smtpClient.UseDefaultCredentials = false;
						smtpClient.Send(mensagem);
					}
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
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0005F2D8 File Offset: 0x0005D4D8
		private void CheckBox1_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBox1.Checked;
			if (@checked)
			{
				this.DateTimePicker1.Enabled = true;
			}
			else
			{
				this.DateTimePicker1.Enabled = false;
				this.DateTimePicker1.Value = DateTime.Today;
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0005F328 File Offset: 0x0005D528
		private void TextBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.Critical, null);
				e.Handled = true;
			}
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0005F370 File Offset: 0x0005D570
		private void TextBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.Critical, null);
				e.Handled = true;
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0005F3B8 File Offset: 0x0005D5B8
		private void InserirPapel_Click(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.ComboBox1.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Seleccione o tipo de papel sff!!!", MsgBoxStyle.Exclamation, "Entrada de Papel");
			}
			else
			{
				bool flag2 = Operators.CompareString(this.TextBox1.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Insira a quantidade sff!!!", MsgBoxStyle.Exclamation, "Entrada de Papel");
					this.TextBox1.Clear();
					this.TextBox1.Select();
				}
				else
				{
					bool flag3 = Operators.CompareString(this.TextBox1.Text, "0", false) == 0 | Operators.CompareString(this.TextBox1.Text, "00", false) == 0;
					if (flag3)
					{
						Interaction.MsgBox("A quantidade a adicionar não é válida!!!", MsgBoxStyle.Exclamation, "Saida de Papel");
						this.TextBox1.Clear();
						this.TextBox1.Select();
					}
					else
					{
						bool flag4 = DateTime.Compare(this.DateTimePicker1.Value.Date, DateTime.Today) > 0;
						if (flag4)
						{
							Interaction.MsgBox("Não pode dar entrada de papel com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
							this.DateTimePicker1.Select();
						}
						else
						{
							string tipopapel = Conversions.ToString(this.ComboBox1.SelectedItem);
							DataSet ds = new DataSet();
							string sql = "select quantidade from papel where tipo_papel ='" + tipopapel + "'";
							ds = acesso_bd.obter_dados(sql, "papel");
							string Num = ds.Tables[0].Rows[0][0].ToString();
							string soma = Conversions.ToString(Conversion.Val(this.TextBox1.Text) + Conversions.ToDouble(Num));
							sql = string.Concat(new string[]
							{
								"update papel set quantidade='",
								soma,
								"' where tipo_papel ='",
								tipopapel,
								"'"
							});
							acesso_bd.inserir_logs(sql, "papel");
							Interaction.MsgBox("Inserido com sucesso!!!", MsgBoxStyle.OkOnly, null);
							this.actualizar(this.sqlstr);
							sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
							{
								"insert into papel_logs (tipo_papel,quantidade,operacao,atu,data_hora) values ('",
								tipopapel,
								"', '",
								this.TextBox1.Text,
								"','Entrada Papel', '"
							}), this.atu_login), "' , '"), this.DateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
							acesso_bd.inserir_logs(sql, "papel_logs");
							this.ComboBox1.SelectedIndex = -1;
							this.TextBox1.Text = "";
							this.actualizar(this.sqlstr);
						}
					}
				}
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0005F680 File Offset: 0x0005D880
		private void RetirarPapel_Click(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.ComboBox2.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Seleccione o tipo de papel sff!!!", MsgBoxStyle.Exclamation, "Saida de Papel");
			}
			else
			{
				bool flag2 = Operators.CompareString(this.TextBox2.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Preencha a quantidade a retirar sff!!!", MsgBoxStyle.Exclamation, "Saida de Papel");
					this.TextBox2.Clear();
					this.TextBox2.Select();
				}
				else
				{
					bool flag3 = Operators.CompareString(this.TextBox2.Text, "0", false) == 0 | Operators.CompareString(this.TextBox2.Text, "00", false) == 0;
					if (flag3)
					{
						Interaction.MsgBox("A quantidade a retirar não é válida!!!", MsgBoxStyle.Exclamation, "Saida de Papel");
						this.TextBox2.Clear();
						this.TextBox2.Select();
					}
					else
					{
						bool flag4 = DateTime.Compare(this.DateTimePicker1.Value.Date, DateTime.Today) > 0;
						if (flag4)
						{
							Interaction.MsgBox("Não pode dar saida de papel com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
							this.DateTimePicker1.Select();
						}
						else
						{
							string tipopapel = Conversions.ToString(this.ComboBox2.SelectedItem);
							DataSet ds = new DataSet();
							string sql = "select quantidade from papel where tipo_papel ='" + tipopapel + "'";
							ds = acesso_bd.obter_dados(sql, "papel");
							string Num = ds.Tables[0].Rows[0][0].ToString();
							string subtra = Conversions.ToString(Conversions.ToDouble(Num) - Conversion.Val(this.TextBox2.Text));
							bool flag5 = Conversions.ToDouble(subtra) < 0.0;
							if (flag5)
							{
								Interaction.MsgBox("Está a tentar retirar mais producto do que o existente!!!", MsgBoxStyle.Critical, null);
								this.TextBox2.Clear();
								this.TextBox2.Select();
							}
							else
							{
								sql = string.Concat(new string[]
								{
									"update papel set quantidade='",
									subtra,
									"' where tipo_papel ='",
									tipopapel,
									"'"
								});
								acesso_bd.update_dados(sql, "papel");
								sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
								{
									"insert into papel_logs (tipo_papel,quantidade,operacao,atu,data_hora) values ('",
									tipopapel,
									"', '",
									this.TextBox2.Text,
									"','Saida Papel', '"
								}), this.atu_login), "' ,'"), this.DateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
								acesso_bd.inserir_logs(sql, "papel_logs");
								this.ComboBox2.SelectedIndex = -1;
								this.TextBox2.Text = "";
								this.actualizar3(this.sqlstr2);
								this.actualizar(this.sqlstr);
							}
						}
					}
				}
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0005F980 File Offset: 0x0005DB80
		private void HistEntradas_Click(object sender, EventArgs e)
		{
			this.DataGridView1.Enabled = false;
			this.CheckBox1.Enabled = false;
			base.Height = 460;
			this.DataGridView2.Show();
			this.actualizar2(this.sqlstr2);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0005F9D0 File Offset: 0x0005DBD0
		public void actualizar2(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where operacao = 'Entrada Papel' order by data_hora desc limit 6;", "data_hora");
			this.DataGridView2.DataSource = ds.Tables[0];
			this.DataGridView2.Columns[0].HeaderText = "Tipo";
			this.DataGridView2.Columns[0].Width = 70;
			this.DataGridView2.Columns[1].HeaderText = "Quantidade";
			this.DataGridView2.Columns[1].Width = 65;
			this.DataGridView2.Columns[2].HeaderText = "Operação";
			this.DataGridView2.Columns[2].Width = 90;
			this.DataGridView2.Columns[3].HeaderText = "Atu";
			this.DataGridView2.Columns[3].Width = 70;
			this.DataGridView2.Columns[4].HeaderText = "Data";
			this.DataGridView2.Columns[4].Width = 95;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0005FB1C File Offset: 0x0005DD1C
		private void HistSaidas_Click(object sender, EventArgs e)
		{
			this.DataGridView1.Enabled = false;
			this.CheckBox1.Enabled = false;
			base.Height = 460;
			this.DataGridView2.Show();
			this.actualizar3(this.sqlstr2);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0005FB6C File Offset: 0x0005DD6C
		public void actualizar3(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where operacao = 'Saida Papel' order by data_hora desc limit 6;", "data_hora");
			this.DataGridView2.DataSource = ds.Tables[0];
			this.DataGridView2.Columns[0].HeaderText = "Tipo";
			this.DataGridView2.Columns[0].Width = 70;
			this.DataGridView2.Columns[1].HeaderText = "Quantidade";
			this.DataGridView2.Columns[1].Width = 65;
			this.DataGridView2.Columns[2].HeaderText = "Operação";
			this.DataGridView2.Columns[2].Width = 90;
			this.DataGridView2.Columns[3].HeaderText = "Atu";
			this.DataGridView2.Columns[3].Width = 70;
			this.DataGridView2.Columns[4].HeaderText = "Data";
			this.DataGridView2.Columns[4].Width = 95;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0005FCB8 File Offset: 0x0005DEB8
		private void FecharHist_Click(object sender, EventArgs e)
		{
			this.DataGridView1.Enabled = true;
			this.CheckBox1.Enabled = true;
			base.Height = 275;
			this.DataGridView2.Hide();
			this.actualizar(this.sqlstr);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0005FD08 File Offset: 0x0005DF08
		private void fechar()
		{
			bool flag = Operators.ConditionalCompareObjectEqual(this.tipo_utilizador, "Ass", false);
			if (flag)
			{
				MyProject.Forms.Menu_app.EntradaDePapelToolStripMenuItem.Enabled = true;
			}
			else
			{
				MyProject.Forms.Menu_app.EntradaDePapelToolStripMenuItem.Enabled = false;
			}
			MyProject.Forms.Menu_app.SaídaDePapelToolStripMenuItem.Enabled = true;
		}

		// Token: 0x04000446 RID: 1094
		private object atu_login;

		// Token: 0x04000447 RID: 1095
		public object tipo_utilizador;

		// Token: 0x04000448 RID: 1096
		private string sqlstr;

		// Token: 0x04000449 RID: 1097
		private string sqlstr2;
	}
}
