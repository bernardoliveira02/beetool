using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using Root.Reports;

namespace BeeTool
{
	// Token: 0x02000027 RID: 39
	[DesignerGenerated]
	public partial class Util : Form
	{
		// Token: 0x06000A0E RID: 2574 RVA: 0x00067978 File Offset: 0x00065B78
		public Util()
		{
			base.KeyDown += this.Form1_KeyDown;
			base.FormClosed += this.Util_sav_FormClosed;
			base.FormClosing += this.Util_sav_FormClosing;
			this.directorio_batch = Path.Combine(new string[]
			{
				"C:\\Trabalho\\Batch\\"
			});
			this.directorio_gravure = Path.Combine(new string[]
			{
				"C:\\Gravure\\"
			});
			this.InitializeComponent();
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x000695D2 File Offset: 0x000677D2
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x000695DC File Offset: 0x000677DC
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x000695E5 File Offset: 0x000677E5
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x000695EF File Offset: 0x000677EF
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x000695F8 File Offset: 0x000677F8
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x00069604 File Offset: 0x00067804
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
				KeyEventHandler value2 = new KeyEventHandler(this.TextBox2_keydown);
				TextBox textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.KeyDown -= value2;
				}
				this._TextBox2 = value;
				textBox = this._TextBox2;
				if (textBox != null)
				{
					textBox.KeyDown += value2;
				}
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x00069647 File Offset: 0x00067847
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x00069654 File Offset: 0x00067854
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

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00069697 File Offset: 0x00067897
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x000696A1 File Offset: 0x000678A1
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x000696AA File Offset: 0x000678AA
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x000696B4 File Offset: 0x000678B4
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

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x000696F7 File Offset: 0x000678F7
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x00069704 File Offset: 0x00067904
		internal virtual Button Buttonverchamada
		{
			[CompilerGenerated]
			get
			{
				return this._Buttonverchamada;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Buttonverchamada_Click);
				Button buttonverchamada = this._Buttonverchamada;
				if (buttonverchamada != null)
				{
					buttonverchamada.Click -= value2;
				}
				this._Buttonverchamada = value;
				buttonverchamada = this._Buttonverchamada;
				if (buttonverchamada != null)
				{
					buttonverchamada.Click += value2;
				}
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x00069747 File Offset: 0x00067947
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x00069751 File Offset: 0x00067951
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x0006975A File Offset: 0x0006795A
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x00069764 File Offset: 0x00067964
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
				KeyEventHandler value2 = new KeyEventHandler(this.TextBox2_keydown);
				KeyPressEventHandler value3 = new KeyPressEventHandler(this.TextBox3_KeyPress);
				TextBox textBox = this._TextBox3;
				if (textBox != null)
				{
					textBox.KeyDown -= value2;
					textBox.KeyPress -= value3;
				}
				this._TextBox3 = value;
				textBox = this._TextBox3;
				if (textBox != null)
				{
					textBox.KeyDown += value2;
					textBox.KeyPress += value3;
				}
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x000697C2 File Offset: 0x000679C2
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x000697CC File Offset: 0x000679CC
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
				EventHandler value2 = new EventHandler(this.CheckedListBox1_DoubleClick1);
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

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0006980F File Offset: 0x00067A0F
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x0006981C File Offset: 0x00067A1C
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

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0006985F File Offset: 0x00067A5F
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x0006986C File Offset: 0x00067A6C
		internal virtual Button BL
		{
			[CompilerGenerated]
			get
			{
				return this._BL;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.BL_Click);
				Button bl = this._BL;
				if (bl != null)
				{
					bl.Click -= value2;
				}
				this._BL = value;
				bl = this._BL;
				if (bl != null)
				{
					bl.Click += value2;
				}
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x000698AF File Offset: 0x00067AAF
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x000698BC File Offset: 0x00067ABC
		internal virtual Button CPMEA
		{
			[CompilerGenerated]
			get
			{
				return this._CPMEA;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CPMEA_Click);
				Button cpmea = this._CPMEA;
				if (cpmea != null)
				{
					cpmea.Click -= value2;
				}
				this._CPMEA = value;
				cpmea = this._CPMEA;
				if (cpmea != null)
				{
					cpmea.Click += value2;
				}
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x000698FF File Offset: 0x00067AFF
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x0006990C File Offset: 0x00067B0C
		internal virtual Button CPPL
		{
			[CompilerGenerated]
			get
			{
				return this._CPPL;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CPPL_Click);
				Button cppl = this._CPPL;
				if (cppl != null)
				{
					cppl.Click -= value2;
				}
				this._CPPL = value;
				cppl = this._CPPL;
				if (cppl != null)
				{
					cppl.Click += value2;
				}
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0006994F File Offset: 0x00067B4F
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x0006995C File Offset: 0x00067B5C
		internal virtual Button FDP
		{
			[CompilerGenerated]
			get
			{
				return this._FDP;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.FDP_Click);
				Button fdp = this._FDP;
				if (fdp != null)
				{
					fdp.Click -= value2;
				}
				this._FDP = value;
				fdp = this._FDP;
				if (fdp != null)
				{
					fdp.Click += value2;
				}
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x0006999F File Offset: 0x00067B9F
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x000699AC File Offset: 0x00067BAC
		internal virtual Button LOGIN
		{
			[CompilerGenerated]
			get
			{
				return this._LOGIN;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.LOGIN_Click);
				Button login = this._LOGIN;
				if (login != null)
				{
					login.Click -= value2;
				}
				this._LOGIN = value;
				login = this._LOGIN;
				if (login != null)
				{
					login.Click += value2;
				}
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x000699EF File Offset: 0x00067BEF
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x000699FC File Offset: 0x00067BFC
		internal virtual Button PSCMD
		{
			[CompilerGenerated]
			get
			{
				return this._PSCMD;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PSCMD_Click);
				Button pscmd = this._PSCMD;
				if (pscmd != null)
				{
					pscmd.Click -= value2;
				}
				this._PSCMD = value;
				pscmd = this._PSCMD;
				if (pscmd != null)
				{
					pscmd.Click += value2;
				}
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00069A3F File Offset: 0x00067C3F
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x00069A4C File Offset: 0x00067C4C
		internal virtual Button PCMERC
		{
			[CompilerGenerated]
			get
			{
				return this._PCMERC;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PCMERC_Click);
				Button pcmerc = this._PCMERC;
				if (pcmerc != null)
				{
					pcmerc.Click -= value2;
				}
				this._PCMERC = value;
				pcmerc = this._PCMERC;
				if (pcmerc != null)
				{
					pcmerc.Click += value2;
				}
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00069A8F File Offset: 0x00067C8F
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00069A9C File Offset: 0x00067C9C
		internal virtual Button GRAVURE
		{
			[CompilerGenerated]
			get
			{
				return this._GRAVURE;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.GRAVURE_Click);
				Button gravure = this._GRAVURE;
				if (gravure != null)
				{
					gravure.Click -= value2;
				}
				this._GRAVURE = value;
				gravure = this._GRAVURE;
				if (gravure != null)
				{
					gravure.Click += value2;
				}
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00069ADF File Offset: 0x00067CDF
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00069AE9 File Offset: 0x00067CE9
		internal virtual GroupBox BATCHS { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00069AF2 File Offset: 0x00067CF2
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00069AFC File Offset: 0x00067CFC
		internal virtual ComboBox ComboBox1
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler value2 = new KeyPressEventHandler(this.ComboBox1_KeyPress);
				KeyEventHandler value3 = new KeyEventHandler(this.ComboBox1_KeyUp);
				EventHandler value4 = new EventHandler(this.ComboBox1_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox1;
				if (comboBox != null)
				{
					comboBox.KeyPress -= value2;
					comboBox.KeyUp -= value3;
					comboBox.SelectedIndexChanged -= value4;
				}
				this._ComboBox1 = value;
				comboBox = this._ComboBox1;
				if (comboBox != null)
				{
					comboBox.KeyPress += value2;
					comboBox.KeyUp += value3;
					comboBox.SelectedIndexChanged += value4;
				}
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00069B75 File Offset: 0x00067D75
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x00069B7F File Offset: 0x00067D7F
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00069B88 File Offset: 0x00067D88
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x00069B92 File Offset: 0x00067D92
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x00069B9B File Offset: 0x00067D9B
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x00069BA5 File Offset: 0x00067DA5
		internal virtual CheckedListBox CheckedListBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x00069BAE File Offset: 0x00067DAE
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x00069BB8 File Offset: 0x00067DB8
		internal virtual Label Label7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00069BC1 File Offset: 0x00067DC1
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x00069BCC File Offset: 0x00067DCC
		internal virtual Button alt_senha
		{
			[CompilerGenerated]
			get
			{
				return this._alt_senha;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Alt_senha_Click);
				Button alt_senha = this._alt_senha;
				if (alt_senha != null)
				{
					alt_senha.Click -= value2;
				}
				this._alt_senha = value;
				alt_senha = this._alt_senha;
				if (alt_senha != null)
				{
					alt_senha.Click += value2;
				}
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x00069C0F File Offset: 0x00067E0F
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x00069C1C File Offset: 0x00067E1C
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

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00069C5F File Offset: 0x00067E5F
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x00069C6C File Offset: 0x00067E6C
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

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00069CAF File Offset: 0x00067EAF
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x00069CB9 File Offset: 0x00067EB9
		internal virtual Label Label8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x00069CC2 File Offset: 0x00067EC2
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x00069CCC File Offset: 0x00067ECC
		internal virtual Label Label9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00069CD5 File Offset: 0x00067ED5
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x00069CE0 File Offset: 0x00067EE0
		internal virtual Button total_chamadas
		{
			[CompilerGenerated]
			get
			{
				return this._total_chamadas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Total_chamadas_Click);
				Button total_chamadas = this._total_chamadas;
				if (total_chamadas != null)
				{
					total_chamadas.Click -= value2;
				}
				this._total_chamadas = value;
				total_chamadas = this._total_chamadas;
				if (total_chamadas != null)
				{
					total_chamadas.Click += value2;
				}
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00069D23 File Offset: 0x00067F23
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x00069D30 File Offset: 0x00067F30
		internal virtual Button Serialnumeros
		{
			[CompilerGenerated]
			get
			{
				return this._Serialnumeros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Serialnumeros_Click);
				Button serialnumeros = this._Serialnumeros;
				if (serialnumeros != null)
				{
					serialnumeros.Click -= value2;
				}
				this._Serialnumeros = value;
				serialnumeros = this._Serialnumeros;
				if (serialnumeros != null)
				{
					serialnumeros.Click += value2;
				}
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00069D73 File Offset: 0x00067F73
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x00069D80 File Offset: 0x00067F80
		internal virtual Button gerartranca
		{
			[CompilerGenerated]
			get
			{
				return this._gerartranca;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Gerartranca_Click);
				Button gerartranca = this._gerartranca;
				if (gerartranca != null)
				{
					gerartranca.Click -= value2;
				}
				this._gerartranca = value;
				gerartranca = this._gerartranca;
				if (gerartranca != null)
				{
					gerartranca.Click += value2;
				}
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00069DC3 File Offset: 0x00067FC3
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x00069DD0 File Offset: 0x00067FD0
		internal virtual Button subidaVV
		{
			[CompilerGenerated]
			get
			{
				return this._subidaVV;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.SubidaVV_Click);
				Button subidaVV = this._subidaVV;
				if (subidaVV != null)
				{
					subidaVV.Click -= value2;
				}
				this._subidaVV = value;
				subidaVV = this._subidaVV;
				if (subidaVV != null)
				{
					subidaVV.Click += value2;
				}
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00069E13 File Offset: 0x00068013
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x00069E20 File Offset: 0x00068020
		internal virtual Button batchexe
		{
			[CompilerGenerated]
			get
			{
				return this._batchexe;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Batchexe_Click);
				Button batchexe = this._batchexe;
				if (batchexe != null)
				{
					batchexe.Click -= value2;
				}
				this._batchexe = value;
				batchexe = this._batchexe;
				if (batchexe != null)
				{
					batchexe.Click += value2;
				}
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00069E63 File Offset: 0x00068063
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x00069E70 File Offset: 0x00068070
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

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00069EB3 File Offset: 0x000680B3
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x00069EBD File Offset: 0x000680BD
		internal virtual Label Label10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00069EC6 File Offset: 0x000680C6
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x00069ED0 File Offset: 0x000680D0
		internal virtual TextBox TextBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x00069ED9 File Offset: 0x000680D9
		// (set) Token: 0x06000A5E RID: 2654 RVA: 0x00069EE4 File Offset: 0x000680E4
		internal virtual ComboBox ComboBox2
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ComboBox2_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox2;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= value2;
				}
				this._ComboBox2 = value;
				comboBox = this._ComboBox2;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x00069F27 File Offset: 0x00068127
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x00069F34 File Offset: 0x00068134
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

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x00069F77 File Offset: 0x00068177
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x00069F81 File Offset: 0x00068181
		internal virtual Label Label11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00069F8A File Offset: 0x0006818A
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x00069F94 File Offset: 0x00068194
		internal virtual Button Buttonlimpar
		{
			[CompilerGenerated]
			get
			{
				return this._Buttonlimpar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = delegate(object a0, EventArgs a1)
				{
					this.Buttonlimpar_Click();
				};
				Button buttonlimpar = this._Buttonlimpar;
				if (buttonlimpar != null)
				{
					buttonlimpar.Click -= value2;
				}
				this._Buttonlimpar = value;
				buttonlimpar = this._Buttonlimpar;
				if (buttonlimpar != null)
				{
					buttonlimpar.Click += value2;
				}
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00069FD7 File Offset: 0x000681D7
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x00069FE4 File Offset: 0x000681E4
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

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0006A027 File Offset: 0x00068227
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x0006A034 File Offset: 0x00068234
		internal virtual Button Horario_Sav
		{
			[CompilerGenerated]
			get
			{
				return this._Horario_Sav;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Horario_Sav_Click);
				Button horario_Sav = this._Horario_Sav;
				if (horario_Sav != null)
				{
					horario_Sav.Click -= value2;
				}
				this._Horario_Sav = value;
				horario_Sav = this._Horario_Sav;
				if (horario_Sav != null)
				{
					horario_Sav.Click += value2;
				}
			}
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0006A078 File Offset: 0x00068278
		protected override void OnLoad(EventArgs e)
		{
			this.Label7.Text = "Login efectuado como " + this.ValorRecebido + "!!!";
			Screen scr = Screen.FromPoint(base.Location);
			base.Location = new Point(checked(scr.WorkingArea.Right - base.Width), scr.WorkingArea.Top);
			base.OnLoad(e);
			this.Actualizar_Checkedbox();
			this.ComboBox1.AutoCompleteMode = AutoCompleteMode.Suggest;
			this.ComboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
			this.Load_lista_pdv();
			this.ComboBox2.Enabled = false;
			this.Buttonlimpar.Enabled = false;
			this.Button8.Enabled = false;
			string strHostName = Dns.GetHostName();
			this.strUser = strHostName.Replace("w3124", "");
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0000559A File Offset: 0x0000379A
		private void Alt_senha_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Pass_change.Show();
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0006A159 File Offset: 0x00068359
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x0006A163 File Offset: 0x00068363
		private object MySource
		{
			[CompilerGenerated]
			get
			{
				return this._MySource;
			}
			[CompilerGenerated]
			set
			{
				this._MySource = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0006A174 File Offset: 0x00068374
		public void Actualizar_Checkedbox()
		{
			this.CheckedListBox1.Items.Clear();
			this.CheckedListBox2.Items.Clear();
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "SELECT * FROM sav_util where fechada =\"0\" and atu_login='" + this.ValorRecebido + "'";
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
				this.N_Chamadas_inseridas();
			}
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0006A2D8 File Offset: 0x000684D8
		private void N_Chamadas_inseridas()
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string data = DateAndTime.Today.Date.ToString("yyyy-MM-dd");
			string sql = string.Concat(new string[]
			{
				"SELECT * FROM sav_util where atu_login='",
				this.ValorRecebido,
				"' and data_hora_ins like '%",
				data,
				"%'"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "sav_util");
			bool flag = ds.Tables["sav_util"].Rows.Count > 0;
			if (flag)
			{
				this.Label8.ForeColor = Color.Red;
				this.Label8.Text = ds.Tables["sav_util"].Rows.Count.ToString();
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0006A3CC File Offset: 0x000685CC
		private void Gravar()
		{
			string hora = Conversions.ToString(DateAndTime.Hour(DateAndTime.Now)) + ":" + Conversions.ToString(DateAndTime.Minute(DateAndTime.Now));
			bool flag = Operators.CompareString(this.ComboBox1.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("SFF Preencha o PDV!!!", MsgBoxStyle.OkOnly, null);
				this.ComboBox1.Select();
			}
			else
			{
				bool flag2 = this.ComboBox1.Text.Trim().Length < 5;
				if (flag2)
				{
					Interaction.MsgBox("Número de PDV tem que ter 5 digitos!", MsgBoxStyle.OkOnly, null);
					this.ComboBox1.Select();
				}
				else
				{
					bool flag3 = Operators.CompareString(this.TextBox2.Text, "", false) == 0;
					if (flag3)
					{
						Interaction.MsgBox("Sem assunto. Preencha sff!!!", MsgBoxStyle.OkOnly, null);
						this.TextBox2.Clear();
						this.TextBox2.Focus();
					}
					else
					{
						DataSet ds = new DataSet();
						string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
						MySqlConnection cnn = new MySqlConnection(connectionString);
						cnn.Open();
						string sql = "select numero from pdvs where numero LIKE '%" + this.ComboBox1.Text + "%' order by telefone asc";
						MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
						dscmd.Fill(ds);
						bool flag4 = ds.Tables[0].Rows.Count == 0;
						if (flag4)
						{
							Interaction.MsgBox("Não existe este PDV na BD... Corrija o PDV sff!!!", MsgBoxStyle.OkOnly, null);
							this.ComboBox1.Select();
							this.ComboBox1.SelectedIndex = 0;
						}
						else
						{
							string assun_resol = this.TextBox2.Text + "  ////  " + this.TextBox1.Text;
							sql = string.Concat(new string[]
							{
								"insert into sav_util (contacto,assunto,data_hora_ins,atu_login,pdv,insignia,nome,fechada) values ('",
								this.TextBox3.Text,
								"', '",
								assun_resol,
								"' , LOCALTIME(),'",
								this.ValorRecebido,
								"', '",
								this.ComboBox1.Text,
								"','",
								this.Label5.Text,
								"','",
								this.Label6.Text,
								"', 0)"
							});
							MySqlDataAdapter dscmd2 = new MySqlDataAdapter(sql, cnn);
							dscmd2.Fill(ds);
							cnn.Close();
							Interaction.MsgBox("Inserida com sucesso!!!", MsgBoxStyle.OkOnly, null);
							this.Actualizar_Checkedbox();
							this.ComboBox1.Items.Clear();
							this.TextBox2.Clear();
							this.TextBox3.Clear();
							this.Load_lista_pdv();
							this.ComboBox1.Text = "";
							this.ComboBox1.Select();
						}
					}
				}
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0006A692 File Offset: 0x00068892
		private void Button1_Click(object sender, EventArgs e)
		{
			this.Gravar();
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0006A69C File Offset: 0x0006889C
		private void TextBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.OkOnly, null);
				e.Handled = true;
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0006A6E2 File Offset: 0x000688E2
		private void Button2_Click(object sender, EventArgs e)
		{
			base.Close();
			Application.Exit();
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0006A6F2 File Offset: 0x000688F2
		private void Buttonverchamada_Click(object sender, EventArgs e)
		{
			base.Hide();
			MyProject.Forms.Chamadas.Show();
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0006A70C File Offset: 0x0006890C
		private void CheckedListBox1_DoubleClick1(object sender, EventArgs e)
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
						newForm[0].Show();
					}
				}
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0006A78C File Offset: 0x0006898C
		private void TextBox2_keydown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return && e.Shift;
			if (!flag)
			{
				bool flag2 = e.KeyCode == Keys.Return;
				if (flag2)
				{
					this.Gravar();
				}
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0006A7CC File Offset: 0x000689CC
		private void TextBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = Strings.Asc(e.KeyChar) != 8;
			if (flag)
			{
				bool flag2 = char.IsDigit(e.KeyChar);
				if (flag2)
				{
					e.KeyChar = '\0';
					e.Handled = true;
					Interaction.MsgBox("Só aceita letras!!!", MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0006A828 File Offset: 0x00068A28
		private void Button3_Click(object sender, EventArgs e)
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

		// Token: 0x06000A78 RID: 2680 RVA: 0x0006A914 File Offset: 0x00068B14
		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				bool flag2 = MessageBox.Show("Deseja mesmo sair???", "ESC", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
				if (flag2)
				{
					base.Close();
				}
			}
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0006A954 File Offset: 0x00068B54
		private void BL_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\bl.exe");
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0006A976 File Offset: 0x00068B76
		private void CPMEA_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\cp_mea2.exe");
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0006A998 File Offset: 0x00068B98
		private void CPPL_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\cp_pl.exe");
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0006A9BA File Offset: 0x00068BBA
		private void FDP_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\fdp.exe");
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0006A9DC File Offset: 0x00068BDC
		private void LOGIN_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\login.exe");
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0006A9FE File Offset: 0x00068BFE
		private void PSCMD_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\pscmd.exe");
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0006AA20 File Offset: 0x00068C20
		private void PCMERC_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\psmerc.exe");
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0006AA42 File Offset: 0x00068C42
		private void GRAVURE_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\gravure_log.exe");
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0006AA64 File Offset: 0x00068C64
		private void Batchexe_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\reb_batchexe.exe");
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0006AA86 File Offset: 0x00068C86
		private void SubidaVV_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\GADM\\Copiar_Tranca3.exe");
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0006AAA8 File Offset: 0x00068CA8
		private void Gerartranca_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\GADM\\Gerar_Tranca3.exe");
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x0006AACA File Offset: 0x00068CCA
		private void Serialnumeros_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Batch_sav\\snlist.exe");
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0006AAEC File Offset: 0x00068CEC
		public void Load_lista_pdv()
		{
			this.Label5.Visible = false;
			this.Label6.Visible = false;
			this.ComboBox1.Items.Clear();
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select numero from pdvs order by numero asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "pdvs");
			this.ComboBox1.Items.Insert(0, "");
			checked
			{
				int num = ds.Tables[0].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					this.ComboBox1.Items.Insert(i + 1, ds.Tables[0].Rows[i][0].ToString());
				}
				this.ComboBox1.Select();
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0006ABE4 File Offset: 0x00068DE4
		private void ComboBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar);
			if (flag)
			{
				Interaction.MsgBox("Só aceita números!!!", MsgBoxStyle.OkOnly, null);
				e.Handled = true;
			}
			this.ComboBox1.Refresh();
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0006AC38 File Offset: 0x00068E38
		private void ComboBox1_KeyUp(object sender, KeyEventArgs e)
		{
			string pdvs = this.ComboBox1.Text;
			this.Pesquisa(pdvs);
			this.ComboBox1.Refresh();
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0006AC68 File Offset: 0x00068E68
		public void Pesquisa(string pdvs)
		{
			DataSet ds = new DataSet();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select numero from pdvs where numero like '%" + pdvs + "%' order by numero asc";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds, "pdvs");
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0006ACB8 File Offset: 0x00068EB8
		private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.CheckedListBox1.Text, "", false) == 0;
			if (flag)
			{
				this.Label5.Visible = false;
				this.Label6.Visible = false;
				this.Buttonlimpar_Click();
				this.Buttonlimpar.Enabled = false;
				this.ComboBox2.Enabled = false;
				this.Button8.Enabled = false;
			}
			bool flag2 = this.ComboBox1.Text.Trim().Length == 5;
			if (flag2)
			{
				this.TextBox3.Focus();
				this.Load_pdv_insgnia_nome();
				this.Load_exemplos();
				this.ComboBox2.Enabled = true;
				this.Button8.Enabled = true;
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0006AD84 File Offset: 0x00068F84
		private void Load_pdv_insgnia_nome()
		{
			this.Label5.Visible = true;
			this.Label6.Visible = true;
			DataTable ds = new DataTable();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select insig, nome, numero from pdvs where numero = '" + this.ComboBox1.Text + "'";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			bool flag = ds.Rows.Count > 0;
			if (flag)
			{
				this.Label5.Text = Conversions.ToString(ds.Rows[0][0]);
				this.Label6.Text = Conversions.ToString(ds.Rows[0][1]);
			}
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0006AE4F File Offset: 0x0006904F
		private void Button4_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Telef_Pdv.Show();
			base.Enabled = false;
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000509AF File Offset: 0x0004EBAF
		private void Util_sav_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000509AF File Offset: 0x0004EBAF
		private void Util_sav_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0006AE6C File Offset: 0x0006906C
		private void Button5_Click(object sender, EventArgs e)
		{
			bool flag = this.TextBox2.SelectionLength >= 0;
			if (flag)
			{
				this.TextBox2.SelectAll();
				this.TextBox1.SelectAll();
			}
			Clipboard.SetText(this.TextBox2.SelectedText + "  |  " + this.TextBox1.SelectedText);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0006AED0 File Offset: 0x000690D0
		private void Total_chamadas_Click(object sender, EventArgs e)
		{
			DataTable ds = new DataTable();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string data = DateAndTime.Today.Date.ToString("yyyy-MM-dd");
			string sql = string.Concat(new string[]
			{
				"SELECT idsav_util,data_hora_ins,atu_login,pdv,insignia,nome,data_hora_fec FROM sav_util where atu_login='",
				this.ValorRecebido,
				"' and data_hora_ins like '%",
				data,
				"%'"
			});
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			cnn.Dispose();
			Report relatorioPDF = new Report(new PdfFormatter());
			FontDef fd = new FontDef(relatorioPDF, FontDef.StandardFont.TimesRoman);
			FontProp fp = new FontPropMM(fd, 3.0);
			FontProp fp2 = new FontPropMM(fd, 2.8);
			FontProp fb = new FontPropMM(fd, 2.3, Color.Green);
			FontProp fpTitulo = new FontPropMM(fd, 4.5, Color.Green);
			FontProp fpsubTitulo = new FontPropMM(fd, 3.9, Color.Black);
			FontProp fpsubTitulo2 = new FontPropMM(fd, 4.0, Color.Blue);
			FontProp fpsubTitulo3 = new FontPropMM(fd, 4.0, Color.Red);
			Cursor.Current = Cursors.WaitCursor;
			Page page = new Page(relatorioPDF);
			page.AddAligned(500.0, 0.0, 22.0, 0.0, new RepString(fpsubTitulo2, data));
			page.AddCB_MM(20.0, new RepString(fpTitulo, "RELATÓRIO DO DIA"));
			page.AddAligned(50.0, 0.0, 70.0, 0.0, new RepString(fp, "___________________________________________________________________________________"));
			page.AddAligned(50.0, 0.0, 85.0, 0.0, new RepString(fpsubTitulo, this.ValorRecebido));
			page.AddAligned(50.0, 0.0, 100.0, 0.0, new RepString(fp, " "));
			page.AddAligned(50.0, 0.0, 110.0, 0.0, new RepString(fpsubTitulo, "Total de chamadas hoje:  "));
			page.AddAligned(215.0, 0.0, 110.0, 0.0, new RepString(fpsubTitulo3, this.Label8.Text));
			page.AddAligned(50.0, 0.0, 120.0, 0.0, new RepString(fp, " "));
			int val = 150;
			checked
			{
				int num = ds.Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					page.AddAligned(50.0, 0.0, 135.0, 0.0, new RepString(fp, "Data/Hora Inserida"));
					page.AddAligned(50.0, 0.0, (double)val, 0.0, new RepString(fp, Conversions.ToString(ds.Rows[i][1])));
					page.AddAligned(170.0, 0.0, 135.0, 0.0, new RepString(fp, "PDV"));
					page.AddAligned(170.0, 0.0, (double)val, 0.0, new RepString(fp, Conversions.ToString(ds.Rows[i][3])));
					page.AddAligned(215.0, 0.0, 135.0, 0.0, new RepString(fp, "Insignia"));
					page.AddAligned(215.0, 0.0, (double)val, 0.0, new RepString(fp, Conversions.ToString(ds.Rows[i][4])));
					page.AddAligned(275.0, 0.0, 135.0, 0.0, new RepString(fp, "Nome"));
					page.AddAligned(275.0, 0.0, (double)val, 0.0, new RepString(fp, Conversions.ToString(ds.Rows[i][5])));
					page.AddAligned(50.0, 0.0, (double)val, 0.0, new RepString(fp, "___________________________________________________________________________________"));
					val += 14;
				}
				RT.ViewPDF(relatorioPDF, "Chamadas.pdf");
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0006B434 File Offset: 0x00069634
		private void Button6_Click(object sender, EventArgs e)
		{
			string FilePath = "\\\\s312base06\\groups_beecloud\\geral\\TRANSF\\PLANS_DE_TRANSFERT_PAR_ENSEIGNE.xls";
			bool flag = MyProject.Computer.FileSystem.FileExists(FilePath);
			if (flag)
			{
				try
				{
					Process.Start("Excel", FilePath);
				}
				catch (Exception ex)
				{
					try
					{
						Process.Start("Excel.exe", FilePath);
					}
					catch (Exception ex2)
					{
						try
						{
							Process.Start(FilePath);
						}
						catch (Exception ex3)
						{
							Interaction.MsgBox("Excel não encontrado. Instale-o sff para abrir o ficheiro.", MsgBoxStyle.Exclamation, "Erro!!!");
						}
					}
				}
			}
			else
			{
				Interaction.MsgBox("Ficheiro não encontrado!", MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0006B504 File Offset: 0x00069704
		private void Button7_Click(object sender, EventArgs e)
		{
			string FilePath = "\\\\172.16.39.15\\partilha\\Actualizações.xls";
			bool flag = MyProject.Computer.FileSystem.FileExists(FilePath);
			if (flag)
			{
				try
				{
					Process.Start("Excel", FilePath);
				}
				catch (Exception ex)
				{
					try
					{
						Process.Start("Excel.exe", FilePath);
					}
					catch (Exception ex2)
					{
						try
						{
							Process.Start(FilePath);
						}
						catch (Exception ex3)
						{
							Interaction.MsgBox("Excel não encontrado. Instale-o sff para abrir o ficheiro.", MsgBoxStyle.Exclamation, "Erro!!!");
						}
					}
				}
			}
			else
			{
				Interaction.MsgBox("Ficheiro não encontrado!", MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0006B5D4 File Offset: 0x000697D4
		public void Load_exemplos()
		{
			bool flag = Operators.CompareString(this.ComboBox1.Text, "", false) == 0;
			checked
			{
				if (!flag)
				{
					this.ComboBox2.Items.Clear();
					DataSet ds = new DataSet();
					string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
					MySqlConnection cnn = new MySqlConnection(connectionString);
					cnn.Open();
					string sql = "SELECT exemplos FROM prob_soluc order by exemplos asc";
					MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
					dscmd.Fill(ds, "exemplos");
					int num = ds.Tables["exemplos"].Rows.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						this.ComboBox2.Items.Add(RuntimeHelpers.GetObjectValue(ds.Tables["exemplos"].Rows[i][0]));
					}
					this.ComboBox2.Select();
				}
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0006B6C4 File Offset: 0x000698C4
		private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.CheckedListBox2.Text, "", false) == 0;
			if (flag)
			{
				this.TextBox1.Clear();
				this.TextBox2.Clear();
				this.Buttonlimpar.Enabled = false;
			}
			this.Load_assunto_resolucao();
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0006B720 File Offset: 0x00069920
		private void Load_assunto_resolucao()
		{
			DataTable ds = new DataTable();
			string connectionString = "server=172.16.43.20;User Id=beetool;password=sip32;Persist Security Info=True;database=beetool";
			MySqlConnection cnn = new MySqlConnection(connectionString);
			cnn.Open();
			string sql = "select problema, solucao from prob_soluc where exemplos = '" + this.ComboBox2.Text + "'";
			MySqlDataAdapter dscmd = new MySqlDataAdapter(sql, cnn);
			dscmd.Fill(ds);
			bool flag = ds.Rows.Count > 0;
			if (flag)
			{
				this.TextBox2.Text = Conversions.ToString(ds.Rows[0][0]);
				this.TextBox1.Text = Conversions.ToString(ds.Rows[0][1]);
				this.Buttonlimpar.Enabled = true;
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0006B7DE File Offset: 0x000699DE
		private void Buttonlimpar_Click()
		{
			this.ComboBox2.Text = "";
			this.TextBox1.Clear();
			this.TextBox2.Clear();
			this.Buttonlimpar.Enabled = false;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0006B817 File Offset: 0x00069A17
		private void Button8_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Util_sav_edit.Show();
			base.Enabled = false;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0006B834 File Offset: 0x00069A34
		private void Horario_Sav_Click(object sender, EventArgs e)
		{
			string FilePath = "\\\\172.16.39.16\\Horarios_SAV\\HOR_2017.xls";
			bool flag = MyProject.Computer.FileSystem.FileExists(FilePath);
			if (flag)
			{
				try
				{
					Process.Start("Excel", FilePath);
				}
				catch (Exception ex)
				{
					try
					{
						Process.Start("Excel.exe", FilePath);
					}
					catch (Exception ex2)
					{
						try
						{
							Process.Start(FilePath);
						}
						catch (Exception ex3)
						{
							Interaction.MsgBox("Excel não encontrado. Instale-o sff para abrir o ficheiro.", MsgBoxStyle.Exclamation, "Erro!!!");
						}
					}
				}
			}
			else
			{
				Interaction.MsgBox("Ficheiro não encontrado!", MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x040004D9 RID: 1241
		public string strUser;

		// Token: 0x040004DA RID: 1242
		private string idsav_util;

		// Token: 0x040004DB RID: 1243
		public string ValorRecebido;

		// Token: 0x040004DC RID: 1244
		private string directorio_batch;

		// Token: 0x040004DD RID: 1245
		private string directorio_gravure;
	}
}
