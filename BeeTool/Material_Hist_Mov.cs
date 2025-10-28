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
	// Token: 0x0200001A RID: 26
	[DesignerGenerated]
	public partial class Material_Hist_Mov : Form
	{
		// Token: 0x06000772 RID: 1906 RVA: 0x000539C0 File Offset: 0x00051BC0
		public Material_Hist_Mov()
		{
			base.Load += this.Material_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.sqlstr = "select tipo_material, quantidade, departamento, empresa, operacao, atu, data_hora from material_logs";
			this.InitializeComponent();
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x000541EB File Offset: 0x000523EB
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x000541F8 File Offset: 0x000523F8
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

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0005423B File Offset: 0x0005243B
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x00054245 File Offset: 0x00052445
		internal virtual DataGridView DataGridView2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0005424E File Offset: 0x0005244E
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x00054258 File Offset: 0x00052458
		internal virtual PictureBox PictureBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00054261 File Offset: 0x00052461
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x0005426B File Offset: 0x0005246B
		internal virtual PictureBox PictureBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00054274 File Offset: 0x00052474
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x0005427E File Offset: 0x0005247E
		internal virtual PictureBox PictureBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00054287 File Offset: 0x00052487
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x00054291 File Offset: 0x00052491
		internal virtual PictureBox PictureBox4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0005429A File Offset: 0x0005249A
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x000542A4 File Offset: 0x000524A4
		internal virtual PictureBox PictureBox5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x000542AD File Offset: 0x000524AD
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x000542B7 File Offset: 0x000524B7
		internal virtual Label Hist_Mov_Mat { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06000785 RID: 1925 RVA: 0x000542C0 File Offset: 0x000524C0
		private void Material_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.HistoricosdemovimentosMaterialToolStripMenuItem.Enabled = false;
			this.actualizar(this.sqlstr);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000542E8 File Offset: 0x000524E8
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

		// Token: 0x06000787 RID: 1927 RVA: 0x0005435C File Offset: 0x0005255C
		public void actualizar(string sql_select)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select + " where data_hora >= DATE_SUB(CURDATE(), INTERVAL 3 MONTH) order by data_hora desc;", "data_hora");
			this.DataGridView2.DataSource = ds.Tables[0];
			this.DataGridView2.Columns[0].HeaderText = "Tipo";
			this.DataGridView2.Columns[0].Width = 155;
			this.DataGridView2.Columns[1].HeaderText = "Quantidade";
			this.DataGridView2.Columns[1].Width = 65;
			this.DataGridView2.Columns[2].HeaderText = "Departamento";
			this.DataGridView2.Columns[2].Width = 85;
			this.DataGridView2.Columns[3].HeaderText = "Empresa";
			this.DataGridView2.Columns[3].Width = 85;
			this.DataGridView2.Columns[4].HeaderText = "Operação";
			this.DataGridView2.Columns[4].Width = 85;
			this.DataGridView2.Columns[5].HeaderText = "Atu";
			this.DataGridView2.Columns[5].Width = 60;
			this.DataGridView2.Columns[6].HeaderText = "Data";
			this.DataGridView2.Columns[6].Width = 95;
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00054514 File Offset: 0x00052714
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

		// Token: 0x06000789 RID: 1929 RVA: 0x0005472D File Offset: 0x0005292D
		private void fechar()
		{
			MyProject.Forms.Menu_app.HistoricosdemovimentosMaterialToolStripMenuItem.Enabled = true;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00054746 File Offset: 0x00052946
		private void FecharHist_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.Menu_app.HistoricosdemovimentosMaterialToolStripMenuItem.Enabled = true;
		}

		// Token: 0x040003A5 RID: 933
		private object atu_login;

		// Token: 0x040003A6 RID: 934
		private string sqlstr;
	}
}
