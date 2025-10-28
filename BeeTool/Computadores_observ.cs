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

namespace BeeTool
{
	// Token: 0x0200000E RID: 14
	[DesignerGenerated]
	public partial class Computadores_observ : Form
	{
		// Token: 0x06000201 RID: 513 RVA: 0x00013270 File Offset: 0x00011470
		public Computadores_observ()
		{
			base.Load += this.Computadores_observ_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.vai_software = MyProject.Forms.Software.vai_software;
			this.ds = new DataSet();
			this.tipo_utilizador = MyProject.Forms.Login.tipo_utilizador;
			this.InitializeComponent();
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0001412B File Offset: 0x0001232B
		// (set) Token: 0x06000205 RID: 517 RVA: 0x00014138 File Offset: 0x00012338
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

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0001417B File Offset: 0x0001237B
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00014185 File Offset: 0x00012385
		internal virtual Label Lb_departamento_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0001418E File Offset: 0x0001238E
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00014198 File Offset: 0x00012398
		internal virtual Label Lb_utilizador_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000141A1 File Offset: 0x000123A1
		// (set) Token: 0x0600020B RID: 523 RVA: 0x000141AC File Offset: 0x000123AC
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
				EventHandler value3 = new EventHandler(this.Cb_marca_gotfocus);
				ComboBox cb_marca = this._Cb_marca;
				if (cb_marca != null)
				{
					cb_marca.SelectedIndexChanged -= value2;
					cb_marca.GotFocus -= value3;
				}
				this._Cb_marca = value;
				cb_marca = this._Cb_marca;
				if (cb_marca != null)
				{
					cb_marca.SelectedIndexChanged += value2;
					cb_marca.GotFocus += value3;
				}
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0001420A File Offset: 0x0001240A
		// (set) Token: 0x0600020D RID: 525 RVA: 0x00014214 File Offset: 0x00012414
		internal virtual Label Lb_marca_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0001421D File Offset: 0x0001241D
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00014227 File Offset: 0x00012427
		internal virtual Label Lb_sn_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00014230 File Offset: 0x00012430
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0001423C File Offset: 0x0001243C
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0001427F File Offset: 0x0001247F
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0001428C File Offset: 0x0001248C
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
				EventHandler value2 = new EventHandler(this.Cb_modelo_SelectedIndexChanged);
				EventHandler value3 = new EventHandler(this.Cb_modelo_gotfocus);
				ComboBox cb_modelo = this._Cb_modelo;
				if (cb_modelo != null)
				{
					cb_modelo.SelectedIndexChanged -= value2;
					cb_modelo.GotFocus -= value3;
				}
				this._Cb_modelo = value;
				cb_modelo = this._Cb_modelo;
				if (cb_modelo != null)
				{
					cb_modelo.SelectedIndexChanged += value2;
					cb_modelo.GotFocus += value3;
				}
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000214 RID: 532 RVA: 0x000142EA File Offset: 0x000124EA
		// (set) Token: 0x06000215 RID: 533 RVA: 0x000142F4 File Offset: 0x000124F4
		internal virtual Label Lb_modelo_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000216 RID: 534 RVA: 0x000142FD File Offset: 0x000124FD
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00014307 File Offset: 0x00012507
		internal virtual GroupBox Gb_Pesquisa { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00014310 File Offset: 0x00012510
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0001431C File Offset: 0x0001251C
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

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0001435F File Offset: 0x0001255F
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00014369 File Offset: 0x00012569
		internal virtual TextBox Tb_coment { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00014372 File Offset: 0x00012572
		// (set) Token: 0x0600021D RID: 541 RVA: 0x0001437C File Offset: 0x0001257C
		internal virtual ComboBox Cb_utilizador
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_utilizador;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_utilizador_TextChanged);
				EventHandler value3 = new EventHandler(this.Cb_utilizador_gotfocus);
				ComboBox cb_utilizador = this._Cb_utilizador;
				if (cb_utilizador != null)
				{
					cb_utilizador.SelectedIndexChanged -= value2;
					cb_utilizador.GotFocus -= value3;
				}
				this._Cb_utilizador = value;
				cb_utilizador = this._Cb_utilizador;
				if (cb_utilizador != null)
				{
					cb_utilizador.SelectedIndexChanged += value2;
					cb_utilizador.GotFocus += value3;
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600021E RID: 542 RVA: 0x000143DA File Offset: 0x000125DA
		// (set) Token: 0x0600021F RID: 543 RVA: 0x000143E4 File Offset: 0x000125E4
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

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00014427 File Offset: 0x00012627
		// (set) Token: 0x06000221 RID: 545 RVA: 0x00014431 File Offset: 0x00012631
		internal virtual ComboBox Cb_departamento { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0001443A File Offset: 0x0001263A
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00014444 File Offset: 0x00012644
		internal virtual Button Limpar_coment
		{
			[CompilerGenerated]
			get
			{
				return this._Limpar_coment;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Limpar_coment_Click);
				Button limpar_coment = this._Limpar_coment;
				if (limpar_coment != null)
				{
					limpar_coment.Click -= value2;
				}
				this._Limpar_coment = value;
				limpar_coment = this._Limpar_coment;
				if (limpar_coment != null)
				{
					limpar_coment.Click += value2;
				}
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00014488 File Offset: 0x00012688
		private void Computadores_observ_Load(object sender, EventArgs e)
		{
			base.Height = 206;
			this.Tb_coment.Select();
			base.CenterToScreen();
			bool flag = Operators.ConditionalCompareObjectEqual(this.vai_software, true, false);
			if (flag)
			{
				this.Vem_software();
			}
			else
			{
				this.Vem_computadores();
			}
			this.Carregar_comboboxs();
		}

		// Token: 0x06000225 RID: 549 RVA: 0x000144E8 File Offset: 0x000126E8
		public void Vem_computadores()
		{
			this.sql = "select idreg_computadores, licenca_office from registo_computadores order by idreg_computadores desc limit 1";
			this.ds = acesso_bd.obter_dados(this.sql, "registo_computadores");
			this.idreg_computadores = this.ds.Tables["registo_computadores"].Rows[0]["idreg_computadores"].ToString();
			this.licenca_office = this.ds.Tables["registo_computadores"].Rows[0]["licenca_office"].ToString().ToUpper();
			bool pc_so = MyProject.Forms.Computadores.pc_so;
			bool flag = pc_so;
			if (flag)
			{
				bool flag2 = Operators.CompareString(this.licenca_office, "", false) == 0;
				if (flag2)
				{
					this.Tb_coment.Clear();
					this.Tb_coment.Select(this.Tb_coment.Text.Length, 0);
				}
				else
				{
					this.Tb_coment.Text = (("Remover o " + this.licenca_office + " no Pc abaixo descrito, o qual deverá ficar sem Office,\r\n e instalá-lo no novo PC.\r\n") ?? "");
					this.Tb_coment.Select(this.Tb_coment.Text.Length, 0);
				}
			}
			else
			{
				this.Tb_coment.Text = "- Instalar o material no Pc abaixo descrito:\r\n";
				this.Tb_coment.Select(this.Tb_coment.Text.Length, 0);
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00014660 File Offset: 0x00012860
		public void Vem_software()
		{
			this.sql = "select idsoftware from registo_software order by idsoftware desc limit 1";
			this.ds = acesso_bd.obter_dados(this.sql, "registo_software");
			this.idsoftware = this.ds.Tables["registo_software"].Rows[0]["idsoftware"].ToString();
			bool software_so = MyProject.Forms.Software.software_so;
			string tipo_software = Conversions.ToString(MyProject.Forms.Software.Cb_tipo_software.SelectedItem);
			bool flag = software_so;
			if (flag)
			{
				bool flag2 = LikeOperator.LikeString(tipo_software, "*Office*", CompareMethod.Binary);
				if (flag2)
				{
					this.Tb_coment.Clear();
					this.Tb_coment.Text = (("Instalar o " + tipo_software + " no Pc abaixo descrito, e remover o que estiver instalado.\r\n") ?? "");
					this.Tb_coment.Select(this.Tb_coment.Text.Length, 0);
				}
				else
				{
					this.Tb_coment.Clear();
					this.Tb_coment.Text = "Instalar o Software no Pc abaixo descrito.\r\n";
					this.Tb_coment.Select(this.Tb_coment.Text.Length, 0);
				}
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00014798 File Offset: 0x00012998
		public void Carregar(ref ComboBox obj_cb, string sql_select, string tabela)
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

		// Token: 0x06000228 RID: 552 RVA: 0x0001480C File Offset: 0x00012A0C
		private void Pesquisar_Click(object sender, EventArgs e)
		{
			bool flag = !this.Gb_Pesquisa.Visible;
			if (flag)
			{
				base.Height = 540;
				this.Gb_Pesquisa.Visible = true;
				this.DataGridView1.Visible = true;
				this.Pesquisa();
			}
			else
			{
				this.Gb_Pesquisa.Visible = false;
				this.DataGridView1.Visible = false;
				base.Height = 206;
				this.Limpar_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00014896 File Offset: 0x00012A96
		private void Limpar_Click(object sender, EventArgs e)
		{
			this.Carregar_comboboxs();
			this.Pesquisa();
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000148A7 File Offset: 0x00012AA7
		private void Limpar_coment_Click(object sender, EventArgs e)
		{
			this.Tb_coment.Clear();
			this.Tb_coment.Select();
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000148C4 File Offset: 0x00012AC4
		public void Carregar_comboboxs()
		{
			this.Cb_utilizador.Items.Clear();
			ComboBox comboBox = this.Cb_utilizador;
			this.Carregar(ref comboBox, "select distinct userid, fields_3 from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id where fields_3 =\"Alcanena\" order by userid asc", "userid");
			this.Cb_utilizador = comboBox;
			this.Cb_departamento.Items.Clear();
			this.Cb_departamento.Items.Insert(0, "");
			comboBox = this.Cb_departamento;
			this.Carregar(ref comboBox, "select distinct tag from accountinfo where fields_3=\"Alcanena\" order by tag asc", "tag");
			this.Cb_departamento = comboBox;
			this.Cb_marca.Items.Clear();
			comboBox = this.Cb_marca;
			this.Carregar(ref comboBox, "select distinct smanufacturer from ocsweb.bios Join ocsweb.accountinfo tab_accountinfo on tab_accountinfo.hardware_id=bios.hardware_id where fields_3=\"Alcanena\" order by smanufacturer asc", "smanufacturer");
			this.Cb_marca = comboBox;
			this.Cb_modelo.Items.Clear();
			comboBox = this.Cb_modelo;
			this.Carregar(ref comboBox, "select distinct smodel from ocsweb.bios Join ocsweb.accountinfo tab_accountinfo on tab_accountinfo.hardware_id=bios.hardware_id where fields_3=\"Alcanena\" order by smodel asc", "smodel");
			this.Cb_modelo = comboBox;
			this.Tb_sn.Clear();
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000149C4 File Offset: 0x00012BC4
		public void Pesquisa()
		{
			DataSet ds = new DataSet();
			string sql_select = "select distinct userid, tag, fields_3, smanufacturer, smodel, ssn, id from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo join ocsweb.bios on tab_hardware.id=tab_accountinfo.hardware_id  and tab_accountinfo.hardware_id=bios.hardware_id where fields_3=\"Alcanena\"";
			ds = acesso_bd.obter_dados_ocs(sql_select, "registo_computadores");
			DataView dsView = new DataView();
			BindingSource bs = new BindingSource();
			dsView = ds.Tables[0].DefaultView;
			bs.DataSource = dsView;
			bs.Filter = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(" smanufacturer like '%", this.Cb_marca.SelectedItem), "%' and smodel like '%"), this.Cb_modelo.SelectedItem), "%' and ssn LIKE '%"), this.Tb_sn.Text), "%' and userid LIKE '%"), this.Cb_utilizador.Text), "%'and tag like '%"), this.Cb_departamento.SelectedItem), "%'"));
			this.DataGridView1.DataSource = bs;
			this.DataGridView1.Columns["userid"].HeaderText = "Utilizador";
			this.DataGridView1.Columns["tag"].HeaderText = "Departamento";
			this.DataGridView1.Columns["fields_3"].Visible = false;
			this.DataGridView1.Columns["smanufacturer"].HeaderText = "Marca";
			this.DataGridView1.Columns["smodel"].HeaderText = "Modelo";
			this.DataGridView1.Columns["ssn"].HeaderText = "S/N";
			this.DataGridView1.Columns["id"].Visible = false;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00014B88 File Offset: 0x00012D88
		private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			string texto = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("\r\n", this.DataGridView1.CurrentRow.Cells["smanufacturer"].Value), " - "), this.DataGridView1.CurrentRow.Cells["smodel"].Value), " \\ Nº Serie:"), Operators.AddObject(this.DataGridView1.CurrentRow.Cells["ssn"].Value, "")));
			this.Tb_coment.Paste(texto);
			this.id = Conversions.ToString(this.DataGridView1.CurrentRow.Cells[6].Value);
			string texto2 = ("\r\nhttp://172.16.43.20/ocsreports/index.php?function=computer&head=1&systemid=" + this.id + "\r\n") ?? "";
			this.Tb_coment.Paste(texto2);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00014C8A File Offset: 0x00012E8A
		private void Cb_marca_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Pesquisa();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00014C94 File Offset: 0x00012E94
		private void Cb_marca_gotfocus(object sender, EventArgs e)
		{
			this.Cb_marca.Items.Clear();
			ComboBox cb_marca = this.Cb_marca;
			this.Carregar(ref cb_marca, Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("select distinct smanufacturer from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo join ocsweb.bios on tab_hardware.id=tab_accountinfo.hardware_id  and tab_accountinfo.hardware_id=bios.hardware_id where fields_3=\"Alcanena\" and smodel like '%", this.Cb_modelo.SelectedItem), "%' and ssn LIKE '%"), this.Tb_sn.Text), "%' and userid LIKE '%"), this.Cb_utilizador.Text), "%'and tag like '%"), this.Cb_departamento.SelectedItem), "%' order by smanufacturer asc")), "smanufacturer");
			this.Cb_marca = cb_marca;
			this.Cb_marca.Refresh();
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00014C8A File Offset: 0x00012E8A
		private void Cb_modelo_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Pesquisa();
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00014D50 File Offset: 0x00012F50
		private void Cb_modelo_gotfocus(object sender, EventArgs e)
		{
			this.Cb_modelo.Items.Clear();
			ComboBox cb_modelo = this.Cb_modelo;
			this.Carregar(ref cb_modelo, Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("select distinct smodel from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo join ocsweb.bios on tab_hardware.id=tab_accountinfo.hardware_id  and tab_accountinfo.hardware_id=bios.hardware_id where fields_3=\"Alcanena\" and smanufacturer like '%", this.Cb_marca.SelectedItem), "%' and ssn LIKE '%"), this.Tb_sn.Text), "%' and userid LIKE '%"), this.Cb_utilizador.Text), "%'and tag like '%"), this.Cb_departamento.SelectedItem), "%' order by smodel asc")), "smodel");
			this.Cb_modelo = cb_modelo;
			this.Cb_modelo.Refresh();
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00014C8A File Offset: 0x00012E8A
		private void Tb_sn_TextChanged(object sender, EventArgs e)
		{
			this.Pesquisa();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00014C8A File Offset: 0x00012E8A
		private void Cb_utilizador_TextChanged(object sender, EventArgs e)
		{
			this.Pesquisa();
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00014E0C File Offset: 0x0001300C
		private void Cb_utilizador_gotfocus(object sender, EventArgs e)
		{
			this.Cb_utilizador.Items.Clear();
			ComboBox cb_utilizador = this.Cb_utilizador;
			this.Carregar(ref cb_utilizador, Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("select distinct userid from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo join ocsweb.bios on tab_hardware.id=tab_accountinfo.hardware_id  and tab_accountinfo.hardware_id=bios.hardware_id where fields_3=\"Alcanena\" and smodel like '%", this.Cb_modelo.SelectedItem), "%' and smanufacturer like '%"), this.Cb_marca.SelectedItem), "%' and ssn LIKE '%"), this.Tb_sn.Text), "%' and tag like '%"), this.Cb_departamento.SelectedItem), "%' order by userid asc")), "userid");
			this.Cb_utilizador = cb_utilizador;
			this.Cb_utilizador.Refresh();
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00014C8A File Offset: 0x00012E8A
		private void Cb_departamento_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Pesquisa();
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00014EC8 File Offset: 0x000130C8
		private void Cb_departamento_gotfocus(object sender, EventArgs e)
		{
			this.Cb_departamento.Items.Clear();
			ComboBox cb_departamento = this.Cb_departamento;
			this.Carregar(ref cb_departamento, Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("select distinct tag from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo join ocsweb.bios on tab_hardware.id=tab_accountinfo.hardware_id  and tab_accountinfo.hardware_id=bios.hardware_id where fields_3=\"Alcanena\" and smanufacturer like '%", this.Cb_marca.SelectedItem), "%' and smodel like '%"), this.Cb_modelo.SelectedItem), "%'  and ssn LIKE '%"), this.Tb_sn.Text), "%' and userid LIKE '%"), this.Cb_utilizador.Text), "%' order by tag asc")), "tag");
			this.Cb_departamento = cb_departamento;
			this.Cb_departamento.Refresh();
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00014C8A File Offset: 0x00012E8A
		private void Cb_empresa_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Pesquisa();
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00014F84 File Offset: 0x00013184
		private void Fechar()
		{
			bool flag = Operators.CompareString(this.Tb_coment.Text, "", false) != 0;
			if (flag)
			{
				this.Gravar();
			}
			else
			{
				bool flag2 = MessageBox.Show("Não preencheu nenhum dado adicional ao comentário. Deseja sair mesmo assim?", "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
				if (flag2)
				{
					this.Gravar();
				}
				else
				{
					this.Gravar();
				}
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00014FE8 File Offset: 0x000131E8
		public void Gravar()
		{
			bool flag = Operators.ConditionalCompareObjectEqual(this.vai_software, true, false);
			if (flag)
			{
				this.sql = string.Concat(new string[]
				{
					"update registo_software set observacoes='",
					this.Tb_coment.Text,
					"' where idsoftware='",
					this.idsoftware,
					"'"
				});
				acesso_bd.inserir_logs(this.sql, "registo_software");
				MyProject.Forms.Software.Enabled = true;
			}
			else
			{
				this.sql = string.Concat(new string[]
				{
					"update registo_computadores set observacoes='",
					this.Tb_coment.Text,
					"' where idreg_computadores='",
					this.idreg_computadores,
					"'"
				});
				acesso_bd.inserir_logs(this.sql, "registo_computadores");
				MyProject.Forms.Computadores.Enabled = true;
			}
		}

		// Token: 0x040000BF RID: 191
		public string idreg_computadores;

		// Token: 0x040000C0 RID: 192
		public string idsoftware;

		// Token: 0x040000C1 RID: 193
		public string licenca_office;

		// Token: 0x040000C2 RID: 194
		public string tipo_software;

		// Token: 0x040000C3 RID: 195
		public object vai_software;

		// Token: 0x040000C4 RID: 196
		private DataSet ds;

		// Token: 0x040000C5 RID: 197
		private string sql;

		// Token: 0x040000C6 RID: 198
		public string id;

		// Token: 0x040000C7 RID: 199
		private object tipo_utilizador;
	}
}
