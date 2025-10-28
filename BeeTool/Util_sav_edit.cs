using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x02000028 RID: 40
	[DesignerGenerated]
	public partial class Util_sav_edit : Form
	{
		// Token: 0x06000A99 RID: 2713 RVA: 0x0006B90C File Offset: 0x00069B0C
		public Util_sav_edit()
		{
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			base.Load += this.util_sav_edit_Load;
			this.InitializeComponent();
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x0006C155 File Offset: 0x0006A355
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x0006C160 File Offset: 0x0006A360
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
				MouseEventHandler value2 = delegate(object a0, MouseEventArgs a1)
				{
					this.textbox1_mouseclick();
				};
				KeyEventHandler value3 = new KeyEventHandler(this.escape_keydown);
				KeyEventHandler value4 = new KeyEventHandler(this.enter_keydown);
				TextBox textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.MouseClick -= value2;
					textBox.KeyDown -= value3;
					textBox.KeyDown -= value4;
				}
				this._TextBox1 = value;
				textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.MouseClick += value2;
					textBox.KeyDown += value3;
					textBox.KeyDown += value4;
				}
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x0006C1D9 File Offset: 0x0006A3D9
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x0006C1E4 File Offset: 0x0006A3E4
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
				MouseEventHandler value2 = delegate(object a0, MouseEventArgs a1)
				{
					this.textbox2_mouseclick();
				};
				KeyEventHandler value3 = new KeyEventHandler(this.escape_keydown);
				KeyEventHandler value4 = new KeyEventHandler(this.enter_keydown);
				TextBox textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.MouseClick -= value2;
					textBox.KeyDown -= value3;
					textBox.KeyDown -= value4;
				}
				this._TextBox2 = value;
				textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.MouseClick += value2;
					textBox.KeyDown += value3;
					textBox.KeyDown += value4;
				}
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0006C25D File Offset: 0x0006A45D
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x0006C268 File Offset: 0x0006A468
		internal virtual TextBox TextBox3
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = delegate(object a0, MouseEventArgs a1)
				{
					this.textbox3_mouseclick();
				};
				KeyEventHandler value3 = new KeyEventHandler(this.escape_keydown);
				KeyEventHandler value4 = new KeyEventHandler(this.enter_keydown);
				TextBox textBox = this._TextBox3;
				if (textBox != null)
				{
					textBox.MouseClick -= value2;
					textBox.KeyDown -= value3;
					textBox.KeyDown -= value4;
				}
				this._TextBox3 = value;
				textBox = this._TextBox3;
				if (textBox != null)
				{
					textBox.MouseClick += value2;
					textBox.KeyDown += value3;
					textBox.KeyDown += value4;
				}
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0006C2E1 File Offset: 0x0006A4E1
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x0006C2EB File Offset: 0x0006A4EB
		internal virtual Label label_atu { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0006C2F4 File Offset: 0x0006A4F4
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x0006C300 File Offset: 0x0006A500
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
				DataGridViewBindingCompleteEventHandler value2 = new DataGridViewBindingCompleteEventHandler(this.DataGridView1_DataBindingComplete);
				DataGridViewCellEventHandler value3 = new DataGridViewCellEventHandler(this.DataGridView1_CellClick);
				DataGridView dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.DataBindingComplete -= value2;
					dataGridView.CellClick -= value3;
				}
				this._DataGridView1 = value;
				dataGridView = this._DataGridView1;
				if (dataGridView != null)
				{
					dataGridView.DataBindingComplete += value2;
					dataGridView.CellClick += value3;
				}
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0006C35E File Offset: 0x0006A55E
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x0006C368 File Offset: 0x0006A568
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

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0006C3AB File Offset: 0x0006A5AB
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x0006C3B8 File Offset: 0x0006A5B8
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
				EventHandler value2 = new EventHandler(this.Modificar_Click);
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

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x0006C3FB File Offset: 0x0006A5FB
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x0006C408 File Offset: 0x0006A608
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
				EventHandler value2 = new EventHandler(this.Eliminar_Click);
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

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x0006C44B File Offset: 0x0006A64B
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x0006C458 File Offset: 0x0006A658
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
				EventHandler value2 = delegate(object a0, EventArgs a1)
				{
					this.Limpar_Click();
				};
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

		// Token: 0x06000AAE RID: 2734 RVA: 0x0006C49C File Offset: 0x0006A69C
		private void fechar()
		{
			MyProject.Forms.Util.Enabled = true;
			MyProject.Forms.Util.ComboBox1.Text = "";
			MyProject.Forms.Util.ComboBox1.Select();
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0006C4EC File Offset: 0x0006A6EC
		private void util_sav_edit_Load(object sender, EventArgs e)
		{
			this.Modificar.Enabled = false;
			this.Eliminar.Enabled = false;
			this.Limpar.Enabled = false;
			this.TextBox1.Enabled = false;
			this.TextBox2.Enabled = false;
			this.TextBox3.Enabled = false;
			this.block2();
			this.modificar_block();
			string strHostName = Dns.GetHostName();
			this.strUser = strHostName.Replace("w3124", "");
			this.label_atu.Text = this.strUser;
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT * FROM prob_soluc order by exemplos asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "exemplos");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].Width = 150;
			this.DataGridView1.Columns[2].Width = 230;
			this.DataGridView1.Columns[3].Width = 230;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0006C700 File Offset: 0x0006A900
		public void actualizar()
		{
			this.block2();
			this.Inserir.Enabled = true;
			this.TextBox1.Enabled = false;
			this.TextBox2.Enabled = false;
			this.TextBox3.Enabled = false;
			this.TextBox1.Text = "Exemplos";
			this.TextBox2.Text = "Problema";
			this.TextBox3.Text = "Solução";
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT * FROM prob_soluc order by exemplos asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "exemplos");
			cnn.Close();
			this.DataGridView1.DataSource = ds.Tables[0];
			cnn.Dispose();
			this.DataGridView1.Columns[0].Visible = false;
			this.DataGridView1.Columns[1].Width = 150;
			this.DataGridView1.Columns[2].Width = 230;
			this.DataGridView1.Columns[3].Width = 230;
			checked
			{
				int num = this.DataGridView1.ColumnCount - 1;
				for (int i = 0; i <= num; i++)
				{
					string inicial = this.DataGridView1.Columns[i].HeaderText.Substring(0, 1);
					string rest = this.DataGridView1.Columns[i].HeaderText.Substring(1, this.DataGridView1.Columns[i].HeaderText.Length - 1);
					this.DataGridView1.Columns[i].HeaderText = inicial.ToUpper() + rest.ToLower();
				}
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0006C8F4 File Offset: 0x0006AAF4
		private void textbox1_mouseclick()
		{
			bool flag = Operators.CompareString(this.TextBox1.Text, "Exemplos", false) == 0;
			if (flag)
			{
				this.TextBox1.Clear();
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0006C930 File Offset: 0x0006AB30
		private void textbox2_mouseclick()
		{
			bool flag = Operators.CompareString(this.TextBox2.Text, "Problema", false) == 0;
			if (flag)
			{
				this.TextBox2.Clear();
			}
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0006C96C File Offset: 0x0006AB6C
		private void textbox3_mouseclick()
		{
			bool flag = Operators.CompareString(this.TextBox3.Text, "Solução", false) == 0;
			if (flag)
			{
				this.TextBox3.Clear();
			}
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0006C9A8 File Offset: 0x0006ABA8
		private void DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			DataGridView gridView = (DataGridView)sender;
			gridView.ClearSelection();
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0006C9C4 File Offset: 0x0006ABC4
		private void Inserir_Click(object sender, EventArgs e)
		{
			bool flag = this.modificar_1clik;
			if (flag)
			{
				bool flag2 = Operators.CompareString(this.TextBox1.Text, "", false) == 0 | Operators.CompareString(this.TextBox2.Text, "", false) == 0 | Operators.CompareString(this.TextBox3.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Todos os campos têm que ser preenchidos!!!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag3 = MessageBox.Show("Deseja inserir dados na Base de Dados?", "Inserir", MessageBoxButtons.YesNo) == DialogResult.Yes;
					if (flag3)
					{
						DataSet ds = new DataSet();
						string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
						MySqlConnection cnn = new MySqlConnection(connectionString);
						cnn.Open();
						string sql = string.Concat(new string[]
						{
							"insert into prob_soluc (exemplos, problema, solucao) values ('",
							this.TextBox1.Text,
							"','",
							this.TextBox2.Text,
							"','",
							this.TextBox3.Text,
							"')"
						});
						MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
						dscmd.Fill(ds, "prob_soluc");
						cnn.Close();
						Interaction.MsgBox("Inserido com sucesso!!!", MsgBoxStyle.OkOnly, null);
						this.modificar_block();
						this.actualizar();
						this.DataGridView1.Refresh();
					}
					else
					{
						this.block2();
						this.TextBox1.Enabled = false;
						this.TextBox2.Enabled = false;
						this.TextBox3.Enabled = false;
						this.TextBox1.Text = "Exemplos";
						this.TextBox2.Text = "Problema";
						this.TextBox3.Text = "Solução";
						this.DataGridView1.Refresh();
						this.modificar_block();
					}
				}
			}
			else
			{
				this.block2();
				this.TextBox1.Enabled = true;
				this.TextBox1.ForeColor = Color.Black;
				this.TextBox2.Enabled = true;
				this.TextBox2.ForeColor = Color.Black;
				this.TextBox3.Enabled = true;
				this.TextBox3.ForeColor = Color.Black;
				this.TextBox1.Text = "Exemplos";
				this.TextBox2.Text = "Problema";
				this.TextBox3.Text = "Solução";
				bool enabled = this.TextBox1.Enabled;
				if (enabled)
				{
					this.Limpar.Enabled = true;
				}
				this.modificar_1clik = true;
			}
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0006CC58 File Offset: 0x0006AE58
		private void escape_keydown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0006CC80 File Offset: 0x0006AE80
		private void enter_keydown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode == Keys.Return)
			{
				this.Inserir.PerformClick();
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0006CCB0 File Offset: 0x0006AEB0
		private void Modificar_Click(object sender, EventArgs e)
		{
			bool flag = this.modificar_1clik;
			if (flag)
			{
				bool flag2 = Operators.CompareString(this.TextBox1.Text, "", false) == 0 | Operators.CompareString(this.TextBox2.Text, "", false) == 0 | Operators.CompareString(this.TextBox3.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Todos os campos têm que ser preenchidos!!!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					string prob_soluc_id = this.DataGridView1.CurrentRow.Cells[0].Value.ToString();
					DataSet ds = new DataSet();
					string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
					MySqlConnection cnn = new MySqlConnection(connectionString);
					cnn.Open();
					string sql = string.Concat(new string[]
					{
						"update prob_soluc set exemplos='",
						this.TextBox1.Text,
						"', problema='",
						this.TextBox2.Text,
						"',solucao='",
						this.TextBox3.Text,
						"'where prob_soluc_id ='",
						prob_soluc_id,
						"'"
					});
					MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
					dscmd.Fill(ds);
					Interaction.MsgBox("Linha modificada!!!", MsgBoxStyle.OkOnly, null);
					this.modificar_block();
					this.actualizar();
				}
			}
			else
			{
				bool flag3 = MessageBox.Show("Deseja efectuar modificações a esta linha?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes;
				if (flag3)
				{
					this.modificar_1clik = true;
					this.Eliminar.Enabled = false;
					this.Inserir.Enabled = false;
					this.TextBox1.Enabled = true;
					this.TextBox1.ForeColor = Color.Black;
					this.TextBox2.Enabled = true;
					this.TextBox2.ForeColor = Color.Black;
					this.TextBox3.Enabled = true;
					this.TextBox3.ForeColor = Color.Black;
				}
				else
				{
					this.Modificar.Enabled = false;
				}
			}
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0006CEB1 File Offset: 0x0006B0B1
		private void modificar_block()
		{
			this.modificar_1clik = false;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0006CEBC File Offset: 0x0006B0BC
		private void Eliminar_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("Deseja mesmo apagar a linha seleccionada???", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes;
			if (flag)
			{
				this.resultado = this.DataGridView1.SelectedRows[0].Cells[3].Value.ToString();
				DataSet ds = new DataSet();
				string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
				MySqlConnection cnn = new MySqlConnection(connectionString);
				cnn.Open();
				string sql = "delete from prob_soluc where solucao ='" + this.resultado + "' ";
				MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
				dscmd.Fill(ds, "prob_soluc");
				cnn.Close();
				this.actualizar();
			}
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0006CF69 File Offset: 0x0006B169
		private void Limpar_Click()
		{
			this.TextBox1.Clear();
			this.TextBox2.Clear();
			this.TextBox3.Clear();
			this.TextBox1.Focus();
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0006CF9C File Offset: 0x0006B19C
		private void block2()
		{
			this.Eliminar.Enabled = false;
			this.Modificar.Enabled = false;
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0006CFBC File Offset: 0x0006B1BC
		private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			this.Eliminar.Enabled = true;
			this.Modificar.Enabled = true;
			this.Inserir.Enabled = true;
			this.TextBox1.Enabled = false;
			this.TextBox2.Enabled = false;
			this.TextBox3.Enabled = false;
			string cell = this.DataGridView1.CurrentRow.Cells[1].Value.ToString();
			string cell2 = this.DataGridView1.CurrentRow.Cells[2].Value.ToString();
			string cell3 = this.DataGridView1.CurrentRow.Cells[3].Value.ToString();
			this.TextBox1.Text = cell;
			this.TextBox2.Text = cell2;
			this.TextBox3.Text = cell3;
			this.modificar_block();
		}

		// Token: 0x040004E9 RID: 1257
		public string strUser;

		// Token: 0x040004EA RID: 1258
		public string ip;

		// Token: 0x040004EB RID: 1259
		public string resultado;

		// Token: 0x040004EC RID: 1260
		public string block;

		// Token: 0x040004ED RID: 1261
		public bool modificar_1clik;
	}
}
