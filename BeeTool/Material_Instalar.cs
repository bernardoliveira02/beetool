using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x0200001B RID: 27
	[DesignerGenerated]
	public partial class Material_Instalar : Form
	{
		// Token: 0x0600078C RID: 1932 RVA: 0x00054770 File Offset: 0x00052970
		public Material_Instalar()
		{
			base.Load += this.Material_Instalar_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.sqlstr = "select instalar_material.instalado, registo_computadores.*, instalar_material.idinstalar_material from instalar_material inner join registo_computadores on instalar_material.idreg_computadores = registo_computadores.idreg_computadores";
			this.sqlstr_software = "select instalar_material.instalado, registo_software.*, instalar_material.idinstalar_material from instalar_material inner join registo_software on instalar_material.idsoftware = registo_software.idsoftware";
			this.InitializeComponent();
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00054B4C File Offset: 0x00052D4C
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x00054B58 File Offset: 0x00052D58
		internal virtual ListBox ListBox1
		{
			[CompilerGenerated]
			get
			{
				return this._ListBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.ListBox1_SelectedIndexChanged);
				ListBox listBox = this._ListBox1;
				if (listBox != null)
				{
					listBox.MouseDoubleClick -= value2;
				}
				this._ListBox1 = value;
				listBox = this._ListBox1;
				if (listBox != null)
				{
					listBox.MouseDoubleClick += value2;
				}
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00054B9B File Offset: 0x00052D9B
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00054BA5 File Offset: 0x00052DA5
		internal virtual Label Lb_material { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00054BAE File Offset: 0x00052DAE
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x00054BB8 File Offset: 0x00052DB8
		internal virtual ComboBox Cb_material
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_material;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_material_SelectedIndexChanged);
				ComboBox cb_material = this._Cb_material;
				if (cb_material != null)
				{
					cb_material.SelectedIndexChanged -= value2;
				}
				this._Cb_material = value;
				cb_material = this._Cb_material;
				if (cb_material != null)
				{
					cb_material.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00054BFB File Offset: 0x00052DFB
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00054C05 File Offset: 0x00052E05
		internal virtual ListBox ListBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06000797 RID: 1943 RVA: 0x00054C0E File Offset: 0x00052E0E
		private void Material_Instalar_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.MaterialToolStripMenuItem1.Enabled = false;
			this.Actualizar_porinstalar();
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00054C30 File Offset: 0x00052E30
		public void Actualizar_porinstalar()
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(this.sqlstr + " where instalado=0 order by data_hora desc", "registo_computadores");
			this.Cb_material.SelectedIndex = 0;
			this.ListBox1.Items.Clear();
			this.ListBox2.Items.Clear();
			checked
			{
				int num = ds.Tables["registo_computadores"].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					bool flag = Operators.CompareString(ds.Tables["registo_computadores"].Rows[i]["tipo_computador"].ToString(), "", false) == 0 & Operators.CompareString(ds.Tables["registo_computadores"].Rows[i]["tipo_perifericos"].ToString(), "", false) == 0;
					if (flag)
					{
						this.ListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["registo_computadores"].Rows[i]["marca_monitor"], "_"), ds.Tables["registo_computadores"].Rows[i]["modelo_monitor"]), "_"), ds.Tables["registo_computadores"].Rows[i]["utilizador_monitor"]), "_"), ds.Tables["registo_computadores"].Rows[i]["departamento_monitor"]));
						this.ListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["registo_computadores"].Rows[i]["idinstalar_material"]));
					}
					else
					{
						bool flag2 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[i][2].ToString(), "", false) == 0 & Operators.CompareString(ds.Tables[0].Rows[i][15].ToString(), "", false) == 0;
						if (flag2)
						{
							this.ListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["registo_computadores"].Rows[i]["tipo_perifericos"], "_"), ds.Tables["registo_computadores"].Rows[i]["utilizador_perifericos"]), "_"), ds.Tables["registo_computadores"].Rows[i]["departamento_perifericos"]));
							this.ListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["registo_computadores"].Rows[i]["idinstalar_material"]));
						}
						else
						{
							this.ListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["registo_computadores"].Rows[i]["marca_pc"], "_"), ds.Tables["registo_computadores"].Rows[i]["modelo_pc"]), "_"), ds.Tables["registo_computadores"].Rows[i]["utilizador_pc"]), "_"), ds.Tables["registo_computadores"].Rows[i]["departamento_pc"]));
							this.ListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["registo_computadores"].Rows[i]["idinstalar_material"]));
						}
					}
				}
				ds = acesso_bd.obter_dados(this.sqlstr_software + " where instalado=0 order by data_hora desc", "instalar_material");
				int num2 = ds.Tables["instalar_material"].Rows.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					this.ListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["instalar_material"].Rows[j]["tipo_software"], "_"), ds.Tables["instalar_material"].Rows[j]["utilizador_software"]), "_"), ds.Tables["instalar_material"].Rows[j]["departamento_software"]));
					this.ListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["instalar_material"].Rows[j]["idinstalar_material"]));
				}
			}
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000551D4 File Offset: 0x000533D4
		private void Actualizar_instalado()
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(this.sqlstr + " where instalado=1 order by data_hora desc", "registo_computadores");
			this.ListBox1.Items.Clear();
			this.ListBox2.Items.Clear();
			checked
			{
				int num = ds.Tables["registo_computadores"].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					bool flag = Operators.CompareString(ds.Tables["registo_computadores"].Rows[i]["tipo_computador"].ToString(), "", false) == 0 & Operators.CompareString(ds.Tables["registo_computadores"].Rows[i]["tipo_perifericos"].ToString(), "", false) == 0;
					if (flag)
					{
						this.ListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["registo_computadores"].Rows[i]["marca_monitor"], "_"), ds.Tables["registo_computadores"].Rows[i]["modelo_monitor"]), "_"), ds.Tables["registo_computadores"].Rows[i]["utilizador_monitor"]), "_"), ds.Tables["registo_computadores"].Rows[i]["departamento_monitor"]));
						this.ListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["registo_computadores"].Rows[i]["idinstalar_material"]));
					}
					else
					{
						bool flag2 = Operators.CompareString(ds.Tables["registo_computadores"].Rows[i][2].ToString(), "", false) == 0 & Operators.CompareString(ds.Tables[0].Rows[i][15].ToString(), "", false) == 0;
						if (flag2)
						{
							this.ListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["registo_computadores"].Rows[i]["tipo_perifericos"], "_"), ds.Tables["registo_computadores"].Rows[i]["utilizador_perifericos"]), "_"), ds.Tables["registo_computadores"].Rows[i]["departamento_perifericos"]));
							this.ListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["registo_computadores"].Rows[i]["idinstalar_material"]));
						}
						else
						{
							this.ListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["registo_computadores"].Rows[i]["marca_pc"], "_"), ds.Tables["registo_computadores"].Rows[i]["modelo_pc"]), "_"), ds.Tables["registo_computadores"].Rows[i]["utilizador_pc"]), "_"), ds.Tables["registo_computadores"].Rows[i]["departamento_pc"]));
							this.ListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["registo_computadores"].Rows[i]["idinstalar_material"]));
						}
					}
				}
				ds = acesso_bd.obter_dados(this.sqlstr_software + " where instalado=1 order by data_hora desc", "instalar_material");
				int num2 = ds.Tables["instalar_material"].Rows.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					this.ListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["instalar_material"].Rows[j]["tipo_software"], "_"), ds.Tables["instalar_material"].Rows[j]["utilizador_software"]), "_"), ds.Tables["instalar_material"].Rows[j]["departamento_software"]));
					this.ListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["instalar_material"].Rows[j]["idinstalar_material"]));
				}
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0005576C File Offset: 0x0005396C
		private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.Cb_material.Text, "Instalado", false) == 0;
			checked
			{
				if (flag)
				{
					bool flag2 = MessageBox.Show("Deseja ver o material instalado?", "Instalar", MessageBoxButtons.YesNo) == DialogResult.Yes;
					if (flag2)
					{
						int num = this.ListBox1.Items.Count - 1;
						for (int i = 0; i <= num; i++)
						{
							bool selected = this.ListBox1.GetSelected(i);
							if (selected)
							{
								List<Mostrar_Material_Inst> newForm = new List<Mostrar_Material_Inst>();
								newForm.Add(new Mostrar_Material_Inst());
								newForm[0].idinstalar_material = this.ListBox2.Items[i].ToString();
								newForm[0].Instalado.Visible = false;
								newForm[0].Show();
								base.Enabled = false;
							}
						}
					}
				}
				bool flag3 = Operators.CompareString(this.Cb_material.Text, "Por Instalar", false) == 0;
				if (flag3)
				{
					bool flag4 = MessageBox.Show("Deseja ver material para instalar?", "Instalar", MessageBoxButtons.YesNo) == DialogResult.Yes;
					if (flag4)
					{
						int num2 = this.ListBox1.Items.Count - 1;
						for (int j = 0; j <= num2; j++)
						{
							bool selected2 = this.ListBox1.GetSelected(j);
							if (selected2)
							{
								List<Mostrar_Material_Inst> newForm2 = new List<Mostrar_Material_Inst>();
								newForm2.Add(new Mostrar_Material_Inst());
								newForm2[0].idinstalar_material = this.ListBox2.Items[j].ToString();
								newForm2[0].Show();
								base.Enabled = false;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00055918 File Offset: 0x00053B18
		private void Cb_material_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.Cb_material.Text, "Instalado", false) == 0;
			if (flag)
			{
				this.Actualizar_instalado();
			}
			bool flag2 = Operators.CompareString(this.Cb_material.Text, "Por Instalar", false) == 0;
			if (flag2)
			{
				this.Actualizar_porinstalar();
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00055972 File Offset: 0x00053B72
		private void Fechar()
		{
			MyProject.Forms.Menu_app.MaterialToolStripMenuItem1.Enabled = true;
		}

		// Token: 0x040003AC RID: 940
		private object atu_login;

		// Token: 0x040003AD RID: 941
		private string sqlstr;

		// Token: 0x040003AE RID: 942
		private string sqlstr_software;
	}
}
