using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x02000017 RID: 23
	[DesignerGenerated]
	public partial class Listagens_Nocturnas : Form
	{
		// Token: 0x06000626 RID: 1574 RVA: 0x000476B0 File Offset: 0x000458B0
		public Listagens_Nocturnas()
		{
			base.Load += this.Frm_nocturnas_Load;
			base.Activated += this.Frm_nocturnas_Activated;
			base.FormClosed += this.Frm_nocturnas_FormClosed;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.InitializeComponent();
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0004C063 File Offset: 0x0004A263
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0004C070 File Offset: 0x0004A270
		internal virtual Button Button35
		{
			[CompilerGenerated]
			get
			{
				return this._Button35;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button35_Click);
				Button button = this._Button35;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button35 = value;
				button = this._Button35;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0004C0B3 File Offset: 0x0004A2B3
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x0004C0C0 File Offset: 0x0004A2C0
		internal virtual Button Button34
		{
			[CompilerGenerated]
			get
			{
				return this._Button34;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button34_Click);
				Button button = this._Button34;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button34 = value;
				button = this._Button34;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0004C103 File Offset: 0x0004A303
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x0004C110 File Offset: 0x0004A310
		internal virtual System.Windows.Forms.Timer PopUp_Timer
		{
			[CompilerGenerated]
			get
			{
				return this._PopUp_Timer;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PopUp_Timer_Tick);
				System.Windows.Forms.Timer popUp_Timer = this._PopUp_Timer;
				if (popUp_Timer != null)
				{
					popUp_Timer.Tick -= value2;
				}
				this._PopUp_Timer = value;
				popUp_Timer = this._PopUp_Timer;
				if (popUp_Timer != null)
				{
					popUp_Timer.Tick += value2;
				}
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0004C153 File Offset: 0x0004A353
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0004C160 File Offset: 0x0004A360
		internal virtual System.Windows.Forms.Timer Timer1
		{
			[CompilerGenerated]
			get
			{
				return this._Timer1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Timer1_Tick);
				System.Windows.Forms.Timer timer = this._Timer1;
				if (timer != null)
				{
					timer.Tick -= value2;
				}
				this._Timer1 = value;
				timer = this._Timer1;
				if (timer != null)
				{
					timer.Tick += value2;
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0004C1A3 File Offset: 0x0004A3A3
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0004C1AD File Offset: 0x0004A3AD
		internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0004C1B6 File Offset: 0x0004A3B6
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0004C1C0 File Offset: 0x0004A3C0
		internal virtual PictureBox PictureBox12 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0004C1C9 File Offset: 0x0004A3C9
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0004C1D3 File Offset: 0x0004A3D3
		internal virtual PictureBox PictureBox28 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0004C1DC File Offset: 0x0004A3DC
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0004C1E6 File Offset: 0x0004A3E6
		internal virtual PictureBox PictureBox30 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0004C1EF File Offset: 0x0004A3EF
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0004C1F9 File Offset: 0x0004A3F9
		internal virtual PictureBox PictureBox7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0004C202 File Offset: 0x0004A402
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0004C20C File Offset: 0x0004A40C
		internal virtual PictureBox PictureBox16 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0004C215 File Offset: 0x0004A415
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0004C21F File Offset: 0x0004A41F
		internal virtual PictureBox PictureBox15 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0004C228 File Offset: 0x0004A428
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x0004C232 File Offset: 0x0004A432
		internal virtual PictureBox PictureBox11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0004C23B File Offset: 0x0004A43B
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x0004C245 File Offset: 0x0004A445
		internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0004C24E File Offset: 0x0004A44E
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0004C258 File Offset: 0x0004A458
		internal virtual Label Label12 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0004C261 File Offset: 0x0004A461
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x0004C26B File Offset: 0x0004A46B
		internal virtual Label Label11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0004C274 File Offset: 0x0004A474
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0004C27E File Offset: 0x0004A47E
		internal virtual PictureBox PictureBox18 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0004C287 File Offset: 0x0004A487
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x0004C291 File Offset: 0x0004A491
		internal virtual Label Label14 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0004C29A File Offset: 0x0004A49A
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x0004C2A4 File Offset: 0x0004A4A4
		internal virtual Label Label13 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0004C2AD File Offset: 0x0004A4AD
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x0004C2B7 File Offset: 0x0004A4B7
		internal virtual PictureBox PictureBox17 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0004C2C0 File Offset: 0x0004A4C0
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x0004C2CC File Offset: 0x0004A4CC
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

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0004C30F File Offset: 0x0004A50F
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x0004C31C File Offset: 0x0004A51C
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

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0004C35F File Offset: 0x0004A55F
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x0004C369 File Offset: 0x0004A569
		internal virtual Label Label16 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0004C372 File Offset: 0x0004A572
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x0004C37C File Offset: 0x0004A57C
		internal virtual PictureBox PictureBox20 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0004C385 File Offset: 0x0004A585
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0004C38F File Offset: 0x0004A58F
		internal virtual PictureBox PictureBox27 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0004C398 File Offset: 0x0004A598
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x0004C3A4 File Offset: 0x0004A5A4
		internal virtual Button Button13
		{
			[CompilerGenerated]
			get
			{
				return this._Button13;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button13_Click);
				Button button = this._Button13;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button13 = value;
				button = this._Button13;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0004C3E7 File Offset: 0x0004A5E7
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x0004C3F1 File Offset: 0x0004A5F1
		internal virtual PictureBox PictureBox19 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0004C3FA File Offset: 0x0004A5FA
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0004C404 File Offset: 0x0004A604
		internal virtual Button Button14
		{
			[CompilerGenerated]
			get
			{
				return this._Button14;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button14_Click);
				Button button = this._Button14;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button14 = value;
				button = this._Button14;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0004C447 File Offset: 0x0004A647
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x0004C454 File Offset: 0x0004A654
		internal virtual Button Button15
		{
			[CompilerGenerated]
			get
			{
				return this._Button15;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button15_Click);
				Button button = this._Button15;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button15 = value;
				button = this._Button15;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0004C497 File Offset: 0x0004A697
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x0004C4A4 File Offset: 0x0004A6A4
		internal virtual Button Button17
		{
			[CompilerGenerated]
			get
			{
				return this._Button17;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button17_Click);
				Button button = this._Button17;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button17 = value;
				button = this._Button17;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0004C4E7 File Offset: 0x0004A6E7
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x0004C4F1 File Offset: 0x0004A6F1
		internal virtual PictureBox PictureBox29 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0004C4FA File Offset: 0x0004A6FA
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x0004C504 File Offset: 0x0004A704
		internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0004C50D File Offset: 0x0004A70D
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x0004C518 File Offset: 0x0004A718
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

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0004C55B File Offset: 0x0004A75B
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0004C565 File Offset: 0x0004A765
		internal virtual ComboBox ComboBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0004C56E File Offset: 0x0004A76E
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0004C578 File Offset: 0x0004A778
		internal virtual PictureBox PictureBox8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0004C581 File Offset: 0x0004A781
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0004C58B File Offset: 0x0004A78B
		internal virtual ComboBox ComboBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0004C594 File Offset: 0x0004A794
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0004C59E File Offset: 0x0004A79E
		internal virtual ComboBox ComboBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0004C5A7 File Offset: 0x0004A7A7
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0004C5B1 File Offset: 0x0004A7B1
		internal virtual ComboBox ComboBox4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0004C5BA File Offset: 0x0004A7BA
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0004C5C4 File Offset: 0x0004A7C4
		internal virtual ComboBox ComboBox5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0004C5CD File Offset: 0x0004A7CD
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0004C5D7 File Offset: 0x0004A7D7
		internal virtual ComboBox ComboBox6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0004C5E0 File Offset: 0x0004A7E0
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x0004C5EA File Offset: 0x0004A7EA
		internal virtual ComboBox ComboBox7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0004C5F3 File Offset: 0x0004A7F3
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x0004C5FD File Offset: 0x0004A7FD
		internal virtual GroupBox GroupBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0004C606 File Offset: 0x0004A806
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x0004C610 File Offset: 0x0004A810
		internal virtual PictureBox PictureBox34 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0004C619 File Offset: 0x0004A819
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x0004C623 File Offset: 0x0004A823
		internal virtual Label Label22 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0004C62C File Offset: 0x0004A82C
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x0004C638 File Offset: 0x0004A838
		internal virtual Button Button22
		{
			[CompilerGenerated]
			get
			{
				return this._Button22;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button22_Click);
				Button button = this._Button22;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button22 = value;
				button = this._Button22;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0004C67B File Offset: 0x0004A87B
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x0004C685 File Offset: 0x0004A885
		internal virtual PictureBox PictureBox33 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0004C68E File Offset: 0x0004A88E
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0004C698 File Offset: 0x0004A898
		internal virtual ComboBox ComboBox10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0004C6A1 File Offset: 0x0004A8A1
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x0004C6AB File Offset: 0x0004A8AB
		internal virtual GroupBox GroupBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0004C6B4 File Offset: 0x0004A8B4
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0004C6C0 File Offset: 0x0004A8C0
		internal virtual Button Button97
		{
			[CompilerGenerated]
			get
			{
				return this._Button97;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button97_Click);
				Button button = this._Button97;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button97 = value;
				button = this._Button97;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0004C703 File Offset: 0x0004A903
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x0004C70D File Offset: 0x0004A90D
		internal virtual Label Label17 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0004C716 File Offset: 0x0004A916
		// (set) Token: 0x0600068C RID: 1676 RVA: 0x0004C720 File Offset: 0x0004A920
		public virtual ListBox ListBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0004C729 File Offset: 0x0004A929
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x0004C733 File Offset: 0x0004A933
		internal virtual Label Label28 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0004C73C File Offset: 0x0004A93C
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x0004C746 File Offset: 0x0004A946
		internal virtual Label Label29 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x0004C74F File Offset: 0x0004A94F
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x0004C75C File Offset: 0x0004A95C
		internal virtual Button Button33
		{
			[CompilerGenerated]
			get
			{
				return this._Button33;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button33_Click);
				Button button = this._Button33;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button33 = value;
				button = this._Button33;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x0004C79F File Offset: 0x0004A99F
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x0004C7AC File Offset: 0x0004A9AC
		internal virtual Button Button40
		{
			[CompilerGenerated]
			get
			{
				return this._Button40;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button40_Click);
				Button button = this._Button40;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button40 = value;
				button = this._Button40;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0004C7EF File Offset: 0x0004A9EF
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x0004C7FC File Offset: 0x0004A9FC
		internal virtual Button Button41
		{
			[CompilerGenerated]
			get
			{
				return this._Button41;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button41_Click);
				Button button = this._Button41;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button41 = value;
				button = this._Button41;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x0004C83F File Offset: 0x0004AA3F
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x0004C849 File Offset: 0x0004AA49
		internal virtual Label Label40 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x0004C852 File Offset: 0x0004AA52
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x0004C85C File Offset: 0x0004AA5C
		internal virtual Label Label42 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0004C865 File Offset: 0x0004AA65
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x0004C86F File Offset: 0x0004AA6F
		internal virtual PictureBox PictureBox9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0004C878 File Offset: 0x0004AA78
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x0004C882 File Offset: 0x0004AA82
		internal virtual PictureBox PictureBox25 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0004C88B File Offset: 0x0004AA8B
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0004C895 File Offset: 0x0004AA95
		internal virtual PictureBox PictureBox10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0004C89E File Offset: 0x0004AA9E
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x0004C8A8 File Offset: 0x0004AAA8
		internal virtual Label Label8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0004C8B1 File Offset: 0x0004AAB1
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0004C8BC File Offset: 0x0004AABC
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

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0004C8FF File Offset: 0x0004AAFF
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x0004C909 File Offset: 0x0004AB09
		internal virtual Label Label15 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0004C912 File Offset: 0x0004AB12
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x0004C91C File Offset: 0x0004AB1C
		internal virtual Button Button16
		{
			[CompilerGenerated]
			get
			{
				return this._Button16;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button16_Click);
				Button button = this._Button16;
				if (button != null)
				{
					button.Click -= value2;
				}
				this._Button16 = value;
				button = this._Button16;
				if (button != null)
				{
					button.Click += value2;
				}
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0004C95F File Offset: 0x0004AB5F
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x0004C969 File Offset: 0x0004AB69
		internal virtual PictureBox PictureBox26 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0004C972 File Offset: 0x0004AB72
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x0004C97C File Offset: 0x0004AB7C
		internal virtual ComboBox ComboBox12 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0004C985 File Offset: 0x0004AB85
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x0004C98F File Offset: 0x0004AB8F
		internal virtual ComboBox ComboBox11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x0004C998 File Offset: 0x0004AB98
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x0004C9A2 File Offset: 0x0004ABA2
		internal virtual GroupBox GroupBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0004C9AB File Offset: 0x0004ABAB
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0004C9B5 File Offset: 0x0004ABB5
		internal virtual PictureBox PictureBox42 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0004C9BE File Offset: 0x0004ABBE
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x0004C9C8 File Offset: 0x0004ABC8
		internal virtual PictureBox PictureBox43 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0004C9D1 File Offset: 0x0004ABD1
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x0004C9DB File Offset: 0x0004ABDB
		internal virtual PictureBox PictureBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0004C9E4 File Offset: 0x0004ABE4
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x0004C9EE File Offset: 0x0004ABEE
		internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x0004C9F7 File Offset: 0x0004ABF7
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x0004CA01 File Offset: 0x0004AC01
		internal virtual PictureBox PictureBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x0004CA0A File Offset: 0x0004AC0A
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x0004CA14 File Offset: 0x0004AC14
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

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0004CA57 File Offset: 0x0004AC57
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x0004CA61 File Offset: 0x0004AC61
		internal virtual GroupBox GroupBox4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0004CA6A File Offset: 0x0004AC6A
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x0004CA74 File Offset: 0x0004AC74
		internal virtual PictureBox PictureBox5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0004CA7D File Offset: 0x0004AC7D
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x0004CA87 File Offset: 0x0004AC87
		internal virtual PictureBox PictureBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0004CA90 File Offset: 0x0004AC90
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0004CA9A File Offset: 0x0004AC9A
		internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0004CAA3 File Offset: 0x0004ACA3
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x0004CAAD File Offset: 0x0004ACAD
		internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0004CAB6 File Offset: 0x0004ACB6
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x0004CAC0 File Offset: 0x0004ACC0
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

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0004CB03 File Offset: 0x0004AD03
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0004CB10 File Offset: 0x0004AD10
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

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0004CB53 File Offset: 0x0004AD53
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x0004CB5D File Offset: 0x0004AD5D
		internal virtual PictureBox PictureBox4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x0004CB66 File Offset: 0x0004AD66
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x0004CB70 File Offset: 0x0004AD70
		internal virtual PictureBox PictureBox6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0004CB79 File Offset: 0x0004AD79
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x0004CB83 File Offset: 0x0004AD83
		internal virtual ComboBox ComboBox8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0004CB8C File Offset: 0x0004AD8C
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x0004CB96 File Offset: 0x0004AD96
		internal virtual ComboBox ComboBox9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0004CB9F File Offset: 0x0004AD9F
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x0004CBA9 File Offset: 0x0004ADA9
		internal virtual GroupBox GroupBox5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0004CBB2 File Offset: 0x0004ADB2
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x0004CBBC File Offset: 0x0004ADBC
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

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0004CBFF File Offset: 0x0004ADFF
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x0004CC09 File Offset: 0x0004AE09
		internal virtual GroupBox GroupBox6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x060006D9 RID: 1753 RVA: 0x0004CC14 File Offset: 0x0004AE14
		private void Frm_nocturnas_Load(object sender, EventArgs e)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_02:
				int num = 1;
				base.WindowState = FormWindowState.Maximized;
				IL_0C:
				num = 2;
				checked
				{
					this.Label5.Top = base.WindowState - (FormWindowState)10;
					IL_23:
					num = 3;
					this.Label5.Left = base.ClientSize.Width / 2 - this.Label5.Width / 2;
					IL_50:
					ProjectData.ClearProjectError();
					num2 = -2;
					IL_59:
					num = 5;
					long lSize = -1L;
					IL_5E:
					num = 6;
					long lSize2 = -1L;
					IL_64:
					num = 7;
					lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\EDA00455.433");
					IL_71:
					num = 8;
					lSize2 = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\GLRQ0014.RPT");
					IL_7F:
					num = 9;
					bool flag = lSize > -1L | lSize2 > -1L;
					if (!flag)
					{
						IL_D6:
						num = 14;
						this.Label29.ForeColor = Color.Lime;
						IL_EA:
						num = 15;
						this.Label29.Text = "OK";
						IL_FE:
						goto IL_FF;
					}
					IL_94:
					num = 10;
					this.Label29.ForeColor = Color.Red;
					IL_A8:
					num = 11;
					this.Label29.Text = "KO";
					IL_BC:
					num = 12;
					MessageBox.Show("O MOVE_H não foi feito!", "!!!ATENÇÃO!!!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					IL_D2:
					IL_FF:
					goto IL_19D;
					IL_104:;
				}
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_156:
				goto IL_192;
				IL_158:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_170:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_158;
			}
			IL_192:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_19D:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0004CDE4 File Offset: 0x0004AFE4
		private void Button97_Click(object sender, EventArgs e)
		{
			this.ficheiro();
			base.Close();
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0004CDF8 File Offset: 0x0004AFF8
		private void ficheiro()
		{
			string[] lines = new string[checked(this.ListBox1.Items.Count - 1 + 1)];
			string dia = Conversions.ToString(DateTime.Today.DayOfYear);
			this.ListBox1.Items.CopyTo(lines, 0);
			File.WriteAllLines("\\\\s312base06\\groups_beecloud\\atusbase\\TFJ\\TFJ_NOCTURNO\\LOGS\\" + dia + ".txt", lines);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0004CE60 File Offset: 0x0004B060
		private void Button7_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\GLRQ0014.RPT");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED2_LO94.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Edição MVT_FACT_C", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\GLRQ0006.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox12.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox12.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox11.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox1.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_glrq0014_4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   G L R Q 0 0 1 4 . R P T  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0004D0C0 File Offset: 0x0004B2C0
		private void Button13_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\eda00455.433");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED6_LO12.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Não Servidos Valorizados De Alcanena", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\NSERV.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox16.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox16.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox15.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox2.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00455_4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E D ? 0 0 4 5 5 . A L C  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0004D320 File Offset: 0x0004B520
		private void Button5_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ed00450.000");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED6_LO12.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Não Servidos Valorizados De Alcanena", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\NSERV.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox7.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox7.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox8.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox3.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00450_4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --    E D 0 0 4 5 0 . 0 0 0   -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0004D580 File Offset: 0x0004B780
		private void Button15_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\EL020433.ALC");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED4_LO12.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Artigos Que Mudaram De Condicionamento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\BLOQ1.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox18.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox18.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox17.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox4.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_el020433_4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E L 0 2 0 4 3 3 . A L C  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0004D7E0 File Offset: 0x0004B9E0
		private void Button12_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED00401.433");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED4_LO12.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Anomalias Nos Artigos Em Preparação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\BLOQ1.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox20.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox20.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox19.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox5.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00401_4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E D 0 0 4 0 1 . *  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0004DA40 File Offset: 0x0004BC40
		private void Button14_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\EDA00216.433");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED2_LO94.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Recapitulativo Das Regularizações De Stock", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\GLRQ0006.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox28.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox28.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox27.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox6.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00216_4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E D ? 0 0 2 1 6 . A L C  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0004DCA0 File Offset: 0x0004BEA0
		private void Button17_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED00320S.040");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPLOIT\\EDITION\\ED3_LO94.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Inventário Appro Suivi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\INV_APP.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox30.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox30.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox29.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox7.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00320s_4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E D 0 0 3 2 0 S . A L C  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0004DF00 File Offset: 0x0004C100
		private void Button2_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPL_316\\EDITION\\eda00455.433");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPL_316\\EDITION\\ED6_LO11.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Não Servidos Valorizados", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.316\\NSERV.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox3.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox3.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox4.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox8.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00455_a4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E D ? 0 0 4 5 5 . A L B  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0004E160 File Offset: 0x0004C360
		private void Button4_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPL_316\\EDITION\\ED00320S.020");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPL_316\\EDITION\\ED3_LO94.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Inventário Appro Suivi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.316\\INV_APP.bat");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox5.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox5.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox6.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox9.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00320s_a4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E D 0 0 3 0 2 0 S . A L B  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0004E3C0 File Offset: 0x0004C5C0
		private void Button22_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPL_311\\EDITION\\eda00455.433");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPL_311\\EDITION\\ED7_LO11.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Não Servidos Valorizados", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.311\\NSERV.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox34.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox34.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox33.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox10.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00455_c4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E D ? 0 0 4 5 5 . C A N  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0004E620 File Offset: 0x0004C820
		private void Button9_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPL_314\\EDITION\\EL020433.PAC");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPL_314\\EDITION\\ED4_LO14.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Artigos Que Mudaram De Condicionamento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.314\\ED00401.bat");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox9.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox9.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox10.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox11.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_el020433_p4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E L 0 2 0 4 3 3 . P A C  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0004E880 File Offset: 0x0004CA80
		private void Button16_Click(object sender, EventArgs e)
		{
			int num2;
			int num6;
			object obj;
			try
			{
				IL_02:
				ProjectData.ClearProjectError();
				num2 = -2;
				IL_0B:
				int num3 = 2;
				long lSize = -1L;
				IL_10:
				num3 = 3;
				lSize = FileSystem.FileLen("H:\\EXPL_314\\EDITION\\EDA00216.433");
				IL_1D:
				num3 = 4;
				bool flag = lSize > -1L;
				if (!flag)
				{
					IL_102:
					ProjectData.ClearProjectError();
					num2 = -3;
					IL_10B:
					num3 = 16;
					lSize = -1L;
					IL_111:
					num3 = 17;
					lSize = FileSystem.FileLen("H:\\EXPL_314\\EDITION\\ED2_LO91.ZIP");
					IL_11F:
					num3 = 18;
					bool flag2 = lSize > -1L;
					if (!flag2)
					{
						goto IL_15C;
					}
					IL_12D:
					num3 = 19;
					bool flag3 = MessageBox.Show("Ficheiro ZIP já está disponivel. Deseja extrair agora?", "Recapitulativo Das Regularizações De Stock", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (!flag3)
					{
						goto IL_15A;
					}
					IL_14B:
					num3 = 20;
					Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.314\\FTFJ1.BAT");
					IL_159:
					IL_15A:
					IL_15B:
					IL_15C:
					IL_15D:
					num3 = 23;
					this.PictureBox25.Visible = true;
					IL_16D:
					goto IL_16E;
				}
				IL_2D:
				num3 = 5;
				this.PictureBox25.Visible = false;
				IL_3C:
				num3 = 6;
				this.PictureBox26.Visible = true;
				IL_4B:
				num3 = 7;
				int num = Conversions.ToInteger(this.ComboBox12.SelectedItem);
				IL_5F:
				num3 = 8;
				int num4 = num;
				checked
				{
					for (int i = 1; i <= num4; i++)
					{
						IL_6D:
						num3 = 9;
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\1_ed00216_p4.bat");
						IL_8F:
						num3 = 10;
						this.ListBox1.ForeColor = Color.Black;
						IL_A3:
						num3 = 11;
						this.ListBox1.Items.Add(" --   E D ? 0 0 2 1 6 . P A C  -»   " + Conversions.ToString(DateTime.Now));
						IL_CB:
						num3 = 12;
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						IL_EC:
						num3 = 13;
					}
					IL_FE:
					IL_16E:
					goto IL_22C;
					IL_173:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_1E5:
				goto IL_221;
				IL_1E7:
				num6 = num3;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], (num2 > -2) ? num2 : 1);
				IL_1FF:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1E7;
			}
			IL_221:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_22C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0004EAE0 File Offset: 0x0004CCE0
		private void Button1_Click(object sender, EventArgs e)
		{
			bool flag = MessageBox.Show("O tratamento já acabou??? Deseja fazer o UNZIP agora?", "Impressão de todos os ficheiros!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
			if (flag)
			{
				Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\UNZIP_ALL.BAT");
				this.PopUp_Timer.Start();
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0004EB20 File Offset: 0x0004CD20
		private void PopUp_Timer_Tick(object sender, EventArgs e)
		{
			this.PopUp_Timer.Stop();
			bool flag = MessageBox.Show("Deseja imprimir tudo agora?", "Impressão de todos os ficheiros!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
			checked
			{
				if (flag)
				{
					bool flag2 = this.Button17.Enabled == base.Enabled;
					if (flag2)
					{
						bool flag3 = (Operators.CompareString(this.Label40.Text, "6", false) == 0 & (Operators.CompareString(this.Label42.Text, "20", false) == 0 | Operators.CompareString(this.Label42.Text, "21", false) == 0 | Operators.CompareString(this.Label42.Text, "22", false) == 0 | Operators.CompareString(this.Label42.Text, "23", false) == 0)) | (Operators.CompareString(this.Label40.Text, "7", false) == 0 & (Operators.CompareString(this.Label42.Text, "1", false) == 0 | Operators.CompareString(this.Label42.Text, "2", false) == 0 | Operators.CompareString(this.Label42.Text, "3", false) == 0 | Operators.CompareString(this.Label42.Text, "4", false) == 0));
						if (flag3)
						{
							Process.Start("\\\\s312base06\\groups_beecloud\\atusbase\\UNZIPS.TFJ\\UNZIP.312\\INV_APP_042_043.BAT");
						}
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\Todos.bat");
						this.ListBox1.ForeColor = Color.Black;
						this.ListBox1.Items.Add(" --  LISTAGENS   PARA    AFG   -- ");
						this.ListBox1.Items.Add(" --  E L 0 2 0 4 3 3 . P A C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 2 1 6 . P A C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E L 0 2 0 4 3 3 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 2 1 6 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  G L R Q 0 0 1 4 . R P T  -»  LPT3   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  LISTAGENS   PARA    APROS   -- ");
						this.ListBox1.Items.Add(" --  E D 0 0 4 0 1 . *        -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E L 0 2 0 4 3 3 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 0 . 0 0 0  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D 0 0 3 2 0 S . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . A L B  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . A L B  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D 0 0 3 2 0 S . A L B  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . C A N  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . C A N  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						bool flag4 = (Operators.CompareString(this.Label40.Text, "6", false) == 0 & (Operators.CompareString(this.Label42.Text, "20", false) == 0 | Operators.CompareString(this.Label42.Text, "21", false) == 0 | Operators.CompareString(this.Label42.Text, "22", false) == 0 | Operators.CompareString(this.Label42.Text, "23", false) == 0)) | (Operators.CompareString(this.Label40.Text, "7", false) == 0 & (Operators.CompareString(this.Label42.Text, "1", false) == 0 | Operators.CompareString(this.Label42.Text, "2", false) == 0 | Operators.CompareString(this.Label42.Text, "3", false) == 0 | Operators.CompareString(this.Label42.Text, "4", false) == 0));
						if (flag4)
						{
							this.ListBox1.Items.Add(" --  E D 0 0 3 2 0 S . 0 4 2  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
							this.ListBox1.Items.Add(" --  E D 0 0 3 2 0 S . 0 4 3  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						}
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						this.PictureBox1.Visible = false;
						this.PictureBox2.Visible = true;
					}
					else
					{
						Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\Sexta.bat");
						this.ListBox1.ForeColor = Color.Black;
						this.ListBox1.Items.Add(" --  LISTAGENS   PARA    AFG   -- ");
						this.ListBox1.Items.Add(" --  E L 0 2 0 4 3 3 . P A C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 2 1 6 . P A C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E L 0 2 0 4 3 3 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 2 1 6 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  G L R Q 0 0 1 4 . R P T  -»  LPT3   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  LISTAGENS   PARA    APROS   -- ");
						this.ListBox1.Items.Add(" --  E D 0 0 4 0 1 . *        -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E L 0 2 0 4 3 3 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . A L C  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . A L B  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . A L B  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . C A N  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.Items.Add(" --  E D ? 0 0 4 5 5 . C A N  -»  LPT4   -»  " + Conversions.ToString(DateTime.Now));
						this.ListBox1.TopIndex = this.ListBox1.Items.Count - 1;
						this.PictureBox1.Visible = false;
						this.PictureBox2.Visible = true;
					}
				}
				else
				{
					this.PictureBox1.Visible = true;
				}
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Frm_nocturnas_Activated(object sender, EventArgs e)
		{
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0004F34A File Offset: 0x0004D54A
		private void Frm_nocturnas_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.ficheiro();
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0004F354 File Offset: 0x0004D554
		private void Button33_Click(object sender, EventArgs e)
		{
			string senha_vnc = "78951";
			bool flag = File.Exists("G:\\PUBLIC\\vncviewer.exe");
			if (flag)
			{
				Interaction.Shell("G:\\PUBLIC\\vncviewer.exe 172.16.43.13", AppWinStyle.NormalFocus, false, -1);
			}
			else
			{
				Interaction.Shell(MyProject.Computer.FileSystem.CurrentDirectory + "\\vncviewer.exe 172.16.43.13", AppWinStyle.MinimizedFocus, false, -1);
			}
			Thread.Sleep(200);
			SendKeys.Send(senha_vnc + "{enter}");
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0004F3C7 File Offset: 0x0004D5C7
		private void Button40_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\Cp_Final.bat");
			this.PictureBox43.Visible = true;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0004F3F6 File Offset: 0x0004D5F6
		private void Button41_Click(object sender, EventArgs e)
		{
			Process.Start(MyProject.Computer.FileSystem.CurrentDirectory + "\\Atus\\Gl2mea.bat");
			this.PictureBox42.Visible = true;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0004F425 File Offset: 0x0004D625
		private void Button3_Click(object sender, EventArgs e)
		{
			Process.Start("C:\\Windows\\System32\\OSK.EXE");
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0004F433 File Offset: 0x0004D633
		private void Button34_Click(object sender, EventArgs e)
		{
			base.WindowState = FormWindowState.Minimized;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0004CDE4 File Offset: 0x0004AFE4
		private void Button35_Click(object sender, EventArgs e)
		{
			this.ficheiro();
			base.Close();
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0004F440 File Offset: 0x0004D640
		private void Timer1_Tick(object sender, EventArgs e)
		{
			this.Label40.Text = Conversions.ToString((int)DateTime.Today.DayOfWeek);
			this.Label42.Text = Conversions.ToString(DateAndTime.TimeOfDay.Hour);
			bool flag = Operators.CompareString(this.Label40.Text, "5", false) == 0 & (Operators.CompareString(this.Label42.Text, "20", false) == 0 | Operators.CompareString(this.Label42.Text, "21", false) == 0 | Operators.CompareString(this.Label42.Text, "22", false) == 0 | Operators.CompareString(this.Label42.Text, "23", false) == 0);
			if (flag)
			{
				this.Button17.Enabled = false;
				this.Button4.Enabled = false;
			}
			bool flag2 = Operators.CompareString(this.Label40.Text, "6", false) == 0 & (Operators.CompareString(this.Label42.Text, "1", false) == 0 | Operators.CompareString(this.Label42.Text, "2", false) == 0 | Operators.CompareString(this.Label42.Text, "3", false) == 0 | Operators.CompareString(this.Label42.Text, "4", false) == 0);
			if (flag2)
			{
				this.Button17.Enabled = false;
				this.Button4.Enabled = false;
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00007926 File Offset: 0x00005B26
		private void fechar()
		{
			MyProject.Forms.Menu_app.Enabled = true;
		}

		// Token: 0x04000362 RID: 866
		private object atu_login;
	}
}
