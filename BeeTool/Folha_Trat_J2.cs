using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x02000012 RID: 18
	[DesignerGenerated]
	public partial class Folha_Trat_J2 : Form
	{
		// Token: 0x0600030C RID: 780 RVA: 0x0001F550 File Offset: 0x0001D750
		public Folha_Trat_J2()
		{
			base.Load += delegate(object a0, EventArgs a1)
			{
				this.Carregar();
			};
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.idfolhas_trat_j2 = MyProject.Forms.Folha_Trat.idfolhas_trat_j2;
			this.nova_ou_editada = MyProject.Forms.Folha_Trat.nova_ou_editada;
			this.sqlstr_j2 = MyProject.Forms.Folha_Trat.sqlstr_j2;
			this.InitializeComponent();
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00022040 File Offset: 0x00020240
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0002204A File Offset: 0x0002024A
		internal virtual Label Lb_atulogin { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00022053 File Offset: 0x00020253
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0002205D File Offset: 0x0002025D
		internal virtual Label Lb_datadodia { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00022066 File Offset: 0x00020266
		// (set) Token: 0x06000314 RID: 788 RVA: 0x00022070 File Offset: 0x00020270
		internal virtual Label Lb_dia_ano { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00022079 File Offset: 0x00020279
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00022083 File Offset: 0x00020283
		internal virtual Label Lb_diasemana { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0002208C File Offset: 0x0002028C
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00022096 File Offset: 0x00020296
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0002209F File Offset: 0x0002029F
		// (set) Token: 0x0600031A RID: 794 RVA: 0x000220A9 File Offset: 0x000202A9
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600031B RID: 795 RVA: 0x000220B2 File Offset: 0x000202B2
		// (set) Token: 0x0600031C RID: 796 RVA: 0x000220BC File Offset: 0x000202BC
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600031D RID: 797 RVA: 0x000220C5 File Offset: 0x000202C5
		// (set) Token: 0x0600031E RID: 798 RVA: 0x000220CF File Offset: 0x000202CF
		internal virtual GroupBox Gb_cab { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600031F RID: 799 RVA: 0x000220D8 File Offset: 0x000202D8
		// (set) Token: 0x06000320 RID: 800 RVA: 0x000220E2 File Offset: 0x000202E2
		internal virtual GroupBox Gb_trat_secos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000321 RID: 801 RVA: 0x000220EB File Offset: 0x000202EB
		// (set) Token: 0x06000322 RID: 802 RVA: 0x000220F8 File Offset: 0x000202F8
		internal virtual PictureBox Pb1
		{
			[CompilerGenerated]
			get
			{
				return this._Pb1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pb_mousehover);
				PictureBox pb = this._Pb1;
				if (pb != null)
				{
					pb.MouseHover -= value2;
				}
				this._Pb1 = value;
				pb = this._Pb1;
				if (pb != null)
				{
					pb.MouseHover += value2;
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0002213B File Offset: 0x0002033B
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00022145 File Offset: 0x00020345
		internal virtual Label Lb_t2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0002214E File Offset: 0x0002034E
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00022158 File Offset: 0x00020358
		internal virtual Label Lb_diasemana_t1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00022161 File Offset: 0x00020361
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0002216B File Offset: 0x0002036B
		internal virtual Label Lb_t1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00022174 File Offset: 0x00020374
		// (set) Token: 0x0600032A RID: 810 RVA: 0x0002217E File Offset: 0x0002037E
		internal virtual Label Lb_Hf { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00022187 File Offset: 0x00020387
		// (set) Token: 0x0600032C RID: 812 RVA: 0x00022194 File Offset: 0x00020394
		internal virtual TextBox Tb_t1hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t1hf;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t1hf = this._Tb_t1hf;
				if (tb_t1hf != null)
				{
					tb_t1hf.MouseClick -= value2;
					tb_t1hf.KeyPress -= value3;
				}
				this._Tb_t1hf = value;
				tb_t1hf = this._Tb_t1hf;
				if (tb_t1hf != null)
				{
					tb_t1hf.MouseClick += value2;
					tb_t1hf.KeyPress += value3;
				}
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600032D RID: 813 RVA: 0x000221F2 File Offset: 0x000203F2
		// (set) Token: 0x0600032E RID: 814 RVA: 0x000221FC File Offset: 0x000203FC
		internal virtual TextBox Tb_t1hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t1hi;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t1hi = this._Tb_t1hi;
				if (tb_t1hi != null)
				{
					tb_t1hi.MouseClick -= value2;
					tb_t1hi.KeyPress -= value3;
				}
				this._Tb_t1hi = value;
				tb_t1hi = this._Tb_t1hi;
				if (tb_t1hi != null)
				{
					tb_t1hi.MouseClick += value2;
					tb_t1hi.KeyPress += value3;
				}
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0002225A File Offset: 0x0002045A
		// (set) Token: 0x06000330 RID: 816 RVA: 0x00022264 File Offset: 0x00020464
		internal virtual TextBox Tb_t2hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t2hf;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t2hf = this._Tb_t2hf;
				if (tb_t2hf != null)
				{
					tb_t2hf.MouseClick -= value2;
					tb_t2hf.KeyPress -= value3;
				}
				this._Tb_t2hf = value;
				tb_t2hf = this._Tb_t2hf;
				if (tb_t2hf != null)
				{
					tb_t2hf.MouseClick += value2;
					tb_t2hf.KeyPress += value3;
				}
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000331 RID: 817 RVA: 0x000222C2 File Offset: 0x000204C2
		// (set) Token: 0x06000332 RID: 818 RVA: 0x000222CC File Offset: 0x000204CC
		internal virtual TextBox Tb_t2hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t2hi;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t2hi = this._Tb_t2hi;
				if (tb_t2hi != null)
				{
					tb_t2hi.MouseClick -= value2;
					tb_t2hi.KeyPress -= value3;
				}
				this._Tb_t2hi = value;
				tb_t2hi = this._Tb_t2hi;
				if (tb_t2hi != null)
				{
					tb_t2hi.MouseClick += value2;
					tb_t2hi.KeyPress += value3;
				}
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0002232A File Offset: 0x0002052A
		// (set) Token: 0x06000334 RID: 820 RVA: 0x00022334 File Offset: 0x00020534
		internal virtual Button Bt_t2_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t2_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t2_ko = this._Bt_t2_ko;
				if (bt_t2_ko != null)
				{
					bt_t2_ko.MouseDown -= value2;
				}
				this._Bt_t2_ko = value;
				bt_t2_ko = this._Bt_t2_ko;
				if (bt_t2_ko != null)
				{
					bt_t2_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00022377 File Offset: 0x00020577
		// (set) Token: 0x06000336 RID: 822 RVA: 0x00022384 File Offset: 0x00020584
		internal virtual Button Bt_t2_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t2_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t2_ok = this._Bt_t2_ok;
				if (bt_t2_ok != null)
				{
					bt_t2_ok.MouseDown -= value2;
				}
				this._Bt_t2_ok = value;
				bt_t2_ok = this._Bt_t2_ok;
				if (bt_t2_ok != null)
				{
					bt_t2_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000337 RID: 823 RVA: 0x000223C7 File Offset: 0x000205C7
		// (set) Token: 0x06000338 RID: 824 RVA: 0x000223D4 File Offset: 0x000205D4
		internal virtual Button Bt_t1_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t1_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t1_ko = this._Bt_t1_ko;
				if (bt_t1_ko != null)
				{
					bt_t1_ko.MouseDown -= value2;
				}
				this._Bt_t1_ko = value;
				bt_t1_ko = this._Bt_t1_ko;
				if (bt_t1_ko != null)
				{
					bt_t1_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00022417 File Offset: 0x00020617
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00022424 File Offset: 0x00020624
		internal virtual Button Bt_t1_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t1_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t1_ok = this._Bt_t1_ok;
				if (bt_t1_ok != null)
				{
					bt_t1_ok.MouseDown -= value2;
				}
				this._Bt_t1_ok = value;
				bt_t1_ok = this._Bt_t1_ok;
				if (bt_t1_ok != null)
				{
					bt_t1_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00022467 File Offset: 0x00020667
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00022471 File Offset: 0x00020671
		internal virtual Label Lb_hi { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0002247A File Offset: 0x0002067A
		// (set) Token: 0x0600033E RID: 830 RVA: 0x00022484 File Offset: 0x00020684
		internal virtual Label Lb_OkKo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0002248D File Offset: 0x0002068D
		// (set) Token: 0x06000340 RID: 832 RVA: 0x00022497 File Offset: 0x00020697
		internal virtual Label Lb_tratamento { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000341 RID: 833 RVA: 0x000224A0 File Offset: 0x000206A0
		// (set) Token: 0x06000342 RID: 834 RVA: 0x000224AA File Offset: 0x000206AA
		internal virtual GroupBox Gb_gest_com { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000343 RID: 835 RVA: 0x000224B3 File Offset: 0x000206B3
		// (set) Token: 0x06000344 RID: 836 RVA: 0x000224C0 File Offset: 0x000206C0
		internal virtual PictureBox Pb3
		{
			[CompilerGenerated]
			get
			{
				return this._Pb3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pb_mousehover);
				PictureBox pb = this._Pb3;
				if (pb != null)
				{
					pb.MouseHover -= value2;
				}
				this._Pb3 = value;
				pb = this._Pb3;
				if (pb != null)
				{
					pb.MouseHover += value2;
				}
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000345 RID: 837 RVA: 0x00022503 File Offset: 0x00020703
		// (set) Token: 0x06000346 RID: 838 RVA: 0x00022510 File Offset: 0x00020710
		internal virtual TextBox Tb_t4hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t4hi;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t4hi = this._Tb_t4hi;
				if (tb_t4hi != null)
				{
					tb_t4hi.MouseClick -= value2;
					tb_t4hi.KeyPress -= value3;
				}
				this._Tb_t4hi = value;
				tb_t4hi = this._Tb_t4hi;
				if (tb_t4hi != null)
				{
					tb_t4hi.MouseClick += value2;
					tb_t4hi.KeyPress += value3;
				}
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0002256E File Offset: 0x0002076E
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00022578 File Offset: 0x00020778
		internal virtual TextBox Tb_t4hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t4hf;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t4hf = this._Tb_t4hf;
				if (tb_t4hf != null)
				{
					tb_t4hf.MouseClick -= value2;
					tb_t4hf.KeyPress -= value3;
				}
				this._Tb_t4hf = value;
				tb_t4hf = this._Tb_t4hf;
				if (tb_t4hf != null)
				{
					tb_t4hf.MouseClick += value2;
					tb_t4hf.KeyPress += value3;
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000349 RID: 841 RVA: 0x000225D6 File Offset: 0x000207D6
		// (set) Token: 0x0600034A RID: 842 RVA: 0x000225E0 File Offset: 0x000207E0
		internal virtual TextBox Tb_t3hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t3hi;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t3hi = this._Tb_t3hi;
				if (tb_t3hi != null)
				{
					tb_t3hi.MouseClick -= value2;
					tb_t3hi.KeyPress -= value3;
				}
				this._Tb_t3hi = value;
				tb_t3hi = this._Tb_t3hi;
				if (tb_t3hi != null)
				{
					tb_t3hi.MouseClick += value2;
					tb_t3hi.KeyPress += value3;
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0002263E File Offset: 0x0002083E
		// (set) Token: 0x0600034C RID: 844 RVA: 0x00022648 File Offset: 0x00020848
		internal virtual TextBox Tb_t3hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t3hf;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t3hf = this._Tb_t3hf;
				if (tb_t3hf != null)
				{
					tb_t3hf.MouseClick -= value2;
					tb_t3hf.KeyPress -= value3;
				}
				this._Tb_t3hf = value;
				tb_t3hf = this._Tb_t3hf;
				if (tb_t3hf != null)
				{
					tb_t3hf.MouseClick += value2;
					tb_t3hf.KeyPress += value3;
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600034D RID: 845 RVA: 0x000226A6 File Offset: 0x000208A6
		// (set) Token: 0x0600034E RID: 846 RVA: 0x000226B0 File Offset: 0x000208B0
		internal virtual PictureBox Pb2
		{
			[CompilerGenerated]
			get
			{
				return this._Pb2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pb_mousehover);
				PictureBox pb = this._Pb2;
				if (pb != null)
				{
					pb.MouseHover -= value2;
				}
				this._Pb2 = value;
				pb = this._Pb2;
				if (pb != null)
				{
					pb.MouseHover += value2;
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600034F RID: 847 RVA: 0x000226F3 File Offset: 0x000208F3
		// (set) Token: 0x06000350 RID: 848 RVA: 0x000226FD File Offset: 0x000208FD
		internal virtual Label Lb_t4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00022706 File Offset: 0x00020906
		// (set) Token: 0x06000352 RID: 850 RVA: 0x00022710 File Offset: 0x00020910
		internal virtual Button Bt_t4_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t4_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t4_ko = this._Bt_t4_ko;
				if (bt_t4_ko != null)
				{
					bt_t4_ko.MouseDown -= value2;
				}
				this._Bt_t4_ko = value;
				bt_t4_ko = this._Bt_t4_ko;
				if (bt_t4_ko != null)
				{
					bt_t4_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00022753 File Offset: 0x00020953
		// (set) Token: 0x06000354 RID: 852 RVA: 0x00022760 File Offset: 0x00020960
		internal virtual Button Bt_t3_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t3_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t3_ko = this._Bt_t3_ko;
				if (bt_t3_ko != null)
				{
					bt_t3_ko.MouseDown -= value2;
				}
				this._Bt_t3_ko = value;
				bt_t3_ko = this._Bt_t3_ko;
				if (bt_t3_ko != null)
				{
					bt_t3_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000355 RID: 853 RVA: 0x000227A3 File Offset: 0x000209A3
		// (set) Token: 0x06000356 RID: 854 RVA: 0x000227B0 File Offset: 0x000209B0
		internal virtual Button Bt_t4_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t4_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t4_ok = this._Bt_t4_ok;
				if (bt_t4_ok != null)
				{
					bt_t4_ok.MouseDown -= value2;
				}
				this._Bt_t4_ok = value;
				bt_t4_ok = this._Bt_t4_ok;
				if (bt_t4_ok != null)
				{
					bt_t4_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000357 RID: 855 RVA: 0x000227F3 File Offset: 0x000209F3
		// (set) Token: 0x06000358 RID: 856 RVA: 0x00022800 File Offset: 0x00020A00
		internal virtual Button Bt_t3_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t3_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t3_ok = this._Bt_t3_ok;
				if (bt_t3_ok != null)
				{
					bt_t3_ok.MouseDown -= value2;
				}
				this._Bt_t3_ok = value;
				bt_t3_ok = this._Bt_t3_ok;
				if (bt_t3_ok != null)
				{
					bt_t3_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00022843 File Offset: 0x00020A43
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0002284D File Offset: 0x00020A4D
		internal virtual Label Lb_diasemana_t3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00022856 File Offset: 0x00020A56
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00022860 File Offset: 0x00020A60
		internal virtual Label Lb_t3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00022869 File Offset: 0x00020A69
		// (set) Token: 0x0600035E RID: 862 RVA: 0x00022873 File Offset: 0x00020A73
		internal virtual Label Lb_hf2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0002287C File Offset: 0x00020A7C
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00022886 File Offset: 0x00020A86
		internal virtual Label Lb_hi2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000361 RID: 865 RVA: 0x0002288F File Offset: 0x00020A8F
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00022899 File Offset: 0x00020A99
		internal virtual Label Lb_OkKo2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000363 RID: 867 RVA: 0x000228A2 File Offset: 0x00020AA2
		// (set) Token: 0x06000364 RID: 868 RVA: 0x000228AC File Offset: 0x00020AAC
		internal virtual Label Lb_tratamento2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000228B5 File Offset: 0x00020AB5
		// (set) Token: 0x06000366 RID: 870 RVA: 0x000228BF File Offset: 0x00020ABF
		internal virtual GroupBox Gb_vinfolog { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000367 RID: 871 RVA: 0x000228C8 File Offset: 0x00020AC8
		// (set) Token: 0x06000368 RID: 872 RVA: 0x000228D4 File Offset: 0x00020AD4
		internal virtual PictureBox Pb4
		{
			[CompilerGenerated]
			get
			{
				return this._Pb4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pb_mousehover);
				PictureBox pb = this._Pb4;
				if (pb != null)
				{
					pb.MouseHover -= value2;
				}
				this._Pb4 = value;
				pb = this._Pb4;
				if (pb != null)
				{
					pb.MouseHover += value2;
				}
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00022917 File Offset: 0x00020B17
		// (set) Token: 0x0600036A RID: 874 RVA: 0x00022921 File Offset: 0x00020B21
		internal virtual Label Lb_hf3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0002292A File Offset: 0x00020B2A
		// (set) Token: 0x0600036C RID: 876 RVA: 0x00022934 File Offset: 0x00020B34
		internal virtual TextBox Tb_t5hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t5hi;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t5hi = this._Tb_t5hi;
				if (tb_t5hi != null)
				{
					tb_t5hi.MouseClick -= value2;
					tb_t5hi.KeyPress -= value3;
				}
				this._Tb_t5hi = value;
				tb_t5hi = this._Tb_t5hi;
				if (tb_t5hi != null)
				{
					tb_t5hi.MouseClick += value2;
					tb_t5hi.KeyPress += value3;
				}
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00022992 File Offset: 0x00020B92
		// (set) Token: 0x0600036E RID: 878 RVA: 0x0002299C File Offset: 0x00020B9C
		internal virtual TextBox Tb_t5hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t5hf;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.Textbox_KeyPress);
				TextBox tb_t5hf = this._Tb_t5hf;
				if (tb_t5hf != null)
				{
					tb_t5hf.MouseClick -= value2;
					tb_t5hf.KeyPress -= value3;
				}
				this._Tb_t5hf = value;
				tb_t5hf = this._Tb_t5hf;
				if (tb_t5hf != null)
				{
					tb_t5hf.MouseClick += value2;
					tb_t5hf.KeyPress += value3;
				}
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600036F RID: 879 RVA: 0x000229FA File Offset: 0x00020BFA
		// (set) Token: 0x06000370 RID: 880 RVA: 0x00022A04 File Offset: 0x00020C04
		internal virtual Button Bt_t5_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t5_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t5_ko = this._Bt_t5_ko;
				if (bt_t5_ko != null)
				{
					bt_t5_ko.MouseDown -= value2;
				}
				this._Bt_t5_ko = value;
				bt_t5_ko = this._Bt_t5_ko;
				if (bt_t5_ko != null)
				{
					bt_t5_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00022A47 File Offset: 0x00020C47
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00022A54 File Offset: 0x00020C54
		internal virtual Button Bt_t5_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t5_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t5_ok = this._Bt_t5_ok;
				if (bt_t5_ok != null)
				{
					bt_t5_ok.MouseDown -= value2;
				}
				this._Bt_t5_ok = value;
				bt_t5_ok = this._Bt_t5_ok;
				if (bt_t5_ok != null)
				{
					bt_t5_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00022A97 File Offset: 0x00020C97
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00022AA1 File Offset: 0x00020CA1
		internal virtual Label Lb_t5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00022AAA File Offset: 0x00020CAA
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00022AB4 File Offset: 0x00020CB4
		internal virtual Label Lb_OkKo3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00022ABD File Offset: 0x00020CBD
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00022AC7 File Offset: 0x00020CC7
		internal virtual Label Lb_tratamento3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00022AD0 File Offset: 0x00020CD0
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00022ADA File Offset: 0x00020CDA
		internal virtual Label Lb_Hi3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00022AE3 File Offset: 0x00020CE3
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00022AED File Offset: 0x00020CED
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00022AF6 File Offset: 0x00020CF6
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00022B00 File Offset: 0x00020D00
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00022B09 File Offset: 0x00020D09
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00022B13 File Offset: 0x00020D13
		internal virtual Label Lb_t4a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00022B1C File Offset: 0x00020D1C
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00022B28 File Offset: 0x00020D28
		internal virtual Timer Timer_Timeout
		{
			[CompilerGenerated]
			get
			{
				return this._Timer_Timeout;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Timer_Timeout_Tick);
				Timer timer_Timeout = this._Timer_Timeout;
				if (timer_Timeout != null)
				{
					timer_Timeout.Tick -= value2;
				}
				this._Timer_Timeout = value;
				timer_Timeout = this._Timer_Timeout;
				if (timer_Timeout != null)
				{
					timer_Timeout.Tick += value2;
				}
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00022B6B File Offset: 0x00020D6B
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00022B75 File Offset: 0x00020D75
		internal virtual GroupBox Gb_cab1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06000385 RID: 901 RVA: 0x00022B80 File Offset: 0x00020D80
		private void Carregar()
		{
			MyProject.Forms.Menu_app.Timer_Timeout.Stop();
			this.Todos_bt_p_timeout();
			this.Boolean_button();
			this.Lb_atulogin.Text = Conversions.ToString(this.atu_login);
			this.Lb_datadodia.Text = Conversions.ToString(DateTime.Today);
			this.Lb_dia_ano.Text = DateTime.Today.DayOfYear.ToString("D3");
			bool flag = Operators.ConditionalCompareObjectEqual(this.nova_ou_editada, true, false);
			if (flag)
			{
				MyProject.Forms.Folha_Trat.Enabled = false;
				this.Dia_semana();
				this.Dia_semana_trat();
			}
			else
			{
				bool flag2 = Operators.CompareString(this.ver, "1", false) == 0;
				if (flag2)
				{
					this.Visualizar();
					MyProject.Forms.Folha_Trat.Enabled = false;
				}
				else
				{
					this.Editada();
					MyProject.Forms.Folha_Trat.Enabled = false;
				}
			}
			checked
			{
				this.Gb_cab.Top = (int)(base.WindowState + 10);
				this.Gb_cab.Left = base.ClientSize.Width / 2 - this.Gb_cab.Width / 2;
				base.Size = new Size(880, 550);
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00022CE4 File Offset: 0x00020EE4
		public void Todos_bt_p_timeout()
		{
			try
			{
				foreach (Button b in this.Gb_trat_secos.Controls.OfType<Button>())
				{
					b.MouseDown += new MouseEventHandler(this.Timeout);
					b.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<Button> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			try
			{
				foreach (TextBox b2 in this.Gb_trat_secos.Controls.OfType<TextBox>())
				{
					b2.MouseDown += new MouseEventHandler(this.Timeout);
					b2.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<TextBox> enumerator2;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
			}
			try
			{
				foreach (Button b3 in this.Gb_gest_com.Controls.OfType<Button>())
				{
					b3.MouseDown += new MouseEventHandler(this.Timeout);
					b3.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<Button> enumerator3;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
			}
			try
			{
				foreach (TextBox b4 in this.Gb_gest_com.Controls.OfType<TextBox>())
				{
					b4.MouseDown += new MouseEventHandler(this.Timeout);
					b4.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<TextBox> enumerator4;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
				}
			}
			try
			{
				foreach (Button b5 in this.Gb_vinfolog.Controls.OfType<Button>())
				{
					b5.MouseDown += new MouseEventHandler(this.Timeout);
					b5.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<Button> enumerator5;
				if (enumerator5 != null)
				{
					enumerator5.Dispose();
				}
			}
			try
			{
				foreach (TextBox b6 in this.Gb_vinfolog.Controls.OfType<TextBox>())
				{
					b6.MouseDown += new MouseEventHandler(this.Timeout);
					b6.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<TextBox> enumerator6;
				if (enumerator6 != null)
				{
					enumerator6.Dispose();
				}
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00022FA0 File Offset: 0x000211A0
		public void Timeout(object sender, EventArgs e)
		{
			this.Timer_Timeout.Stop();
			this.Timer_Timeout.Interval = 9000000;
			this.Timer_Timeout.Start();
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00022FCC File Offset: 0x000211CC
		private void Timer_Timeout_Tick(object sender, EventArgs e)
		{
			this.Timer_Timeout.Stop();
			Application.Restart();
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00022FE1 File Offset: 0x000211E1
		public void Boolean_button()
		{
			this.bButton1Pushed = true;
			this.bButton2Pushed = true;
			this.bButton3Pushed = true;
			this.bButton4Pushed = true;
			this.bButton5Pushed = true;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00023008 File Offset: 0x00021208
		public void Dia_semana()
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
					converterDia = "Segunda - Feira";
				}
				else
				{
					flag = (Operators.CompareString(left, Conversions.ToString(2), false) == 0);
					if (flag)
					{
						converterDia = "Terça - Feira";
					}
					else
					{
						flag = (Operators.CompareString(left, Conversions.ToString(3), false) == 0);
						if (flag)
						{
							converterDia = "Quarta - Feira";
						}
						else
						{
							flag = (Operators.CompareString(left, Conversions.ToString(4), false) == 0);
							if (flag)
							{
								converterDia = "Quinta - Feira";
							}
							else
							{
								flag = (Operators.CompareString(left, Conversions.ToString(5), false) == 0);
								if (flag)
								{
									converterDia = "Sexta - Feira";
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
			this.Lb_diasemana.Text = converterDia;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00023104 File Offset: 0x00021304
		private void Dia_semana_trat()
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
			this.Lb_diasemana_t1.Text = converterDia;
			this.Lb_diasemana_t3.Text = converterDia;
			this.dia_sem = converterDia;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00023214 File Offset: 0x00021414
		public void Botoes_enable()
		{
			this.Bt_t1_ok.Enabled = true;
			this.Bt_t1_ko.Enabled = true;
			this.Bt_t2_ok.Enabled = true;
			this.Bt_t2_ko.Enabled = true;
			this.Bt_t3_ok.Enabled = true;
			this.Bt_t3_ko.Enabled = true;
			this.Bt_t4_ok.Enabled = true;
			this.Bt_t4_ko.Enabled = true;
			this.Bt_t5_ok.Enabled = true;
			this.Bt_t5_ko.Enabled = true;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x000232A4 File Offset: 0x000214A4
		private void Editada()
		{
			this.Text = "Folha Tratamento J2 - Editada";
			this.ver = "0";
			DataSet ds = new DataSet();
			string sql_select = Conversions.ToString(Operators.AddObject(Operators.AddObject("select * from folhas_trat_j2 where idfolhas_trat_j2='", this.idfolhas_trat_j2), "'"));
			ds = acesso_bd.obter_dados(sql_select, "folhas_trat_j2");
			this.dia_sem = ds.Tables["folhas_trat_j2"].Rows[0]["dia_sem"].ToString();
			this.Lb_diasemana_t1.Text = this.dia_sem;
			this.Lb_diasemana_t3.Text = this.dia_sem;
			this.Lb_atulogin.Text = ds.Tables["folhas_trat_j2"].Rows[0]["atu"].ToString();
			this.Lb_diasemana.Text = ds.Tables["folhas_trat_j2"].Rows[0]["dia_semana"].ToString();
			this.Lb_datadodia.Text = ds.Tables["folhas_trat_j2"].Rows[0]["data_dia"].ToString();
			this.Lb_dia_ano.Text = ds.Tables["folhas_trat_j2"].Rows[0]["dia_ano"].ToString();
			this.Tb_t1hi.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_inic_t1"].ToString();
			this.Tb_t1hf.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_fim_t1"].ToString();
			this.Tb_t2hi.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_inic_t2"].ToString();
			this.Tb_t2hf.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_fim_t2"].ToString();
			this.Tb_t3hi.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_inic_t3"].ToString();
			this.Tb_t3hf.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_fim_t3"].ToString();
			this.Tb_t4hi.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_inic_t4"].ToString();
			this.Tb_t4hf.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_fim_t4"].ToString();
			this.Tb_t5hi.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_inic_t5"].ToString();
			this.Tb_t5hf.Text = ds.Tables["folhas_trat_j2"].Rows[0]["horas_fim_t5"].ToString();
			bool flag = Operators.CompareString(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t1_ok_ko"].ToString(), "1", false) == 0;
			if (flag)
			{
				this.Bt_t1_ko.Enabled = false;
				this.estado_ok_ko_t1 = "1";
			}
			else
			{
				this.Bt_t1_ok.Enabled = false;
				this.estado_ok_ko_t1 = "0";
			}
			bool flag2 = Operators.CompareString(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t2_ok_ko"].ToString(), "1", false) == 0;
			if (flag2)
			{
				this.Bt_t2_ko.Enabled = false;
				this.estado_ok_ko_t2 = "1";
			}
			else
			{
				this.Bt_t2_ok.Enabled = false;
				this.estado_ok_ko_t2 = "0";
			}
			bool flag3 = Operators.CompareString(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t3_ok_ko"].ToString(), "1", false) == 0;
			if (flag3)
			{
				this.Bt_t3_ko.Enabled = false;
				this.estado_ok_ko_t3 = "1";
			}
			else
			{
				this.Bt_t3_ok.Enabled = false;
				this.estado_ok_ko_t3 = "0";
			}
			bool flag4 = Operators.CompareString(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t4_ok_ko"].ToString(), "1", false) == 0;
			if (flag4)
			{
				this.Bt_t4_ko.Enabled = false;
				this.estado_ok_ko_t4 = "1";
			}
			else
			{
				this.Bt_t4_ok.Enabled = false;
				this.estado_ok_ko_t4 = "0";
			}
			bool flag5 = Operators.CompareString(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t5_ok_ko"].ToString(), "1", false) == 0;
			if (flag5)
			{
				this.Bt_t5_ko.Enabled = false;
				this.estado_ok_ko_t5 = "1";
			}
			else
			{
				this.Bt_t5_ok.Enabled = false;
				this.estado_ok_ko_t5 = "0";
			}
			bool flag6 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t1_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t2_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t3_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t4_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_j2"].Rows[0]["horas_t5_ok_ko"]));
			if (flag6)
			{
				this.Botoes_enable();
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0002397C File Offset: 0x00021B7C
		public void Visualizar()
		{
			this.Editada();
			this.Text = "Folha Tratamento J2 - Visualizar";
			this.Tb_t1hi.Enabled = false;
			this.Tb_t1hf.Enabled = false;
			this.Tb_t2hi.Enabled = false;
			this.Tb_t2hf.Enabled = false;
			this.Tb_t3hi.Enabled = false;
			this.Tb_t3hf.Enabled = false;
			this.Tb_t4hi.Enabled = false;
			this.Tb_t4hf.Enabled = false;
			this.Tb_t5hi.Enabled = false;
			this.Tb_t5hf.Enabled = false;
			this.Pb1.Enabled = false;
			this.Pb2.Enabled = false;
			this.Pb3.Enabled = false;
			this.Pb4.Enabled = false;
			bool flag = !this.Bt_t1_ok.Enabled;
			if (flag)
			{
				this.Bt_t1_ok.Visible = false;
				this.Bt_t1_ko.Enabled = false;
			}
			else
			{
				this.Bt_t1_ko.Visible = false;
				this.Bt_t1_ok.Enabled = false;
			}
			bool flag2 = !this.Bt_t2_ok.Enabled;
			if (flag2)
			{
				this.Bt_t2_ok.Visible = false;
				this.Bt_t2_ko.Enabled = false;
			}
			else
			{
				this.Bt_t2_ko.Visible = false;
				this.Bt_t2_ok.Enabled = false;
			}
			bool flag3 = !this.Bt_t3_ok.Enabled;
			if (flag3)
			{
				this.Bt_t3_ok.Visible = false;
				this.Bt_t3_ko.Enabled = false;
			}
			else
			{
				this.Bt_t3_ko.Visible = false;
				this.Bt_t3_ok.Enabled = false;
			}
			bool flag4 = !this.Bt_t4_ok.Enabled;
			if (flag4)
			{
				this.Bt_t4_ok.Visible = false;
				this.Bt_t4_ko.Enabled = false;
			}
			else
			{
				this.Bt_t4_ko.Visible = false;
				this.Bt_t4_ok.Enabled = false;
			}
			bool flag5 = !this.Bt_t5_ok.Enabled;
			if (flag5)
			{
				this.Bt_t5_ok.Visible = false;
				this.Bt_t5_ko.Enabled = false;
			}
			else
			{
				this.Bt_t5_ko.Visible = false;
				this.Bt_t5_ok.Enabled = false;
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00023BCC File Offset: 0x00021DCC
		public void Preencher_horas(object sender, MouseEventArgs e)
		{
			string name = ((Button)sender).Name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 2272739102U)
			{
				if (num <= 514057157U)
				{
					if (num != 446255133U)
					{
						if (num == 514057157U)
						{
							if (Operators.CompareString(name, "Bt_t2_ok", false) == 0)
							{
								bool flag = this.bButton2Pushed;
								if (flag)
								{
									bool flag2 = e.Button == MouseButtons.Right;
									if (flag2)
									{
										this.Bt_t2_ko.Enabled = true;
									}
									else
									{
										this.Tb_t2hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton2Pushed = false;
										this.Bt_t2_ko.Enabled = false;
										this.estado_ok_ko_t2 = "1";
										this.Update_bd();
									}
								}
								else
								{
									bool flag3 = e.Button == MouseButtons.Right;
									if (flag3)
									{
										this.Bt_t2_ko.Enabled = true;
									}
									else
									{
										this.Tb_t2hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton2Pushed = true;
										this.Bt_t2_ko.Enabled = false;
										this.estado_ok_ko_t2 = "1";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t2_ko", false) == 0)
					{
						bool flag4 = this.bButton2Pushed;
						if (flag4)
						{
							bool flag5 = e.Button == MouseButtons.Right;
							if (flag5)
							{
								this.Bt_t2_ok.Enabled = true;
							}
							else
							{
								this.Tb_t2hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton2Pushed = false;
								this.Bt_t2_ok.Enabled = false;
								this.estado_ok_ko_t2 = "0";
								this.Update_bd();
							}
						}
						else
						{
							bool flag6 = e.Button == MouseButtons.Right;
							if (flag6)
							{
								this.Bt_t2_ok.Enabled = true;
							}
							else
							{
								this.Tb_t2hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton2Pushed = true;
								this.Bt_t2_ok.Enabled = false;
								this.estado_ok_ko_t2 = "0";
								this.Update_bd();
							}
						}
					}
				}
				else if (num != 561078395U)
				{
					if (num != 1906651724U)
					{
						if (num == 2272739102U)
						{
							if (Operators.CompareString(name, "Bt_t1_ok", false) == 0)
							{
								bool flag7 = this.bButton1Pushed;
								if (flag7)
								{
									bool flag8 = e.Button == MouseButtons.Right;
									if (flag8)
									{
										this.Bt_t1_ko.Enabled = true;
									}
									else
									{
										this.Tb_t1hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton1Pushed = false;
										this.Bt_t1_ko.Enabled = false;
										this.estado_ok_ko_t1 = "1";
										this.Update_bd();
									}
								}
								else
								{
									bool flag9 = e.Button == MouseButtons.Right;
									if (flag9)
									{
										this.Bt_t1_ko.Enabled = true;
									}
									else
									{
										this.Tb_t1hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton1Pushed = true;
										this.Bt_t1_ko.Enabled = false;
										this.estado_ok_ko_t1 = "1";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t3_ko", false) == 0)
					{
						bool flag10 = this.bButton3Pushed;
						if (flag10)
						{
							bool flag11 = e.Button == MouseButtons.Right;
							if (flag11)
							{
								this.Bt_t3_ok.Enabled = true;
							}
							else
							{
								this.Tb_t3hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton3Pushed = false;
								this.Bt_t3_ok.Enabled = false;
								this.estado_ok_ko_t3 = "0";
								this.Update_bd();
							}
						}
						else
						{
							bool flag12 = e.Button == MouseButtons.Right;
							if (flag12)
							{
								this.Bt_t3_ok.Enabled = true;
							}
							else
							{
								this.Tb_t3hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton3Pushed = true;
								this.Bt_t3_ok.Enabled = false;
								this.estado_ok_ko_t3 = "0";
								this.Update_bd();
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t4_ko", false) == 0)
				{
					bool flag13 = this.bButton4Pushed;
					if (flag13)
					{
						bool flag14 = e.Button == MouseButtons.Right;
						if (flag14)
						{
							this.Bt_t4_ok.Enabled = true;
						}
						else
						{
							this.Tb_t4hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton4Pushed = false;
							this.Bt_t4_ok.Enabled = false;
							this.estado_ok_ko_t4 = "0";
							this.Update_bd();
						}
					}
					else
					{
						bool flag15 = e.Button == MouseButtons.Right;
						if (flag15)
						{
							this.Bt_t4_ok.Enabled = true;
						}
						else
						{
							this.Tb_t4hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton4Pushed = true;
							this.Bt_t4_ok.Enabled = false;
							this.estado_ok_ko_t4 = "0";
							this.Update_bd();
						}
					}
				}
			}
			else if (num <= 2511337556U)
			{
				if (num != 2340541126U)
				{
					if (num == 2511337556U)
					{
						if (Operators.CompareString(name, "Bt_t3_ok", false) == 0)
						{
							bool flag16 = this.bButton3Pushed;
							if (flag16)
							{
								bool flag17 = e.Button == MouseButtons.Right;
								if (flag17)
								{
									this.Bt_t3_ko.Enabled = true;
								}
								else
								{
									this.Tb_t3hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton3Pushed = false;
									this.Bt_t3_ko.Enabled = false;
									this.estado_ok_ko_t3 = "1";
									this.Update_bd();
								}
							}
							else
							{
								bool flag18 = e.Button == MouseButtons.Right;
								if (flag18)
								{
									this.Bt_t3_ko.Enabled = true;
								}
								else
								{
									this.Tb_t3hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton3Pushed = true;
									this.Bt_t3_ko.Enabled = false;
									this.estado_ok_ko_t3 = "1";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t1_ko", false) == 0)
				{
					bool flag19 = this.bButton1Pushed;
					if (flag19)
					{
						bool flag20 = e.Button == MouseButtons.Right;
						if (flag20)
						{
							this.Bt_t1_ok.Enabled = true;
						}
						else
						{
							this.Tb_t1hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton1Pushed = false;
							this.Bt_t1_ok.Enabled = false;
							this.estado_ok_ko_t1 = "0";
							this.Update_bd();
						}
					}
					else
					{
						bool flag21 = e.Button == MouseButtons.Right;
						if (flag21)
						{
							this.Bt_t1_ok.Enabled = true;
						}
						else
						{
							this.Tb_t1hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton1Pushed = true;
							this.Bt_t1_ok.Enabled = false;
							this.estado_ok_ko_t1 = "0";
							this.Update_bd();
						}
					}
				}
			}
			else if (num != 3419846090U)
			{
				if (num != 3487544946U)
				{
					if (num == 4252639787U)
					{
						if (Operators.CompareString(name, "Bt_t4_ok", false) == 0)
						{
							bool flag22 = this.bButton4Pushed;
							if (flag22)
							{
								bool flag23 = e.Button == MouseButtons.Right;
								if (flag23)
								{
									this.Bt_t4_ko.Enabled = true;
								}
								else
								{
									this.Tb_t4hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton4Pushed = false;
									this.Bt_t4_ko.Enabled = false;
									this.estado_ok_ko_t4 = "1";
									this.Update_bd();
								}
							}
							else
							{
								bool flag24 = e.Button == MouseButtons.Right;
								if (flag24)
								{
									this.Bt_t4_ko.Enabled = true;
								}
								else
								{
									this.Tb_t4hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton4Pushed = true;
									this.Bt_t4_ko.Enabled = false;
									this.estado_ok_ko_t4 = "1";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t5_ok", false) == 0)
				{
					bool flag25 = this.bButton5Pushed;
					if (flag25)
					{
						bool flag26 = e.Button == MouseButtons.Right;
						if (flag26)
						{
							this.Bt_t5_ko.Enabled = true;
						}
						else
						{
							this.Tb_t5hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton5Pushed = false;
							this.Bt_t5_ko.Enabled = false;
							this.estado_ok_ko_t5 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag27 = e.Button == MouseButtons.Right;
						if (flag27)
						{
							this.Bt_t5_ko.Enabled = true;
						}
						else
						{
							this.Tb_t5hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton5Pushed = true;
							this.Bt_t5_ko.Enabled = false;
							this.estado_ok_ko_t5 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (Operators.CompareString(name, "Bt_t5_ko", false) == 0)
			{
				bool flag28 = this.bButton5Pushed;
				if (flag28)
				{
					bool flag29 = e.Button == MouseButtons.Right;
					if (flag29)
					{
						this.Bt_t5_ok.Enabled = true;
					}
					else
					{
						this.Tb_t5hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
						this.bButton5Pushed = false;
						this.Bt_t5_ok.Enabled = false;
						this.estado_ok_ko_t5 = "0";
						this.Update_bd();
					}
				}
				else
				{
					bool flag30 = e.Button == MouseButtons.Right;
					if (flag30)
					{
						this.Bt_t5_ok.Enabled = true;
					}
					else
					{
						this.Tb_t5hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
						this.bButton5Pushed = true;
						this.Bt_t5_ok.Enabled = false;
						this.estado_ok_ko_t5 = "0";
						this.Update_bd();
					}
				}
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00024A7C File Offset: 0x00022C7C
		private void Update_bd()
		{
			DataSet ds = new DataSet();
			string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idfolhas_trat_j2 from folhas_trat_j2 where idfolhas_trat_j2='", this.idfolhas_trat_j2), "'"));
			ds = acesso_bd.obter_dados(sql, "folhas_trat_j2");
			string id_folhas_trat_j2 = ds.Tables[0].Rows[0][0].ToString();
			bool flag = Operators.CompareString(this.ver, "0", false) == 0;
			if (flag)
			{
				sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_j2 set editado_por_atu='", this.atu_login), "',horas_inic_t1='"), this.Tb_t1hi.Text), "', horas_fim_t1='"), this.Tb_t1hf.Text), "', horas_t1_ok_ko=b'"), this.estado_ok_ko_t1), "', horas_inic_t2='"), this.Tb_t2hi.Text), "', horas_fim_t2='"), this.Tb_t2hf.Text), "', horas_t2_ok_ko=b'"), this.estado_ok_ko_t2), "', horas_inic_t3='"), this.Tb_t3hi.Text), "', horas_fim_t3='"), this.Tb_t3hf.Text), "', horas_t3_ok_ko=b'"), this.estado_ok_ko_t3), "', horas_inic_t4='"), this.Tb_t4hi.Text), "', horas_fim_t4='"), this.Tb_t4hf.Text), "', horas_t4_ok_ko=b'"), this.estado_ok_ko_t4), "', horas_inic_t5='"), this.Tb_t5hi.Text), "', horas_fim_t5='"), this.Tb_t5hf.Text), "', horas_t5_ok_ko=b'"), this.estado_ok_ko_t5), "', data_hora_edi=LOCALTIME() where idfolhas_trat_j2='"), id_folhas_trat_j2), "'"));
				acesso_bd.inserir_logs(sql, "folhas_trat_j2");
			}
			else
			{
				sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_j2 set atu='", this.atu_login), "', dia_semana='"), this.Lb_diasemana.Text), "', data_dia='"), this.Lb_datadodia.Text), "', dia_ano='"), this.Lb_dia_ano.Text), "', dia_sem='"), this.dia_sem), "', horas_inic_t1='"), this.Tb_t1hi.Text), "', horas_fim_t1='"), this.Tb_t1hf.Text), "', horas_t1_ok_ko=b'"), this.estado_ok_ko_t1), "', horas_inic_t2='"), this.Tb_t2hi.Text), "', horas_fim_t2='"), this.Tb_t2hf.Text), "', horas_t2_ok_ko=b'"), this.estado_ok_ko_t2), "', horas_inic_t3='"), this.Tb_t3hi.Text), "', horas_fim_t3='"), this.Tb_t3hf.Text), "', horas_t3_ok_ko=b'"), this.estado_ok_ko_t3), "', horas_inic_t4='"), this.Tb_t4hi.Text), "', horas_fim_t4='"), this.Tb_t4hf.Text), "', horas_t4_ok_ko=b'"), this.estado_ok_ko_t4), "', horas_inic_t5='"), this.Tb_t5hi.Text), "', horas_fim_t5='"), this.Tb_t5hf.Text), "', horas_t5_ok_ko=b'"), this.estado_ok_ko_t5), "', data_hora_cri=LOCALTIME() where idfolhas_trat_j2='"), id_folhas_trat_j2), "'"));
				acesso_bd.inserir_logs(sql, "folhas_trat_j2");
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00024EB8 File Offset: 0x000230B8
		private void Tb_select(object sender, EventArgs e)
		{
			string name = ((TextBox)sender).Name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 2629200489U)
			{
				if (num <= 500229470U)
				{
					if (num != 416341375U)
					{
						if (num == 500229470U)
						{
							if (Operators.CompareString(name, "Tb_t4hf", false) == 0)
							{
								this.Tb_t4hf.SelectAll();
							}
						}
					}
					else if (Operators.CompareString(name, "Tb_t4hi", false) == 0)
					{
						this.Tb_t4hi.SelectAll();
					}
				}
				else if (num != 1003049721U)
				{
					if (num != 1154048292U)
					{
						if (num == 2629200489U)
						{
							if (Operators.CompareString(name, "Tb_t5hf", false) == 0)
							{
								this.Tb_t5hf.SelectAll();
							}
						}
					}
					else if (Operators.CompareString(name, "Tb_t2hf", false) == 0)
					{
						this.Tb_t2hf.SelectAll();
					}
				}
				else if (Operators.CompareString(name, "Tb_t2hi", false) == 0)
				{
					this.Tb_t2hi.SelectAll();
				}
			}
			else if (num <= 2780199060U)
			{
				if (num != 2743575647U)
				{
					if (num == 2780199060U)
					{
						if (Operators.CompareString(name, "Tb_t5hi", false) == 0)
						{
							this.Tb_t5hi.SelectAll();
						}
					}
				}
				else if (Operators.CompareString(name, "Tb_t3hf", false) == 0)
				{
					this.Tb_t3hf.SelectAll();
				}
			}
			else if (num != 2827463742U)
			{
				if (num != 3355920933U)
				{
					if (num == 3372698552U)
					{
						if (Operators.CompareString(name, "Tb_t1hi", false) == 0)
						{
							this.Tb_t1hi.SelectAll();
						}
					}
				}
				else if (Operators.CompareString(name, "Tb_t1hf", false) == 0)
				{
					this.Tb_t1hf.SelectAll();
				}
			}
			else if (Operators.CompareString(name, "Tb_t3hi", false) == 0)
			{
				this.Tb_t3hi.SelectAll();
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Textbox_lostfocus(object sender, EventArgs e)
		{
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000250ED File Offset: 0x000232ED
		private void Textbox_leave(object sender, EventArgs e)
		{
			this.Update_bd();
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000250F8 File Offset: 0x000232F8
		private void Textbox_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar) & Operators.CompareString(Conversions.ToString(e.KeyChar), ":", false) != 0;
			if (flag)
			{
				Interaction.MsgBox("Não são aceites letras, só aceita números!!!", MsgBoxStyle.Critical, "Erro");
				e.Handled = true;
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00025160 File Offset: 0x00023360
		private void Pb_mousehover(object sender, EventArgs e)
		{
			ToolTip tt = new ToolTip();
			tt.AutoPopDelay = Conversions.ToInteger("5000");
			tt.IsBalloon = true;
			tt.SetToolTip(this.Pb1, "Verifique se ficheiro secos já existe em: in/pdv/secos/satel\r\n(+/- 18h10m)");
			tt.SetToolTip(this.Pb2, "Efectuar login como admgc310.");
			tt.SetToolTip(this.Pb3, "Lançar se for dia de cadencier com data do Sábado Seguinte.\r\ncria panel.txt e panel_old.txt, enviar ao Victor Rodrigues");
			tt.SetToolTip(this.Pb4, "Em caso de erro em alguma base ligar ao Alfredo.\r\n(Nunca lançar pre_tfj31xlogi.sh das 23h sem este problema estar resolvido)");
		}

		// Token: 0x06000396 RID: 918 RVA: 0x000251D8 File Offset: 0x000233D8
		private void Fechar()
		{
			this.Update_bd();
			MyProject.Forms.Folha_Trat.actualiza_dgview_j2(Conversions.ToString(this.sqlstr_j2));
			bool flag = Operators.ConditionalCompareObjectEqual(this.nova_ou_editada, true, false);
			if (flag)
			{
				MyProject.Forms.Folha_Trat.rb_j1.Checked = true;
				MyProject.Forms.Folha_Trat.Enabled = true;
			}
			else
			{
				bool flag2 = Operators.CompareString(this.ver, "0", false) == 0;
				if (flag2)
				{
					MyProject.Forms.Folha_Trat.Enabled = true;
				}
			}
			MyProject.Forms.Menu_app.Timer_Timeout.Start();
		}

		// Token: 0x04000176 RID: 374
		public object atu_login;

		// Token: 0x04000177 RID: 375
		public object idfolhas_trat_j2;

		// Token: 0x04000178 RID: 376
		public object nova_ou_editada;

		// Token: 0x04000179 RID: 377
		public object sqlstr_j2;

		// Token: 0x0400017A RID: 378
		public string ver;

		// Token: 0x0400017B RID: 379
		public string dia_sem;

		// Token: 0x0400017C RID: 380
		public bool bButton1Pushed;

		// Token: 0x0400017D RID: 381
		public bool bButton2Pushed;

		// Token: 0x0400017E RID: 382
		public bool bButton3Pushed;

		// Token: 0x0400017F RID: 383
		public bool bButton4Pushed;

		// Token: 0x04000180 RID: 384
		public bool bButton5Pushed;

		// Token: 0x04000181 RID: 385
		public string estado_ok_ko_t1;

		// Token: 0x04000182 RID: 386
		public string estado_ok_ko_t2;

		// Token: 0x04000183 RID: 387
		public string estado_ok_ko_t3;

		// Token: 0x04000184 RID: 388
		public string estado_ok_ko_t4;

		// Token: 0x04000185 RID: 389
		public string estado_ok_ko_t5;
	}
}
