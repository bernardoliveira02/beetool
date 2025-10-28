using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x0200000B RID: 11
	[DesignerGenerated]
	public partial class Chamadas : Form
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x0000794A File Offset: 0x00005B4A
		public Chamadas()
		{
			base.KeyDown += this.Form1_KeyDown;
			this.InitializeComponent();
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00007F27 File Offset: 0x00006127
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00007F31 File Offset: 0x00006131
		internal virtual DateTimePicker DateTimePicker1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00007F3A File Offset: 0x0000613A
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00007F44 File Offset: 0x00006144
		internal virtual Button Chamadasfechadas
		{
			[CompilerGenerated]
			get
			{
				return this._Chamadasfechadas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Chamadasfechadas_Click);
				Button chamadasfechadas = this._Chamadasfechadas;
				if (chamadasfechadas != null)
				{
					chamadasfechadas.Click -= value2;
				}
				this._Chamadasfechadas = value;
				chamadasfechadas = this._Chamadasfechadas;
				if (chamadasfechadas != null)
				{
					chamadasfechadas.Click += value2;
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00007F87 File Offset: 0x00006187
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00007F94 File Offset: 0x00006194
		internal virtual Button Chamadasporfechar
		{
			[CompilerGenerated]
			get
			{
				return this._Chamadasporfechar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Chamadasporfechar_Click);
				Button chamadasporfechar = this._Chamadasporfechar;
				if (chamadasporfechar != null)
				{
					chamadasporfechar.Click -= value2;
				}
				this._Chamadasporfechar = value;
				chamadasporfechar = this._Chamadasporfechar;
				if (chamadasporfechar != null)
				{
					chamadasporfechar.Click += value2;
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00007FD7 File Offset: 0x000061D7
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00007FE4 File Offset: 0x000061E4
		internal virtual Button Sair
		{
			[CompilerGenerated]
			get
			{
				return this._Sair;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Sair_Click);
				Button sair = this._Sair;
				if (sair != null)
				{
					sair.Click -= value2;
				}
				this._Sair = value;
				sair = this._Sair;
				if (sair != null)
				{
					sair.Click += value2;
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00008027 File Offset: 0x00006227
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00008034 File Offset: 0x00006234
		internal virtual Button FecharChamada
		{
			[CompilerGenerated]
			get
			{
				return this._FecharChamada;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.FecharChamada_Click);
				Button fecharChamada = this._FecharChamada;
				if (fecharChamada != null)
				{
					fecharChamada.Click -= value2;
				}
				this._FecharChamada = value;
				fecharChamada = this._FecharChamada;
				if (fecharChamada != null)
				{
					fecharChamada.Click += value2;
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00008077 File Offset: 0x00006277
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00008084 File Offset: 0x00006284
		internal virtual CheckedListBox CheckedListBox1
		{
			[CompilerGenerated]
			get
			{
				return this._CheckedListBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.checkedListBox1_DoubleClick1);
				CheckedListBox checkedListBox = this._CheckedListBox1;
				if (checkedListBox != null)
				{
					checkedListBox.DoubleClick -= value2;
				}
				this._CheckedListBox1 = value;
				checkedListBox = this._CheckedListBox1;
				if (checkedListBox != null)
				{
					checkedListBox.DoubleClick += value2;
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000080C7 File Offset: 0x000062C7
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x000080D1 File Offset: 0x000062D1
		internal virtual CheckedListBox CheckedListBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000080DA File Offset: 0x000062DA
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x000080E4 File Offset: 0x000062E4
		internal virtual Button todas_chamadas_fechadas
		{
			[CompilerGenerated]
			get
			{
				return this._todas_chamadas_fechadas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.todas_chamadas_fechadas_Click);
				Button todas_chamadas_fechadas = this._todas_chamadas_fechadas;
				if (todas_chamadas_fechadas != null)
				{
					todas_chamadas_fechadas.Click -= value2;
				}
				this._todas_chamadas_fechadas = value;
				todas_chamadas_fechadas = this._todas_chamadas_fechadas;
				if (todas_chamadas_fechadas != null)
				{
					todas_chamadas_fechadas.Click += value2;
				}
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00008128 File Offset: 0x00006328
		protected override void OnLoad(EventArgs e)
		{
			Screen scr = Screen.FromPoint(base.Location);
			base.Location = new Point(checked(scr.WorkingArea.Right - base.Width), scr.WorkingArea.Top);
			base.OnLoad(e);
			this.FecharChamada.Enabled = false;
			this.Actualizar_Checkedbox();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00008190 File Offset: 0x00006390
		private void Actualizar_Checkedbox()
		{
			this.CheckedListBox1.Items.Clear();
			this.CheckedListBox2.Items.Clear();
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = string.Concat(new string[]
			{
				"SELECT * FROM sav_util where fechada =\"0\" and atu_login='",
				this.ValorRecebido,
				"'  and atu_login='",
				this.ValorRecebido,
				"' and data_hora_ins like '",
				this.DateTimePicker1.Value.ToString("yyyy-MM-dd"),
				"%'"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "sav_util");
			checked
			{
				int num = ds.Tables["sav_util"].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					this.CheckedListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["sav_util"].Rows[i][3], "  -  "), ds.Tables["sav_util"].Rows[i][5]));
					this.CheckedListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["sav_util"].Rows[i][0]));
				}
				MyProject.Forms.mostrar_chamadas.ValorRecebido_idsav_util = this.idsav_util;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00008334 File Offset: 0x00006534
		public void Chamadas_Por_Fechar()
		{
			this.CheckedListBox1.Items.Clear();
			this.CheckedListBox2.Items.Clear();
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = string.Concat(new string[]
			{
				"SELECT * FROM sav_util where fechada =\"0\" and atu_login='",
				this.ValorRecebido,
				"' and data_hora_fec like '",
				this.DateTimePicker1.Value.ToString("yyyy-MM-dd"),
				"%'"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "sav_util");
			checked
			{
				int num = ds.Tables["sav_util"].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					this.CheckedListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["sav_util"].Rows[i][3], "  -  "), ds.Tables["sav_util"].Rows[i][5]));
					this.CheckedListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["sav_util"].Rows[i][0]));
				}
				MyProject.Forms.mostrar_chamadas.ValorRecebido_idsav_util = this.idsav_util;
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000084C4 File Offset: 0x000066C4
		private void Chamadasporfechar_Click(object sender, EventArgs e)
		{
			this.CheckedListBox1.Items.Clear();
			this.CheckedListBox2.Items.Clear();
			this.FecharChamada.Enabled = true;
			this.Actualizar_Checkedbox();
			bool flag = this.CheckedListBox1.Items.Count == 0;
			if (flag)
			{
				this.FecharChamada.Enabled = false;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00008530 File Offset: 0x00006730
		private void Chamadasfechadas_Click(object sender, EventArgs e)
		{
			this.CheckedListBox1.Items.Clear();
			this.CheckedListBox2.Items.Clear();
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = string.Concat(new string[]
			{
				"SELECT * FROM sav_util where fechada =\"1\"  and atu_login='",
				this.ValorRecebido,
				"' and data_hora_fec like '",
				this.DateTimePicker1.Value.ToString("yyyy-MM-dd"),
				"%'"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "sav_util");
			checked
			{
				int num = ds.Tables["sav_util"].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					this.CheckedListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["sav_util"].Rows[i][3], "  -  "), ds.Tables["sav_util"].Rows[i][5]));
					this.CheckedListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["sav_util"].Rows[i][0]));
				}
				MyProject.Forms.mostrar_chamadas.ValorRecebido_idsav_util = this.idsav_util;
				this.FecharChamada.Enabled = false;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000086D0 File Offset: 0x000068D0
		private void Sair_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.Util.Show();
			MyProject.Forms.Util.CheckedListBox1.Items.Clear();
			MyProject.Forms.Util.CheckedListBox2.Items.Clear();
			MyProject.Forms.Util.Actualizar_Checkedbox();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000873C File Offset: 0x0000693C
		private void FecharChamada_Click(object sender, EventArgs e)
		{
			bool flag = this.CheckedListBox1.CheckedItems.Count > 0;
			checked
			{
				if (flag)
				{
					int num = this.CheckedListBox1.Items.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						bool itemChecked = this.CheckedListBox1.GetItemChecked(i);
						if (itemChecked)
						{
							string idfechar = this.CheckedListBox2.Items[i].ToString();
							DataSet ds = new DataSet();
							string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
							MySqlConnection cnn = new MySqlConnection(connectionString);
							cnn.Open();
							string sql = "update sav_util set data_hora_fec=LOCALTIME(), fechada = 1 where idsav_util ='" + idfechar + "'";
							MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
							dscmd.Fill(ds);
							cnn.Close();
						}
					}
					Interaction.MsgBox("FECHADA!!!", MsgBoxStyle.OkOnly, null);
					this.Actualizar_Checkedbox();
				}
				else
				{
					Interaction.MsgBox("Nenhuma seleccionada!!!", MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00008828 File Offset: 0x00006A28
		private void checkedListBox1_DoubleClick1(object sender, EventArgs e)
		{
			checked
			{
				int num = this.CheckedListBox1.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					bool itemChecked = this.CheckedListBox1.GetItemChecked(i);
					if (itemChecked)
					{
						List<mostrar_chamadas> newForm = new List<mostrar_chamadas>();
						newForm.Add(new mostrar_chamadas());
						newForm[0].ValorRecebido_idsav_util = this.CheckedListBox2.Items[i].ToString();
						newForm[0].ValorRecebido = this.ValorRecebido;
						newForm[0].Show();
					}
				}
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000088BC File Offset: 0x00006ABC
		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				base.Close();
				MyProject.Forms.Util.Show();
				MyProject.Forms.Util.CheckedListBox1.Items.Clear();
				MyProject.Forms.Util.CheckedListBox2.Items.Clear();
				MyProject.Forms.Util.Actualizar_Checkedbox();
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00008938 File Offset: 0x00006B38
		private void todas_chamadas_fechadas_Click(object sender, EventArgs e)
		{
			this.CheckedListBox1.Items.Clear();
			this.CheckedListBox2.Items.Clear();
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT * FROM sav_util where fechada =\"1\" and data_hora_ins like '" + this.DateTimePicker1.Value.ToString("yyyy-MM-dd") + "%'";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "sav_util");
			checked
			{
				int num = ds.Tables["sav_util"].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					this.CheckedListBox1.Items.Add(Operators.ConcatenateObject(Operators.ConcatenateObject(ds.Tables["sav_util"].Rows[i][3], "  -  "), ds.Tables["sav_util"].Rows[i][5]));
					this.CheckedListBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["sav_util"].Rows[i][0]));
				}
				MyProject.Forms.mostrar_chamadas.ValorRecebido_idsav_util = this.idsav_util;
			}
		}

		// Token: 0x04000038 RID: 56
		private string idsav_util;

		// Token: 0x04000039 RID: 57
		public string ValorRecebido;
	}
}
