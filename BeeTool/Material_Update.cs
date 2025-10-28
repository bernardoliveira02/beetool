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
	// Token: 0x0200001C RID: 28
	[DesignerGenerated]
	public partial class Material_Update : Form
	{
		// Token: 0x0600079E RID: 1950 RVA: 0x00055994 File Offset: 0x00053B94
		public Material_Update()
		{
			base.Load += this.Material_Update_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.sqlstr = "select tipo_material, codigo from material";
			this.InitializeComponent();
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0005697F File Offset: 0x00054B7F
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00056989 File Offset: 0x00054B89
		internal virtual GroupBox GroupBoxStock { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00056992 File Offset: 0x00054B92
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0005699C File Offset: 0x00054B9C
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
				EventHandler value2 = new EventHandler(this.DataGridView1_Doubleclick);
				DataGridView dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.DoubleClick -= value2;
				}
				this._DataGridView1 = value;
				dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.DoubleClick += value2;
				}
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x000569DF File Offset: 0x00054BDF
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x000569E9 File Offset: 0x00054BE9
		internal virtual GroupBox GroupBoxEntrada { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x000569F2 File Offset: 0x00054BF2
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x000569FC File Offset: 0x00054BFC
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
				KeyPressEventHandler value2 = new KeyPressEventHandler(this.TextBox1_KeyPress);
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

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00056A3F File Offset: 0x00054C3F
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x00056A4C File Offset: 0x00054C4C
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00056A8F File Offset: 0x00054C8F
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x00056A99 File Offset: 0x00054C99
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00056AA2 File Offset: 0x00054CA2
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x00056AAC File Offset: 0x00054CAC
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00056AB5 File Offset: 0x00054CB5
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00056AC0 File Offset: 0x00054CC0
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

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00056B03 File Offset: 0x00054D03
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x00056B0D File Offset: 0x00054D0D
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00056B16 File Offset: 0x00054D16
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x00056B20 File Offset: 0x00054D20
		internal virtual DateTimePicker DateTimePicker1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00056B29 File Offset: 0x00054D29
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00056B33 File Offset: 0x00054D33
		internal virtual PictureBox PictureBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00056B3C File Offset: 0x00054D3C
		// (set) Token: 0x060007B8 RID: 1976 RVA: 0x00056B46 File Offset: 0x00054D46
		internal virtual PictureBox PictureBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00056B4F File Offset: 0x00054D4F
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x00056B59 File Offset: 0x00054D59
		internal virtual PictureBox PictureBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x00056B62 File Offset: 0x00054D62
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x00056B6C File Offset: 0x00054D6C
		internal virtual PictureBox PictureBox4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x00056B75 File Offset: 0x00054D75
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x00056B7F File Offset: 0x00054D7F
		internal virtual PictureBox PictureBox5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x00056B88 File Offset: 0x00054D88
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x00056B92 File Offset: 0x00054D92
		internal virtual TextBox TextBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x00056B9B File Offset: 0x00054D9B
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x00056BA8 File Offset: 0x00054DA8
		internal virtual Button EliminarMaterial
		{
			[CompilerGenerated]
			get
			{
				return this._EliminarMaterial;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.EliminarMaterial_Click);
				Button eliminarMaterial = this._EliminarMaterial;
				if (eliminarMaterial != null)
				{
					eliminarMaterial.Click -= value2;
				}
				this._EliminarMaterial = value;
				eliminarMaterial = this._EliminarMaterial;
				if (eliminarMaterial != null)
				{
					eliminarMaterial.Click += value2;
				}
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00056BEB File Offset: 0x00054DEB
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x00056BF8 File Offset: 0x00054DF8
		internal virtual Button ModificarMaterial
		{
			[CompilerGenerated]
			get
			{
				return this._ModificarMaterial;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ModificarMaterial_Click);
				Button modificarMaterial = this._ModificarMaterial;
				if (modificarMaterial != null)
				{
					modificarMaterial.Click -= value2;
				}
				this._ModificarMaterial = value;
				modificarMaterial = this._ModificarMaterial;
				if (modificarMaterial != null)
				{
					modificarMaterial.Click += value2;
				}
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00056C3B File Offset: 0x00054E3B
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x00056C48 File Offset: 0x00054E48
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

		// Token: 0x060007C7 RID: 1991 RVA: 0x00056C8B File Offset: 0x00054E8B
		private void Material_Update_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.AdicionarAlterarApagarMaterialToolStripMenuItem.Enabled = false;
			base.Height = 510;
			this.actualizar(this.sqlstr);
			this.disable();
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00056CC4 File Offset: 0x00054EC4
		public void actualizar(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " order by idmaterial;", "idmaterial");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].HeaderText = "Tipo";
			this.DataGridView1.Columns[1].HeaderText = "Código";
			this.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			this.DataGridView1.AutoResizeColumns();
			this.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.DataGridView1.AutoResizeRows();
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void TextBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00056D74 File Offset: 0x00054F74
		private void TextBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.Critical, null);
				e.Handled = true;
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00056DBC File Offset: 0x00054FBC
		private void InserirMaterial_Click(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.TextBox1.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Preencha o tipo de material a introduzir sff!!!", MsgBoxStyle.Exclamation, "Introduzir Material");
			}
			else
			{
				bool flag2 = Operators.CompareString(this.TextBox2.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Insira o código do material a introduzir sff!!!", MsgBoxStyle.Exclamation, "Introduzir Material");
				}
				else
				{
					bool flag3 = DateTime.Compare(this.DateTimePicker1.Value.Date, DateTime.Today) > 0;
					if (flag3)
					{
						Interaction.MsgBox("Não pode introduzir material novo com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
						this.DateTimePicker1.Select();
					}
					else
					{
						string codigo = this.TextBox2.Text;
						DataSet ds = new DataSet();
						string sql = "select * from material where codigo ='" + codigo + "'";
						ds = acesso_bd.obter_dados(sql, "material");
						this.DataGridView1.DataSource = ds.Tables[0];
						bool flag4 = ds.Tables[0].Rows.Count >= 1;
						if (flag4)
						{
							this.actualizar(this.sqlstr);
							Interaction.MsgBox("Código já atribuido na BD...    Escolha um novo.", MsgBoxStyle.OkOnly, null);
							this.actualizar(this.sqlstr);
							this.TextBox2.Clear();
							this.TextBox2.Select();
						}
						else
						{
							string tipo_material = this.TextBox1.Text;
							sql = string.Concat(new string[]
							{
								"insert into material (tipo_material,quantidade,codigo) values ('",
								tipo_material,
								"', '0', '",
								codigo,
								"')"
							});
							acesso_bd.inserir_logs(sql, "material");
							this.actualizar(this.sqlstr);
							Interaction.MsgBox("Inserido com sucesso!!!", MsgBoxStyle.OkOnly, null);
							sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
							{
								"insert into material_logs  (tipo_material,quantidade,codigo,operacao,atu,data_hora) values ('",
								tipo_material,
								"', '0', '",
								codigo,
								"', 'Novo Material', '"
							}), this.atu_login), "' , '"), this.DateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
							acesso_bd.inserir_logs(sql, "material_logs");
							this.actualizar(this.sqlstr);
							this.TextBox1.Clear();
							this.TextBox2.Clear();
							this.actualizar(this.sqlstr);
						}
					}
				}
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00057048 File Offset: 0x00055248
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

		// Token: 0x060007CD RID: 1997 RVA: 0x00057098 File Offset: 0x00055298
		private void ModificarMaterial_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("Deseja gravar as modificações?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes;
			if (flag)
			{
				bool flag2 = Operators.CompareString(this.TextBox1.Text, "", false) == 0 | Operators.CompareString(this.TextBox2.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Preencha todos os campos!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					string tipo_material = this.TextBox1.Text;
					string codigo = this.TextBox2.Text;
					DataSet ds = new DataSet();
					string sql = string.Concat(new string[]
					{
						"update material set tipo_material='",
						tipo_material,
						"', codigo='",
						codigo,
						"' where idmaterial ='",
						this.idmaterial,
						"'"
					});
					acesso_bd.inserir_logs(sql, "material");
					Interaction.MsgBox("Alteração efectuada!!!", MsgBoxStyle.OkOnly, null);
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
					{
						"insert into material_logs  (tipo_material,codigo,operacao,atu,data_hora) values ('",
						tipo_material,
						"', '",
						codigo,
						"', 'Modificar Material', '"
					}), this.atu_login), "' , '"), this.DateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
					acesso_bd.inserir_logs(sql, "material_logs");
					this.actualizar(this.sqlstr);
					this.disable();
				}
			}
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00057218 File Offset: 0x00055418
		private void EliminarMaterial_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("Deseja mesmo eliminar os dados????", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes;
			if (flag)
			{
				string tipo_material = this.TextBox1.Text;
				string codigo = this.TextBox2.Text;
				DataSet ds = new DataSet();
				string sql = "select idmaterial from material where tipo_material ='" + tipo_material + "'";
				ds = acesso_bd.obter_dados(sql, "material");
				this.DataGridView1.DataSource = ds.Tables[0];
				string idmaterial = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
				sql = "delete from material where idmaterial ='" + idmaterial + "'";
				acesso_bd.inserir_logs(sql, "material");
				sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(string.Concat(new string[]
				{
					"insert into material_logs  (tipo_material,codigo,operacao,atu,data_hora) values ('",
					tipo_material,
					"', '",
					codigo,
					"', 'Apagar Material', '"
				}), this.atu_login), "' , '"), this.DateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
				acesso_bd.inserir_logs(sql, "material_logs");
				this.actualizar(this.sqlstr);
				this.disable();
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00057369 File Offset: 0x00055569
		private void Limpar_Click(object sender, EventArgs e)
		{
			this.disable();
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00057374 File Offset: 0x00055574
		private void DataGridView1_Doubleclick(object sender, EventArgs e)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(this.sqlstr + " order by idmaterial;", "idmaterial");
			this.TextBox1.Text = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			this.TextBox2.Text = this.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			string tipo_material = this.TextBox1.Text;
			string sql = "select idmaterial from material where tipo_material ='" + tipo_material + "'";
			ds = acesso_bd.obter_dados(sql, "material");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.idmaterial = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			this.actualizar(this.sqlstr);
			this.DataGridView1.Enabled = false;
			this.DateTimePicker1.Enabled = false;
			this.CheckBox1.Enabled = false;
			this.InserirMaterial.Enabled = false;
			this.enable();
			this.TextBox1.Select();
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000574B8 File Offset: 0x000556B8
		private void disable()
		{
			this.ModificarMaterial.Enabled = false;
			this.EliminarMaterial.Enabled = false;
			this.Limpar.Enabled = false;
			this.DataGridView1.Enabled = true;
			this.CheckBox1.Enabled = true;
			this.InserirMaterial.Enabled = true;
			this.TextBox1.Clear();
			this.TextBox2.Clear();
			this.TextBox1.Select();
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00057538 File Offset: 0x00055738
		private void enable()
		{
			this.ModificarMaterial.Enabled = true;
			this.EliminarMaterial.Enabled = true;
			this.Limpar.Enabled = true;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00057562 File Offset: 0x00055762
		private void fechar()
		{
			MyProject.Forms.Menu_app.AdicionarAlterarApagarMaterialToolStripMenuItem.Enabled = true;
		}

		// Token: 0x040003C3 RID: 963
		public string idmaterial;

		// Token: 0x040003C4 RID: 964
		private object atu_login;

		// Token: 0x040003C5 RID: 965
		private string sqlstr;
	}
}
