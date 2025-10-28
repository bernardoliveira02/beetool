using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x02000025 RID: 37
	[DesignerGenerated]
	public partial class Teclado : Form
	{
		// Token: 0x060009AD RID: 2477 RVA: 0x00064A0C File Offset: 0x00062C0C
		public Teclado()
		{
			this.InitializeComponent();
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0006525C File Offset: 0x0006345C
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x00065268 File Offset: 0x00063468
		internal virtual Button Button1
		{
			[CompilerGenerated]
			get
			{
				return this._Button1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button1_Click);
				Button button = this._Button1;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button1 = value;
				button = this._Button1;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x000652AB File Offset: 0x000634AB
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x000652B8 File Offset: 0x000634B8
		internal virtual Button Button2
		{
			[CompilerGenerated]
			get
			{
				return this._Button2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button2_Click);
				Button button = this._Button2;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button2 = value;
				button = this._Button2;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x000652FB File Offset: 0x000634FB
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x00065308 File Offset: 0x00063508
		internal virtual Button Button3
		{
			[CompilerGenerated]
			get
			{
				return this._Button3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button3_Click);
				Button button = this._Button3;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button3 = value;
				button = this._Button3;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0006534B File Offset: 0x0006354B
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x00065358 File Offset: 0x00063558
		internal virtual Button Button4
		{
			[CompilerGenerated]
			get
			{
				return this._Button4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button4_Click);
				Button button = this._Button4;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button4 = value;
				button = this._Button4;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0006539B File Offset: 0x0006359B
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x000653A8 File Offset: 0x000635A8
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

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x000653EB File Offset: 0x000635EB
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x000653F8 File Offset: 0x000635F8
		internal virtual Button Button6
		{
			[CompilerGenerated]
			get
			{
				return this._Button6;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button6_Click);
				Button button = this._Button6;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button6 = value;
				button = this._Button6;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0006543B File Offset: 0x0006363B
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x00065448 File Offset: 0x00063648
		internal virtual Button Button7
		{
			[CompilerGenerated]
			get
			{
				return this._Button7;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button7_Click);
				Button button = this._Button7;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button7 = value;
				button = this._Button7;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0006548B File Offset: 0x0006368B
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x00065498 File Offset: 0x00063698
		internal virtual Button Button8
		{
			[CompilerGenerated]
			get
			{
				return this._Button8;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button8_Click);
				Button button = this._Button8;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button8 = value;
				button = this._Button8;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x000654DB File Offset: 0x000636DB
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x000654E8 File Offset: 0x000636E8
		internal virtual Button Button9
		{
			[CompilerGenerated]
			get
			{
				return this._Button9;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button9_Click);
				Button button = this._Button9;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button9 = value;
				button = this._Button9;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0006552B File Offset: 0x0006372B
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00065538 File Offset: 0x00063738
		internal virtual Button Button10
		{
			[CompilerGenerated]
			get
			{
				return this._Button10;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button10_Click);
				Button button = this._Button10;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button10 = value;
				button = this._Button10;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0006557B File Offset: 0x0006377B
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00065588 File Offset: 0x00063788
		internal virtual Button Button11
		{
			[CompilerGenerated]
			get
			{
				return this._Button11;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button11_Click);
				Button button = this._Button11;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button11 = value;
				button = this._Button11;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x000655CB File Offset: 0x000637CB
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x000655D8 File Offset: 0x000637D8
		internal virtual Button Button12
		{
			[CompilerGenerated]
			get
			{
				return this._Button12;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button12_Click);
				Button button = this._Button12;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button12 = value;
				button = this._Button12;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00061C13 File Offset: 0x0005FE13
		private void Button12_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0006561B File Offset: 0x0006381B
		private void Button1_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("1");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0006564E File Offset: 0x0006384E
		private void Button2_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("2");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00065681 File Offset: 0x00063881
		private void Button3_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("3");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x000656B4 File Offset: 0x000638B4
		private void Button4_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("4");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x000656E7 File Offset: 0x000638E7
		private void Button5_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("5");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0006571A File Offset: 0x0006391A
		private void Button6_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("6");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0006574D File Offset: 0x0006394D
		private void Button7_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("7");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00065780 File Offset: 0x00063980
		private void Button8_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("8");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x000657B3 File Offset: 0x000639B3
		private void Button9_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("9");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x000657E6 File Offset: 0x000639E6
		private void Button10_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("0");
			MyProject.Forms.Login.SendToBack();
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00065819 File Offset: 0x00063A19
		private void Button11_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Login.TextBox1.Focus();
			SendKeys.Send("{BACKSPACE}");
			MyProject.Forms.Login.SendToBack();
		}
	}
}
