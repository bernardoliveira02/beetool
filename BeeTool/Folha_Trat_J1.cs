using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x02000011 RID: 17
	[DesignerGenerated]
	public partial class Folha_Trat_J1 : Form
	{
		// Token: 0x0600026D RID: 621 RVA: 0x00017140 File Offset: 0x00015340
		public Folha_Trat_J1()
		{
			base.Load += delegate(object a0, EventArgs a1)
			{
				this.Carregar();
			};
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.timercount = 10;
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.idfolhas_trat_j1 = MyProject.Forms.Folha_Trat.idfolhas_trat_j1;
			this.nova_ou_editada = MyProject.Forms.Folha_Trat.nova_ou_editada;
			this.sqlstr_j1 = MyProject.Forms.Folha_Trat.sqlstr_j1;
			this.bButton1Pushed = true;
			this.bButton2Pushed = true;
			this.bButton3Pushed = true;
			this.caminho_H = "\\\\S312BASE07\\ftp_data\\europa\\exploit\\";
			this.caminho_T = "\\\\s312base06\\groups_beecloud\\atusbase\\TFJ\\TFJ_RAPPORT\\";
			this.data_ano = DateAndTime.Year(DateAndTime.Now);
			this.InitializeComponent();
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0001A333 File Offset: 0x00018533
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0001A33D File Offset: 0x0001853D
		internal virtual GroupBox Gb_cab { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0001A346 File Offset: 0x00018546
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0001A350 File Offset: 0x00018550
		internal virtual Label Lb_atulogin { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0001A359 File Offset: 0x00018559
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0001A363 File Offset: 0x00018563
		internal virtual Label Lb_diasemana { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0001A36C File Offset: 0x0001856C
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0001A376 File Offset: 0x00018576
		internal virtual Label Lb_dia_ano { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0001A37F File Offset: 0x0001857F
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0001A389 File Offset: 0x00018589
		internal virtual Label Lb_datadodia { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0001A392 File Offset: 0x00018592
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0001A39C File Offset: 0x0001859C
		internal virtual GroupBox Gb_trat_mat { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0001A3A5 File Offset: 0x000185A5
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0001A3AF File Offset: 0x000185AF
		internal virtual Label Lb_Hi { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0001A3B8 File Offset: 0x000185B8
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0001A3C2 File Offset: 0x000185C2
		internal virtual Label Lb_OkKo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0001A3CB File Offset: 0x000185CB
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0001A3D5 File Offset: 0x000185D5
		internal virtual Label Lb_Hf { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0001A3DE File Offset: 0x000185DE
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0001A3E8 File Offset: 0x000185E8
		internal virtual Label Lb_tratamento { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0001A3F1 File Offset: 0x000185F1
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0001A3FB File Offset: 0x000185FB
		internal virtual Label Lb_t3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0001A404 File Offset: 0x00018604
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0001A40E File Offset: 0x0001860E
		internal virtual Label Lb_t2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0001A417 File Offset: 0x00018617
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0001A421 File Offset: 0x00018621
		internal virtual Label Lb_t1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0001A42A File Offset: 0x0001862A
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0001A434 File Offset: 0x00018634
		internal virtual Label Lb_t4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0001A43D File Offset: 0x0001863D
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0001A448 File Offset: 0x00018648
		internal virtual TextBox Tb_t7hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t7hf;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t7hf = this._Tb_t7hf;
				if (tb_t7hf != null)
				{
					tb_t7hf.MouseClick -= value2;
					tb_t7hf.LostFocus -= value3;
					tb_t7hf.Leave -= value4;
					tb_t7hf.KeyPress -= value5;
					tb_t7hf.MouseClick -= value6;
				}
				this._Tb_t7hf = value;
				tb_t7hf = this._Tb_t7hf;
				if (tb_t7hf != null)
				{
					tb_t7hf.MouseClick += value2;
					tb_t7hf.LostFocus += value3;
					tb_t7hf.Leave += value4;
					tb_t7hf.KeyPress += value5;
					tb_t7hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0001A508 File Offset: 0x00018708
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0001A514 File Offset: 0x00018714
		internal virtual TextBox Tb_t7hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t7hi;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t7hi = this._Tb_t7hi;
				if (tb_t7hi != null)
				{
					tb_t7hi.MouseClick -= value2;
					tb_t7hi.LostFocus -= value3;
					tb_t7hi.Leave -= value4;
					tb_t7hi.KeyPress -= value5;
					tb_t7hi.MouseClick -= value6;
				}
				this._Tb_t7hi = value;
				tb_t7hi = this._Tb_t7hi;
				if (tb_t7hi != null)
				{
					tb_t7hi.MouseClick += value2;
					tb_t7hi.LostFocus += value3;
					tb_t7hi.Leave += value4;
					tb_t7hi.KeyPress += value5;
					tb_t7hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0001A5D4 File Offset: 0x000187D4
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0001A5DE File Offset: 0x000187DE
		internal virtual Label Lb_t6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0001A5E7 File Offset: 0x000187E7
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0001A5F1 File Offset: 0x000187F1
		internal virtual Label Lb_t5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0001A5FA File Offset: 0x000187FA
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0001A604 File Offset: 0x00018804
		internal virtual GroupBox Gb_trat_frescos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0001A60D File Offset: 0x0001880D
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0001A617 File Offset: 0x00018817
		internal virtual Label Lb_diasemana_t8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0001A620 File Offset: 0x00018820
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0001A62A File Offset: 0x0001882A
		internal virtual Label Lb_t8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0001A633 File Offset: 0x00018833
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0001A63D File Offset: 0x0001883D
		internal virtual Label Lb_diasemana_t7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0001A646 File Offset: 0x00018846
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0001A650 File Offset: 0x00018850
		internal virtual Label Lb_t7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0001A659 File Offset: 0x00018859
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0001A663 File Offset: 0x00018863
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0001A66C File Offset: 0x0001886C
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0001A676 File Offset: 0x00018876
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0001A67F File Offset: 0x0001887F
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0001A689 File Offset: 0x00018889
		internal virtual Label Lb_tratamento2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0001A692 File Offset: 0x00018892
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0001A69C File Offset: 0x0001889C
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0001A6A5 File Offset: 0x000188A5
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0001A6B0 File Offset: 0x000188B0
		internal virtual TextBox Tb_t8hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t8hi;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t8hi = this._Tb_t8hi;
				if (tb_t8hi != null)
				{
					tb_t8hi.MouseClick -= value2;
					tb_t8hi.LostFocus -= value3;
					tb_t8hi.Leave -= value4;
					tb_t8hi.KeyPress -= value5;
					tb_t8hi.MouseClick -= value6;
				}
				this._Tb_t8hi = value;
				tb_t8hi = this._Tb_t8hi;
				if (tb_t8hi != null)
				{
					tb_t8hi.MouseClick += value2;
					tb_t8hi.LostFocus += value3;
					tb_t8hi.Leave += value4;
					tb_t8hi.KeyPress += value5;
					tb_t8hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0001A770 File Offset: 0x00018970
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0001A77C File Offset: 0x0001897C
		internal virtual TextBox Tb_t8hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t8hf;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t8hf = this._Tb_t8hf;
				if (tb_t8hf != null)
				{
					tb_t8hf.MouseClick -= value2;
					tb_t8hf.LostFocus -= value3;
					tb_t8hf.Leave -= value4;
					tb_t8hf.KeyPress -= value5;
					tb_t8hf.MouseClick -= value6;
				}
				this._Tb_t8hf = value;
				tb_t8hf = this._Tb_t8hf;
				if (tb_t8hf != null)
				{
					tb_t8hf.MouseClick += value2;
					tb_t8hf.LostFocus += value3;
					tb_t8hf.Leave += value4;
					tb_t8hf.KeyPress += value5;
					tb_t8hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0001A83C File Offset: 0x00018A3C
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0001A848 File Offset: 0x00018A48
		internal virtual TextBox Tb_t6
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t6;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t = this._Tb_t6;
				if (tb_t != null)
				{
					tb_t.MouseClick -= value2;
					tb_t.LostFocus -= value3;
					tb_t.Leave -= value4;
					tb_t.KeyPress -= value5;
					tb_t.MouseClick -= value6;
				}
				this._Tb_t6 = value;
				tb_t = this._Tb_t6;
				if (tb_t != null)
				{
					tb_t.MouseClick += value2;
					tb_t.LostFocus += value3;
					tb_t.Leave += value4;
					tb_t.KeyPress += value5;
					tb_t.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0001A908 File Offset: 0x00018B08
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0001A914 File Offset: 0x00018B14
		internal virtual TextBox Tb_t5
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t = this._Tb_t5;
				if (tb_t != null)
				{
					tb_t.MouseClick -= value2;
					tb_t.LostFocus -= value3;
					tb_t.Leave -= value4;
					tb_t.KeyPress -= value5;
					tb_t.MouseClick -= value6;
				}
				this._Tb_t5 = value;
				tb_t = this._Tb_t5;
				if (tb_t != null)
				{
					tb_t.MouseClick += value2;
					tb_t.LostFocus += value3;
					tb_t.Leave += value4;
					tb_t.KeyPress += value5;
					tb_t.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0001A9D4 File Offset: 0x00018BD4
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0001A9E0 File Offset: 0x00018BE0
		internal virtual TextBox Tb_t4
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t = this._Tb_t4;
				if (tb_t != null)
				{
					tb_t.MouseClick -= value2;
					tb_t.LostFocus -= value3;
					tb_t.Leave -= value4;
					tb_t.KeyPress -= value5;
					tb_t.MouseClick -= value6;
				}
				this._Tb_t4 = value;
				tb_t = this._Tb_t4;
				if (tb_t != null)
				{
					tb_t.MouseClick += value2;
					tb_t.LostFocus += value3;
					tb_t.Leave += value4;
					tb_t.KeyPress += value5;
					tb_t.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0001AAA0 File Offset: 0x00018CA0
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0001AAAC File Offset: 0x00018CAC
		internal virtual TextBox Tb_t3
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t = this._Tb_t3;
				if (tb_t != null)
				{
					tb_t.MouseClick -= value2;
					tb_t.LostFocus -= value3;
					tb_t.Leave -= value4;
					tb_t.KeyPress -= value5;
					tb_t.MouseClick -= value6;
				}
				this._Tb_t3 = value;
				tb_t = this._Tb_t3;
				if (tb_t != null)
				{
					tb_t.MouseClick += value2;
					tb_t.LostFocus += value3;
					tb_t.Leave += value4;
					tb_t.KeyPress += value5;
					tb_t.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0001AB6C File Offset: 0x00018D6C
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0001AB78 File Offset: 0x00018D78
		internal virtual TextBox Tb_t2
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t = this._Tb_t2;
				if (tb_t != null)
				{
					tb_t.MouseClick -= value2;
					tb_t.LostFocus -= value3;
					tb_t.Leave -= value4;
					tb_t.KeyPress -= value5;
					tb_t.MouseClick -= value6;
				}
				this._Tb_t2 = value;
				tb_t = this._Tb_t2;
				if (tb_t != null)
				{
					tb_t.MouseClick += value2;
					tb_t.LostFocus += value3;
					tb_t.Leave += value4;
					tb_t.KeyPress += value5;
					tb_t.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0001AC38 File Offset: 0x00018E38
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0001AC44 File Offset: 0x00018E44
		internal virtual TextBox Tb_t1
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_lostfocus);
				EventHandler value4 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value5 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value6 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t = this._Tb_t1;
				if (tb_t != null)
				{
					tb_t.MouseClick -= value2;
					tb_t.LostFocus -= value3;
					tb_t.Leave -= value4;
					tb_t.KeyPress -= value5;
					tb_t.MouseClick -= value6;
				}
				this._Tb_t1 = value;
				tb_t = this._Tb_t1;
				if (tb_t != null)
				{
					tb_t.MouseClick += value2;
					tb_t.LostFocus += value3;
					tb_t.Leave += value4;
					tb_t.KeyPress += value5;
					tb_t.MouseClick += value6;
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0001AD04 File Offset: 0x00018F04
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0001AD10 File Offset: 0x00018F10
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

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0001AD53 File Offset: 0x00018F53
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0001AD60 File Offset: 0x00018F60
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0001ADA3 File Offset: 0x00018FA3
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0001ADB0 File Offset: 0x00018FB0
		internal virtual Button Bt_t6_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t6_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t6_ko = this._Bt_t6_ko;
				if (bt_t6_ko != null)
				{
					bt_t6_ko.MouseDown -= value2;
				}
				this._Bt_t6_ko = value;
				bt_t6_ko = this._Bt_t6_ko;
				if (bt_t6_ko != null)
				{
					bt_t6_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0001ADF3 File Offset: 0x00018FF3
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0001AE00 File Offset: 0x00019000
		internal virtual Button Bt_t6_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t6_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t6_ok = this._Bt_t6_ok;
				if (bt_t6_ok != null)
				{
					bt_t6_ok.MouseDown -= value2;
				}
				this._Bt_t6_ok = value;
				bt_t6_ok = this._Bt_t6_ok;
				if (bt_t6_ok != null)
				{
					bt_t6_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0001AE43 File Offset: 0x00019043
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0001AE50 File Offset: 0x00019050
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

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0001AE93 File Offset: 0x00019093
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0001AEA0 File Offset: 0x000190A0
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

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0001AEE3 File Offset: 0x000190E3
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0001AEF0 File Offset: 0x000190F0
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

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0001AF33 File Offset: 0x00019133
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0001AF40 File Offset: 0x00019140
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

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0001AF83 File Offset: 0x00019183
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0001AF90 File Offset: 0x00019190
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

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0001AFD3 File Offset: 0x000191D3
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0001AFE0 File Offset: 0x000191E0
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

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0001B023 File Offset: 0x00019223
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0001B030 File Offset: 0x00019230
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

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0001B073 File Offset: 0x00019273
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0001B080 File Offset: 0x00019280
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

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0001B0C3 File Offset: 0x000192C3
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0001B0D0 File Offset: 0x000192D0
		internal virtual Button Bt_t8_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t8_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t8_ko = this._Bt_t8_ko;
				if (bt_t8_ko != null)
				{
					bt_t8_ko.MouseDown -= value2;
				}
				this._Bt_t8_ko = value;
				bt_t8_ko = this._Bt_t8_ko;
				if (bt_t8_ko != null)
				{
					bt_t8_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0001B113 File Offset: 0x00019313
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x0001B120 File Offset: 0x00019320
		internal virtual Button Bt_t8_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t8_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t8_ok = this._Bt_t8_ok;
				if (bt_t8_ok != null)
				{
					bt_t8_ok.MouseDown -= value2;
				}
				this._Bt_t8_ok = value;
				bt_t8_ok = this._Bt_t8_ok;
				if (bt_t8_ok != null)
				{
					bt_t8_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0001B163 File Offset: 0x00019363
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0001B170 File Offset: 0x00019370
		internal virtual Button Bt_t7_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t7_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t7_ko = this._Bt_t7_ko;
				if (bt_t7_ko != null)
				{
					bt_t7_ko.MouseDown -= value2;
				}
				this._Bt_t7_ko = value;
				bt_t7_ko = this._Bt_t7_ko;
				if (bt_t7_ko != null)
				{
					bt_t7_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0001B1B3 File Offset: 0x000193B3
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x0001B1C0 File Offset: 0x000193C0
		internal virtual Button Bt_t7_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t7_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t7_ok = this._Bt_t7_ok;
				if (bt_t7_ok != null)
				{
					bt_t7_ok.MouseDown -= value2;
				}
				this._Bt_t7_ok = value;
				bt_t7_ok = this._Bt_t7_ok;
				if (bt_t7_ok != null)
				{
					bt_t7_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0001B203 File Offset: 0x00019403
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x0001B20D File Offset: 0x0001940D
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0001B216 File Offset: 0x00019416
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x0001B220 File Offset: 0x00019420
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
				EventHandler value2 = new EventHandler(this.Pb1_Click);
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0001B263 File Offset: 0x00019463
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0001B270 File Offset: 0x00019470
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
				EventHandler value2 = new EventHandler(this.Pb1_Click);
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

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0001B2B3 File Offset: 0x000194B3
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0001B2C0 File Offset: 0x000194C0
		internal virtual Button Rapport_exploitation
		{
			[CompilerGenerated]
			get
			{
				return this._Rapport_exploitation;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rapport_exploitation_Click);
				Button rapport_exploitation = this._Rapport_exploitation;
				if (rapport_exploitation != null)
				{
					rapport_exploitation.Click -= value2;
				}
				this._Rapport_exploitation = value;
				rapport_exploitation = this._Rapport_exploitation;
				if (rapport_exploitation != null)
				{
					rapport_exploitation.Click += value2;
				}
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0001B303 File Offset: 0x00019503
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0001B310 File Offset: 0x00019510
		internal virtual Button Bt_t10_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t10_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t10_ko = this._Bt_t10_ko;
				if (bt_t10_ko != null)
				{
					bt_t10_ko.MouseDown -= value2;
				}
				this._Bt_t10_ko = value;
				bt_t10_ko = this._Bt_t10_ko;
				if (bt_t10_ko != null)
				{
					bt_t10_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0001B353 File Offset: 0x00019553
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x0001B360 File Offset: 0x00019560
		internal virtual Button Bt_t10_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t10_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t10_ok = this._Bt_t10_ok;
				if (bt_t10_ok != null)
				{
					bt_t10_ok.MouseDown -= value2;
				}
				this._Bt_t10_ok = value;
				bt_t10_ok = this._Bt_t10_ok;
				if (bt_t10_ok != null)
				{
					bt_t10_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0001B3A3 File Offset: 0x000195A3
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0001B3B0 File Offset: 0x000195B0
		internal virtual Button Bt_t9_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t9_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t9_ok = this._Bt_t9_ok;
				if (bt_t9_ok != null)
				{
					bt_t9_ok.MouseDown -= value2;
				}
				this._Bt_t9_ok = value;
				bt_t9_ok = this._Bt_t9_ok;
				if (bt_t9_ok != null)
				{
					bt_t9_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0001B3F3 File Offset: 0x000195F3
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x0001B400 File Offset: 0x00019600
		internal virtual TextBox Tb_t10
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t10;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value4 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value5 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t = this._Tb_t10;
				if (tb_t != null)
				{
					tb_t.MouseClick -= value2;
					tb_t.Leave -= value3;
					tb_t.KeyPress -= value4;
					tb_t.MouseClick -= value5;
				}
				this._Tb_t10 = value;
				tb_t = this._Tb_t10;
				if (tb_t != null)
				{
					tb_t.MouseClick += value2;
					tb_t.Leave += value3;
					tb_t.KeyPress += value4;
					tb_t.MouseClick += value5;
				}
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0001B4A0 File Offset: 0x000196A0
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x0001B4AA File Offset: 0x000196AA
		internal virtual PictureBox Pb3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0001B4B3 File Offset: 0x000196B3
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x0001B4BD File Offset: 0x000196BD
		internal virtual Label Lb_t10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0001B4C6 File Offset: 0x000196C6
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0001B4D0 File Offset: 0x000196D0
		internal virtual TextBox Tb_t9
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t9;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_select);
				EventHandler value3 = new EventHandler(this.Textbox_leave);
				KeyPressEventHandler value4 = new KeyPressEventHandler(this.Textbox_KeyPress);
				MouseEventHandler value5 = new MouseEventHandler(this.Tb_select);
				TextBox tb_t = this._Tb_t9;
				if (tb_t != null)
				{
					tb_t.MouseClick -= value2;
					tb_t.Leave -= value3;
					tb_t.KeyPress -= value4;
					tb_t.MouseClick -= value5;
				}
				this._Tb_t9 = value;
				tb_t = this._Tb_t9;
				if (tb_t != null)
				{
					tb_t.MouseClick += value2;
					tb_t.Leave += value3;
					tb_t.KeyPress += value4;
					tb_t.MouseClick += value5;
				}
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0001B570 File Offset: 0x00019770
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0001B57A File Offset: 0x0001977A
		internal virtual Label Lb_t9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0001B583 File Offset: 0x00019783
		// (set) Token: 0x060002EF RID: 751 RVA: 0x0001B590 File Offset: 0x00019790
		internal virtual Button Bt_t9_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t9_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas);
				MouseEventHandler value3 = new MouseEventHandler(this.Preencher_horas);
				Button bt_t9_ko = this._Bt_t9_ko;
				if (bt_t9_ko != null)
				{
					bt_t9_ko.MouseDown -= value2;
					bt_t9_ko.MouseDown -= value3;
				}
				this._Bt_t9_ko = value;
				bt_t9_ko = this._Bt_t9_ko;
				if (bt_t9_ko != null)
				{
					bt_t9_ko.MouseDown += value2;
					bt_t9_ko.MouseDown += value3;
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0001B5EE File Offset: 0x000197EE
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0001B5F8 File Offset: 0x000197F8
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

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0001B63B File Offset: 0x0001983B
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x0001B645 File Offset: 0x00019845
		internal virtual GroupBox Gb_cab1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x0001B64E File Offset: 0x0001984E
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x0001B658 File Offset: 0x00019858
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x060002F6 RID: 758 RVA: 0x0001B664 File Offset: 0x00019864
		private void Carregar()
		{
			MyProject.Forms.Menu_app.Timer_Timeout.Stop();
			this.Todos_bt_p_timeout();
			this.Text = "Folha Tratamento J1 - Nova";
			this.Lb_atulogin.Text = Conversions.ToString(this.atu_login);
			this.Lb_datadodia.Text = Conversions.ToString(DateTime.Today);
			this.Lb_dia_ano.Text = DateTime.Today.DayOfYear.ToString("D3");
			checked
			{
				this.Gb_cab.Top = (int)(base.WindowState + 20);
				this.Gb_cab.Left = base.ClientSize.Width / 2 - this.Gb_cab.Width / 2;
				bool flag = Operators.ConditionalCompareObjectEqual(this.nova_ou_editada, true, false);
				if (flag)
				{
					MyProject.Forms.Folha_Trat.Bt_nova.Enabled = false;
					MyProject.Forms.Folha_Trat.Bt_editar.Enabled = false;
					MyProject.Forms.Folha_Trat.Bt_suprimir.Enabled = false;
					MyProject.Forms.Folha_Trat.rb_j1.Enabled = false;
					MyProject.Forms.Folha_Trat.rb_j2.Enabled = false;
					MyProject.Forms.Folha_Trat.DataGridView1.Enabled = false;
					MyProject.Forms.Folha_Trat.ControlBox = false;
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
				bool flag3 = Operators.CompareString(this.dia_sem, "Sábado", false) == 0;
				if (flag3)
				{
					this.Sabado();
				}
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0001B860 File Offset: 0x00019A60
		public void Todos_bt_p_timeout()
		{
			try
			{
				foreach (Button b in this.Gb_trat_mat.Controls.OfType<Button>())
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
				foreach (TextBox b2 in this.Gb_trat_mat.Controls.OfType<TextBox>())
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
				foreach (Button b3 in this.Gb_trat_frescos.Controls.OfType<Button>())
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
				foreach (TextBox b4 in this.Gb_trat_frescos.Controls.OfType<TextBox>())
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
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0001BA34 File Offset: 0x00019C34
		public void Timeout(object sender, EventArgs e)
		{
			this.Timer_Timeout.Stop();
			this.Timer_Timeout.Interval = 5400000;
			this.Timer_Timeout.Start();
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0001BA60 File Offset: 0x00019C60
		private void Timer_Timeout_Tick(object sender, EventArgs e)
		{
			this.Timer_Timeout.Stop();
			Application.Restart();
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0001BA78 File Offset: 0x00019C78
		private void Dia_semana()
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

		// Token: 0x060002FB RID: 763 RVA: 0x0001BB74 File Offset: 0x00019D74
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
			this.Lb_diasemana_t7.Text = converterDia;
			this.Lb_diasemana_t8.Text = converterDia;
			this.dia_sem = converterDia;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0001BC84 File Offset: 0x00019E84
		public void Sabado()
		{
			base.Size = new Size(844, 770);
			this.Gb_trat_mat.Size = new Size(805, 470);
			checked
			{
				this.Gb_trat_mat.Top = (int)(base.WindowState + 110);
				this.Gb_trat_frescos.Top = (int)(base.WindowState + 580);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0001BCF0 File Offset: 0x00019EF0
		private void Editada()
		{
			this.Text = "Folha Tratamento J1 - Editada";
			this.ver = "0";
			DataSet ds = new DataSet();
			string sql_select = Conversions.ToString(Operators.AddObject(Operators.AddObject("select * from folhas_trat_j1 where idfolhas_trat_j1='", this.idfolhas_trat_j1), "'"));
			ds = acesso_bd.obter_dados(sql_select, "folhas_trat_j1");
			this.dia_sem = ds.Tables["folhas_trat_j1"].Rows[0]["dia_sem"].ToString();
			this.Lb_diasemana_t7.Text = this.dia_sem;
			this.Lb_diasemana_t8.Text = this.dia_sem;
			this.Lb_atulogin.Text = ds.Tables["folhas_trat_j1"].Rows[0]["atu"].ToString();
			this.Lb_diasemana.Text = ds.Tables["folhas_trat_j1"].Rows[0]["dia_semana"].ToString();
			this.Lb_datadodia.Text = ds.Tables["folhas_trat_j1"].Rows[0]["data_dia"].ToString();
			this.Lb_dia_ano.Text = ds.Tables["folhas_trat_j1"].Rows[0]["dia_ano"].ToString();
			this.Tb_t1.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_t1"].ToString();
			this.Tb_t2.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_t2"].ToString();
			this.Tb_t3.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_t3"].ToString();
			this.Tb_t4.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_t4"].ToString();
			this.Tb_t5.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_t5"].ToString();
			this.Tb_t6.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_t6"].ToString();
			this.Tb_t7hi.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_inic_t7"].ToString();
			this.Tb_t7hf.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_fim_t7"].ToString();
			this.Tb_t8hi.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_inic_t8"].ToString();
			this.Tb_t8hf.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_fim_t8"].ToString();
			this.Tb_t9.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_t9"].ToString();
			this.Tb_t10.Text = ds.Tables["folhas_trat_j1"].Rows[0]["horas_t10"].ToString();
			bool flag = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t1_ok_ko"].ToString(), "1", false) == 0;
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
			bool flag2 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t2_ok_ko"].ToString(), "1", false) == 0;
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
			bool flag3 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t3_ok_ko"].ToString(), "1", false) == 0;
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
			bool flag4 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t4_ok_ko"].ToString(), "1", false) == 0;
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
			bool flag5 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t5_ok_ko"].ToString(), "1", false) == 0;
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
			bool flag6 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t6_ok_ko"].ToString(), "1", false) == 0;
			if (flag6)
			{
				this.Bt_t6_ko.Enabled = false;
				this.estado_ok_ko_t6 = "1";
			}
			else
			{
				this.Bt_t6_ok.Enabled = false;
				this.estado_ok_ko_t6 = "0";
			}
			bool flag7 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t7_ok_ko"].ToString(), "1", false) == 0;
			if (flag7)
			{
				this.Bt_t7_ko.Enabled = false;
				this.estado_ok_ko_t7 = "1";
			}
			else
			{
				this.Bt_t7_ok.Enabled = false;
				this.estado_ok_ko_t7 = "0";
			}
			bool flag8 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t8_ok_ko"].ToString(), "1", false) == 0;
			if (flag8)
			{
				this.Bt_t8_ko.Enabled = false;
				this.estado_ok_ko_t8 = "1";
			}
			else
			{
				this.Bt_t8_ok.Enabled = false;
				this.estado_ok_ko_t8 = "0";
			}
			bool flag9 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t9_ok_ko"].ToString(), "1", false) == 0;
			if (flag9)
			{
				this.Bt_t9_ko.Enabled = false;
				this.estado_ok_ko_t9 = "1";
			}
			else
			{
				this.Bt_t9_ok.Enabled = false;
				this.estado_ok_ko_t9 = "0";
			}
			bool flag10 = Operators.CompareString(ds.Tables["folhas_trat_j1"].Rows[0]["horas_t10_ok_ko"].ToString(), "1", false) == 0;
			if (flag10)
			{
				this.Bt_t10_ko.Enabled = false;
				this.estado_ok_ko_t10 = "1";
			}
			else
			{
				this.Bt_t10_ok.Enabled = false;
				this.estado_ok_ko_t10 = "0";
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0001C578 File Offset: 0x0001A778
		public void Visualizar()
		{
			this.Editada();
			this.Text = "Folha Tratamento J1 - Visualizar";
			this.Tb_t1.Enabled = false;
			this.Tb_t2.Enabled = false;
			this.Rapport_exploitation.Enabled = false;
			this.Tb_t3.Enabled = false;
			this.Tb_t4.Enabled = false;
			this.Tb_t5.Enabled = false;
			this.Tb_t6.Enabled = false;
			this.Tb_t7hi.Enabled = false;
			this.Tb_t7hf.Enabled = false;
			this.Tb_t8hi.Enabled = false;
			this.Tb_t8hf.Enabled = false;
			this.Pb1.Enabled = false;
			this.Pb2.Enabled = false;
			this.Pb3.Enabled = false;
			this.Tb_t9.Enabled = false;
			this.Tb_t10.Enabled = false;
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
			bool flag6 = !this.Bt_t6_ok.Enabled;
			if (flag6)
			{
				this.Bt_t6_ok.Visible = false;
				this.Bt_t6_ko.Enabled = false;
			}
			else
			{
				this.Bt_t6_ko.Visible = false;
				this.Bt_t6_ok.Enabled = false;
			}
			bool flag7 = !this.Bt_t7_ok.Enabled;
			if (flag7)
			{
				this.Bt_t7_ok.Visible = false;
				this.Bt_t7_ko.Enabled = false;
			}
			else
			{
				this.Bt_t7_ko.Visible = false;
				this.Bt_t7_ok.Enabled = false;
			}
			bool flag8 = !this.Bt_t8_ok.Enabled;
			if (flag8)
			{
				this.Bt_t8_ok.Visible = false;
				this.Bt_t8_ko.Enabled = false;
			}
			else
			{
				this.Bt_t8_ko.Visible = false;
				this.Bt_t8_ok.Enabled = false;
			}
			bool flag9 = !this.Bt_t9_ok.Enabled;
			if (flag9)
			{
				this.Bt_t9_ok.Visible = false;
				this.Bt_t9_ko.Enabled = false;
			}
			else
			{
				this.Bt_t9_ko.Visible = false;
				this.Bt_t9_ok.Enabled = false;
			}
			bool flag10 = !this.Bt_t10_ok.Enabled;
			if (flag10)
			{
				this.Bt_t10_ok.Visible = false;
				this.Bt_t10_ko.Enabled = false;
			}
			else
			{
				this.Bt_t10_ko.Visible = false;
				this.Bt_t10_ok.Enabled = false;
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0001C964 File Offset: 0x0001AB64
		public void Preencher_horas(object sender, MouseEventArgs e)
		{
			string name = ((Button)sender).Name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 2165376431U)
			{
				if (num <= 514057157U)
				{
					if (num <= 204671510U)
					{
						if (num != 115298257U)
						{
							if (num == 204671510U)
							{
								if (Operators.CompareString(name, "Bt_t9_ok", false) == 0)
								{
									bool flag = this.bButton1Pushed;
									if (flag)
									{
										bool flag2 = e.Button == MouseButtons.Right;
										if (flag2)
										{
											this.Bt_t9_ko.Enabled = true;
										}
										else
										{
											this.Tb_t9.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
											this.Bt_t9_ko.Enabled = false;
											this.estado_ok_ko_t9 = "1";
											this.Update_bd();
										}
									}
								}
							}
						}
						else if (Operators.CompareString(name, "Bt_t6_ko", false) == 0)
						{
							bool flag3 = this.bButton1Pushed;
							if (flag3)
							{
								bool flag4 = e.Button == MouseButtons.Right;
								if (flag4)
								{
									this.Bt_t6_ok.Enabled = true;
								}
								else
								{
									this.Tb_t6.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.Bt_t6_ok.Enabled = false;
									this.estado_ok_ko_t6 = "0";
									this.Update_bd();
								}
							}
						}
					}
					else if (num != 297418292U)
					{
						if (num != 446255133U)
						{
							if (num == 514057157U)
							{
								if (Operators.CompareString(name, "Bt_t2_ok", false) == 0)
								{
									bool flag5 = this.bButton1Pushed;
									if (flag5)
									{
										bool flag6 = e.Button == MouseButtons.Right;
										if (flag6)
										{
											this.Bt_t2_ko.Enabled = true;
										}
										else
										{
											this.Tb_t2.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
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
							bool flag7 = this.bButton1Pushed;
							if (flag7)
							{
								bool flag8 = e.Button == MouseButtons.Right;
								if (flag8)
								{
									this.Bt_t2_ok.Enabled = true;
								}
								else
								{
									this.Tb_t2.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.Bt_t2_ok.Enabled = false;
									this.estado_ok_ko_t2 = "0";
									this.Update_bd();
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t10_ok", false) == 0)
					{
						bool flag9 = this.bButton1Pushed;
						if (flag9)
						{
							bool flag10 = e.Button == MouseButtons.Right;
							if (flag10)
							{
								this.Bt_t10_ko.Enabled = true;
							}
							else
							{
								this.Tb_t10.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.Bt_t10_ko.Enabled = false;
								this.estado_ok_ko_t10 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (num <= 584483209U)
				{
					if (num != 561078395U)
					{
						if (num == 584483209U)
						{
							if (Operators.CompareString(name, "Bt_t6_ok", false) == 0)
							{
								bool flag11 = this.bButton1Pushed;
								if (flag11)
								{
									bool flag12 = e.Button == MouseButtons.Right;
									if (flag12)
									{
										this.Bt_t6_ko.Enabled = true;
									}
									else
									{
										this.Tb_t6.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.Bt_t6_ko.Enabled = false;
										this.estado_ok_ko_t6 = "1";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t4_ko", false) == 0)
					{
						bool flag13 = this.bButton1Pushed;
						if (flag13)
						{
							bool flag14 = e.Button == MouseButtons.Right;
							if (flag14)
							{
								this.Bt_t4_ok.Enabled = true;
							}
							else
							{
								this.Tb_t4.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.Bt_t4_ok.Enabled = false;
								this.estado_ok_ko_t4 = "0";
								this.Update_bd();
							}
						}
					}
				}
				else if (num != 1694911551U)
				{
					if (num != 1906651724U)
					{
						if (num == 2165376431U)
						{
							if (Operators.CompareString(name, "Bt_t8_ko", false) == 0)
							{
								bool flag15 = this.bButton3Pushed;
								if (flag15)
								{
									bool flag16 = e.Button == MouseButtons.Right;
									if (flag16)
									{
										this.Bt_t8_ok.Enabled = true;
									}
									else
									{
										this.Tb_t8hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton3Pushed = false;
										this.Bt_t8_ok.Enabled = false;
										this.estado_ok_ko_t8 = "0";
										this.Update_bd();
									}
								}
								else
								{
									bool flag17 = e.Button == MouseButtons.Right;
									if (flag17)
									{
										this.Bt_t8_ok.Enabled = true;
									}
									else
									{
										this.Tb_t8hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton3Pushed = true;
										this.Bt_t8_ok.Enabled = false;
										this.estado_ok_ko_t8 = "0";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t3_ko", false) == 0)
					{
						bool flag18 = this.bButton1Pushed;
						if (flag18)
						{
							bool flag19 = e.Button == MouseButtons.Right;
							if (flag19)
							{
								this.Bt_t3_ok.Enabled = true;
							}
							else
							{
								this.Tb_t3.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.Bt_t3_ok.Enabled = false;
								this.estado_ok_ko_t3 = "0";
								this.Update_bd();
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t8_ok", false) == 0)
				{
					bool flag20 = this.bButton3Pushed;
					if (flag20)
					{
						bool flag21 = e.Button == MouseButtons.Right;
						if (flag21)
						{
							this.Bt_t8_ko.Enabled = true;
						}
						else
						{
							this.Tb_t8hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton3Pushed = false;
							this.Bt_t8_ko.Enabled = false;
							this.estado_ok_ko_t8 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag22 = e.Button == MouseButtons.Right;
						if (flag22)
						{
							this.Bt_t8_ko.Enabled = true;
						}
						else
						{
							this.Tb_t8hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton3Pushed = true;
							this.Bt_t8_ko.Enabled = false;
							this.estado_ok_ko_t8 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (num <= 2527808416U)
			{
				if (num <= 2340541126U)
				{
					if (num != 2272739102U)
					{
						if (num == 2340541126U)
						{
							if (Operators.CompareString(name, "Bt_t1_ko", false) == 0)
							{
								bool flag23 = this.bButton1Pushed;
								if (flag23)
								{
									bool flag24 = e.Button == MouseButtons.Right;
									if (flag24)
									{
										this.Bt_t1_ok.Enabled = true;
									}
									else
									{
										this.Tb_t1.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.Bt_t1_ok.Enabled = false;
										this.estado_ok_ko_t1 = "0";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t1_ok", false) == 0)
					{
						bool flag25 = this.bButton1Pushed;
						if (flag25)
						{
							bool flag26 = e.Button == MouseButtons.Right;
							if (flag26)
							{
								this.Bt_t1_ko.Enabled = true;
							}
							else
							{
								this.Tb_t1.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.Bt_t1_ko.Enabled = false;
								this.estado_ok_ko_t1 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (num != 2460006392U)
				{
					if (num != 2511337556U)
					{
						if (num == 2527808416U)
						{
							if (Operators.CompareString(name, "Bt_t7_ko", false) == 0)
							{
								bool flag27 = this.bButton2Pushed;
								if (flag27)
								{
									bool flag28 = e.Button == MouseButtons.Right;
									if (flag28)
									{
										this.Bt_t7_ok.Enabled = true;
									}
									else
									{
										this.Tb_t7hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton2Pushed = false;
										this.Bt_t7_ok.Enabled = false;
										this.estado_ok_ko_t7 = "0";
										this.Update_bd();
									}
								}
								else
								{
									bool flag29 = e.Button == MouseButtons.Right;
									if (flag29)
									{
										this.Bt_t7_ok.Enabled = true;
									}
									else
									{
										this.Tb_t7hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton2Pushed = true;
										this.Bt_t7_ok.Enabled = false;
										this.estado_ok_ko_t7 = "0";
										this.Update_bd();
									}
								}
								this.bButton1Pushed = true;
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t3_ok", false) == 0)
					{
						bool flag30 = this.bButton1Pushed;
						if (flag30)
						{
							bool flag31 = e.Button == MouseButtons.Right;
							if (flag31)
							{
								this.Bt_t3_ko.Enabled = true;
							}
							else
							{
								this.Tb_t3.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.Bt_t3_ko.Enabled = false;
								this.estado_ok_ko_t3 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t7_ok", false) == 0)
				{
					bool flag32 = this.bButton2Pushed;
					if (flag32)
					{
						bool flag33 = e.Button == MouseButtons.Right;
						if (flag33)
						{
							this.Bt_t7_ko.Enabled = true;
						}
						else
						{
							this.Tb_t7hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton2Pushed = false;
							this.Bt_t7_ko.Enabled = false;
							this.estado_ok_ko_t7 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag34 = e.Button == MouseButtons.Right;
						if (flag34)
						{
							this.Bt_t7_ko.Enabled = true;
						}
						else
						{
							this.Tb_t7hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton2Pushed = true;
							this.Bt_t7_ko.Enabled = false;
							this.estado_ok_ko_t7 = "1";
							this.Update_bd();
						}
					}
					this.bButton1Pushed = true;
				}
			}
			else if (num <= 3487544946U)
			{
				if (num != 3419846090U)
				{
					if (num == 3487544946U)
					{
						if (Operators.CompareString(name, "Bt_t5_ok", false) == 0)
						{
							bool flag35 = this.bButton1Pushed;
							if (flag35)
							{
								bool flag36 = e.Button == MouseButtons.Right;
								if (flag36)
								{
									this.Bt_t5_ko.Enabled = true;
								}
								else
								{
									this.Tb_t5.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.Bt_t5_ko.Enabled = false;
									this.estado_ok_ko_t5 = "1";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t5_ko", false) == 0)
				{
					bool flag37 = this.bButton1Pushed;
					if (flag37)
					{
						bool flag38 = e.Button == MouseButtons.Right;
						if (flag38)
						{
							this.Bt_t5_ok.Enabled = true;
						}
						else
						{
							this.Tb_t5.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.Bt_t5_ok.Enabled = false;
							this.estado_ok_ko_t5 = "0";
							this.Update_bd();
						}
					}
				}
			}
			else if (num != 3987699756U)
			{
				if (num != 4030557022U)
				{
					if (num == 4252639787U)
					{
						if (Operators.CompareString(name, "Bt_t4_ok", false) == 0)
						{
							bool flag39 = this.bButton1Pushed;
							if (flag39)
							{
								bool flag40 = e.Button == MouseButtons.Right;
								if (flag40)
								{
									this.Bt_t4_ko.Enabled = true;
								}
								else
								{
									this.Tb_t4.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.Bt_t4_ko.Enabled = false;
									this.estado_ok_ko_t4 = "1";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t9_ko", false) == 0)
				{
					bool flag41 = this.bButton1Pushed;
					if (flag41)
					{
						bool flag42 = e.Button == MouseButtons.Right;
						if (flag42)
						{
							this.Bt_t9_ok.Enabled = true;
						}
						else
						{
							this.Tb_t9.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.Bt_t9_ok.Enabled = false;
							this.estado_ok_ko_t9 = "0";
							this.Update_bd();
						}
					}
				}
			}
			else if (Operators.CompareString(name, "Bt_t10_ko", false) == 0)
			{
				bool flag43 = this.bButton1Pushed;
				if (flag43)
				{
					bool flag44 = e.Button == MouseButtons.Right;
					if (flag44)
					{
						this.Bt_t10_ok.Enabled = true;
					}
					else
					{
						this.Tb_t10.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
						this.Bt_t10_ok.Enabled = false;
						this.estado_ok_ko_t10 = "0";
						this.Update_bd();
					}
				}
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0001DC6C File Offset: 0x0001BE6C
		private void Tb_select(object sender, EventArgs e)
		{
			string name = ((TextBox)sender).Name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 3137908761U)
			{
				if (num <= 2188267834U)
				{
					if (num != 195557113U)
					{
						if (num != 1970158787U)
						{
							if (num == 2188267834U)
							{
								if (Operators.CompareString(name, "Tb_t7hi", false) == 0)
								{
									this.Tb_t7hi.SelectAll();
								}
							}
						}
						else if (Operators.CompareString(name, "Tb_t7hf", false) == 0)
						{
							this.Tb_t7hf.SelectAll();
						}
					}
					else if (Operators.CompareString(name, "Tb_t10", false) == 0)
					{
						this.Tb_t10.SelectAll();
					}
				}
				else if (num != 3104353523U)
				{
					if (num != 3121131142U)
					{
						if (num == 3137908761U)
						{
							if (Operators.CompareString(name, "Tb_t3", false) == 0)
							{
								this.Tb_t3.SelectAll();
							}
						}
					}
					else if (Operators.CompareString(name, "Tb_t2", false) == 0)
					{
						this.Tb_t2.SelectAll();
					}
				}
				else if (Operators.CompareString(name, "Tb_t1", false) == 0)
				{
					this.Tb_t1.SelectAll();
				}
			}
			else if (num <= 3188241618U)
			{
				if (num != 3154686380U)
				{
					if (num != 3171463999U)
					{
						if (num == 3188241618U)
						{
							if (Operators.CompareString(name, "Tb_t6", false) == 0)
							{
								this.Tb_t6.SelectAll();
							}
						}
					}
					else if (Operators.CompareString(name, "Tb_t5", false) == 0)
					{
						this.Tb_t5.SelectAll();
					}
				}
				else if (Operators.CompareString(name, "Tb_t4", false) == 0)
				{
					this.Tb_t4.SelectAll();
				}
			}
			else if (num != 3238574475U)
			{
				if (num != 3811453595U)
				{
					if (num == 3954773434U)
					{
						if (Operators.CompareString(name, "Tb_t8f", false) == 0)
						{
							this.Tb_t8hf.SelectAll();
						}
					}
				}
				else if (Operators.CompareString(name, "Tb_t8hi", false) == 0)
				{
					this.Tb_t8hi.SelectAll();
				}
			}
			else if (Operators.CompareString(name, "Tb_t9", false) == 0)
			{
				this.Tb_t9.SelectAll();
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001DF14 File Offset: 0x0001C114
		private void Update_bd()
		{
			DataSet ds = new DataSet();
			string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idfolhas_trat_j1 from folhas_trat_j1 where idfolhas_trat_j1='", this.idfolhas_trat_j1), "'"));
			ds = acesso_bd.obter_dados(sql, "folhas_trat_j1");
			string id_folhas_trat_j = ds.Tables[0].Rows[0][0].ToString();
			bool flag = Operators.CompareString(this.ver, "0", false) == 0;
			if (flag)
			{
				sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_j1 set editado_por_atu='", this.atu_login), "', horas_t1='"), this.Tb_t1.Text), "', horas_t1_ok_ko=b'"), this.estado_ok_ko_t1), "',horas_t2='"), this.Tb_t2.Text), "', horas_t2_ok_ko=b'"), this.estado_ok_ko_t2), "',horas_t3='"), this.Tb_t3.Text), "', horas_t3_ok_ko=b'"), this.estado_ok_ko_t3), "', horas_t4='"), this.Tb_t4.Text), "', horas_t4_ok_ko=b'"), this.estado_ok_ko_t4), "', horas_t5='"), this.Tb_t5.Text), "', horas_t5_ok_ko=b'"), this.estado_ok_ko_t5), "', horas_t6='"), this.Tb_t6.Text), "', horas_t6_ok_ko=b'"), this.estado_ok_ko_t6), "', dia_sem='"), this.Lb_diasemana_t7.Text), "', horas_inic_t7='"), this.Tb_t7hi.Text), "', horas_fim_t7='"), this.Tb_t7hf.Text), "', horas_t7_ok_ko=b'"), this.estado_ok_ko_t7), "', horas_inic_t8='"), this.Tb_t8hi.Text), "', horas_fim_t8='"), this.Tb_t8hf.Text), "', horas_t8_ok_ko=b'"), this.estado_ok_ko_t8), "',horas_t9='"), this.Tb_t9.Text), "', horas_t9_ok_ko=b'"), this.estado_ok_ko_t9), "', horas_t10='"), this.Tb_t10.Text), "', horas_t10_ok_ko=b'"), this.estado_ok_ko_t10), "', data_hora_edi=LOCALTIME() where idfolhas_trat_j1='"), id_folhas_trat_j), "'"));
				acesso_bd.inserir_logs(sql, "folhas_trat_j1");
			}
			else
			{
				sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_j1 set atu='", this.atu_login), "', dia_semana='"), this.Lb_diasemana.Text), "', data_dia='"), this.Lb_datadodia.Text), "', dia_ano='"), this.Lb_dia_ano.Text), "', horas_t1='"), this.Tb_t1.Text), "', horas_t1_ok_ko=b'"), this.estado_ok_ko_t1), "',horas_t2='"), this.Tb_t2.Text), "', horas_t2_ok_ko=b'"), this.estado_ok_ko_t2), "',horas_t3='"), this.Tb_t3.Text), "', horas_t3_ok_ko=b'"), this.estado_ok_ko_t3), "', horas_t4='"), this.Tb_t4.Text), "', horas_t4_ok_ko=b'"), this.estado_ok_ko_t4), "', horas_t5='"), this.Tb_t5.Text), "', horas_t5_ok_ko=b'"), this.estado_ok_ko_t5), "', horas_t6='"), this.Tb_t6.Text), "', horas_t6_ok_ko=b'"), this.estado_ok_ko_t6), "', dia_sem='"), this.Lb_diasemana_t7.Text), "', horas_inic_t7='"), this.Tb_t7hi.Text), "', horas_fim_t7='"), this.Tb_t7hf.Text), "', horas_t7_ok_ko=b'"), this.estado_ok_ko_t7), "', horas_inic_t8='"), this.Tb_t8hi.Text), "', horas_fim_t8='"), this.Tb_t8hf.Text), "', horas_t8_ok_ko=b'"), this.estado_ok_ko_t8), "',horas_t9='"), this.Tb_t9.Text), "', horas_t9_ok_ko=b'"), this.estado_ok_ko_t9), "',horas_t10='"), this.Tb_t10.Text), "', horas_t10_ok_ko=b'"), this.estado_ok_ko_t10), "', data_hora_cri=LOCALTIME() where idfolhas_trat_j1='"), id_folhas_trat_j), "'"));
				acesso_bd.inserir_logs(sql, "folhas_trat_j1");
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Textbox_lostfocus(object sender, EventArgs e)
		{
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0001E4A8 File Offset: 0x0001C6A8
		private void Textbox_leave(object sender, EventArgs e)
		{
			this.Update_bd();
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0001E4B4 File Offset: 0x0001C6B4
		private void Textbox_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar) & Operators.CompareString(Conversions.ToString(e.KeyChar), ":", false) != 0;
			if (flag)
			{
				Interaction.MsgBox("Não são aceites letras, só aceita números!!!", MsgBoxStyle.Critical, "Erro");
				e.Handled = true;
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0001E51C File Offset: 0x0001C71C
		private void Pb1_Click(object sender, EventArgs e)
		{
			ToolTip tt = new ToolTip();
			tt.AutoPopDelay = Conversions.ToInteger("5000");
			tt.IsBalloon = true;
			tt.SetToolTip(this.Pb1, "Verifique se ficheiro já existe em: in/pdv/flux_tendu/satel\r\n(+/- 09h30m)");
			tt.SetToolTip(this.Pb2, "Verifique se ficheiro já existe em: in/pdv/frescos/satel\r\n(+/- 11h10m)");
			tt.SetToolTip(this.Pb3, "EUROPA/POR/BIN/RPT/FACTURES1,2,3 e FACTURES_SERVICE ");
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0001E580 File Offset: 0x0001C780
		private void Fechar()
		{
			this.Update_bd();
			MyProject.Forms.Folha_Trat.actualiza_dgview_j1(Conversions.ToString(this.sqlstr_j1));
			bool flag = Operators.ConditionalCompareObjectEqual(this.nova_ou_editada, true, false);
			if (flag)
			{
				MyProject.Forms.Folha_Trat.Bt_nova.Enabled = true;
				MyProject.Forms.Folha_Trat.Bt_editar.Enabled = true;
				MyProject.Forms.Folha_Trat.Bt_suprimir.Enabled = true;
				MyProject.Forms.Folha_Trat.rb_j1.Enabled = true;
				MyProject.Forms.Folha_Trat.rb_j2.Enabled = true;
				MyProject.Forms.Folha_Trat.rb_n.Enabled = true;
				MyProject.Forms.Folha_Trat.DataGridView1.Enabled = true;
				MyProject.Forms.Folha_Trat.rb_j1.Checked = true;
				MyProject.Forms.Folha_Trat.ControlBox = true;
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

		// Token: 0x06000307 RID: 775 RVA: 0x0001E6D0 File Offset: 0x0001C8D0
		public void Criar_rapport()
		{
			bool flag = !MyProject.Computer.FileSystem.FileExists(this.caminho_H + "EDITION\\ETIQ\\el0236a016999999");
			if (flag)
			{
				string[] createText = new string[]
				{
					"ALCANENA"
				};
				File.WriteAllLines(this.caminho_H + "EDITION\\ETIQ\\el0236a016999999", createText);
			}
			bool flag2 = !MyProject.Computer.FileSystem.FileExists(this.caminho_H + "EDI_314\\ETIQ\\el0236a091999999");
			if (flag2)
			{
				string[] createText2 = new string[]
				{
					"PACOS"
				};
				File.WriteAllLines(this.caminho_H + "EDI_314\\ETIQ\\el0236a091999999", createText2);
			}
			bool flag3 = !MyProject.Computer.FileSystem.FileExists(this.caminho_H + "EDI_311\\ETIQ\\el0236a018999999");
			if (flag3)
			{
				string[] createText3 = new string[]
				{
					"CANTANHEDE"
				};
				File.WriteAllLines(this.caminho_H + "EDI_311\\ETIQ\\el0236a018999999", createText3);
			}
			bool flag4 = !MyProject.Computer.FileSystem.FileExists(this.caminho_H + "EDI_316\\ETIQ\\el0236a043999999");
			if (flag4)
			{
				string[] createText4 = new string[]
				{
					"ALBUFEIRA"
				};
				File.WriteAllLines(this.caminho_H + "EDI_316\\ETIQ\\el0236a043999999", createText4);
			}
			string[] fich_alc = File.ReadAllLines(this.caminho_H + "EDITION\\ETIQ\\el0236a016999999");
			string[] fich_pac = File.ReadAllLines(this.caminho_H + "EDI_314\\ETIQ\\el0236a091999999");
			string[] fich_can = File.ReadAllLines(this.caminho_H + "EDI_311\\ETIQ\\el0236a018999999");
			string[] fich_alb = File.ReadAllLines(this.caminho_H + "EDI_316\\ETIQ\\el0236a043999999");
			StringBuilder sb = new StringBuilder();
			DataSet ds = new DataSet();
			string sql_select = Conversions.ToString(Operators.AddObject(Operators.AddObject("select dia_ano, dia_sem from folhas_trat_j1 where idfolhas_trat_j1='", this.idfolhas_trat_j1), "'"));
			ds = acesso_bd.obter_dados(sql_select, "folhas_trat_j1");
			string dia_ano = ds.Tables["folhas_trat_j1"].Rows[0]["dia_ano"].ToString();
			this.dia_sem = ds.Tables["folhas_trat_j1"].Rows[0]["dia_sem"].ToString();
			bool flag5 = Operators.CompareString(this.dia_sem, "Segunda", false) == 0;
			string dia_ano_ontem;
			if (flag5)
			{
				dia_ano_ontem = Strings.Format(Operators.SubtractObject(Conversion.Int(dia_ano), 2), "000");
			}
			else
			{
				dia_ano_ontem = Strings.Format(Operators.SubtractObject(Conversion.Int(dia_ano), 1), "000");
			}
			string sql_select2 = "select * from folhas_trat_n where dia_ano='" + dia_ano_ontem + "' and suprimido_por_atu='' and YEAR(data_hora_cri) = YEAR(CURDATE())";
			ds = acesso_bd.obter_dados(sql_select2, "folhas_trat_n");
			bool flag6 = ds.Tables[0].Rows.Count >= 2;
			if (flag6)
			{
				Interaction.MsgBox("Existem mais do que 1 folha de tratamento nocturno registada no dia do ano - " + dia_ano_ontem + " .\r\nImpossivel diferenciar dados na bd. Verifique folha tratamento nocturno manualmente sff!", MsgBoxStyle.Critical, "AVISO!!!");
			}
			else
			{
				bool flag7 = ds.Tables[0].Rows.Count == 0;
				if (flag7)
				{
					Interaction.MsgBox("Não existe folha de tratamento nocturno registada no dia do ano - " + dia_ano_ontem + " .\r\nVerifique sff se houve tratamento nocturno nesse dia!", MsgBoxStyle.Exclamation, "Atenção!!!");
				}
				else
				{
					bool flag8 = ds.Tables[0].Rows.Count == 1;
					if (flag8)
					{
						string pre_inic = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t6"].ToString();
						string pre_fim = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t16"].ToString();
						string replic_fim = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t17"].ToString();
						string info_fim = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t8"].ToString();
						string sql_select3 = "select * from folhas_trat_j2 where dia_ano='" + dia_ano_ontem + "' and suprimido_por_atu='' and YEAR(data_hora_cri) = YEAR(CURDATE())";
						ds = acesso_bd.obter_dados(sql_select3, "folhas_trat_j2");
						bool flag9 = ds.Tables[0].Rows.Count >= 2;
						if (flag9)
						{
							Interaction.MsgBox("Existem mais do que 1 folha de tratamento de tarde registada no dia do ano - " + dia_ano_ontem + " .\r\nImpossivel diferenciar dados na bd. Verifique folha tratamento nocturno manualmente sff!", MsgBoxStyle.Critical, "AVISO!!!");
						}
						else
						{
							bool flag10 = ds.Tables[0].Rows.Count == 0;
							if (flag10)
							{
								Interaction.MsgBox("Não existe folha de tratamento de tarde registada no dia do ano - " + dia_ano_ontem + " .\r\nVerifique sff se houve tratamento nocturno nesse dia!", MsgBoxStyle.Exclamation, "Atenção!!!");
							}
							else
							{
								bool flag11 = ds.Tables[0].Rows.Count == 1;
								if (flag11)
								{
									string gcom_inic = ds.Tables["folhas_trat_j2"].Rows[0]["horas_inic_t3"].ToString();
									string gcom_fim = ds.Tables["folhas_trat_j2"].Rows[0]["horas_fim_t3"].ToString();
									sb.AppendLine("".ToString());
									sb.AppendLine("DEBUT TRAITEMENTS GESTION COMMERCIALE:             ( " + gcom_inic + " )".ToString());
									sb.AppendLine("FIN TRAITEMENTS GESTION COMMERCIALE:               ( " + gcom_fim + " )".ToString());
									sb.AppendLine("DEBUT TRAITEMENTS GESTION LOGISTIQUE:              ( " + pre_inic + " )".ToString());
									sb.AppendLine("FIN TRAITEMENTS GESTION LOGISTIQUE:                ( " + pre_fim + " )".ToString());
									sb.AppendLine("DISPONIBILITE REPLICATION PRODUCTION - INFOCENTRE: ( " + replic_fim + " )".ToString());
									sb.AppendLine("DISPONIBILITE INFOCENTRE S310INFO:                 ( " + info_fim + " )".ToString());
									sb.AppendLine("".ToString());
									foreach (string line in fich_alc)
									{
										bool flag12 = line.StartsWith("ALCANENA");
										if (flag12)
										{
											sb.AppendLine("ALCANENA".ToString());
											sb.AppendLine("Não existem valores.".ToString());
											sb.AppendLine("EUROTFJ_REPART016  = 0 no último tratamento nocturno ".ToString());
											sb.AppendLine("".ToString());
										}
										else
										{
											bool flag13 = line.Contains("| Nb de colis            |");
											if (flag13)
											{
												sb.AppendLine("ALCANENA".ToString());
												sb.AppendLine("                          +-----------------+-----------------+---------------+".ToString());
												sb.AppendLine("                          | ARTICLES SUIVIS | ARTICLES MEA    | TOTAL         |".ToString());
												sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
												sb.AppendLine(line.ToString());
											}
											else
											{
												bool flag14 = line.Contains("| Nb de lignes de ventes |");
												if (flag14)
												{
													sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
													sb.AppendLine(line.ToString());
												}
												else
												{
													bool flag15 = line.Contains("| Nb de references");
													if (flag15)
													{
														sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
														sb.AppendLine(line.ToString());
														sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
														sb.AppendLine("".ToString());
													}
												}
											}
										}
									}
									foreach (string line2 in fich_pac)
									{
										bool flag16 = line2.StartsWith("PACOS");
										if (flag16)
										{
											sb.AppendLine("PACOS".ToString());
											sb.AppendLine("Não existem valores.".ToString());
											sb.AppendLine("EUROTFJ_REPART091  = 0 no último tratamento nocturno ".ToString());
											sb.AppendLine("".ToString());
										}
										else
										{
											bool flag17 = line2.Contains("| Nb de colis            |");
											if (flag17)
											{
												sb.AppendLine("PACOS".ToString());
												sb.AppendLine("                          +-----------------+-----------------+---------------+".ToString());
												sb.AppendLine("                          | ARTICLES SUIVIS | ARTICLES MEA    | TOTAL         |".ToString());
												sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
												sb.AppendLine(line2.ToString());
											}
											else
											{
												bool flag18 = line2.Contains("| Nb de lignes de ventes |");
												if (flag18)
												{
													sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
													sb.AppendLine(line2.ToString());
												}
												else
												{
													bool flag19 = line2.Contains("| Nb de references");
													if (flag19)
													{
														sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
														sb.AppendLine(line2.ToString());
														sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
														sb.AppendLine("".ToString());
													}
												}
											}
										}
									}
									foreach (string line3 in fich_can)
									{
										bool flag20 = line3.StartsWith("CANTANHEDE");
										if (flag20)
										{
											sb.AppendLine("CANTANHEDE".ToString());
											sb.AppendLine("Não existem valores.".ToString());
											sb.AppendLine("EUROTFJ_REPART018  = 0 no último tratamento nocturno ".ToString());
											sb.AppendLine("".ToString());
										}
										else
										{
											bool flag21 = line3.Contains("| Nb de colis            |");
											if (flag21)
											{
												sb.AppendLine("CANTANHEDE".ToString());
												sb.AppendLine("                          +-----------------+-----------------+---------------+".ToString());
												sb.AppendLine("                          | ARTICLES SUIVIS | ARTICLES MEA    | TOTAL         |".ToString());
												sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
												sb.AppendLine(line3.ToString());
											}
											else
											{
												bool flag22 = line3.Contains("| Nb de lignes de ventes |");
												if (flag22)
												{
													sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
													sb.AppendLine(line3.ToString());
												}
												else
												{
													bool flag23 = line3.Contains("| Nb de references");
													if (flag23)
													{
														sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
														sb.AppendLine(line3.ToString());
														sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
														sb.AppendLine("".ToString());
													}
												}
											}
										}
									}
									foreach (string line4 in fich_alb)
									{
										bool flag24 = line4.StartsWith("ALBUFEIRA");
										if (flag24)
										{
											sb.AppendLine("ALBUFEIRA".ToString());
											sb.AppendLine("Não existem valores.".ToString());
											sb.AppendLine("EUROTFJ_REPART032  = 0 no último tratamento nocturno ".ToString());
											sb.AppendLine("".ToString());
										}
										else
										{
											bool flag25 = line4.Contains("| Nb de colis            |");
											if (flag25)
											{
												sb.AppendLine("ALBUFEIRA".ToString());
												sb.AppendLine("                          +-----------------+-----------------+---------------+".ToString());
												sb.AppendLine("                          | ARTICLES SUIVIS | ARTICLES MEA    | TOTAL         |".ToString());
												sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
												sb.AppendLine(line4.ToString());
											}
											else
											{
												bool flag26 = line4.Contains("| Nb de lignes de ventes |");
												if (flag26)
												{
													sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
													sb.AppendLine(line4.ToString());
												}
												else
												{
													bool flag27 = line4.Contains("| Nb de references");
													if (flag27)
													{
														sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
														sb.AppendLine(line4.ToString());
														sb.AppendLine(" +------------------------+-----------------+-----------------+---------------+".ToString());
														sb.AppendLine("".ToString());
													}
												}
											}
										}
									}
									bool flag28 = !Directory.Exists(Conversions.ToString(Operators.ConcatenateObject(this.caminho_T, this.data_ano)));
									if (flag28)
									{
										Directory.CreateDirectory(Conversions.ToString(Operators.ConcatenateObject(this.caminho_T, this.data_ano)));
									}
									this.filename = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(this.caminho_T, this.data_ano), "\\RAPPORT_EXPLOITATION_"), dia_ano_ontem), ".txt"));
									File.WriteAllText(this.filename, sb.ToString());
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0001F3A4 File Offset: 0x0001D5A4
		private void Rapport_exploitation_Click(object sender, EventArgs e)
		{
			string caminhoficheiro = "\\\\s312base06\\groups_beecloud\\atusbase\\TFJ\\TFJ_RAPPORT\\";
			string dia_ano = this.Lb_dia_ano.Text;
			bool flag = Operators.CompareString(this.dia_sem, "Segunda", false) == 0;
			string dia_ano_ontem2;
			if (flag)
			{
				dia_ano_ontem2 = Strings.Format(Operators.SubtractObject(Conversion.Int(dia_ano), 2), "000");
			}
			else
			{
				dia_ano_ontem2 = Strings.Format(Operators.SubtractObject(Conversion.Int(dia_ano), 1), "000");
			}
			string ficheiro = ("RAPPORT_EXPLOITATION_" + dia_ano_ontem2) ?? "";
			bool flag2 = MyProject.Computer.FileSystem.FileExists(caminhoficheiro + ficheiro + ".txt");
			if (flag2)
			{
				try
				{
					bool flag3 = MessageBox.Show("Já existe 1 folha de Rapport_Explotation neste dia. Deseja substituir mesmo assim?", "Atenção!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
					if (flag3)
					{
						this.Criar_rapport();
					}
					else
					{
						Process.Start("notepad.exe", caminhoficheiro + ficheiro + ".txt");
					}
				}
				catch (Exception ex)
				{
				}
			}
			else
			{
				bool flag4 = Operators.CompareString(dia_ano, DateTime.Today.DayOfYear.ToString("D3"), false) == 0;
				if (flag4)
				{
					this.Criar_rapport();
					try
					{
						Process.Start("notepad.exe", this.filename);
					}
					catch (Exception ex2)
					{
					}
				}
				else
				{
					Interaction.MsgBox("Não existe ficheiro Rapport_Explotation registado no dia do ano - " + dia_ano_ontem2 + " .\r\nVerifique se existe o ficheiro sff.", MsgBoxStyle.Exclamation, "Atenção!!!");
				}
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Tb_select(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x04000121 RID: 289
		private int timercount;

		// Token: 0x04000122 RID: 290
		public object atu_login;

		// Token: 0x04000123 RID: 291
		public object idfolhas_trat_j1;

		// Token: 0x04000124 RID: 292
		public object nova_ou_editada;

		// Token: 0x04000125 RID: 293
		public object sqlstr_j1;

		// Token: 0x04000126 RID: 294
		public string ver;

		// Token: 0x04000127 RID: 295
		public string dia_sem;

		// Token: 0x04000128 RID: 296
		public string novonomeficheiro;

		// Token: 0x04000129 RID: 297
		public string filename;

		// Token: 0x0400012A RID: 298
		public bool bButton1Pushed;

		// Token: 0x0400012B RID: 299
		public bool bButton2Pushed;

		// Token: 0x0400012C RID: 300
		public bool bButton3Pushed;

		// Token: 0x0400012D RID: 301
		public string estado_ok_ko_t1;

		// Token: 0x0400012E RID: 302
		public string estado_ok_ko_t2;

		// Token: 0x0400012F RID: 303
		public string estado_ok_ko_t3;

		// Token: 0x04000130 RID: 304
		public string estado_ok_ko_t4;

		// Token: 0x04000131 RID: 305
		public string estado_ok_ko_t5;

		// Token: 0x04000132 RID: 306
		public string estado_ok_ko_t6;

		// Token: 0x04000133 RID: 307
		public string estado_ok_ko_t7;

		// Token: 0x04000134 RID: 308
		public string estado_ok_ko_t8;

		// Token: 0x04000135 RID: 309
		public string estado_ok_ko_t9;

		// Token: 0x04000136 RID: 310
		public string estado_ok_ko_t10;

		// Token: 0x04000137 RID: 311
		public string caminho_H;

		// Token: 0x04000138 RID: 312
		public string caminho_T;

		// Token: 0x04000139 RID: 313
		public object data_ano;
	}
}
