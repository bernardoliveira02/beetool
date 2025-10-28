using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool.My
{
	// Token: 0x02000004 RID: 4
	[StandardModule]
	[HideModuleName]
	[GeneratedCode("MyTemplate", "11.0.0.0")]
	internal sealed class MyProject
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000210C File Offset: 0x0000030C
		[HelpKeyword("My.Computer")]
		internal static MyComputer Computer
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_ComputerObjectProvider.GetInstance;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002128 File Offset: 0x00000328
		[HelpKeyword("My.Application")]
		internal static MyApplication Application
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_AppObjectProvider.GetInstance;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002144 File Offset: 0x00000344
		[HelpKeyword("My.User")]
		internal static User User
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_UserObjectProvider.GetInstance;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002160 File Offset: 0x00000360
		[HelpKeyword("My.Forms")]
		internal static MyProject.MyForms Forms
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_MyFormsObjectProvider.GetInstance;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000217C File Offset: 0x0000037C
		[HelpKeyword("My.WebServices")]
		internal static MyProject.MyWebServices WebServices
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_MyWebServicesObjectProvider.GetInstance;
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly MyProject.ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new MyProject.ThreadSafeObjectProvider<MyComputer>();

		// Token: 0x04000002 RID: 2
		private static readonly MyProject.ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new MyProject.ThreadSafeObjectProvider<MyApplication>();

		// Token: 0x04000003 RID: 3
		private static readonly MyProject.ThreadSafeObjectProvider<User> m_UserObjectProvider = new MyProject.ThreadSafeObjectProvider<User>();

		// Token: 0x04000004 RID: 4
		private static MyProject.ThreadSafeObjectProvider<MyProject.MyForms> m_MyFormsObjectProvider = new MyProject.ThreadSafeObjectProvider<MyProject.MyForms>();

		// Token: 0x04000005 RID: 5
		private static readonly MyProject.ThreadSafeObjectProvider<MyProject.MyWebServices> m_MyWebServicesObjectProvider = new MyProject.ThreadSafeObjectProvider<MyProject.MyWebServices>();

		// Token: 0x0200002A RID: 42
		[EditorBrowsable(EditorBrowsableState.Never)]
		[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
		internal sealed class MyForms
		{
			// Token: 0x06000AC4 RID: 2756 RVA: 0x0006D110 File Offset: 0x0006B310
			[DebuggerHidden]
			private static T Create__Instance__<T>(T Instance) where T : Form, new()
			{
				bool flag = Instance == null || Instance.IsDisposed;
				if (flag)
				{
					bool flag2 = MyProject.MyForms.m_FormBeingCreated != null;
					if (flag2)
					{
						bool flag3 = MyProject.MyForms.m_FormBeingCreated.ContainsKey(typeof(T));
						if (flag3)
						{
							throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate", new string[0]));
						}
					}
					else
					{
						MyProject.MyForms.m_FormBeingCreated = new Hashtable();
					}
					MyProject.MyForms.m_FormBeingCreated.Add(typeof(T), null);
					try
					{
						return Activator.CreateInstance<T>();
					}
					catch (TargetInvocationException ex) when (ex.InnerException != null)
					{
						string BetterMessage = Utils.GetResourceString("WinForms_SeeInnerException", new string[]
						{
							ex.InnerException.Message
						});
						throw new InvalidOperationException(BetterMessage, ex.InnerException);
					}
					finally
					{
						MyProject.MyForms.m_FormBeingCreated.Remove(typeof(T));
					}
				}
				return Instance;
			}

			// Token: 0x06000AC5 RID: 2757 RVA: 0x0006D238 File Offset: 0x0006B438
			[DebuggerHidden]
			private void Dispose__Instance__<T>(ref T instance) where T : Form
			{
				instance.Dispose();
				instance = default(T);
			}

			// Token: 0x06000AC6 RID: 2758 RVA: 0x0006D24F File Offset: 0x0006B44F
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public MyForms()
			{
			}

			// Token: 0x06000AC7 RID: 2759 RVA: 0x0006D25C File Offset: 0x0006B45C
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override bool Equals(object o)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(o));
			}

			// Token: 0x06000AC8 RID: 2760 RVA: 0x0006D27C File Offset: 0x0006B47C
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x06000AC9 RID: 2761 RVA: 0x0006D294 File Offset: 0x0006B494
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal new Type GetType()
			{
				return typeof(MyProject.MyForms);
			}

			// Token: 0x06000ACA RID: 2762 RVA: 0x0006D2B0 File Offset: 0x0006B4B0
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override string ToString()
			{
				return base.ToString();
			}

			// Token: 0x17000401 RID: 1025
			// (get) Token: 0x06000ACB RID: 2763 RVA: 0x0006D2C8 File Offset: 0x0006B4C8
			// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x0006D5F2 File Offset: 0x0006B7F2
			public BeeTool BeeTool
			{
				[DebuggerHidden]
				get
				{
					this.m_BeeTool = MyProject.MyForms.Create__Instance__<BeeTool>(this.m_BeeTool);
					return this.m_BeeTool;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_BeeTool)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<BeeTool>(ref this.m_BeeTool);
					}
				}
			}

			// Token: 0x17000402 RID: 1026
			// (get) Token: 0x06000ACC RID: 2764 RVA: 0x0006D2E3 File Offset: 0x0006B4E3
			// (set) Token: 0x06000AEA RID: 2794 RVA: 0x0006D61E File Offset: 0x0006B81E
			public BeeTool_Admin BeeTool_Admin
			{
				[DebuggerHidden]
				get
				{
					this.m_BeeTool_Admin = MyProject.MyForms.Create__Instance__<BeeTool_Admin>(this.m_BeeTool_Admin);
					return this.m_BeeTool_Admin;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_BeeTool_Admin)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<BeeTool_Admin>(ref this.m_BeeTool_Admin);
					}
				}
			}

			// Token: 0x17000403 RID: 1027
			// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0006D2FE File Offset: 0x0006B4FE
			// (set) Token: 0x06000AEB RID: 2795 RVA: 0x0006D64A File Offset: 0x0006B84A
			public Chamadas Chamadas
			{
				[DebuggerHidden]
				get
				{
					this.m_Chamadas = MyProject.MyForms.Create__Instance__<Chamadas>(this.m_Chamadas);
					return this.m_Chamadas;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Chamadas)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Chamadas>(ref this.m_Chamadas);
					}
				}
			}

			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x06000ACE RID: 2766 RVA: 0x0006D319 File Offset: 0x0006B519
			// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0006D676 File Offset: 0x0006B876
			public Computadores Computadores
			{
				[DebuggerHidden]
				get
				{
					this.m_Computadores = MyProject.MyForms.Create__Instance__<Computadores>(this.m_Computadores);
					return this.m_Computadores;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Computadores)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Computadores>(ref this.m_Computadores);
					}
				}
			}

			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x06000ACF RID: 2767 RVA: 0x0006D334 File Offset: 0x0006B534
			// (set) Token: 0x06000AED RID: 2797 RVA: 0x0006D6A2 File Offset: 0x0006B8A2
			public Computadores_observ Computadores_observ
			{
				[DebuggerHidden]
				get
				{
					this.m_Computadores_observ = MyProject.MyForms.Create__Instance__<Computadores_observ>(this.m_Computadores_observ);
					return this.m_Computadores_observ;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Computadores_observ)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Computadores_observ>(ref this.m_Computadores_observ);
					}
				}
			}

			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x0006D34F File Offset: 0x0006B54F
			// (set) Token: 0x06000AEE RID: 2798 RVA: 0x0006D6CE File Offset: 0x0006B8CE
			public Folha_Trat Folha_Trat
			{
				[DebuggerHidden]
				get
				{
					this.m_Folha_Trat = MyProject.MyForms.Create__Instance__<Folha_Trat>(this.m_Folha_Trat);
					return this.m_Folha_Trat;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Folha_Trat)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Folha_Trat>(ref this.m_Folha_Trat);
					}
				}
			}

			// Token: 0x17000407 RID: 1031
			// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0006D36A File Offset: 0x0006B56A
			// (set) Token: 0x06000AEF RID: 2799 RVA: 0x0006D6FA File Offset: 0x0006B8FA
			public Folha_Trat_J1 Folha_Trat_J1
			{
				[DebuggerHidden]
				get
				{
					this.m_Folha_Trat_J1 = MyProject.MyForms.Create__Instance__<Folha_Trat_J1>(this.m_Folha_Trat_J1);
					return this.m_Folha_Trat_J1;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Folha_Trat_J1)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Folha_Trat_J1>(ref this.m_Folha_Trat_J1);
					}
				}
			}

			// Token: 0x17000408 RID: 1032
			// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x0006D385 File Offset: 0x0006B585
			// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x0006D726 File Offset: 0x0006B926
			public Folha_Trat_J2 Folha_Trat_J2
			{
				[DebuggerHidden]
				get
				{
					this.m_Folha_Trat_J2 = MyProject.MyForms.Create__Instance__<Folha_Trat_J2>(this.m_Folha_Trat_J2);
					return this.m_Folha_Trat_J2;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Folha_Trat_J2)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Folha_Trat_J2>(ref this.m_Folha_Trat_J2);
					}
				}
			}

			// Token: 0x17000409 RID: 1033
			// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x0006D3A0 File Offset: 0x0006B5A0
			// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x0006D752 File Offset: 0x0006B952
			public Folha_Trat_N Folha_Trat_N
			{
				[DebuggerHidden]
				get
				{
					this.m_Folha_Trat_N = MyProject.MyForms.Create__Instance__<Folha_Trat_N>(this.m_Folha_Trat_N);
					return this.m_Folha_Trat_N;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Folha_Trat_N)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Folha_Trat_N>(ref this.m_Folha_Trat_N);
					}
				}
			}

			// Token: 0x1700040A RID: 1034
			// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x0006D3BB File Offset: 0x0006B5BB
			// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x0006D77E File Offset: 0x0006B97E
			public Gestao Gestao
			{
				[DebuggerHidden]
				get
				{
					this.m_Gestao = MyProject.MyForms.Create__Instance__<Gestao>(this.m_Gestao);
					return this.m_Gestao;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Gestao)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Gestao>(ref this.m_Gestao);
					}
				}
			}

			// Token: 0x1700040B RID: 1035
			// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0006D3D6 File Offset: 0x0006B5D6
			// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x0006D7AA File Offset: 0x0006B9AA
			public Hist_Entrada_pc Hist_Entrada_pc
			{
				[DebuggerHidden]
				get
				{
					this.m_Hist_Entrada_pc = MyProject.MyForms.Create__Instance__<Hist_Entrada_pc>(this.m_Hist_Entrada_pc);
					return this.m_Hist_Entrada_pc;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Hist_Entrada_pc)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Hist_Entrada_pc>(ref this.m_Hist_Entrada_pc);
					}
				}
			}

			// Token: 0x1700040C RID: 1036
			// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x0006D3F1 File Offset: 0x0006B5F1
			// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x0006D7D6 File Offset: 0x0006B9D6
			public Hist_Entrada_Software Hist_Entrada_Software
			{
				[DebuggerHidden]
				get
				{
					this.m_Hist_Entrada_Software = MyProject.MyForms.Create__Instance__<Hist_Entrada_Software>(this.m_Hist_Entrada_Software);
					return this.m_Hist_Entrada_Software;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Hist_Entrada_Software)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Hist_Entrada_Software>(ref this.m_Hist_Entrada_Software);
					}
				}
			}

			// Token: 0x1700040D RID: 1037
			// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x0006D40C File Offset: 0x0006B60C
			// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x0006D802 File Offset: 0x0006BA02
			public Listagens_Nocturnas Listagens_Nocturnas
			{
				[DebuggerHidden]
				get
				{
					this.m_Listagens_Nocturnas = MyProject.MyForms.Create__Instance__<Listagens_Nocturnas>(this.m_Listagens_Nocturnas);
					return this.m_Listagens_Nocturnas;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Listagens_Nocturnas)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Listagens_Nocturnas>(ref this.m_Listagens_Nocturnas);
					}
				}
			}

			// Token: 0x1700040E RID: 1038
			// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0006D427 File Offset: 0x0006B627
			// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x0006D82E File Offset: 0x0006BA2E
			public Login Login
			{
				[DebuggerHidden]
				get
				{
					this.m_Login = MyProject.MyForms.Create__Instance__<Login>(this.m_Login);
					return this.m_Login;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Login)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Login>(ref this.m_Login);
					}
				}
			}

			// Token: 0x1700040F RID: 1039
			// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0006D442 File Offset: 0x0006B642
			// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x0006D85A File Offset: 0x0006BA5A
			public Material Material
			{
				[DebuggerHidden]
				get
				{
					this.m_Material = MyProject.MyForms.Create__Instance__<Material>(this.m_Material);
					return this.m_Material;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Material)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Material>(ref this.m_Material);
					}
				}
			}

			// Token: 0x17000410 RID: 1040
			// (get) Token: 0x06000ADA RID: 2778 RVA: 0x0006D45D File Offset: 0x0006B65D
			// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x0006D886 File Offset: 0x0006BA86
			public Material_Hist_Mov Material_Hist_Mov
			{
				[DebuggerHidden]
				get
				{
					this.m_Material_Hist_Mov = MyProject.MyForms.Create__Instance__<Material_Hist_Mov>(this.m_Material_Hist_Mov);
					return this.m_Material_Hist_Mov;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Material_Hist_Mov)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Material_Hist_Mov>(ref this.m_Material_Hist_Mov);
					}
				}
			}

			// Token: 0x17000411 RID: 1041
			// (get) Token: 0x06000ADB RID: 2779 RVA: 0x0006D478 File Offset: 0x0006B678
			// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x0006D8B2 File Offset: 0x0006BAB2
			public Material_Instalar Material_Instalar
			{
				[DebuggerHidden]
				get
				{
					this.m_Material_Instalar = MyProject.MyForms.Create__Instance__<Material_Instalar>(this.m_Material_Instalar);
					return this.m_Material_Instalar;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Material_Instalar)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Material_Instalar>(ref this.m_Material_Instalar);
					}
				}
			}

			// Token: 0x17000412 RID: 1042
			// (get) Token: 0x06000ADC RID: 2780 RVA: 0x0006D493 File Offset: 0x0006B693
			// (set) Token: 0x06000AFA RID: 2810 RVA: 0x0006D8DE File Offset: 0x0006BADE
			public Material_Update Material_Update
			{
				[DebuggerHidden]
				get
				{
					this.m_Material_Update = MyProject.MyForms.Create__Instance__<Material_Update>(this.m_Material_Update);
					return this.m_Material_Update;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Material_Update)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Material_Update>(ref this.m_Material_Update);
					}
				}
			}

			// Token: 0x17000413 RID: 1043
			// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0006D4AE File Offset: 0x0006B6AE
			// (set) Token: 0x06000AFB RID: 2811 RVA: 0x0006D90A File Offset: 0x0006BB0A
			public Menu_app Menu_app
			{
				[DebuggerHidden]
				get
				{
					this.m_Menu_app = MyProject.MyForms.Create__Instance__<Menu_app>(this.m_Menu_app);
					return this.m_Menu_app;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Menu_app)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Menu_app>(ref this.m_Menu_app);
					}
				}
			}

			// Token: 0x17000414 RID: 1044
			// (get) Token: 0x06000ADE RID: 2782 RVA: 0x0006D4C9 File Offset: 0x0006B6C9
			// (set) Token: 0x06000AFC RID: 2812 RVA: 0x0006D936 File Offset: 0x0006BB36
			public mostrar_chamadas mostrar_chamadas
			{
				[DebuggerHidden]
				get
				{
					this.m_mostrar_chamadas = MyProject.MyForms.Create__Instance__<mostrar_chamadas>(this.m_mostrar_chamadas);
					return this.m_mostrar_chamadas;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_mostrar_chamadas)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<mostrar_chamadas>(ref this.m_mostrar_chamadas);
					}
				}
			}

			// Token: 0x17000415 RID: 1045
			// (get) Token: 0x06000ADF RID: 2783 RVA: 0x0006D4E4 File Offset: 0x0006B6E4
			// (set) Token: 0x06000AFD RID: 2813 RVA: 0x0006D962 File Offset: 0x0006BB62
			public Mostrar_Material_Inst Mostrar_Material_Inst
			{
				[DebuggerHidden]
				get
				{
					this.m_Mostrar_Material_Inst = MyProject.MyForms.Create__Instance__<Mostrar_Material_Inst>(this.m_Mostrar_Material_Inst);
					return this.m_Mostrar_Material_Inst;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Mostrar_Material_Inst)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Mostrar_Material_Inst>(ref this.m_Mostrar_Material_Inst);
					}
				}
			}

			// Token: 0x17000416 RID: 1046
			// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0006D4FF File Offset: 0x0006B6FF
			// (set) Token: 0x06000AFE RID: 2814 RVA: 0x0006D98E File Offset: 0x0006BB8E
			public Papel Papel
			{
				[DebuggerHidden]
				get
				{
					this.m_Papel = MyProject.MyForms.Create__Instance__<Papel>(this.m_Papel);
					return this.m_Papel;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Papel)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Papel>(ref this.m_Papel);
					}
				}
			}

			// Token: 0x17000417 RID: 1047
			// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0006D51A File Offset: 0x0006B71A
			// (set) Token: 0x06000AFF RID: 2815 RVA: 0x0006D9BA File Offset: 0x0006BBBA
			public Papel_Hist_Mov Papel_Hist_Mov
			{
				[DebuggerHidden]
				get
				{
					this.m_Papel_Hist_Mov = MyProject.MyForms.Create__Instance__<Papel_Hist_Mov>(this.m_Papel_Hist_Mov);
					return this.m_Papel_Hist_Mov;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Papel_Hist_Mov)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Papel_Hist_Mov>(ref this.m_Papel_Hist_Mov);
					}
				}
			}

			// Token: 0x17000418 RID: 1048
			// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x0006D535 File Offset: 0x0006B735
			// (set) Token: 0x06000B00 RID: 2816 RVA: 0x0006D9E6 File Offset: 0x0006BBE6
			public Pass_change Pass_change
			{
				[DebuggerHidden]
				get
				{
					this.m_Pass_change = MyProject.MyForms.Create__Instance__<Pass_change>(this.m_Pass_change);
					return this.m_Pass_change;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Pass_change)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Pass_change>(ref this.m_Pass_change);
					}
				}
			}

			// Token: 0x17000419 RID: 1049
			// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x0006D550 File Offset: 0x0006B750
			// (set) Token: 0x06000B01 RID: 2817 RVA: 0x0006DA12 File Offset: 0x0006BC12
			public Sobre_BeeTool Sobre_BeeTool
			{
				[DebuggerHidden]
				get
				{
					this.m_Sobre_BeeTool = MyProject.MyForms.Create__Instance__<Sobre_BeeTool>(this.m_Sobre_BeeTool);
					return this.m_Sobre_BeeTool;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Sobre_BeeTool)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Sobre_BeeTool>(ref this.m_Sobre_BeeTool);
					}
				}
			}

			// Token: 0x1700041A RID: 1050
			// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x0006D56B File Offset: 0x0006B76B
			// (set) Token: 0x06000B02 RID: 2818 RVA: 0x0006DA3E File Offset: 0x0006BC3E
			public Software Software
			{
				[DebuggerHidden]
				get
				{
					this.m_Software = MyProject.MyForms.Create__Instance__<Software>(this.m_Software);
					return this.m_Software;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Software)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Software>(ref this.m_Software);
					}
				}
			}

			// Token: 0x1700041B RID: 1051
			// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x0006D586 File Offset: 0x0006B786
			// (set) Token: 0x06000B03 RID: 2819 RVA: 0x0006DA6A File Offset: 0x0006BC6A
			public Teclado Teclado
			{
				[DebuggerHidden]
				get
				{
					this.m_Teclado = MyProject.MyForms.Create__Instance__<Teclado>(this.m_Teclado);
					return this.m_Teclado;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Teclado)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Teclado>(ref this.m_Teclado);
					}
				}
			}

			// Token: 0x1700041C RID: 1052
			// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x0006D5A1 File Offset: 0x0006B7A1
			// (set) Token: 0x06000B04 RID: 2820 RVA: 0x0006DA96 File Offset: 0x0006BC96
			public Telef_Pdv Telef_Pdv
			{
				[DebuggerHidden]
				get
				{
					this.m_Telef_Pdv = MyProject.MyForms.Create__Instance__<Telef_Pdv>(this.m_Telef_Pdv);
					return this.m_Telef_Pdv;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Telef_Pdv)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Telef_Pdv>(ref this.m_Telef_Pdv);
					}
				}
			}

			// Token: 0x1700041D RID: 1053
			// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x0006D5BC File Offset: 0x0006B7BC
			// (set) Token: 0x06000B05 RID: 2821 RVA: 0x0006DAC2 File Offset: 0x0006BCC2
			public Util Util
			{
				[DebuggerHidden]
				get
				{
					this.m_Util = MyProject.MyForms.Create__Instance__<Util>(this.m_Util);
					return this.m_Util;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Util)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Util>(ref this.m_Util);
					}
				}
			}

			// Token: 0x1700041E RID: 1054
			// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x0006D5D7 File Offset: 0x0006B7D7
			// (set) Token: 0x06000B06 RID: 2822 RVA: 0x0006DAEE File Offset: 0x0006BCEE
			public Util_sav_edit Util_sav_edit
			{
				[DebuggerHidden]
				get
				{
					this.m_Util_sav_edit = MyProject.MyForms.Create__Instance__<Util_sav_edit>(this.m_Util_sav_edit);
					return this.m_Util_sav_edit;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Util_sav_edit)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Util_sav_edit>(ref this.m_Util_sav_edit);
					}
				}
			}

			// Token: 0x040004EE RID: 1262
			[ThreadStatic]
			private static Hashtable m_FormBeingCreated;

			// Token: 0x040004EF RID: 1263
			[EditorBrowsable(EditorBrowsableState.Never)]
			public BeeTool m_BeeTool;

			// Token: 0x040004F0 RID: 1264
			[EditorBrowsable(EditorBrowsableState.Never)]
			public BeeTool_Admin m_BeeTool_Admin;

			// Token: 0x040004F1 RID: 1265
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Chamadas m_Chamadas;

			// Token: 0x040004F2 RID: 1266
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Computadores m_Computadores;

			// Token: 0x040004F3 RID: 1267
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Computadores_observ m_Computadores_observ;

			// Token: 0x040004F4 RID: 1268
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Folha_Trat m_Folha_Trat;

			// Token: 0x040004F5 RID: 1269
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Folha_Trat_J1 m_Folha_Trat_J1;

			// Token: 0x040004F6 RID: 1270
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Folha_Trat_J2 m_Folha_Trat_J2;

			// Token: 0x040004F7 RID: 1271
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Folha_Trat_N m_Folha_Trat_N;

			// Token: 0x040004F8 RID: 1272
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Gestao m_Gestao;

			// Token: 0x040004F9 RID: 1273
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Hist_Entrada_pc m_Hist_Entrada_pc;

			// Token: 0x040004FA RID: 1274
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Hist_Entrada_Software m_Hist_Entrada_Software;

			// Token: 0x040004FB RID: 1275
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Listagens_Nocturnas m_Listagens_Nocturnas;

			// Token: 0x040004FC RID: 1276
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Login m_Login;

			// Token: 0x040004FD RID: 1277
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Material m_Material;

			// Token: 0x040004FE RID: 1278
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Material_Hist_Mov m_Material_Hist_Mov;

			// Token: 0x040004FF RID: 1279
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Material_Instalar m_Material_Instalar;

			// Token: 0x04000500 RID: 1280
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Material_Update m_Material_Update;

			// Token: 0x04000501 RID: 1281
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Menu_app m_Menu_app;

			// Token: 0x04000502 RID: 1282
			[EditorBrowsable(EditorBrowsableState.Never)]
			public mostrar_chamadas m_mostrar_chamadas;

			// Token: 0x04000503 RID: 1283
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Mostrar_Material_Inst m_Mostrar_Material_Inst;

			// Token: 0x04000504 RID: 1284
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Papel m_Papel;

			// Token: 0x04000505 RID: 1285
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Papel_Hist_Mov m_Papel_Hist_Mov;

			// Token: 0x04000506 RID: 1286
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Pass_change m_Pass_change;

			// Token: 0x04000507 RID: 1287
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Sobre_BeeTool m_Sobre_BeeTool;

			// Token: 0x04000508 RID: 1288
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Software m_Software;

			// Token: 0x04000509 RID: 1289
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Teclado m_Teclado;

			// Token: 0x0400050A RID: 1290
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Telef_Pdv m_Telef_Pdv;

			// Token: 0x0400050B RID: 1291
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Util m_Util;

			// Token: 0x0400050C RID: 1292
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Util_sav_edit m_Util_sav_edit;
		}

		// Token: 0x0200002B RID: 43
		[EditorBrowsable(EditorBrowsableState.Never)]
		[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
		internal sealed class MyWebServices
		{
			// Token: 0x06000B07 RID: 2823 RVA: 0x0006DB1C File Offset: 0x0006BD1C
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public override bool Equals(object o)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(o));
			}

			// Token: 0x06000B08 RID: 2824 RVA: 0x0006DB3C File Offset: 0x0006BD3C
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x06000B09 RID: 2825 RVA: 0x0006DB54 File Offset: 0x0006BD54
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			internal new Type GetType()
			{
				return typeof(MyProject.MyWebServices);
			}

			// Token: 0x06000B0A RID: 2826 RVA: 0x0006DB70 File Offset: 0x0006BD70
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public override string ToString()
			{
				return base.ToString();
			}

			// Token: 0x06000B0B RID: 2827 RVA: 0x0006DB88 File Offset: 0x0006BD88
			[DebuggerHidden]
			private static T Create__Instance__<T>(T instance) where T : new()
			{
				bool flag = instance == null;
				T Create__Instance__;
				if (flag)
				{
					Create__Instance__ = Activator.CreateInstance<T>();
				}
				else
				{
					Create__Instance__ = instance;
				}
				return Create__Instance__;
			}

			// Token: 0x06000B0C RID: 2828 RVA: 0x0006DBB1 File Offset: 0x0006BDB1
			[DebuggerHidden]
			private void Dispose__Instance__<T>(ref T instance)
			{
				instance = default(T);
			}

			// Token: 0x06000B0D RID: 2829 RVA: 0x0006D24F File Offset: 0x0006B44F
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public MyWebServices()
			{
			}
		}

		// Token: 0x0200002C RID: 44
		[EditorBrowsable(EditorBrowsableState.Never)]
		[ComVisible(false)]
		internal sealed class ThreadSafeObjectProvider<T> where T : new()
		{
			// Token: 0x1700041F RID: 1055
			// (get) Token: 0x06000B0E RID: 2830 RVA: 0x0006DBBC File Offset: 0x0006BDBC
			internal T GetInstance
			{
				[DebuggerHidden]
				get
				{
					bool flag = MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue == null;
					if (flag)
					{
						MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue = Activator.CreateInstance<T>();
					}
					return MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue;
				}
			}

			// Token: 0x06000B0F RID: 2831 RVA: 0x0006D24F File Offset: 0x0006B44F
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public ThreadSafeObjectProvider()
			{
			}

			// Token: 0x0400050D RID: 1293
			[CompilerGenerated]
			[ThreadStatic]
			private static T m_ThreadStaticValue;
		}
	}
}
