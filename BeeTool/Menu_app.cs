using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BeeTool.My;
using BeeTool.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	// Token: 0x0200001D RID: 29
	[DesignerGenerated]
	public partial class Menu_app : Form
	{
		// Token: 0x060007D5 RID: 2005 RVA: 0x00057584 File Offset: 0x00055784
		public Menu_app()
		{
			base.Load += delegate(object a0, EventArgs a1)
			{
				this.carregar();
			};
			base.FormClosed += this.Menu_App_FormClosed;
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.atu_nome = MyProject.Forms.Login.atu_nome;
			this.tipo_utilizador = MyProject.Forms.Login.tipo_utilizador;
			this.ano = Conversions.ToString(DateTime.Today.Year);
			this.InitializeComponent();
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00058D33 File Offset: 0x00056F33
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x00058D3D File Offset: 0x00056F3D
		internal virtual ToolStripMenuItem MaterialToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00058D46 File Offset: 0x00056F46
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x00058D50 File Offset: 0x00056F50
		internal virtual ToolStripMenuItem ConsumiveisToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00058D59 File Offset: 0x00056F59
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x00058D64 File Offset: 0x00056F64
		internal virtual ToolStripMenuItem DarEntradaDeMaterialToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._DarEntradaDeMaterialToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.DarEntradaDeMaterialToolStripMenuItem_Click);
				ToolStripMenuItem darEntradaDeMaterialToolStripMenuItem = this._DarEntradaDeMaterialToolStripMenuItem;
				if (darEntradaDeMaterialToolStripMenuItem != null)
				{
					darEntradaDeMaterialToolStripMenuItem.Click -= value2;
				}
				this._DarEntradaDeMaterialToolStripMenuItem = value;
				darEntradaDeMaterialToolStripMenuItem = this._DarEntradaDeMaterialToolStripMenuItem;
				if (darEntradaDeMaterialToolStripMenuItem != null)
				{
					darEntradaDeMaterialToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00058DA7 File Offset: 0x00056FA7
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x00058DB4 File Offset: 0x00056FB4
		internal virtual ToolStripMenuItem SaídaDeMaterialToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._SaídaDeMaterialToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.SaídaDeMaterialToolStripMenuItem_Click);
				ToolStripMenuItem saídaDeMaterialToolStripMenuItem = this._SaídaDeMaterialToolStripMenuItem;
				if (saídaDeMaterialToolStripMenuItem != null)
				{
					saídaDeMaterialToolStripMenuItem.Click -= value2;
				}
				this._SaídaDeMaterialToolStripMenuItem = value;
				saídaDeMaterialToolStripMenuItem = this._SaídaDeMaterialToolStripMenuItem;
				if (saídaDeMaterialToolStripMenuItem != null)
				{
					saídaDeMaterialToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00058DF7 File Offset: 0x00056FF7
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x00058E04 File Offset: 0x00057004
		internal virtual ToolStripMenuItem HistoricosdemovimentosMaterialToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._HistoricosdemovimentosMaterialToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.HistoricosdemovimentosMaterialToolStripMenuItem_Click);
				ToolStripMenuItem historicosdemovimentosMaterialToolStripMenuItem = this._HistoricosdemovimentosMaterialToolStripMenuItem;
				if (historicosdemovimentosMaterialToolStripMenuItem != null)
				{
					historicosdemovimentosMaterialToolStripMenuItem.Click -= value2;
				}
				this._HistoricosdemovimentosMaterialToolStripMenuItem = value;
				historicosdemovimentosMaterialToolStripMenuItem = this._HistoricosdemovimentosMaterialToolStripMenuItem;
				if (historicosdemovimentosMaterialToolStripMenuItem != null)
				{
					historicosdemovimentosMaterialToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00058E47 File Offset: 0x00057047
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x00058E54 File Offset: 0x00057054
		internal virtual ToolStripMenuItem AdicionarAlterarApagarMaterialToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._AdicionarAlterarApagarMaterialToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.AdicionarAlterarApagarMaterialToolStripMenuItem_Click);
				ToolStripMenuItem adicionarAlterarApagarMaterialToolStripMenuItem = this._AdicionarAlterarApagarMaterialToolStripMenuItem;
				if (adicionarAlterarApagarMaterialToolStripMenuItem != null)
				{
					adicionarAlterarApagarMaterialToolStripMenuItem.Click -= value2;
				}
				this._AdicionarAlterarApagarMaterialToolStripMenuItem = value;
				adicionarAlterarApagarMaterialToolStripMenuItem = this._AdicionarAlterarApagarMaterialToolStripMenuItem;
				if (adicionarAlterarApagarMaterialToolStripMenuItem != null)
				{
					adicionarAlterarApagarMaterialToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00058E97 File Offset: 0x00057097
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00058EA1 File Offset: 0x000570A1
		internal virtual ToolStripMenuItem PapelToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00058EAA File Offset: 0x000570AA
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x00058EB4 File Offset: 0x000570B4
		internal virtual ToolStripMenuItem EntradaDePapelToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._EntradaDePapelToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.EntradaDePapelToolStripMenuItem_Click);
				ToolStripMenuItem entradaDePapelToolStripMenuItem = this._EntradaDePapelToolStripMenuItem;
				if (entradaDePapelToolStripMenuItem != null)
				{
					entradaDePapelToolStripMenuItem.Click -= value2;
				}
				this._EntradaDePapelToolStripMenuItem = value;
				entradaDePapelToolStripMenuItem = this._EntradaDePapelToolStripMenuItem;
				if (entradaDePapelToolStripMenuItem != null)
				{
					entradaDePapelToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x00058EF7 File Offset: 0x000570F7
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x00058F04 File Offset: 0x00057104
		internal virtual ToolStripMenuItem SaídaDePapelToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._SaídaDePapelToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.SaídaDePapelToolStripMenuItem_Click);
				ToolStripMenuItem saídaDePapelToolStripMenuItem = this._SaídaDePapelToolStripMenuItem;
				if (saídaDePapelToolStripMenuItem != null)
				{
					saídaDePapelToolStripMenuItem.Click -= value2;
				}
				this._SaídaDePapelToolStripMenuItem = value;
				saídaDePapelToolStripMenuItem = this._SaídaDePapelToolStripMenuItem;
				if (saídaDePapelToolStripMenuItem != null)
				{
					saídaDePapelToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x00058F47 File Offset: 0x00057147
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x00058F54 File Offset: 0x00057154
		internal virtual ToolStripMenuItem HistoricosdemovimentosPapelToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._HistoricosdemovimentosPapelToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.HistoricosdemovimentosPapelToolStripMenuItem_Click);
				ToolStripMenuItem historicosdemovimentosPapelToolStripMenuItem = this._HistoricosdemovimentosPapelToolStripMenuItem;
				if (historicosdemovimentosPapelToolStripMenuItem != null)
				{
					historicosdemovimentosPapelToolStripMenuItem.Click -= value2;
				}
				this._HistoricosdemovimentosPapelToolStripMenuItem = value;
				historicosdemovimentosPapelToolStripMenuItem = this._HistoricosdemovimentosPapelToolStripMenuItem;
				if (historicosdemovimentosPapelToolStripMenuItem != null)
				{
					historicosdemovimentosPapelToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x00058F97 File Offset: 0x00057197
		// (set) Token: 0x060007ED RID: 2029 RVA: 0x00058FA1 File Offset: 0x000571A1
		internal virtual ToolStripMenuItem ComputadoresToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x00058FAA File Offset: 0x000571AA
		// (set) Token: 0x060007EF RID: 2031 RVA: 0x00058FB4 File Offset: 0x000571B4
		internal virtual ToolStripMenuItem EntradaDeComputadoresToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._EntradaDeComputadoresToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.EntradaDeComputadoresToolStripMenuItem_Click);
				ToolStripMenuItem entradaDeComputadoresToolStripMenuItem = this._EntradaDeComputadoresToolStripMenuItem;
				if (entradaDeComputadoresToolStripMenuItem != null)
				{
					entradaDeComputadoresToolStripMenuItem.Click -= value2;
				}
				this._EntradaDeComputadoresToolStripMenuItem = value;
				entradaDeComputadoresToolStripMenuItem = this._EntradaDeComputadoresToolStripMenuItem;
				if (entradaDeComputadoresToolStripMenuItem != null)
				{
					entradaDeComputadoresToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x00058FF7 File Offset: 0x000571F7
		// (set) Token: 0x060007F1 RID: 2033 RVA: 0x00059004 File Offset: 0x00057204
		internal virtual ToolStripMenuItem EntradaDeMonitoresToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._EntradaDeMonitoresToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.EntradaDeMonitoresToolStripMenuItem_Click);
				ToolStripMenuItem entradaDeMonitoresToolStripMenuItem = this._EntradaDeMonitoresToolStripMenuItem;
				if (entradaDeMonitoresToolStripMenuItem != null)
				{
					entradaDeMonitoresToolStripMenuItem.Click -= value2;
				}
				this._EntradaDeMonitoresToolStripMenuItem = value;
				entradaDeMonitoresToolStripMenuItem = this._EntradaDeMonitoresToolStripMenuItem;
				if (entradaDeMonitoresToolStripMenuItem != null)
				{
					entradaDeMonitoresToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x00059047 File Offset: 0x00057247
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x00059054 File Offset: 0x00057254
		internal virtual ToolStripMenuItem EntradaDePeriféricosToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._EntradaDePeriféricosToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.EntradaDePeriféricosToolStripMenuItem_Click);
				ToolStripMenuItem entradaDePeriféricosToolStripMenuItem = this._EntradaDePeriféricosToolStripMenuItem;
				if (entradaDePeriféricosToolStripMenuItem != null)
				{
					entradaDePeriféricosToolStripMenuItem.Click -= value2;
				}
				this._EntradaDePeriféricosToolStripMenuItem = value;
				entradaDePeriféricosToolStripMenuItem = this._EntradaDePeriféricosToolStripMenuItem;
				if (entradaDePeriféricosToolStripMenuItem != null)
				{
					entradaDePeriféricosToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00059097 File Offset: 0x00057297
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x000590A4 File Offset: 0x000572A4
		internal virtual ToolStripMenuItem HistóricoDeMovimentosPcsToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._HistóricoDeMovimentosPcsToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.HistóricoDeMovimentosPcsToolStripMenuItem_Click);
				ToolStripMenuItem históricoDeMovimentosPcsToolStripMenuItem = this._HistóricoDeMovimentosPcsToolStripMenuItem;
				if (históricoDeMovimentosPcsToolStripMenuItem != null)
				{
					históricoDeMovimentosPcsToolStripMenuItem.Click -= value2;
				}
				this._HistóricoDeMovimentosPcsToolStripMenuItem = value;
				históricoDeMovimentosPcsToolStripMenuItem = this._HistóricoDeMovimentosPcsToolStripMenuItem;
				if (históricoDeMovimentosPcsToolStripMenuItem != null)
				{
					históricoDeMovimentosPcsToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x000590E7 File Offset: 0x000572E7
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x000590F1 File Offset: 0x000572F1
		internal virtual ToolStripMenuItem SoftwareToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x000590FA File Offset: 0x000572FA
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x00059104 File Offset: 0x00057304
		internal virtual ToolStripMenuItem EntradaDeSoftwareToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._EntradaDeSoftwareToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.EntradaDeSoftwareToolStripMenuItem_Click);
				ToolStripMenuItem entradaDeSoftwareToolStripMenuItem = this._EntradaDeSoftwareToolStripMenuItem;
				if (entradaDeSoftwareToolStripMenuItem != null)
				{
					entradaDeSoftwareToolStripMenuItem.Click -= value2;
				}
				this._EntradaDeSoftwareToolStripMenuItem = value;
				entradaDeSoftwareToolStripMenuItem = this._EntradaDeSoftwareToolStripMenuItem;
				if (entradaDeSoftwareToolStripMenuItem != null)
				{
					entradaDeSoftwareToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x00059147 File Offset: 0x00057347
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x00059154 File Offset: 0x00057354
		internal virtual ToolStripMenuItem HistóricoDeEntradasSoftwareToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._HistóricoDeEntradasSoftwareToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.HistóricoDeEntradasSoftwareToolStripMenuItem_Click);
				ToolStripMenuItem históricoDeEntradasSoftwareToolStripMenuItem = this._HistóricoDeEntradasSoftwareToolStripMenuItem;
				if (históricoDeEntradasSoftwareToolStripMenuItem != null)
				{
					históricoDeEntradasSoftwareToolStripMenuItem.Click -= value2;
				}
				this._HistóricoDeEntradasSoftwareToolStripMenuItem = value;
				históricoDeEntradasSoftwareToolStripMenuItem = this._HistóricoDeEntradasSoftwareToolStripMenuItem;
				if (históricoDeEntradasSoftwareToolStripMenuItem != null)
				{
					históricoDeEntradasSoftwareToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00059197 File Offset: 0x00057397
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x000591A1 File Offset: 0x000573A1
		internal virtual ToolStripMenuItem DocumentosToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x000591AA File Offset: 0x000573AA
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x000591B4 File Offset: 0x000573B4
		internal virtual ToolStripMenuItem OrçamentosToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x000591BD File Offset: 0x000573BD
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x000591C7 File Offset: 0x000573C7
		internal virtual ToolStripMenuItem EncomendasToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x000591D0 File Offset: 0x000573D0
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x000591DA File Offset: 0x000573DA
		internal virtual ToolStripMenuItem Enc_AguasToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x000591E3 File Offset: 0x000573E3
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x000591ED File Offset: 0x000573ED
		internal virtual ToolStripMenuItem Enc_PapelToolStripMenuItem1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x000591F6 File Offset: 0x000573F6
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00059200 File Offset: 0x00057400
		internal virtual ToolStripMenuItem Enc_ComputadoresToolStripMenuItem1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00059209 File Offset: 0x00057409
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x00059214 File Offset: 0x00057414
		internal virtual ToolStripMenuItem FolhasInstalaçãoToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._FolhasInstalaçãoToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.FolhasInstalaçãoToolStripMenuItem_Click);
				ToolStripMenuItem folhasInstalaçãoToolStripMenuItem = this._FolhasInstalaçãoToolStripMenuItem;
				if (folhasInstalaçãoToolStripMenuItem != null)
				{
					folhasInstalaçãoToolStripMenuItem.Click -= value2;
				}
				this._FolhasInstalaçãoToolStripMenuItem = value;
				folhasInstalaçãoToolStripMenuItem = this._FolhasInstalaçãoToolStripMenuItem;
				if (folhasInstalaçãoToolStripMenuItem != null)
				{
					folhasInstalaçãoToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00059257 File Offset: 0x00057457
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x00059261 File Offset: 0x00057461
		internal virtual ToolStripMenuItem SuporteTecnicoToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0005926A File Offset: 0x0005746A
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x00059274 File Offset: 0x00057474
		internal virtual ToolStripMenuItem AssistênciaToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._AssistênciaToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.AssistênciaToolStripMenuItem_Click);
				ToolStripMenuItem assistênciaToolStripMenuItem = this._AssistênciaToolStripMenuItem;
				if (assistênciaToolStripMenuItem != null)
				{
					assistênciaToolStripMenuItem.Click -= value2;
				}
				this._AssistênciaToolStripMenuItem = value;
				assistênciaToolStripMenuItem = this._AssistênciaToolStripMenuItem;
				if (assistênciaToolStripMenuItem != null)
				{
					assistênciaToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x000592B7 File Offset: 0x000574B7
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x000592C4 File Offset: 0x000574C4
		internal virtual ToolStripMenuItem FolhasTratamentoToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._FolhasTratamentoToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.FolhasTratamentoToolStripMenuItem_Click);
				ToolStripMenuItem folhasTratamentoToolStripMenuItem = this._FolhasTratamentoToolStripMenuItem;
				if (folhasTratamentoToolStripMenuItem != null)
				{
					folhasTratamentoToolStripMenuItem.Click -= value2;
				}
				this._FolhasTratamentoToolStripMenuItem = value;
				folhasTratamentoToolStripMenuItem = this._FolhasTratamentoToolStripMenuItem;
				if (folhasTratamentoToolStripMenuItem != null)
				{
					folhasTratamentoToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x00059307 File Offset: 0x00057507
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x00059314 File Offset: 0x00057514
		internal virtual ToolStripMenuItem ListagensNocturnasToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._ListagensNocturnasToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ListagensNocturnasToolStripMenuItem_Click);
				ToolStripMenuItem listagensNocturnasToolStripMenuItem = this._ListagensNocturnasToolStripMenuItem;
				if (listagensNocturnasToolStripMenuItem != null)
				{
					listagensNocturnasToolStripMenuItem.Click -= value2;
				}
				this._ListagensNocturnasToolStripMenuItem = value;
				listagensNocturnasToolStripMenuItem = this._ListagensNocturnasToolStripMenuItem;
				if (listagensNocturnasToolStripMenuItem != null)
				{
					listagensNocturnasToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00059357 File Offset: 0x00057557
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x00059364 File Offset: 0x00057564
		internal virtual ToolStripMenuItem MaterialToolStripMenuItem1
		{
			[CompilerGenerated]
			get
			{
				return this._MaterialToolStripMenuItem1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.MaterialToolStripMenuItem1_Click);
				ToolStripMenuItem materialToolStripMenuItem = this._MaterialToolStripMenuItem1;
				if (materialToolStripMenuItem != null)
				{
					materialToolStripMenuItem.Click -= value2;
				}
				this._MaterialToolStripMenuItem1 = value;
				materialToolStripMenuItem = this._MaterialToolStripMenuItem1;
				if (materialToolStripMenuItem != null)
				{
					materialToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x000593A7 File Offset: 0x000575A7
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x000593B1 File Offset: 0x000575B1
		internal virtual ToolStripMenuItem FicheirosToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x000593BA File Offset: 0x000575BA
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x000593C4 File Offset: 0x000575C4
		internal virtual ToolStripMenuItem ConsultaHistóricoPcsToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._ConsultaHistóricoPcsToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ConsultaHistóricoPcsToolStripMenuItem_Click);
				ToolStripMenuItem consultaHistóricoPcsToolStripMenuItem = this._ConsultaHistóricoPcsToolStripMenuItem;
				if (consultaHistóricoPcsToolStripMenuItem != null)
				{
					consultaHistóricoPcsToolStripMenuItem.Click -= value2;
				}
				this._ConsultaHistóricoPcsToolStripMenuItem = value;
				consultaHistóricoPcsToolStripMenuItem = this._ConsultaHistóricoPcsToolStripMenuItem;
				if (consultaHistóricoPcsToolStripMenuItem != null)
				{
					consultaHistóricoPcsToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x00059407 File Offset: 0x00057607
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x00059414 File Offset: 0x00057614
		internal virtual ToolStripMenuItem HoráriosSAVToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._HoráriosSAVToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.HoráriosSAVToolStripMenuItem_Click);
				ToolStripMenuItem horáriosSAVToolStripMenuItem = this._HoráriosSAVToolStripMenuItem;
				if (horáriosSAVToolStripMenuItem != null)
				{
					horáriosSAVToolStripMenuItem.Click -= value2;
				}
				this._HoráriosSAVToolStripMenuItem = value;
				horáriosSAVToolStripMenuItem = this._HoráriosSAVToolStripMenuItem;
				if (horáriosSAVToolStripMenuItem != null)
				{
					horáriosSAVToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x00059457 File Offset: 0x00057657
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x00059464 File Offset: 0x00057664
		internal virtual ToolStripMenuItem ListaIPsFixosToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._ListaIPsFixosToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ListaIPsFixosToolStripMenuItem_Click);
				ToolStripMenuItem listaIPsFixosToolStripMenuItem = this._ListaIPsFixosToolStripMenuItem;
				if (listaIPsFixosToolStripMenuItem != null)
				{
					listaIPsFixosToolStripMenuItem.Click -= value2;
				}
				this._ListaIPsFixosToolStripMenuItem = value;
				listaIPsFixosToolStripMenuItem = this._ListaIPsFixosToolStripMenuItem;
				if (listaIPsFixosToolStripMenuItem != null)
				{
					listaIPsFixosToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x000594A7 File Offset: 0x000576A7
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x000594B4 File Offset: 0x000576B4
		internal virtual ToolStripMenuItem ListaTelefónicaToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._ListaTelefónicaToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.ListaTelefónicaToolStripMenuItem_Click);
				ToolStripMenuItem listaTelefónicaToolStripMenuItem = this._ListaTelefónicaToolStripMenuItem;
				if (listaTelefónicaToolStripMenuItem != null)
				{
					listaTelefónicaToolStripMenuItem.Click -= value2;
				}
				this._ListaTelefónicaToolStripMenuItem = value;
				listaTelefónicaToolStripMenuItem = this._ListaTelefónicaToolStripMenuItem;
				if (listaTelefónicaToolStripMenuItem != null)
				{
					listaTelefónicaToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x000594F7 File Offset: 0x000576F7
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x00059501 File Offset: 0x00057701
		internal virtual ToolStripMenuItem OpcoesToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0005950A File Offset: 0x0005770A
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x00059514 File Offset: 0x00057714
		internal virtual ToolStripMenuItem AlterarPasswordToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._AlterarPasswordToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.AlterarPasswordToolStripMenuItem_Click);
				ToolStripMenuItem alterarPasswordToolStripMenuItem = this._AlterarPasswordToolStripMenuItem;
				if (alterarPasswordToolStripMenuItem != null)
				{
					alterarPasswordToolStripMenuItem.Click -= value2;
				}
				this._AlterarPasswordToolStripMenuItem = value;
				alterarPasswordToolStripMenuItem = this._AlterarPasswordToolStripMenuItem;
				if (alterarPasswordToolStripMenuItem != null)
				{
					alterarPasswordToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00059557 File Offset: 0x00057757
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00059564 File Offset: 0x00057764
		internal virtual ToolStripMenuItem FecharAplicativoToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._FecharAplicativoToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.FecharAplicativoToolStripMenuItem_Click);
				ToolStripMenuItem fecharAplicativoToolStripMenuItem = this._FecharAplicativoToolStripMenuItem;
				if (fecharAplicativoToolStripMenuItem != null)
				{
					fecharAplicativoToolStripMenuItem.Click -= value2;
				}
				this._FecharAplicativoToolStripMenuItem = value;
				fecharAplicativoToolStripMenuItem = this._FecharAplicativoToolStripMenuItem;
				if (fecharAplicativoToolStripMenuItem != null)
				{
					fecharAplicativoToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x000595A7 File Offset: 0x000577A7
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x000595B4 File Offset: 0x000577B4
		internal virtual ToolStripMenuItem MudarDeLoginToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._MudarDeLoginToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.MudarDeLoginToolStripMenuItem_Click);
				ToolStripMenuItem mudarDeLoginToolStripMenuItem = this._MudarDeLoginToolStripMenuItem;
				if (mudarDeLoginToolStripMenuItem != null)
				{
					mudarDeLoginToolStripMenuItem.Click -= value2;
				}
				this._MudarDeLoginToolStripMenuItem = value;
				mudarDeLoginToolStripMenuItem = this._MudarDeLoginToolStripMenuItem;
				if (mudarDeLoginToolStripMenuItem != null)
				{
					mudarDeLoginToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x000595F7 File Offset: 0x000577F7
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00059601 File Offset: 0x00057801
		internal virtual MenuStrip MenuStrip1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x0005960A File Offset: 0x0005780A
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x00059614 File Offset: 0x00057814
		internal virtual ToolStripMenuItem GestãoToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._GestãoToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.GestãoToolStripMenuItem_Click);
				ToolStripMenuItem gestãoToolStripMenuItem = this._GestãoToolStripMenuItem;
				if (gestãoToolStripMenuItem != null)
				{
					gestãoToolStripMenuItem.Click -= value2;
				}
				this._GestãoToolStripMenuItem = value;
				gestãoToolStripMenuItem = this._GestãoToolStripMenuItem;
				if (gestãoToolStripMenuItem != null)
				{
					gestãoToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00059657 File Offset: 0x00057857
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x00059664 File Offset: 0x00057864
		internal virtual ToolStripMenuItem SobreToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._SobreToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.SobreToolStripMenuItem_Click);
				ToolStripMenuItem sobreToolStripMenuItem = this._SobreToolStripMenuItem;
				if (sobreToolStripMenuItem != null)
				{
					sobreToolStripMenuItem.Click -= value2;
				}
				this._SobreToolStripMenuItem = value;
				sobreToolStripMenuItem = this._SobreToolStripMenuItem;
				if (sobreToolStripMenuItem != null)
				{
					sobreToolStripMenuItem.Click += value2;
				}
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x000596A7 File Offset: 0x000578A7
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x000596B1 File Offset: 0x000578B1
		internal virtual StatusStrip StatusStrip1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x000596BA File Offset: 0x000578BA
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x000596C4 File Offset: 0x000578C4
		internal virtual ToolStripStatusLabel Tss_Lb1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x000596CD File Offset: 0x000578CD
		// (set) Token: 0x06000831 RID: 2097 RVA: 0x000596D7 File Offset: 0x000578D7
		internal virtual ToolStripStatusLabel Tss_Lb2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x000596E0 File Offset: 0x000578E0
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x000596EA File Offset: 0x000578EA
		internal virtual ToolStripStatusLabel ToolStripStatusLabel3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x000596F3 File Offset: 0x000578F3
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x000596FD File Offset: 0x000578FD
		internal virtual Timer Timer { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00059706 File Offset: 0x00057906
		// (set) Token: 0x06000837 RID: 2103 RVA: 0x00059710 File Offset: 0x00057910
		internal virtual ToolStripStatusLabel Tss_Lb3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x00059719 File Offset: 0x00057919
		// (set) Token: 0x06000839 RID: 2105 RVA: 0x00059723 File Offset: 0x00057923
		internal virtual ToolStripStatusLabel Tss_Lb4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x0005972C File Offset: 0x0005792C
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x00059738 File Offset: 0x00057938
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

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x0005977B File Offset: 0x0005797B
		// (set) Token: 0x0600083D RID: 2109 RVA: 0x00059785 File Offset: 0x00057985
		internal virtual ToolStripStatusLabel ToolStripStatusLabel5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x0005978E File Offset: 0x0005798E
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x00059798 File Offset: 0x00057998
		internal virtual ToolStripStatusLabel Tss_Lb5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x000597A1 File Offset: 0x000579A1
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x000597AB File Offset: 0x000579AB
		internal virtual ToolStripStatusLabel Tss_Lb6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x000597B4 File Offset: 0x000579B4
		// (set) Token: 0x06000843 RID: 2115 RVA: 0x000597BE File Offset: 0x000579BE
		internal virtual PictureBox Pb_Fundo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x000597C7 File Offset: 0x000579C7
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x000597D4 File Offset: 0x000579D4
		internal virtual Timer Logado
		{
			[CompilerGenerated]
			get
			{
				return this._Logado;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Logado_Tick);
				Timer logado = this._Logado;
				if (logado != null)
				{
					logado.Tick -= value2;
				}
				this._Logado = value;
				logado = this._Logado;
				if (logado != null)
				{
					logado.Tick += value2;
				}
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00059817 File Offset: 0x00057A17
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x00059821 File Offset: 0x00057A21
		internal virtual ToolStripStatusLabel minutos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x0005982A File Offset: 0x00057A2A
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x00059834 File Offset: 0x00057A34
		internal virtual ToolStripStatusLabel segundos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x0005983D File Offset: 0x00057A3D
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x00059847 File Offset: 0x00057A47
		internal virtual ToolStripStatusLabel horas { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x0600084C RID: 2124 RVA: 0x00059850 File Offset: 0x00057A50
		private void carregar()
		{
			this.Timer1_Timer();
			this.Timer.Tick += delegate(object a0, EventArgs a1)
			{
				this.actualizar_hora();
			};
			this.todos_bt_p_timeout();
			base.HorizontalScroll.Enabled = false;
			base.HorizontalScroll.Visible = false;
			try
			{
				foreach (object obj in base.Controls)
				{
					object ctl = RuntimeHelpers.GetObjectValue(obj);
					try
					{
						MdiClient ctlMDI = (MdiClient)ctl;
						ctlMDI.BackColor = Color.Gainsboro;
					}
					catch (InvalidCastException ex)
					{
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			int DesignScreenWidth = 1280;
			int DesignScreenHeight = 1024;
			int CurrentScreenWidth = Screen.PrimaryScreen.Bounds.Width;
			int CurrentScreenHeight = Screen.PrimaryScreen.Bounds.Height;
			double RatioX = (double)CurrentScreenWidth / (double)DesignScreenWidth;
			double RatioY = (double)CurrentScreenHeight / (double)DesignScreenHeight;
			try
			{
				foreach (object obj2 in base.Controls)
				{
					object iControl = RuntimeHelpers.GetObjectValue(obj2);
					object obj3 = iControl;
					bool canRead = obj3.GetType().GetProperty("Width").CanRead;
					if (canRead)
					{
						NewLateBinding.LateSet(obj3, null, "Width", new object[]
						{
							Conversions.ToInteger(Operators.MultiplyObject(NewLateBinding.LateGet(obj3, null, "Width", new object[0], null, null, null), RatioX))
						}, null, null);
					}
					bool canRead2 = obj3.GetType().GetProperty("Height").CanRead;
					if (canRead2)
					{
						NewLateBinding.LateSet(obj3, null, "Height", new object[]
						{
							Conversions.ToInteger(Operators.MultiplyObject(NewLateBinding.LateGet(obj3, null, "Height", new object[0], null, null, null), RatioY))
						}, null, null);
					}
					bool canRead3 = obj3.GetType().GetProperty("Top").CanRead;
					if (canRead3)
					{
						NewLateBinding.LateSet(obj3, null, "Top", new object[]
						{
							Conversions.ToInteger(Operators.MultiplyObject(NewLateBinding.LateGet(obj3, null, "Top", new object[0], null, null, null), RatioX))
						}, null, null);
					}
					bool canRead4 = obj3.GetType().GetProperty("Left").CanRead;
					if (canRead4)
					{
						NewLateBinding.LateSet(obj3, null, "Left", new object[]
						{
							Conversions.ToInteger(Operators.MultiplyObject(NewLateBinding.LateGet(obj3, null, "Left", new object[0], null, null, null), RatioY))
						}, null, null);
					}
				}
			}
			finally
			{
				IEnumerator enumerator2;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			this.Pb_Fundo.Size = new Size(563, 300);
			checked
			{
				this.Pb_Fundo.Left = base.ClientSize.Width / 2 - this.Pb_Fundo.Width / 2;
				this.Pb_Fundo.Top = base.ClientSize.Height / 2 - this.Pb_Fundo.Height / 2;
				bool flag = Operators.ConditionalCompareObjectEqual(this.tipo_utilizador, "Ass", false);
				if (flag)
				{
					this.SuporteTecnicoToolStripMenuItem.DropDownItems[0].Enabled = false;
					this.SuporteTecnicoToolStripMenuItem.DropDownItems[1].Enabled = false;
					this.SuporteTecnicoToolStripMenuItem.DropDownItems[2].Enabled = false;
					this.FicheirosToolStripMenuItem.DropDownItems[2].Enabled = false;
				}
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.tipo_utilizador, "Atu", false);
				if (flag2)
				{
					this.ConsumiveisToolStripMenuItem.DropDownItems[0].Enabled = false;
					this.ConsumiveisToolStripMenuItem.DropDownItems[3].Enabled = false;
					this.PapelToolStripMenuItem.DropDownItems[0].Enabled = false;
					this.ComputadoresToolStripMenuItem.DropDownItems[0].Enabled = false;
					this.ComputadoresToolStripMenuItem.DropDownItems[1].Enabled = false;
					this.ComputadoresToolStripMenuItem.DropDownItems[2].Enabled = false;
					this.SoftwareToolStripMenuItem.DropDownItems[0].Enabled = false;
					this.GestãoToolStripMenuItem.Enabled = false;
					this.DocumentosToolStripMenuItem.DropDownItems[0].Enabled = false;
					this.DocumentosToolStripMenuItem.DropDownItems[1].Enabled = false;
					this.FicheirosToolStripMenuItem.DropDownItems[1].Enabled = false;
					this.SuporteTecnicoToolStripMenuItem.DropDownItems[2].Enabled = false;
					bool flag3 = Operators.ConditionalCompareObjectEqual(this.atu_login, "JSantos", false);
					if (flag3)
					{
						this.SuporteTecnicoToolStripMenuItem.DropDownItems[0].Enabled = false;
						this.SuporteTecnicoToolStripMenuItem.DropDownItems[1].Enabled = false;
						this.SuporteTecnicoToolStripMenuItem.DropDownItems[2].Enabled = false;
						this.FicheirosToolStripMenuItem.DropDownItems[0].Enabled = false;
						this.FicheirosToolStripMenuItem.DropDownItems[1].Enabled = false;
						this.FicheirosToolStripMenuItem.DropDownItems[2].Enabled = false;
					}
				}
				base.Top = 0;
				base.Left = 0;
				base.Height = Screen.PrimaryScreen.WorkingArea.Height;
				base.Width = Screen.PrimaryScreen.WorkingArea.Width;
				this.Tss_Lb2.Text = Conversions.ToString(this.atu_login);
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00059E94 File Offset: 0x00058094
		public void actualizar_hora()
		{
			int horas = DateTime.Now.Hour;
			int minutos = DateTime.Now.Minute;
			int segundos = DateTime.Now.Second;
			string h = Conversions.ToString(horas);
			string i = Conversions.ToString(minutos);
			string s = Conversions.ToString(segundos);
			bool flag = horas < 10;
			if (flag)
			{
				h = "0" + horas.ToString();
			}
			bool flag2 = minutos < 10;
			if (flag2)
			{
				i = "0" + minutos.ToString();
			}
			bool flag3 = segundos < 10;
			if (flag3)
			{
				s = "0" + segundos.ToString();
			}
			this.Tss_Lb4.Text = string.Concat(new string[]
			{
				h,
				":",
				i,
				":",
				s
			});
			DateTime time = DateTime.Now;
			int currhour = time.Hour;
			int currminute = time.Minute;
			int ReportHour = 6;
			int ReportMinute = 0;
			bool flag4 = currhour == ReportHour && Conversions.ToDouble(i) == (double)ReportMinute;
			if (flag4)
			{
				Application.Exit();
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00059FBC File Offset: 0x000581BC
		public void todos_bt_p_timeout()
		{
			this.MenuStrip1.Click += this.timeout;
			this.DarEntradaDeMaterialToolStripMenuItem.Click += this.timeout;
			this.SaídaDeMaterialToolStripMenuItem.Click += this.timeout;
			this.HistoricosdemovimentosMaterialToolStripMenuItem.Click += this.timeout;
			this.AdicionarAlterarApagarMaterialToolStripMenuItem.Click += this.timeout;
			this.EntradaDePapelToolStripMenuItem.Click += this.timeout;
			this.SaídaDePapelToolStripMenuItem.Click += this.timeout;
			this.HistoricosdemovimentosPapelToolStripMenuItem.Click += this.timeout;
			this.EntradaDeComputadoresToolStripMenuItem.Click += this.timeout;
			this.EntradaDeMonitoresToolStripMenuItem.Click += this.timeout;
			this.EntradaDePeriféricosToolStripMenuItem.Click += this.timeout;
			this.HistóricoDeMovimentosPcsToolStripMenuItem.Click += this.timeout;
			this.EntradaDeSoftwareToolStripMenuItem.Click += this.timeout;
			this.HistóricoDeEntradasSoftwareToolStripMenuItem.Click += this.timeout;
			this.GestãoToolStripMenuItem.Click += this.timeout;
			this.OrçamentosToolStripMenuItem.Click += this.timeout;
			this.Enc_AguasToolStripMenuItem.Click += this.timeout;
			this.Enc_PapelToolStripMenuItem1.Click += this.timeout;
			this.Enc_ComputadoresToolStripMenuItem1.Click += this.timeout;
			this.FolhasInstalaçãoToolStripMenuItem.Click += this.timeout;
			this.AssistênciaToolStripMenuItem.Click += this.timeout;
			this.FolhasTratamentoToolStripMenuItem.Click += this.timeout;
			this.MaterialToolStripMenuItem.Click += this.timeout;
			this.ConsultaHistóricoPcsToolStripMenuItem.Click += this.timeout;
			this.HoráriosSAVToolStripMenuItem.Click += this.timeout;
			this.ListaIPsFixosToolStripMenuItem.Click += this.timeout;
			this.ListaTelefónicaToolStripMenuItem.Click += this.timeout;
			this.AlterarPasswordToolStripMenuItem.Click += this.timeout;
			this.MudarDeLoginToolStripMenuItem.Click += this.timeout;
			this.SobreToolStripMenuItem.Click += this.timeout;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0005A29A File Offset: 0x0005849A
		public void timeout(object sender, EventArgs e)
		{
			this.Timer_Timeout.Stop();
			this.Timer_Timeout.Interval = 3600000;
			this.Timer_Timeout.Start();
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0005A2C6 File Offset: 0x000584C6
		private void Timer_Timeout_Tick(object sender, EventArgs e)
		{
			this.Timer_Timeout.Stop();
			Application.Restart();
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0005A2DB File Offset: 0x000584DB
		private void Logado_Tick(object sender, EventArgs e)
		{
			this.Timer1_Timer();
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x0005A2E8 File Offset: 0x000584E8
		private void Timer1_Timer()
		{
			this.segundos.Text = Conversions.ToString(Conversions.ToDouble(this.segundos.Text) + 1.0);
			bool flag = Conversions.ToDouble(this.segundos.Text) == 59.0;
			if (flag)
			{
				this.minutos.Text = Conversions.ToString(Conversions.ToDouble(this.minutos.Text) + 1.0);
				this.segundos.Text = Conversions.ToString(0);
				bool flag2 = Conversions.ToDouble(this.minutos.Text) == 59.0;
				if (flag2)
				{
					this.horas.Text = Conversions.ToString(Conversions.ToDouble(this.horas.Text) + 1.0);
					this.minutos.Text = Conversions.ToString(0);
				}
			}
			int seconds = Conversions.ToInteger(this.segundos.Text);
			int minutes = Conversions.ToInteger(this.minutos.Text);
			int hours = Conversions.ToInteger(this.horas.Text);
			this.Tss_Lb6.Text = (string.Concat(new string[]
			{
				Strings.Format(hours, "00"),
				":",
				Strings.Format(minutes, "00"),
				":",
				Strings.Format(seconds, "00")
			}) ?? "");
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0005A480 File Offset: 0x00058680
		private void EntradaDePapelToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Papel.GroupBoxSaida.Visible = false;
			MyProject.Forms.Papel.GroupBoxEntrada.Visible = true;
			MyProject.Forms.Papel.MdiParent = this;
			MyProject.Forms.Papel.Show();
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0005A4DC File Offset: 0x000586DC
		private void SaídaDePapelToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Papel.GroupBoxSaida.Visible = true;
			MyProject.Forms.Papel.GroupBoxSaida.Enabled = true;
			MyProject.Forms.Papel.MdiParent = this;
			MyProject.Forms.Papel.Show();
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0005A538 File Offset: 0x00058738
		private void DarEntradaDeMaterialToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Material.GroupBoxSaida.Visible = false;
			MyProject.Forms.Material.GroupBoxEntrada.Visible = true;
			MyProject.Forms.Material.MdiParent = this;
			MyProject.Forms.Material.Show();
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0005A594 File Offset: 0x00058794
		private void SaídaDeMaterialToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Material.GroupBoxEntrada.Visible = false;
			MyProject.Forms.Material.GroupBoxSaida.Visible = true;
			MyProject.Forms.Material.MdiParent = this;
			MyProject.Forms.Material.Show();
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0005A5EF File Offset: 0x000587EF
		private void AdicionarAlterarApagarMaterialToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Material_Update.MdiParent = this;
			MyProject.Forms.Material_Update.Show();
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0005A613 File Offset: 0x00058813
		private void EntradaDeComputadoresToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Computadores.MdiParent = this;
			MyProject.Forms.Computadores.Show();
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0005A638 File Offset: 0x00058838
		private void EntradaDeMonitoresToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Computadores.Gb_computadores.Visible = false;
			MyProject.Forms.Computadores.Gb_perifericos.Visible = false;
			MyProject.Forms.Computadores.Gb_monitores.Visible = true;
			MyProject.Forms.Computadores.Gb_monitores.Location = new Point(12, 12);
			MyProject.Forms.Computadores.Mostrar_monitor();
			MyProject.Forms.Computadores.Height = 340;
			MyProject.Forms.Computadores.MdiParent = this;
			MyProject.Forms.Computadores.Show();
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0005A6EC File Offset: 0x000588EC
		private void EntradaDePeriféricosToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Computadores.Gb_computadores.Visible = false;
			MyProject.Forms.Computadores.Gb_monitores.Visible = false;
			MyProject.Forms.Computadores.Gb_perifericos.Visible = true;
			MyProject.Forms.Computadores.Mostrar_perifericos_s_monitor();
			MyProject.Forms.Computadores.Gb_perifericos.Location = new Point(12, 12);
			MyProject.Forms.Computadores.Height = 340;
			MyProject.Forms.Computadores.MdiParent = this;
			MyProject.Forms.Computadores.Show();
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0005A7A0 File Offset: 0x000589A0
		private void EntradaDeSoftwareToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Software.MdiParent = this;
			MyProject.Forms.Software.Show();
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0005A7C4 File Offset: 0x000589C4
		private void MaterialToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Material_Instalar.MdiParent = this;
			MyProject.Forms.Material_Instalar.Show();
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0005A7E8 File Offset: 0x000589E8
		private void ListaIPsFixosToolStripMenuItem_Click(object sender, EventArgs e)
		{
			string FilePath = "\\\\s312base06\\groups_beecloud\\atusbase\\REDE\\IPS.xls";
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

		// Token: 0x0600085E RID: 2142 RVA: 0x0005A8B8 File Offset: 0x00058AB8
		private void ListaTelefónicaToolStripMenuItem_Click(object sender, EventArgs e)
		{
			string FilePath = "\\\\s312base06\\groups_beecloud\\atusbase\\Telefone\\LISTA_ACTUALIZADA.xlsx";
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

		// Token: 0x0600085F RID: 2143 RVA: 0x0005A988 File Offset: 0x00058B88
		private void HoráriosSAVToolStripMenuItem_Click(object sender, EventArgs e)
		{
			string FilePath = "\\\\172.16.39.16\\Horarios_SAV\\HOR_" + this.ano + ".xls";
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

		// Token: 0x06000860 RID: 2144 RVA: 0x0005AA68 File Offset: 0x00058C68
		private void AlterarPasswordToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Pass_change.MdiParent = this;
			MyProject.Forms.Pass_change.Show();
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x000509AF File Offset: 0x0004EBAF
		private void FecharAplicativoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0005AA8C File Offset: 0x00058C8C
		private void HistoricosdemovimentosMaterialToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Material_Hist_Mov.MdiParent = this;
			MyProject.Forms.Material_Hist_Mov.Show();
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x000509AF File Offset: 0x0004EBAF
		private void Menu_App_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0005AAB0 File Offset: 0x00058CB0
		private void ListagensNocturnasToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Listagens_Nocturnas.Show();
			base.Enabled = false;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0005AACB File Offset: 0x00058CCB
		private void AssistênciaToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.BeeTool.MdiParent = this;
			MyProject.Forms.BeeTool.Show();
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0005AAF0 File Offset: 0x00058CF0
		private void ConsultaHistóricoPcsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			string FilePath = "\\\\s312base06\\groups_beecloud\\ad_stime\\Encomendas\\Enc_e_Licenças_ASAP\\Resumo_de_LICENÇAS\\HISTÓRICO_LICENÇAS_ASAP.xlsx";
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

		// Token: 0x06000867 RID: 2151 RVA: 0x0005ABC0 File Offset: 0x00058DC0
		private void HistóricoDeMovimentosPcsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Hist_Entrada_pc.MdiParent = this;
			MyProject.Forms.Hist_Entrada_pc.Show();
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0005ABE4 File Offset: 0x00058DE4
		private void FolhasInstalaçãoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Process.Start("EXPLORER", "\"\\\\s312base06\\groups_beecloud\\ad_stime\\FolhaInstalaçãoMaterialLicenças\\Inst_" + this.ano + "\"");
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0005AC07 File Offset: 0x00058E07
		private void HistoricosdemovimentosPapelToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Papel_Hist_Mov.MdiParent = this;
			MyProject.Forms.Papel_Hist_Mov.Show();
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0005AC2B File Offset: 0x00058E2B
		private void HistóricoDeEntradasSoftwareToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Hist_Entrada_Software.MdiParent = this;
			MyProject.Forms.Hist_Entrada_Software.Show();
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0005AC4F File Offset: 0x00058E4F
		private void FolhasTratamentoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Folha_Trat.MdiParent = this;
			MyProject.Forms.Folha_Trat.Show();
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0005AC73 File Offset: 0x00058E73
		private void MudarDeLoginToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Application.Restart();
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0005AC7C File Offset: 0x00058E7C
		private void GestãoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Gestao.MdiParent = this;
			MyProject.Forms.Gestao.Show();
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0005ACA0 File Offset: 0x00058EA0
		private void SobreToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.Sobre_BeeTool.MdiParent = this;
			MyProject.Forms.Sobre_BeeTool.Show();
		}

		// Token: 0x04000401 RID: 1025
		private object atu_login;

		// Token: 0x04000402 RID: 1026
		private object atu_nome;

		// Token: 0x04000403 RID: 1027
		private object tipo_utilizador;

		// Token: 0x04000404 RID: 1028
		public string strUser;

		// Token: 0x04000405 RID: 1029
		public string ano;
	}
}
