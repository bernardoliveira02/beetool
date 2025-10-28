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
	// Token: 0x02000013 RID: 19
	[DesignerGenerated]
	public partial class Folha_Trat_N : Form
	{
		// Token: 0x06000399 RID: 921 RVA: 0x0002529C File Offset: 0x0002349C
		public Folha_Trat_N()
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
			this.idfolhas_trat_n = MyProject.Forms.Folha_Trat.idfolhas_trat_n;
			this.nova_ou_editada = MyProject.Forms.Folha_Trat.nova_ou_editada;
			this.sqlstr_n = MyProject.Forms.Folha_Trat.sqlstr_n;
			this.data_do_dia = DateTime.Now.ToString("dd-MM-yyyy");
			this.InitializeComponent();
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0002EEFF File Offset: 0x0002D0FF
		// (set) Token: 0x0600039D RID: 925 RVA: 0x0002EF09 File Offset: 0x0002D109
		internal virtual Label Lb_atulogin { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0002EF12 File Offset: 0x0002D112
		// (set) Token: 0x0600039F RID: 927 RVA: 0x0002EF1C File Offset: 0x0002D11C
		internal virtual Label Lb_datadodia { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0002EF25 File Offset: 0x0002D125
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x0002EF2F File Offset: 0x0002D12F
		internal virtual Label Lb_dia_ano { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0002EF38 File Offset: 0x0002D138
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x0002EF42 File Offset: 0x0002D142
		internal virtual Label Lb_diasemana { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0002EF4B File Offset: 0x0002D14B
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x0002EF55 File Offset: 0x0002D155
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0002EF5E File Offset: 0x0002D15E
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0002EF68 File Offset: 0x0002D168
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0002EF71 File Offset: 0x0002D171
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x0002EF7B File Offset: 0x0002D17B
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0002EF84 File Offset: 0x0002D184
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0002EF8E File Offset: 0x0002D18E
		internal virtual GroupBox Gb_cab { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0002EF97 File Offset: 0x0002D197
		// (set) Token: 0x060003AD RID: 941 RVA: 0x0002EFA1 File Offset: 0x0002D1A1
		internal virtual TabPage TabPage5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0002EFAA File Offset: 0x0002D1AA
		// (set) Token: 0x060003AF RID: 943 RVA: 0x0002EFB4 File Offset: 0x0002D1B4
		internal virtual GroupBox GroupBox4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0002EFBD File Offset: 0x0002D1BD
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x0002EFC7 File Offset: 0x0002D1C7
		internal virtual Label Lb_t33e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0002EFD0 File Offset: 0x0002D1D0
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x0002EFDA File Offset: 0x0002D1DA
		internal virtual Label Lb_t33c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0002EFE3 File Offset: 0x0002D1E3
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0002EFED File Offset: 0x0002D1ED
		internal virtual Label Lb_t33d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0002EFF6 File Offset: 0x0002D1F6
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x0002F000 File Offset: 0x0002D200
		internal virtual Label Lb_t33b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0002F009 File Offset: 0x0002D209
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0002F013 File Offset: 0x0002D213
		internal virtual Label Lb_tratamento9e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0002F01C File Offset: 0x0002D21C
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0002F026 File Offset: 0x0002D226
		internal virtual Label Lb_tratamento9d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0002F02F File Offset: 0x0002D22F
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0002F039 File Offset: 0x0002D239
		internal virtual Label Lb_tratamento9c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0002F042 File Offset: 0x0002D242
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0002F04C File Offset: 0x0002D24C
		internal virtual Label Lb_tratamento9b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0002F055 File Offset: 0x0002D255
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0002F05F File Offset: 0x0002D25F
		internal virtual Label Label116 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0002F068 File Offset: 0x0002D268
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0002F072 File Offset: 0x0002D272
		internal virtual Label Lb_tratamento9a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0002F07B File Offset: 0x0002D27B
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x0002F085 File Offset: 0x0002D285
		internal virtual Label Lb_t33a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0002F08E File Offset: 0x0002D28E
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0002F098 File Offset: 0x0002D298
		internal virtual Button Bt_t33_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t33_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas4);
				Button bt_t33_ko = this._Bt_t33_ko;
				if (bt_t33_ko != null)
				{
					bt_t33_ko.MouseDown -= value2;
				}
				this._Bt_t33_ko = value;
				bt_t33_ko = this._Bt_t33_ko;
				if (bt_t33_ko != null)
				{
					bt_t33_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0002F0DB File Offset: 0x0002D2DB
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0002F0E8 File Offset: 0x0002D2E8
		internal virtual Button Bt_t33_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t33_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas4);
				Button bt_t33_ok = this._Bt_t33_ok;
				if (bt_t33_ok != null)
				{
					bt_t33_ok.MouseDown -= value2;
				}
				this._Bt_t33_ok = value;
				bt_t33_ok = this._Bt_t33_ok;
				if (bt_t33_ok != null)
				{
					bt_t33_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0002F12B File Offset: 0x0002D32B
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0002F135 File Offset: 0x0002D335
		internal virtual Label Lb_tratamento9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0002F13E File Offset: 0x0002D33E
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0002F148 File Offset: 0x0002D348
		internal virtual GroupBox GroupBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0002F151 File Offset: 0x0002D351
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0002F15B File Offset: 0x0002D35B
		internal virtual Label Lb_t34e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0002F164 File Offset: 0x0002D364
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0002F16E File Offset: 0x0002D36E
		internal virtual Label Lb_t34a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0002F177 File Offset: 0x0002D377
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x0002F181 File Offset: 0x0002D381
		internal virtual Label Lb_t35e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0002F18A File Offset: 0x0002D38A
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0002F194 File Offset: 0x0002D394
		internal virtual Label Lb_t34c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0002F19D File Offset: 0x0002D39D
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x0002F1A7 File Offset: 0x0002D3A7
		internal virtual Label Lb_t35c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0002F1B0 File Offset: 0x0002D3B0
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0002F1BA File Offset: 0x0002D3BA
		internal virtual Label Lb_t35d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0002F1C3 File Offset: 0x0002D3C3
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0002F1CD File Offset: 0x0002D3CD
		internal virtual Label Lb_t34d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0002F1D6 File Offset: 0x0002D3D6
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0002F1E0 File Offset: 0x0002D3E0
		internal virtual Label Lb_t35b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0002F1E9 File Offset: 0x0002D3E9
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0002F1F3 File Offset: 0x0002D3F3
		internal virtual Label Lb_tratamento10e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0002F1FC File Offset: 0x0002D3FC
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0002F206 File Offset: 0x0002D406
		internal virtual Label Lb_tratamento10d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0002F20F File Offset: 0x0002D40F
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0002F219 File Offset: 0x0002D419
		internal virtual Label Lb_tratamento10c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0002F222 File Offset: 0x0002D422
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0002F22C File Offset: 0x0002D42C
		internal virtual Label Lb_tratamento10b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0002F235 File Offset: 0x0002D435
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0002F23F File Offset: 0x0002D43F
		internal virtual Label Label174 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0002F248 File Offset: 0x0002D448
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0002F252 File Offset: 0x0002D452
		internal virtual Label Lb_tratamento10a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0002F25B File Offset: 0x0002D45B
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0002F265 File Offset: 0x0002D465
		internal virtual Label Lb_t35a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0002F26E File Offset: 0x0002D46E
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0002F278 File Offset: 0x0002D478
		internal virtual Button Bt_t35_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t35_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas4);
				Button bt_t35_ko = this._Bt_t35_ko;
				if (bt_t35_ko != null)
				{
					bt_t35_ko.MouseDown -= value2;
				}
				this._Bt_t35_ko = value;
				bt_t35_ko = this._Bt_t35_ko;
				if (bt_t35_ko != null)
				{
					bt_t35_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0002F2BB File Offset: 0x0002D4BB
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x0002F2C8 File Offset: 0x0002D4C8
		internal virtual Button Bt_t35_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t35_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas4);
				Button bt_t35_ok = this._Bt_t35_ok;
				if (bt_t35_ok != null)
				{
					bt_t35_ok.MouseDown -= value2;
				}
				this._Bt_t35_ok = value;
				bt_t35_ok = this._Bt_t35_ok;
				if (bt_t35_ok != null)
				{
					bt_t35_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0002F30B File Offset: 0x0002D50B
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0002F315 File Offset: 0x0002D515
		internal virtual Label Lb_t34b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0002F31E File Offset: 0x0002D51E
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0002F328 File Offset: 0x0002D528
		internal virtual Button Bt_t34_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t34_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas4);
				Button bt_t34_ko = this._Bt_t34_ko;
				if (bt_t34_ko != null)
				{
					bt_t34_ko.MouseDown -= value2;
				}
				this._Bt_t34_ko = value;
				bt_t34_ko = this._Bt_t34_ko;
				if (bt_t34_ko != null)
				{
					bt_t34_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0002F36B File Offset: 0x0002D56B
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0002F378 File Offset: 0x0002D578
		internal virtual Button Bt_t34_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t34_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas4);
				Button bt_t34_ok = this._Bt_t34_ok;
				if (bt_t34_ok != null)
				{
					bt_t34_ok.MouseDown -= value2;
				}
				this._Bt_t34_ok = value;
				bt_t34_ok = this._Bt_t34_ok;
				if (bt_t34_ok != null)
				{
					bt_t34_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0002F3BB File Offset: 0x0002D5BB
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0002F3C5 File Offset: 0x0002D5C5
		internal virtual Label Lb_tratamento10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0002F3CE File Offset: 0x0002D5CE
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0002F3D8 File Offset: 0x0002D5D8
		internal virtual TabPage TabPage4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0002F3E1 File Offset: 0x0002D5E1
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x0002F3EB File Offset: 0x0002D5EB
		internal virtual GroupBox GroupBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0002F3F4 File Offset: 0x0002D5F4
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0002F400 File Offset: 0x0002D600
		internal virtual Button Bt_t28_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t28_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t28_ko = this._Bt_t28_ko;
				if (bt_t28_ko != null)
				{
					bt_t28_ko.MouseDown -= value2;
				}
				this._Bt_t28_ko = value;
				bt_t28_ko = this._Bt_t28_ko;
				if (bt_t28_ko != null)
				{
					bt_t28_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0002F443 File Offset: 0x0002D643
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x0002F450 File Offset: 0x0002D650
		internal virtual Button Bt_t27_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t27_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t27_ok = this._Bt_t27_ok;
				if (bt_t27_ok != null)
				{
					bt_t27_ok.MouseDown -= value2;
				}
				this._Bt_t27_ok = value;
				bt_t27_ok = this._Bt_t27_ok;
				if (bt_t27_ok != null)
				{
					bt_t27_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0002F493 File Offset: 0x0002D693
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x0002F4A0 File Offset: 0x0002D6A0
		internal virtual Button Bt_t28_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t28_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t28_ok = this._Bt_t28_ok;
				if (bt_t28_ok != null)
				{
					bt_t28_ok.MouseDown -= value2;
				}
				this._Bt_t28_ok = value;
				bt_t28_ok = this._Bt_t28_ok;
				if (bt_t28_ok != null)
				{
					bt_t28_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0002F4E3 File Offset: 0x0002D6E3
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x0002F4F0 File Offset: 0x0002D6F0
		internal virtual Button Bt_t29_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t29_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t29_ok = this._Bt_t29_ok;
				if (bt_t29_ok != null)
				{
					bt_t29_ok.MouseDown -= value2;
				}
				this._Bt_t29_ok = value;
				bt_t29_ok = this._Bt_t29_ok;
				if (bt_t29_ok != null)
				{
					bt_t29_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0002F533 File Offset: 0x0002D733
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x0002F540 File Offset: 0x0002D740
		internal virtual Button Bt_t27_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t27_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t27_ko = this._Bt_t27_ko;
				if (bt_t27_ko != null)
				{
					bt_t27_ko.MouseDown -= value2;
				}
				this._Bt_t27_ko = value;
				bt_t27_ko = this._Bt_t27_ko;
				if (bt_t27_ko != null)
				{
					bt_t27_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0002F583 File Offset: 0x0002D783
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x0002F590 File Offset: 0x0002D790
		internal virtual Button Bt_t29_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t29_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t29_ko = this._Bt_t29_ko;
				if (bt_t29_ko != null)
				{
					bt_t29_ko.MouseDown -= value2;
				}
				this._Bt_t29_ko = value;
				bt_t29_ko = this._Bt_t29_ko;
				if (bt_t29_ko != null)
				{
					bt_t29_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0002F5D3 File Offset: 0x0002D7D3
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x0002F5DD File Offset: 0x0002D7DD
		internal virtual Label Lb_t27e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0002F5E6 File Offset: 0x0002D7E6
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x0002F5F0 File Offset: 0x0002D7F0
		internal virtual Label Lb_t29e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0002F5F9 File Offset: 0x0002D7F9
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0002F603 File Offset: 0x0002D803
		internal virtual Label Lb_t28e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0002F60C File Offset: 0x0002D80C
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x0002F616 File Offset: 0x0002D816
		internal virtual Label Lb_t26e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0002F61F File Offset: 0x0002D81F
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x0002F629 File Offset: 0x0002D829
		internal virtual Label Lb_t25e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0002F632 File Offset: 0x0002D832
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x0002F63C File Offset: 0x0002D83C
		internal virtual Label Lb_t28c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0002F645 File Offset: 0x0002D845
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x0002F64F File Offset: 0x0002D84F
		internal virtual Label Lb_t27c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0002F658 File Offset: 0x0002D858
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0002F662 File Offset: 0x0002D862
		internal virtual Label Lb_t29c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0002F66B File Offset: 0x0002D86B
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x0002F675 File Offset: 0x0002D875
		internal virtual Label Lb_t26c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0002F67E File Offset: 0x0002D87E
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0002F688 File Offset: 0x0002D888
		internal virtual Label Lb_t25c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0002F691 File Offset: 0x0002D891
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0002F69B File Offset: 0x0002D89B
		internal virtual Label Lb_t29d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0002F6A4 File Offset: 0x0002D8A4
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0002F6AE File Offset: 0x0002D8AE
		internal virtual Label Lb_t28d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0002F6B7 File Offset: 0x0002D8B7
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x0002F6C1 File Offset: 0x0002D8C1
		internal virtual Label Lb_t27d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0002F6CA File Offset: 0x0002D8CA
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x0002F6D4 File Offset: 0x0002D8D4
		internal virtual Label Lb_t26d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0002F6DD File Offset: 0x0002D8DD
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x0002F6E7 File Offset: 0x0002D8E7
		internal virtual Label Lb_t25d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0002F6F0 File Offset: 0x0002D8F0
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x0002F6FA File Offset: 0x0002D8FA
		internal virtual Label Lb_t29b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0002F703 File Offset: 0x0002D903
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0002F70D File Offset: 0x0002D90D
		internal virtual Label Lb_t28b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0002F716 File Offset: 0x0002D916
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x0002F720 File Offset: 0x0002D920
		internal virtual Label Lb_t27b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0002F729 File Offset: 0x0002D929
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0002F733 File Offset: 0x0002D933
		internal virtual Label Lb_t26b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0002F73C File Offset: 0x0002D93C
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x0002F746 File Offset: 0x0002D946
		internal virtual Label Lb_t25b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0002F74F File Offset: 0x0002D94F
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x0002F759 File Offset: 0x0002D959
		internal virtual Label Lb_tratamento7e { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x0002F762 File Offset: 0x0002D962
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x0002F76C File Offset: 0x0002D96C
		internal virtual Label Lb_tratamento7d { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x0002F775 File Offset: 0x0002D975
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x0002F77F File Offset: 0x0002D97F
		internal virtual Label Lb_tratamento7c { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x0002F788 File Offset: 0x0002D988
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x0002F792 File Offset: 0x0002D992
		internal virtual Label Lb_tratamento7b { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0002F79B File Offset: 0x0002D99B
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x0002F7A5 File Offset: 0x0002D9A5
		internal virtual Label Lb_OkKo7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0002F7AE File Offset: 0x0002D9AE
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x0002F7B8 File Offset: 0x0002D9B8
		internal virtual Label Lb_tratamento7a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0002F7C1 File Offset: 0x0002D9C1
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0002F7CB File Offset: 0x0002D9CB
		internal virtual Label Lb_t29a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0002F7D4 File Offset: 0x0002D9D4
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x0002F7DE File Offset: 0x0002D9DE
		internal virtual Label Lb_t28a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0002F7E7 File Offset: 0x0002D9E7
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0002F7F1 File Offset: 0x0002D9F1
		internal virtual Label Lb_t27a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0002F7FA File Offset: 0x0002D9FA
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x0002F804 File Offset: 0x0002DA04
		internal virtual Label Lb_t26a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0002F80D File Offset: 0x0002DA0D
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0002F817 File Offset: 0x0002DA17
		internal virtual Label Lb_t25a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0002F820 File Offset: 0x0002DA20
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0002F82C File Offset: 0x0002DA2C
		internal virtual Button Bt_t25_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t25_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t25_ko = this._Bt_t25_ko;
				if (bt_t25_ko != null)
				{
					bt_t25_ko.MouseDown -= value2;
				}
				this._Bt_t25_ko = value;
				bt_t25_ko = this._Bt_t25_ko;
				if (bt_t25_ko != null)
				{
					bt_t25_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0002F86F File Offset: 0x0002DA6F
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x0002F87C File Offset: 0x0002DA7C
		internal virtual Button Bt_t25_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t25_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t25_ok = this._Bt_t25_ok;
				if (bt_t25_ok != null)
				{
					bt_t25_ok.MouseDown -= value2;
				}
				this._Bt_t25_ok = value;
				bt_t25_ok = this._Bt_t25_ok;
				if (bt_t25_ok != null)
				{
					bt_t25_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0002F8BF File Offset: 0x0002DABF
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x0002F8CC File Offset: 0x0002DACC
		internal virtual Button Bt_t26_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t26_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t26_ko = this._Bt_t26_ko;
				if (bt_t26_ko != null)
				{
					bt_t26_ko.MouseDown -= value2;
				}
				this._Bt_t26_ko = value;
				bt_t26_ko = this._Bt_t26_ko;
				if (bt_t26_ko != null)
				{
					bt_t26_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0002F90F File Offset: 0x0002DB0F
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x0002F91C File Offset: 0x0002DB1C
		internal virtual Button Bt_t26_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t26_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas3);
				Button bt_t26_ok = this._Bt_t26_ok;
				if (bt_t26_ok != null)
				{
					bt_t26_ok.MouseDown -= value2;
				}
				this._Bt_t26_ok = value;
				bt_t26_ok = this._Bt_t26_ok;
				if (bt_t26_ok != null)
				{
					bt_t26_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0002F95F File Offset: 0x0002DB5F
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0002F969 File Offset: 0x0002DB69
		internal virtual Label Lb_tratamento7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0002F972 File Offset: 0x0002DB72
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0002F97C File Offset: 0x0002DB7C
		internal virtual TabPage TabPage3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0002F985 File Offset: 0x0002DB85
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0002F98F File Offset: 0x0002DB8F
		internal virtual GroupBox Gb_trat_sil { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0002F998 File Offset: 0x0002DB98
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x0002F9A4 File Offset: 0x0002DBA4
		internal virtual PictureBox Pb11
		{
			[CompilerGenerated]
			get
			{
				return this._Pb11;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pb_mousehover);
				PictureBox pb = this._Pb11;
				if (pb != null)
				{
					pb.MouseHover -= value2;
				}
				this._Pb11 = value;
				pb = this._Pb11;
				if (pb != null)
				{
					pb.MouseHover += value2;
				}
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0002F9E7 File Offset: 0x0002DBE7
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0002F9F4 File Offset: 0x0002DBF4
		internal virtual PictureBox Pb10
		{
			[CompilerGenerated]
			get
			{
				return this._Pb10;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pb_mousehover);
				PictureBox pb = this._Pb10;
				if (pb != null)
				{
					pb.MouseHover -= value2;
				}
				this._Pb10 = value;
				pb = this._Pb10;
				if (pb != null)
				{
					pb.MouseHover += value2;
				}
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0002FA37 File Offset: 0x0002DC37
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0002FA41 File Offset: 0x0002DC41
		internal virtual Label Lb_t19a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0002FA4A File Offset: 0x0002DC4A
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x0002FA54 File Offset: 0x0002DC54
		internal virtual Label Lb_t18a { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0002FA5D File Offset: 0x0002DC5D
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x0002FA67 File Offset: 0x0002DC67
		internal virtual Label Lb_t18 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0002FA70 File Offset: 0x0002DC70
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0002FA7A File Offset: 0x0002DC7A
		internal virtual Label Lb_t19 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0002FA83 File Offset: 0x0002DC83
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x0002FA8D File Offset: 0x0002DC8D
		internal virtual Label Lb_hf5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0002FA96 File Offset: 0x0002DC96
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0002FAA0 File Offset: 0x0002DCA0
		internal virtual TextBox Tb_t18hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t18hf;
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
				TextBox tb_t18hf = this._Tb_t18hf;
				if (tb_t18hf != null)
				{
					tb_t18hf.MouseClick -= value2;
					tb_t18hf.LostFocus -= value3;
					tb_t18hf.Leave -= value4;
					tb_t18hf.KeyPress -= value5;
					tb_t18hf.MouseClick -= value6;
				}
				this._Tb_t18hf = value;
				tb_t18hf = this._Tb_t18hf;
				if (tb_t18hf != null)
				{
					tb_t18hf.MouseClick += value2;
					tb_t18hf.LostFocus += value3;
					tb_t18hf.Leave += value4;
					tb_t18hf.KeyPress += value5;
					tb_t18hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0002FB60 File Offset: 0x0002DD60
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x0002FB6C File Offset: 0x0002DD6C
		internal virtual TextBox Tb_t18hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t18hi;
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
				TextBox tb_t18hi = this._Tb_t18hi;
				if (tb_t18hi != null)
				{
					tb_t18hi.MouseClick -= value2;
					tb_t18hi.LostFocus -= value3;
					tb_t18hi.Leave -= value4;
					tb_t18hi.KeyPress -= value5;
					tb_t18hi.MouseClick -= value6;
				}
				this._Tb_t18hi = value;
				tb_t18hi = this._Tb_t18hi;
				if (tb_t18hi != null)
				{
					tb_t18hi.MouseClick += value2;
					tb_t18hi.LostFocus += value3;
					tb_t18hi.Leave += value4;
					tb_t18hi.KeyPress += value5;
					tb_t18hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0002FC2C File Offset: 0x0002DE2C
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x0002FC38 File Offset: 0x0002DE38
		internal virtual TextBox Tb_t19hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t19hf;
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
				TextBox tb_t19hf = this._Tb_t19hf;
				if (tb_t19hf != null)
				{
					tb_t19hf.MouseClick -= value2;
					tb_t19hf.LostFocus -= value3;
					tb_t19hf.Leave -= value4;
					tb_t19hf.KeyPress -= value5;
					tb_t19hf.MouseClick -= value6;
				}
				this._Tb_t19hf = value;
				tb_t19hf = this._Tb_t19hf;
				if (tb_t19hf != null)
				{
					tb_t19hf.MouseClick += value2;
					tb_t19hf.LostFocus += value3;
					tb_t19hf.Leave += value4;
					tb_t19hf.KeyPress += value5;
					tb_t19hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0002FCF8 File Offset: 0x0002DEF8
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0002FD04 File Offset: 0x0002DF04
		internal virtual TextBox Tb_t19hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t19hi;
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
				TextBox tb_t19hi = this._Tb_t19hi;
				if (tb_t19hi != null)
				{
					tb_t19hi.MouseClick -= value2;
					tb_t19hi.LostFocus -= value3;
					tb_t19hi.Leave -= value4;
					tb_t19hi.KeyPress -= value5;
					tb_t19hi.MouseClick -= value6;
				}
				this._Tb_t19hi = value;
				tb_t19hi = this._Tb_t19hi;
				if (tb_t19hi != null)
				{
					tb_t19hi.MouseClick += value2;
					tb_t19hi.LostFocus += value3;
					tb_t19hi.Leave += value4;
					tb_t19hi.KeyPress += value5;
					tb_t19hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0002FDC4 File Offset: 0x0002DFC4
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x0002FDD0 File Offset: 0x0002DFD0
		internal virtual Button Bt_t19_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t19_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t19_ko = this._Bt_t19_ko;
				if (bt_t19_ko != null)
				{
					bt_t19_ko.MouseDown -= value2;
				}
				this._Bt_t19_ko = value;
				bt_t19_ko = this._Bt_t19_ko;
				if (bt_t19_ko != null)
				{
					bt_t19_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x0002FE13 File Offset: 0x0002E013
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x0002FE20 File Offset: 0x0002E020
		internal virtual Button Bt_t19_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t19_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t19_ok = this._Bt_t19_ok;
				if (bt_t19_ok != null)
				{
					bt_t19_ok.MouseDown -= value2;
				}
				this._Bt_t19_ok = value;
				bt_t19_ok = this._Bt_t19_ok;
				if (bt_t19_ok != null)
				{
					bt_t19_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0002FE63 File Offset: 0x0002E063
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x0002FE70 File Offset: 0x0002E070
		internal virtual Button Bt_t18_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t18_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t18_ko = this._Bt_t18_ko;
				if (bt_t18_ko != null)
				{
					bt_t18_ko.MouseDown -= value2;
				}
				this._Bt_t18_ko = value;
				bt_t18_ko = this._Bt_t18_ko;
				if (bt_t18_ko != null)
				{
					bt_t18_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0002FEB3 File Offset: 0x0002E0B3
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x0002FEC0 File Offset: 0x0002E0C0
		internal virtual Button Bt_t18_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t18_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t18_ok = this._Bt_t18_ok;
				if (bt_t18_ok != null)
				{
					bt_t18_ok.MouseDown -= value2;
				}
				this._Bt_t18_ok = value;
				bt_t18_ok = this._Bt_t18_ok;
				if (bt_t18_ok != null)
				{
					bt_t18_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0002FF03 File Offset: 0x0002E103
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0002FF0D File Offset: 0x0002E10D
		internal virtual Label Lb_hi5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0002FF16 File Offset: 0x0002E116
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0002FF20 File Offset: 0x0002E120
		internal virtual Label Lb_OkKo5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0002FF29 File Offset: 0x0002E129
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x0002FF33 File Offset: 0x0002E133
		internal virtual Label Lb_tratamento5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0002FF3C File Offset: 0x0002E13C
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x0002FF46 File Offset: 0x0002E146
		internal virtual GroupBox Gb_outros_trat { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0002FF4F File Offset: 0x0002E14F
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0002FF5C File Offset: 0x0002E15C
		internal virtual Button Bt_t23_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t23_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t23_ko = this._Bt_t23_ko;
				if (bt_t23_ko != null)
				{
					bt_t23_ko.MouseDown -= value2;
				}
				this._Bt_t23_ko = value;
				bt_t23_ko = this._Bt_t23_ko;
				if (bt_t23_ko != null)
				{
					bt_t23_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0002FF9F File Offset: 0x0002E19F
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0002FFAC File Offset: 0x0002E1AC
		internal virtual Button Bt_t23_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t23_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t23_ok = this._Bt_t23_ok;
				if (bt_t23_ok != null)
				{
					bt_t23_ok.MouseDown -= value2;
				}
				this._Bt_t23_ok = value;
				bt_t23_ok = this._Bt_t23_ok;
				if (bt_t23_ok != null)
				{
					bt_t23_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0002FFEF File Offset: 0x0002E1EF
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x0002FFFC File Offset: 0x0002E1FC
		internal virtual Button Bt_t22_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t22_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t22_ko = this._Bt_t22_ko;
				if (bt_t22_ko != null)
				{
					bt_t22_ko.MouseDown -= value2;
				}
				this._Bt_t22_ko = value;
				bt_t22_ko = this._Bt_t22_ko;
				if (bt_t22_ko != null)
				{
					bt_t22_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0003003F File Offset: 0x0002E23F
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x0003004C File Offset: 0x0002E24C
		internal virtual Button Bt_t22_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t22_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t22_ok = this._Bt_t22_ok;
				if (bt_t22_ok != null)
				{
					bt_t22_ok.MouseDown -= value2;
				}
				this._Bt_t22_ok = value;
				bt_t22_ok = this._Bt_t22_ok;
				if (bt_t22_ok != null)
				{
					bt_t22_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0003008F File Offset: 0x0002E28F
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x00030099 File Offset: 0x0002E299
		internal virtual Label Lb_t23 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x000300A2 File Offset: 0x0002E2A2
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x000300AC File Offset: 0x0002E2AC
		internal virtual Label Lb_t22 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x000300B5 File Offset: 0x0002E2B5
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x000300BF File Offset: 0x0002E2BF
		internal virtual Label Lb_t21 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x000300C8 File Offset: 0x0002E2C8
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x000300D2 File Offset: 0x0002E2D2
		internal virtual Label Lb_hf6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x000300DB File Offset: 0x0002E2DB
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x000300E8 File Offset: 0x0002E2E8
		internal virtual TextBox Tb_t23hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t23hf;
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
				TextBox tb_t23hf = this._Tb_t23hf;
				if (tb_t23hf != null)
				{
					tb_t23hf.MouseClick -= value2;
					tb_t23hf.LostFocus -= value3;
					tb_t23hf.Leave -= value4;
					tb_t23hf.KeyPress -= value5;
					tb_t23hf.MouseClick -= value6;
				}
				this._Tb_t23hf = value;
				tb_t23hf = this._Tb_t23hf;
				if (tb_t23hf != null)
				{
					tb_t23hf.MouseClick += value2;
					tb_t23hf.LostFocus += value3;
					tb_t23hf.Leave += value4;
					tb_t23hf.KeyPress += value5;
					tb_t23hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x000301A8 File Offset: 0x0002E3A8
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x000301B4 File Offset: 0x0002E3B4
		internal virtual TextBox Tb_t23hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t23hi;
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
				TextBox tb_t23hi = this._Tb_t23hi;
				if (tb_t23hi != null)
				{
					tb_t23hi.MouseClick -= value2;
					tb_t23hi.LostFocus -= value3;
					tb_t23hi.Leave -= value4;
					tb_t23hi.KeyPress -= value5;
					tb_t23hi.MouseClick -= value6;
				}
				this._Tb_t23hi = value;
				tb_t23hi = this._Tb_t23hi;
				if (tb_t23hi != null)
				{
					tb_t23hi.MouseClick += value2;
					tb_t23hi.LostFocus += value3;
					tb_t23hi.Leave += value4;
					tb_t23hi.KeyPress += value5;
					tb_t23hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00030274 File Offset: 0x0002E474
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00030280 File Offset: 0x0002E480
		internal virtual Button Bt_t21_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t21_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t21_ko = this._Bt_t21_ko;
				if (bt_t21_ko != null)
				{
					bt_t21_ko.MouseDown -= value2;
				}
				this._Bt_t21_ko = value;
				bt_t21_ko = this._Bt_t21_ko;
				if (bt_t21_ko != null)
				{
					bt_t21_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x000302C3 File Offset: 0x0002E4C3
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x000302D0 File Offset: 0x0002E4D0
		internal virtual Button Bt_t21_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t21_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas2);
				Button bt_t21_ok = this._Bt_t21_ok;
				if (bt_t21_ok != null)
				{
					bt_t21_ok.MouseDown -= value2;
				}
				this._Bt_t21_ok = value;
				bt_t21_ok = this._Bt_t21_ok;
				if (bt_t21_ok != null)
				{
					bt_t21_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00030313 File Offset: 0x0002E513
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x0003031D File Offset: 0x0002E51D
		internal virtual Label Lb_hi6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00030326 File Offset: 0x0002E526
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00030330 File Offset: 0x0002E530
		internal virtual Label Lb_OkKo6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00030339 File Offset: 0x0002E539
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x00030343 File Offset: 0x0002E543
		internal virtual Label Lb_tratamento6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0003034C File Offset: 0x0002E54C
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00030356 File Offset: 0x0002E556
		internal virtual TabPage TabPage2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0003035F File Offset: 0x0002E55F
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00030369 File Offset: 0x0002E569
		internal virtual GroupBox Gb_trat_logistica { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00030372 File Offset: 0x0002E572
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0003037C File Offset: 0x0002E57C
		internal virtual CheckBox Ckb_Tamp
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_Tamp;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CheckBox1_CheckedChanged);
				CheckBox ckb_Tamp = this._Ckb_Tamp;
				if (ckb_Tamp != null)
				{
					ckb_Tamp.CheckedChanged -= value2;
				}
				this._Ckb_Tamp = value;
				ckb_Tamp = this._Ckb_Tamp;
				if (ckb_Tamp != null)
				{
					ckb_Tamp.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x000303BF File Offset: 0x0002E5BF
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x000303C9 File Offset: 0x0002E5C9
		internal virtual Panel Panel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x000303D2 File Offset: 0x0002E5D2
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x000303DC File Offset: 0x0002E5DC
		internal virtual CheckBox CheckBox8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x000303E5 File Offset: 0x0002E5E5
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x000303EF File Offset: 0x0002E5EF
		internal virtual CheckBox CheckBox9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x000303F8 File Offset: 0x0002E5F8
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00030402 File Offset: 0x0002E602
		internal virtual CheckBox CheckBox10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0003040B File Offset: 0x0002E60B
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00030415 File Offset: 0x0002E615
		internal virtual CheckBox CheckBox11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0003041E File Offset: 0x0002E61E
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x00030428 File Offset: 0x0002E628
		internal virtual CheckBox CheckBox12 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00030431 File Offset: 0x0002E631
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x0003043B File Offset: 0x0002E63B
		internal virtual CheckBox CheckBox13 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00030444 File Offset: 0x0002E644
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x0003044E File Offset: 0x0002E64E
		internal virtual CheckBox CheckBox14 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00030457 File Offset: 0x0002E657
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x00030461 File Offset: 0x0002E661
		internal virtual CheckBox CheckBox15 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0003046A File Offset: 0x0002E66A
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00030474 File Offset: 0x0002E674
		internal virtual CheckBox CheckBox7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0003047D File Offset: 0x0002E67D
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00030487 File Offset: 0x0002E687
		internal virtual CheckBox CheckBox6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00030490 File Offset: 0x0002E690
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x0003049A File Offset: 0x0002E69A
		internal virtual CheckBox CheckBox5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x000304A3 File Offset: 0x0002E6A3
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x000304AD File Offset: 0x0002E6AD
		internal virtual CheckBox CheckBox4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x000304B6 File Offset: 0x0002E6B6
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x000304C0 File Offset: 0x0002E6C0
		internal virtual CheckBox CheckBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x000304C9 File Offset: 0x0002E6C9
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x000304D3 File Offset: 0x0002E6D3
		internal virtual CheckBox CheckBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x000304DC File Offset: 0x0002E6DC
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x000304E6 File Offset: 0x0002E6E6
		internal virtual CheckBox CheckBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x000304EF File Offset: 0x0002E6EF
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x000304F9 File Offset: 0x0002E6F9
		internal virtual CheckBox Ckb1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00030502 File Offset: 0x0002E702
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x0003050C File Offset: 0x0002E70C
		internal virtual Label Lb_ckb4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x00030515 File Offset: 0x0002E715
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x0003051F File Offset: 0x0002E71F
		internal virtual Label Lb_ckb3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00030528 File Offset: 0x0002E728
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x00030532 File Offset: 0x0002E732
		internal virtual Label Lb_ckb2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0003053B File Offset: 0x0002E73B
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00030545 File Offset: 0x0002E745
		internal virtual Label Lb_ckb1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0003054E File Offset: 0x0002E74E
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00030558 File Offset: 0x0002E758
		internal virtual PictureBox Pb8
		{
			[CompilerGenerated]
			get
			{
				return this._Pb8;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pb_mousehover);
				PictureBox pb = this._Pb8;
				if (pb != null)
				{
					pb.MouseHover -= value2;
				}
				this._Pb8 = value;
				pb = this._Pb8;
				if (pb != null)
				{
					pb.MouseHover += value2;
				}
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0003059B File Offset: 0x0002E79B
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x000305A8 File Offset: 0x0002E7A8
		internal virtual PictureBox Pb7
		{
			[CompilerGenerated]
			get
			{
				return this._Pb7;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Pb_mousehover);
				PictureBox pb = this._Pb7;
				if (pb != null)
				{
					pb.MouseHover -= value2;
				}
				this._Pb7 = value;
				pb = this._Pb7;
				if (pb != null)
				{
					pb.MouseHover += value2;
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x000305EB File Offset: 0x0002E7EB
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x000305F8 File Offset: 0x0002E7F8
		internal virtual Button Bt_t17_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t17_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t17_ko = this._Bt_t17_ko;
				if (bt_t17_ko != null)
				{
					bt_t17_ko.MouseDown -= value2;
				}
				this._Bt_t17_ko = value;
				bt_t17_ko = this._Bt_t17_ko;
				if (bt_t17_ko != null)
				{
					bt_t17_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0003063B File Offset: 0x0002E83B
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x00030648 File Offset: 0x0002E848
		internal virtual Button Bt_t17_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t17_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t17_ok = this._Bt_t17_ok;
				if (bt_t17_ok != null)
				{
					bt_t17_ok.MouseDown -= value2;
				}
				this._Bt_t17_ok = value;
				bt_t17_ok = this._Bt_t17_ok;
				if (bt_t17_ok != null)
				{
					bt_t17_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0003068B File Offset: 0x0002E88B
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x00030698 File Offset: 0x0002E898
		internal virtual Button Bt_t16_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t16_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t16_ko = this._Bt_t16_ko;
				if (bt_t16_ko != null)
				{
					bt_t16_ko.MouseDown -= value2;
				}
				this._Bt_t16_ko = value;
				bt_t16_ko = this._Bt_t16_ko;
				if (bt_t16_ko != null)
				{
					bt_t16_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x000306DB File Offset: 0x0002E8DB
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x000306E8 File Offset: 0x0002E8E8
		internal virtual Button Bt_t16_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t16_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t16_ok = this._Bt_t16_ok;
				if (bt_t16_ok != null)
				{
					bt_t16_ok.MouseDown -= value2;
				}
				this._Bt_t16_ok = value;
				bt_t16_ok = this._Bt_t16_ok;
				if (bt_t16_ok != null)
				{
					bt_t16_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0003072B File Offset: 0x0002E92B
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00030738 File Offset: 0x0002E938
		internal virtual Button Bt_t14_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t14_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t14_ko = this._Bt_t14_ko;
				if (bt_t14_ko != null)
				{
					bt_t14_ko.MouseDown -= value2;
				}
				this._Bt_t14_ko = value;
				bt_t14_ko = this._Bt_t14_ko;
				if (bt_t14_ko != null)
				{
					bt_t14_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0003077B File Offset: 0x0002E97B
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00030788 File Offset: 0x0002E988
		internal virtual Button Bt_t14_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t14_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t14_ok = this._Bt_t14_ok;
				if (bt_t14_ok != null)
				{
					bt_t14_ok.MouseDown -= value2;
				}
				this._Bt_t14_ok = value;
				bt_t14_ok = this._Bt_t14_ok;
				if (bt_t14_ok != null)
				{
					bt_t14_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000307CB File Offset: 0x0002E9CB
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x000307D8 File Offset: 0x0002E9D8
		internal virtual Button Bt_t13_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t13_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t13_ko = this._Bt_t13_ko;
				if (bt_t13_ko != null)
				{
					bt_t13_ko.MouseDown -= value2;
				}
				this._Bt_t13_ko = value;
				bt_t13_ko = this._Bt_t13_ko;
				if (bt_t13_ko != null)
				{
					bt_t13_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0003081B File Offset: 0x0002EA1B
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00030828 File Offset: 0x0002EA28
		internal virtual Button Bt_t13_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t13_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t13_ok = this._Bt_t13_ok;
				if (bt_t13_ok != null)
				{
					bt_t13_ok.MouseDown -= value2;
				}
				this._Bt_t13_ok = value;
				bt_t13_ok = this._Bt_t13_ok;
				if (bt_t13_ok != null)
				{
					bt_t13_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0003086B File Offset: 0x0002EA6B
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00030878 File Offset: 0x0002EA78
		internal virtual Button Bt_t12_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t12_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t12_ko = this._Bt_t12_ko;
				if (bt_t12_ko != null)
				{
					bt_t12_ko.MouseDown -= value2;
				}
				this._Bt_t12_ko = value;
				bt_t12_ko = this._Bt_t12_ko;
				if (bt_t12_ko != null)
				{
					bt_t12_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x000308BB File Offset: 0x0002EABB
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x000308C8 File Offset: 0x0002EAC8
		internal virtual Button Bt_t12_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t12_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t12_ok = this._Bt_t12_ok;
				if (bt_t12_ok != null)
				{
					bt_t12_ok.MouseDown -= value2;
				}
				this._Bt_t12_ok = value;
				bt_t12_ok = this._Bt_t12_ok;
				if (bt_t12_ok != null)
				{
					bt_t12_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0003090B File Offset: 0x0002EB0B
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00030918 File Offset: 0x0002EB18
		internal virtual Button Bt_t11_ko
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t11_ko;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t11_ko = this._Bt_t11_ko;
				if (bt_t11_ko != null)
				{
					bt_t11_ko.MouseDown -= value2;
				}
				this._Bt_t11_ko = value;
				bt_t11_ko = this._Bt_t11_ko;
				if (bt_t11_ko != null)
				{
					bt_t11_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0003095B File Offset: 0x0002EB5B
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00030968 File Offset: 0x0002EB68
		internal virtual Button Bt_t11_ok
		{
			[CompilerGenerated]
			get
			{
				return this._Bt_t11_ok;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t11_ok = this._Bt_t11_ok;
				if (bt_t11_ok != null)
				{
					bt_t11_ok.MouseDown -= value2;
				}
				this._Bt_t11_ok = value;
				bt_t11_ok = this._Bt_t11_ok;
				if (bt_t11_ok != null)
				{
					bt_t11_ok.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x000309AB File Offset: 0x0002EBAB
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x000309B8 File Offset: 0x0002EBB8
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
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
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

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x000309FB File Offset: 0x0002EBFB
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00030A08 File Offset: 0x0002EC08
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
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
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

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00030A4B File Offset: 0x0002EC4B
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00030A58 File Offset: 0x0002EC58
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
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
				Button bt_t9_ko = this._Bt_t9_ko;
				if (bt_t9_ko != null)
				{
					bt_t9_ko.MouseDown -= value2;
				}
				this._Bt_t9_ko = value;
				bt_t9_ko = this._Bt_t9_ko;
				if (bt_t9_ko != null)
				{
					bt_t9_ko.MouseDown += value2;
				}
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00030A9B File Offset: 0x0002EC9B
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x00030AA8 File Offset: 0x0002ECA8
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
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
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

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00030AEB File Offset: 0x0002ECEB
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00030AF8 File Offset: 0x0002ECF8
		internal virtual TextBox Tb_t17hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t17hf;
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
				TextBox tb_t17hf = this._Tb_t17hf;
				if (tb_t17hf != null)
				{
					tb_t17hf.MouseClick -= value2;
					tb_t17hf.LostFocus -= value3;
					tb_t17hf.Leave -= value4;
					tb_t17hf.KeyPress -= value5;
					tb_t17hf.MouseClick -= value6;
				}
				this._Tb_t17hf = value;
				tb_t17hf = this._Tb_t17hf;
				if (tb_t17hf != null)
				{
					tb_t17hf.MouseClick += value2;
					tb_t17hf.LostFocus += value3;
					tb_t17hf.Leave += value4;
					tb_t17hf.KeyPress += value5;
					tb_t17hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00030BB8 File Offset: 0x0002EDB8
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00030BC4 File Offset: 0x0002EDC4
		internal virtual TextBox Tb_t17hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t17hi;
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
				TextBox tb_t17hi = this._Tb_t17hi;
				if (tb_t17hi != null)
				{
					tb_t17hi.MouseClick -= value2;
					tb_t17hi.LostFocus -= value3;
					tb_t17hi.Leave -= value4;
					tb_t17hi.KeyPress -= value5;
					tb_t17hi.MouseClick -= value6;
				}
				this._Tb_t17hi = value;
				tb_t17hi = this._Tb_t17hi;
				if (tb_t17hi != null)
				{
					tb_t17hi.MouseClick += value2;
					tb_t17hi.LostFocus += value3;
					tb_t17hi.Leave += value4;
					tb_t17hi.KeyPress += value5;
					tb_t17hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00030C84 File Offset: 0x0002EE84
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00030C8E File Offset: 0x0002EE8E
		internal virtual Label Lb_diasemana_t17 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00030C97 File Offset: 0x0002EE97
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00030CA1 File Offset: 0x0002EEA1
		internal virtual Label Lb_t17 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00030CAA File Offset: 0x0002EEAA
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00030CB4 File Offset: 0x0002EEB4
		internal virtual TextBox Tb_t16hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t16hf;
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
				TextBox tb_t16hf = this._Tb_t16hf;
				if (tb_t16hf != null)
				{
					tb_t16hf.MouseClick -= value2;
					tb_t16hf.LostFocus -= value3;
					tb_t16hf.Leave -= value4;
					tb_t16hf.KeyPress -= value5;
					tb_t16hf.MouseClick -= value6;
				}
				this._Tb_t16hf = value;
				tb_t16hf = this._Tb_t16hf;
				if (tb_t16hf != null)
				{
					tb_t16hf.MouseClick += value2;
					tb_t16hf.LostFocus += value3;
					tb_t16hf.Leave += value4;
					tb_t16hf.KeyPress += value5;
					tb_t16hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00030D74 File Offset: 0x0002EF74
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00030D80 File Offset: 0x0002EF80
		internal virtual TextBox Tb_t16hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t16hi;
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
				TextBox tb_t16hi = this._Tb_t16hi;
				if (tb_t16hi != null)
				{
					tb_t16hi.MouseClick -= value2;
					tb_t16hi.LostFocus -= value3;
					tb_t16hi.Leave -= value4;
					tb_t16hi.KeyPress -= value5;
					tb_t16hi.MouseClick -= value6;
				}
				this._Tb_t16hi = value;
				tb_t16hi = this._Tb_t16hi;
				if (tb_t16hi != null)
				{
					tb_t16hi.MouseClick += value2;
					tb_t16hi.LostFocus += value3;
					tb_t16hi.Leave += value4;
					tb_t16hi.KeyPress += value5;
					tb_t16hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00030E40 File Offset: 0x0002F040
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00030E4A File Offset: 0x0002F04A
		internal virtual Label Lb_diasemana_t16 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00030E53 File Offset: 0x0002F053
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00030E5D File Offset: 0x0002F05D
		internal virtual Label Lb_t16 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00030E66 File Offset: 0x0002F066
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00030E70 File Offset: 0x0002F070
		internal virtual TextBox Tb_t14hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t14hf;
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
				TextBox tb_t14hf = this._Tb_t14hf;
				if (tb_t14hf != null)
				{
					tb_t14hf.MouseClick -= value2;
					tb_t14hf.LostFocus -= value3;
					tb_t14hf.Leave -= value4;
					tb_t14hf.KeyPress -= value5;
					tb_t14hf.MouseClick -= value6;
				}
				this._Tb_t14hf = value;
				tb_t14hf = this._Tb_t14hf;
				if (tb_t14hf != null)
				{
					tb_t14hf.MouseClick += value2;
					tb_t14hf.LostFocus += value3;
					tb_t14hf.Leave += value4;
					tb_t14hf.KeyPress += value5;
					tb_t14hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00030F30 File Offset: 0x0002F130
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00030F3C File Offset: 0x0002F13C
		internal virtual TextBox Tb_t14hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t14hi;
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
				TextBox tb_t14hi = this._Tb_t14hi;
				if (tb_t14hi != null)
				{
					tb_t14hi.MouseClick -= value2;
					tb_t14hi.LostFocus -= value3;
					tb_t14hi.Leave -= value4;
					tb_t14hi.KeyPress -= value5;
					tb_t14hi.MouseClick -= value6;
				}
				this._Tb_t14hi = value;
				tb_t14hi = this._Tb_t14hi;
				if (tb_t14hi != null)
				{
					tb_t14hi.MouseClick += value2;
					tb_t14hi.LostFocus += value3;
					tb_t14hi.Leave += value4;
					tb_t14hi.KeyPress += value5;
					tb_t14hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00030FFC File Offset: 0x0002F1FC
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00031008 File Offset: 0x0002F208
		internal virtual TextBox Tb_t13hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t13hf;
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
				TextBox tb_t13hf = this._Tb_t13hf;
				if (tb_t13hf != null)
				{
					tb_t13hf.MouseClick -= value2;
					tb_t13hf.LostFocus -= value3;
					tb_t13hf.Leave -= value4;
					tb_t13hf.KeyPress -= value5;
					tb_t13hf.MouseClick -= value6;
				}
				this._Tb_t13hf = value;
				tb_t13hf = this._Tb_t13hf;
				if (tb_t13hf != null)
				{
					tb_t13hf.MouseClick += value2;
					tb_t13hf.LostFocus += value3;
					tb_t13hf.Leave += value4;
					tb_t13hf.KeyPress += value5;
					tb_t13hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x000310C8 File Offset: 0x0002F2C8
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x000310D4 File Offset: 0x0002F2D4
		internal virtual TextBox Tb_t13hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t13hi;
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
				TextBox tb_t13hi = this._Tb_t13hi;
				if (tb_t13hi != null)
				{
					tb_t13hi.MouseClick -= value2;
					tb_t13hi.LostFocus -= value3;
					tb_t13hi.Leave -= value4;
					tb_t13hi.KeyPress -= value5;
					tb_t13hi.MouseClick -= value6;
				}
				this._Tb_t13hi = value;
				tb_t13hi = this._Tb_t13hi;
				if (tb_t13hi != null)
				{
					tb_t13hi.MouseClick += value2;
					tb_t13hi.LostFocus += value3;
					tb_t13hi.Leave += value4;
					tb_t13hi.KeyPress += value5;
					tb_t13hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00031194 File Offset: 0x0002F394
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x000311A0 File Offset: 0x0002F3A0
		internal virtual TextBox Tb_t12hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t12hf;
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
				TextBox tb_t12hf = this._Tb_t12hf;
				if (tb_t12hf != null)
				{
					tb_t12hf.MouseClick -= value2;
					tb_t12hf.LostFocus -= value3;
					tb_t12hf.Leave -= value4;
					tb_t12hf.KeyPress -= value5;
					tb_t12hf.MouseClick -= value6;
				}
				this._Tb_t12hf = value;
				tb_t12hf = this._Tb_t12hf;
				if (tb_t12hf != null)
				{
					tb_t12hf.MouseClick += value2;
					tb_t12hf.LostFocus += value3;
					tb_t12hf.Leave += value4;
					tb_t12hf.KeyPress += value5;
					tb_t12hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00031260 File Offset: 0x0002F460
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0003126C File Offset: 0x0002F46C
		internal virtual TextBox Tb_t12hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t12hi;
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
				TextBox tb_t12hi = this._Tb_t12hi;
				if (tb_t12hi != null)
				{
					tb_t12hi.MouseClick -= value2;
					tb_t12hi.LostFocus -= value3;
					tb_t12hi.Leave -= value4;
					tb_t12hi.KeyPress -= value5;
					tb_t12hi.MouseClick -= value6;
				}
				this._Tb_t12hi = value;
				tb_t12hi = this._Tb_t12hi;
				if (tb_t12hi != null)
				{
					tb_t12hi.MouseClick += value2;
					tb_t12hi.LostFocus += value3;
					tb_t12hi.Leave += value4;
					tb_t12hi.KeyPress += value5;
					tb_t12hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0003132C File Offset: 0x0002F52C
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x00031338 File Offset: 0x0002F538
		internal virtual TextBox Tb_t11hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t11hf;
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
				TextBox tb_t11hf = this._Tb_t11hf;
				if (tb_t11hf != null)
				{
					tb_t11hf.MouseClick -= value2;
					tb_t11hf.LostFocus -= value3;
					tb_t11hf.Leave -= value4;
					tb_t11hf.KeyPress -= value5;
					tb_t11hf.MouseClick -= value6;
				}
				this._Tb_t11hf = value;
				tb_t11hf = this._Tb_t11hf;
				if (tb_t11hf != null)
				{
					tb_t11hf.MouseClick += value2;
					tb_t11hf.LostFocus += value3;
					tb_t11hf.Leave += value4;
					tb_t11hf.KeyPress += value5;
					tb_t11hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x000313F8 File Offset: 0x0002F5F8
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00031404 File Offset: 0x0002F604
		internal virtual TextBox Tb_t11hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t11hi;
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
				TextBox tb_t11hi = this._Tb_t11hi;
				if (tb_t11hi != null)
				{
					tb_t11hi.MouseClick -= value2;
					tb_t11hi.LostFocus -= value3;
					tb_t11hi.Leave -= value4;
					tb_t11hi.KeyPress -= value5;
					tb_t11hi.MouseClick -= value6;
				}
				this._Tb_t11hi = value;
				tb_t11hi = this._Tb_t11hi;
				if (tb_t11hi != null)
				{
					tb_t11hi.MouseClick += value2;
					tb_t11hi.LostFocus += value3;
					tb_t11hi.Leave += value4;
					tb_t11hi.KeyPress += value5;
					tb_t11hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x000314C4 File Offset: 0x0002F6C4
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x000314CE File Offset: 0x0002F6CE
		internal virtual Label Lb_diasemana_t14 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x000314D7 File Offset: 0x0002F6D7
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x000314E1 File Offset: 0x0002F6E1
		internal virtual Label Lb_t14 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x000314EA File Offset: 0x0002F6EA
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x000314F4 File Offset: 0x0002F6F4
		internal virtual Label Lb_diasemana_t13 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x000314FD File Offset: 0x0002F6FD
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00031507 File Offset: 0x0002F707
		internal virtual Label Lb_t13 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00031510 File Offset: 0x0002F710
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0003151A File Offset: 0x0002F71A
		internal virtual Label Lb_diasemana_t12 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00031523 File Offset: 0x0002F723
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0003152D File Offset: 0x0002F72D
		internal virtual Label Lb_t12 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00031536 File Offset: 0x0002F736
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00031540 File Offset: 0x0002F740
		internal virtual Label Lb_diasemana_t11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00031549 File Offset: 0x0002F749
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x00031553 File Offset: 0x0002F753
		internal virtual Label Lb_t11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0003155C File Offset: 0x0002F75C
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00031568 File Offset: 0x0002F768
		internal virtual TextBox Tb_t10hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t10hf;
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
				TextBox tb_t10hf = this._Tb_t10hf;
				if (tb_t10hf != null)
				{
					tb_t10hf.MouseClick -= value2;
					tb_t10hf.LostFocus -= value3;
					tb_t10hf.Leave -= value4;
					tb_t10hf.KeyPress -= value5;
					tb_t10hf.MouseClick -= value6;
				}
				this._Tb_t10hf = value;
				tb_t10hf = this._Tb_t10hf;
				if (tb_t10hf != null)
				{
					tb_t10hf.MouseClick += value2;
					tb_t10hf.LostFocus += value3;
					tb_t10hf.Leave += value4;
					tb_t10hf.KeyPress += value5;
					tb_t10hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00031628 File Offset: 0x0002F828
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00031634 File Offset: 0x0002F834
		internal virtual TextBox Tb_t10hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t10hi;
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
				TextBox tb_t10hi = this._Tb_t10hi;
				if (tb_t10hi != null)
				{
					tb_t10hi.MouseClick -= value2;
					tb_t10hi.LostFocus -= value3;
					tb_t10hi.Leave -= value4;
					tb_t10hi.KeyPress -= value5;
					tb_t10hi.MouseClick -= value6;
				}
				this._Tb_t10hi = value;
				tb_t10hi = this._Tb_t10hi;
				if (tb_t10hi != null)
				{
					tb_t10hi.MouseClick += value2;
					tb_t10hi.LostFocus += value3;
					tb_t10hi.Leave += value4;
					tb_t10hi.KeyPress += value5;
					tb_t10hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x000316F4 File Offset: 0x0002F8F4
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x000316FE File Offset: 0x0002F8FE
		internal virtual Label Lb_diasemana_t10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00031707 File Offset: 0x0002F907
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00031711 File Offset: 0x0002F911
		internal virtual Label Lb_t10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0003171A File Offset: 0x0002F91A
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00031724 File Offset: 0x0002F924
		internal virtual TextBox Tb_t9hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t9hf;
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
				TextBox tb_t9hf = this._Tb_t9hf;
				if (tb_t9hf != null)
				{
					tb_t9hf.MouseClick -= value2;
					tb_t9hf.LostFocus -= value3;
					tb_t9hf.Leave -= value4;
					tb_t9hf.KeyPress -= value5;
					tb_t9hf.MouseClick -= value6;
				}
				this._Tb_t9hf = value;
				tb_t9hf = this._Tb_t9hf;
				if (tb_t9hf != null)
				{
					tb_t9hf.MouseClick += value2;
					tb_t9hf.LostFocus += value3;
					tb_t9hf.Leave += value4;
					tb_t9hf.KeyPress += value5;
					tb_t9hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x000317E4 File Offset: 0x0002F9E4
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x000317F0 File Offset: 0x0002F9F0
		internal virtual TextBox Tb_t9hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t9hi;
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
				TextBox tb_t9hi = this._Tb_t9hi;
				if (tb_t9hi != null)
				{
					tb_t9hi.MouseClick -= value2;
					tb_t9hi.LostFocus -= value3;
					tb_t9hi.Leave -= value4;
					tb_t9hi.KeyPress -= value5;
					tb_t9hi.MouseClick -= value6;
				}
				this._Tb_t9hi = value;
				tb_t9hi = this._Tb_t9hi;
				if (tb_t9hi != null)
				{
					tb_t9hi.MouseClick += value2;
					tb_t9hi.LostFocus += value3;
					tb_t9hi.Leave += value4;
					tb_t9hi.KeyPress += value5;
					tb_t9hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x000318B0 File Offset: 0x0002FAB0
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x000318BA File Offset: 0x0002FABA
		internal virtual Label Lb_diasemana_t9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x000318C3 File Offset: 0x0002FAC3
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x000318CD File Offset: 0x0002FACD
		internal virtual Label Lb_t9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x000318D6 File Offset: 0x0002FAD6
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x000318E0 File Offset: 0x0002FAE0
		internal virtual Label Lb_diasemana_t8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x000318E9 File Offset: 0x0002FAE9
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x000318F3 File Offset: 0x0002FAF3
		internal virtual Label Lb_t8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x000318FC File Offset: 0x0002FAFC
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x00031908 File Offset: 0x0002FB08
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

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x000319C8 File Offset: 0x0002FBC8
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x000319D4 File Offset: 0x0002FBD4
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

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00031A94 File Offset: 0x0002FC94
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x00031AA0 File Offset: 0x0002FCA0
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
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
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

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x00031AE3 File Offset: 0x0002FCE3
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x00031AF0 File Offset: 0x0002FCF0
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
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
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

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00031B33 File Offset: 0x0002FD33
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00031B3D File Offset: 0x0002FD3D
		internal virtual Label Lb_diasemana_t6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00031B46 File Offset: 0x0002FD46
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x00031B50 File Offset: 0x0002FD50
		internal virtual Label Lb_t6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00031B59 File Offset: 0x0002FD59
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x00031B63 File Offset: 0x0002FD63
		internal virtual Label Lb_hf4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00031B6C File Offset: 0x0002FD6C
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x00031B78 File Offset: 0x0002FD78
		internal virtual TextBox Tb_t6hf
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t6hf;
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
				TextBox tb_t6hf = this._Tb_t6hf;
				if (tb_t6hf != null)
				{
					tb_t6hf.MouseClick -= value2;
					tb_t6hf.LostFocus -= value3;
					tb_t6hf.Leave -= value4;
					tb_t6hf.KeyPress -= value5;
					tb_t6hf.MouseClick -= value6;
				}
				this._Tb_t6hf = value;
				tb_t6hf = this._Tb_t6hf;
				if (tb_t6hf != null)
				{
					tb_t6hf.MouseClick += value2;
					tb_t6hf.LostFocus += value3;
					tb_t6hf.Leave += value4;
					tb_t6hf.KeyPress += value5;
					tb_t6hf.MouseClick += value6;
				}
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00031C38 File Offset: 0x0002FE38
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x00031C44 File Offset: 0x0002FE44
		internal virtual TextBox Tb_t6hi
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_t6hi;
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
				TextBox tb_t6hi = this._Tb_t6hi;
				if (tb_t6hi != null)
				{
					tb_t6hi.MouseClick -= value2;
					tb_t6hi.LostFocus -= value3;
					tb_t6hi.Leave -= value4;
					tb_t6hi.KeyPress -= value5;
					tb_t6hi.MouseClick -= value6;
				}
				this._Tb_t6hi = value;
				tb_t6hi = this._Tb_t6hi;
				if (tb_t6hi != null)
				{
					tb_t6hi.MouseClick += value2;
					tb_t6hi.LostFocus += value3;
					tb_t6hi.Leave += value4;
					tb_t6hi.KeyPress += value5;
					tb_t6hi.MouseClick += value6;
				}
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x00031D04 File Offset: 0x0002FF04
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x00031D10 File Offset: 0x0002FF10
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
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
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

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00031D53 File Offset: 0x0002FF53
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x00031D60 File Offset: 0x0002FF60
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
				MouseEventHandler value2 = new MouseEventHandler(this.Preencher_horas1);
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

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00031DA3 File Offset: 0x0002FFA3
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x00031DAD File Offset: 0x0002FFAD
		internal virtual Label Lb_hi4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00031DB6 File Offset: 0x0002FFB6
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x00031DC0 File Offset: 0x0002FFC0
		internal virtual Label Lb_OkKo4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x00031DC9 File Offset: 0x0002FFC9
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x00031DD3 File Offset: 0x0002FFD3
		internal virtual Label Lb_tratamento4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00031DDC File Offset: 0x0002FFDC
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x00031DE8 File Offset: 0x0002FFE8
		internal virtual TabControl TabControl1
		{
			[CompilerGenerated]
			get
			{
				return this._TabControl1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Resize_tab);
				TabControl tabControl = this._TabControl1;
				if (tabControl != null)
				{
					tabControl.SelectedIndexChanged -= value2;
				}
				this._TabControl1 = value;
				tabControl = this._TabControl1;
				if (tabControl != null)
				{
					tabControl.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00031E2B File Offset: 0x0003002B
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x00031E38 File Offset: 0x00030038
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

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00031E7B File Offset: 0x0003007B
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x00031E85 File Offset: 0x00030085
		internal virtual GroupBox Gb_cab1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06000552 RID: 1362 RVA: 0x00031E90 File Offset: 0x00030090
		private void Carregar()
		{
			MyProject.Forms.Menu_app.Timer_Timeout.Stop();
			this.Todos_Bt_p_timeout();
			this.Boolean_button();
			this.Lb_atulogin.Text = Conversions.ToString(this.atu_login);
			this.Lb_datadodia.Text = Conversions.ToString(this.data_do_dia);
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
			this.Inv_apro_sexta_fdm();
			bool flag3 = Operators.CompareString(this.Lb_diasemana.Text, "Segunda - Feira", false) == 0;
			if (flag3)
			{
				this.Lb_diasemana.Location = new Point(145, 52);
			}
			checked
			{
				this.Gb_cab.Top = (int)(base.WindowState + 5);
				this.Gb_cab.Left = base.ClientSize.Width / 2 - this.Gb_cab.Width / 2;
				this.TabControl1.Size = new Size(866, 515);
				base.Size = new Size(876, 655);
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0003204C File Offset: 0x0003024C
		public void Todos_Bt_p_timeout()
		{
			try
			{
				foreach (Button b in this.Gb_trat_logistica.Controls.OfType<Button>())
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
				foreach (TextBox b2 in this.Gb_trat_logistica.Controls.OfType<TextBox>())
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
				foreach (Button b3 in this.Gb_trat_sil.Controls.OfType<Button>())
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
				foreach (TextBox b4 in this.Gb_trat_sil.Controls.OfType<TextBox>())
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
				foreach (Button b5 in this.Gb_outros_trat.Controls.OfType<Button>())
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
				foreach (TextBox b6 in this.Gb_outros_trat.Controls.OfType<TextBox>())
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
			try
			{
				foreach (Button b7 in this.GroupBox1.Controls.OfType<Button>())
				{
					b7.MouseDown += new MouseEventHandler(this.Timeout);
					b7.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<Button> enumerator7;
				if (enumerator7 != null)
				{
					enumerator7.Dispose();
				}
			}
			try
			{
				foreach (Button b8 in this.GroupBox3.Controls.OfType<Button>())
				{
					b8.MouseDown += new MouseEventHandler(this.Timeout);
					b8.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<Button> enumerator8;
				if (enumerator8 != null)
				{
					enumerator8.Dispose();
				}
			}
			try
			{
				foreach (Button b9 in this.GroupBox4.Controls.OfType<Button>())
				{
					b9.MouseDown += new MouseEventHandler(this.Timeout);
					b9.Click += this.Timeout;
				}
			}
			finally
			{
				IEnumerator<Button> enumerator9;
				if (enumerator9 != null)
				{
					enumerator9.Dispose();
				}
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00032464 File Offset: 0x00030664
		public void Timeout(object sender, EventArgs e)
		{
			this.Timer_Timeout.Stop();
			this.Timer_Timeout.Interval = 9000000;
			this.Timer_Timeout.Start();
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00032490 File Offset: 0x00030690
		private void Timer_Timeout_Tick(object sender, EventArgs e)
		{
			this.Timer_Timeout.Stop();
			Application.Restart();
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000324A8 File Offset: 0x000306A8
		public void Inv_apro_sexta_fdm()
		{
			string LastDay = Conversions.ToString(DateAndTime.DateSerial(DateAndTime.Today.Year, checked(DateAndTime.Today.Month + 1), 0));
			bool flag = Conversions.ToBoolean(Operators.OrObject(Operators.CompareString(this.dia_sem, "Sexta", false) == 0, Operators.CompareObjectEqual(this.data_do_dia, LastDay, false)));
			if (flag)
			{
				this.Ckb_Tamp.Visible = true;
			}
			bool flag2 = Operators.CompareString(this.dia_sem, "Sexta", false) == 0;
			if (flag2)
			{
				this.Bt_t29_ok.Enabled = false;
				this.Bt_t29_ko.Enabled = false;
				this.Bt_t34_ok.Enabled = false;
				this.Bt_t34_ko.Enabled = false;
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00032570 File Offset: 0x00030770
		public void Boolean_button()
		{
			this.bButton6Pushed = true;
			this.bButton7Pushed = true;
			this.bButton8Pushed = true;
			this.bButton9Pushed = true;
			this.bButton10Pushed = true;
			this.bButton11Pushed = true;
			this.bButton12Pushed = true;
			this.bButton13Pushed = true;
			this.bButton14Pushed = true;
			this.bButton15Pushed = true;
			this.bButton16Pushed = true;
			this.bButton17Pushed = true;
			this.bButton18Pushed = true;
			this.bButton19Pushed = true;
			this.bButton20Pushed = true;
			this.bButton21Pushed = true;
			this.bButton22Pushed = true;
			this.bButton23Pushed = true;
			this.bButton24Pushed = true;
			this.bButton25Pushed = true;
			this.bButton26Pushed = true;
			this.bButton27Pushed = true;
			this.bButton28Pushed = true;
			this.bButton29Pushed = true;
			this.bButton30Pushed = true;
			this.bButton31Pushed = true;
			this.bButton32Pushed = true;
			this.bButton33Pushed = true;
			this.bButton34Pushed = true;
			this.bButton35Pushed = true;
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00032650 File Offset: 0x00030850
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

		// Token: 0x06000559 RID: 1369 RVA: 0x0003274C File Offset: 0x0003094C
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
			this.Lb_diasemana_t6.Text = converterDia;
			this.Lb_diasemana_t8.Text = converterDia;
			this.Lb_diasemana_t9.Text = converterDia;
			this.Lb_diasemana_t10.Text = converterDia;
			this.Lb_diasemana_t11.Text = converterDia;
			this.Lb_diasemana_t12.Text = converterDia;
			this.Lb_diasemana_t13.Text = converterDia;
			this.Lb_diasemana_t14.Text = converterDia;
			this.Lb_diasemana_t16.Text = converterDia;
			this.Lb_diasemana_t17.Text = converterDia;
			this.dia_sem = converterDia;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x000328C4 File Offset: 0x00030AC4
		private void Resize_tab(object sender, EventArgs e)
		{
			bool flag = this.TabControl1.SelectedIndex == 0;
			if (flag)
			{
				this.TabControl1.Size = new Size(866, 515);
				base.Size = new Size(876, 655);
			}
			bool flag2 = this.TabControl1.SelectedIndex == 1;
			if (flag2)
			{
				this.TabControl1.Size = new Size(866, 455);
				base.Size = new Size(876, 590);
			}
			bool flag3 = this.TabControl1.SelectedIndex == 2;
			if (flag3)
			{
				this.TabControl1.Size = new Size(866, 367);
				base.Size = new Size(876, 500);
			}
			bool flag4 = this.TabControl1.SelectedIndex == 3;
			if (flag4)
			{
				this.TabControl1.Size = new Size(866, 350);
				base.Size = new Size(876, 485);
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000329E8 File Offset: 0x00030BE8
		public void Botoes_enable1()
		{
			this.Bt_t6_ok.Enabled = true;
			this.Bt_t6_ko.Enabled = true;
			this.Bt_t8_ok.Enabled = true;
			this.Bt_t8_ko.Enabled = true;
			this.Bt_t9_ok.Enabled = true;
			this.Bt_t9_ko.Enabled = true;
			this.Bt_t10_ok.Enabled = true;
			this.Bt_t10_ko.Enabled = true;
			this.Bt_t11_ok.Enabled = true;
			this.Bt_t11_ko.Enabled = true;
			this.Bt_t12_ok.Enabled = true;
			this.Bt_t12_ko.Enabled = true;
			this.Bt_t13_ok.Enabled = true;
			this.Bt_t13_ko.Enabled = true;
			this.Bt_t14_ok.Enabled = true;
			this.Bt_t14_ko.Enabled = true;
			this.Bt_t16_ok.Enabled = true;
			this.Bt_t16_ko.Enabled = true;
			this.Bt_t17_ok.Enabled = true;
			this.Bt_t17_ko.Enabled = true;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00032AFC File Offset: 0x00030CFC
		public void Botoes_enable2()
		{
			this.Bt_t18_ok.Enabled = true;
			this.Bt_t18_ko.Enabled = true;
			this.Bt_t19_ok.Enabled = true;
			this.Bt_t19_ko.Enabled = true;
			this.Bt_t21_ok.Enabled = true;
			this.Bt_t21_ko.Enabled = true;
			this.Bt_t22_ok.Enabled = true;
			this.Bt_t22_ko.Enabled = true;
			this.Bt_t23_ok.Enabled = true;
			this.Bt_t23_ko.Enabled = true;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00032B8C File Offset: 0x00030D8C
		public void Botoes_enable3()
		{
			this.Bt_t25_ok.Enabled = true;
			this.Bt_t25_ko.Enabled = true;
			this.Bt_t26_ok.Enabled = true;
			this.Bt_t26_ko.Enabled = true;
			this.Bt_t27_ok.Enabled = true;
			this.Bt_t27_ko.Enabled = true;
			this.Bt_t28_ok.Enabled = true;
			this.Bt_t28_ko.Enabled = true;
			this.Bt_t29_ok.Enabled = true;
			this.Bt_t29_ko.Enabled = true;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00032C1C File Offset: 0x00030E1C
		public void Botoes_enable4()
		{
			this.Bt_t33_ok.Enabled = true;
			this.Bt_t33_ko.Enabled = true;
			this.Bt_t34_ok.Enabled = true;
			this.Bt_t34_ko.Enabled = true;
			this.Bt_t35_ok.Enabled = true;
			this.Bt_t35_ko.Enabled = true;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00032C78 File Offset: 0x00030E78
		private void Editada()
		{
			this.Text = "Folha Tratamento N - Editada";
			this.ver = "0";
			DataSet ds = new DataSet();
			string sql_select = Conversions.ToString(Operators.AddObject(Operators.AddObject("select * from folhas_trat_n where idfolhas_trat_n='", this.idfolhas_trat_n), "'"));
			ds = acesso_bd.obter_dados(sql_select, "folhas_trat_n");
			this.dia_sem = ds.Tables["folhas_trat_n"].Rows[0]["dia_sem"].ToString();
			this.Lb_diasemana_t6.Text = this.dia_sem;
			this.Lb_diasemana_t8.Text = this.dia_sem;
			this.Lb_diasemana_t9.Text = this.dia_sem;
			this.Lb_diasemana_t10.Text = this.dia_sem;
			this.Lb_diasemana_t11.Text = this.dia_sem;
			this.Lb_diasemana_t12.Text = this.dia_sem;
			this.Lb_diasemana_t13.Text = this.dia_sem;
			this.Lb_diasemana_t14.Text = this.dia_sem;
			this.Lb_diasemana_t16.Text = this.dia_sem;
			this.Lb_diasemana_t17.Text = this.dia_sem;
			this.Lb_atulogin.Text = ds.Tables["folhas_trat_n"].Rows[0]["atu"].ToString();
			this.Lb_diasemana.Text = ds.Tables["folhas_trat_n"].Rows[0]["dia_semana"].ToString();
			this.Lb_datadodia.Text = ds.Tables["folhas_trat_n"].Rows[0]["data_dia"].ToString();
			this.Lb_dia_ano.Text = ds.Tables["folhas_trat_n"].Rows[0]["dia_ano"].ToString();
			this.Tb_t6hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t6"].ToString();
			this.Tb_t6hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t6"].ToString();
			this.Tb_t8hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t8"].ToString();
			this.Tb_t8hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t8"].ToString();
			this.Tb_t9hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t9"].ToString();
			this.Tb_t9hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t9"].ToString();
			this.Tb_t10hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t10"].ToString();
			this.Tb_t10hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t10"].ToString();
			this.Tb_t11hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t11"].ToString();
			this.Tb_t11hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t11"].ToString();
			this.Tb_t12hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t12"].ToString();
			this.Tb_t12hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t12"].ToString();
			this.Tb_t13hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t13"].ToString();
			this.Tb_t13hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t13"].ToString();
			this.Tb_t14hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t14"].ToString();
			this.Tb_t14hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t14"].ToString();
			this.Tb_t16hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t16"].ToString();
			this.Tb_t16hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t16"].ToString();
			this.Tb_t17hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t17"].ToString();
			this.Tb_t17hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t17"].ToString();
			bool flag = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t6_ok_ko"].ToString(), "1", false) == 0;
			if (flag)
			{
				this.Bt_t6_ko.Enabled = false;
				this.estado_ok_ko_t6 = "1";
			}
			else
			{
				this.Bt_t6_ok.Enabled = false;
				this.estado_ok_ko_t6 = "0";
			}
			bool flag2 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t8_ok_ko"].ToString(), "1", false) == 0;
			if (flag2)
			{
				this.Bt_t8_ko.Enabled = false;
				this.estado_ok_ko_t8 = "1";
			}
			else
			{
				this.Bt_t8_ok.Enabled = false;
				this.estado_ok_ko_t8 = "0";
			}
			bool flag3 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t9_ok_ko"].ToString(), "1", false) == 0;
			if (flag3)
			{
				this.Bt_t9_ko.Enabled = false;
				this.estado_ok_ko_t9 = "1";
			}
			else
			{
				this.Bt_t9_ok.Enabled = false;
				this.estado_ok_ko_t9 = "0";
			}
			bool flag4 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t10_ok_ko"].ToString(), "1", false) == 0;
			if (flag4)
			{
				this.Bt_t10_ko.Enabled = false;
				this.estado_ok_ko_t10 = "1";
			}
			else
			{
				this.Bt_t10_ok.Enabled = false;
				this.estado_ok_ko_t10 = "0";
			}
			bool flag5 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t11_ok_ko"].ToString(), "1", false) == 0;
			if (flag5)
			{
				this.Bt_t11_ko.Enabled = false;
				this.estado_ok_ko_t11 = "1";
			}
			else
			{
				this.Bt_t11_ok.Enabled = false;
				this.estado_ok_ko_t11 = "0";
			}
			bool flag6 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t12_ok_ko"].ToString(), "1", false) == 0;
			if (flag6)
			{
				this.Bt_t12_ko.Enabled = false;
				this.estado_ok_ko_t12 = "1";
			}
			else
			{
				this.Bt_t12_ok.Enabled = false;
				this.estado_ok_ko_t12 = "0";
			}
			bool flag7 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t13_ok_ko"].ToString(), "1", false) == 0;
			if (flag7)
			{
				this.Bt_t13_ko.Enabled = false;
				this.estado_ok_ko_t13 = "1";
			}
			else
			{
				this.Bt_t13_ok.Enabled = false;
				this.estado_ok_ko_t13 = "0";
			}
			bool flag8 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t14_ok_ko"].ToString(), "1", false) == 0;
			if (flag8)
			{
				this.Bt_t14_ko.Enabled = false;
				this.estado_ok_ko_t14 = "1";
			}
			else
			{
				this.Bt_t14_ok.Enabled = false;
				this.estado_ok_ko_t14 = "0";
			}
			bool flag9 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t16_ok_ko"].ToString(), "1", false) == 0;
			if (flag9)
			{
				this.Bt_t16_ko.Enabled = false;
				this.estado_ok_ko_t16 = "1";
			}
			else
			{
				this.Bt_t16_ok.Enabled = false;
				this.estado_ok_ko_t16 = "0";
			}
			bool flag10 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t17_ok_ko"].ToString(), "1", false) == 0;
			if (flag10)
			{
				this.Bt_t17_ko.Enabled = false;
				this.estado_ok_ko_t17 = "1";
			}
			else
			{
				this.Bt_t17_ok.Enabled = false;
				this.estado_ok_ko_t17 = "0";
			}
			bool flag11 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t6_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t7_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t8_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t9_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t10_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t11_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t12_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t13_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t14_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t16_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t17_ok_ko"]));
			if (flag11)
			{
				this.Botoes_enable1();
			}
			this.Tb_t18hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t18"].ToString();
			this.Tb_t18hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t18"].ToString();
			this.Tb_t19hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t19"].ToString();
			this.Tb_t19hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t19"].ToString();
			this.Tb_t23hi.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_inic_t23"].ToString();
			this.Tb_t23hf.Text = ds.Tables["folhas_trat_n"].Rows[0]["horas_fim_t23"].ToString();
			bool flag12 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t18_ok_ko"].ToString(), "1", false) == 0;
			if (flag12)
			{
				this.Bt_t18_ko.Enabled = false;
				this.estado_ok_ko_t18 = "1";
			}
			else
			{
				this.Bt_t18_ok.Enabled = false;
				this.estado_ok_ko_t18 = "0";
			}
			bool flag13 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t19_ok_ko"].ToString(), "1", false) == 0;
			if (flag13)
			{
				this.Bt_t19_ko.Enabled = false;
				this.estado_ok_ko_t19 = "1";
			}
			else
			{
				this.Bt_t19_ok.Enabled = false;
				this.estado_ok_ko_t19 = "0";
			}
			bool flag14 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t21_ok_ko"].ToString(), "1", false) == 0;
			if (flag14)
			{
				this.Bt_t21_ko.Enabled = false;
				this.estado_ok_ko_t21 = "1";
			}
			else
			{
				this.Bt_t21_ok.Enabled = false;
				this.estado_ok_ko_t21 = "0";
			}
			bool flag15 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t22_ok_ko"].ToString(), "1", false) == 0;
			if (flag15)
			{
				this.Bt_t22_ko.Enabled = false;
				this.estado_ok_ko_t22 = "1";
			}
			else
			{
				this.Bt_t22_ok.Enabled = false;
				this.estado_ok_ko_t22 = "0";
			}
			bool flag16 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t23_ok_ko"].ToString(), "1", false) == 0;
			if (flag16)
			{
				this.Bt_t23_ko.Enabled = false;
				this.estado_ok_ko_t23 = "1";
			}
			else
			{
				this.Bt_t23_ok.Enabled = false;
				this.estado_ok_ko_t23 = "0";
			}
			bool flag17 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t18_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t19_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t20_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t21_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t22_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t23_ok_ko"]));
			if (flag17)
			{
				this.Botoes_enable2();
			}
			bool flag18 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t25_ok_ko"].ToString(), "1", false) == 0;
			if (flag18)
			{
				this.Bt_t25_ko.Enabled = false;
				this.estado_ok_ko_t25 = "1";
			}
			else
			{
				this.Bt_t25_ok.Enabled = false;
				this.estado_ok_ko_t25 = "0";
			}
			bool flag19 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t26_ok_ko"].ToString(), "1", false) == 0;
			if (flag19)
			{
				this.Bt_t26_ko.Enabled = false;
				this.estado_ok_ko_t26 = "1";
			}
			else
			{
				this.Bt_t26_ok.Enabled = false;
				this.estado_ok_ko_t26 = "0";
			}
			bool flag20 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t27_ok_ko"].ToString(), "1", false) == 0;
			if (flag20)
			{
				this.Bt_t27_ko.Enabled = false;
				this.estado_ok_ko_t27 = "1";
			}
			else
			{
				this.Bt_t27_ok.Enabled = false;
				this.estado_ok_ko_t27 = "0";
			}
			bool flag21 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t28_ok_ko"].ToString(), "1", false) == 0;
			if (flag21)
			{
				this.Bt_t28_ko.Enabled = false;
				this.estado_ok_ko_t28 = "1";
			}
			else
			{
				this.Bt_t28_ok.Enabled = false;
				this.estado_ok_ko_t28 = "0";
			}
			bool flag22 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t29_ok_ko"].ToString(), "1", false) == 0;
			if (flag22)
			{
				this.Bt_t29_ko.Enabled = false;
				this.estado_ok_ko_t29 = "1";
			}
			else
			{
				this.Bt_t29_ok.Enabled = false;
				this.estado_ok_ko_t29 = "0";
			}
			bool flag23 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t24_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t25_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t26_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t27_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t28_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t29_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t30_ok_ko"]));
			if (flag23)
			{
				this.Botoes_enable3();
			}
			bool flag24 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t33_ok_ko"].ToString(), "1", false) == 0;
			if (flag24)
			{
				this.Bt_t33_ko.Enabled = false;
				this.estado_ok_ko_t33 = "1";
			}
			else
			{
				this.Bt_t33_ok.Enabled = false;
				this.estado_ok_ko_t33 = "0";
			}
			bool flag25 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t34_ok_ko"].ToString(), "1", false) == 0;
			if (flag25)
			{
				this.Bt_t34_ko.Enabled = false;
				this.estado_ok_ko_t34 = "1";
			}
			else
			{
				this.Bt_t34_ok.Enabled = false;
				this.estado_ok_ko_t34 = "0";
			}
			bool flag26 = Operators.CompareString(ds.Tables["folhas_trat_n"].Rows[0]["horas_t35_ok_ko"].ToString(), "1", false) == 0;
			if (flag26)
			{
				this.Bt_t35_ko.Enabled = false;
				this.estado_ok_ko_t35 = "1";
			}
			else
			{
				this.Bt_t35_ok.Enabled = false;
				this.estado_ok_ko_t35 = "0";
			}
			bool flag27 = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t31_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t32_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t33_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t34_ok_ko"])) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(ds.Tables["folhas_trat_n"].Rows[0]["horas_t35_ok_ko"]));
			if (flag27)
			{
				this.Botoes_enable4();
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00034400 File Offset: 0x00032600
		public void Visualizar()
		{
			this.Editada();
			this.Text = "Folha Tratamento N - Visualizar";
			this.Tb_t6hi.Enabled = false;
			this.Tb_t6hf.Enabled = false;
			this.Tb_t8hi.Enabled = false;
			this.Tb_t8hf.Enabled = false;
			this.Tb_t9hi.Enabled = false;
			this.Tb_t9hf.Enabled = false;
			this.Tb_t10hi.Enabled = false;
			this.Tb_t10hf.Enabled = false;
			this.Tb_t11hi.Enabled = false;
			this.Tb_t11hf.Enabled = false;
			this.Tb_t12hi.Enabled = false;
			this.Tb_t12hf.Enabled = false;
			this.Tb_t13hi.Enabled = false;
			this.Tb_t13hf.Enabled = false;
			this.Tb_t14hi.Enabled = false;
			this.Tb_t14hf.Enabled = false;
			this.Tb_t16hi.Enabled = false;
			this.Tb_t16hf.Enabled = false;
			this.Tb_t17hi.Enabled = false;
			this.Tb_t17hf.Enabled = false;
			this.Pb7.Enabled = false;
			this.Pb8.Enabled = false;
			bool flag = !this.Bt_t6_ok.Enabled;
			if (flag)
			{
				this.Bt_t6_ok.Visible = false;
				this.Bt_t6_ko.Enabled = false;
			}
			else
			{
				this.Bt_t6_ko.Visible = false;
				this.Bt_t6_ok.Enabled = false;
			}
			bool flag2 = !this.Bt_t8_ok.Enabled;
			if (flag2)
			{
				this.Bt_t8_ok.Visible = false;
				this.Bt_t8_ko.Enabled = false;
			}
			else
			{
				this.Bt_t8_ko.Visible = false;
				this.Bt_t8_ok.Enabled = false;
			}
			bool flag3 = !this.Bt_t9_ok.Enabled;
			if (flag3)
			{
				this.Bt_t9_ok.Visible = false;
				this.Bt_t9_ko.Enabled = false;
			}
			else
			{
				this.Bt_t9_ko.Visible = false;
				this.Bt_t9_ok.Enabled = false;
			}
			bool flag4 = !this.Bt_t10_ok.Enabled;
			if (flag4)
			{
				this.Bt_t10_ok.Visible = false;
				this.Bt_t10_ko.Enabled = false;
			}
			else
			{
				this.Bt_t10_ko.Visible = false;
				this.Bt_t10_ok.Enabled = false;
			}
			bool flag5 = !this.Bt_t11_ok.Enabled;
			if (flag5)
			{
				this.Bt_t11_ok.Visible = false;
				this.Bt_t11_ko.Enabled = false;
			}
			else
			{
				this.Bt_t11_ko.Visible = false;
				this.Bt_t11_ok.Enabled = false;
			}
			bool flag6 = !this.Bt_t12_ok.Enabled;
			if (flag6)
			{
				this.Bt_t12_ok.Visible = false;
				this.Bt_t12_ko.Enabled = false;
			}
			else
			{
				this.Bt_t12_ko.Visible = false;
				this.Bt_t12_ok.Enabled = false;
			}
			bool flag7 = !this.Bt_t13_ok.Enabled;
			if (flag7)
			{
				this.Bt_t13_ok.Visible = false;
				this.Bt_t13_ko.Enabled = false;
			}
			else
			{
				this.Bt_t13_ko.Visible = false;
				this.Bt_t13_ok.Enabled = false;
			}
			bool flag8 = !this.Bt_t14_ok.Enabled;
			if (flag8)
			{
				this.Bt_t14_ok.Visible = false;
				this.Bt_t14_ko.Enabled = false;
			}
			else
			{
				this.Bt_t14_ko.Visible = false;
				this.Bt_t14_ok.Enabled = false;
			}
			bool flag9 = !this.Bt_t16_ok.Enabled;
			if (flag9)
			{
				this.Bt_t16_ok.Visible = false;
				this.Bt_t16_ko.Enabled = false;
			}
			else
			{
				this.Bt_t16_ko.Visible = false;
				this.Bt_t16_ok.Enabled = false;
			}
			bool flag10 = !this.Bt_t17_ok.Enabled;
			if (flag10)
			{
				this.Bt_t17_ok.Visible = false;
				this.Bt_t17_ko.Enabled = false;
			}
			else
			{
				this.Bt_t17_ko.Visible = false;
				this.Bt_t17_ok.Enabled = false;
			}
			this.Ckb_Tamp.Enabled = false;
			this.Tb_t18hi.Enabled = false;
			this.Tb_t18hf.Enabled = false;
			this.Tb_t19hi.Enabled = false;
			this.Tb_t19hf.Enabled = false;
			this.Tb_t23hi.Enabled = false;
			this.Tb_t23hf.Enabled = false;
			this.Pb10.Enabled = false;
			this.Pb11.Enabled = false;
			bool flag11 = !this.Bt_t18_ok.Enabled;
			if (flag11)
			{
				this.Bt_t18_ok.Visible = false;
				this.Bt_t18_ko.Enabled = false;
			}
			else
			{
				this.Bt_t18_ko.Visible = false;
				this.Bt_t18_ok.Enabled = false;
			}
			bool flag12 = !this.Bt_t19_ok.Enabled;
			if (flag12)
			{
				this.Bt_t19_ok.Visible = false;
				this.Bt_t19_ko.Enabled = false;
			}
			else
			{
				this.Bt_t19_ko.Visible = false;
				this.Bt_t19_ok.Enabled = false;
			}
			bool flag13 = !this.Bt_t21_ok.Enabled;
			if (flag13)
			{
				this.Bt_t21_ok.Visible = false;
				this.Bt_t21_ko.Enabled = false;
			}
			else
			{
				this.Bt_t21_ko.Visible = false;
				this.Bt_t21_ok.Enabled = false;
			}
			bool flag14 = !this.Bt_t22_ok.Enabled;
			if (flag14)
			{
				this.Bt_t22_ok.Visible = false;
				this.Bt_t22_ko.Enabled = false;
			}
			else
			{
				this.Bt_t22_ko.Visible = false;
				this.Bt_t22_ok.Enabled = false;
			}
			bool flag15 = !this.Bt_t23_ok.Enabled;
			if (flag15)
			{
				this.Bt_t23_ok.Visible = false;
				this.Bt_t23_ko.Enabled = false;
			}
			else
			{
				this.Bt_t23_ko.Visible = false;
				this.Bt_t23_ok.Enabled = false;
			}
			bool flag16 = !this.Bt_t25_ok.Enabled;
			if (flag16)
			{
				this.Bt_t25_ok.Visible = false;
				this.Bt_t25_ko.Enabled = false;
			}
			else
			{
				this.Bt_t25_ko.Visible = false;
				this.Bt_t25_ok.Enabled = false;
			}
			bool flag17 = !this.Bt_t26_ok.Enabled;
			if (flag17)
			{
				this.Bt_t26_ok.Visible = false;
				this.Bt_t26_ko.Enabled = false;
			}
			else
			{
				this.Bt_t26_ko.Visible = false;
				this.Bt_t26_ok.Enabled = false;
			}
			bool flag18 = !this.Bt_t27_ok.Enabled;
			if (flag18)
			{
				this.Bt_t27_ok.Visible = false;
				this.Bt_t27_ko.Enabled = false;
			}
			else
			{
				this.Bt_t27_ko.Visible = false;
				this.Bt_t27_ok.Enabled = false;
			}
			bool flag19 = !this.Bt_t28_ok.Enabled;
			if (flag19)
			{
				this.Bt_t28_ok.Visible = false;
				this.Bt_t28_ko.Enabled = false;
			}
			else
			{
				this.Bt_t28_ko.Visible = false;
				this.Bt_t28_ok.Enabled = false;
			}
			bool flag20 = !this.Bt_t29_ok.Enabled;
			if (flag20)
			{
				this.Bt_t29_ok.Visible = false;
				this.Bt_t29_ko.Enabled = false;
			}
			else
			{
				this.Bt_t29_ko.Visible = false;
				this.Bt_t29_ok.Enabled = false;
			}
			bool flag21 = !this.Bt_t33_ok.Enabled;
			if (flag21)
			{
				this.Bt_t33_ok.Visible = false;
				this.Bt_t33_ko.Enabled = false;
			}
			else
			{
				this.Bt_t33_ko.Visible = false;
				this.Bt_t33_ok.Enabled = false;
			}
			bool flag22 = !this.Bt_t34_ok.Enabled;
			if (flag22)
			{
				this.Bt_t34_ok.Visible = false;
				this.Bt_t34_ko.Enabled = false;
			}
			else
			{
				this.Bt_t34_ko.Visible = false;
				this.Bt_t34_ok.Enabled = false;
			}
			bool flag23 = !this.Bt_t35_ok.Enabled;
			if (flag23)
			{
				this.Bt_t35_ok.Visible = false;
				this.Bt_t35_ko.Enabled = false;
			}
			else
			{
				this.Bt_t35_ko.Visible = false;
				this.Bt_t35_ok.Enabled = false;
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00034C98 File Offset: 0x00032E98
		public void Preencher_horas1(object sender, MouseEventArgs e)
		{
			string name = ((Button)sender).Name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 1629240391U)
			{
				if (num <= 313785984U)
				{
					if (num <= 204671510U)
					{
						if (num != 115298257U)
						{
							if (num == 204671510U)
							{
								if (Operators.CompareString(name, "Bt_t9_ok", false) == 0)
								{
									bool flag = this.bButton9Pushed;
									if (flag)
									{
										bool flag2 = e.Button == MouseButtons.Right;
										if (flag2)
										{
											this.Bt_t9_ko.Enabled = true;
										}
										else
										{
											this.Tb_t9hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
											this.bButton9Pushed = false;
											this.Bt_t9_ko.Enabled = false;
											this.estado_ok_ko_t9 = "1";
											this.Update_bd();
										}
									}
									else
									{
										bool flag3 = e.Button == MouseButtons.Right;
										if (flag3)
										{
											this.Bt_t9_ko.Enabled = true;
										}
										else
										{
											this.Tb_t9hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
											this.bButton9Pushed = true;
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
							bool flag4 = this.bButton6Pushed;
							if (flag4)
							{
								bool flag5 = e.Button == MouseButtons.Right;
								if (flag5)
								{
									this.Bt_t6_ok.Enabled = true;
								}
								else
								{
									this.Tb_t6hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton6Pushed = false;
									this.Bt_t6_ok.Enabled = false;
									this.estado_ok_ko_t6 = "0";
									this.Update_bd();
								}
							}
							else
							{
								bool flag6 = e.Button == MouseButtons.Right;
								if (flag6)
								{
									this.Bt_t6_ok.Enabled = true;
								}
								else
								{
									this.Tb_t6hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton6Pushed = true;
									this.Bt_t6_ok.Enabled = false;
									this.estado_ok_ko_t6 = "0";
									this.Update_bd();
								}
							}
						}
					}
					else if (num != 246087128U)
					{
						if (num != 297418292U)
						{
							if (num == 313785984U)
							{
								if (Operators.CompareString(name, "Bt_t14_ko", false) == 0)
								{
									bool flag7 = this.bButton14Pushed;
									if (flag7)
									{
										bool flag8 = e.Button == MouseButtons.Right;
										if (flag8)
										{
											this.Bt_t14_ok.Enabled = true;
										}
										else
										{
											this.Tb_t14hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
											this.bButton14Pushed = false;
											this.Bt_t14_ok.Enabled = false;
											this.estado_ok_ko_t14 = "0";
											this.Update_bd();
										}
									}
									else
									{
										bool flag9 = e.Button == MouseButtons.Right;
										if (flag9)
										{
											this.Bt_t14_ok.Enabled = true;
										}
										else
										{
											this.Tb_t14hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
											this.bButton14Pushed = true;
											this.Bt_t14_ok.Enabled = false;
											this.estado_ok_ko_t14 = "0";
											this.Update_bd();
										}
									}
								}
							}
						}
						else if (Operators.CompareString(name, "Bt_t10_ok", false) == 0)
						{
							bool flag10 = this.bButton10Pushed;
							if (flag10)
							{
								bool flag11 = e.Button == MouseButtons.Right;
								if (flag11)
								{
									this.Bt_t10_ko.Enabled = true;
								}
								else
								{
									this.Tb_t10hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton10Pushed = false;
									this.Bt_t10_ko.Enabled = false;
									this.estado_ok_ko_t10 = "1";
									this.Update_bd();
								}
							}
							else
							{
								bool flag12 = e.Button == MouseButtons.Right;
								if (flag12)
								{
									this.Bt_t10_ko.Enabled = true;
								}
								else
								{
									this.Tb_t10hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton10Pushed = true;
									this.Bt_t10_ko.Enabled = false;
									this.estado_ok_ko_t10 = "1";
									this.Update_bd();
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t14_ok", false) == 0)
					{
						bool flag13 = this.bButton14Pushed;
						if (flag13)
						{
							bool flag14 = e.Button == MouseButtons.Right;
							if (flag14)
							{
								this.Bt_t14_ko.Enabled = true;
							}
							else
							{
								this.Tb_t14hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton14Pushed = false;
								this.Bt_t14_ko.Enabled = false;
								this.estado_ok_ko_t14 = "1";
								this.Update_bd();
							}
						}
						else
						{
							bool flag15 = e.Button == MouseButtons.Right;
							if (flag15)
							{
								this.Bt_t14_ko.Enabled = true;
							}
							else
							{
								this.Tb_t14hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton14Pushed = true;
								this.Bt_t14_ko.Enabled = false;
								this.estado_ok_ko_t14 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (num <= 592048253U)
				{
					if (num != 584483209U)
					{
						if (num == 592048253U)
						{
							if (Operators.CompareString(name, "Bt_t11_ko", false) == 0)
							{
								bool flag16 = this.bButton11Pushed;
								if (flag16)
								{
									bool flag17 = e.Button == MouseButtons.Right;
									if (flag17)
									{
										this.Bt_t11_ok.Enabled = true;
									}
									else
									{
										this.Tb_t11hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton11Pushed = false;
										this.Bt_t11_ok.Enabled = false;
										this.estado_ok_ko_t11 = "0";
										this.Update_bd();
									}
								}
								else
								{
									bool flag18 = e.Button == MouseButtons.Right;
									if (flag18)
									{
										this.Bt_t11_ok.Enabled = true;
									}
									else
									{
										this.Tb_t11hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton11Pushed = true;
										this.Bt_t11_ok.Enabled = false;
										this.estado_ok_ko_t11 = "0";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t6_ok", false) == 0)
					{
						bool flag19 = this.bButton6Pushed;
						if (flag19)
						{
							bool flag20 = e.Button == MouseButtons.Right;
							if (flag20)
							{
								this.Bt_t6_ko.Enabled = true;
							}
							else
							{
								this.Tb_t6hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton6Pushed = false;
								this.Bt_t6_ko.Enabled = false;
								this.estado_ok_ko_t6 = "1";
								this.Update_bd();
							}
						}
						else
						{
							bool flag21 = e.Button == MouseButtons.Right;
							if (flag21)
							{
								this.Bt_t6_ko.Enabled = true;
							}
							else
							{
								this.Tb_t6hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton6Pushed = true;
								this.Bt_t6_ko.Enabled = false;
								this.estado_ok_ko_t6 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (num != 659850277U)
				{
					if (num != 1025834487U)
					{
						if (num == 1629240391U)
						{
							if (Operators.CompareString(name, "Bt_t13_ok", false) == 0)
							{
								bool flag22 = this.bButton13Pushed;
								if (flag22)
								{
									bool flag23 = e.Button == MouseButtons.Right;
									if (flag23)
									{
										this.Bt_t13_ko.Enabled = true;
									}
									else
									{
										this.Tb_t13hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton13Pushed = false;
										this.Bt_t13_ko.Enabled = false;
										this.estado_ok_ko_t13 = "1";
										this.Update_bd();
									}
								}
								else
								{
									bool flag24 = e.Button == MouseButtons.Right;
									if (flag24)
									{
										this.Bt_t13_ko.Enabled = true;
									}
									else
									{
										this.Tb_t13hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton13Pushed = true;
										this.Bt_t13_ko.Enabled = false;
										this.estado_ok_ko_t13 = "1";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t13_ko", false) == 0)
					{
						bool flag25 = this.bButton13Pushed;
						if (flag25)
						{
							bool flag26 = e.Button == MouseButtons.Right;
							if (flag26)
							{
								this.Bt_t13_ok.Enabled = true;
							}
							else
							{
								this.Tb_t13hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton13Pushed = false;
								this.Bt_t13_ok.Enabled = false;
								this.estado_ok_ko_t13 = "0";
								this.Update_bd();
							}
						}
						else
						{
							bool flag27 = e.Button == MouseButtons.Right;
							if (flag27)
							{
								this.Bt_t13_ok.Enabled = true;
							}
							else
							{
								this.Tb_t13hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton13Pushed = true;
								this.Bt_t13_ok.Enabled = false;
								this.estado_ok_ko_t13 = "0";
								this.Update_bd();
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t11_ok", false) == 0)
				{
					bool flag28 = this.bButton11Pushed;
					if (flag28)
					{
						bool flag29 = e.Button == MouseButtons.Right;
						if (flag29)
						{
							this.Bt_t11_ko.Enabled = true;
						}
						else
						{
							this.Tb_t11hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton11Pushed = false;
							this.Bt_t11_ko.Enabled = false;
							this.estado_ok_ko_t11 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag30 = e.Button == MouseButtons.Right;
						if (flag30)
						{
							this.Bt_t11_ko.Enabled = true;
						}
						else
						{
							this.Tb_t11hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton11Pushed = true;
							this.Bt_t11_ko.Enabled = false;
							this.estado_ok_ko_t11 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (num <= 2486231078U)
			{
				if (num <= 2038720523U)
				{
					if (num != 1694911551U)
					{
						if (num == 2038720523U)
						{
							if (Operators.CompareString(name, "Bt_t17_ok", false) == 0)
							{
								bool flag31 = this.bButton17Pushed;
								if (flag31)
								{
									bool flag32 = e.Button == MouseButtons.Right;
									if (flag32)
									{
										this.Bt_t17_ko.Enabled = true;
									}
									else
									{
										this.Tb_t17hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton17Pushed = false;
										this.Bt_t17_ko.Enabled = false;
										this.estado_ok_ko_t17 = "1";
										this.Update_bd();
									}
								}
								else
								{
									bool flag33 = e.Button == MouseButtons.Right;
									if (flag33)
									{
										this.Bt_t17_ko.Enabled = true;
									}
									else
									{
										this.Tb_t17hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton7Pushed = true;
										this.Bt_t17_ko.Enabled = false;
										this.estado_ok_ko_t17 = "1";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t8_ok", false) == 0)
					{
						bool flag34 = this.bButton8Pushed;
						if (flag34)
						{
							bool flag35 = e.Button == MouseButtons.Right;
							if (flag35)
							{
								this.Bt_t8_ko.Enabled = true;
							}
							else
							{
								this.Tb_t8hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton8Pushed = false;
								this.Bt_t8_ko.Enabled = false;
								this.estado_ok_ko_t8 = "1";
								this.Update_bd();
							}
						}
						else
						{
							bool flag36 = e.Button == MouseButtons.Right;
							if (flag36)
							{
								this.Bt_t8_ko.Enabled = true;
							}
							else
							{
								this.Tb_t8hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton8Pushed = true;
								this.Bt_t8_ko.Enabled = false;
								this.estado_ok_ko_t8 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (num != 2165376431U)
				{
					if (num != 2418532222U)
					{
						if (num == 2486231078U)
						{
							if (Operators.CompareString(name, "Bt_t12_ko", false) == 0)
							{
								bool flag37 = this.bButton12Pushed;
								if (flag37)
								{
									bool flag38 = e.Button == MouseButtons.Right;
									if (flag38)
									{
										this.Bt_t12_ok.Enabled = true;
									}
									else
									{
										this.Tb_t12hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton12Pushed = false;
										this.Bt_t12_ok.Enabled = false;
										this.estado_ok_ko_t12 = "0";
										this.Update_bd();
									}
								}
								else
								{
									bool flag39 = e.Button == MouseButtons.Right;
									if (flag39)
									{
										this.Bt_t12_ok.Enabled = true;
									}
									else
									{
										this.Tb_t12hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton12Pushed = true;
										this.Bt_t12_ok.Enabled = false;
										this.estado_ok_ko_t12 = "0";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t12_ok", false) == 0)
					{
						bool flag40 = this.bButton12Pushed;
						if (flag40)
						{
							bool flag41 = e.Button == MouseButtons.Right;
							if (flag41)
							{
								this.Bt_t12_ko.Enabled = true;
							}
							else
							{
								this.Tb_t12hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton12Pushed = false;
								this.Bt_t12_ko.Enabled = false;
								this.estado_ok_ko_t12 = "1";
								this.Update_bd();
							}
						}
						else
						{
							bool flag42 = e.Button == MouseButtons.Right;
							if (flag42)
							{
								this.Bt_t12_ko.Enabled = true;
							}
							else
							{
								this.Tb_t12hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton12Pushed = true;
								this.Bt_t12_ko.Enabled = false;
								this.estado_ok_ko_t12 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t8_ko", false) == 0)
				{
					bool flag43 = this.bButton8Pushed;
					if (flag43)
					{
						bool flag44 = e.Button == MouseButtons.Right;
						if (flag44)
						{
							this.Bt_t8_ok.Enabled = true;
						}
						else
						{
							this.Tb_t8hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton8Pushed = false;
							this.Bt_t8_ok.Enabled = false;
							this.estado_ok_ko_t8 = "0";
							this.Update_bd();
						}
					}
					else
					{
						bool flag45 = e.Button == MouseButtons.Right;
						if (flag45)
						{
							this.Bt_t8_ok.Enabled = true;
						}
						else
						{
							this.Tb_t8hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton8Pushed = true;
							this.Bt_t8_ok.Enabled = false;
							this.estado_ok_ko_t8 = "0";
							this.Update_bd();
						}
					}
				}
			}
			else if (num <= 3099605034U)
			{
				if (num != 2642023259U)
				{
					if (num == 3099605034U)
					{
						if (Operators.CompareString(name, "Bt_t16_ko", false) == 0)
						{
							bool flag46 = this.bButton16Pushed;
							if (flag46)
							{
								bool flag47 = e.Button == MouseButtons.Right;
								if (flag47)
								{
									this.Bt_t16_ok.Enabled = true;
								}
								else
								{
									this.Tb_t16hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton16Pushed = false;
									this.Bt_t16_ok.Enabled = false;
									this.estado_ok_ko_t16 = "0";
									this.Update_bd();
								}
							}
							else
							{
								bool flag48 = e.Button == MouseButtons.Right;
								if (flag48)
								{
									this.Bt_t16_ok.Enabled = true;
								}
								else
								{
									this.Tb_t16hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton16Pushed = true;
									this.Bt_t16_ok.Enabled = false;
									this.estado_ok_ko_t16 = "0";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t17_ko", false) == 0)
				{
					bool flag49 = this.bButton17Pushed;
					if (flag49)
					{
						bool flag50 = e.Button == MouseButtons.Right;
						if (flag50)
						{
							this.Bt_t17_ok.Enabled = true;
						}
						else
						{
							this.Tb_t17hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton17Pushed = false;
							this.Bt_t17_ok.Enabled = false;
							this.estado_ok_ko_t17 = "0";
							this.Update_bd();
						}
					}
					else
					{
						bool flag51 = e.Button == MouseButtons.Right;
						if (flag51)
						{
							this.Bt_t17_ok.Enabled = true;
						}
						else
						{
							this.Tb_t17hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton17Pushed = true;
							this.Bt_t17_ok.Enabled = false;
							this.estado_ok_ko_t17 = "0";
							this.Update_bd();
						}
					}
				}
			}
			else if (num != 3167303890U)
			{
				if (num != 3987699756U)
				{
					if (num == 4030557022U)
					{
						if (Operators.CompareString(name, "Bt_t9_ko", false) == 0)
						{
							bool flag52 = this.bButton9Pushed;
							if (flag52)
							{
								bool flag53 = e.Button == MouseButtons.Right;
								if (flag53)
								{
									this.Bt_t9_ok.Enabled = true;
								}
								else
								{
									this.Tb_t9hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton9Pushed = false;
									this.Bt_t9_ok.Enabled = false;
									this.estado_ok_ko_t9 = "0";
									this.Update_bd();
								}
							}
							else
							{
								bool flag54 = e.Button == MouseButtons.Right;
								if (flag54)
								{
									this.Bt_t9_ok.Enabled = true;
								}
								else
								{
									this.Tb_t9hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton9Pushed = true;
									this.Bt_t9_ok.Enabled = false;
									this.estado_ok_ko_t9 = "0";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t10_ko", false) == 0)
				{
					bool flag55 = this.bButton10Pushed;
					if (flag55)
					{
						bool flag56 = e.Button == MouseButtons.Right;
						if (flag56)
						{
							this.Bt_t10_ok.Enabled = true;
						}
						else
						{
							this.Tb_t10hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton10Pushed = false;
							this.Bt_t10_ok.Enabled = false;
							this.estado_ok_ko_t10 = "0";
							this.Update_bd();
						}
					}
					else
					{
						bool flag57 = e.Button == MouseButtons.Right;
						if (flag57)
						{
							this.Bt_t10_ok.Enabled = true;
						}
						else
						{
							this.Tb_t10hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton10Pushed = true;
							this.Bt_t10_ok.Enabled = false;
							this.estado_ok_ko_t10 = "0";
							this.Update_bd();
						}
					}
				}
			}
			else if (Operators.CompareString(name, "Bt_t16_ok", false) == 0)
			{
				bool flag58 = this.bButton16Pushed;
				if (flag58)
				{
					bool flag59 = e.Button == MouseButtons.Right;
					if (flag59)
					{
						this.Bt_t16_ko.Enabled = true;
					}
					else
					{
						this.Tb_t16hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
						this.bButton16Pushed = false;
						this.Bt_t16_ko.Enabled = false;
						this.estado_ok_ko_t16 = "1";
						this.Update_bd();
					}
				}
				else
				{
					bool flag60 = e.Button == MouseButtons.Right;
					if (flag60)
					{
						this.Bt_t16_ko.Enabled = true;
					}
					else
					{
						this.Tb_t16hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
						this.bButton16Pushed = true;
						this.Bt_t16_ko.Enabled = false;
						this.estado_ok_ko_t16 = "1";
						this.Update_bd();
					}
				}
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000369EC File Offset: 0x00034BEC
		public void Preencher_horas2(object sender, MouseEventArgs e)
		{
			string name = ((Button)sender).Name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 2160384208U)
			{
				if (num <= 2063954490U)
				{
					if (num != 48071276U)
					{
						if (num == 2063954490U)
						{
							if (Operators.CompareString(name, "Bt_t23_ko", false) == 0)
							{
								bool flag = this.bButton23Pushed;
								if (flag)
								{
									bool flag2 = e.Button == MouseButtons.Right;
									if (flag2)
									{
										this.Bt_t23_ok.Enabled = true;
									}
									else
									{
										this.Tb_t23hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton23Pushed = false;
										this.Bt_t23_ok.Enabled = false;
										this.estado_ok_ko_t23 = "0";
										this.Update_bd();
									}
								}
								else
								{
									bool flag3 = e.Button == MouseButtons.Right;
									if (flag3)
									{
										this.Bt_t23_ok.Enabled = true;
									}
									else
									{
										this.Tb_t23hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
										this.bButton23Pushed = true;
										this.Bt_t23_ok.Enabled = false;
										this.estado_ok_ko_t23 = "0";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t18_ok", false) == 0)
					{
						bool flag4 = this.bButton18Pushed;
						if (flag4)
						{
							bool flag5 = e.Button == MouseButtons.Right;
							if (flag5)
							{
								this.Bt_t18_ko.Enabled = true;
							}
							else
							{
								this.Tb_t18hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton18Pushed = false;
								this.Bt_t18_ko.Enabled = false;
								this.estado_ok_ko_t18 = "1";
								this.Update_bd();
							}
						}
						else
						{
							bool flag6 = e.Button == MouseButtons.Right;
							if (flag6)
							{
								this.Bt_t18_ko.Enabled = true;
							}
							else
							{
								this.Tb_t18hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton18Pushed = true;
								this.Bt_t18_ko.Enabled = false;
								this.estado_ok_ko_t18 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (num != 2092582184U)
				{
					if (num != 2131756514U)
					{
						if (num == 2160384208U)
						{
							if (Operators.CompareString(name, "Bt_t21_ko", false) == 0)
							{
								bool flag7 = this.bButton21Pushed;
								if (flag7)
								{
									bool flag8 = e.Button == MouseButtons.Right;
									if (flag8)
									{
										this.Bt_t21_ok.Enabled = true;
									}
									else
									{
										this.bButton21Pushed = false;
										this.Bt_t21_ok.Enabled = false;
										this.estado_ok_ko_t21 = "0";
										this.Update_bd();
									}
								}
								else
								{
									bool flag9 = e.Button == MouseButtons.Right;
									if (flag9)
									{
										this.Bt_t21_ok.Enabled = true;
									}
									else
									{
										this.bButton21Pushed = true;
										this.Bt_t21_ok.Enabled = false;
										this.estado_ok_ko_t21 = "0";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t23_ok", false) == 0)
					{
						bool flag10 = this.bButton23Pushed;
						if (flag10)
						{
							bool flag11 = e.Button == MouseButtons.Right;
							if (flag11)
							{
								this.Bt_t23_ko.Enabled = true;
							}
							else
							{
								this.Tb_t23hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton23Pushed = false;
								this.Bt_t23_ko.Enabled = false;
								this.estado_ok_ko_t23 = "1";
								this.Update_bd();
							}
						}
						else
						{
							bool flag12 = e.Button == MouseButtons.Right;
							if (flag12)
							{
								this.Bt_t23_ko.Enabled = true;
							}
							else
							{
								this.Tb_t23hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
								this.bButton23Pushed = true;
								this.Bt_t23_ko.Enabled = false;
								this.estado_ok_ko_t23 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t21_ok", false) == 0)
				{
					bool flag13 = this.bButton21Pushed;
					if (flag13)
					{
						bool flag14 = e.Button == MouseButtons.Right;
						if (flag14)
						{
							this.Bt_t21_ko.Enabled = true;
						}
						else
						{
							this.bButton21Pushed = false;
							this.Bt_t21_ko.Enabled = false;
							this.estado_ok_ko_t21 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag15 = e.Button == MouseButtons.Right;
						if (flag15)
						{
							this.Bt_t21_ko.Enabled = true;
						}
						else
						{
							this.bButton21Pushed = true;
							this.Bt_t21_ko.Enabled = false;
							this.estado_ok_ko_t21 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (num <= 3373277163U)
			{
				if (num != 3343453277U)
				{
					if (num == 3373277163U)
					{
						if (Operators.CompareString(name, "Bt_t22_ko", false) == 0)
						{
							bool flag16 = this.bButton22Pushed;
							if (flag16)
							{
								bool flag17 = e.Button == MouseButtons.Right;
								if (flag17)
								{
									this.Bt_t22_ok.Enabled = true;
								}
								else
								{
									this.bButton22Pushed = false;
									this.Bt_t22_ok.Enabled = false;
									this.estado_ok_ko_t22 = "0";
									this.Update_bd();
								}
							}
							else
							{
								bool flag18 = e.Button == MouseButtons.Right;
								if (flag18)
								{
									this.Bt_t22_ok.Enabled = true;
								}
								else
								{
									this.bButton22Pushed = true;
									this.Bt_t22_ok.Enabled = false;
									this.estado_ok_ko_t22 = "0";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t19_ok", false) == 0)
				{
					bool flag19 = this.bButton19Pushed;
					if (flag19)
					{
						bool flag20 = e.Button == MouseButtons.Right;
						if (flag20)
						{
							this.Bt_t19_ko.Enabled = true;
						}
						else
						{
							this.Tb_t19hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton19Pushed = false;
							this.Bt_t19_ko.Enabled = false;
							this.estado_ok_ko_t19 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag21 = e.Button == MouseButtons.Right;
						if (flag21)
						{
							this.Bt_t19_ko.Enabled = true;
						}
						else
						{
							this.Tb_t19hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
							this.bButton19Pushed = true;
							this.Bt_t19_ko.Enabled = false;
							this.estado_ok_ko_t19 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (num != 3812535061U)
			{
				if (num != 3843638875U)
				{
					if (num == 4275236548U)
					{
						if (Operators.CompareString(name, "Bt_t18_ko", false) == 0)
						{
							bool flag22 = this.bButton18Pushed;
							if (flag22)
							{
								bool flag23 = e.Button == MouseButtons.Right;
								if (flag23)
								{
									this.Bt_t18_ok.Enabled = true;
								}
								else
								{
									this.Tb_t18hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton18Pushed = false;
									this.Bt_t18_ok.Enabled = false;
									this.estado_ok_ko_t18 = "0";
									this.Update_bd();
								}
							}
							else
							{
								bool flag24 = e.Button == MouseButtons.Right;
								if (flag24)
								{
									this.Bt_t18_ok.Enabled = true;
								}
								else
								{
									this.Tb_t18hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
									this.bButton18Pushed = true;
									this.Bt_t18_ok.Enabled = false;
									this.estado_ok_ko_t18 = "0";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t22_ok", false) == 0)
				{
					bool flag25 = this.bButton22Pushed;
					if (flag25)
					{
						bool flag26 = e.Button == MouseButtons.Right;
						if (flag26)
						{
							this.Bt_t22_ko.Enabled = true;
						}
						else
						{
							this.bButton22Pushed = false;
							this.Bt_t22_ko.Enabled = false;
							this.estado_ok_ko_t22 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag27 = e.Button == MouseButtons.Right;
						if (flag27)
						{
							this.Bt_t22_ko.Enabled = true;
						}
						else
						{
							this.bButton22Pushed = true;
							this.Bt_t22_ko.Enabled = false;
							this.estado_ok_ko_t22 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (Operators.CompareString(name, "Bt_t19_ko", false) == 0)
			{
				bool flag28 = this.bButton19Pushed;
				if (flag28)
				{
					bool flag29 = e.Button == MouseButtons.Right;
					if (flag29)
					{
						this.Bt_t19_ok.Enabled = true;
					}
					else
					{
						this.Tb_t19hi.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
						this.bButton19Pushed = false;
						this.Bt_t19_ok.Enabled = false;
						this.estado_ok_ko_t19 = "0";
						this.Update_bd();
					}
				}
				else
				{
					bool flag30 = e.Button == MouseButtons.Right;
					if (flag30)
					{
						this.Bt_t19_ok.Enabled = true;
					}
					else
					{
						this.Tb_t19hf.Text = DateAndTime.Now.Hour.ToString("D2") + ":" + DateAndTime.Now.Minute.ToString("D2");
						this.bButton19Pushed = true;
						this.Bt_t19_ok.Enabled = false;
						this.estado_ok_ko_t19 = "0";
						this.Update_bd();
					}
				}
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00037610 File Offset: 0x00035810
		public void Preencher_horas3(object sender, MouseEventArgs e)
		{
			string name = ((Button)sender).Name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 2027379012U)
			{
				if (num <= 911451897U)
				{
					if (num != 843649873U)
					{
						if (num == 911451897U)
						{
							if (Operators.CompareString(name, "Bt_t28_ko", false) == 0)
							{
								bool flag = this.bButton28Pushed;
								if (flag)
								{
									bool flag2 = e.Button == MouseButtons.Right;
									if (flag2)
									{
										this.Bt_t28_ok.Enabled = true;
									}
									else
									{
										this.bButton28Pushed = false;
										this.Bt_t28_ok.Enabled = false;
										this.estado_ok_ko_t28 = "0";
										this.Update_bd();
									}
								}
								else
								{
									bool flag3 = e.Button == MouseButtons.Right;
									if (flag3)
									{
										this.Bt_t28_ok.Enabled = true;
									}
									else
									{
										this.bButton28Pushed = true;
										this.Bt_t28_ok.Enabled = false;
										this.estado_ok_ko_t28 = "0";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t28_ok", false) == 0)
					{
						bool flag4 = this.bButton28Pushed;
						if (flag4)
						{
							bool flag5 = e.Button == MouseButtons.Right;
							if (flag5)
							{
								this.Bt_t28_ko.Enabled = true;
							}
							else
							{
								this.bButton28Pushed = false;
								this.Bt_t28_ko.Enabled = false;
								this.estado_ok_ko_t28 = "1";
								this.Update_bd();
							}
						}
						else
						{
							bool flag6 = e.Button == MouseButtons.Right;
							if (flag6)
							{
								this.Bt_t28_ko.Enabled = true;
							}
							else
							{
								this.bButton28Pushed = true;
								this.Bt_t28_ko.Enabled = false;
								this.estado_ok_ko_t28 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else if (num != 916950670U)
				{
					if (num != 984649526U)
					{
						if (num == 2027379012U)
						{
							if (Operators.CompareString(name, "Bt_t25_ok", false) == 0)
							{
								bool flag7 = this.bButton25Pushed;
								if (flag7)
								{
									bool flag8 = e.Button == MouseButtons.Right;
									if (flag8)
									{
										this.Bt_t25_ko.Enabled = true;
									}
									else
									{
										this.bButton25Pushed = false;
										this.Bt_t25_ko.Enabled = false;
										this.estado_ok_ko_t25 = "1";
										this.Update_bd();
									}
								}
								else
								{
									bool flag9 = e.Button == MouseButtons.Right;
									if (flag9)
									{
										this.Bt_t25_ko.Enabled = true;
									}
									else
									{
										this.bButton25Pushed = true;
										this.Bt_t25_ko.Enabled = false;
										this.estado_ok_ko_t25 = "1";
										this.Update_bd();
									}
								}
							}
						}
					}
					else if (Operators.CompareString(name, "Bt_t27_ko", false) == 0)
					{
						bool flag10 = this.bButton27Pushed;
						if (flag10)
						{
							bool flag11 = e.Button == MouseButtons.Right;
							if (flag11)
							{
								this.Bt_t27_ok.Enabled = true;
							}
							else
							{
								this.bButton27Pushed = false;
								this.Bt_t27_ok.Enabled = false;
								this.estado_ok_ko_t27 = "0";
								this.Update_bd();
							}
						}
						else
						{
							bool flag12 = e.Button == MouseButtons.Right;
							if (flag12)
							{
								this.Bt_t27_ok.Enabled = true;
							}
							else
							{
								this.bButton27Pushed = true;
								this.Bt_t27_ok.Enabled = false;
								this.estado_ok_ko_t27 = "0";
								this.Update_bd();
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t27_ok", false) == 0)
				{
					bool flag13 = this.bButton27Pushed;
					if (flag13)
					{
						bool flag14 = e.Button == MouseButtons.Right;
						if (flag14)
						{
							this.Bt_t27_ko.Enabled = true;
						}
						else
						{
							this.bButton27Pushed = false;
							this.Bt_t27_ko.Enabled = false;
							this.estado_ok_ko_t27 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag15 = e.Button == MouseButtons.Right;
						if (flag15)
						{
							this.Bt_t27_ko.Enabled = true;
						}
						else
						{
							this.bButton27Pushed = true;
							this.Bt_t27_ko.Enabled = false;
							this.estado_ok_ko_t27 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (num <= 2496460796U)
			{
				if (num != 2401967831U)
				{
					if (num == 2496460796U)
					{
						if (Operators.CompareString(name, "Bt_t25_ko", false) == 0)
						{
							bool flag16 = this.bButton25Pushed;
							if (flag16)
							{
								bool flag17 = e.Button == MouseButtons.Right;
								if (flag17)
								{
									this.Bt_t25_ok.Enabled = true;
								}
								else
								{
									this.bButton25Pushed = false;
									this.Bt_t25_ok.Enabled = false;
									this.estado_ok_ko_t25 = "0";
									this.Update_bd();
								}
							}
							else
							{
								bool flag18 = e.Button == MouseButtons.Right;
								if (flag18)
								{
									this.Bt_t25_ok.Enabled = true;
								}
								else
								{
									this.bButton25Pushed = true;
									this.Bt_t25_ok.Enabled = false;
									this.estado_ok_ko_t25 = "0";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t26_ok", false) == 0)
				{
					bool flag19 = this.bButton26Pushed;
					if (flag19)
					{
						bool flag20 = e.Button == MouseButtons.Right;
						if (flag20)
						{
							this.Bt_t26_ko.Enabled = true;
						}
						else
						{
							this.bButton26Pushed = false;
							this.Bt_t26_ko.Enabled = false;
							this.estado_ok_ko_t26 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag21 = e.Button == MouseButtons.Right;
						if (flag21)
						{
							this.Bt_t26_ko.Enabled = true;
						}
						else
						{
							this.bButton26Pushed = true;
							this.Bt_t26_ko.Enabled = false;
							this.estado_ok_ko_t26 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (num != 2872432711U)
			{
				if (num != 3250937152U)
				{
					if (num == 3855519816U)
					{
						if (Operators.CompareString(name, "Bt_t29_ko", false) == 0)
						{
							bool flag22 = this.bButton29Pushed;
							if (flag22)
							{
								bool flag23 = e.Button == MouseButtons.Right;
								if (flag23)
								{
									this.Bt_t29_ok.Enabled = true;
								}
								else
								{
									this.bButton29Pushed = false;
									this.Bt_t29_ok.Enabled = false;
									this.estado_ok_ko_t29 = "0";
									this.Update_bd();
								}
							}
							else
							{
								bool flag24 = e.Button == MouseButtons.Right;
								if (flag24)
								{
									this.Bt_t29_ok.Enabled = true;
								}
								else
								{
									this.bButton29Pushed = true;
									this.Bt_t29_ok.Enabled = false;
									this.estado_ok_ko_t29 = "0";
									this.Update_bd();
								}
							}
						}
					}
				}
				else if (Operators.CompareString(name, "Bt_t29_ok", false) == 0)
				{
					bool flag25 = this.bButton29Pushed;
					if (flag25)
					{
						bool flag26 = e.Button == MouseButtons.Right;
						if (flag26)
						{
							this.Bt_t29_ko.Enabled = true;
						}
						else
						{
							this.bButton29Pushed = false;
							this.Bt_t29_ko.Enabled = false;
							this.estado_ok_ko_t29 = "1";
							this.Update_bd();
						}
					}
					else
					{
						bool flag27 = e.Button == MouseButtons.Right;
						if (flag27)
						{
							this.Bt_t29_ko.Enabled = true;
						}
						else
						{
							this.bButton29Pushed = true;
							this.Bt_t29_ko.Enabled = false;
							this.estado_ok_ko_t29 = "1";
							this.Update_bd();
						}
					}
				}
			}
			else if (Operators.CompareString(name, "Bt_t26_ko", false) == 0)
			{
				bool flag28 = this.bButton26Pushed;
				if (flag28)
				{
					bool flag29 = e.Button == MouseButtons.Right;
					if (flag29)
					{
						this.Bt_t26_ok.Enabled = true;
					}
					else
					{
						this.bButton26Pushed = false;
						this.Bt_t26_ok.Enabled = false;
						this.estado_ok_ko_t26 = "0";
						this.Update_bd();
					}
				}
				else
				{
					bool flag30 = e.Button == MouseButtons.Right;
					if (flag30)
					{
						this.Bt_t26_ok.Enabled = true;
					}
					else
					{
						this.bButton26Pushed = true;
						this.Bt_t26_ok.Enabled = false;
						this.estado_ok_ko_t26 = "0";
						this.Update_bd();
					}
				}
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00037E64 File Offset: 0x00036064
		public void Preencher_horas4(object sender, MouseEventArgs e)
		{
			string name = ((Button)sender).Name;
			if (Operators.CompareString(name, "Bt_t33_ok", false) != 0)
			{
				if (Operators.CompareString(name, "Bt_t33_ko", false) != 0)
				{
					if (Operators.CompareString(name, "Bt_t34_ok", false) != 0)
					{
						if (Operators.CompareString(name, "Bt_t34_ko", false) != 0)
						{
							if (Operators.CompareString(name, "Bt_t35_ok", false) != 0)
							{
								if (Operators.CompareString(name, "Bt_t35_ko", false) == 0)
								{
									bool flag = this.bButton35Pushed;
									if (flag)
									{
										bool flag2 = e.Button == MouseButtons.Right;
										if (flag2)
										{
											this.Bt_t35_ok.Enabled = true;
										}
										else
										{
											this.bButton35Pushed = false;
											this.Bt_t35_ok.Enabled = false;
											this.estado_ok_ko_t35 = "0";
											this.Update_bd();
										}
									}
									else
									{
										bool flag3 = e.Button == MouseButtons.Right;
										if (flag3)
										{
											this.Bt_t35_ok.Enabled = true;
										}
										else
										{
											this.bButton35Pushed = true;
											this.Bt_t35_ok.Enabled = false;
											this.estado_ok_ko_t35 = "0";
											this.Update_bd();
										}
									}
								}
							}
							else
							{
								bool flag4 = this.bButton35Pushed;
								if (flag4)
								{
									bool flag5 = e.Button == MouseButtons.Right;
									if (flag5)
									{
										this.Bt_t35_ko.Enabled = true;
									}
									else
									{
										this.bButton35Pushed = false;
										this.Bt_t35_ko.Enabled = false;
										this.estado_ok_ko_t35 = "1";
										this.Update_bd();
									}
								}
								else
								{
									bool flag6 = e.Button == MouseButtons.Right;
									if (flag6)
									{
										this.Bt_t35_ko.Enabled = true;
									}
									else
									{
										this.bButton35Pushed = true;
										this.Bt_t35_ko.Enabled = false;
										this.estado_ok_ko_t35 = "1";
										this.Update_bd();
									}
								}
							}
						}
						else
						{
							bool flag7 = this.bButton34Pushed;
							if (flag7)
							{
								bool flag8 = e.Button == MouseButtons.Right;
								if (flag8)
								{
									this.Bt_t34_ok.Enabled = true;
								}
								else
								{
									this.bButton34Pushed = false;
									this.Bt_t34_ok.Enabled = false;
									this.estado_ok_ko_t34 = "0";
									this.Update_bd();
								}
							}
							else
							{
								bool flag9 = e.Button == MouseButtons.Right;
								if (flag9)
								{
									this.Bt_t34_ok.Enabled = true;
								}
								else
								{
									this.bButton34Pushed = true;
									this.Bt_t34_ok.Enabled = false;
									this.estado_ok_ko_t34 = "0";
									this.Update_bd();
								}
							}
						}
					}
					else
					{
						bool flag10 = this.bButton34Pushed;
						if (flag10)
						{
							bool flag11 = e.Button == MouseButtons.Right;
							if (flag11)
							{
								this.Bt_t34_ko.Enabled = true;
							}
							else
							{
								this.bButton34Pushed = false;
								this.Bt_t34_ko.Enabled = false;
								this.estado_ok_ko_t34 = "1";
								this.Update_bd();
							}
						}
						else
						{
							bool flag12 = e.Button == MouseButtons.Right;
							if (flag12)
							{
								this.Bt_t34_ko.Enabled = true;
							}
							else
							{
								this.bButton34Pushed = true;
								this.Bt_t34_ko.Enabled = false;
								this.estado_ok_ko_t34 = "1";
								this.Update_bd();
							}
						}
					}
				}
				else
				{
					bool flag13 = this.bButton33Pushed;
					if (flag13)
					{
						bool flag14 = e.Button == MouseButtons.Right;
						if (flag14)
						{
							this.Bt_t33_ok.Enabled = true;
						}
						else
						{
							this.bButton33Pushed = false;
							this.Bt_t33_ok.Enabled = false;
							this.estado_ok_ko_t33 = "0";
							this.Update_bd();
						}
					}
					else
					{
						bool flag15 = e.Button == MouseButtons.Right;
						if (flag15)
						{
							this.Bt_t33_ok.Enabled = true;
						}
						else
						{
							this.bButton33Pushed = true;
							this.Bt_t33_ok.Enabled = false;
							this.estado_ok_ko_t33 = "0";
							this.Update_bd();
						}
					}
				}
			}
			else
			{
				bool flag16 = this.bButton33Pushed;
				if (flag16)
				{
					bool flag17 = e.Button == MouseButtons.Right;
					if (flag17)
					{
						this.Bt_t33_ko.Enabled = true;
					}
					else
					{
						this.bButton33Pushed = false;
						this.Bt_t33_ko.Enabled = false;
						this.estado_ok_ko_t33 = "1";
						this.Update_bd();
					}
				}
				else
				{
					bool flag18 = e.Button == MouseButtons.Right;
					if (flag18)
					{
						this.Bt_t33_ko.Enabled = true;
					}
					else
					{
						this.bButton33Pushed = true;
						this.Bt_t33_ko.Enabled = false;
						this.estado_ok_ko_t33 = "1";
						this.Update_bd();
					}
				}
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x000382F0 File Offset: 0x000364F0
		private void Update_bd()
		{
			DataSet ds = new DataSet();
			string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idfolhas_trat_n from folhas_trat_n where idfolhas_trat_n='", this.idfolhas_trat_n), "'"));
			ds = acesso_bd.obter_dados(sql, "folhas_trat_n");
			string id_folhas_trat_n = ds.Tables[0].Rows[0][0].ToString();
			bool flag = this.TabControl1.SelectedIndex == 0;
			if (flag)
			{
				bool flag2 = Operators.CompareString(this.ver, "0", false) == 0;
				if (flag2)
				{
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set editado_por_atu='", this.atu_login), "', horas_inic_t6='"), this.Tb_t6hi.Text), "', horas_fim_t6='"), this.Tb_t6hf.Text), "', horas_t6_ok_ko=b'"), this.estado_ok_ko_t6), "',  horas_inic_t8='"), this.Tb_t8hi.Text), "', horas_fim_t8='"), this.Tb_t8hf.Text), "', horas_t8_ok_ko=b'"), this.estado_ok_ko_t8), "', horas_inic_t9='"), this.Tb_t9hi.Text), "', horas_fim_t9='"), this.Tb_t9hf.Text), "', horas_t9_ok_ko=b'"), this.estado_ok_ko_t9), "', horas_inic_t10='"), this.Tb_t10hi.Text), "', horas_fim_t10='"), this.Tb_t10hf.Text), "', horas_t10_ok_ko=b'"), this.estado_ok_ko_t10), "', horas_inic_t11='"), this.Tb_t11hi.Text), "', horas_fim_t11='"), this.Tb_t11hf.Text), "', horas_t11_ok_ko=b'"), this.estado_ok_ko_t11), "', horas_inic_t12='"), this.Tb_t12hi.Text), "', horas_fim_t12='"), this.Tb_t12hf.Text), "', horas_t12_ok_ko=b'"), this.estado_ok_ko_t12), "', horas_inic_t13='"), this.Tb_t13hi.Text), "', horas_fim_t13='"), this.Tb_t13hf.Text), "', horas_t13_ok_ko=b'"), this.estado_ok_ko_t13), "', horas_inic_t14='"), this.Tb_t14hi.Text), "', horas_fim_t14='"), this.Tb_t14hf.Text), "', horas_t14_ok_ko=b'"), this.estado_ok_ko_t14), "', horas_inic_t16='"), this.Tb_t16hi.Text), "', horas_fim_t16='"), this.Tb_t16hf.Text), "', horas_t16_ok_ko=b'"), this.estado_ok_ko_t16), "', horas_inic_t17='"), this.Tb_t17hi.Text), "', horas_fim_t17='"), this.Tb_t17hf.Text), "', horas_t17_ok_ko=b'"), this.estado_ok_ko_t17), "', data_hora_edi=LOCALTIME() where idfolhas_trat_n='"), id_folhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_n");
				}
				else
				{
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set atu='", this.atu_login), "', dia_semana='"), this.Lb_diasemana.Text), "', data_dia='"), this.Lb_datadodia.Text), "', dia_ano='"), this.Lb_dia_ano.Text), "', dia_sem='"), this.dia_sem), "', horas_inic_t6='"), this.Tb_t6hi.Text), "', horas_fim_t6='"), this.Tb_t6hf.Text), "', horas_t6_ok_ko=b'"), this.estado_ok_ko_t6), "',  horas_inic_t8='"), this.Tb_t8hi.Text), "', horas_fim_t8='"), this.Tb_t8hf.Text), "', horas_t8_ok_ko=b'"), this.estado_ok_ko_t8), "', horas_inic_t9='"), this.Tb_t9hi.Text), "', horas_fim_t9='"), this.Tb_t9hf.Text), "', horas_t9_ok_ko=b'"), this.estado_ok_ko_t9), "', horas_inic_t10='"), this.Tb_t10hi.Text), "', horas_fim_t10='"), this.Tb_t10hf.Text), "', horas_t10_ok_ko=b'"), this.estado_ok_ko_t10), "', horas_inic_t11='"), this.Tb_t11hi.Text), "', horas_fim_t11='"), this.Tb_t11hf.Text), "', horas_t11_ok_ko=b'"), this.estado_ok_ko_t11), "', horas_inic_t12='"), this.Tb_t12hi.Text), "', horas_fim_t12='"), this.Tb_t12hf.Text), "', horas_t12_ok_ko=b'"), this.estado_ok_ko_t12), "', horas_inic_t13='"), this.Tb_t13hi.Text), "', horas_fim_t13='"), this.Tb_t13hf.Text), "', horas_t13_ok_ko=b'"), this.estado_ok_ko_t13), "', horas_inic_t14='"), this.Tb_t14hi.Text), "', horas_fim_t14='"), this.Tb_t14hf.Text), "', horas_t14_ok_ko=b'"), this.estado_ok_ko_t14), "', horas_inic_t16='"), this.Tb_t16hi.Text), "', horas_fim_t16='"), this.Tb_t16hf.Text), "', horas_t16_ok_ko=b'"), this.estado_ok_ko_t16), "', horas_inic_t17='"), this.Tb_t17hi.Text), "', horas_fim_t17='"), this.Tb_t17hf.Text), "', horas_t17_ok_ko=b'"), this.estado_ok_ko_t17), "', data_hora_cri=LOCALTIME() where idfolhas_trat_n='"), id_folhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_n");
				}
			}
			bool flag3 = this.TabControl1.SelectedIndex == 1;
			if (flag3)
			{
				bool flag4 = Operators.CompareString(this.ver, "0", false) == 0;
				if (flag4)
				{
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set editado_por_atu='", this.atu_login), "', horas_inic_t18='"), this.Tb_t18hi.Text), "', horas_fim_t18='"), this.Tb_t18hf.Text), "', horas_t18_ok_ko=b'"), this.estado_ok_ko_t18), "', horas_inic_t19='"), this.Tb_t19hi.Text), "', horas_fim_t19='"), this.Tb_t19hf.Text), "', horas_t19_ok_ko=b'"), this.estado_ok_ko_t19), "', horas_t20=CURTIME(), horas_t20_ok_ko=b'"), this.estado_ok_ko_t20), "', horas_t21=CURTIME(), horas_t21_ok_ko=b'"), this.estado_ok_ko_t21), "', horas_t22=CURTIME(), horas_t22_ok_ko=b'"), this.estado_ok_ko_t22), "', horas_inic_t23='"), this.Tb_t23hi.Text), "', horas_fim_t23='"), this.Tb_t23hf.Text), "', horas_t23_ok_ko=b'"), this.estado_ok_ko_t23), "', data_hora_edi=LOCALTIME() where idfolhas_trat_n='"), id_folhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_n");
				}
				else
				{
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set atu='", this.atu_login), "', dia_semana='"), this.Lb_diasemana.Text), "', data_dia='"), this.Lb_datadodia.Text), "', dia_ano='"), this.Lb_dia_ano.Text), "', dia_sem='"), this.dia_sem), "', horas_inic_t18='"), this.Tb_t18hi.Text), "', horas_fim_t18='"), this.Tb_t18hf.Text), "', horas_t18_ok_ko=b'"), this.estado_ok_ko_t18), "', horas_inic_t19='"), this.Tb_t19hi.Text), "', horas_fim_t19='"), this.Tb_t19hf.Text), "', horas_t19_ok_ko=b'"), this.estado_ok_ko_t19), "', horas_t20=CURTIME(), horas_t20_ok_ko=b'"), this.estado_ok_ko_t20), "', horas_t21=CURTIME(), horas_t21_ok_ko=b'"), this.estado_ok_ko_t21), "', horas_t22=CURTIME(), horas_t22_ok_ko=b'"), this.estado_ok_ko_t22), "', horas_inic_t23='"), this.Tb_t23hi.Text), "', horas_fim_t23='"), this.Tb_t23hf.Text), "', horas_t23_ok_ko=b'"), this.estado_ok_ko_t23), "', data_hora_cri=LOCALTIME() where idfolhas_trat_n='"), id_folhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_n");
				}
			}
			bool flag5 = this.TabControl1.SelectedIndex == 2;
			if (flag5)
			{
				bool flag6 = Operators.CompareString(this.ver, "0", false) == 0;
				if (flag6)
				{
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set editado_por_atu='", this.atu_login), "', horas_t24=CURTIME() , horas_t24_ok_ko=b'"), this.estado_ok_ko_t24), "', horas_t25=CURTIME(), horas_t25_ok_ko=b'"), this.estado_ok_ko_t25), "', horas_t26=CURTIME(), horas_t26_ok_ko=b'"), this.estado_ok_ko_t26), "', horas_t27=CURTIME(), horas_t27_ok_ko=b'"), this.estado_ok_ko_t27), "', horas_t28=CURTIME(), horas_t28_ok_ko=b'"), this.estado_ok_ko_t28), "', horas_t29=CURTIME(), horas_t29_ok_ko=b'"), this.estado_ok_ko_t29), "', horas_t30=CURTIME(), horas_t30_ok_ko=b'"), this.estado_ok_ko_t30), "', data_hora_edi=LOCALTIME() where idfolhas_trat_n='"), id_folhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_n");
				}
				else
				{
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set atu='", this.atu_login), "', dia_semana='"), this.Lb_diasemana.Text), "', data_dia='"), this.Lb_datadodia.Text), "', dia_ano='"), this.Lb_dia_ano.Text), "', dia_sem='"), this.dia_sem), "', horas_t24=CURTIME() , horas_t24_ok_ko=b'"), this.estado_ok_ko_t24), "', horas_t25=CURTIME(), horas_t25_ok_ko=b'"), this.estado_ok_ko_t25), "', horas_t26=CURTIME(), horas_t26_ok_ko=b'"), this.estado_ok_ko_t26), "', horas_t27=CURTIME(), horas_t27_ok_ko=b'"), this.estado_ok_ko_t27), "', horas_t28=CURTIME(), horas_t28_ok_ko=b'"), this.estado_ok_ko_t28), "', horas_t29=CURTIME(), horas_t29_ok_ko=b'"), this.estado_ok_ko_t29), "', horas_t30=CURTIME(), horas_t30_ok_ko=b'"), this.estado_ok_ko_t30), "', data_hora_cri=LOCALTIME() where idfolhas_trat_n='"), id_folhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_n");
				}
			}
			bool flag7 = this.TabControl1.SelectedIndex == 3;
			if (flag7)
			{
				bool flag8 = Operators.CompareString(this.ver, "0", false) == 0;
				if (flag8)
				{
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set editado_por_atu='", this.atu_login), "', horas_t31=CURTIME(), horas_t31_ok_ko=b'"), this.estado_ok_ko_t31), "', horas_t32=CURTIME(), horas_t32_ok_ko=b'"), this.estado_ok_ko_t32), "', horas_t33=CURTIME(), horas_t33_ok_ko=b'"), this.estado_ok_ko_t33), "', horas_t34=CURTIME(), horas_t34_ok_ko=b'"), this.estado_ok_ko_t34), "', horas_t35=CURTIME(), horas_t35_ok_ko=b'"), this.estado_ok_ko_t35), "', data_hora_edi=LOCALTIME() where idfolhas_trat_n='"), id_folhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_n");
				}
				else
				{
					sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("update folhas_trat_n set atu='", this.atu_login), "', dia_semana='"), this.Lb_diasemana.Text), "', data_dia='"), this.Lb_datadodia.Text), "', dia_ano='"), this.Lb_dia_ano.Text), "', dia_sem='"), this.dia_sem), "', horas_t31=CURTIME(), horas_t31_ok_ko=b'"), this.estado_ok_ko_t31), "', horas_t32=CURTIME(), horas_t32_ok_ko=b'"), this.estado_ok_ko_t32), "', horas_t33=CURTIME(), horas_t33_ok_ko=b'"), this.estado_ok_ko_t33), "', horas_t34=CURTIME(), horas_t34_ok_ko=b'"), this.estado_ok_ko_t34), "', horas_t35=CURTIME(), horas_t35_ok_ko=b'"), this.estado_ok_ko_t35), "', data_hora_cri=LOCALTIME() where idfolhas_trat_n='"), id_folhas_trat_n), "'"));
					acesso_bd.inserir_logs(sql, "folhas_trat_n");
				}
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00039198 File Offset: 0x00037398
		private void Tb_select(object sender, EventArgs e)
		{
			string name = ((TextBox)sender).Name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 1374694288U)
			{
				if (num <= 668361489U)
				{
					if (num <= 278451386U)
					{
						if (num != 60342339U)
						{
							if (num != 166208026U)
							{
								if (num == 278451386U)
								{
									if (Operators.CompareString(name, "Tb_t13hf", false) == 0)
									{
										this.Tb_t13hf.SelectAll();
									}
								}
							}
							else if (Operators.CompareString(name, "Tb_t14hi", false) == 0)
							{
								this.Tb_t14hi.SelectAll();
							}
						}
						else if (Operators.CompareString(name, "Tb_t13hi", false) == 0)
						{
							this.Tb_t13hi.SelectAll();
						}
					}
					else if (num != 550918156U)
					{
						if (num != 607140681U)
						{
							if (num == 668361489U)
							{
								if (Operators.CompareString(name, "Tb_t19hi", false) == 0)
								{
									this.Tb_t19hi.SelectAll();
								}
							}
						}
						else if (Operators.CompareString(name, "Tb_t16hf", false) == 0)
						{
							this.Tb_t16hf.SelectAll();
						}
					}
					else if (Operators.CompareString(name, "Tb_t19hf", false) == 0)
					{
						this.Tb_t19hf.SelectAll();
					}
				}
				else if (num <= 763827230U)
				{
					if (num != 679939135U)
					{
						if (num != 758139252U)
						{
							if (num == 763827230U)
							{
								if (Operators.CompareString(name, "Tb_t10hi", false) == 0)
								{
									this.Tb_t10hi.SelectAll();
								}
							}
						}
						else if (Operators.CompareString(name, "Tb_t16hi", false) == 0)
						{
							this.Tb_t16hi.SelectAll();
						}
					}
					else if (Operators.CompareString(name, "Tb_t10hf", false) == 0)
					{
						this.Tb_t10hf.SelectAll();
					}
				}
				else if (num <= 1333757957U)
				{
					if (num != 1280350041U)
					{
						if (num == 1333757957U)
						{
							if (Operators.CompareString(name, "Tb_t12hf", false) == 0)
							{
								this.Tb_t12hf.SelectAll();
							}
						}
					}
					else if (Operators.CompareString(name, "Tb_t23hf", false) == 0)
					{
						this.Tb_t23hf.SelectAll();
					}
				}
				else if (num != 1350535576U)
				{
					if (num == 1374694288U)
					{
						if (Operators.CompareString(name, "Tb_t9hi", false) == 0)
						{
							this.Tb_t9hi.SelectAll();
						}
					}
				}
				else if (Operators.CompareString(name, "Tb_t12hi", false) == 0)
				{
					this.Tb_t12hi.SelectAll();
				}
			}
			else if (num <= 3250566951U)
			{
				if (num <= 2689145695U)
				{
					if (num != 1431348612U)
					{
						if (num != 1626358573U)
						{
							if (num == 2689145695U)
							{
								if (Operators.CompareString(name, "Tb_t17hi", false) == 0)
								{
									this.Tb_t17hi.SelectAll();
								}
							}
						}
						else if (Operators.CompareString(name, "Tb_t9hf", false) == 0)
						{
							this.Tb_t9hf.SelectAll();
						}
					}
					else if (Operators.CompareString(name, "Tb_t23hi", false) == 0)
					{
						this.Tb_t23hi.SelectAll();
					}
				}
				else if (num != 2773033790U)
				{
					if (num != 3066013142U)
					{
						if (num == 3250566951U)
						{
							if (Operators.CompareString(name, "Tb_t18hf", false) == 0)
							{
								this.Tb_t18hf.SelectAll();
							}
						}
					}
					else if (Operators.CompareString(name, "Tb_t18hi", false) == 0)
					{
						this.Tb_t18hi.SelectAll();
					}
				}
				else if (Operators.CompareString(name, "Tb_t17hf", false) == 0)
				{
					this.Tb_t17hf.SelectAll();
				}
			}
			else if (num <= 3761120738U)
			{
				if (num != 3355920933U)
				{
					if (num != 3372698552U)
					{
						if (num == 3761120738U)
						{
							if (Operators.CompareString(name, "Tb_t8hf", false) == 0)
							{
								this.Tb_t8hf.SelectAll();
							}
						}
					}
					else if (Operators.CompareString(name, "Tb_t1hi", false) == 0)
					{
						this.Tb_t11hi.SelectAll();
					}
				}
				else if (Operators.CompareString(name, "Tb_t1hf", false) == 0)
				{
					this.Tb_t11hf.SelectAll();
				}
			}
			else if (num <= 4129720037U)
			{
				if (num != 3811453595U)
				{
					if (num == 4129720037U)
					{
						if (Operators.CompareString(name, "Tb_t6hi", false) == 0)
						{
							this.Tb_t6hi.SelectAll();
						}
					}
				}
				else if (Operators.CompareString(name, "Tb_t8hi", false) == 0)
				{
					this.Tb_t8hi.SelectAll();
				}
			}
			else if (num != 4146497656U)
			{
				if (num == 4243066275U)
				{
					if (Operators.CompareString(name, "Tb_t14hf", false) == 0)
					{
						this.Tb_t14hf.SelectAll();
					}
				}
			}
			else if (Operators.CompareString(name, "Tb_t6hf", false) == 0)
			{
				this.Tb_t6hf.SelectAll();
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Textbox_lostfocus(object sender, EventArgs e)
		{
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00039762 File Offset: 0x00037962
		private void Textbox_leave(object sender, EventArgs e)
		{
			this.Update_bd();
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0003976C File Offset: 0x0003796C
		private void Textbox_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar) & Operators.CompareString(Conversions.ToString(e.KeyChar), ":", false) != 0;
			if (flag)
			{
				Interaction.MsgBox("Não são aceites letras, só aceita números!!!", MsgBoxStyle.Critical, "Erro");
				e.Handled = true;
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000397D4 File Offset: 0x000379D4
		private void Pb_mousehover(object sender, EventArgs e)
		{
			ToolTip tt = new ToolTip();
			tt.AutoPopDelay = Conversions.ToInteger("5000");
			tt.IsBalloon = true;
			tt.SetToolTip(this.Pb7, "Integrar Inventário Apro de Alcanena no Sil.\r\n(Ver separador Sil/Outros)");
			tt.SetToolTip(this.Pb8, "Integrar Inventário Apro de Albufeira no Sil.\r\n(Ver separador Sil/Outros)");
			tt.SetToolTip(this.Pb10, "Verificar os ficheiro ed00320*.* em:\r\n\\\\S312BASE02\\APPS\\BD_ACCESS\\FAX_RA\\SIL\\SISTEMA\\APPRO\\016");
			tt.SetToolTip(this.Pb11, "Verificar os ficheiro ed00320*.* em:\r\n\\\\S312BASE02\\APPS\\BD_ACCESS\\FAX_RA\\SIL\\SISTEMA\\APPRO\\043");
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		public void Teste()
		{
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0003984C File Offset: 0x00037A4C
		public void Teste_novo_OK()
		{
			string[] lines = File.ReadAllLines("C:\\Temp\\ed00236.alc");
			StringBuilder sb = new StringBuilder();
			foreach (string line in lines)
			{
				bool flag = line.StartsWith("|") | line.StartsWith("+-------------------------------------------------+") | line.StartsWith("Nombre de clients traites:") | line.Contains("Edition statistique de repartition") | Operators.CompareString(Strings.Trim(line), "", false) == 0;
				if (!flag)
				{
					sb.AppendLine(line.ToString());
				}
			}
			Interaction.MsgBox(sb.ToString(), MsgBoxStyle.OkOnly, null);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00039904 File Offset: 0x00037B04
		private void Fechar()
		{
			this.Update_bd();
			MyProject.Forms.Folha_Trat.actualiza_dgview_n(Conversions.ToString(this.sqlstr_n));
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

		// Token: 0x0600056E RID: 1390 RVA: 0x000399B8 File Offset: 0x00037BB8
		private void CheckBox1_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_Tamp.Checked;
			if (@checked)
			{
				this.Panel1.Visible = true;
			}
			else
			{
				this.Panel1.Visible = false;
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Tb_select(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x04000262 RID: 610
		public object atu_login;

		// Token: 0x04000263 RID: 611
		public object idfolhas_trat_n;

		// Token: 0x04000264 RID: 612
		public object nova_ou_editada;

		// Token: 0x04000265 RID: 613
		public object sqlstr_n;

		// Token: 0x04000266 RID: 614
		public string ver;

		// Token: 0x04000267 RID: 615
		public string dia_sem;

		// Token: 0x04000268 RID: 616
		public object data_do_dia;

		// Token: 0x04000269 RID: 617
		public bool bButton6Pushed;

		// Token: 0x0400026A RID: 618
		public bool bButton7Pushed;

		// Token: 0x0400026B RID: 619
		public bool bButton8Pushed;

		// Token: 0x0400026C RID: 620
		public bool bButton9Pushed;

		// Token: 0x0400026D RID: 621
		public bool bButton10Pushed;

		// Token: 0x0400026E RID: 622
		public bool bButton11Pushed;

		// Token: 0x0400026F RID: 623
		public bool bButton12Pushed;

		// Token: 0x04000270 RID: 624
		public bool bButton13Pushed;

		// Token: 0x04000271 RID: 625
		public bool bButton14Pushed;

		// Token: 0x04000272 RID: 626
		public bool bButton15Pushed;

		// Token: 0x04000273 RID: 627
		public bool bButton16Pushed;

		// Token: 0x04000274 RID: 628
		public bool bButton17Pushed;

		// Token: 0x04000275 RID: 629
		public bool bButton18Pushed;

		// Token: 0x04000276 RID: 630
		public bool bButton19Pushed;

		// Token: 0x04000277 RID: 631
		public bool bButton20Pushed;

		// Token: 0x04000278 RID: 632
		public bool bButton21Pushed;

		// Token: 0x04000279 RID: 633
		public bool bButton22Pushed;

		// Token: 0x0400027A RID: 634
		public bool bButton23Pushed;

		// Token: 0x0400027B RID: 635
		public bool bButton24Pushed;

		// Token: 0x0400027C RID: 636
		public bool bButton25Pushed;

		// Token: 0x0400027D RID: 637
		public bool bButton26Pushed;

		// Token: 0x0400027E RID: 638
		public bool bButton27Pushed;

		// Token: 0x0400027F RID: 639
		public bool bButton28Pushed;

		// Token: 0x04000280 RID: 640
		public bool bButton29Pushed;

		// Token: 0x04000281 RID: 641
		public bool bButton30Pushed;

		// Token: 0x04000282 RID: 642
		public bool bButton31Pushed;

		// Token: 0x04000283 RID: 643
		public bool bButton32Pushed;

		// Token: 0x04000284 RID: 644
		public bool bButton33Pushed;

		// Token: 0x04000285 RID: 645
		public bool bButton34Pushed;

		// Token: 0x04000286 RID: 646
		public bool bButton35Pushed;

		// Token: 0x04000287 RID: 647
		public string estado_ok_ko_t6;

		// Token: 0x04000288 RID: 648
		public string estado_ok_ko_t7;

		// Token: 0x04000289 RID: 649
		public string estado_ok_ko_t8;

		// Token: 0x0400028A RID: 650
		public string estado_ok_ko_t9;

		// Token: 0x0400028B RID: 651
		public string estado_ok_ko_t10;

		// Token: 0x0400028C RID: 652
		public string estado_ok_ko_t11;

		// Token: 0x0400028D RID: 653
		public string estado_ok_ko_t12;

		// Token: 0x0400028E RID: 654
		public string estado_ok_ko_t13;

		// Token: 0x0400028F RID: 655
		public string estado_ok_ko_t14;

		// Token: 0x04000290 RID: 656
		public string estado_ok_ko_t15;

		// Token: 0x04000291 RID: 657
		public string estado_ok_ko_t16;

		// Token: 0x04000292 RID: 658
		public string estado_ok_ko_t17;

		// Token: 0x04000293 RID: 659
		public string estado_ok_ko_t18;

		// Token: 0x04000294 RID: 660
		public string estado_ok_ko_t19;

		// Token: 0x04000295 RID: 661
		public string estado_ok_ko_t20;

		// Token: 0x04000296 RID: 662
		public string estado_ok_ko_t21;

		// Token: 0x04000297 RID: 663
		public string estado_ok_ko_t22;

		// Token: 0x04000298 RID: 664
		public string estado_ok_ko_t23;

		// Token: 0x04000299 RID: 665
		public string estado_ok_ko_t24;

		// Token: 0x0400029A RID: 666
		public string estado_ok_ko_t25;

		// Token: 0x0400029B RID: 667
		public string estado_ok_ko_t26;

		// Token: 0x0400029C RID: 668
		public string estado_ok_ko_t27;

		// Token: 0x0400029D RID: 669
		public string estado_ok_ko_t28;

		// Token: 0x0400029E RID: 670
		public string estado_ok_ko_t29;

		// Token: 0x0400029F RID: 671
		public string estado_ok_ko_t30;

		// Token: 0x040002A0 RID: 672
		public string estado_ok_ko_t31;

		// Token: 0x040002A1 RID: 673
		public string estado_ok_ko_t32;

		// Token: 0x040002A2 RID: 674
		public string estado_ok_ko_t33;

		// Token: 0x040002A3 RID: 675
		public string estado_ok_ko_t34;

		// Token: 0x040002A4 RID: 676
		public string estado_ok_ko_t35;
	}
}
