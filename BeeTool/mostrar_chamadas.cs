using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace BeeTool
{
	// Token: 0x0200001E RID: 30
	[DesignerGenerated]
	public partial class mostrar_chamadas : Form
	{
		// Token: 0x06000871 RID: 2161 RVA: 0x0005ACD4 File Offset: 0x00058ED4
		public mostrar_chamadas()
		{
			base.Load += this.mostrar_chamadas_Load;
			this.InitializeComponent();
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x0005B725 File Offset: 0x00059925
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x0005B72F File Offset: 0x0005992F
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x0005B738 File Offset: 0x00059938
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x0005B742 File Offset: 0x00059942
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x0005B74B File Offset: 0x0005994B
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x0005B755 File Offset: 0x00059955
		internal virtual TextBox TextBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x0005B75E File Offset: 0x0005995E
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x0005B768 File Offset: 0x00059968
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x0005B771 File Offset: 0x00059971
		// (set) Token: 0x0600087D RID: 2173 RVA: 0x0005B77B File Offset: 0x0005997B
		internal virtual TextBox TextBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x0005B784 File Offset: 0x00059984
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x0005B78E File Offset: 0x0005998E
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x0005B797 File Offset: 0x00059997
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x0005B7A1 File Offset: 0x000599A1
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0005B7AA File Offset: 0x000599AA
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x0005B7B4 File Offset: 0x000599B4
		internal virtual Button edit_chamada
		{
			[CompilerGenerated]
			get
			{
				return this._edit_chamada;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.edit_chamada_Click);
				Button edit_chamada = this._edit_chamada;
				if (edit_chamada != null)
				{
					edit_chamada.Click -= value2;
				}
				this._edit_chamada = value;
				edit_chamada = this._edit_chamada;
				if (edit_chamada != null)
				{
					edit_chamada.Click += value2;
				}
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x0005B7F7 File Offset: 0x000599F7
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x0005B801 File Offset: 0x00059A01
		internal virtual ComboBox ComboBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x0005B80A File Offset: 0x00059A0A
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x0005B814 File Offset: 0x00059A14
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0005B81D File Offset: 0x00059A1D
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x0005B827 File Offset: 0x00059A27
		internal virtual Label Label7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0005B830 File Offset: 0x00059A30
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x0005B83C File Offset: 0x00059A3C
		internal virtual Button gravar_alteracoes
		{
			[CompilerGenerated]
			get
			{
				return this._gravar_alteracoes;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.gravar_alteracoes_Click);
				Button gravar_alteracoes = this._gravar_alteracoes;
				if (gravar_alteracoes != null)
				{
					gravar_alteracoes.Click -= value2;
				}
				this._gravar_alteracoes = value;
				gravar_alteracoes = this._gravar_alteracoes;
				if (gravar_alteracoes != null)
				{
					gravar_alteracoes.Click += value2;
				}
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0005B87F File Offset: 0x00059A7F
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x0005B889 File Offset: 0x00059A89
		internal virtual Label Label8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x0005B892 File Offset: 0x00059A92
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x0005B89C File Offset: 0x00059A9C
		internal virtual Label Label9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0005B8A5 File Offset: 0x00059AA5
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x0005B8AF File Offset: 0x00059AAF
		internal virtual Label Label10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x0005B8B8 File Offset: 0x00059AB8
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x0005B8C4 File Offset: 0x00059AC4
		internal virtual Button Button5
		{
			[CompilerGenerated]
			get
			{
				return this._Button5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button5_Click);
				Button button = this._Button5;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button5 = value;
				button = this._Button5;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0005B908 File Offset: 0x00059B08
		private void mostrar_chamadas_Load(object sender, EventArgs e)
		{
			this.gravar_alteracoes.Visible = false;
			DataTable ds = new DataTable();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = ("SELECT * FROM sav_util where idsav_util = " + this.ValorRecebido_idsav_util) ?? "";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			string fechada = Conversions.ToString(ds.Rows[0][8]);
			bool flag = Operators.CompareString(fechada, "0", false) == 0;
			if (flag)
			{
				string contacto = Conversions.ToString(ds.Rows[0][1]);
				string assunto = Conversions.ToString(ds.Rows[0][2]);
				string data_hora_ins = Conversions.ToString(ds.Rows[0][3]);
				string atu_login = Conversions.ToString(ds.Rows[0][4]);
				string pdv = Conversions.ToString(ds.Rows[0][5]);
				string insignia = Conversions.ToString(ds.Rows[0][6]);
				string nome = Conversions.ToString(ds.Rows[0][7]);
				this.ComboBox1.Text = pdv;
				this.TextBox2.Text = assunto;
				this.TextBox3.Text = contacto;
				this.Label5.Text = insignia;
				this.Label6.Text = nome;
				this.Label7.Text = data_hora_ins;
				this.Label10.Text = atu_login;
				this.Label8.Visible = false;
				this.ComboBox1.Enabled = false;
				this.TextBox2.Enabled = false;
				this.TextBox3.Enabled = false;
			}
			else
			{
				string data_hora_fec = Conversions.ToString(ds.Rows[0][10]);
				string contacto2 = Conversions.ToString(ds.Rows[0][1]);
				string assunto2 = Conversions.ToString(ds.Rows[0][2]);
				string atu_login2 = Conversions.ToString(ds.Rows[0][4]);
				string pdv2 = Conversions.ToString(ds.Rows[0][5]);
				string insignia2 = Conversions.ToString(ds.Rows[0][6]);
				string nome2 = Conversions.ToString(ds.Rows[0][7]);
				this.ComboBox1.Text = pdv2;
				this.TextBox2.Text = assunto2;
				this.TextBox3.Text = contacto2;
				this.Label5.Text = insignia2;
				this.Label6.Text = nome2;
				this.Label7.Text = data_hora_fec;
				this.Label10.Text = atu_login2;
				this.Label8.Visible = true;
				this.Label3.Visible = false;
				this.ComboBox1.Enabled = false;
				this.TextBox2.Enabled = false;
				this.TextBox3.Enabled = false;
				bool flag2 = Operators.CompareString(atu_login2, this.ValorRecebido, false) != 0;
				if (flag2)
				{
					this.edit_chamada.Enabled = false;
					this.Button5.Enabled = false;
				}
			}
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0005BC6E File Offset: 0x00059E6E
		private void edit_chamada_Click(object sender, EventArgs e)
		{
			this.TextBox2.Enabled = true;
			this.TextBox3.Enabled = true;
			this.gravar_alteracoes.Visible = true;
			this.edit_chamada.Enabled = false;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0005BCA8 File Offset: 0x00059EA8
		private void gravar_alteracoes_Click(object sender, EventArgs e)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = string.Concat(new string[]
			{
				"update sav_util set contacto='",
				this.TextBox3.Text,
				"', assunto='",
				this.TextBox2.Text,
				"', data_hora_edi=LOCALTIME() where idsav_util = '",
				this.ValorRecebido_idsav_util,
				"'"
			});
			Interaction.MsgBox("Dados alterados com sucesso!!!", MsgBoxStyle.OkOnly, null);
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "utilizadores");
			cnn.Close();
			base.Close();
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0005BD54 File Offset: 0x00059F54
		private void Button5_Click(object sender, EventArgs e)
		{
			bool flag = this.TextBox2.SelectionLength == 0;
			if (flag)
			{
				this.TextBox2.SelectAll();
			}
			this.TextBox2.Copy();
		}

		// Token: 0x04000417 RID: 1047
		public string ValorRecebido;

		// Token: 0x04000418 RID: 1048
		public string ValorRecebido_idsav_util;
	}
}
