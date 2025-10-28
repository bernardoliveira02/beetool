using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool.My.Resources
{
	/// <summary>
	///   Uma classe de recurso de tipo de alta segurança, para pesquisar cadeias de caracteres localizadas etc.
	/// </summary>
	// Token: 0x02000005 RID: 5
	[StandardModule]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[HideModuleName]
	internal sealed class Resources
	{
		/// <summary>
		///   Retorna a instância de ResourceManager armazenada em cache usada por essa classe.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002198 File Offset: 0x00000398
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				bool flag = object.ReferenceEquals(Resources.resourceMan, null);
				if (flag)
				{
					ResourceManager temp = new ResourceManager("BeeTool.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = temp;
				}
				return Resources.resourceMan;
			}
		}

		/// <summary>
		///   Substitui a propriedade CurrentUICulture do thread atual para todas as
		///   pesquisas de recursos que usam essa classe de recurso de tipo de alta segurança.
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000021E0 File Offset: 0x000003E0
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000021F7 File Offset: 0x000003F7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002200 File Offset: 0x00000400
		internal static Bitmap _exit
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("_exit", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002234 File Offset: 0x00000434
		internal static Bitmap adobe_acrobat_dc_logo
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("adobe_acrobat_dc_logo", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002268 File Offset: 0x00000468
		internal static Bitmap bateria_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("bateria_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Icon semelhante a (Ícone).
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000229C File Offset: 0x0000049C
		internal static Icon Bee
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Bee", Resources.resourceCulture));
				return (Icon)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000022D0 File Offset: 0x000004D0
		internal static Bitmap Bee_logo_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Bee_logo_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002304 File Offset: 0x00000504
		internal static Bitmap Beecloud_logo
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Beecloud_logo", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002338 File Offset: 0x00000538
		internal static Bitmap Brico_logo_55
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Brico_logo_55", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000236C File Offset: 0x0000056C
		internal static Bitmap cabo_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("cabo_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000023A0 File Offset: 0x000005A0
		internal static Bitmap clean2_30
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("clean2_30", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000023D4 File Offset: 0x000005D4
		internal static Bitmap close_28
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("close_28", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002408 File Offset: 0x00000608
		internal static Bitmap copy_30
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("copy_30", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000243C File Offset: 0x0000063C
		internal static Bitmap disco_externo_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("disco_externo_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002470 File Offset: 0x00000670
		internal static Bitmap disco_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("disco_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000024A4 File Offset: 0x000006A4
		internal static Bitmap dock_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("dock_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000024D8 File Offset: 0x000006D8
		internal static Bitmap dvd_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("dvd_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000250C File Offset: 0x0000070C
		internal static Bitmap excel_30
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("excel_30", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002540 File Offset: 0x00000740
		internal static Bitmap exit2_30
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("exit2_30", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002574 File Offset: 0x00000774
		internal static Bitmap fechar
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("fechar", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000025A8 File Offset: 0x000007A8
		internal static Bitmap Fundo_Menu
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Fundo_Menu", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000025DC File Offset: 0x000007DC
		internal static Bitmap Fundo_Menu_New
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Fundo_Menu_New", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002610 File Offset: 0x00000810
		internal static Bitmap Immo_logo
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Immo_logo", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002644 File Offset: 0x00000844
		internal static Bitmap installer
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("installer", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002678 File Offset: 0x00000878
		internal static Bitmap KO_25x25
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("KO_25x25", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000026AC File Offset: 0x000008AC
		internal static Bitmap KO_45x45
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("KO_45x45", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000026E0 File Offset: 0x000008E0
		internal static Bitmap Logo_Fundo_transparent_new
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Logo_Fundo_transparent_new", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002714 File Offset: 0x00000914
		internal static Bitmap memoria_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("memoria_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002748 File Offset: 0x00000948
		internal static Bitmap Microsoft_Office_logo
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Microsoft_Office_logo", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000029 RID: 41 RVA: 0x0000277C File Offset: 0x0000097C
		internal static Bitmap Microsoft_SQL_Server_logo
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Microsoft_SQL_Server_logo", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000027B0 File Offset: 0x000009B0
		internal static Bitmap monitor_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("monitor_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000027E4 File Offset: 0x000009E4
		internal static Bitmap new_chamadas_30
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("new_chamadas_30", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002818 File Offset: 0x00000A18
		internal static Bitmap OK_25x25
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("OK_25x25", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000284C File Offset: 0x00000A4C
		internal static Bitmap OK_45x45
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("OK_45x45", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002880 File Offset: 0x00000A80
		internal static Bitmap papel_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("papel_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000028B4 File Offset: 0x00000AB4
		internal static Bitmap pc_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("pc_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000028E8 File Offset: 0x00000AE8
		internal static Bitmap photoshop_cc_logo
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("photoshop_cc_logo", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000291C File Offset: 0x00000B1C
		internal static Bitmap pilhas_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("pilhas_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002950 File Offset: 0x00000B50
		internal static Bitmap portatil
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("portatil", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002984 File Offset: 0x00000B84
		internal static Bitmap question_mark_25
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("question_mark_25", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000029B8 File Offset: 0x00000BB8
		internal static Bitmap rapport_30
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("rapport_30", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000029EC File Offset: 0x00000BEC
		internal static Bitmap rato_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("rato_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002A20 File Offset: 0x00000C20
		internal static Bitmap record_30
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("record_30", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002A54 File Offset: 0x00000C54
		internal static Bitmap Roady_logo
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Roady_logo", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002A88 File Offset: 0x00000C88
		internal static Bitmap tripla_transparent
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("tripla_transparent", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002ABC File Offset: 0x00000CBC
		internal static Bitmap users
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("users", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002AF0 File Offset: 0x00000CF0
		internal static Bitmap ver_chamadas_30
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("ver_chamadas_30", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		/// <summary>
		///   Consulta um recurso localizado do tipo System.Drawing.Bitmap.
		/// </summary>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002B24 File Offset: 0x00000D24
		internal static Bitmap windows_server_2012_logo
		{
			get
			{
				object obj = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("windows_server_2012_logo", Resources.resourceCulture));
				return (Bitmap)obj;
			}
		}

		// Token: 0x04000006 RID: 6
		private static ResourceManager resourceMan;

		// Token: 0x04000007 RID: 7
		private static CultureInfo resourceCulture;
	}
}
