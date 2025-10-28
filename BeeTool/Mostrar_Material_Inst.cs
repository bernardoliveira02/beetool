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
	// Token: 0x0200001F RID: 31
	[DesignerGenerated]
	public partial class Mostrar_Material_Inst : Form
	{
		// Token: 0x06000898 RID: 2200 RVA: 0x0005BD90 File Offset: 0x00059F90
		public Mostrar_Material_Inst()
		{
			base.Load += this.Material_Instalar_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.InitializeComponent();
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x0005CB86 File Offset: 0x0005AD86
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x0005CB90 File Offset: 0x0005AD90
		internal virtual Button Instalado
		{
			[CompilerGenerated]
			get
			{
				return this._Instalado;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Instalado_Click);
				Button instalado = this._Instalado;
				if (instalado != null)
				{
					instalado.Click -= value2;
				}
				this._Instalado = value;
				instalado = this._Instalado;
				if (instalado != null)
				{
					instalado.Click += value2;
				}
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0005CBD3 File Offset: 0x0005ADD3
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x0005CBDD File Offset: 0x0005ADDD
		internal virtual GroupBox gb_Ut_Emp_Dep { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0005CBE6 File Offset: 0x0005ADE6
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x0005CBF0 File Offset: 0x0005ADF0
		internal virtual Label Lb_empresa { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0005CBF9 File Offset: 0x0005ADF9
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x0005CC03 File Offset: 0x0005AE03
		internal virtual Label Lb_departamento { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x0005CC0C File Offset: 0x0005AE0C
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x0005CC16 File Offset: 0x0005AE16
		internal virtual Label Lb_Utilizador { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0005CC1F File Offset: 0x0005AE1F
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x0005CC29 File Offset: 0x0005AE29
		internal virtual Label Lb_tipo_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x0005CC32 File Offset: 0x0005AE32
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x0005CC3C File Offset: 0x0005AE3C
		internal virtual Label Lb_marca_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x0005CC45 File Offset: 0x0005AE45
		// (set) Token: 0x060008AA RID: 2218 RVA: 0x0005CC4F File Offset: 0x0005AE4F
		internal virtual Label Lb_modelo_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x0005CC58 File Offset: 0x0005AE58
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x0005CC62 File Offset: 0x0005AE62
		internal virtual Label Lb_sn_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0005CC6B File Offset: 0x0005AE6B
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x0005CC75 File Offset: 0x0005AE75
		internal virtual GroupBox gb_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0005CC7E File Offset: 0x0005AE7E
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x0005CC88 File Offset: 0x0005AE88
		internal virtual Label Lb_marca_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0005CC91 File Offset: 0x0005AE91
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x0005CC9B File Offset: 0x0005AE9B
		internal virtual Label Lb_modelo_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0005CCA4 File Offset: 0x0005AEA4
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x0005CCAE File Offset: 0x0005AEAE
		internal virtual Label Lb_sn_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x0005CCB7 File Offset: 0x0005AEB7
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0005CCC1 File Offset: 0x0005AEC1
		internal virtual GroupBox GB_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x0005CCCA File Offset: 0x0005AECA
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x0005CCD4 File Offset: 0x0005AED4
		internal virtual Label Lb_office { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x0005CCDD File Offset: 0x0005AEDD
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x0005CCE7 File Offset: 0x0005AEE7
		internal virtual GroupBox GB_office { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0005CCF0 File Offset: 0x0005AEF0
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x0005CCFA File Offset: 0x0005AEFA
		internal virtual Label Lb_tipo_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0005CD03 File Offset: 0x0005AF03
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x0005CD0D File Offset: 0x0005AF0D
		internal virtual Label Lb_sn_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0005CD16 File Offset: 0x0005AF16
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0005CD20 File Offset: 0x0005AF20
		internal virtual GroupBox GB_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x060008C1 RID: 2241 RVA: 0x0005CD29 File Offset: 0x0005AF29
		private void Material_Instalar_Load(object sender, EventArgs e)
		{
			this.preencher();
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0005CD34 File Offset: 0x0005AF34
		private void preencher()
		{
			DataSet ds = new DataSet();
			string sql_select = "select * from instalar_material where instalar_material.idinstalar_material='" + this.idinstalar_material + "'";
			ds = acesso_bd.obter_dados(sql_select, "instalar_material");
			bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0][1]));
			if (flag)
			{
				this.preencher_software();
			}
			else
			{
				this.preencher_pc();
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0005CDA8 File Offset: 0x0005AFA8
		private void preencher_software()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_software.*, instalar_material.atu atu_inst, instalar_material.data_hora data_hora_inst, instalar_material.idinstalar_material  from instalar_material inner join registo_software on instalar_material.idsoftware = registo_software.idsoftware where instalar_material.idinstalar_material='" + this.idinstalar_material + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			this.Lb_Utilizador.Text = ds.Tables[0].Rows[0]["utilizador_software"].ToString();
			this.Lb_departamento.Text = ds.Tables[0].Rows[0]["departamento_software"].ToString();
			this.Lb_empresa.Text = ds.Tables[0].Rows[0]["empresa_software"].ToString();
			this.gb_pc.Visible = false;
			this.GB_monitor.Visible = false;
			this.GB_perifericos.Visible = false;
			this.GB_office.Location = new Point(17, 147);
			this.Lb_office.Text = ds.Tables[0].Rows[0]["tipo_software"].ToString();
			base.Height = 240;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0005CEF4 File Offset: 0x0005B0F4
		private void preencher_pc()
		{
			DataSet ds = new DataSet();
			string sql_select = "select instalar_material.instalado, registo_computadores.*, instalar_material.atu atu_inst, instalar_material.data_hora data_hora_inst, instalar_material.idinstalar_material  from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores where instalar_material.idinstalar_material='" + this.idinstalar_material + "'";
			ds = acesso_bd.obter_dados(sql_select, "registo_computadores");
			string instalado = ds.Tables[0].Rows[0]["instalado"].ToString();
			bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["utilizador_pc"])) & Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["utilizador_perifericos"]));
			if (flag)
			{
				this.Lb_Utilizador.Text = ds.Tables[0].Rows[0]["utilizador_monitor"].ToString();
				this.Lb_departamento.Text = ds.Tables[0].Rows[0]["departamento_monitor"].ToString();
				this.Lb_empresa.Text = ds.Tables[0].Rows[0]["empresa_monitor"].ToString();
			}
			bool flag2 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["utilizador_pc"])) & Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["utilizador_monitor"]));
			if (flag2)
			{
				this.Lb_Utilizador.Text = ds.Tables[0].Rows[0]["utilizador_perifericos"].ToString();
				this.Lb_departamento.Text = ds.Tables[0].Rows[0]["departamento_perifericos"].ToString();
				this.Lb_empresa.Text = ds.Tables[0].Rows[0]["empresa_perifericos"].ToString();
			}
			bool flag3 = Operators.CompareString(ds.Tables[0].Rows[0]["utilizador_pc"].ToString(), "", false) != 0;
			if (flag3)
			{
				this.Lb_Utilizador.Text = ds.Tables[0].Rows[0]["utilizador_pc"].ToString();
				this.Lb_departamento.Text = ds.Tables[0].Rows[0]["departamento_pc"].ToString();
				this.Lb_empresa.Text = ds.Tables[0].Rows[0]["empresa_pc"].ToString();
			}
			this.Lb_tipo_pc.Text = ds.Tables[0].Rows[0]["tipo_computador"].ToString();
			this.Lb_marca_pc.Text = ds.Tables[0].Rows[0]["marca_pc"].ToString();
			this.Lb_modelo_pc.Text = ds.Tables[0].Rows[0]["modelo_pc"].ToString();
			this.Lb_sn_pc.Text = ds.Tables[0].Rows[0]["sn_pc"].ToString();
			bool flag4 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["tipo_computador"]));
			if (flag4)
			{
				this.gb_pc.Visible = false;
				this.GB_office.Visible = false;
				bool flag5 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["marca_monitor"]));
				if (flag5)
				{
					this.GB_monitor.Visible = false;
				}
				else
				{
					this.GB_monitor.Location = new Point(17, 147);
					base.Height = 265;
				}
				bool flag6 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["tipo_perifericos"]));
				if (flag6)
				{
					this.GB_perifericos.Visible = false;
				}
				else
				{
					this.GB_perifericos.Location = new Point(17, 147);
					base.Height = 260;
				}
			}
			else
			{
				bool flag7 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["marca_monitor"]));
				if (flag7)
				{
					this.GB_monitor.Visible = false;
					base.Height = 440;
					bool flag8 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["tipo_perifericos"]));
					if (flag8)
					{
						this.GB_perifericos.Visible = false;
						base.Height = 356;
						bool flag9 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["licenca_office"]));
						if (flag9)
						{
							this.GB_office.Visible = false;
							base.Height = 305;
						}
						else
						{
							this.GB_office.Location = new Point(17, 268);
							base.Height = 355;
						}
					}
					else
					{
						this.GB_perifericos.Location = new Point(17, 268);
						base.Height = 380;
						bool flag10 = !Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["licenca_office"]));
						if (flag10)
						{
							this.GB_office.Location = new Point(17, 347);
							base.Height = 435;
						}
					}
				}
				else
				{
					bool flag11 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["tipo_perifericos"]));
					if (flag11)
					{
						this.GB_perifericos.Visible = false;
						base.Height = 385;
						bool flag12 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["licenca_office"]));
						if (flag12)
						{
							this.GB_office.Visible = false;
							base.Height = 385;
						}
						else
						{
							this.GB_office.Location = new Point(17, 347);
							base.Height = 435;
						}
					}
					else
					{
						bool flag13 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables[0].Rows[0]["licenca_office"]));
						if (flag13)
						{
							this.GB_office.Visible = false;
							base.Height = 465;
						}
					}
				}
			}
			this.Lb_marca_monitor.Text = ds.Tables[0].Rows[0]["marca_monitor"].ToString();
			this.Lb_modelo_monitor.Text = ds.Tables[0].Rows[0]["modelo_monitor"].ToString();
			this.Lb_sn_monitor.Text = ds.Tables[0].Rows[0]["sn_monitor"].ToString();
			this.Lb_tipo_perifericos.Text = ds.Tables[0].Rows[0]["tipo_perifericos"].ToString();
			this.Lb_sn_perifericos.Text = ds.Tables[0].Rows[0]["sn_perifericos"].ToString();
			this.Lb_office.Text = ds.Tables[0].Rows[0]["licenca_office"].ToString();
			bool flag14 = Operators.CompareString(instalado, "1", false) == 0;
			if (flag14)
			{
				string atu = ds.Tables[0].Rows[0]["atu_inst"].ToString();
				string data_hora = ds.Tables[0].Rows[0]["data_hora_inst"].ToString();
				this.Text = (("Instalado a: " + data_hora + "      Por: " + atu) ?? "");
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0005D864 File Offset: 0x0005BA64
		private void Instalado_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("Deseja mudar o estado do material visualizado para instalado?", "Instalado", MessageBoxButtons.YesNo) == DialogResult.Yes;
			if (flag)
			{
				DataSet ds = new DataSet();
				string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update instalar_material set instalado='1', atu ='", this.atu_login), "', data_hora='"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "' where idinstalar_material ='"), this.idinstalar_material), "'"));
				acesso_bd.inserir_logs(sql, "instalar_material");
				MyProject.Forms.Material_Instalar.Enabled = true;
				MyProject.Forms.Material_Instalar.Actualizar_porinstalar();
				base.Close();
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0005D91E File Offset: 0x0005BB1E
		private void fechar()
		{
			MyProject.Forms.Material_Instalar.Enabled = true;
		}

		// Token: 0x0400042D RID: 1069
		public object atu_login;

		// Token: 0x0400042E RID: 1070
		public string idinstalar_material;
	}
}
