using System;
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
	// Token: 0x02000022 RID: 34
	[DesignerGenerated]
	public partial class Pass_change : Form
	{
		// Token: 0x06000917 RID: 2327 RVA: 0x00060564 File Offset: 0x0005E764
		public Pass_change()
		{
			base.Load += this.Pass_change_Load;
			base.KeyDown += this.Pass_change_KeyDown;
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.senha = MyProject.Forms.Login.senha;
			this.InitializeComponent();
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x00060620 File Offset: 0x0005E820
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0006062A File Offset: 0x0005E82A
		internal virtual PictureBox LogoPictureBox { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x00060633 File Offset: 0x0005E833
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0006063D File Offset: 0x0005E83D
		internal virtual Label Pass_old { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x00060646 File Offset: 0x0005E846
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x00060650 File Offset: 0x0005E850
		internal virtual TextBox TextBox_old { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x00060659 File Offset: 0x0005E859
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x00060664 File Offset: 0x0005E864
		internal virtual Button OK
		{
			[CompilerGenerated]
			get
			{
				return this._OK;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.OK_Click);
				Button ok = this._OK;
				if (ok != null)
				{
					ok.Click -= value2;
				}
				this._OK = value;
				ok = this._OK;
				if (ok != null)
				{
					ok.Click += value2;
				}
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x000606A7 File Offset: 0x0005E8A7
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x000606B4 File Offset: 0x0005E8B4
		internal virtual Button Cancel
		{
			[CompilerGenerated]
			get
			{
				return this._Cancel;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cancel_Click);
				Button cancel = this._Cancel;
				if (cancel != null)
				{
					cancel.Click -= value2;
				}
				this._Cancel = value;
				cancel = this._Cancel;
				if (cancel != null)
				{
					cancel.Click += value2;
				}
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00060CEB File Offset: 0x0005EEEB
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x00060CF5 File Offset: 0x0005EEF5
		internal virtual Label Pass_new { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00060CFE File Offset: 0x0005EEFE
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x00060D08 File Offset: 0x0005EF08
		internal virtual TextBox TextBox_new { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x00060D11 File Offset: 0x0005EF11
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x00060D1B File Offset: 0x0005EF1B
		internal virtual TextBox TextBox_new2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x0600092A RID: 2346 RVA: 0x00060D24 File Offset: 0x0005EF24
		private void Pass_change_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.MenuStrip1.Enabled = false;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00060D40 File Offset: 0x0005EF40
		private void Pass_change_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				base.Close();
			}
			MyProject.Forms.Menu_app.AlterarPasswordToolStripMenuItem.Enabled = true;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00060D7C File Offset: 0x0005EF7C
		private void OK_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = Operators.CompareString(this.TextBox_old.Text, "", false) == 0 | Operators.CompareString(this.TextBox_new.Text, "", false) == 0 | Operators.CompareString(this.TextBox_new2.Text, "", false) == 0;
				if (flag)
				{
					Interaction.MsgBox("Todos os campos têm que ser preenchidos! Preencha-os sff...", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag2 = Operators.ConditionalCompareObjectNotEqual(this.TextBox_old.Text, this.senha, false);
					if (flag2)
					{
						Interaction.MsgBox("Password antiga errada!!!", MsgBoxStyle.OkOnly, null);
						this.TextBox_old.Clear();
						this.TextBox_old.Focus();
					}
					else
					{
						bool flag3 = Operators.CompareString(this.TextBox_new.Text, this.TextBox_new2.Text, false) != 0;
						if (flag3)
						{
							Interaction.MsgBox("Nova password e confirmação são diferentes...", MsgBoxStyle.OkOnly, null);
							this.TextBox_new.Clear();
							this.TextBox_new2.Clear();
							this.TextBox_new.Focus();
						}
						else
						{
							DataSet ds = new DataSet();
							string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
							MySqlConnection cnn = new MySqlConnection(connectionString);
							cnn.Open();
							string sql = Conversions.ToString(Operators.ConcatenateObject("update beecloud set atu_password = '" + this.TextBox_new2.Text, Operators.AddObject(Operators.AddObject("' where atu_login ='", this.atu_login), "'")));
							MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
							dscmd.Fill(ds, "beecloud");
							cnn.Close();
							Interaction.MsgBox("Password alterada com sucesso...", MsgBoxStyle.OkOnly, null);
							base.Close();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00060F60 File Offset: 0x0005F160
		private void Cancel_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.Menu_app.MenuStrip1.Enabled = true;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00060F80 File Offset: 0x0005F180
		public void escape(KeyPressEventArgs e)
		{
			bool flag = e.KeyChar == '\u001b';
			if (flag)
			{
				e.Handled = true;
				base.Close();
			}
		}

		// Token: 0x0400045A RID: 1114
		public string ValorRecebido2;

		// Token: 0x0400045B RID: 1115
		private object atu_login;

		// Token: 0x0400045C RID: 1116
		private object senha;
	}
}
