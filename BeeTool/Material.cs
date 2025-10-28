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
	// Token: 0x02000019 RID: 25
	[DesignerGenerated]
	public partial class Material : Form
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x00050C80 File Offset: 0x0004EE80
		public Material()
		{
			base.Load += this.Material_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.tipo_utilizador = MyProject.Forms.Login.tipo_utilizador;
			this.sqlstr = "select tipo_material, quantidade from material";
			this.sqlstr2 = "select tipo_material, quantidade, codigo, operacao, atu, data_hora from material_logs";
			this.sqlstr3 = "select tipo_material, quantidade, codigo, departamento, empresa, operacao, atu, data_hora from material_logs";
			this.InitializeComponent();
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00052540 File Offset: 0x00050740
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x0005254A File Offset: 0x0005074A
		protected virtual ComboBox ComboBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00052553 File Offset: 0x00050753
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x0005255D File Offset: 0x0005075D
		internal virtual GroupBox GroupBoxStock { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00052566 File Offset: 0x00050766
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x00052570 File Offset: 0x00050770
		internal virtual DataGridView DataGridView1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00052579 File Offset: 0x00050779
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x00052583 File Offset: 0x00050783
		internal virtual GroupBox GroupBoxEntrada { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0005258C File Offset: 0x0005078C
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x00052598 File Offset: 0x00050798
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

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x000525DB File Offset: 0x000507DB
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x000525E8 File Offset: 0x000507E8
		internal virtual Button InserirMaterial
		{
			[CompilerGenerated]
			get
			{
				return this._InserirMaterial;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirMaterial_Click);
				Button inserirMaterial = this._InserirMaterial;
				if (inserirMaterial != null)
				{
					inserirMaterial.Click -= value2;
				}
				this._InserirMaterial = value;
				inserirMaterial = this._InserirMaterial;
				if (inserirMaterial != null)
				{
					inserirMaterial.Click += value2;
				}
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0005262B File Offset: 0x0005082B
		// (set) Token: 0x06000730 RID: 1840 RVA: 0x00052635 File Offset: 0x00050835
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0005263E File Offset: 0x0005083E
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00052648 File Offset: 0x00050848
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x00052651 File Offset: 0x00050851
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x0005265C File Offset: 0x0005085C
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

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0005269F File Offset: 0x0005089F
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x000526A9 File Offset: 0x000508A9
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x000526B2 File Offset: 0x000508B2
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x000526BC File Offset: 0x000508BC
		internal virtual DateTimePicker DateTimePicker1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x000526C5 File Offset: 0x000508C5
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x000526CF File Offset: 0x000508CF
		internal virtual GroupBox GroupBoxSaida { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x000526D8 File Offset: 0x000508D8
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x000526E2 File Offset: 0x000508E2
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x000526EB File Offset: 0x000508EB
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x000526F5 File Offset: 0x000508F5
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x000526FE File Offset: 0x000508FE
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x00052708 File Offset: 0x00050908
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

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0005274B File Offset: 0x0005094B
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x00052758 File Offset: 0x00050958
		internal virtual Button RetirarMaterial
		{
			[CompilerGenerated]
			get
			{
				return this._RetirarMaterial;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.RetirarMaterial_Click);
				Button retirarMaterial = this._RetirarMaterial;
				if (retirarMaterial != null)
				{
					retirarMaterial.Click -= value2;
				}
				this._RetirarMaterial = value;
				retirarMaterial = this._RetirarMaterial;
				if (retirarMaterial != null)
				{
					retirarMaterial.Click += value2;
				}
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x0005279B File Offset: 0x0005099B
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x000527A8 File Offset: 0x000509A8
		protected virtual ComboBox ComboBox2
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ComboBox2_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox2;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= value2;
				}
				this._ComboBox2 = value;
				comboBox = this._ComboBox2;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x000527EB File Offset: 0x000509EB
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x000527F8 File Offset: 0x000509F8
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

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x0005283B File Offset: 0x00050A3B
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x00052848 File Offset: 0x00050A48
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

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0005288B File Offset: 0x00050A8B
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x00052895 File Offset: 0x00050A95
		internal virtual DataGridView DataGridView2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x0005289E File Offset: 0x00050A9E
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x000528A8 File Offset: 0x00050AA8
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

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x000528EB File Offset: 0x00050AEB
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x000528F5 File Offset: 0x00050AF5
		internal virtual PictureBox PictureBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x000528FE File Offset: 0x00050AFE
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x00052908 File Offset: 0x00050B08
		internal virtual PictureBox PictureBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00052911 File Offset: 0x00050B11
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x0005291B File Offset: 0x00050B1B
		internal virtual PictureBox PictureBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00052924 File Offset: 0x00050B24
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x0005292E File Offset: 0x00050B2E
		internal virtual PictureBox PictureBox4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00052937 File Offset: 0x00050B37
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x00052941 File Offset: 0x00050B41
		internal virtual PictureBox PictureBox5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x0005294A File Offset: 0x00050B4A
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x00052954 File Offset: 0x00050B54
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
				EventHandler value2 = new EventHandler(this.Cb_departamento_pc_SelectedIndexChanged);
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

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00052997 File Offset: 0x00050B97
		// (set) Token: 0x0600075A RID: 1882 RVA: 0x000529A1 File Offset: 0x00050BA1
		internal virtual Label Lb_departamento { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x000529AA File Offset: 0x00050BAA
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x000529B4 File Offset: 0x00050BB4
		internal virtual TextBox Tb_empresa { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x000529BD File Offset: 0x00050BBD
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x000529C7 File Offset: 0x00050BC7
		internal virtual Label Lb_empresa { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x0600075F RID: 1887 RVA: 0x000529D0 File Offset: 0x00050BD0
		private void Material_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.DarEntradaDeMaterialToolStripMenuItem.Enabled = false;
			MyProject.Forms.Menu_app.SaídaDeMaterialToolStripMenuItem.Enabled = false;
			base.Height = 510;
			this.actualizar(this.sqlstr);
			ComboBox comboBox = this.ComboBox1;
			this.carrega_lista(ref comboBox, "select tipo_material from material", "tipo_material");
			this.ComboBox1 = comboBox;
			comboBox = this.ComboBox2;
			this.carrega_lista(ref comboBox, "select tipo_material from material", "tipo_material");
			this.ComboBox2 = comboBox;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00052A68 File Offset: 0x00050C68
		public void carrega_lista(ref ComboBox obj_cb, string sql_select, string tabela)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select, "tipo_material");
			checked
			{
				int num = ds.Tables["tipo_material"].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					obj_cb.Items.Insert(i, ds.Tables[0].Rows[i][0].ToString());
				}
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00052AE4 File Offset: 0x00050CE4
		public void actualizar(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " order by idmaterial;", "idmaterial");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].HeaderText = "Tipo";
			this.DataGridView1.Columns[1].HeaderText = "Quantidade";
			this.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			this.DataGridView1.AutoResizeColumns();
			this.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.DataGridView1.AutoResizeRows();
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00052B94 File Offset: 0x00050D94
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

		// Token: 0x06000763 RID: 1891 RVA: 0x00052BE4 File Offset: 0x00050DE4
		private void TextBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.Critical, null);
				e.Handled = true;
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00052C2C File Offset: 0x00050E2C
		private void TextBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.Critical, null);
				e.Handled = true;
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00052C74 File Offset: 0x00050E74
		private void InserirMaterial_Click(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.ComboBox1.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Seleccione o tipo de material sff!!!", MsgBoxStyle.Exclamation, "Entrada de Material");
			}
			else
			{
				bool flag2 = Operators.CompareString(this.TextBox1.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Insira a quantidade sff!!!", MsgBoxStyle.Exclamation, "Entrada de Material");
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
							Interaction.MsgBox("Não pode dar entrada de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
							this.DateTimePicker1.Select();
						}
						else
						{
							string tipo_material = Conversions.ToString(this.ComboBox1.SelectedItem);
							DataSet ds = new DataSet();
							string sql = "select quantidade,codigo from material where tipo_material ='" + tipo_material + "'";
							ds = acesso_bd.obter_dados(sql, "material");
							string Num = ds.Tables[0].Rows[0][0].ToString();
							string codigo = ds.Tables[0].Rows[0][1].ToString();
							string soma = Conversions.ToString(Conversion.Val(this.TextBox1.Text) + Conversions.ToDouble(Num));
							sql = string.Concat(new string[]
							{
								"update material set quantidade='",
								soma,
								"' where tipo_material ='",
								tipo_material,
								"'"
							});
							acesso_bd.inserir_dados(sql, "material");
							sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
							{
								"insert into material_logs  (tipo_material,quantidade,codigo,operacao,atu,data_hora) values ('",
								tipo_material,
								"', '",
								this.TextBox1.Text,
								"', '",
								codigo,
								"', 'Entrada Material', '"
							}), this.atu_login), "' , '"), this.DateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
							acesso_bd.inserir_logs(sql, "material_logs");
							this.ComboBox1.SelectedIndex = -1;
							this.TextBox1.Text = "";
							this.actualizar(this.sqlstr);
						}
					}
				}
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00052F54 File Offset: 0x00051154
		private void RetirarMaterial_Click(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.ComboBox2.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Seleccione o tipo de material sff!!!", MsgBoxStyle.Exclamation, "Saida de Material");
			}
			else
			{
				bool flag2 = Operators.CompareString(this.TextBox2.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Preencha a quantidade a retirar sff!!!", MsgBoxStyle.Exclamation, "Saida de Material");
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
						bool flag4 = Operators.ConditionalCompareObjectEqual(this.Cb_departamento.SelectedItem, "", false);
						if (flag4)
						{
							Interaction.MsgBox("O departamento não é válido!!!", MsgBoxStyle.Exclamation, "Saida de Papel");
							this.Cb_departamento.Focus();
						}
						else
						{
							bool flag5 = DateTime.Compare(this.DateTimePicker1.Value.Date, DateTime.Today) > 0;
							if (flag5)
							{
								Interaction.MsgBox("Não pode dar saida de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
								this.DateTimePicker1.Select();
							}
							else
							{
								string tipo_material = Conversions.ToString(this.ComboBox2.SelectedItem);
								DataSet ds = new DataSet();
								string sql = "select quantidade,codigo from material where tipo_material ='" + tipo_material + "'";
								ds = acesso_bd.obter_dados(sql, "material");
								string Num = ds.Tables[0].Rows[0][0].ToString();
								string codigo = ds.Tables[0].Rows[0][1].ToString();
								string subtra = Conversions.ToString(Conversions.ToDouble(Num) - Conversion.Val(this.TextBox2.Text));
								bool flag6 = Conversions.ToDouble(subtra) < 0.0;
								if (flag6)
								{
									Interaction.MsgBox("Está a tentar retirar mais producto do que o existente!!!", MsgBoxStyle.Critical, null);
									this.TextBox2.Clear();
									this.TextBox2.Select();
								}
								else
								{
									sql = string.Concat(new string[]
									{
										"update material set quantidade='",
										subtra,
										"' where tipo_material ='",
										tipo_material,
										"'"
									});
									acesso_bd.update_dados(sql, "material");
									sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
									{
										"insert into material_logs  (tipo_material,quantidade,codigo,departamento,empresa,operacao,atu,data_hora) values ('",
										tipo_material,
										"', '",
										this.TextBox2.Text,
										"', '",
										codigo,
										"','"
									}), this.Cb_departamento.SelectedItem), "', '"), this.Tb_empresa.Text), "', 'Saida Material', '"), this.atu_login), "' , '"), this.DateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
									acesso_bd.inserir_logs(sql, "material_logs");
									this.ComboBox2.SelectedIndex = -1;
									this.TextBox2.Text = "";
									this.actualizar(this.sqlstr);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000532EC File Offset: 0x000514EC
		private void bloquear()
		{
			this.DataGridView1.Enabled = false;
			this.CheckBox1.Enabled = false;
			this.ComboBox1.Enabled = false;
			this.TextBox1.Enabled = false;
			this.InserirMaterial.Enabled = false;
			this.ComboBox2.Enabled = false;
			this.TextBox2.Enabled = false;
			this.Cb_departamento.Enabled = false;
			this.RetirarMaterial.Enabled = false;
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00053370 File Offset: 0x00051570
		private void desbloquear()
		{
			this.DataGridView1.Enabled = true;
			this.CheckBox1.Enabled = true;
			this.ComboBox1.Enabled = true;
			this.TextBox1.Enabled = true;
			this.InserirMaterial.Enabled = true;
			this.ComboBox2.Enabled = true;
			this.ComboBox2.Items.Clear();
			this.TextBox2.Enabled = true;
			this.TextBox2.Clear();
			this.Cb_departamento.Enabled = false;
			this.Cb_departamento.Items.Clear();
			this.Tb_empresa.Clear();
			ComboBox comboBox = this.ComboBox2;
			this.carrega_lista(ref comboBox, "select tipo_material from material", "tipo_material");
			this.ComboBox2 = comboBox;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00053442 File Offset: 0x00051642
		private void HistEntradas_Click(object sender, EventArgs e)
		{
			this.bloquear();
			base.Height = 710;
			this.DataGridView2.Show();
			this.actualizar2(this.sqlstr2);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00053474 File Offset: 0x00051674
		public void actualizar2(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where operacao = 'Entrada Material' order by data_hora desc limit 6;", "data_hora");
			this.DataGridView2.DataSource = ds.Tables[0];
			this.DataGridView2.Columns[0].HeaderText = "Tipo";
			this.DataGridView2.Columns[0].Width = 155;
			this.DataGridView2.Columns[1].HeaderText = "Quantidade";
			this.DataGridView2.Columns[1].Width = 65;
			this.DataGridView2.Columns[2].HeaderText = "Código";
			this.DataGridView2.Columns[2].Width = 45;
			this.DataGridView2.Columns[3].HeaderText = "Operação";
			this.DataGridView2.Columns[3].Width = 85;
			this.DataGridView2.Columns[4].HeaderText = "Atu";
			this.DataGridView2.Columns[4].Width = 60;
			this.DataGridView2.Columns[5].HeaderText = "Data";
			this.DataGridView2.Columns[5].Width = 95;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x000535F7 File Offset: 0x000517F7
		private void HistSaidas_Click(object sender, EventArgs e)
		{
			this.bloquear();
			base.Height = 710;
			this.DataGridView2.Show();
			this.actualizar3(this.sqlstr3);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00053628 File Offset: 0x00051828
		public void actualizar3(string sql_select)
		{
			this.DataGridView2.Width = 677;
			this.FecharHist.Location = new Point(710, 486);
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where operacao = 'Saida Material' order by data_hora desc limit 6;", "data_hora");
			this.DataGridView2.DataSource = ds.Tables[0];
			this.DataGridView2.Columns[0].HeaderText = "Tipo";
			this.DataGridView2.Columns[0].Width = 155;
			this.DataGridView2.Columns[1].HeaderText = "Quantidade";
			this.DataGridView2.Columns[1].Width = 65;
			this.DataGridView2.Columns[2].HeaderText = "Código";
			this.DataGridView2.Columns[2].Width = 45;
			this.DataGridView2.Columns[3].HeaderText = "Departamento";
			this.DataGridView2.Columns[3].Width = 85;
			this.DataGridView2.Columns[4].HeaderText = "Empresa";
			this.DataGridView2.Columns[4].Width = 85;
			this.DataGridView2.Columns[5].HeaderText = "Operação";
			this.DataGridView2.Columns[5].Width = 85;
			this.DataGridView2.Columns[6].HeaderText = "Atu";
			this.DataGridView2.Columns[6].Width = 60;
			this.DataGridView2.Columns[7].HeaderText = "Data";
			this.DataGridView2.Columns[7].Width = 95;
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00053841 File Offset: 0x00051A41
		private void FecharHist_Click(object sender, EventArgs e)
		{
			this.desbloquear();
			base.Height = 510;
			this.DataGridView2.Hide();
			this.actualizar(this.sqlstr);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00053870 File Offset: 0x00051A70
		private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Tb_empresa.Clear();
			this.Cb_departamento.Enabled = true;
			this.Cb_departamento.Items.Clear();
			ComboBox cb_departamento = this.Cb_departamento;
			this.carrega_lista(ref cb_departamento, "select departamento from grupos order by departamento asc", "departamento");
			this.Cb_departamento = cb_departamento;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000538CC File Offset: 0x00051ACC
		private void Cb_departamento_pc_SelectedIndexChanged(object sender, EventArgs e)
		{
			DataSet ds = new DataSet();
			string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject("select empresa from grupos where departamento ='", this.Cb_departamento.SelectedItem), "'"));
			ds = acesso_bd.obter_dados(sql, "material");
			this.Tb_empresa.Text = ds.Tables[0].Rows[0][0].ToString();
			this.RetirarMaterial.Enabled = true;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0005394C File Offset: 0x00051B4C
		private void fechar()
		{
			bool flag = Operators.ConditionalCompareObjectEqual(this.tipo_utilizador, "Ass", false);
			if (flag)
			{
				MyProject.Forms.Menu_app.DarEntradaDeMaterialToolStripMenuItem.Enabled = true;
			}
			else
			{
				MyProject.Forms.Menu_app.DarEntradaDeMaterialToolStripMenuItem.Enabled = false;
			}
			MyProject.Forms.Menu_app.SaídaDeMaterialToolStripMenuItem.Enabled = true;
		}

		// Token: 0x04000397 RID: 919
		private object atu_login;

		// Token: 0x04000398 RID: 920
		public object tipo_utilizador;

		// Token: 0x04000399 RID: 921
		private string sqlstr;

		// Token: 0x0400039A RID: 922
		private string sqlstr2;

		// Token: 0x0400039B RID: 923
		private string sqlstr3;
	}
}
