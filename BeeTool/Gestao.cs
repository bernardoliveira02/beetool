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
	// Token: 0x02000014 RID: 20
	[DesignerGenerated]
	public partial class Gestao : Form
	{
		// Token: 0x06000572 RID: 1394 RVA: 0x00039A04 File Offset: 0x00037C04
		public Gestao()
		{
			base.Load += this.Gestao_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.sqlstr = "SELECT * FROM grupos";
			this.sqlstr2 = "SELECT * FROM office";
			this.sqlstr3 = "SELECT * FROM perifericos";
			this.sqlstr4 = "SELECT * FROM software";
			this.sqlstr5 = "SELECT * FROM computadores";
			this.InitializeComponent();
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0003AA10 File Offset: 0x00038C10
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x0003AA1A File Offset: 0x00038C1A
		internal virtual GroupBox Gb_valores_bd { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0003AA23 File Offset: 0x00038C23
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0003AA2D File Offset: 0x00038C2D
		internal virtual GroupBox Gb2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0003AA36 File Offset: 0x00038C36
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0003AA40 File Offset: 0x00038C40
		internal virtual TextBox Tb2
		{
			[CompilerGenerated]
			get
			{
				return this._Tb2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler value2 = new KeyPressEventHandler(this.Tb1_KeyPress);
				TextBox tb = this._Tb2;
				if (tb != null)
				{
					tb.KeyPress -= value2;
				}
				this._Tb2 = value;
				tb = this._Tb2;
				if (tb != null)
				{
					tb.KeyPress += value2;
				}
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0003AA83 File Offset: 0x00038C83
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0003AA90 File Offset: 0x00038C90
		internal virtual Button Inserir
		{
			[CompilerGenerated]
			get
			{
				return this._Inserir;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Inserir_Click);
				Button inserir = this._Inserir;
				if (inserir != null)
				{
					inserir.Click -= value2;
				}
				this._Inserir = value;
				inserir = this._Inserir;
				if (inserir != null)
				{
					inserir.Click += value2;
				}
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0003AAD3 File Offset: 0x00038CD3
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x0003AADD File Offset: 0x00038CDD
		internal virtual Label Lb2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0003AAE6 File Offset: 0x00038CE6
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0003AAF0 File Offset: 0x00038CF0
		internal virtual Label Lb1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0003AAF9 File Offset: 0x00038CF9
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0003AB04 File Offset: 0x00038D04
		internal virtual TextBox Tb1
		{
			[CompilerGenerated]
			get
			{
				return this._Tb1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler value2 = new KeyPressEventHandler(this.Tb1_KeyPress);
				TextBox tb = this._Tb1;
				if (tb != null)
				{
					tb.KeyPress -= value2;
				}
				this._Tb1 = value;
				tb = this._Tb1;
				if (tb != null)
				{
					tb.KeyPress += value2;
				}
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0003AB47 File Offset: 0x00038D47
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0003AB54 File Offset: 0x00038D54
		internal virtual Button Eliminar
		{
			[CompilerGenerated]
			get
			{
				return this._Eliminar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.EliminarMaterial_Click);
				Button eliminar = this._Eliminar;
				if (eliminar != null)
				{
					eliminar.Click -= value2;
				}
				this._Eliminar = value;
				eliminar = this._Eliminar;
				if (eliminar != null)
				{
					eliminar.Click += value2;
				}
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0003AB97 File Offset: 0x00038D97
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0003ABA4 File Offset: 0x00038DA4
		internal virtual Button Modificar
		{
			[CompilerGenerated]
			get
			{
				return this._Modificar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ModificarMaterial_Click);
				Button modificar = this._Modificar;
				if (modificar != null)
				{
					modificar.Click -= value2;
				}
				this._Modificar = value;
				modificar = this._Modificar;
				if (modificar != null)
				{
					modificar.Click += value2;
				}
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0003ABE7 File Offset: 0x00038DE7
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0003ABF4 File Offset: 0x00038DF4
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

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0003AC37 File Offset: 0x00038E37
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0003AC44 File Offset: 0x00038E44
		internal virtual ComboBox Cb_itens
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_itens;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_departamento_pc_SelectedIndexChanged);
				ComboBox cb_itens = this._Cb_itens;
				if (cb_itens != null)
				{
					cb_itens.SelectedIndexChanged -= value2;
				}
				this._Cb_itens = value;
				cb_itens = this._Cb_itens;
				if (cb_itens != null)
				{
					cb_itens.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0003AC87 File Offset: 0x00038E87
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0003AC91 File Offset: 0x00038E91
		internal virtual GroupBox Gb1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0003AC9A File Offset: 0x00038E9A
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x0003ACA4 File Offset: 0x00038EA4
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
				DataGridViewCellMouseEventHandler value2 = new DataGridViewCellMouseEventHandler(this.DataGridView1_Doubleclick);
				DataGridView dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.CellMouseDoubleClick -= value2;
				}
				this._DataGridView1 = value;
				dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.CellMouseDoubleClick += value2;
				}
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0003ACE7 File Offset: 0x00038EE7
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0003ACF1 File Offset: 0x00038EF1
		internal virtual PictureBox Pb4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0003ACFA File Offset: 0x00038EFA
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0003AD04 File Offset: 0x00038F04
		internal virtual PictureBox Pb3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0003AD0D File Offset: 0x00038F0D
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0003AD17 File Offset: 0x00038F17
		internal virtual PictureBox Pb2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0003AD20 File Offset: 0x00038F20
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x0003AD2A File Offset: 0x00038F2A
		internal virtual PictureBox Pb1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0003AD33 File Offset: 0x00038F33
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0003AD3D File Offset: 0x00038F3D
		internal virtual Label Lb3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0003AD46 File Offset: 0x00038F46
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x0003AD50 File Offset: 0x00038F50
		internal virtual TextBox Tb3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x0600059B RID: 1435 RVA: 0x0003AD59 File Offset: 0x00038F59
		private void Gestao_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.GestãoToolStripMenuItem.Enabled = false;
			base.Height = 510;
			this.organiza();
			this.Lb1.Visible = false;
			this.disable();
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0003AD9C File Offset: 0x00038F9C
		public void actualizar(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " order by empresa asc", "empresa");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Empresa";
			this.DataGridView1.Columns[2].HeaderText = "Departamento";
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0003AE30 File Offset: 0x00039030
		public void actualizar2(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(this.sqlstr2 + " order by office asc;", "office");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Office";
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0003AEAC File Offset: 0x000390AC
		public void actualizar3(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(this.sqlstr3 + " order by tipo_perifericos asc;", "tipo_perifericos");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Periféricos";
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0003AF28 File Offset: 0x00039128
		public void actualizar4(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(this.sqlstr4 + " order by tipo_software asc;", "tipo_software");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Software";
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0003AFA4 File Offset: 0x000391A4
		public void actualizar5(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(this.sqlstr5 + " order by tipo asc;", "computadores");
			this.DataGridView1.DataSource = ds.Tables[0];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Tipo";
			this.DataGridView1.Columns[2].HeaderText = "Marca";
			this.DataGridView1.Columns[3].HeaderText = "Modelo";
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0003B058 File Offset: 0x00039258
		private void Tb1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "", false);
			if (flag)
			{
				bool flag2 = Strings.Asc(e.KeyChar) != 8 & Strings.Asc(e.KeyChar) != 32 & Strings.Asc(e.KeyChar) != 45 & Strings.Asc(e.KeyChar) != 46 & Strings.Asc(e.KeyChar) != 47;
				if (flag2)
				{
					bool flag3 = Strings.Asc(e.KeyChar) < 65 | Strings.Asc(e.KeyChar) > 90;
					if (flag3)
					{
						e.Handled = true;
					}
				}
			}
			bool flag4 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Grupos", false);
			if (flag4)
			{
				bool flag5 = Strings.Asc(e.KeyChar) != 8 & Strings.Asc(e.KeyChar) != 32 & Strings.Asc(e.KeyChar) != 45 & Strings.Asc(e.KeyChar) != 46 & Strings.Asc(e.KeyChar) != 47;
				if (flag5)
				{
					bool flag6 = Strings.Asc(e.KeyChar) < 65 | Strings.Asc(e.KeyChar) > 90;
					if (flag6)
					{
						e.Handled = true;
					}
				}
			}
			bool flag7 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Office", false);
			if (flag7)
			{
				bool flag8 = Strings.Asc(e.KeyChar) != 8 & Strings.Asc(e.KeyChar) != 32;
				if (flag8)
				{
					bool flag9 = Strings.Asc(e.KeyChar) < 48 | (Strings.Asc(e.KeyChar) > 57 & Strings.Asc(e.KeyChar) < 65) | (Strings.Asc(e.KeyChar) > 90 & Strings.Asc(e.KeyChar) < 61) | Strings.Asc(e.KeyChar) > 122;
					if (flag9)
					{
						e.Handled = true;
					}
				}
			}
			bool flag10 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Perifericos", false);
			if (flag10)
			{
				bool flag11 = Strings.Asc(e.KeyChar) != 8 & Strings.Asc(e.KeyChar) != 32 & Strings.Asc(e.KeyChar) != 45 & Strings.Asc(e.KeyChar) != 46;
				if (flag11)
				{
					bool flag12 = Strings.Asc(e.KeyChar) < 48 | (Strings.Asc(e.KeyChar) > 57 & Strings.Asc(e.KeyChar) < 65) | (Strings.Asc(e.KeyChar) > 90 & Strings.Asc(e.KeyChar) < 61) | Strings.Asc(e.KeyChar) > 122;
					if (flag12)
					{
						e.Handled = true;
					}
				}
			}
			bool flag13 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Software", false);
			if (flag13)
			{
				bool flag14 = Strings.Asc(e.KeyChar) != 8 & Strings.Asc(e.KeyChar) != 32;
				if (flag14)
				{
					bool flag15 = Strings.Asc(e.KeyChar) < 48 | (Strings.Asc(e.KeyChar) > 57 & Strings.Asc(e.KeyChar) < 65) | (Strings.Asc(e.KeyChar) > 90 & Strings.Asc(e.KeyChar) < 61) | Strings.Asc(e.KeyChar) > 122;
					if (flag15)
					{
						e.Handled = true;
					}
				}
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0003B424 File Offset: 0x00039624
		private void Inserir_Click(object sender, EventArgs e)
		{
			bool flag = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Computadores", false);
			if (flag)
			{
				bool flag2 = Operators.CompareString(this.Tb1.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Preencha a Tipo sff!!!", MsgBoxStyle.Exclamation, "Introduzir o Tipo");
					this.Tb1.Select();
				}
				else
				{
					bool flag3 = Operators.CompareString(this.Tb2.Text, "", false) == 0;
					if (flag3)
					{
						Interaction.MsgBox("Preencha a Marca sff!!!", MsgBoxStyle.Exclamation, "Introduzir nova Marca");
						this.Tb2.Select();
					}
					else
					{
						bool flag4 = Operators.CompareString(this.Tb3.Text, "", false) == 0;
						if (flag4)
						{
							Interaction.MsgBox("Preencha o Modelo sff!!!", MsgBoxStyle.Exclamation, "Introduzir novo modelo");
							this.Tb3.Select();
						}
						else
						{
							DataSet ds = new DataSet();
							string sql = string.Concat(new string[]
							{
								"select * from computadores where tipo ='",
								this.Tb1.Text,
								"' and marca ='",
								this.Tb2.Text,
								"' and modelo ='",
								this.Tb3.Text,
								"'"
							});
							ds = acesso_bd.obter_dados(sql, "computadores");
							this.DataGridView1.DataSource = ds.Tables["computadores"];
							bool flag5 = ds.Tables["computadores"].Rows.Count >= 1;
							if (flag5)
							{
								this.actualizar5(this.sqlstr5);
								Interaction.MsgBox("Já existe 1 registo igual na Base de Dados.    Verifique o que preencheu.", MsgBoxStyle.OkOnly, null);
								this.Tb2.Select();
							}
							else
							{
								sql = string.Concat(new string[]
								{
									"insert into computadores (tipo,marca,modelo) values ('",
									this.Tb1.Text,
									"', '",
									this.Tb2.Text,
									"', '",
									this.Tb3.Text,
									"')"
								});
								acesso_bd.inserir_logs(sql, "computadores");
								this.Tb1.Clear();
								this.Tb2.Clear();
								this.Tb3.Clear();
								this.actualizar5(this.sqlstr5);
							}
						}
					}
				}
			}
			bool flag6 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Grupos", false);
			if (flag6)
			{
				bool flag7 = Operators.CompareString(this.Tb1.Text, "", false) == 0;
				if (flag7)
				{
					Interaction.MsgBox("Preencha a Empresa sff!!!", MsgBoxStyle.Exclamation, "Introduzir nova/o Empresa/Departamento");
					this.Tb1.Select();
				}
				else
				{
					bool flag8 = Operators.CompareString(this.Tb2.Text, "", false) == 0;
					if (flag8)
					{
						Interaction.MsgBox("Preencha o Departamento sff!!!", MsgBoxStyle.Exclamation, "Introduzir nova/o Empresa/Departamento");
						this.Tb2.Select();
					}
					else
					{
						DataSet ds2 = new DataSet();
						string sql2 = string.Concat(new string[]
						{
							"select * from grupos where empresa ='",
							this.Tb1.Text,
							"' and departamento ='",
							this.Tb2.Text,
							"'"
						});
						ds2 = acesso_bd.obter_dados(sql2, "grupos");
						this.DataGridView1.DataSource = ds2.Tables["grupos"];
						bool flag9 = ds2.Tables["grupos"].Rows.Count >= 1;
						if (flag9)
						{
							this.actualizar(this.sqlstr);
							Interaction.MsgBox("Já existe 1 departamento igual nessa empresa.    Escolha um novo.", MsgBoxStyle.OkOnly, null);
							this.Tb2.Clear();
							this.Tb2.Select();
						}
						else
						{
							sql2 = string.Concat(new string[]
							{
								"insert into grupos (empresa,departamento) values ('",
								this.Tb1.Text,
								"', '",
								this.Tb2.Text,
								"')"
							});
							acesso_bd.inserir_logs(sql2, "grupos");
							this.Tb1.Clear();
							this.Tb2.Clear();
							this.actualizar(this.sqlstr);
						}
					}
				}
			}
			bool flag10 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Office", false);
			if (flag10)
			{
				bool flag11 = Operators.CompareString(this.Tb1.Text, "", false) == 0;
				if (flag11)
				{
					Interaction.MsgBox("Preencha o Office sff!!!", MsgBoxStyle.Exclamation, "Introduzir novo Office");
					this.Tb1.Select();
				}
				else
				{
					this.Tb1.Text = Strings.StrConv(this.Tb1.Text, VbStrConv.ProperCase, 0);
					DataSet ds3 = new DataSet();
					string sql3 = "select * from office where office ='" + this.Tb1.Text + "'";
					ds3 = acesso_bd.obter_dados(sql3, "office");
					this.DataGridView1.DataSource = ds3.Tables["office"];
					bool flag12 = ds3.Tables["office"].Rows.Count >= 1;
					if (flag12)
					{
						this.actualizar2(this.sqlstr2);
						Interaction.MsgBox("Já existe 1 office igual.    Escolha um novo.", MsgBoxStyle.OkOnly, null);
						this.Tb1.Clear();
						this.Tb1.Select();
					}
					else
					{
						sql3 = "insert into office (office) values ('" + this.Tb1.Text + "')";
						acesso_bd.inserir_logs(sql3, "office");
						this.Tb1.Clear();
						this.Tb2.Clear();
						this.actualizar2(this.sqlstr2);
					}
				}
			}
			bool flag13 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Perifericos", false);
			if (flag13)
			{
				bool flag14 = Operators.CompareString(this.Tb1.Text, "", false) == 0;
				if (flag14)
				{
					Interaction.MsgBox("Preencha o Periferico sff!!!", MsgBoxStyle.Exclamation, "Introduzir novo Periferico");
					this.Tb1.Select();
				}
				else
				{
					DataSet ds4 = new DataSet();
					string sql4 = "select * from perifericos where tipo_perifericos ='" + this.Tb1.Text + "'";
					ds4 = acesso_bd.obter_dados(sql4, "perifericos");
					this.DataGridView1.DataSource = ds4.Tables["perifericos"];
					bool flag15 = ds4.Tables["perifericos"].Rows.Count >= 1;
					if (flag15)
					{
						this.actualizar3(this.sqlstr3);
						Interaction.MsgBox("Já existe 1 periferico igual.    Escolha um novo.", MsgBoxStyle.OkOnly, null);
						this.Tb1.Clear();
						this.Tb1.Select();
					}
					else
					{
						sql4 = "insert into perifericos (tipo_perifericos) values ('" + this.Tb1.Text + "')";
						acesso_bd.inserir_logs(sql4, "perifericos");
						this.Tb1.Clear();
						this.Tb2.Clear();
						this.actualizar3(this.sqlstr3);
					}
				}
			}
			bool flag16 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Software", false);
			if (flag16)
			{
				bool flag17 = Operators.CompareString(this.Tb1.Text, "", false) == 0;
				if (flag17)
				{
					Interaction.MsgBox("Preencha o Software sff!!!", MsgBoxStyle.Exclamation, "Introduzir novo Software");
					this.Tb1.Select();
				}
				else
				{
					DataSet ds5 = new DataSet();
					string sql5 = "select * from software where tipo_software ='" + this.Tb1.Text + "'";
					ds5 = acesso_bd.obter_dados(sql5, "software");
					this.DataGridView1.DataSource = ds5.Tables["software"];
					bool flag18 = ds5.Tables["software"].Rows.Count >= 1;
					if (flag18)
					{
						this.actualizar4(this.sqlstr4);
						Interaction.MsgBox("Já existe 1 software igual.    Escolha um novo.", MsgBoxStyle.OkOnly, null);
						this.Tb1.Clear();
						this.Tb1.Select();
					}
					else
					{
						sql5 = "insert into software (tipo_software) values ('" + this.Tb1.Text + "')";
						acesso_bd.inserir_logs(sql5, "software");
						this.Tb1.Clear();
						this.Tb2.Clear();
						this.actualizar4(this.sqlstr4);
					}
				}
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0003BCB4 File Offset: 0x00039EB4
		private void ModificarMaterial_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("Deseja gravar as modificações?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Computadores", false);
				if (flag2)
				{
					bool flag3 = Operators.CompareString(this.Tb1.Text, "", false) == 0 | Operators.CompareString(this.Tb2.Text, "", false) == 0 | Operators.CompareString(this.Tb3.Text, "", false) == 0;
					if (flag3)
					{
						Interaction.MsgBox("Preencha todos os campos!", MsgBoxStyle.OkOnly, null);
						this.Tb1.Select();
					}
					else
					{
						DataSet ds = new DataSet();
						string sql = string.Concat(new string[]
						{
							"update computadores set tipo='",
							this.Tb1.Text,
							"', marca='",
							this.Tb2.Text,
							"', modelo='",
							this.Tb3.Text,
							"' where idcomputadores ='",
							this.idcomputadores,
							"'"
						});
						acesso_bd.inserir_logs(sql, "computadores");
						Interaction.MsgBox("Alteração efectuada!!!", MsgBoxStyle.OkOnly, null);
						this.disable();
						this.actualizar5(this.sqlstr5);
					}
				}
				bool flag4 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Grupos", false);
				if (flag4)
				{
					bool flag5 = Operators.CompareString(this.Tb1.Text, "", false) == 0 | Operators.CompareString(this.Tb2.Text, "", false) == 0;
					if (flag5)
					{
						Interaction.MsgBox("Preencha todos os campos!", MsgBoxStyle.OkOnly, null);
						this.Tb1.Select();
					}
					else
					{
						DataSet ds2 = new DataSet();
						string sql2 = string.Concat(new string[]
						{
							"update grupos set empresa='",
							this.Tb1.Text,
							"', departamento='",
							this.Tb2.Text,
							"' where idgrupos ='",
							this.idgrupos,
							"'"
						});
						acesso_bd.inserir_logs(sql2, "grupos");
						Interaction.MsgBox("Alteração efectuada!!!", MsgBoxStyle.OkOnly, null);
						this.disable();
						this.actualizar(this.sqlstr);
					}
				}
				bool flag6 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Office", false);
				if (flag6)
				{
					bool flag7 = Operators.CompareString(this.Tb1.Text, "", false) == 0;
					if (flag7)
					{
						Interaction.MsgBox("Preencha o campo do Office!", MsgBoxStyle.OkOnly, null);
						this.Tb1.Select();
					}
					else
					{
						DataSet ds3 = new DataSet();
						string sql3 = string.Concat(new string[]
						{
							"update office set office='",
							this.Tb1.Text,
							"' where idoffice ='",
							this.idoffice,
							"'"
						});
						acesso_bd.inserir_logs(sql3, "office");
						Interaction.MsgBox("Alteração efectuada!!!", MsgBoxStyle.OkOnly, null);
						this.disable();
						this.actualizar2(this.sqlstr2);
					}
				}
				bool flag8 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Perifericos", false);
				if (flag8)
				{
					bool flag9 = Operators.CompareString(this.Tb1.Text, "", false) == 0;
					if (flag9)
					{
						Interaction.MsgBox("Preencha o campo do Periferico!", MsgBoxStyle.OkOnly, null);
						this.Tb1.Select();
					}
					else
					{
						DataSet ds4 = new DataSet();
						string sql4 = string.Concat(new string[]
						{
							"update perifericos set tipo_perifericos='",
							this.Tb1.Text,
							"' where idperifericos ='",
							this.idperifericos,
							"'"
						});
						acesso_bd.inserir_logs(sql4, "perifericos");
						Interaction.MsgBox("Alteração efectuada!!!", MsgBoxStyle.OkOnly, null);
						this.disable();
						this.actualizar3(this.sqlstr3);
					}
				}
				bool flag10 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Software", false);
				if (flag10)
				{
					bool flag11 = Operators.CompareString(this.Tb1.Text, "", false) == 0;
					if (flag11)
					{
						Interaction.MsgBox("Preencha o campo do Software!", MsgBoxStyle.OkOnly, null);
						this.Tb1.Select();
					}
					else
					{
						DataSet ds5 = new DataSet();
						string sql5 = string.Concat(new string[]
						{
							"update software set tipo_software='",
							this.Tb1.Text,
							"' where idsoftware ='",
							this.idsoftware,
							"'"
						});
						acesso_bd.inserir_logs(sql5, "software");
						Interaction.MsgBox("Alteração efectuada!!!", MsgBoxStyle.OkOnly, null);
						this.disable();
						this.actualizar4(this.sqlstr4);
					}
				}
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0003C17C File Offset: 0x0003A37C
		private void EliminarMaterial_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("Deseja mesmo eliminar os dados????", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Computadores", false);
				if (flag2)
				{
					DataSet ds = new DataSet();
					string sql = "delete from computadores where idcomputadores ='" + this.idcomputadores + "'";
					acesso_bd.inserir_logs(sql, "computadores");
					this.disable();
					this.actualizar5(this.sqlstr5);
				}
				bool flag3 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Grupos", false);
				if (flag3)
				{
					DataSet ds2 = new DataSet();
					string sql2 = "delete from grupos where idgrupos ='" + this.idgrupos + "'";
					acesso_bd.inserir_logs(sql2, "grupos");
					this.disable();
					this.actualizar(this.sqlstr);
				}
				bool flag4 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Office", false);
				if (flag4)
				{
					DataSet ds3 = new DataSet();
					string sql3 = "delete from office where idoffice ='" + this.idoffice + "'";
					acesso_bd.inserir_logs(sql3, "office");
					this.disable();
					this.actualizar2(this.sqlstr2);
				}
				bool flag5 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Perifericos", false);
				if (flag5)
				{
					DataSet ds4 = new DataSet();
					string sql4 = "delete from perifericos where idperifericos ='" + this.idperifericos + "'";
					acesso_bd.inserir_logs(sql4, "perifericos");
					this.disable();
					this.actualizar3(this.sqlstr3);
				}
				bool flag6 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Software", false);
				if (flag6)
				{
					DataSet ds5 = new DataSet();
					string sql5 = "delete from software where idsoftware ='" + this.idsoftware + "'";
					acesso_bd.inserir_logs(sql5, "software");
					this.disable();
					this.actualizar4(this.sqlstr4);
				}
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0003C372 File Offset: 0x0003A572
		private void Limpar_Click(object sender, EventArgs e)
		{
			this.disable();
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0003C37C File Offset: 0x0003A57C
		private void DataGridView1_Doubleclick(object sender, EventArgs e)
		{
			DataSet ds = new DataSet();
			bool flag = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Computadores", false);
			if (flag)
			{
				ds = acesso_bd.obter_dados(this.sqlstr5 + " order by tipo asc;", "computadores");
				this.Tb1.Text = this.DataGridView1.CurrentRow.Cells["tipo"].Value.ToString();
				this.Tb2.Text = this.DataGridView1.CurrentRow.Cells["marca"].Value.ToString();
				this.Tb3.Text = this.DataGridView1.CurrentRow.Cells["modelo"].Value.ToString();
				this.idcomputadores = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
				this.DataGridView1.Enabled = false;
			}
			bool flag2 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Grupos", false);
			if (flag2)
			{
				ds = acesso_bd.obter_dados(this.sqlstr + " order by idgrupos", "idgrupos");
				this.Tb1.Text = this.DataGridView1.CurrentRow.Cells["empresa"].Value.ToString();
				this.Tb2.Text = this.DataGridView1.CurrentRow.Cells["departamento"].Value.ToString();
				this.idgrupos = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
				this.DataGridView1.Enabled = false;
			}
			bool flag3 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Office", false);
			if (flag3)
			{
				ds = acesso_bd.obter_dados(this.sqlstr2 + " order by idoffice;", "idoffice");
				this.Tb1.Text = this.DataGridView1.CurrentRow.Cells["office"].Value.ToString();
				this.idoffice = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			}
			bool flag4 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Perifericos", false);
			if (flag4)
			{
				ds = acesso_bd.obter_dados(this.sqlstr3 + " order by idperifericos;", "idperifericos");
				this.Tb1.Text = this.DataGridView1.CurrentRow.Cells["tipo_perifericos"].Value.ToString();
				this.idperifericos = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			}
			bool flag5 = Operators.ConditionalCompareObjectEqual(this.Cb_itens.SelectedItem, "Software", false);
			if (flag5)
			{
				ds = acesso_bd.obter_dados(this.sqlstr4 + " order by idsoftware;", "idsoftware");
				this.Tb1.Text = this.DataGridView1.CurrentRow.Cells["tipo_software"].Value.ToString();
				this.idsoftware = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
			}
			this.Inserir.Enabled = false;
			this.enable();
			this.Tb1.Select();
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0003C728 File Offset: 0x0003A928
		private void disable()
		{
			this.Inserir.Enabled = false;
			this.Modificar.Enabled = false;
			this.Eliminar.Enabled = false;
			this.Limpar.Enabled = false;
			this.DataGridView1.Enabled = true;
			this.Inserir.Enabled = true;
			this.Tb1.Clear();
			this.Tb2.Clear();
			this.Tb3.Clear();
			this.Tb1.Select();
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0003C7B4 File Offset: 0x0003A9B4
		private void enable()
		{
			this.Modificar.Enabled = true;
			this.Eliminar.Enabled = true;
			this.Limpar.Enabled = true;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0003C7DE File Offset: 0x0003A9DE
		private void fechar()
		{
			MyProject.Forms.Menu_app.GestãoToolStripMenuItem.Enabled = true;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0003C7F8 File Offset: 0x0003A9F8
		private void Cb_departamento_pc_SelectedIndexChanged(object sender, EventArgs e)
		{
			string text = this.Cb_itens.Text;
			checked
			{
				if (Operators.CompareString(text, "", false) != 0)
				{
					if (Operators.CompareString(text, "Computadores", false) != 0)
					{
						if (Operators.CompareString(text, "Grupos", false) != 0)
						{
							if (Operators.CompareString(text, "Office", false) != 0)
							{
								if (Operators.CompareString(text, "Perifericos", false) != 0)
								{
									if (Operators.CompareString(text, "Software", false) == 0)
									{
										this.Gb_valores_bd.Size = new Size(284, 462);
										this.DataGridView1.Size = new Size(242, 410);
										this.Gb1.Location = new Point(324, 12);
										this.Gb2.Location = new Point(324, 102);
										this.Lb1.Text = "Software";
										this.Inserir.Enabled = true;
										base.Size = new Size(576, 510);
										this.organiza();
										this.Pb1.BackgroundImage = Resources.Microsoft_SQL_Server_logo;
										this.Pb1.BackgroundImageLayout = ImageLayout.Zoom;
										this.Pb2.BackgroundImage = Resources.adobe_acrobat_dc_logo;
										this.Pb2.BackgroundImageLayout = ImageLayout.Zoom;
										this.Pb3.BackgroundImage = Resources.photoshop_cc_logo;
										this.Pb3.BackgroundImageLayout = ImageLayout.Zoom;
										this.Pb4.BackgroundImage = Resources.windows_server_2012_logo;
										this.Pb4.BackgroundImageLayout = ImageLayout.Zoom;
										this.actualizar4(this.sqlstr4);
									}
								}
								else
								{
									this.Gb_valores_bd.Size = new Size(480, 462);
									this.DataGridView1.Size = new Size(436, 410);
									this.Gb1.Location = new Point(518, 12);
									this.Gb2.Location = new Point(518, 102);
									this.Lb1.Text = "Perifericos";
									this.Inserir.Enabled = true;
									base.Size = new Size(770, 510);
									this.organiza();
									this.Pb1.BackgroundImage = Resources.pilhas_transparent;
									this.Pb1.BackgroundImageLayout = ImageLayout.Zoom;
									this.Pb2.BackgroundImage = Resources.cabo_transparent;
									this.Pb2.BackgroundImageLayout = ImageLayout.Zoom;
									this.Pb3.BackgroundImage = Resources.rato_transparent;
									this.Pb3.BackgroundImageLayout = ImageLayout.Zoom;
									this.Pb4.BackgroundImage = Resources.dvd_transparent;
									this.Pb4.BackgroundImageLayout = ImageLayout.Zoom;
									this.actualizar3(this.sqlstr3);
								}
							}
							else
							{
								this.Gb_valores_bd.Size = new Size(284, 462);
								this.DataGridView1.Size = new Size(242, 410);
								this.Gb1.Location = new Point(324, 12);
								this.Gb2.Location = new Point(324, 102);
								this.Lb1.Text = "Office";
								this.Inserir.Enabled = true;
								base.Size = new Size(576, 510);
								this.organiza();
								this.Pb1.BackgroundImage = Resources.Microsoft_Office_logo;
								this.Pb1.BackgroundImageLayout = ImageLayout.Zoom;
								this.Pb1.Location = new Point(65, 215);
								this.Pb1.Size = new Size(105, 105);
								this.Pb2.BackgroundImage = null;
								this.Pb3.BackgroundImage = null;
								this.Pb4.BackgroundImage = null;
								this.actualizar2(this.sqlstr2);
							}
						}
						else
						{
							this.Gb_valores_bd.Size = new Size(480, 462);
							this.DataGridView1.Size = new Size(436, 410);
							this.Gb1.Location = new Point(518, 12);
							this.Gb2.Location = new Point(518, 102);
							this.Tb1.Enabled = true;
							this.Lb1.Visible = true;
							this.Lb2.Visible = true;
							this.Tb2.Visible = true;
							this.Lb3.Visible = false;
							this.Tb3.Visible = false;
							this.Tb1.Clear();
							this.Tb2.Clear();
							this.Lb1.Text = "Empresa";
							this.Lb2.Text = "Departamento";
							this.Inserir.Enabled = true;
							base.Size = new Size(770, 510);
							base.CenterToScreen();
							this.Inserir.Location = new Point(6, 160);
							this.Limpar.Location = new Point(115, 160);
							this.Eliminar.Location = new Point(6, 201);
							this.Modificar.Location = new Point(115, 201);
							this.Pb1.BackgroundImage = Resources.Beecloud_logo;
							this.Pb1.BackgroundImageLayout = ImageLayout.Zoom;
							this.Pb2.BackgroundImage = Resources.Immo_logo;
							this.Pb2.BackgroundImageLayout = ImageLayout.Zoom;
							this.Pb3.BackgroundImage = Resources.Brico_logo_55;
							this.Pb3.BackgroundImageLayout = ImageLayout.Zoom;
							this.Pb4.BackgroundImage = Resources.Roady_logo;
							this.Pb4.BackgroundImageLayout = ImageLayout.Zoom;
							this.Pb1.Location = new Point(6, 240);
							this.Pb1.Size = new Size(105, 75);
							this.Pb2.Location = new Point(120, 240);
							this.Pb2.Size = new Size(105, 70);
							this.Pb3.Location = new Point(6, 295);
							this.Pb3.Size = new Size(105, 75);
							this.Pb4.Location = new Point(120, 295);
							this.Pb4.Size = new Size(105, 75);
							this.actualizar(this.sqlstr);
						}
					}
					else
					{
						this.Gb_valores_bd.Size = new Size(400, 462);
						this.DataGridView1.Size = new Size(358, 410);
						this.Gb1.Location = new Point(440, 12);
						this.Gb2.Location = new Point(440, 102);
						this.Tb1.Enabled = true;
						this.Lb1.Visible = true;
						this.Lb2.Visible = true;
						this.Tb2.Visible = true;
						this.Lb3.Visible = true;
						this.Tb3.Visible = true;
						this.Tb1.Clear();
						this.Tb2.Clear();
						this.Tb3.Clear();
						this.Lb1.Text = "Tipo";
						this.Lb2.Text = "Marca";
						this.Lb3.Text = "Modelo";
						this.Inserir.Enabled = true;
						base.Size = new Size(700, 510);
						base.CenterToScreen();
						this.Inserir.Location = new Point(6, 225);
						this.Limpar.Location = new Point(115, 225);
						this.Eliminar.Location = new Point(6, 266);
						this.Modificar.Location = new Point(115, 266);
						this.Pb1.Location = new Point(524, 476);
						this.Pb2.Location = new Point(524, 476);
						this.Pb1.BackgroundImage = null;
						this.Pb2.BackgroundImage = null;
						this.Pb3.BackgroundImage = Resources.pc_transparent;
						this.Pb3.BackgroundImageLayout = ImageLayout.Zoom;
						this.Pb3.Location = new Point(6, 308);
						this.Pb3.Size = new Size(105, 60);
						this.Pb4.BackgroundImage = Resources.monitor_transparent;
						this.Pb4.BackgroundImageLayout = ImageLayout.Zoom;
						this.Pb4.Location = new Point(120, 308);
						this.Pb4.Size = new Size(105, 60);
						this.actualizar5(this.sqlstr5);
					}
				}
				else
				{
					int num = this.DataGridView1.Columns.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						this.DataGridView1.Columns.Remove(this.DataGridView1.Columns[0].Name);
					}
					this.disable();
					this.Tb1.Clear();
					this.Tb2.Clear();
					this.organiza();
					this.Lb1.Visible = false;
					this.Tb1.Enabled = false;
					this.Inserir.Enabled = false;
					this.Pb1.BackgroundImage = null;
					this.Pb2.BackgroundImage = null;
					this.Pb3.BackgroundImage = null;
					this.Pb4.BackgroundImage = null;
				}
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0003D204 File Offset: 0x0003B404
		public void organiza()
		{
			base.CenterToScreen();
			this.Tb1.Enabled = true;
			this.Lb1.Visible = true;
			this.Lb2.Visible = false;
			this.Tb2.Visible = false;
			this.Lb3.Visible = false;
			this.Tb3.Visible = false;
			this.Tb1.Clear();
			this.Tb2.Clear();
			this.Tb3.Clear();
			this.Inserir.Location = new Point(6, 95);
			this.Limpar.Location = new Point(115, 95);
			this.Eliminar.Location = new Point(6, 136);
			this.Modificar.Location = new Point(115, 136);
			this.Pb1.Location = new Point(6, 180);
			this.Pb1.Size = new Size(105, 85);
			this.Pb2.Location = new Point(120, 180);
			this.Pb2.Size = new Size(105, 85);
			this.Pb3.Location = new Point(6, 280);
			this.Pb3.Size = new Size(105, 85);
			this.Pb4.Location = new Point(120, 280);
			this.Pb4.Size = new Size(105, 85);
		}

		// Token: 0x040002B9 RID: 697
		public string idcomputadores;

		// Token: 0x040002BA RID: 698
		public string idgrupos;

		// Token: 0x040002BB RID: 699
		public string idoffice;

		// Token: 0x040002BC RID: 700
		public string idperifericos;

		// Token: 0x040002BD RID: 701
		public string idsoftware;

		// Token: 0x040002BE RID: 702
		private object atu_login;

		// Token: 0x040002BF RID: 703
		private string sqlstr;

		// Token: 0x040002C0 RID: 704
		private string sqlstr2;

		// Token: 0x040002C1 RID: 705
		private string sqlstr3;

		// Token: 0x040002C2 RID: 706
		private string sqlstr4;

		// Token: 0x040002C3 RID: 707
		private string sqlstr5;
	}
}
