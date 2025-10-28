using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Root.Reports;

namespace BeeTool
{
	// Token: 0x02000016 RID: 22
	[DesignerGenerated]
	public partial class Hist_Entrada_Software : Form
	{
		// Token: 0x060005F8 RID: 1528 RVA: 0x00045598 File Offset: 0x00043798
		public Hist_Entrada_Software()
		{
			base.Load += this.Hist_Entrada_software_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.sqlstr_software = "select idsoftware, tipo_software, sn_software, utilizador_software, departamento_software, empresa_software from registo_software";
			this.tipo_utilizador = MyProject.Forms.Login.tipo_utilizador;
			this.ano = Conversions.ToString(DateTime.Today.Year);
			this.mes = DateTime.Today.Month.ToString("D2");
			this.dia = DateTime.Today.Day.ToString("D2");
			this.dia_mes = Operators.AddObject(Operators.AddObject(this.dia, "-"), this.mes);
			this.ano_mes = Operators.AddObject(this.ano + "-", this.mes);
			this.caminhoanexo = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("\\\\s312base06\\groups_beecloud\\ad_stime\\FolhaInstalaçãoMaterialLicenças\\Inst_", Operators.AddObject(Operators.AddObject(this.ano + "\\", this.dia_mes), "_")), ""));
			this.InitializeComponent();
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x000461CD File Offset: 0x000443CD
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x000461D8 File Offset: 0x000443D8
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
				DataGridViewCellEventHandler value2 = new DataGridViewCellEventHandler(this.DataGridView1_CellContentClick);
				DataGridView dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.CellDoubleClick -= value2;
				}
				this._DataGridView1 = value;
				dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.CellDoubleClick += value2;
				}
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0004621B File Offset: 0x0004441B
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00046225 File Offset: 0x00044425
		internal virtual Label Lb_departamento_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0004622E File Offset: 0x0004442E
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x00046238 File Offset: 0x00044438
		internal virtual Label Lb_utilizador_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00046241 File Offset: 0x00044441
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0004624C File Offset: 0x0004444C
		internal virtual TextBox Tb_utilizador
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_utilizador;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Tb_utilizador_TextChanged);
				TextBox tb_utilizador = this._Tb_utilizador;
				if (tb_utilizador != null)
				{
					tb_utilizador.TextChanged -= value2;
				}
				this._Tb_utilizador = value;
				tb_utilizador = this._Tb_utilizador;
				if (tb_utilizador != null)
				{
					tb_utilizador.TextChanged += value2;
				}
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x0004628F File Offset: 0x0004448F
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0004629C File Offset: 0x0004449C
		internal virtual ComboBox Cb_departamento
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_departamento;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_departamento_SelectedIndexChanged);
				ComboBox cb_departamento = this._Cb_departamento;
				if (cb_departamento != null)
				{
					cb_departamento.SelectedIndexChanged -= value2;
				}
				this._Cb_departamento = value;
				cb_departamento = this._Cb_departamento;
				if (cb_departamento != null)
				{
					cb_departamento.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x000462DF File Offset: 0x000444DF
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x000462E9 File Offset: 0x000444E9
		internal virtual Label Lb_sn_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x000462F2 File Offset: 0x000444F2
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x000462FC File Offset: 0x000444FC
		internal virtual TextBox Tb_sn_software
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_sn_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Tb_sn_TextChanged);
				TextBox tb_sn_software = this._Tb_sn_software;
				if (tb_sn_software != null)
				{
					tb_sn_software.TextChanged -= value2;
				}
				this._Tb_sn_software = value;
				tb_sn_software = this._Tb_sn_software;
				if (tb_sn_software != null)
				{
					tb_sn_software.TextChanged += value2;
				}
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0004633F File Offset: 0x0004453F
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x00046349 File Offset: 0x00044549
		internal virtual Label Lb_empresa_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00046352 File Offset: 0x00044552
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x0004635C File Offset: 0x0004455C
		internal virtual ComboBox Cb_empresa
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_empresa;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_empresa_SelectedIndexChanged);
				ComboBox cb_empresa = this._Cb_empresa;
				if (cb_empresa != null)
				{
					cb_empresa.SelectedIndexChanged -= value2;
				}
				this._Cb_empresa = value;
				cb_empresa = this._Cb_empresa;
				if (cb_empresa != null)
				{
					cb_empresa.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0004639F File Offset: 0x0004459F
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x000463A9 File Offset: 0x000445A9
		internal virtual GroupBox Gb_Pesquisa { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x000463B2 File Offset: 0x000445B2
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x000463BC File Offset: 0x000445BC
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
				EventHandler value2 = new EventHandler(this.Limpar_Click);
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

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x000463FF File Offset: 0x000445FF
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0004640C File Offset: 0x0004460C
		internal virtual ComboBox Cb_tipo_software
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_tipo_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_tipo_software_SelectedIndexChanged);
				ComboBox cb_tipo_software = this._Cb_tipo_software;
				if (cb_tipo_software != null)
				{
					cb_tipo_software.SelectedIndexChanged -= value2;
				}
				this._Cb_tipo_software = value;
				cb_tipo_software = this._Cb_tipo_software;
				if (cb_tipo_software != null)
				{
					cb_tipo_software.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0004644F File Offset: 0x0004464F
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00046459 File Offset: 0x00044659
		internal virtual Label Lb_tipo_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06000615 RID: 1557 RVA: 0x00046464 File Offset: 0x00044664
		private void Hist_Entrada_software_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.HistóricoDeEntradasSoftwareToolStripMenuItem.Enabled = false;
			this.Actualiza_dgview_software(this.sqlstr_software);
			ComboBox comboBox = this.Cb_tipo_software;
			this.Carregar(ref comboBox, "select distinct tipo_software from software", "software");
			this.Cb_tipo_software = comboBox;
			comboBox = this.Cb_tipo_software;
			this.Carregar2(ref comboBox, "select distinct office from office", "office");
			this.Cb_tipo_software = comboBox;
			this.Cb_tipo_software.Items.Insert(0, "");
			comboBox = this.Cb_departamento;
			this.Carregar(ref comboBox, "select distinct departamento from grupos order by departamento asc", "departamento");
			this.Cb_departamento = comboBox;
			this.Cb_departamento.Items.Insert(0, "");
			comboBox = this.Cb_empresa;
			this.Carregar(ref comboBox, "select distinct empresa from grupos order by empresa asc", "empresa");
			this.Cb_empresa = comboBox;
			this.Cb_empresa.Items.Insert(0, "");
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00046564 File Offset: 0x00044764
		public void Carregar(ref ComboBox obj_cb, string sql_select, string tabela)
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

		// Token: 0x06000617 RID: 1559 RVA: 0x000465D8 File Offset: 0x000447D8
		public void Carregar2(ref ComboBox obj_cb, string sql_select, string tabela)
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

		// Token: 0x06000618 RID: 1560 RVA: 0x0004664C File Offset: 0x0004484C
		public void Actualiza_dgview_software(string sql_select)
		{
			string mes = DateTime.Today.Month.ToString("D2");
			string ano = Conversions.ToString(DateTime.Today.Year);
			string ano_mes = ano + "-" + mes;
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where tipo_software<>'' order by data_hora desc;", "data_hora");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Software";
			this.DataGridView1.Columns[2].HeaderText = "PC";
			this.DataGridView1.Columns[3].HeaderText = "Utilizador";
			this.DataGridView1.Columns[4].HeaderText = "Departamento";
			this.DataGridView1.Columns[5].HeaderText = "Empresa";
			this.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			this.DataGridView1.AutoResizeColumns();
			this.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.DataGridView1.AutoResizeRows();
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x000467A4 File Offset: 0x000449A4
		private void Pesquisar_Click(object sender, EventArgs e)
		{
			bool flag = !this.Gb_Pesquisa.Visible;
			if (flag)
			{
				base.Height = 414;
				this.Gb_Pesquisa.Visible = true;
			}
			else
			{
				this.Gb_Pesquisa.Visible = false;
				base.Height = 284;
				this.Limpar_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00046810 File Offset: 0x00044A10
		private void Limpar_Click(object sender, EventArgs e)
		{
			this.Cb_tipo_software.Items.Clear();
			ComboBox comboBox = this.Cb_tipo_software;
			this.Carregar(ref comboBox, "select distinct tipo_software from software", "software");
			this.Cb_tipo_software = comboBox;
			comboBox = this.Cb_tipo_software;
			this.Carregar2(ref comboBox, "select distinct office from office", "office");
			this.Cb_tipo_software = comboBox;
			this.Cb_tipo_software.Items.Insert(0, "");
			this.Tb_utilizador.Clear();
			this.Cb_departamento.Items.Clear();
			comboBox = this.Cb_departamento;
			this.Carregar(ref comboBox, "select distinct departamento from grupos order by departamento asc", "departamento");
			this.Cb_departamento = comboBox;
			this.Cb_departamento.Items.Insert(0, "");
			this.Cb_empresa.Items.Clear();
			comboBox = this.Cb_empresa;
			this.Carregar(ref comboBox, "select distinct empresa from grupos order by empresa asc", "empresa");
			this.Cb_empresa = comboBox;
			this.Cb_empresa.Items.Insert(0, "");
			this.Tb_sn_software.Clear();
			this.Tb_utilizador.Clear();
			this.Pesquisa_software();
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0004694C File Offset: 0x00044B4C
		public void Pesquisa_software()
		{
			DataSet ds = new DataSet();
			string sql_select = "select idsoftware, tipo_software, sn_software, utilizador_software, departamento_software, empresa_software from registo_software order by data_hora desc";
			ds = acesso_bd.obter_dados(sql_select, "registo_software");
			DataView dsView = new DataView();
			BindingSource bs = new BindingSource();
			dsView = ds.Tables[0].DefaultView;
			bs.DataSource = dsView;
			bs.Filter = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(" tipo_software like '%", this.Cb_tipo_software.SelectedItem), "%' and sn_software LIKE '%"), this.Tb_sn_software.Text), "%' and utilizador_software LIKE '%"), this.Tb_utilizador.Text), "%'and departamento_software like '%"), this.Cb_departamento.SelectedItem), "%' and empresa_software like '%"), this.Cb_empresa.SelectedItem), "%'"));
			this.DataGridView1.DataSource = bs;
			this.DataGridView1.Columns["idsoftware"].Visible = false;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00046A54 File Offset: 0x00044C54
		private void Cb_tipo_software_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Pesquisa_software();
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00046A54 File Offset: 0x00044C54
		private void Tb_sn_TextChanged(object sender, EventArgs e)
		{
			this.Pesquisa_software();
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00046A54 File Offset: 0x00044C54
		private void Cb_departamento_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Pesquisa_software();
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00046A54 File Offset: 0x00044C54
		private void Cb_empresa_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Pesquisa_software();
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00046A54 File Offset: 0x00044C54
		private void Tb_utilizador_TextChanged(object sender, EventArgs e)
		{
			this.Pesquisa_software();
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00046A60 File Offset: 0x00044C60
		private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			bool flag = Operators.ConditionalCompareObjectEqual(this.tipo_utilizador, "Ass", false);
			if (flag)
			{
				bool flag2 = MessageBox.Show("Deseja enviar lotus aos Atus com o material a instalar?", "Instalar", MessageBoxButtons.YesNo) == DialogResult.Yes;
				if (flag2)
				{
					this.idsoftware = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
					DataSet ds = new DataSet();
					string sql_select = "select idsoftware, instalado from instalar_material where idsoftware='" + this.idsoftware + "'";
					ds = acesso_bd.obter_dados(sql_select, "registo_software");
					bool flag3 = ds.Tables[0].Rows.Count >= 1;
					if (flag3)
					{
						Interaction.MsgBox("Já está na lista para instalação dos ATU's...", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						string sql = "insert into instalar_material (idsoftware,instalado) values ('" + this.idsoftware + "', '0')";
						acesso_bd.inserir_logs(sql, "instalar_material");
						this.Pdf_software();
						this.Mail();
					}
				}
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00046B58 File Offset: 0x00044D58
		private void Mail()
		{
			bool flag = DateTime.Now.Hour < 12;
			if (flag)
			{
				this.altura_dia = "Bom Dia !";
			}
			else
			{
				bool flag2 = DateTime.Now.Hour >= 12 & DateTime.Now.Hour < 20;
				if (flag2)
				{
					this.altura_dia = "Boa Tarde !";
				}
				else
				{
					bool flag3 = DateTime.Now.Hour >= 20;
					if (flag3)
					{
						this.altura_dia = "Boa Noite !";
					}
				}
			}
			MailMessage mensagem = new MailMessage();
			SmtpClient smtpClient = new SmtpClient("LN203GATE01");
			Attachment anexo = new Attachment((this.newFileName ?? "") ?? "");
			mensagem = new MailMessage();
			mensagem.From = new MailAddress("\"Ana _ VIEIRA\"a_vieira@mousquetaires.com");
			mensagem.To.Add("aabreu@mousquetaires.com");
			mensagem.To.Add("amarques@mousquetaires.com");
			mensagem.To.Add("a-vieira@mousquetaires.com");
			mensagem.To.Add("jgoncalves@mousquetaires.com");
			mensagem.To.Add("pcarreira@mousquetaires.com");
			mensagem.To.Add("tgomes@mousquetaires.com");
			mensagem.Subject = (("Instalação Software - " + this.assunto) ?? "");
			mensagem.IsBodyHtml = true;
			mensagem.Attachments.Add(anexo);
			mensagem.Body = "<br/>" + this.altura_dia + "<br/><br/>Está o Software em anexo disponivel para instalação.<br/><br/><br/>Atentamente,<br/>Ana Vieira<br/>______________________<br/>Grupo 'Os Mosqueteiros'<br/>BEE CLOUD-Stime, Unipessoal Lda<br/>Lugar do Marrujo – Bugalhos<br/>2384-004 Alcanena<br/>Tel.: (351) 249 880 308<br/>Fax: (351) 249 880 396<br/>a_vieira@mousquetaires.com";
			smtpClient.UseDefaultCredentials = false;
			smtpClient.Send(mensagem);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00046CFC File Offset: 0x00044EFC
		private void Pdf_software()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_software.* from instalar_material inner join registo_software on instalar_material.idsoftware = registo_software.idsoftware where instalar_material.idsoftware='" + this.idsoftware + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_software");
			string observ = ds.Tables["registo_software"].Rows[0]["observacoes"].ToString();
			string data = DateAndTime.Today.Date.ToString("yyyy-MM-dd");
			Report relatorioPDF = new Report(new PdfFormatter());
			FontDef fd = new FontDef(relatorioPDF, FontDef.StandardFont.TimesRoman);
			FontProp fp = new FontPropMM(fd, 3.0);
			FontProp fp2 = new FontPropMM(fd, 2.8);
			FontProp fb = new FontPropMM(fd, 2.3, Color.Green);
			FontProp fpTitulo = new FontPropMM(fd, 4.5, Color.Green);
			FontProp fpsubTitulo = new FontPropMM(fd, 3.9, Color.Black);
			FontProp fpsubTitulo2 = new FontPropMM(fd, 4.0, Color.Blue);
			FontProp fpsubTitulo3 = new FontPropMM(fd, 4.0, Color.Red);
			Cursor.Current = Cursors.WaitCursor;
			Page page = new Page(relatorioPDF);
			page.AddAligned(465.0, 0.0, 20.0, 0.0, new RepString(fpsubTitulo2, data));
			page.AddCB_MM(25.0, new RepString(fpTitulo, " FOLHA DE INSTALAÇÃO DE SOFTWARE"));
			page.AddAligned(50.0, 0.0, 75.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Utilizador & Empresa/Departamento"));
			page.AddAligned(415.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Data de Chegada"));
			page.AddAligned(50.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_software"].Rows[0]["utilizador_software"].ToString()));
			page.AddAligned(415.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_software"].Rows[0]["data_compra_software"].ToString()));
			page.AddAligned(50.0, 0.0, 135.0, 0.0, new RepString(fp, ds.Tables["registo_software"].Rows[0]["departamento_software"].ToString()));
			page.AddAligned(50.0, 0.0, 155.0, 0.0, new RepString(fp, ds.Tables["registo_software"].Rows[0]["empresa_software"].ToString()));
			page.AddAligned(50.0, 0.0, 165.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 185.0, 0.0, new RepString(fpsubTitulo, " - Software"));
			page.AddAligned(50.0, 0.0, 205.0, 0.0, new RepString(fp, ds.Tables["registo_software"].Rows[0]["tipo_software"].ToString()));
			page.AddAligned(50.0, 0.0, 215.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			bool flag = Operators.CompareString(ds.Tables["registo_software"].Rows[0]["observacoes"].ToString(), "", false) != 0;
			checked
			{
				if (flag)
				{
					page.AddAligned(50.0, 0.0, 235.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
					string[] entry = Strings.Split(observ, "\r\n", -1, CompareMethod.Text);
					for (int pos = 0; pos < Information.UBound(entry, 1); pos++)
					{
						bool flag2 = Operators.CompareString(Strings.Trim(entry[pos]), "", false) != 0;
						if (flag2)
						{
							this.intEquipe++;
							string obs = entry[pos];
							bool flag3 = this.intEquipe == 1;
							if (flag3)
							{
								page.AddAligned(50.0, 0.0, 255.0, 0.0, new RepString(fp, obs));
							}
							bool flag4 = this.intEquipe == 2;
							if (flag4)
							{
								page.AddAligned(50.0, 0.0, 275.0, 0.0, new RepString(fp, obs));
							}
							bool flag5 = this.intEquipe == 3;
							if (flag5)
							{
								page.AddAligned(50.0, 0.0, 295.0, 0.0, new RepString(fp, obs));
							}
							bool flag6 = this.intEquipe == 4;
							if (flag6)
							{
								page.AddAligned(50.0, 0.0, 305.0, 0.0, new RepString(fp, obs));
							}
							bool flag7 = this.intEquipe == 5;
							if (flag7)
							{
								page.AddAligned(50.0, 0.0, 315.0, 0.0, new RepString(fp, obs));
							}
							bool flag8 = this.intEquipe == 6;
							if (flag8)
							{
								page.AddAligned(50.0, 0.0, 335.0, 0.0, new RepString(fp, obs));
							}
							bool flag9 = this.intEquipe == 7;
							if (flag9)
							{
								page.AddAligned(50.0, 0.0, 425.0, 0.0, new RepString(fp, obs));
							}
						}
					}
					this.intEquipe = 0;
				}
				try
				{
					string ano = Conversions.ToString(DateTime.Today.Year);
					string mes = DateTime.Today.Month.ToString("D2");
					string dia = DateTime.Today.Day.ToString("D2");
					string dia_mes = dia + "-" + mes;
					string utilizador = ds.Tables["registo_software"].Rows[0]["utilizador_software"].ToString();
					string departamento = ds.Tables["registo_software"].Rows[0]["departamento_software"].ToString();
					string software = ds.Tables["registo_software"].Rows[0]["tipo_software"].ToString();
					departamento = Strings.Replace(departamento, "/", "-", 1, -1, CompareMethod.Binary);
					this.assunto = (utilizador ?? "") + ("_" + departamento);
					string pdfsave = (software ?? "") + ("_" + utilizador) + ("_" + departamento);
					int counter = 1;
					this.newFileName = this.caminhoanexo + pdfsave + ".pdf";
					while (File.Exists(this.newFileName))
					{
						counter++;
						this.newFileName = string.Format("{0}({1}", this.caminhoanexo + pdfsave, counter.ToString() + ").pdf");
					}
					relatorioPDF.Save(this.newFileName);
					Interaction.MsgBox("Arquivo PDF salvo com sucesso.", MsgBoxStyle.Information, null);
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Fichero PDF não foi guardado. Verifique a ligação de rede.", MsgBoxStyle.Exclamation, "Erro!!!");
				}
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0004768C File Offset: 0x0004588C
		private void Fechar()
		{
			MyProject.Forms.Menu_app.HistóricoDeEntradasSoftwareToolStripMenuItem.Enabled = true;
		}

		// Token: 0x040002F9 RID: 761
		private string sqlstr_software;

		// Token: 0x040002FA RID: 762
		public string idsoftware;

		// Token: 0x040002FB RID: 763
		public int intEquipe;

		// Token: 0x040002FC RID: 764
		public int pos;

		// Token: 0x040002FD RID: 765
		public string observ;

		// Token: 0x040002FE RID: 766
		public string obs;

		// Token: 0x040002FF RID: 767
		private object tipo_utilizador;

		// Token: 0x04000300 RID: 768
		public string newFileName;

		// Token: 0x04000301 RID: 769
		public string assunto;

		// Token: 0x04000302 RID: 770
		public string altura_dia;

		// Token: 0x04000303 RID: 771
		public string ano;

		// Token: 0x04000304 RID: 772
		public object mes;

		// Token: 0x04000305 RID: 773
		public object dia;

		// Token: 0x04000306 RID: 774
		public object dia_mes;

		// Token: 0x04000307 RID: 775
		public object ano_mes;

		// Token: 0x04000308 RID: 776
		public string caminhoanexo;
	}
}
