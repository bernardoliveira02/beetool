using System;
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
	// Token: 0x02000010 RID: 16
	[DesignerGenerated]
	public partial class Folha_Trat : Form
	{
		// Token: 0x0600024C RID: 588 RVA: 0x00015634 File Offset: 0x00013834
		public Folha_Trat()
		{
			base.Load += this.Folha_Trat_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.sqlstr_j1 = "SELECT idfolhas_trat_j1, data_dia, dia_semana, dia_ano, atu, data_hora_cri, suprimido_por_atu FROM folhas_trat_j1";
			this.sqlstr_j2 = "SELECT idfolhas_trat_j2, data_dia, dia_semana, dia_ano, atu, data_hora_cri, suprimido_por_atu FROM folhas_trat_j2";
			this.sqlstr_n = "SELECT idfolhas_trat_n, data_dia, dia_semana, dia_ano, atu, data_hora_cri, suprimido_por_atu FROM folhas_trat_n";
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.dia_ano = DateTime.Today.DayOfYear.ToString("D3");
			this.hora_actual = DateTime.Now.ToString("HH");
			this.InitializeComponent();
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00015E58 File Offset: 0x00014058
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00015E64 File Offset: 0x00014064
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

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00015EA7 File Offset: 0x000140A7
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00015EB4 File Offset: 0x000140B4
		internal virtual Button Bt_nova
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_nova;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Bt_nova_Click);
				Button bt_nova = this._Bt_nova;
				if (bt_nova != null)
				{
					bt_nova.Click -= value2;
				}
				this._Bt_nova = value;
				bt_nova = this._Bt_nova;
				if (bt_nova != null)
				{
					bt_nova.Click += value2;
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00015EF7 File Offset: 0x000140F7
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00015F04 File Offset: 0x00014104
		internal virtual RadioButton rb_j1
		{
			[CompilerGenerated]
			get
			{
				return this._rb_j1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Rb_j1_CheckedChanged);
				RadioButton rb_j = this._rb_j1;
				if (rb_j != null)
				{
					rb_j.MouseClick -= value2;
				}
				this._rb_j1 = value;
				rb_j = this._rb_j1;
				if (rb_j != null)
				{
					rb_j.MouseClick += value2;
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00015F47 File Offset: 0x00014147
		// (set) Token: 0x06000256 RID: 598 RVA: 0x00015F54 File Offset: 0x00014154
		internal virtual RadioButton rb_n
		{
			[CompilerGenerated]
			get
			{
				return this._rb_n;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Rb_n_CheckedChanged);
				MouseEventHandler value3 = new MouseEventHandler(this.Rb_n_CheckedChanged);
				RadioButton rb_n = this._rb_n;
				if (rb_n != null)
				{
					rb_n.MouseClick -= value2;
					rb_n.MouseClick -= value3;
				}
				this._rb_n = value;
				rb_n = this._rb_n;
				if (rb_n != null)
				{
					rb_n.MouseClick += value2;
					rb_n.MouseClick += value3;
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00015FB2 File Offset: 0x000141B2
		// (set) Token: 0x06000258 RID: 600 RVA: 0x00015FBC File Offset: 0x000141BC
		internal virtual Button Bt_editar
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_editar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Bt_editar_Click);
				Button bt_editar = this._Bt_editar;
				if (bt_editar != null)
				{
					bt_editar.Click -= value2;
				}
				this._Bt_editar = value;
				bt_editar = this._Bt_editar;
				if (bt_editar != null)
				{
					bt_editar.Click += value2;
				}
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00015FFF File Offset: 0x000141FF
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0001600C File Offset: 0x0001420C
		internal virtual Button Bt_suprimir
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_suprimir;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Bt_suprimir_Click);
				Button bt_suprimir = this._Bt_suprimir;
				if (bt_suprimir != null)
				{
					bt_suprimir.Click -= value2;
				}
				this._Bt_suprimir = value;
				bt_suprimir = this._Bt_suprimir;
				if (bt_suprimir != null)
				{
					bt_suprimir.Click += value2;
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0001604F File Offset: 0x0001424F
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0001605C File Offset: 0x0001425C
		internal virtual RadioButton rb_j2
		{
			[CompilerGenerated]
			get
			{
				return this._rb_j2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Rb_j2_CheckedChanged);
				RadioButton rb_j = this._rb_j2;
				if (rb_j != null)
				{
					rb_j.MouseClick -= value2;
				}
				this._rb_j2 = value;
				rb_j = this._rb_j2;
				if (rb_j != null)
				{
					rb_j.MouseClick += value2;
				}
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x000160A0 File Offset: 0x000142A0
		private void Folha_Trat_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.FolhasTratamentoToolStripMenuItem.Enabled = false;
			this.dia_semana();
			bool flag = Conversions.ToDouble(this.hora_actual) >= 5.0 & Conversions.ToDouble(this.hora_actual) <= 13.0;
			if (flag)
			{
				this.rb_j1.Checked = true;
				this.actualiza_dgview_j1(this.sqlstr_j1);
			}
			bool flag2 = Conversions.ToDouble(this.hora_actual) >= 14.0 & Conversions.ToDouble(this.hora_actual) <= 21.0;
			if (flag2)
			{
				this.rb_j2.Checked = true;
				this.actualiza_dgview_j2(this.sqlstr_j2);
			}
			bool flag3 = (Conversions.ToDouble(this.hora_actual) >= 22.0 & Conversions.ToDouble(this.hora_actual) <= 23.0) | (Conversions.ToDouble(this.hora_actual) >= 0.0 & Conversions.ToDouble(this.hora_actual) <= 4.0);
			if (flag3)
			{
				this.rb_n.Checked = true;
				this.actualiza_dgview_n(this.sqlstr_n);
			}
			bool flag4 = Operators.CompareString(this.dia_sem, "Sábado", false) == 0 & Conversions.ToDouble(this.hora_actual) >= 19.0;
			if (flag4)
			{
				this.rb_n.Checked = true;
				this.actualiza_dgview_n(this.sqlstr_n);
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00016248 File Offset: 0x00014448
		private void dia_semana()
		{
			string converterDia = Conversions.ToString((int)DateTime.Today.DayOfWeek);
			string left = converterDia;
			bool flag = Operators.CompareString(left, Conversions.ToString(7), false) == 0;
			if (flag)
			{
				converterDia = "Domingo";
			}
			else
			{
				flag = (Operators.CompareString(left, Conversions.ToString(1), false) == 0);
				if (flag)
				{
					converterDia = "Segunda";
				}
				else
				{
					flag = (Operators.CompareString(left, Conversions.ToString(2), false) == 0);
					if (flag)
					{
						converterDia = "Terça";
					}
					else
					{
						flag = (Operators.CompareString(left, Conversions.ToString(3), false) == 0);
						if (flag)
						{
							converterDia = "Quarta";
						}
						else
						{
							flag = (Operators.CompareString(left, Conversions.ToString(4), false) == 0);
							if (flag)
							{
								converterDia = "Quinta";
							}
							else
							{
								flag = (Operators.CompareString(left, Conversions.ToString(5), false) == 0);
								if (flag)
								{
									converterDia = "Sexta";
								}
								else
								{
									flag = (Operators.CompareString(left, Conversions.ToString(6), false) == 0);
									if (flag)
									{
										converterDia = "Sábado";
									}
								}
							}
						}
					}
				}
			}
			this.dia_sem = converterDia;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0001633C File Offset: 0x0001453C
		public void actualiza_dgview_j1(string sqlstr_j1)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sqlstr_j1 + " where suprimido_por_atu='' and data_hora_cri >= DATE_SUB(CURDATE(), INTERVAL 6 MONTH) order by data_hora_cri desc;", "folhas_trat_j1");
			this.DataGridView1.DataSource = ds.Tables["folhas_trat_j1"];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Tratamento do Dia:";
			this.DataGridView1.Columns[2].HeaderText = "Dia da Semana:";
			this.DataGridView1.Columns[3].HeaderText = "Dia do Ano Nº";
			this.DataGridView1.Columns[4].HeaderText = "Atu";
			this.DataGridView1.Columns[5].Visible = false;
			this.DataGridView1.Columns[6].Visible = false;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0001643C File Offset: 0x0001463C
		public void actualiza_dgview_j2(string sqlstr_j2)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sqlstr_j2 + " where suprimido_por_atu='' and data_hora_cri >= DATE_SUB(CURDATE(), INTERVAL 6 MONTH)  order by data_hora_cri desc;", "folhas_trat_j2");
			this.DataGridView1.DataSource = ds.Tables["folhas_trat_j2"];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Tratamento do Dia:";
			this.DataGridView1.Columns[2].HeaderText = "Dia da Semana:";
			this.DataGridView1.Columns[3].HeaderText = "Dia do Ano Nº";
			this.DataGridView1.Columns[4].HeaderText = "Atu";
			this.DataGridView1.Columns[5].Visible = false;
			this.DataGridView1.Columns[6].Visible = false;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0001653C File Offset: 0x0001473C
		public void actualiza_dgview_n(string sqlstr_n)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sqlstr_n + " where suprimido_por_atu='' and data_hora_cri >= DATE_SUB(CURDATE(), INTERVAL 6 MONTH)  order by data_hora_cri desc;", "folhas_trat_n");
			this.DataGridView1.DataSource = ds.Tables["folhas_trat_n"];
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].HeaderText = "Tratamento do Dia:";
			this.DataGridView1.Columns[2].HeaderText = "Dia da Semana:";
			this.DataGridView1.Columns[3].HeaderText = "Dia do Ano Nº";
			this.DataGridView1.Columns[4].HeaderText = "Atu";
			this.DataGridView1.Columns[5].Visible = false;
			this.DataGridView1.Columns[6].Visible = false;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0001663A File Offset: 0x0001483A
		private void Rb_j1_CheckedChanged(object sender, EventArgs e)
		{
			this.actualiza_dgview_j1(this.sqlstr_j1);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0001664A File Offset: 0x0001484A
		private void Rb_j2_CheckedChanged(object sender, EventArgs e)
		{
			this.actualiza_dgview_j2(this.sqlstr_j2);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0001665A File Offset: 0x0001485A
		private void Rb_n_CheckedChanged(object sender, EventArgs e)
		{
			this.actualiza_dgview_n(this.sqlstr_n);
			this.Bt_editar.Enabled = true;
			this.DataGridView1.Enabled = true;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00016684 File Offset: 0x00014884
		private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			bool @checked = this.rb_j1.Checked;
			if (@checked)
			{
				this.idfolhas_trat_j1 = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_j1"].Value.ToString();
				this.nova_ou_editada = false;
				this.ver = "1";
				MyProject.Forms.Folha_Trat_J1.nova_ou_editada = this.nova_ou_editada;
				MyProject.Forms.Folha_Trat_J1.ver = this.ver;
				MyProject.Forms.Folha_Trat_J1.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_J1.Show();
			}
			bool checked2 = this.rb_j2.Checked;
			if (checked2)
			{
				this.idfolhas_trat_j2 = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_j2"].Value.ToString();
				this.nova_ou_editada = false;
				this.ver = "1";
				MyProject.Forms.Folha_Trat_J2.nova_ou_editada = this.nova_ou_editada;
				MyProject.Forms.Folha_Trat_J2.ver = this.ver;
				MyProject.Forms.Folha_Trat_J2.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_J2.Show();
			}
			bool checked3 = this.rb_n.Checked;
			if (checked3)
			{
				this.idfolhas_trat_n = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_n"].Value.ToString();
				this.nova_ou_editada = false;
				this.ver = "1";
				MyProject.Forms.Folha_Trat_N.nova_ou_editada = this.nova_ou_editada;
				MyProject.Forms.Folha_Trat_N.ver = this.ver;
				MyProject.Forms.Folha_Trat_N.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_N.Show();
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000168A0 File Offset: 0x00014AA0
		private void Bt_editar_Click(object sender, EventArgs e)
		{
			bool @checked = this.rb_j1.Checked;
			if (@checked)
			{
				this.idfolhas_trat_j1 = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_j1"].Value.ToString();
				this.nova_ou_editada = false;
				MyProject.Forms.Folha_Trat_J1.nova_ou_editada = this.nova_ou_editada;
				MyProject.Forms.Folha_Trat_J1.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_J1.Show();
			}
			bool checked2 = this.rb_j2.Checked;
			if (checked2)
			{
				this.idfolhas_trat_j2 = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_j2"].Value.ToString();
				this.nova_ou_editada = false;
				MyProject.Forms.Folha_Trat_J2.nova_ou_editada = this.nova_ou_editada;
				MyProject.Forms.Folha_Trat_J2.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_J2.Show();
			}
			bool checked3 = this.rb_n.Checked;
			if (checked3)
			{
				this.idfolhas_trat_n = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_n"].Value.ToString();
				this.nova_ou_editada = false;
				MyProject.Forms.Folha_Trat_N.nova_ou_editada = this.nova_ou_editada;
				MyProject.Forms.Folha_Trat_N.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_N.Show();
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00016A54 File Offset: 0x00014C54
		private void Bt_nova_Click(object sender, EventArgs e)
		{
			this.dia_ano = DateTime.Today.DayOfYear.ToString("D3");
			bool @checked = this.rb_j1.Checked;
			if (@checked)
			{
				DataSet ds = new DataSet();
				string sql = "select * from folhas_trat_j1 where dia_ano='" + this.dia_ano + "'and suprimido_por_atu='' and year(data_hora_cri) = YEAR(CURDATE())";
				ds = acesso_bd.obter_dados(sql, "folhas_trat_j1");
				bool flag = ds.Tables[0].Rows.Count >= 1;
				if (flag)
				{
					bool flag2 = MessageBox.Show("Já existe 1 folha de tratamento neste dia. Deseja preencher outra mesmo assim?", "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
					if (flag2)
					{
						this.nova();
					}
				}
				else
				{
					this.nova();
				}
				this.actualiza_dgview_j1(this.sqlstr_j1);
			}
			bool checked2 = this.rb_j2.Checked;
			if (checked2)
			{
				DataSet ds2 = new DataSet();
				string sql2 = "select * from folhas_trat_j2 where dia_ano='" + this.dia_ano + "' and suprimido_por_atu='' and year(data_hora_cri) = YEAR(CURDATE())";
				ds2 = acesso_bd.obter_dados(sql2, "folhas_trat_j2");
				bool flag3 = ds2.Tables[0].Rows.Count >= 1;
				if (flag3)
				{
					bool flag4 = MessageBox.Show("Já existe 1 folha de tratamento neste dia. Deseja preencher outra mesmo assim?", "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
					if (flag4)
					{
						this.nova();
					}
				}
				else
				{
					this.nova();
				}
				this.actualiza_dgview_j2(this.sqlstr_j2);
			}
			bool checked3 = this.rb_n.Checked;
			if (checked3)
			{
				DataSet ds3 = new DataSet();
				string sql3 = "select * from folhas_trat_n where dia_ano='" + this.dia_ano + "' and suprimido_por_atu='' and year(data_hora_cri) = YEAR(CURDATE())";
				ds3 = acesso_bd.obter_dados(sql3, "folhas_trat_n");
				bool flag5 = ds3.Tables[0].Rows.Count >= 1;
				if (flag5)
				{
					bool flag6 = MessageBox.Show("Já existe 1 folha de tratamento neste dia. Deseja preencher outra mesmo assim?", "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
					if (flag6)
					{
						this.nova();
					}
				}
				else
				{
					this.nova();
				}
				this.actualiza_dgview_n(this.sqlstr_n);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00016C64 File Offset: 0x00014E64
		public void nova()
		{
			DataSet ds = new DataSet();
			string datadodia = Conversions.ToString(DateTime.Today);
			bool @checked = this.rb_j1.Checked;
			if (@checked)
			{
				string sql = string.Concat(new string[]
				{
					"insert into folhas_trat_j1 (data_dia,dia_ano) values ('",
					datadodia,
					"','",
					this.dia_ano,
					"')"
				});
				acesso_bd.inserir_logs(sql, "folhas_trat_j1");
				sql = "select idfolhas_trat_j1 from folhas_trat_j1 order by idfolhas_trat_j1 desc limit 1";
				ds = acesso_bd.obter_dados(sql, "folhas_trat_j1");
				string idfolhas_trat_j = ds.Tables[0].Rows[0][0].ToString();
				this.nova_ou_editada = true;
				MyProject.Forms.Folha_Trat_J1.idfolhas_trat_j1 = idfolhas_trat_j;
				MyProject.Forms.Folha_Trat_J1.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_J1.Show();
			}
			bool checked2 = this.rb_j2.Checked;
			if (checked2)
			{
				string sql = string.Concat(new string[]
				{
					"insert into folhas_trat_j2 (data_dia,dia_ano) values ('",
					datadodia,
					"','",
					this.dia_ano,
					"')"
				});
				acesso_bd.inserir_logs(sql, "folhas_trat_j2");
				sql = "select idfolhas_trat_j2 from folhas_trat_j2 order by idfolhas_trat_j2 desc limit 1";
				ds = acesso_bd.obter_dados(sql, "folhas_trat_j2");
				string idfolhas_trat_j2 = ds.Tables[0].Rows[0][0].ToString();
				this.nova_ou_editada = true;
				MyProject.Forms.Folha_Trat_J2.idfolhas_trat_j2 = idfolhas_trat_j2;
				MyProject.Forms.Folha_Trat_J2.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_J2.Show();
			}
			bool checked3 = this.rb_n.Checked;
			if (checked3)
			{
				string sql = string.Concat(new string[]
				{
					"insert into folhas_trat_n (data_dia,dia_ano) values ('",
					datadodia,
					"','",
					this.dia_ano,
					"')"
				});
				acesso_bd.inserir_logs(sql, "folhas_trat_n");
				sql = "select idfolhas_trat_n from folhas_trat_n order by idfolhas_trat_n desc limit 1";
				ds = acesso_bd.obter_dados(sql, "folhas_trat_n");
				string idfolhas_trat_n = ds.Tables[0].Rows[0][0].ToString();
				this.nova_ou_editada = true;
				MyProject.Forms.Folha_Trat_N.idfolhas_trat_n = idfolhas_trat_n;
				MyProject.Forms.Folha_Trat_N.MdiParent = MyProject.Forms.Menu_app;
				MyProject.Forms.Folha_Trat_N.Show();
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00016EE4 File Offset: 0x000150E4
		private void Bt_suprimir_Click(object sender, EventArgs e)
		{
			bool @checked = this.rb_j1.Checked;
			if (@checked)
			{
				this.idfolhas_trat_j1 = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_j1"].Value.ToString();
				bool flag = MessageBox.Show("Deseja eliminar a folha seleccionada????", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes;
				if (flag)
				{
					DataSet ds = new DataSet();
					string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_j1 set suprimido_por_atu='", this.atu_login), "', data_hora_sup=LOCALTIME() where idfolhas_trat_j1 ='"), this.idfolhas_trat_j1), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_j1");
				}
				this.actualiza_dgview_j1(this.sqlstr_j1);
			}
			bool checked2 = this.rb_j2.Checked;
			if (checked2)
			{
				this.idfolhas_trat_j2 = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_j2"].Value.ToString();
				bool flag2 = MessageBox.Show("Deseja eliminar a folha seleccionada????", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes;
				if (flag2)
				{
					DataSet ds2 = new DataSet();
					string sql2 = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_j2 set suprimido_por_atu='", this.atu_login), "', data_hora_sup=LOCALTIME() where idfolhas_trat_j2 ='"), this.idfolhas_trat_j2), "'"));
					acesso_bd.inserir_logs(sql2, "folhas_trat_j2");
				}
				this.actualiza_dgview_j2(this.sqlstr_j2);
			}
			bool checked3 = this.rb_n.Checked;
			if (checked3)
			{
				this.idfolhas_trat_n = this.DataGridView1.SelectedRows[0].Cells["idfolhas_trat_n"].Value.ToString();
				bool flag3 = MessageBox.Show("Deseja eliminar a folha seleccionada????", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes;
				if (flag3)
				{
					DataSet ds3 = new DataSet();
					string sql3 = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set suprimido_por_atu='", this.atu_login), "', data_hora_sup=LOCALTIME() where idfolhas_trat_n ='"), this.idfolhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql3, "folhas_trat_n");
				}
				this.actualiza_dgview_n(this.sqlstr_n);
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0001711C File Offset: 0x0001531C
		private void fechar()
		{
			MyProject.Forms.Menu_app.FolhasTratamentoToolStripMenuItem.Enabled = true;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Rb_n_CheckedChanged(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x040000D1 RID: 209
		public string sqlstr_j1;

		// Token: 0x040000D2 RID: 210
		public string sqlstr_j2;

		// Token: 0x040000D3 RID: 211
		public string sqlstr_n;

		// Token: 0x040000D4 RID: 212
		public string idfolhas_trat_j1;

		// Token: 0x040000D5 RID: 213
		public string idfolhas_trat_j2;

		// Token: 0x040000D6 RID: 214
		public string idfolhas_trat_n;

		// Token: 0x040000D7 RID: 215
		public bool nova_ou_editada;

		// Token: 0x040000D8 RID: 216
		public string ver;

		// Token: 0x040000D9 RID: 217
		public object atu_login;

		// Token: 0x040000DA RID: 218
		public string dia_sem;

		// Token: 0x040000DB RID: 219
		public string dia_ano;

		// Token: 0x040000DC RID: 220
		public string hora_actual;
	}
}
