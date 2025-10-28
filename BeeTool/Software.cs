using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x02000024 RID: 36
	[DesignerGenerated]
	public partial class Software : Form
	{
		// Token: 0x0600095C RID: 2396 RVA: 0x000621D8 File Offset: 0x000603D8
		public Software()
		{
			base.Load += this.Software_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.InitializeComponent();
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x000637DD File Offset: 0x000619DD
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x000637E7 File Offset: 0x000619E7
		internal virtual GroupBox Gb_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x000637F0 File Offset: 0x000619F0
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x000637FA File Offset: 0x000619FA
		internal virtual PictureBox Pb_photoshop { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00063803 File Offset: 0x00061A03
		// (set) Token: 0x06000964 RID: 2404 RVA: 0x00063810 File Offset: 0x00061A10
		internal virtual ComboBox Cb_utilizador_software
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_utilizador_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_utilizador_software_SelectedIndexChanged);
				ComboBox cb_utilizador_software = this._Cb_utilizador_software;
				if (cb_utilizador_software != null)
				{
					cb_utilizador_software.SelectedIndexChanged -= value2;
				}
				this._Cb_utilizador_software = value;
				cb_utilizador_software = this._Cb_utilizador_software;
				if (cb_utilizador_software != null)
				{
					cb_utilizador_software.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x00063853 File Offset: 0x00061A53
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x00063860 File Offset: 0x00061A60
		internal virtual CheckBox Ckb_novo_utilizador_software
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_novo_utilizador_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Ckb_novo_utilizador_software_CheckedChanged);
				CheckBox ckb_novo_utilizador_software = this._Ckb_novo_utilizador_software;
				if (ckb_novo_utilizador_software != null)
				{
					ckb_novo_utilizador_software.CheckedChanged -= value2;
				}
				this._Ckb_novo_utilizador_software = value;
				ckb_novo_utilizador_software = this._Ckb_novo_utilizador_software;
				if (ckb_novo_utilizador_software != null)
				{
					ckb_novo_utilizador_software.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x000638A3 File Offset: 0x00061AA3
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x000638AD File Offset: 0x00061AAD
		internal virtual PictureBox Pb_win_server { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x000638B6 File Offset: 0x00061AB6
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x000638C0 File Offset: 0x00061AC0
		internal virtual TextBox Tb_empresa_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x000638C9 File Offset: 0x00061AC9
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x000638D4 File Offset: 0x00061AD4
		internal virtual CheckBox Ckb_compra_software
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_compra_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Ckb_compra_software_CheckedChanged);
				CheckBox ckb_compra_software = this._Ckb_compra_software;
				if (ckb_compra_software != null)
				{
					ckb_compra_software.CheckedChanged -= value2;
				}
				this._Ckb_compra_software = value;
				ckb_compra_software = this._Ckb_compra_software;
				if (ckb_compra_software != null)
				{
					ckb_compra_software.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00063917 File Offset: 0x00061B17
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x00063921 File Offset: 0x00061B21
		internal virtual Label Lb_factura_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x0006392A File Offset: 0x00061B2A
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x00063934 File Offset: 0x00061B34
		internal virtual TextBox Tb_factura_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0006393D File Offset: 0x00061B3D
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x00063948 File Offset: 0x00061B48
		internal virtual ComboBox Cb_fornecedor_software
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_fornecedor_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_fornecedor_software_SelectedIndexChanged);
				ComboBox cb_fornecedor_software = this._Cb_fornecedor_software;
				if (cb_fornecedor_software != null)
				{
					cb_fornecedor_software.SelectedIndexChanged -= value2;
				}
				this._Cb_fornecedor_software = value;
				cb_fornecedor_software = this._Cb_fornecedor_software;
				if (cb_fornecedor_software != null)
				{
					cb_fornecedor_software.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x0006398B File Offset: 0x00061B8B
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x00063995 File Offset: 0x00061B95
		internal virtual Label Lb_fornecedor_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x0006399E File Offset: 0x00061B9E
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x000639A8 File Offset: 0x00061BA8
		internal virtual Label Lb_datacompra_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x000639B1 File Offset: 0x00061BB1
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x000639BB File Offset: 0x00061BBB
		internal virtual Label Lb_empresa_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x000639C4 File Offset: 0x00061BC4
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x000639CE File Offset: 0x00061BCE
		internal virtual DateTimePicker Dtpicker_compra_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x000639D7 File Offset: 0x00061BD7
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x000639E4 File Offset: 0x00061BE4
		internal virtual ComboBox Cb_departamento_software
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_departamento_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_departamento_software_SelectedIndexChanged);
				ComboBox cb_departamento_software = this._Cb_departamento_software;
				if (cb_departamento_software != null)
				{
					cb_departamento_software.SelectedIndexChanged -= value2;
				}
				this._Cb_departamento_software = value;
				cb_departamento_software = this._Cb_departamento_software;
				if (cb_departamento_software != null)
				{
					cb_departamento_software.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x00063A27 File Offset: 0x00061C27
		// (set) Token: 0x0600097E RID: 2430 RVA: 0x00063A31 File Offset: 0x00061C31
		internal virtual Label Lb_departamento_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x00063A3A File Offset: 0x00061C3A
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x00063A44 File Offset: 0x00061C44
		internal virtual Label Lb_utilizador_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x00063A4D File Offset: 0x00061C4D
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x00063A58 File Offset: 0x00061C58
		internal virtual TextBox Tb_utilizador_software
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_utilizador_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_utilizador_software_mouseclick);
				TextBox tb_utilizador_software = this._Tb_utilizador_software;
				if (tb_utilizador_software != null)
				{
					tb_utilizador_software.MouseClick -= value2;
				}
				this._Tb_utilizador_software = value;
				tb_utilizador_software = this._Tb_utilizador_software;
				if (tb_utilizador_software != null)
				{
					tb_utilizador_software.MouseClick += value2;
				}
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x00063A9B File Offset: 0x00061C9B
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x00063AA5 File Offset: 0x00061CA5
		internal virtual Label Lb_sn_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00063AAE File Offset: 0x00061CAE
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x00063AB8 File Offset: 0x00061CB8
		internal virtual TextBox Tb_sn_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00063AC1 File Offset: 0x00061CC1
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x00063ACC File Offset: 0x00061CCC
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

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x00063B0F File Offset: 0x00061D0F
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x00063B19 File Offset: 0x00061D19
		internal virtual Label Lb_tipo_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00063B22 File Offset: 0x00061D22
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x00063B2C File Offset: 0x00061D2C
		internal virtual Button InserirSoftware
		{
			[CompilerGenerated]
			get
			{
				return this._InserirSoftware;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirSoftware_Click);
				Button inserirSoftware = this._InserirSoftware;
				if (inserirSoftware != null)
				{
					inserirSoftware.Click -= value2;
				}
				this._InserirSoftware = value;
				inserirSoftware = this._InserirSoftware;
				if (inserirSoftware != null)
				{
					inserirSoftware.Click += value2;
				}
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x00063B6F File Offset: 0x00061D6F
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x00063B79 File Offset: 0x00061D79
		internal virtual PictureBox Pb_sql_server { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x00063B82 File Offset: 0x00061D82
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x00063B8C File Offset: 0x00061D8C
		internal virtual PictureBox Pb_acrobat { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00063B95 File Offset: 0x00061D95
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x00063B9F File Offset: 0x00061D9F
		internal virtual PictureBox Pb_office { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x00063BA8 File Offset: 0x00061DA8
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x00063BB4 File Offset: 0x00061DB4
		internal virtual Button InserirSoftwareSimilar
		{
			[CompilerGenerated]
			get
			{
				return this._InserirSoftwareSimilar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirSoftwareSimliar_Click);
				Button inserirSoftwareSimilar = this._InserirSoftwareSimilar;
				if (inserirSoftwareSimilar != null)
				{
					inserirSoftwareSimilar.Click -= value2;
				}
				this._InserirSoftwareSimilar = value;
				inserirSoftwareSimilar = this._InserirSoftwareSimilar;
				if (inserirSoftwareSimilar != null)
				{
					inserirSoftwareSimilar.Click += value2;
				}
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x00063BF7 File Offset: 0x00061DF7
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x00063C01 File Offset: 0x00061E01
		internal virtual Label Lb_quantidade_software { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x00063C0A File Offset: 0x00061E0A
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x00063C14 File Offset: 0x00061E14
		internal virtual NumericUpDown Nud_software
		{
			[CompilerGenerated]
			get
			{
				return this._Nud_software;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Nud_software_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.Nud_software_TextChanged);
				MouseEventHandler value4 = new MouseEventHandler(this.Nud_software_ValueChanged);
				NumericUpDown nud_software = this._Nud_software;
				if (nud_software != null)
				{
					nud_software.MouseUp -= value2;
					nud_software.KeyUp -= value3;
					nud_software.MouseClick -= value4;
				}
				this._Nud_software = value;
				nud_software = this._Nud_software;
				if (nud_software != null)
				{
					nud_software.MouseUp += value2;
					nud_software.KeyUp += value3;
					nud_software.MouseClick += value4;
				}
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00063C90 File Offset: 0x00061E90
		private void Software_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.EntradaDeSoftwareToolStripMenuItem.Enabled = false;
			ComboBox cb_tipo_software = this.Cb_tipo_software;
			this.Carregar2(ref cb_tipo_software, "select distinct office from office", "office");
			this.Cb_tipo_software = cb_tipo_software;
			cb_tipo_software = this.Cb_tipo_software;
			this.Carregar(ref cb_tipo_software, "select distinct tipo_software from software", "software");
			this.Cb_tipo_software = cb_tipo_software;
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00063CF8 File Offset: 0x00061EF8
		private void Limpar_software()
		{
			this.Cb_tipo_software.Enabled = true;
			this.Cb_tipo_software.Items.Clear();
			this.Tb_sn_software.Clear();
			this.Tb_sn_software.Enabled = false;
			this.Cb_utilizador_software.Items.Clear();
			this.Cb_utilizador_software.Enabled = false;
			this.Tb_utilizador_software.Clear();
			this.Tb_utilizador_software.Enabled = false;
			this.Ckb_novo_utilizador_software.Checked = false;
			this.Ckb_novo_utilizador_software.Enabled = false;
			this.Cb_departamento_software.Items.Clear();
			this.Cb_departamento_software.Enabled = false;
			this.Tb_empresa_software.Clear();
			this.Tb_empresa_software.Enabled = false;
			this.Dtpicker_compra_software.Enabled = false;
			this.Ckb_compra_software.Checked = false;
			this.Ckb_compra_software.Enabled = false;
			this.Cb_fornecedor_software.Items.Clear();
			this.Cb_fornecedor_software.Enabled = false;
			this.Tb_factura_software.Clear();
			this.Tb_factura_software.Enabled = false;
			this.Nud_software.Enabled = false;
			this.InserirSoftware.Enabled = false;
			this.InserirSoftwareSimilar.Enabled = false;
			ComboBox cb_tipo_software = this.Cb_tipo_software;
			this.Carregar2(ref cb_tipo_software, "select distinct office from office", "office");
			this.Cb_tipo_software = cb_tipo_software;
			cb_tipo_software = this.Cb_tipo_software;
			this.Carregar(ref cb_tipo_software, "select distinct tipo_software from software", "software");
			this.Cb_tipo_software = cb_tipo_software;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00063E90 File Offset: 0x00062090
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

		// Token: 0x0600099C RID: 2460 RVA: 0x00063F04 File Offset: 0x00062104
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

		// Token: 0x0600099D RID: 2461 RVA: 0x00063F78 File Offset: 0x00062178
		public void Carregar_ocs(ref ComboBox obj_cb, string sql_select, string tabela)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados_ocs(sql_select, tabela);
			checked
			{
				int num = ds.Tables[tabela].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					obj_cb.Items.Insert(i, ds.Tables[0].Rows[i][0].ToString());
				}
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00063FEC File Offset: 0x000621EC
		private void Cb_tipo_software_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Tb_sn_software.Enabled = true;
			bool flag = Operators.CompareString(this.Cb_utilizador_software.Text, "", false) != 0;
			if (flag)
			{
				this.Cb_fornecedor_software.Enabled = true;
				this.Cb_fornecedor_software.Items.Clear();
				ComboBox comboBox = this.Cb_fornecedor_software;
				this.Carregar(ref comboBox, "select distinct fornecedor from fornecedor", "fornecedor");
				this.Cb_fornecedor_software = comboBox;
			}
			else
			{
				this.Cb_utilizador_software.Enabled = true;
				this.Ckb_novo_utilizador_software.Enabled = true;
				ComboBox comboBox = this.Cb_utilizador_software;
				this.Carregar_ocs(ref comboBox, "select distinct USERID from ocsweb.hardware", "utilizador_monitor");
				this.Cb_utilizador_software = comboBox;
			}
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x000640A8 File Offset: 0x000622A8
		private void Cb_utilizador_software_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_tipo_software.Enabled = false;
			this.Tb_sn_software.Enabled = false;
			bool flag = Operators.CompareString(this.Cb_utilizador_software.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Escolha um utilizador existente ou escolha um novo.", MsgBoxStyle.Exclamation, "Utilizador");
				this.Cb_departamento_software.Enabled = false;
				this.Cb_departamento_software.Items.Clear();
				this.Tb_empresa_software.Clear();
			}
			else
			{
				this.Tb_empresa_software.Clear();
				this.Cb_departamento_software.Enabled = true;
				this.Cb_departamento_software.Items.Clear();
				ComboBox cb_departamento_software = this.Cb_departamento_software;
				this.Carregar(ref cb_departamento_software, "select departamento from grupos order by empresa asc", "departamento");
				this.Cb_departamento_software = cb_departamento_software;
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0006417C File Offset: 0x0006237C
		private void Ckb_novo_utilizador_software_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_novo_utilizador_software.Checked;
			if (@checked)
			{
				this.Cb_utilizador_software.Enabled = false;
				this.Cb_utilizador_software.Visible = false;
				this.Tb_utilizador_software.Enabled = true;
				this.Tb_utilizador_software.Visible = true;
				this.Tb_utilizador_software.Text = "Utilizador";
				this.Cb_departamento_software.Enabled = true;
				this.Cb_departamento_software.Items.Clear();
				ComboBox comboBox = this.Cb_departamento_software;
				this.Carregar(ref comboBox, "select departamento from grupos order by departamento asc", "departamento");
				this.Cb_departamento_software = comboBox;
				this.Tb_empresa_software.Clear();
			}
			else
			{
				this.Cb_utilizador_software.Enabled = true;
				this.Cb_utilizador_software.Visible = true;
				this.Tb_utilizador_software.Enabled = false;
				this.Tb_utilizador_software.Visible = false;
				this.Cb_utilizador_software.Items.Clear();
				ComboBox comboBox = this.Cb_utilizador_software;
				this.Carregar_ocs(ref comboBox, "select distinct USERID from ocsweb.hardware", "utilizador_software");
				this.Cb_utilizador_software = comboBox;
				this.Cb_departamento_software.Items.Clear();
				this.Cb_departamento_software.Enabled = false;
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000642BA File Offset: 0x000624BA
		private void Tb_utilizador_software_mouseclick(object sender, EventArgs e)
		{
			this.Tb_utilizador_software.Clear();
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x000642CC File Offset: 0x000624CC
		private void Cb_departamento_software_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_utilizador_software.Enabled = false;
			this.Ckb_novo_utilizador_software.Enabled = false;
			this.Tb_utilizador_software.Enabled = false;
			DataSet ds = new DataSet();
			string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject("select empresa from grupos where departamento ='", this.Cb_departamento_software.SelectedItem), "'"));
			ds = acesso_bd.obter_dados(sql, "material");
			this.Tb_empresa_software.Text = ds.Tables[0].Rows[0][0].ToString();
			this.Cb_fornecedor_software.Enabled = true;
			this.Cb_fornecedor_software.Items.Clear();
			ComboBox cb_fornecedor_software = this.Cb_fornecedor_software;
			this.Carregar(ref cb_fornecedor_software, "select distinct fornecedor from fornecedor", "fornecedor");
			this.Cb_fornecedor_software = cb_fornecedor_software;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000643A8 File Offset: 0x000625A8
		private void Cb_fornecedor_software_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_departamento_software.Enabled = false;
			this.Tb_empresa_software.Enabled = false;
			this.Tb_factura_software.Enabled = true;
			this.Nud_software.Enabled = true;
			this.InserirSoftware.Enabled = true;
			this.Ckb_compra_software.Enabled = true;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00064404 File Offset: 0x00062604
		private void Ckb_compra_software_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_compra_software.Checked;
			if (@checked)
			{
				this.Dtpicker_compra_software.Enabled = true;
			}
			else
			{
				this.Dtpicker_compra_software.Enabled = false;
				this.Dtpicker_compra_software.Value = DateTime.Today;
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00064454 File Offset: 0x00062654
		private void InserirSoftwareSimliar_Click(object sender, EventArgs e)
		{
			bool flag = DateTime.Compare(this.Dtpicker_compra_software.Value.Date, DateTime.Today) > 0;
			if (flag)
			{
				Interaction.MsgBox("Não pode introduzir material novo com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
				this.Dtpicker_compra_software.Select();
			}
			else
			{
				DataSet ds = new DataSet();
				bool @checked = this.Ckb_novo_utilizador_software.Checked;
				string utilizador;
				if (@checked)
				{
					utilizador = this.Tb_utilizador_software.Text;
				}
				else
				{
					utilizador = this.Cb_utilizador_software.Text;
				}
				string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
				{
					"insert into registo_software (tipo_software,sn_software,utilizador_software,departamento_software,empresa_software,fornecedor_software,factura_software,data_compra_software,atu,data_hora) values ('",
					this.Cb_tipo_software.Text,
					"','",
					this.Tb_sn_software.Text,
					"','",
					utilizador,
					"','",
					this.Cb_departamento_software.Text,
					"','",
					this.Tb_empresa_software.Text,
					"','",
					this.Cb_fornecedor_software.Text,
					"','",
					this.Tb_factura_software.Text,
					"','",
					this.Dtpicker_compra_software.Value.ToString("yyyy-MM-dd HH:mm:ss"),
					"','"
				}), this.atu_login), "','"), DateAndTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
				acesso_bd.inserir_dados(sql, "registo_software");
			}
			this.Nud_software.Minimum = 0m;
			string num = this.Nud_software.Text;
			string subtra = Conversions.ToString(Conversions.ToDouble(num) - 1.0);
			this.Nud_software.Value = Conversions.ToDecimal(subtra);
			this.Bloquear_similar();
			this.Tb_sn_software.Clear();
			this.Tb_sn_software.Enabled = true;
			this.Tb_sn_software.Focus();
			this.Nud_software.Enabled = false;
			bool flag2 = Conversions.ToDouble(subtra) == 0.0;
			if (flag2)
			{
				base.Close();
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00064698 File Offset: 0x00062898
		private void Bloquear_similar()
		{
			this.Cb_tipo_software.Enabled = false;
			this.Tb_sn_software.Enabled = false;
			this.Cb_utilizador_software.Enabled = false;
			this.Tb_utilizador_software.Enabled = false;
			this.Ckb_novo_utilizador_software.Enabled = false;
			this.Cb_departamento_software.Enabled = false;
			this.Tb_empresa_software.Enabled = false;
			this.Cb_fornecedor_software.Enabled = false;
			this.Tb_factura_software.Enabled = false;
			this.Dtpicker_compra_software.Enabled = false;
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00064728 File Offset: 0x00062928
		private void Nud_software_TextChanged(object sender, EventArgs e)
		{
			string num = this.Nud_software.Text;
			bool flag = Operators.CompareString(num, "", false) == 0;
			if (flag)
			{
				this.Nud_software.Text = "1";
				this.InserirSoftware.Focus();
			}
			else
			{
				bool flag2 = Conversions.ToDouble(num) > 1.0;
				if (flag2)
				{
					this.InserirSoftwareSimilar.Enabled = true;
					this.InserirSoftware.Enabled = false;
				}
				else
				{
					this.InserirSoftwareSimilar.Enabled = false;
					this.InserirSoftware.Enabled = true;
				}
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000647C5 File Offset: 0x000629C5
		private void Nud_software_ValueChanged(object sender, EventArgs e)
		{
			this.Nud_software.Select(0, this.Nud_software.Text.Length);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x000647E8 File Offset: 0x000629E8
		private void InserirSoftware_Click(object sender, EventArgs e)
		{
			bool flag = DateTime.Compare(this.Dtpicker_compra_software.Value.Date, DateTime.Today) > 0;
			if (flag)
			{
				Interaction.MsgBox("Não pode introduzir material novo com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
				this.Dtpicker_compra_software.Select();
			}
			else
			{
				DataSet ds = new DataSet();
				bool @checked = this.Ckb_novo_utilizador_software.Checked;
				string utilizador;
				if (@checked)
				{
					utilizador = this.Tb_utilizador_software.Text;
				}
				else
				{
					utilizador = this.Cb_utilizador_software.Text;
				}
				string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
				{
					"insert into registo_software (tipo_software,sn_software,utilizador_software,departamento_software,empresa_software,fornecedor_software,factura_software,data_compra_software,atu,data_hora) values ('",
					this.Cb_tipo_software.Text,
					"','",
					this.Tb_sn_software.Text,
					"','",
					utilizador,
					"','",
					this.Cb_departamento_software.Text,
					"','",
					this.Tb_empresa_software.Text,
					"','",
					this.Cb_fornecedor_software.Text,
					"','",
					this.Tb_factura_software.Text,
					"','",
					this.Dtpicker_compra_software.Value.ToString("yyyy-MM-dd HH:mm:ss"),
					"','"
				}), this.atu_login), "','"), DateAndTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
				acesso_bd.inserir_logs(sql, "registo_software");
				this.software_so = true;
				this.vai_software = true;
				this.Comentario();
				this.Limpar_software();
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000649A6 File Offset: 0x00062BA6
		private void Fechar()
		{
			MyProject.Forms.Menu_app.EntradaDeSoftwareToolStripMenuItem.Enabled = true;
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x000649C0 File Offset: 0x00062BC0
		public void Comentario()
		{
			bool flag = MessageBox.Show("Deseja inserir comentários nesta entrada?", "Opcional", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
			if (flag)
			{
				base.Enabled = false;
				MyProject.Forms.Computadores_observ.ShowDialog();
			}
		}

		// Token: 0x0400048F RID: 1167
		private object atu_login;

		// Token: 0x04000490 RID: 1168
		public bool software_so;

		// Token: 0x04000491 RID: 1169
		public bool vai_software;
	}
}
