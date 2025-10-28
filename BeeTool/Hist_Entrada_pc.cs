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
	// Token: 0x02000015 RID: 21
	[DesignerGenerated]
	public partial class Hist_Entrada_pc : Form
	{
		// Token: 0x060005AD RID: 1453 RVA: 0x0003D3A0 File Offset: 0x0003B5A0
		public Hist_Entrada_pc()
		{
			base.Load += this.Hist_Entrada_pc_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.sqlstr_pc = "select idreg_computadores, marca_pc, modelo_pc, sn_pc, utilizador_pc, departamento_pc, licenca_office from registo_computadores";
			this.sqlstr_monitor = "select idreg_computadores,marca_monitor, modelo_monitor, sn_monitor, utilizador_monitor, departamento_monitor, empresa_monitor from registo_computadores";
			this.sqlstr_perifericos = "select idreg_computadores,tipo_perifericos, sn_perifericos, utilizador_perifericos, departamento_perifericos, empresa_perifericos from registo_computadores";
			this.tipo_utilizador = "Ass";
			this.ano = Conversions.ToString(DateTime.Today.Year);
			this.mes = DateTime.Today.Month.ToString("D2");
			this.dia = DateTime.Today.Day.ToString("D2");
			this.dia_mes = Operators.AddObject(Operators.AddObject(this.dia, "-"), this.mes);
			this.ano_mes = Operators.AddObject(this.ano + "-", this.mes);
			this.caminhoanexo = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("\\\\s312base06\\groups_beecloud\\ad_stime\\FolhaInstalaçãoMaterialLicenças\\Inst_", Operators.AddObject(Operators.AddObject(this.ano + "\\", this.dia_mes), "_")), ""));
			this.InitializeComponent();
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0003E4C7 File Offset: 0x0003C6C7
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0003E4D4 File Offset: 0x0003C6D4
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
					dataGridView.CellContentDoubleClick -= value2;
				}
				this._DataGridView1 = value;
				dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.CellContentDoubleClick += value2;
				}
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0003E517 File Offset: 0x0003C717
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x0003E524 File Offset: 0x0003C724
		internal virtual Button Pesquisar
		{
			[CompilerGenerated]
			get
			{
				return this._Pesquisar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pesquisar_Click);
				Button pesquisar = this._Pesquisar;
				if (pesquisar != null)
				{
					pesquisar.Click -= value2;
				}
				this._Pesquisar = value;
				pesquisar = this._Pesquisar;
				if (pesquisar != null)
				{
					pesquisar.Click += value2;
				}
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0003E567 File Offset: 0x0003C767
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x0003E571 File Offset: 0x0003C771
		internal virtual Label Lb_departamento_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0003E57A File Offset: 0x0003C77A
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x0003E584 File Offset: 0x0003C784
		internal virtual Label Lb_utilizador_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0003E58D File Offset: 0x0003C78D
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x0003E598 File Offset: 0x0003C798
		internal virtual ComboBox Cb_marca
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_marca;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_marca_SelectedIndexChanged);
				ComboBox cb_marca = this._Cb_marca;
				if (cb_marca != null)
				{
					cb_marca.SelectedIndexChanged -= value2;
				}
				this._Cb_marca = value;
				cb_marca = this._Cb_marca;
				if (cb_marca != null)
				{
					cb_marca.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0003E5DB File Offset: 0x0003C7DB
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x0003E5E5 File Offset: 0x0003C7E5
		internal virtual Label Lb_marca_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0003E5EE File Offset: 0x0003C7EE
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0003E5F8 File Offset: 0x0003C7F8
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

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0003E63B File Offset: 0x0003C83B
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x0003E648 File Offset: 0x0003C848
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

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0003E68B File Offset: 0x0003C88B
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x0003E695 File Offset: 0x0003C895
		internal virtual Label Lb_sn_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0003E69E File Offset: 0x0003C89E
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x0003E6A8 File Offset: 0x0003C8A8
		internal virtual TextBox Tb_sn
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_sn;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Tb_sn_TextChanged);
				TextBox tb_sn = this._Tb_sn;
				if (tb_sn != null)
				{
					tb_sn.TextChanged -= value2;
				}
				this._Tb_sn = value;
				tb_sn = this._Tb_sn;
				if (tb_sn != null)
				{
					tb_sn.TextChanged += value2;
				}
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0003E6EB File Offset: 0x0003C8EB
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x0003E6F8 File Offset: 0x0003C8F8
		internal virtual RadioButton rb_pc
		{
			[CompilerGenerated]
			get
			{
				return this._rb_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_pc_CheckedChanged);
				RadioButton rb_pc = this._rb_pc;
				if (rb_pc != null)
				{
					rb_pc.CheckedChanged -= value2;
				}
				this._rb_pc = value;
				rb_pc = this._rb_pc;
				if (rb_pc != null)
				{
					rb_pc.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0003E73B File Offset: 0x0003C93B
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x0003E748 File Offset: 0x0003C948
		internal virtual RadioButton rb_periferico
		{
			[CompilerGenerated]
			get
			{
				return this._rb_periferico;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_periferico_CheckedChanged);
				RadioButton rb_periferico = this._rb_periferico;
				if (rb_periferico != null)
				{
					rb_periferico.CheckedChanged -= value2;
				}
				this._rb_periferico = value;
				rb_periferico = this._rb_periferico;
				if (rb_periferico != null)
				{
					rb_periferico.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0003E78B File Offset: 0x0003C98B
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0003E798 File Offset: 0x0003C998
		internal virtual RadioButton rb_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._rb_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_monitor_CheckedChanged);
				RadioButton rb_monitor = this._rb_monitor;
				if (rb_monitor != null)
				{
					rb_monitor.CheckedChanged -= value2;
				}
				this._rb_monitor = value;
				rb_monitor = this._rb_monitor;
				if (rb_monitor != null)
				{
					rb_monitor.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0003E7DB File Offset: 0x0003C9DB
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0003E7E8 File Offset: 0x0003C9E8
		internal virtual ComboBox Cb_modelo
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_modelo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Cb_modelo_SelectedIndexChanged);
				EventHandler value3 = new EventHandler(this.Cb_modelo_SelectedIndexChanged_1);
				ComboBox cb_modelo = this._Cb_modelo;
				if (cb_modelo != null)
				{
					cb_modelo.MouseClick -= value2;
					cb_modelo.SelectedIndexChanged -= value3;
				}
				this._Cb_modelo = value;
				cb_modelo = this._Cb_modelo;
				if (cb_modelo != null)
				{
					cb_modelo.MouseClick += value2;
					cb_modelo.SelectedIndexChanged += value3;
				}
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0003E846 File Offset: 0x0003CA46
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0003E850 File Offset: 0x0003CA50
		internal virtual Label Lb_modelo_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0003E859 File Offset: 0x0003CA59
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0003E863 File Offset: 0x0003CA63
		internal virtual Label Lb_empresa_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0003E86C File Offset: 0x0003CA6C
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0003E878 File Offset: 0x0003CA78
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

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0003E8BB File Offset: 0x0003CABB
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0003E8C5 File Offset: 0x0003CAC5
		internal virtual GroupBox Gb_Pesquisa { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0003E8CE File Offset: 0x0003CACE
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0003E8D8 File Offset: 0x0003CAD8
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

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0003E91B File Offset: 0x0003CB1B
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0003E928 File Offset: 0x0003CB28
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

		// Token: 0x060005D8 RID: 1496 RVA: 0x0003E96B File Offset: 0x0003CB6B
		private void Hist_Entrada_pc_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.HistóricoDeMovimentosPcsToolStripMenuItem.Enabled = false;
			base.Height = 284;
			this.Actualiza_dgview_pc(this.sqlstr_pc);
			this.rb_pc.Checked = true;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0003E9AC File Offset: 0x0003CBAC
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

		// Token: 0x060005DA RID: 1498 RVA: 0x0003EA20 File Offset: 0x0003CC20
		public void Actualiza_dgview_pc(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where marca_pc<>'' order by data_hora desc;", "data_hora");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Marca";
			this.DataGridView1.Columns[2].HeaderText = "Modelo";
			this.DataGridView1.Columns[3].HeaderText = "S/N";
			this.DataGridView1.Columns[4].HeaderText = "Utilizador";
			this.DataGridView1.Columns[5].HeaderText = "Departamento";
			this.DataGridView1.Columns[6].HeaderText = "Office";
			this.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			this.DataGridView1.AutoResizeColumns();
			this.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.DataGridView1.AutoResizeRows();
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0003EB58 File Offset: 0x0003CD58
		public void Actualiza_dgview_monitor(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where marca_monitor<>'' order by data_hora desc;", "data_hora");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Marca";
			this.DataGridView1.Columns[2].HeaderText = "Modelo";
			this.DataGridView1.Columns[3].HeaderText = "S/N";
			this.DataGridView1.Columns[4].HeaderText = "Utilizador";
			this.DataGridView1.Columns[5].HeaderText = "Departamento";
			this.DataGridView1.Columns[6].HeaderText = "Empresa";
			this.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			this.DataGridView1.AutoResizeColumns();
			this.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.DataGridView1.AutoResizeRows();
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0003EC90 File Offset: 0x0003CE90
		public void Actualiza_dgview_perifericos(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where tipo_perifericos<>'' order by data_hora desc;", "data_hora");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Tipo";
			this.DataGridView1.Columns[2].HeaderText = "S/N";
			this.DataGridView1.Columns[3].HeaderText = "Utilizador";
			this.DataGridView1.Columns[4].HeaderText = "Departamento";
			this.DataGridView1.Columns[5].HeaderText = "Empresa";
			this.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			this.DataGridView1.AutoResizeColumns();
			this.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.DataGridView1.AutoResizeRows();
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0003EDA9 File Offset: 0x0003CFA9
		private void Rb_pc_CheckedChanged(object sender, EventArgs e)
		{
			this.Limpar_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
			this.Actualiza_dgview_pc(this.sqlstr_pc);
			this.Cb_marca.Enabled = true;
			this.Cb_modelo.Enabled = true;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0003EDE8 File Offset: 0x0003CFE8
		private void Rb_monitor_CheckedChanged(object sender, EventArgs e)
		{
			this.Limpar_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
			this.Actualiza_dgview_monitor(this.sqlstr_monitor);
			this.Cb_marca.Items.Clear();
			ComboBox comboBox = this.Cb_marca;
			this.Carregar(ref comboBox, "select distinct marca from computadores where tipo='Monitor' ", "marca");
			this.Cb_marca = comboBox;
			this.Cb_marca.Items.Insert(0, "");
			this.Cb_modelo.Items.Clear();
			comboBox = this.Cb_modelo;
			this.Carregar(ref comboBox, "select distinct modelo from computadores where tipo='Monitor'", "modelo");
			this.Cb_modelo = comboBox;
			this.Cb_modelo.Items.Insert(0, "");
			this.Cb_marca.Enabled = true;
			this.Cb_modelo.Enabled = true;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0003EEC3 File Offset: 0x0003D0C3
		private void Rb_periferico_CheckedChanged(object sender, EventArgs e)
		{
			this.Limpar_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
			this.Actualiza_dgview_perifericos(this.sqlstr_perifericos);
			this.Cb_marca.Enabled = false;
			this.Cb_modelo.Enabled = false;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0003EF00 File Offset: 0x0003D100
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

		// Token: 0x060005E1 RID: 1505 RVA: 0x0003EF6C File Offset: 0x0003D16C
		private void Limpar_Click(object sender, EventArgs e)
		{
			this.Cb_marca.Items.Clear();
			ComboBox comboBox = this.Cb_marca;
			this.Carregar(ref comboBox, "select distinct marca from computadores", "marca");
			this.Cb_marca = comboBox;
			this.Cb_marca.Items.Insert(0, "");
			this.Cb_modelo.Items.Clear();
			this.Tb_sn.Clear();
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
			bool @checked = this.rb_pc.Checked;
			if (@checked)
			{
				this.Pesquisa_pc();
			}
			else
			{
				bool checked2 = this.rb_monitor.Checked;
				if (checked2)
				{
					this.Pesquisa_monitor();
				}
				else
				{
					bool checked3 = this.rb_periferico.Checked;
					if (checked3)
					{
						this.Pesquisa_periferico();
					}
				}
			}
			this.Cb_marca.Enabled = true;
			this.Cb_modelo.Enabled = true;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0003F0E4 File Offset: 0x0003D2E4
		public void Pesquisa_pc()
		{
			DataSet ds = new DataSet();
			string sql_select = "select idreg_computadores, marca_pc, modelo_pc, sn_pc, utilizador_pc, departamento_pc, empresa_pc, licenca_office from registo_computadores order by data_hora desc";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			DataView dsView = new DataView();
			BindingSource bs = new BindingSource();
			dsView = ds.Tables[0].DefaultView;
			bs.DataSource = dsView;
			bs.Filter = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(" marca_pc like '%", this.Cb_marca.SelectedItem), "%' and modelo_pc like '%"), this.Cb_modelo.SelectedItem), "%' and sn_pc LIKE '%"), this.Tb_sn.Text), "%' and utilizador_pc LIKE '%"), this.Tb_utilizador.Text), "%'and departamento_pc like '%"), this.Cb_departamento.SelectedItem), "%' and empresa_pc like '%"), this.Cb_empresa.SelectedItem), "%'"));
			this.DataGridView1.DataSource = bs;
			this.DataGridView1.Columns["empresa_pc"].Visible = false;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0003F208 File Offset: 0x0003D408
		public void Pesquisa_monitor()
		{
			DataSet ds = new DataSet();
			string sql_select = "select idreg_computadores,marca_monitor, modelo_monitor, sn_monitor, utilizador_monitor, departamento_monitor, empresa_monitor from registo_computadores order by data_hora desc";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			DataView dsView = new DataView();
			BindingSource bs = new BindingSource();
			dsView = ds.Tables[0].DefaultView;
			bs.DataSource = dsView;
			bs.Filter = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(" marca_monitor like '%", this.Cb_marca.SelectedItem), "%' and modelo_monitor like '%"), this.Cb_modelo.SelectedItem), "%' and sn_monitor LIKE '%"), this.Tb_sn.Text), "%' and utilizador_monitor LIKE '%"), this.Tb_utilizador.Text), "%'and departamento_monitor like '%"), this.Cb_departamento.SelectedItem), "%' and empresa_monitor like '%"), this.Cb_empresa.SelectedItem), "%'"));
			this.DataGridView1.DataSource = bs;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0003F310 File Offset: 0x0003D510
		public void Pesquisa_periferico()
		{
			DataSet ds = new DataSet();
			string sql_select = "select idreg_computadores,tipo_perifericos, sn_perifericos, utilizador_perifericos, departamento_perifericos, empresa_perifericos from registo_computadores order by data_hora desc";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			DataView dsView = new DataView();
			BindingSource bs = new BindingSource();
			dsView = ds.Tables[0].DefaultView;
			bs.DataSource = dsView;
			bs.Filter = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
			{
				" sn_perifericos LIKE '%",
				this.Tb_sn.Text,
				"%' and utilizador_perifericos LIKE '%",
				this.Tb_utilizador.Text,
				"%'and departamento_perifericos like '%"
			}), this.Cb_departamento.SelectedItem), "%' and empresa_perifericos like '%"), this.Cb_empresa.SelectedItem), "%'"));
			this.DataGridView1.DataSource = bs;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0003F3E8 File Offset: 0x0003D5E8
		private void Cb_marca_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool @checked = this.rb_pc.Checked;
			if (@checked)
			{
				this.Pesquisa_pc();
			}
			else
			{
				bool checked2 = this.rb_monitor.Checked;
				if (checked2)
				{
					this.Pesquisa_monitor();
				}
			}
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0003F428 File Offset: 0x0003D628
		private void Tb_sn_TextChanged(object sender, EventArgs e)
		{
			bool @checked = this.rb_pc.Checked;
			if (@checked)
			{
				this.Pesquisa_pc();
			}
			else
			{
				bool checked2 = this.rb_monitor.Checked;
				if (checked2)
				{
					this.Pesquisa_monitor();
				}
				else
				{
					bool checked3 = this.rb_periferico.Checked;
					if (checked3)
					{
						this.Pesquisa_periferico();
					}
				}
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0003F480 File Offset: 0x0003D680
		private void Cb_modelo_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool @checked = this.rb_pc.Checked;
			if (@checked)
			{
				bool flag = Operators.ConditionalCompareObjectEqual(this.Cb_marca.SelectedItem, "", false);
				if (flag)
				{
					this.Cb_modelo.Items.Clear();
					ComboBox cb_modelo = this.Cb_modelo;
					this.Carregar(ref cb_modelo, "select distinct modelo from computadores where tipo<>'Monitor'", "modelo");
					this.Cb_modelo = cb_modelo;
					this.Cb_modelo.Items.Insert(0, "");
				}
				else
				{
					this.Cb_modelo.Items.Clear();
					ComboBox cb_modelo = this.Cb_modelo;
					this.Carregar(ref cb_modelo, Conversions.ToString(Operators.AddObject(Operators.AddObject("select distinct modelo from computadores where tipo<>'Monitor' and marca like '%", this.Cb_marca.SelectedItem), "%'")), "modelo");
					this.Cb_modelo = cb_modelo;
					this.Cb_modelo.Items.Insert(0, "");
				}
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0003F574 File Offset: 0x0003D774
		private void Cb_modelo_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			bool @checked = this.rb_pc.Checked;
			if (@checked)
			{
				this.Pesquisa_pc();
			}
			else
			{
				bool checked2 = this.rb_monitor.Checked;
				if (checked2)
				{
					this.Pesquisa_monitor();
				}
				else
				{
					bool checked3 = this.rb_periferico.Checked;
					if (checked3)
					{
						this.Pesquisa_periferico();
					}
				}
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0003F5CC File Offset: 0x0003D7CC
		private void Cb_departamento_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool @checked = this.rb_pc.Checked;
			if (@checked)
			{
				this.Pesquisa_pc();
			}
			else
			{
				bool checked2 = this.rb_monitor.Checked;
				if (checked2)
				{
					this.Pesquisa_monitor();
				}
				else
				{
					bool checked3 = this.rb_periferico.Checked;
					if (checked3)
					{
						this.Pesquisa_periferico();
					}
				}
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0003F624 File Offset: 0x0003D824
		private void Cb_empresa_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool @checked = this.rb_pc.Checked;
			if (@checked)
			{
				this.Pesquisa_pc();
			}
			else
			{
				bool checked2 = this.rb_monitor.Checked;
				if (checked2)
				{
					this.Pesquisa_monitor();
				}
				else
				{
					bool checked3 = this.rb_periferico.Checked;
					if (checked3)
					{
						this.Pesquisa_periferico();
					}
				}
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0003F67C File Offset: 0x0003D87C
		private void Tb_utilizador_TextChanged(object sender, EventArgs e)
		{
			bool @checked = this.rb_pc.Checked;
			if (@checked)
			{
				this.Pesquisa_pc();
			}
			else
			{
				bool checked2 = this.rb_monitor.Checked;
				if (checked2)
				{
					this.Pesquisa_monitor();
				}
				else
				{
					bool checked3 = this.rb_periferico.Checked;
					if (checked3)
					{
						this.Pesquisa_periferico();
					}
				}
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0003F6D4 File Offset: 0x0003D8D4
		private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			bool flag = Operators.ConditionalCompareObjectEqual(this.tipo_utilizador, "Ass", false);
			if (flag)
			{
				bool flag2 = MessageBox.Show("Deseja enviar lotus aos Atus com o material a instalar?", "Instalar", MessageBoxButtons.YesNo) == DialogResult.Yes;
				if (flag2)
				{
					this.idreg_computadores = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
					DataSet ds = new DataSet();
					string sql_select = "select idreg_computadores, instalado from instalar_material where idreg_computadores='" + this.idreg_computadores + "'";
					ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
					bool flag3 = ds.Tables[0].Rows.Count >= 1;
					if (flag3)
					{
						Interaction.MsgBox("Já está na lista para instalação dos ATU's...", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						string sql = "insert into instalar_material (idreg_computadores,instalado) values ('" + this.idreg_computadores + "', '0')";
						acesso_bd.inserir_logs(sql, "instalar_material");
						this.Pdfs();
						this.Mail();
					}
				}
			}
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0003F7CC File Offset: 0x0003D9CC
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
			mensagem.Subject = (("Instalação Material - " + this.assunto) ?? "");
			mensagem.IsBodyHtml = true;
			mensagem.Attachments.Add(anexo);
			mensagem.Body = "<br/>" + this.altura_dia + "<br/><br/>Está o material em anexo disponivel para instalação.<br/><br/><br/>Atentamente,<br/>Ana Vieira<br/>______________________<br/>Grupo 'Os Mosqueteiros'<br/>BEE CLOUD-Stime, Unipessoal Lda<br/>Lugar do Marrujo – Bugalhos<br/>2384-004 Alcanena<br/>Tel.: (351) 249 880 308<br/>Fax: (351) 249 880 396<br/>a_vieira@mousquetaires.com";
			smtpClient.UseDefaultCredentials = false;
			smtpClient.Send(mensagem);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0003F970 File Offset: 0x0003DB70
		private void Pdfs()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_computadores.* from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores where instalar_material.idreg_computadores='" + this.idreg_computadores + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			bool flag = Operators.CompareString(ds.Tables[0].Rows[0]["tipo_computador"].ToString(), "", false) != 0 & Operators.CompareString(ds.Tables[0].Rows[0]["marca_monitor"].ToString(), "", false) != 0 & Operators.CompareString(ds.Tables[0].Rows[0]["tipo_perifericos"].ToString(), "", false) != 0;
			if (flag)
			{
				this.Pdf_completo();
			}
			bool flag2 = Operators.CompareString(ds.Tables[0].Rows[0]["tipo_computador"].ToString(), "", false) != 0 & Operators.CompareString(ds.Tables[0].Rows[0]["marca_monitor"].ToString(), "", false) != 0 & Operators.CompareString(ds.Tables[0].Rows[0]["tipo_perifericos"].ToString(), "", false) == 0;
			if (flag2)
			{
				this.Pdf_pc_monitor();
			}
			bool flag3 = Operators.CompareString(ds.Tables[0].Rows[0]["tipo_computador"].ToString(), "", false) != 0 & Operators.CompareString(ds.Tables[0].Rows[0]["marca_monitor"].ToString(), "", false) == 0 & Operators.CompareString(ds.Tables[0].Rows[0]["tipo_perifericos"].ToString(), "", false) != 0;
			if (flag3)
			{
				this.Pdf_pc_perifericos();
			}
			bool flag4 = Operators.CompareString(ds.Tables[0].Rows[0]["tipo_computador"].ToString(), "", false) != 0 & Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["marca_monitor"])) & Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["tipo_perifericos"]));
			if (flag4)
			{
				this.Pdf_pc();
			}
			bool flag5 = Operators.CompareString(ds.Tables[0].Rows[0]["tipo_computador"].ToString(), "", false) == 0 & Operators.CompareString(ds.Tables[0].Rows[0]["tipo_perifericos"].ToString(), "", false) == 0;
			if (flag5)
			{
				this.Pdf_monitor();
			}
			bool flag6 = Operators.CompareString(ds.Tables[0].Rows[0]["tipo_computador"].ToString(), "", false) == 0 & Operators.CompareString(ds.Tables[0].Rows[0]["marca_monitor"].ToString(), "", false) == 0;
			if (flag6)
			{
				this.Pdf_perifericos();
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0003FD34 File Offset: 0x0003DF34
		private void Pdf_completo()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_computadores.* from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores where instalar_material.idreg_computadores='" + this.idreg_computadores + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			string data = DateAndTime.Today.Date.ToString("yyyy-MM-dd");
			this.observ = ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString();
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
			page.AddCB_MM(25.0, new RepString(fpTitulo, "FOLHA DE INSTALAÇÃO DE MATERIAL INFORMÁTICO"));
			page.AddAligned(50.0, 0.0, 75.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Utilizador & Empresa/Departamento"));
			page.AddAligned(415.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Data de Chegada"));
			page.AddAligned(50.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["utilizador_pc"].ToString()));
			page.AddAligned(415.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["data_compra_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 135.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["departamento_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 155.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["empresa_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 165.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 195.0, 0.0, new RepString(fpsubTitulo, " - Computador"));
			page.AddAligned(50.0, 0.0, 215.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["tipo_computador"].ToString()));
			page.AddAligned(50.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["marca_pc"].ToString()));
			page.AddAligned(100.0, 0.0, 235.0, 0.0, new RepString(fp, "-"));
			page.AddAligned(130.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["modelo_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 255.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 265.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 295.0, 0.0, new RepString(fpsubTitulo, " - Monitor"));
			page.AddAligned(50.0, 0.0, 315.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["marca_monitor"].ToString()));
			page.AddAligned(100.0, 0.0, 315.0, 0.0, new RepString(fp, "-"));
			page.AddAligned(130.0, 0.0, 315.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["modelo_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 335.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 345.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 375.0, 0.0, new RepString(fpsubTitulo, " - Perifericos"));
			page.AddAligned(50.0, 0.0, 395.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["tipo_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 415.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 425.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			bool flag = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString(), DBNull.Value.ToString(), false) != 0;
			checked
			{
				if (flag)
				{
					page.AddAligned(50.0, 0.0, 455.0, 0.0, new RepString(fpsubTitulo, " - Software a Instalar"));
					page.AddAligned(50.0, 0.0, 475.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString()));
					page.AddAligned(50.0, 0.0, 485.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
				}
				else
				{
					bool flag2 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
					if (flag2)
					{
						page.AddAligned(50.0, 0.0, 455.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
						string[] entry = Strings.Split(this.observ, "\r\n", -1, CompareMethod.Text);
						for (int pos = 0; pos < Information.UBound(entry, 1); pos++)
						{
							bool flag3 = Operators.CompareString(Strings.Trim(entry[pos]), "", false) != 0;
							if (flag3)
							{
								this.intEquipe++;
								string obs = entry[pos];
								bool flag4 = this.intEquipe == 1;
								if (flag4)
								{
									page.AddAligned(50.0, 0.0, 475.0, 0.0, new RepString(fp, obs));
								}
								bool flag5 = this.intEquipe == 2;
								if (flag5)
								{
									page.AddAligned(50.0, 0.0, 495.0, 0.0, new RepString(fp, obs));
								}
								bool flag6 = this.intEquipe == 3;
								if (flag6)
								{
									page.AddAligned(50.0, 0.0, 515.0, 0.0, new RepString(fp, obs));
								}
								bool flag7 = this.intEquipe == 4;
								if (flag7)
								{
									page.AddAligned(50.0, 0.0, 535.0, 0.0, new RepString(fp, obs));
								}
								bool flag8 = this.intEquipe == 5;
								if (flag8)
								{
									page.AddAligned(50.0, 0.0, 555.0, 0.0, new RepString(fp, obs));
								}
								bool flag9 = this.intEquipe == 6;
								if (flag9)
								{
									page.AddAligned(50.0, 0.0, 575.0, 0.0, new RepString(fp, obs));
								}
								bool flag10 = this.intEquipe == 7;
								if (flag10)
								{
									page.AddAligned(50.0, 0.0, 595.0, 0.0, new RepString(fp, obs));
								}
							}
						}
						this.intEquipe = 0;
					}
				}
				bool flag11 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString(), DBNull.Value.ToString(), false) != 0 & Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
				if (flag11)
				{
					page.AddAligned(50.0, 0.0, 515.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
					string[] entry2 = Strings.Split(this.observ, "\r\n", -1, CompareMethod.Text);
					for (int pos2 = 0; pos2 < Information.UBound(entry2, 1); pos2++)
					{
						bool flag12 = Operators.CompareString(Strings.Trim(entry2[pos2]), "", false) != 0;
						if (flag12)
						{
							this.intEquipe++;
							string obs2 = entry2[pos2];
							bool flag13 = this.intEquipe == 1;
							if (flag13)
							{
								page.AddAligned(50.0, 0.0, 535.0, 0.0, new RepString(fp, obs2));
							}
							bool flag14 = this.intEquipe == 2;
							if (flag14)
							{
								page.AddAligned(50.0, 0.0, 555.0, 0.0, new RepString(fp, obs2));
							}
							bool flag15 = this.intEquipe == 3;
							if (flag15)
							{
								page.AddAligned(50.0, 0.0, 575.0, 0.0, new RepString(fp, obs2));
							}
							bool flag16 = this.intEquipe == 4;
							if (flag16)
							{
								page.AddAligned(50.0, 0.0, 595.0, 0.0, new RepString(fp, obs2));
							}
							bool flag17 = this.intEquipe == 5;
							if (flag17)
							{
								page.AddAligned(50.0, 0.0, 615.0, 0.0, new RepString(fp, obs2));
							}
							bool flag18 = this.intEquipe == 6;
							if (flag18)
							{
								page.AddAligned(50.0, 0.0, 635.0, 0.0, new RepString(fp, obs2));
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
					string utilizador = ds.Tables["registo_computadores"].Rows[0]["utilizador_pc"].ToString();
					string departamento = ds.Tables["registo_computadores"].Rows[0]["departamento_pc"].ToString();
					string tipo_pc = ds.Tables["registo_computadores"].Rows[0]["tipo_computador"].ToString();
					string marca_pc = ds.Tables["registo_computadores"].Rows[0]["marca_pc"].ToString();
					string modelo_pc = ds.Tables["registo_computadores"].Rows[0]["modelo_pc"].ToString();
					departamento = Strings.Replace(departamento, "/", "-", 1, -1, CompareMethod.Binary);
					this.assunto = (utilizador ?? "") + ("_" + departamento);
					string pdfsave = (marca_pc ?? "") + ("_" + modelo_pc) + ("_" + utilizador) + ("_" + departamento);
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
					Interaction.MsgBox("Ficheiro PDF não foi guardado. Verifique a ligação de rede.", MsgBoxStyle.Exclamation, "Erro!!!");
				}
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00040F58 File Offset: 0x0003F158
		private void Pdf_pc_monitor()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_computadores.* from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores where instalar_material.idreg_computadores='" + this.idreg_computadores + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			string data = DateAndTime.Today.Date.ToString("yyyy-MM-dd");
			this.observ = ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString();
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
			page.AddCB_MM(25.0, new RepString(fpTitulo, "FOLHA DE INSTALAÇÃO DE MATERIAL INFORMÁTICO"));
			page.AddAligned(50.0, 0.0, 75.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Utilizador & Empresa/Departamento"));
			page.AddAligned(415.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Data de Chegada"));
			page.AddAligned(50.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["utilizador_pc"].ToString()));
			page.AddAligned(415.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["data_compra_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 135.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["departamento_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 155.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["empresa_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 165.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 195.0, 0.0, new RepString(fpsubTitulo, " - Computador"));
			page.AddAligned(50.0, 0.0, 215.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["tipo_computador"].ToString()));
			page.AddAligned(50.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["marca_pc"].ToString()));
			page.AddAligned(100.0, 0.0, 235.0, 0.0, new RepString(fp, "-"));
			page.AddAligned(130.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["modelo_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 255.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 265.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 295.0, 0.0, new RepString(fpsubTitulo, " - Monitor"));
			page.AddAligned(50.0, 0.0, 315.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["marca_monitor"].ToString()));
			page.AddAligned(100.0, 0.0, 315.0, 0.0, new RepString(fp, "-"));
			page.AddAligned(130.0, 0.0, 315.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["modelo_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 335.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 345.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			bool flag = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString(), DBNull.Value.ToString(), false) != 0;
			checked
			{
				if (flag)
				{
					page.AddAligned(50.0, 0.0, 375.0, 0.0, new RepString(fpsubTitulo, " - Software a Instalar"));
					page.AddAligned(50.0, 0.0, 395.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString()));
					page.AddAligned(50.0, 0.0, 405.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
				}
				else
				{
					bool flag2 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
					if (flag2)
					{
						page.AddAligned(50.0, 0.0, 375.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
						string[] entry = Strings.Split(this.observ, "\r\n", -1, CompareMethod.Text);
						this.pos = 0;
						while (this.pos < Information.UBound(entry, 1))
						{
							bool flag3 = Operators.CompareString(Strings.Trim(entry[this.pos]), "", false) != 0;
							if (flag3)
							{
								this.intEquipe++;
								this.obs = entry[this.pos];
								bool flag4 = this.intEquipe == 1;
								if (flag4)
								{
									page.AddAligned(50.0, 0.0, 395.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag5 = this.intEquipe == 2;
								if (flag5)
								{
									page.AddAligned(50.0, 0.0, 415.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag6 = this.intEquipe == 3;
								if (flag6)
								{
									page.AddAligned(50.0, 0.0, 435.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag7 = this.intEquipe == 4;
								if (flag7)
								{
									page.AddAligned(50.0, 0.0, 455.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag8 = this.intEquipe == 5;
								if (flag8)
								{
									page.AddAligned(50.0, 0.0, 475.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag9 = this.intEquipe == 6;
								if (flag9)
								{
									page.AddAligned(50.0, 0.0, 495.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag10 = this.intEquipe == 7;
								if (flag10)
								{
									page.AddAligned(50.0, 0.0, 515.0, 0.0, new RepString(fp, this.obs));
								}
							}
							this.pos++;
						}
						this.intEquipe = 0;
					}
				}
				bool flag11 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString(), DBNull.Value.ToString(), false) != 0 & Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
				if (flag11)
				{
					page.AddAligned(50.0, 0.0, 435.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
					string[] entry2 = Strings.Split(this.observ, "\r\n", -1, CompareMethod.Text);
					for (int pos = 0; pos < Information.UBound(entry2, 1); pos++)
					{
						bool flag12 = Operators.CompareString(Strings.Trim(entry2[pos]), "", false) != 0;
						if (flag12)
						{
							this.intEquipe++;
							string obs = entry2[pos];
							bool flag13 = this.intEquipe == 1;
							if (flag13)
							{
								page.AddAligned(50.0, 0.0, 455.0, 0.0, new RepString(fp, obs));
							}
							bool flag14 = this.intEquipe == 2;
							if (flag14)
							{
								page.AddAligned(50.0, 0.0, 475.0, 0.0, new RepString(fp, obs));
							}
							bool flag15 = this.intEquipe == 3;
							if (flag15)
							{
								page.AddAligned(50.0, 0.0, 495.0, 0.0, new RepString(fp, obs));
							}
							bool flag16 = this.intEquipe == 4;
							if (flag16)
							{
								page.AddAligned(50.0, 0.0, 515.0, 0.0, new RepString(fp, obs));
							}
							bool flag17 = this.intEquipe == 5;
							if (flag17)
							{
								page.AddAligned(50.0, 0.0, 535.0, 0.0, new RepString(fp, obs));
							}
							bool flag18 = this.intEquipe == 6;
							if (flag18)
							{
								page.AddAligned(50.0, 0.0, 555.0, 0.0, new RepString(fp, obs));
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
					string utilizador = ds.Tables["registo_computadores"].Rows[0]["utilizador_pc"].ToString();
					string departamento = ds.Tables["registo_computadores"].Rows[0]["departamento_pc"].ToString();
					string tipo_pc = ds.Tables["registo_computadores"].Rows[0]["tipo_computador"].ToString();
					string marca_pc = ds.Tables["registo_computadores"].Rows[0]["marca_pc"].ToString();
					string modelo_pc = ds.Tables["registo_computadores"].Rows[0]["modelo_pc"].ToString();
					departamento = Strings.Replace(departamento, "/", "-", 1, -1, CompareMethod.Binary);
					this.assunto = (utilizador ?? "") + ("_" + departamento);
					string pdfsave = (marca_pc ?? "") + ("_" + modelo_pc) + ("_" + utilizador) + ("_" + departamento);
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
					Interaction.MsgBox("Ficheiro PDF não foi guardado. Verifique a ligação de rede.", MsgBoxStyle.Exclamation, "Erro!!!");
				}
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00042088 File Offset: 0x00040288
		private void Pdf_pc_perifericos()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_computadores.* from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores where instalar_material.idreg_computadores='" + this.idreg_computadores + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			string data = DateAndTime.Today.Date.ToString("yyyy-MM-dd");
			this.observ = ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString();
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
			page.AddCB_MM(25.0, new RepString(fpTitulo, "FOLHA DE INSTALAÇÃO DE MATERIAL INFORMÁTICO"));
			page.AddAligned(50.0, 0.0, 75.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Utilizador & Empresa/Departamento"));
			page.AddAligned(415.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Data de Chegada"));
			page.AddAligned(50.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["utilizador_pc"].ToString()));
			page.AddAligned(415.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["data_compra_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 135.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["departamento_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 155.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["empresa_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 165.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 195.0, 0.0, new RepString(fpsubTitulo, " - Computador"));
			page.AddAligned(50.0, 0.0, 215.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["tipo_computador"].ToString()));
			page.AddAligned(50.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["marca_pc"].ToString()));
			page.AddAligned(100.0, 0.0, 235.0, 0.0, new RepString(fp, "-"));
			page.AddAligned(130.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["modelo_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 255.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 265.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 295.0, 0.0, new RepString(fpsubTitulo, " - Perifericos"));
			page.AddAligned(50.0, 0.0, 315.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["tipo_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 335.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 345.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			bool flag = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString(), DBNull.Value.ToString(), false) != 0;
			checked
			{
				if (flag)
				{
					page.AddAligned(50.0, 0.0, 375.0, 0.0, new RepString(fpsubTitulo, " - Software a Instalar"));
					page.AddAligned(50.0, 0.0, 395.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString()));
					page.AddAligned(50.0, 0.0, 405.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
				}
				else
				{
					bool flag2 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
					if (flag2)
					{
						page.AddAligned(50.0, 0.0, 375.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
						string[] entry = Strings.Split(this.observ, "\r\n", -1, CompareMethod.Text);
						this.pos = 0;
						while (this.pos < Information.UBound(entry, 1))
						{
							bool flag3 = Operators.CompareString(Strings.Trim(entry[this.pos]), "", false) != 0;
							if (flag3)
							{
								this.intEquipe++;
								this.obs = entry[this.pos];
								bool flag4 = this.intEquipe == 1;
								if (flag4)
								{
									page.AddAligned(50.0, 0.0, 395.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag5 = this.intEquipe == 2;
								if (flag5)
								{
									page.AddAligned(50.0, 0.0, 415.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag6 = this.intEquipe == 3;
								if (flag6)
								{
									page.AddAligned(50.0, 0.0, 435.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag7 = this.intEquipe == 4;
								if (flag7)
								{
									page.AddAligned(50.0, 0.0, 455.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag8 = this.intEquipe == 5;
								if (flag8)
								{
									page.AddAligned(50.0, 0.0, 475.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag9 = this.intEquipe == 6;
								if (flag9)
								{
									page.AddAligned(50.0, 0.0, 495.0, 0.0, new RepString(fp, this.obs));
								}
								bool flag10 = this.intEquipe == 7;
								if (flag10)
								{
									page.AddAligned(50.0, 0.0, 415.0, 0.0, new RepString(fp, this.obs));
								}
							}
							this.pos++;
						}
						this.intEquipe = 0;
					}
				}
				bool flag11 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString(), DBNull.Value.ToString(), false) != 0 & Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
				if (flag11)
				{
					page.AddAligned(50.0, 0.0, 435.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
					string[] entry2 = Strings.Split(this.observ, "\r\n", -1, CompareMethod.Text);
					for (int pos = 0; pos < Information.UBound(entry2, 1); pos++)
					{
						bool flag12 = Operators.CompareString(Strings.Trim(entry2[pos]), "", false) != 0;
						if (flag12)
						{
							this.intEquipe++;
							string obs = entry2[pos];
							bool flag13 = this.intEquipe == 1;
							if (flag13)
							{
								page.AddAligned(50.0, 0.0, 455.0, 0.0, new RepString(fp, obs));
							}
							bool flag14 = this.intEquipe == 2;
							if (flag14)
							{
								page.AddAligned(50.0, 0.0, 475.0, 0.0, new RepString(fp, obs));
							}
							bool flag15 = this.intEquipe == 3;
							if (flag15)
							{
								page.AddAligned(50.0, 0.0, 495.0, 0.0, new RepString(fp, obs));
							}
							bool flag16 = this.intEquipe == 4;
							if (flag16)
							{
								page.AddAligned(50.0, 0.0, 515.0, 0.0, new RepString(fp, obs));
							}
							bool flag17 = this.intEquipe == 5;
							if (flag17)
							{
								page.AddAligned(50.0, 0.0, 535.0, 0.0, new RepString(fp, obs));
							}
							bool flag18 = this.intEquipe == 6;
							if (flag18)
							{
								page.AddAligned(50.0, 0.0, 555.0, 0.0, new RepString(fp, obs));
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
					string utilizador = ds.Tables["registo_computadores"].Rows[0]["utilizador_pc"].ToString();
					string departamento = ds.Tables["registo_computadores"].Rows[0]["departamento_pc"].ToString();
					string tipo_pc = ds.Tables["registo_computadores"].Rows[0]["tipo_computador"].ToString();
					string marca_pc = ds.Tables["registo_computadores"].Rows[0]["marca_pc"].ToString();
					string modelo_pc = ds.Tables["registo_computadores"].Rows[0]["modelo_pc"].ToString();
					departamento = Strings.Replace(departamento, "/", "-", 1, -1, CompareMethod.Binary);
					this.assunto = (utilizador ?? "") + ("_" + departamento);
					string pdfsave = (marca_pc ?? "") + ("_" + modelo_pc) + ("_" + utilizador) + ("_" + departamento);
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
					Interaction.MsgBox("Ficheiro PDF não foi guardado. Verifique a ligação de rede.", MsgBoxStyle.Exclamation, "Erro!!!");
				}
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00043124 File Offset: 0x00041324
		private void Pdf_pc()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_computadores.* from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores where instalar_material.idreg_computadores='" + this.idreg_computadores + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			string observ = ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString();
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
			page.AddCB_MM(25.0, new RepString(fpTitulo, "FOLHA DE INSTALAÇÃO DE MATERIAL INFORMÁTICO"));
			page.AddAligned(50.0, 0.0, 75.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Utilizador & Empresa/Departamento"));
			page.AddAligned(415.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Data de Chegada"));
			page.AddAligned(50.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["utilizador_pc"].ToString()));
			page.AddAligned(415.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["data_compra_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 135.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["departamento_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 155.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["empresa_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 165.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 195.0, 0.0, new RepString(fpsubTitulo, " - Computador"));
			page.AddAligned(50.0, 0.0, 215.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["tipo_computador"].ToString()));
			page.AddAligned(50.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["marca_pc"].ToString()));
			page.AddAligned(100.0, 0.0, 235.0, 0.0, new RepString(fp, "-"));
			page.AddAligned(130.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["modelo_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 255.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_pc"].ToString()));
			page.AddAligned(50.0, 0.0, 265.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			bool flag = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString(), DBNull.Value.ToString(), false) != 0;
			checked
			{
				if (flag)
				{
					page.AddAligned(50.0, 0.0, 295.0, 0.0, new RepString(fpsubTitulo, " - Software a Instalar"));
					page.AddAligned(50.0, 0.0, 315.0, 0.0, new RepString(fp, ds.Tables[0].Rows[0]["licenca_office"].ToString()));
					page.AddAligned(50.0, 0.0, 335.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
				}
				else
				{
					bool flag2 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
					if (flag2)
					{
						page.AddAligned(50.0, 0.0, 295.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
						string[] entry = Strings.Split(observ, "\r\n", -1, CompareMethod.Text);
						for (int pos = 0; pos < Information.UBound(entry, 1); pos++)
						{
							bool flag3 = Operators.CompareString(Strings.Trim(entry[pos]), "", false) != 0;
							if (flag3)
							{
								this.intEquipe++;
								string obs = entry[pos];
								bool flag4 = this.intEquipe == 1;
								if (flag4)
								{
									page.AddAligned(50.0, 0.0, 315.0, 0.0, new RepString(fp, obs));
								}
								bool flag5 = this.intEquipe == 2;
								if (flag5)
								{
									page.AddAligned(50.0, 0.0, 335.0, 0.0, new RepString(fp, obs));
								}
								bool flag6 = this.intEquipe == 3;
								if (flag6)
								{
									page.AddAligned(50.0, 0.0, 355.0, 0.0, new RepString(fp, obs));
								}
								bool flag7 = this.intEquipe == 4;
								if (flag7)
								{
									page.AddAligned(50.0, 0.0, 375.0, 0.0, new RepString(fp, obs));
								}
								bool flag8 = this.intEquipe == 5;
								if (flag8)
								{
									page.AddAligned(50.0, 0.0, 395.0, 0.0, new RepString(fp, obs));
								}
								bool flag9 = this.intEquipe == 6;
								if (flag9)
								{
									page.AddAligned(50.0, 0.0, 405.0, 0.0, new RepString(fp, obs));
								}
								bool flag10 = this.intEquipe == 7;
								if (flag10)
								{
									page.AddAligned(50.0, 0.0, 425.0, 0.0, new RepString(fp, obs));
								}
							}
						}
						this.intEquipe = 0;
					}
				}
				bool flag11 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString(), DBNull.Value.ToString(), false) != 0 & Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
				if (flag11)
				{
					page.AddAligned(50.0, 0.0, 365.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
					string[] entry2 = Strings.Split(observ, "\r\n", -1, CompareMethod.Text);
					for (int pos2 = 0; pos2 < Information.UBound(entry2, 1); pos2++)
					{
						bool flag12 = Operators.CompareString(Strings.Trim(entry2[pos2]), "", false) != 0;
						if (flag12)
						{
							this.intEquipe++;
							string obs2 = entry2[pos2];
							bool flag13 = this.intEquipe == 1;
							if (flag13)
							{
								page.AddAligned(50.0, 0.0, 385.0, 0.0, new RepString(fp, obs2));
							}
							bool flag14 = this.intEquipe == 2;
							if (flag14)
							{
								page.AddAligned(50.0, 0.0, 405.0, 0.0, new RepString(fp, obs2));
							}
							bool flag15 = this.intEquipe == 3;
							if (flag15)
							{
								page.AddAligned(50.0, 0.0, 425.0, 0.0, new RepString(fp, obs2));
							}
							bool flag16 = this.intEquipe == 4;
							if (flag16)
							{
								page.AddAligned(50.0, 0.0, 445.0, 0.0, new RepString(fp, obs2));
							}
							bool flag17 = this.intEquipe == 5;
							if (flag17)
							{
								page.AddAligned(50.0, 0.0, 465.0, 0.0, new RepString(fp, obs2));
							}
							bool flag18 = this.intEquipe == 6;
							if (flag18)
							{
								page.AddAligned(50.0, 0.0, 485.0, 0.0, new RepString(fp, obs2));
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
					string utilizador = ds.Tables["registo_computadores"].Rows[0]["utilizador_pc"].ToString();
					string departamento = ds.Tables["registo_computadores"].Rows[0]["departamento_pc"].ToString();
					string tipo_pc = ds.Tables["registo_computadores"].Rows[0]["tipo_computador"].ToString();
					string marca_pc = ds.Tables["registo_computadores"].Rows[0]["marca_pc"].ToString();
					string modelo_pc = ds.Tables["registo_computadores"].Rows[0]["modelo_pc"].ToString();
					departamento = Strings.Replace(departamento, "/", "-", 1, -1, CompareMethod.Binary);
					this.assunto = (utilizador ?? "") + ("_" + departamento);
					string pdfsave = (marca_pc ?? "") + ("_" + modelo_pc) + ("_" + utilizador) + ("_" + departamento);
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
					Interaction.MsgBox("Ficheiro PDF não foi guardado. Verifique a ligação de rede.", MsgBoxStyle.Exclamation, "Erro!!!");
				}
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00044050 File Offset: 0x00042250
		private void Pdf_monitor()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_computadores.* from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores where instalar_material.idreg_computadores='" + this.idreg_computadores + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			string data = DateAndTime.Today.Date.ToString("yyyy-MM-dd");
			this.observ = ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString();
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
			page.AddCB_MM(25.0, new RepString(fpTitulo, "FOLHA DE INSTALAÇÃO DE MATERIAL INFORMÁTICO"));
			page.AddAligned(50.0, 0.0, 75.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Utilizador & Empresa/Departamento"));
			page.AddAligned(415.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Data de Chegada"));
			page.AddAligned(50.0, 0.0, 115.0, 0.0, new RepString(fp, Conversions.ToString(ds.Tables["registo_computadores"].Rows[0]["utilizador_monitor"])));
			page.AddAligned(415.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["data_compra_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 135.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["empresa_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 155.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["departamento_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 165.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 195.0, 0.0, new RepString(fpsubTitulo, " - Monitor"));
			page.AddAligned(50.0, 0.0, 215.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["marca_monitor"].ToString()));
			page.AddAligned(100.0, 0.0, 215.0, 0.0, new RepString(fp, "-"));
			page.AddAligned(130.0, 0.0, 215.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["modelo_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_monitor"].ToString()));
			page.AddAligned(50.0, 0.0, 245.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			bool flag = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
			checked
			{
				if (flag)
				{
					page.AddAligned(50.0, 0.0, 275.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
					string[] entry = Strings.Split(this.observ, "\r\n", -1, CompareMethod.Text);
					this.pos = 0;
					while (this.pos < Information.UBound(entry, 1))
					{
						bool flag2 = Operators.CompareString(Strings.Trim(entry[this.pos]), "", false) != 0;
						if (flag2)
						{
							this.intEquipe++;
							this.obs = entry[this.pos];
							bool flag3 = this.intEquipe == 1;
							if (flag3)
							{
								page.AddAligned(50.0, 0.0, 295.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag4 = this.intEquipe == 2;
							if (flag4)
							{
								page.AddAligned(50.0, 0.0, 315.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag5 = this.intEquipe == 3;
							if (flag5)
							{
								page.AddAligned(50.0, 0.0, 335.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag6 = this.intEquipe == 4;
							if (flag6)
							{
								page.AddAligned(50.0, 0.0, 355.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag7 = this.intEquipe == 5;
							if (flag7)
							{
								page.AddAligned(50.0, 0.0, 375.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag8 = this.intEquipe == 6;
							if (flag8)
							{
								page.AddAligned(50.0, 0.0, 395.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag9 = this.intEquipe == 7;
							if (flag9)
							{
								page.AddAligned(50.0, 0.0, 415.0, 0.0, new RepString(fp, this.obs));
							}
						}
						this.pos++;
					}
					this.intEquipe = 0;
				}
				try
				{
					string ano = Conversions.ToString(DateTime.Today.Year);
					string mes = DateTime.Today.Month.ToString("D2");
					string dia = DateTime.Today.Day.ToString("D2");
					string dia_mes = dia + "-" + mes;
					string utilizador = ds.Tables["registo_computadores"].Rows[0]["utilizador_monitor"].ToString();
					string departamento = ds.Tables["registo_computadores"].Rows[0]["departamento_monitor"].ToString();
					string marca_monitor = ds.Tables["registo_computadores"].Rows[0]["marca_monitor"].ToString();
					string modelo_monitor = ds.Tables["registo_computadores"].Rows[0]["modelo_monitor"].ToString();
					departamento = Strings.Replace(departamento, "/", "-", 1, -1, CompareMethod.Binary);
					this.assunto = (utilizador ?? "") + ("_" + departamento);
					string pdfsave = (marca_monitor ?? "") + ("_" + modelo_monitor) + ("_" + utilizador) + ("_" + departamento);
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
					Interaction.MsgBox("Ficheiro PDF não foi guardado. Verifique a ligação de rede.", MsgBoxStyle.Exclamation, "Erro!!!");
				}
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00044B48 File Offset: 0x00042D48
		private void Pdf_perifericos()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_computadores.* from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores where instalar_material.idreg_computadores='" + this.idreg_computadores + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			string data = DateAndTime.Today.Date.ToString("yyyy-MM-dd");
			this.observ = ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString();
			Report relatorioPDF = new Report(new PdfFormatter());
			FontDef fd = new FontDef(relatorioPDF, FontDef.StandardFont.TimesRoman);
			FontProp fp = new FontPropMM(fd, 3.0);
			FontProp fp2 = new FontPropMM(fd, 2.8);
			FontProp fb = new FontPropMM(fd, 2.3, Color.Green);
			FontProp fpTitulo = new FontPropMM(fd, 4.5, Color.Green);
			FontProp fpsubTitulo = new FontPropMM(fd, 4.0, Color.Black);
			FontProp fpsubTitulo2 = new FontPropMM(fd, 4.0, Color.Blue);
			FontProp fpsubTitulo3 = new FontPropMM(fd, 4.0, Color.Red);
			Cursor.Current = Cursors.WaitCursor;
			Page page = new Page(relatorioPDF);
			page.AddAligned(465.0, 0.0, 20.0, 0.0, new RepString(fpsubTitulo2, data));
			page.AddCB_MM(25.0, new RepString(fpTitulo, "FOLHA DE INSTALAÇÃO DE MATERIAL INFORMÁTICO"));
			page.AddAligned(50.0, 0.0, 75.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Utilizador & Empresa/Departamento"));
			page.AddAligned(415.0, 0.0, 95.0, 0.0, new RepString(fpsubTitulo, " - Data de Chegada"));
			page.AddAligned(50.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["utilizador_perifericos"].ToString()));
			page.AddAligned(415.0, 0.0, 115.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["data_compra_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 135.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["empresa_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 155.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["departamento_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 165.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 195.0, 0.0, new RepString(fpsubTitulo, " - Perifericos"));
			page.AddAligned(50.0, 0.0, 215.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["tipo_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 235.0, 0.0, new RepString(fp, ds.Tables["registo_computadores"].Rows[0]["sn_perifericos"].ToString()));
			page.AddAligned(50.0, 0.0, 245.0, 0.0, new RepString(fp, "_____________________________________________________________________________"));
			bool flag = Operators.CompareString(ds.Tables["registo_computadores"].Rows[0]["observacoes"].ToString(), "", false) != 0;
			checked
			{
				if (flag)
				{
					page.AddAligned(50.0, 0.0, 275.0, 0.0, new RepString(fpsubTitulo, " - Observações"));
					string[] entry = Strings.Split(this.observ, "\r\n", -1, CompareMethod.Text);
					this.pos = 0;
					while (this.pos < Information.UBound(entry, 1))
					{
						bool flag2 = Operators.CompareString(Strings.Trim(entry[this.pos]), "", false) != 0;
						if (flag2)
						{
							this.intEquipe++;
							this.obs = entry[this.pos];
							bool flag3 = this.intEquipe == 1;
							if (flag3)
							{
								page.AddAligned(50.0, 0.0, 295.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag4 = this.intEquipe == 2;
							if (flag4)
							{
								page.AddAligned(50.0, 0.0, 315.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag5 = this.intEquipe == 3;
							if (flag5)
							{
								page.AddAligned(50.0, 0.0, 335.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag6 = this.intEquipe == 4;
							if (flag6)
							{
								page.AddAligned(50.0, 0.0, 355.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag7 = this.intEquipe == 5;
							if (flag7)
							{
								page.AddAligned(50.0, 0.0, 375.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag8 = this.intEquipe == 6;
							if (flag8)
							{
								page.AddAligned(50.0, 0.0, 395.0, 0.0, new RepString(fp, this.obs));
							}
							bool flag9 = this.intEquipe == 7;
							if (flag9)
							{
								page.AddAligned(50.0, 0.0, 415.0, 0.0, new RepString(fp, this.obs));
							}
						}
						this.pos++;
					}
					this.intEquipe = 0;
				}
				try
				{
					string ano = Conversions.ToString(DateTime.Today.Year);
					string mes = DateTime.Today.Month.ToString("D2");
					string dia = DateTime.Today.Day.ToString("D2");
					string dia_mes = dia + "-" + mes;
					string utilizador = ds.Tables["registo_computadores"].Rows[0]["utilizador_perifericos"].ToString();
					string departamento = ds.Tables["registo_computadores"].Rows[0]["departamento_perifericos"].ToString();
					string tipo_periferico = ds.Tables["registo_computadores"].Rows[0]["tipo_perifericos"].ToString();
					departamento = Strings.Replace(departamento, "/", "-", 1, -1, CompareMethod.Binary);
					this.assunto = (utilizador ?? "") + ("_" + departamento);
					string pdfsave = (tipo_periferico ?? "") + ("_" + utilizador) + ("_" + departamento);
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
					Interaction.MsgBox("Ficheiro PDF não foi guardado. Verifique a ligação de rede.", MsgBoxStyle.Exclamation, "Erro!!!");
				}
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Button1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00045574 File Offset: 0x00043774
		private void Fechar()
		{
			MyProject.Forms.Menu_app.HistóricoDeMovimentosPcsToolStripMenuItem.Enabled = true;
		}

		// Token: 0x040002D9 RID: 729
		private string sqlstr_pc;

		// Token: 0x040002DA RID: 730
		private string sqlstr_monitor;

		// Token: 0x040002DB RID: 731
		private string sqlstr_perifericos;

		// Token: 0x040002DC RID: 732
		public string idreg_computadores;

		// Token: 0x040002DD RID: 733
		public int intEquipe;

		// Token: 0x040002DE RID: 734
		public int pos;

		// Token: 0x040002DF RID: 735
		public string observ;

		// Token: 0x040002E0 RID: 736
		public string obs;

		// Token: 0x040002E1 RID: 737
		private object tipo_utilizador;

		// Token: 0x040002E2 RID: 738
		public string newFileName;

		// Token: 0x040002E3 RID: 739
		public string assunto;

		// Token: 0x040002E4 RID: 740
		public string altura_dia;

		// Token: 0x040002E5 RID: 741
		public string ano;

		// Token: 0x040002E6 RID: 742
		public object mes;

		// Token: 0x040002E7 RID: 743
		public object dia;

		// Token: 0x040002E8 RID: 744
		public object dia_mes;

		// Token: 0x040002E9 RID: 745
		public object ano_mes;

		// Token: 0x040002EA RID: 746
		public string caminhoanexo;
	}
}
