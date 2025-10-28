using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x02000021 RID: 33
	[DesignerGenerated]
	public partial class Papel_Hist_Mov : Form
	{
		// Token: 0x06000906 RID: 2310 RVA: 0x0005FD7C File Offset: 0x0005DF7C
		public Papel_Hist_Mov()
		{
			base.Load += this.Papel_Hist_Mov_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.sqlstr = "select tipo_papel, quantidade, operacao, atu, data_hora from papel_logs";
			this.InitializeComponent();
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x000602B4 File Offset: 0x0005E4B4
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x000602BE File Offset: 0x0005E4BE
		internal virtual DataGridView DataGridView2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x000602C7 File Offset: 0x0005E4C7
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x000602D4 File Offset: 0x0005E4D4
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

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00060317 File Offset: 0x0005E517
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00060321 File Offset: 0x0005E521
		internal virtual PictureBox PictureBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0006032A File Offset: 0x0005E52A
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x00060334 File Offset: 0x0005E534
		internal virtual Label Hist_Mov { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06000911 RID: 2321 RVA: 0x0006033D File Offset: 0x0005E53D
		private void Papel_Hist_Mov_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.HistoricosdemovimentosPapelToolStripMenuItem.Enabled = false;
			this.actualizar(this.sqlstr);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00060364 File Offset: 0x0005E564
		public void carrega_lista(ref ComboBox obj_cb, string sql_select, string tabela)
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

		// Token: 0x06000913 RID: 2323 RVA: 0x000603D8 File Offset: 0x0005E5D8
		public void actualizar(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " order by data_hora desc limit 10;", "data_hora");
			this.DataGridView2.DataSource = ds.Tables[0];
			this.DataGridView2.Columns[0].HeaderText = "Tipo";
			this.DataGridView2.Columns[0].Width = 70;
			this.DataGridView2.Columns[1].HeaderText = "Quantidade";
			this.DataGridView2.Columns[1].Width = 65;
			this.DataGridView2.Columns[2].HeaderText = "Operação";
			this.DataGridView2.Columns[2].Width = 90;
			this.DataGridView2.Columns[3].HeaderText = "Atu";
			this.DataGridView2.Columns[3].Width = 70;
			this.DataGridView2.Columns[4].HeaderText = "Data";
			this.DataGridView2.Columns[4].Width = 95;
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00060523 File Offset: 0x0005E723
		private void fechar()
		{
			MyProject.Forms.Menu_app.HistoricosdemovimentosPapelToolStripMenuItem.Enabled = true;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0006053C File Offset: 0x0005E73C
		private void FecharHist_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.Menu_app.HistoricosdemovimentosPapelToolStripMenuItem.Enabled = true;
		}

		// Token: 0x0400044F RID: 1103
		private object atu_login;

		// Token: 0x04000450 RID: 1104
		private string sqlstr;
	}
}
