using System;
using System.ComponentModel;
using System.Data;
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
	// Token: 0x0200000D RID: 13
	[DesignerGenerated]
	public partial class Computadores : Form
	{
		// Token: 0x060000EA RID: 234 RVA: 0x00008E4C File Offset: 0x0000704C
		public Computadores()
		{
			base.Load += this.Computadores_Load;
			base.FormClosing += delegate(object a0, FormClosingEventArgs a1)
			{
				this.Fechar();
			};
			this.atu_login = MyProject.Forms.Login.atu_login;
			this.sqlstr = "select tipo_material, quantidade from material";
			this.sqlstr2 = "select tipo_material, quantidade, codigo, operacao, atu, data_hora from material_logs";
			this.ds = new DataSet();
			this.InitializeComponent();
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000DAF8 File Offset: 0x0000BCF8
		// (set) Token: 0x060000EE RID: 238 RVA: 0x0000DB02 File Offset: 0x0000BD02
		internal virtual GroupBox Gb_computadores { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0000DB0B File Offset: 0x0000BD0B
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000DB15 File Offset: 0x0000BD15
		internal virtual TextBox Tb_pn_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000DB1E File Offset: 0x0000BD1E
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000DB28 File Offset: 0x0000BD28
		internal virtual Button InserirComputador
		{
			[CompilerGenerated]
			get
			{
				return this._InserirComputador;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirComputador_Click);
				Button inserirComputador = this._InserirComputador;
				if (inserirComputador != null)
				{
					inserirComputador.Click -= value2;
				}
				this._InserirComputador = value;
				inserirComputador = this._InserirComputador;
				if (inserirComputador != null)
				{
					inserirComputador.Click += value2;
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000DB6B File Offset: 0x0000BD6B
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000DB78 File Offset: 0x0000BD78
		internal virtual CheckBox Ckb_compra_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_compra_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Ckb_compra_pc_CheckedChanged);
				CheckBox ckb_compra_pc = this._Ckb_compra_pc;
				if (ckb_compra_pc != null)
				{
					ckb_compra_pc.CheckedChanged -= value2;
				}
				this._Ckb_compra_pc = value;
				ckb_compra_pc = this._Ckb_compra_pc;
				if (ckb_compra_pc != null)
				{
					ckb_compra_pc.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000DBBB File Offset: 0x0000BDBB
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000DBC5 File Offset: 0x0000BDC5
		internal virtual Label Lb_datacompra_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000DBCE File Offset: 0x0000BDCE
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000DBD8 File Offset: 0x0000BDD8
		internal virtual DateTimePicker Dtpicker_compra_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000DBE1 File Offset: 0x0000BDE1
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000DBEB File Offset: 0x0000BDEB
		internal virtual Label Lb_empresa_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000DBF4 File Offset: 0x0000BDF4
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0000DC00 File Offset: 0x0000BE00
		internal virtual ComboBox Cb_departamento_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_departamento_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_departamento_pc_SelectedIndexChanged);
				ComboBox cb_departamento_pc = this._Cb_departamento_pc;
				if (cb_departamento_pc != null)
				{
					cb_departamento_pc.SelectedIndexChanged -= value2;
				}
				this._Cb_departamento_pc = value;
				cb_departamento_pc = this._Cb_departamento_pc;
				if (cb_departamento_pc != null)
				{
					cb_departamento_pc.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000DC43 File Offset: 0x0000BE43
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000DC4D File Offset: 0x0000BE4D
		internal virtual Label Lb_departamento_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000DC56 File Offset: 0x0000BE56
		// (set) Token: 0x06000100 RID: 256 RVA: 0x0000DC60 File Offset: 0x0000BE60
		internal virtual Label Lb_utilizador_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000DC69 File Offset: 0x0000BE69
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0000DC74 File Offset: 0x0000BE74
		internal virtual TextBox Tb_utilizador_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_utilizador_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_utilizador_pc_mouseclick);
				TextBox tb_utilizador_pc = this._Tb_utilizador_pc;
				if (tb_utilizador_pc != null)
				{
					tb_utilizador_pc.MouseClick -= value2;
				}
				this._Tb_utilizador_pc = value;
				tb_utilizador_pc = this._Tb_utilizador_pc;
				if (tb_utilizador_pc != null)
				{
					tb_utilizador_pc.MouseClick += value2;
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000DCB7 File Offset: 0x0000BEB7
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000DCC1 File Offset: 0x0000BEC1
		internal virtual Label Lb_sn_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000DCCA File Offset: 0x0000BECA
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		internal virtual TextBox Tb_sn_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000DCDD File Offset: 0x0000BEDD
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000DCE7 File Offset: 0x0000BEE7
		internal virtual Label Lb_pn_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000DCFC File Offset: 0x0000BEFC
		internal virtual ComboBox Cb_modelo_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_modelo_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_modelo_pc_SelectedIndexChanged);
				ComboBox cb_modelo_pc = this._Cb_modelo_pc;
				if (cb_modelo_pc != null)
				{
					cb_modelo_pc.SelectedIndexChanged -= value2;
				}
				this._Cb_modelo_pc = value;
				cb_modelo_pc = this._Cb_modelo_pc;
				if (cb_modelo_pc != null)
				{
					cb_modelo_pc.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000DD3F File Offset: 0x0000BF3F
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000DD49 File Offset: 0x0000BF49
		internal virtual Label Lb_modelo_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000DD52 File Offset: 0x0000BF52
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000DD5C File Offset: 0x0000BF5C
		internal virtual ComboBox Cb_marca_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_marca_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_marca_pc_SelectedIndexChanged);
				ComboBox cb_marca_pc = this._Cb_marca_pc;
				if (cb_marca_pc != null)
				{
					cb_marca_pc.SelectedIndexChanged -= value2;
				}
				this._Cb_marca_pc = value;
				cb_marca_pc = this._Cb_marca_pc;
				if (cb_marca_pc != null)
				{
					cb_marca_pc.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000DD9F File Offset: 0x0000BF9F
		// (set) Token: 0x06000110 RID: 272 RVA: 0x0000DDA9 File Offset: 0x0000BFA9
		internal virtual Label Lb_marca_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000111 RID: 273 RVA: 0x0000DDB2 File Offset: 0x0000BFB2
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000DDBC File Offset: 0x0000BFBC
		internal virtual RadioButton Rb_portatil
		{
			[CompilerGenerated]
			get
			{
				return this._Rb_portatil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_portatil_CheckedChanged);
				RadioButton rb_portatil = this._Rb_portatil;
				if (rb_portatil != null)
				{
					rb_portatil.CheckedChanged -= value2;
				}
				this._Rb_portatil = value;
				rb_portatil = this._Rb_portatil;
				if (rb_portatil != null)
				{
					rb_portatil.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000DDFF File Offset: 0x0000BFFF
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000DE0C File Offset: 0x0000C00C
		internal virtual RadioButton Rb_fixo
		{
			[CompilerGenerated]
			get
			{
				return this._Rb_fixo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_fixo_CheckedChanged);
				RadioButton rb_fixo = this._Rb_fixo;
				if (rb_fixo != null)
				{
					rb_fixo.CheckedChanged -= value2;
				}
				this._Rb_fixo = value;
				rb_fixo = this._Rb_fixo;
				if (rb_fixo != null)
				{
					rb_fixo.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000DE4F File Offset: 0x0000C04F
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000DE59 File Offset: 0x0000C059
		internal virtual Label Lb_ref_licenc_office { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000DE62 File Offset: 0x0000C062
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000DE6C File Offset: 0x0000C06C
		internal virtual TextBox Tb_ref_licenc_office { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000DE75 File Offset: 0x0000C075
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000DE80 File Offset: 0x0000C080
		internal virtual ComboBox Cb_licenc_office
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_licenc_office;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_licenc_office_SelectedIndexChanged);
				ComboBox cb_licenc_office = this._Cb_licenc_office;
				if (cb_licenc_office != null)
				{
					cb_licenc_office.SelectedIndexChanged -= value2;
				}
				this._Cb_licenc_office = value;
				cb_licenc_office = this._Cb_licenc_office;
				if (cb_licenc_office != null)
				{
					cb_licenc_office.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000DEC3 File Offset: 0x0000C0C3
		// (set) Token: 0x0600011C RID: 284 RVA: 0x0000DECD File Offset: 0x0000C0CD
		internal virtual Label Lb_licenc_office { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000DED6 File Offset: 0x0000C0D6
		// (set) Token: 0x0600011E RID: 286 RVA: 0x0000DEE0 File Offset: 0x0000C0E0
		internal virtual Label Lb_factura_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000DEE9 File Offset: 0x0000C0E9
		// (set) Token: 0x06000120 RID: 288 RVA: 0x0000DEF3 File Offset: 0x0000C0F3
		internal virtual TextBox Tb_factura_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000DEFC File Offset: 0x0000C0FC
		// (set) Token: 0x06000122 RID: 290 RVA: 0x0000DF08 File Offset: 0x0000C108
		internal virtual ComboBox Cb_fornecedor_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_fornecedor_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_fornecedor_pc_SelectedIndexChanged);
				ComboBox cb_fornecedor_pc = this._Cb_fornecedor_pc;
				if (cb_fornecedor_pc != null)
				{
					cb_fornecedor_pc.SelectedIndexChanged -= value2;
				}
				this._Cb_fornecedor_pc = value;
				cb_fornecedor_pc = this._Cb_fornecedor_pc;
				if (cb_fornecedor_pc != null)
				{
					cb_fornecedor_pc.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000DF4B File Offset: 0x0000C14B
		// (set) Token: 0x06000124 RID: 292 RVA: 0x0000DF55 File Offset: 0x0000C155
		internal virtual Label Lb_fornecedor_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000DF5E File Offset: 0x0000C15E
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000DF68 File Offset: 0x0000C168
		internal virtual GroupBox Gb_monitores { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000DF71 File Offset: 0x0000C171
		// (set) Token: 0x06000128 RID: 296 RVA: 0x0000DF7C File Offset: 0x0000C17C
		internal virtual CheckBox Ckb_compra_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_compra_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Ckb_compra_monitor_CheckedChanged);
				CheckBox ckb_compra_monitor = this._Ckb_compra_monitor;
				if (ckb_compra_monitor != null)
				{
					ckb_compra_monitor.CheckedChanged -= value2;
				}
				this._Ckb_compra_monitor = value;
				ckb_compra_monitor = this._Ckb_compra_monitor;
				if (ckb_compra_monitor != null)
				{
					ckb_compra_monitor.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000DFBF File Offset: 0x0000C1BF
		// (set) Token: 0x0600012A RID: 298 RVA: 0x0000DFC9 File Offset: 0x0000C1C9
		internal virtual Label Lb_factura_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000DFD2 File Offset: 0x0000C1D2
		// (set) Token: 0x0600012C RID: 300 RVA: 0x0000DFDC File Offset: 0x0000C1DC
		internal virtual TextBox Tb_factura_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000DFE5 File Offset: 0x0000C1E5
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
		internal virtual ComboBox Cb_fornecedor_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_fornecedor_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_fornecedor_monitor_SelectedIndexChanged);
				ComboBox cb_fornecedor_monitor = this._Cb_fornecedor_monitor;
				if (cb_fornecedor_monitor != null)
				{
					cb_fornecedor_monitor.SelectedIndexChanged -= value2;
				}
				this._Cb_fornecedor_monitor = value;
				cb_fornecedor_monitor = this._Cb_fornecedor_monitor;
				if (cb_fornecedor_monitor != null)
				{
					cb_fornecedor_monitor.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000E033 File Offset: 0x0000C233
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0000E03D File Offset: 0x0000C23D
		internal virtual Label Lb_fornecedor_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000E046 File Offset: 0x0000C246
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000E050 File Offset: 0x0000C250
		internal virtual Label Lb_datacompra_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000E059 File Offset: 0x0000C259
		// (set) Token: 0x06000134 RID: 308 RVA: 0x0000E063 File Offset: 0x0000C263
		internal virtual Label Lb_empresa_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000E06C File Offset: 0x0000C26C
		// (set) Token: 0x06000136 RID: 310 RVA: 0x0000E076 File Offset: 0x0000C276
		internal virtual DateTimePicker Dtpicker_compra_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000E07F File Offset: 0x0000C27F
		// (set) Token: 0x06000138 RID: 312 RVA: 0x0000E08C File Offset: 0x0000C28C
		internal virtual ComboBox Cb_departamento_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_departamento_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_departamento_monitor_SelectedIndexChanged);
				ComboBox cb_departamento_monitor = this._Cb_departamento_monitor;
				if (cb_departamento_monitor != null)
				{
					cb_departamento_monitor.SelectedIndexChanged -= value2;
				}
				this._Cb_departamento_monitor = value;
				cb_departamento_monitor = this._Cb_departamento_monitor;
				if (cb_departamento_monitor != null)
				{
					cb_departamento_monitor.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000E0CF File Offset: 0x0000C2CF
		// (set) Token: 0x0600013A RID: 314 RVA: 0x0000E0D9 File Offset: 0x0000C2D9
		internal virtual Label Lb_departamento_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000E0E2 File Offset: 0x0000C2E2
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000E0EC File Offset: 0x0000C2EC
		internal virtual Label Lb_utilizador_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000E0F5 File Offset: 0x0000C2F5
		// (set) Token: 0x0600013E RID: 318 RVA: 0x0000E100 File Offset: 0x0000C300
		internal virtual TextBox Tb_utilizador_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_utilizador_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_utilizador_monitor_mouseclick);
				TextBox tb_utilizador_monitor = this._Tb_utilizador_monitor;
				if (tb_utilizador_monitor != null)
				{
					tb_utilizador_monitor.MouseClick -= value2;
				}
				this._Tb_utilizador_monitor = value;
				tb_utilizador_monitor = this._Tb_utilizador_monitor;
				if (tb_utilizador_monitor != null)
				{
					tb_utilizador_monitor.MouseClick += value2;
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000E143 File Offset: 0x0000C343
		// (set) Token: 0x06000140 RID: 320 RVA: 0x0000E14D File Offset: 0x0000C34D
		internal virtual Label Lb_sn_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000E156 File Offset: 0x0000C356
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000E160 File Offset: 0x0000C360
		internal virtual TextBox Tb_sn_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000E169 File Offset: 0x0000C369
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000E173 File Offset: 0x0000C373
		internal virtual Label Lb_pn_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000E17C File Offset: 0x0000C37C
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000E188 File Offset: 0x0000C388
		internal virtual ComboBox Cb_modelo_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_modelo_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_modelo_monitor_SelectedIndexChanged);
				ComboBox cb_modelo_monitor = this._Cb_modelo_monitor;
				if (cb_modelo_monitor != null)
				{
					cb_modelo_monitor.SelectedIndexChanged -= value2;
				}
				this._Cb_modelo_monitor = value;
				cb_modelo_monitor = this._Cb_modelo_monitor;
				if (cb_modelo_monitor != null)
				{
					cb_modelo_monitor.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000E1CB File Offset: 0x0000C3CB
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000E1D5 File Offset: 0x0000C3D5
		internal virtual Label Lb_modelo_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000E1DE File Offset: 0x0000C3DE
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000E1E8 File Offset: 0x0000C3E8
		internal virtual ComboBox Cb_marca_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_marca_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_marca_monitor_SelectedIndexChanged);
				ComboBox cb_marca_monitor = this._Cb_marca_monitor;
				if (cb_marca_monitor != null)
				{
					cb_marca_monitor.SelectedIndexChanged -= value2;
				}
				this._Cb_marca_monitor = value;
				cb_marca_monitor = this._Cb_marca_monitor;
				if (cb_marca_monitor != null)
				{
					cb_marca_monitor.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000E22B File Offset: 0x0000C42B
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000E235 File Offset: 0x0000C435
		internal virtual Label Lb_marca_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000E23E File Offset: 0x0000C43E
		// (set) Token: 0x0600014E RID: 334 RVA: 0x0000E248 File Offset: 0x0000C448
		internal virtual TextBox Tb_pn_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000E251 File Offset: 0x0000C451
		// (set) Token: 0x06000150 RID: 336 RVA: 0x0000E25C File Offset: 0x0000C45C
		internal virtual Button InserirMonitores
		{
			[CompilerGenerated]
			get
			{
				return this._InserirMonitores;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirMonitores_Click);
				Button inserirMonitores = this._InserirMonitores;
				if (inserirMonitores != null)
				{
					inserirMonitores.Click -= value2;
				}
				this._InserirMonitores = value;
				inserirMonitores = this._InserirMonitores;
				if (inserirMonitores != null)
				{
					inserirMonitores.Click += value2;
				}
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000E29F File Offset: 0x0000C49F
		// (set) Token: 0x06000152 RID: 338 RVA: 0x0000E2A9 File Offset: 0x0000C4A9
		internal virtual PictureBox Pb_pc_portatil { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000E2B2 File Offset: 0x0000C4B2
		// (set) Token: 0x06000154 RID: 340 RVA: 0x0000E2BC File Offset: 0x0000C4BC
		internal virtual PictureBox Pb_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000E2C5 File Offset: 0x0000C4C5
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000E2CF File Offset: 0x0000C4CF
		internal virtual PictureBox Pb_pc_fixo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000E2D8 File Offset: 0x0000C4D8
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000E2E2 File Offset: 0x0000C4E2
		internal virtual GroupBox Gb_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000E2EB File Offset: 0x0000C4EB
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000E2F8 File Offset: 0x0000C4F8
		internal virtual CheckBox Ckb_compra_perifericos
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_compra_perifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_compra_perifericos_CheckedChanged);
				CheckBox ckb_compra_perifericos = this._Ckb_compra_perifericos;
				if (ckb_compra_perifericos != null)
				{
					ckb_compra_perifericos.CheckedChanged -= value2;
				}
				this._Ckb_compra_perifericos = value;
				ckb_compra_perifericos = this._Ckb_compra_perifericos;
				if (ckb_compra_perifericos != null)
				{
					ckb_compra_perifericos.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600015B RID: 347 RVA: 0x0000E33B File Offset: 0x0000C53B
		// (set) Token: 0x0600015C RID: 348 RVA: 0x0000E345 File Offset: 0x0000C545
		internal virtual Label Lb_factura_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000E34E File Offset: 0x0000C54E
		// (set) Token: 0x0600015E RID: 350 RVA: 0x0000E358 File Offset: 0x0000C558
		internal virtual TextBox Tb_factura_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000E361 File Offset: 0x0000C561
		// (set) Token: 0x06000160 RID: 352 RVA: 0x0000E36C File Offset: 0x0000C56C
		internal virtual ComboBox Cb_fornecedor_perifericos
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_fornecedor_perifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_fornecedor_perifericos_SelectedIndexChanged);
				ComboBox cb_fornecedor_perifericos = this._Cb_fornecedor_perifericos;
				if (cb_fornecedor_perifericos != null)
				{
					cb_fornecedor_perifericos.SelectedIndexChanged -= value2;
				}
				this._Cb_fornecedor_perifericos = value;
				cb_fornecedor_perifericos = this._Cb_fornecedor_perifericos;
				if (cb_fornecedor_perifericos != null)
				{
					cb_fornecedor_perifericos.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000E3AF File Offset: 0x0000C5AF
		// (set) Token: 0x06000162 RID: 354 RVA: 0x0000E3B9 File Offset: 0x0000C5B9
		internal virtual Label Lb_fornecedor_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000E3C2 File Offset: 0x0000C5C2
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000E3CC File Offset: 0x0000C5CC
		internal virtual Label Lb_datacompra_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000E3D5 File Offset: 0x0000C5D5
		// (set) Token: 0x06000166 RID: 358 RVA: 0x0000E3DF File Offset: 0x0000C5DF
		internal virtual Label Lb_empresa_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000E3E8 File Offset: 0x0000C5E8
		// (set) Token: 0x06000168 RID: 360 RVA: 0x0000E3F2 File Offset: 0x0000C5F2
		internal virtual DateTimePicker Dtpicker_compra_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000E3FB File Offset: 0x0000C5FB
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000E408 File Offset: 0x0000C608
		internal virtual ComboBox Cb_departamento_perifericos
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_departamento_perifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_departamento_perifericos_SelectedIndexChanged);
				ComboBox cb_departamento_perifericos = this._Cb_departamento_perifericos;
				if (cb_departamento_perifericos != null)
				{
					cb_departamento_perifericos.SelectedIndexChanged -= value2;
				}
				this._Cb_departamento_perifericos = value;
				cb_departamento_perifericos = this._Cb_departamento_perifericos;
				if (cb_departamento_perifericos != null)
				{
					cb_departamento_perifericos.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000E44B File Offset: 0x0000C64B
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000E455 File Offset: 0x0000C655
		internal virtual Label Lb_departamento_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000E45E File Offset: 0x0000C65E
		// (set) Token: 0x0600016E RID: 366 RVA: 0x0000E468 File Offset: 0x0000C668
		internal virtual Label Lb_utilizador_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000E471 File Offset: 0x0000C671
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0000E47C File Offset: 0x0000C67C
		internal virtual TextBox Tb_utilizador_perifericos
		{
			[CompilerGenerated]
			get
			{
				return this._Tb_utilizador_perifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Tb_utilizador_perifericos_mouseclick);
				TextBox tb_utilizador_perifericos = this._Tb_utilizador_perifericos;
				if (tb_utilizador_perifericos != null)
				{
					tb_utilizador_perifericos.MouseClick -= value2;
				}
				this._Tb_utilizador_perifericos = value;
				tb_utilizador_perifericos = this._Tb_utilizador_perifericos;
				if (tb_utilizador_perifericos != null)
				{
					tb_utilizador_perifericos.MouseClick += value2;
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000E4BF File Offset: 0x0000C6BF
		// (set) Token: 0x06000172 RID: 370 RVA: 0x0000E4C9 File Offset: 0x0000C6C9
		internal virtual Label Lb_sn_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000E4D2 File Offset: 0x0000C6D2
		// (set) Token: 0x06000174 RID: 372 RVA: 0x0000E4DC File Offset: 0x0000C6DC
		internal virtual TextBox Tb_sn_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000E4E5 File Offset: 0x0000C6E5
		// (set) Token: 0x06000176 RID: 374 RVA: 0x0000E4F0 File Offset: 0x0000C6F0
		internal virtual ComboBox Cb_tipo_perifericos
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_tipo_perifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_tipo_perifericos_SelectedIndexChanged);
				ComboBox cb_tipo_perifericos = this._Cb_tipo_perifericos;
				if (cb_tipo_perifericos != null)
				{
					cb_tipo_perifericos.SelectedIndexChanged -= value2;
				}
				this._Cb_tipo_perifericos = value;
				cb_tipo_perifericos = this._Cb_tipo_perifericos;
				if (cb_tipo_perifericos != null)
				{
					cb_tipo_perifericos.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000E533 File Offset: 0x0000C733
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000E53D File Offset: 0x0000C73D
		internal virtual Label Lb_tipo_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000E546 File Offset: 0x0000C746
		// (set) Token: 0x0600017A RID: 378 RVA: 0x0000E550 File Offset: 0x0000C750
		internal virtual Button InserirPerifericos
		{
			[CompilerGenerated]
			get
			{
				return this._InserirPerifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirPerifericos_Click);
				Button inserirPerifericos = this._InserirPerifericos;
				if (inserirPerifericos != null)
				{
					inserirPerifericos.Click -= value2;
				}
				this._InserirPerifericos = value;
				inserirPerifericos = this._InserirPerifericos;
				if (inserirPerifericos != null)
				{
					inserirPerifericos.Click += value2;
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000E593 File Offset: 0x0000C793
		// (set) Token: 0x0600017C RID: 380 RVA: 0x0000E59D File Offset: 0x0000C79D
		internal virtual PictureBox Pb_perifericos_dock { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0000E5A6 File Offset: 0x0000C7A6
		// (set) Token: 0x0600017E RID: 382 RVA: 0x0000E5B0 File Offset: 0x0000C7B0
		internal virtual PictureBox Pb_perifericos_bateria { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000E5B9 File Offset: 0x0000C7B9
		// (set) Token: 0x06000180 RID: 384 RVA: 0x0000E5C3 File Offset: 0x0000C7C3
		internal virtual PictureBox Pb_perifericos_memoria { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000E5CC File Offset: 0x0000C7CC
		// (set) Token: 0x06000182 RID: 386 RVA: 0x0000E5D6 File Offset: 0x0000C7D6
		internal virtual TextBox Tb_empresa_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000E5DF File Offset: 0x0000C7DF
		// (set) Token: 0x06000184 RID: 388 RVA: 0x0000E5E9 File Offset: 0x0000C7E9
		internal virtual TextBox Tb_empresa_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000E5F2 File Offset: 0x0000C7F2
		// (set) Token: 0x06000186 RID: 390 RVA: 0x0000E5FC File Offset: 0x0000C7FC
		internal virtual TextBox Tb_empresa_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000E605 File Offset: 0x0000C805
		// (set) Token: 0x06000188 RID: 392 RVA: 0x0000E610 File Offset: 0x0000C810
		internal virtual RadioButton Rb_perifericos_n
		{
			[CompilerGenerated]
			get
			{
				return this._Rb_perifericos_n;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_perifericos_n_CheckedChanged);
				MouseEventHandler value3 = new MouseEventHandler(this.Rb_perifericos_n_Click);
				RadioButton rb_perifericos_n = this._Rb_perifericos_n;
				if (rb_perifericos_n != null)
				{
					rb_perifericos_n.CheckedChanged -= value2;
					rb_perifericos_n.MouseClick -= value3;
				}
				this._Rb_perifericos_n = value;
				rb_perifericos_n = this._Rb_perifericos_n;
				if (rb_perifericos_n != null)
				{
					rb_perifericos_n.CheckedChanged += value2;
					rb_perifericos_n.MouseClick += value3;
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000E66E File Offset: 0x0000C86E
		// (set) Token: 0x0600018A RID: 394 RVA: 0x0000E678 File Offset: 0x0000C878
		internal virtual RadioButton Rb_perifericos_s
		{
			[CompilerGenerated]
			get
			{
				return this._Rb_perifericos_s;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_perifericos_s_CheckedChanged);
				RadioButton rb_perifericos_s = this._Rb_perifericos_s;
				if (rb_perifericos_s != null)
				{
					rb_perifericos_s.CheckedChanged -= value2;
				}
				this._Rb_perifericos_s = value;
				rb_perifericos_s = this._Rb_perifericos_s;
				if (rb_perifericos_s != null)
				{
					rb_perifericos_s.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000E6BB File Offset: 0x0000C8BB
		// (set) Token: 0x0600018C RID: 396 RVA: 0x0000E6C5 File Offset: 0x0000C8C5
		internal virtual Label Lb_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000E6CE File Offset: 0x0000C8CE
		// (set) Token: 0x0600018E RID: 398 RVA: 0x0000E6D8 File Offset: 0x0000C8D8
		internal virtual RadioButton Rb_office_n
		{
			[CompilerGenerated]
			get
			{
				return this._Rb_office_n;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_office_n_CheckedChanged);
				RadioButton rb_office_n = this._Rb_office_n;
				if (rb_office_n != null)
				{
					rb_office_n.CheckedChanged -= value2;
				}
				this._Rb_office_n = value;
				rb_office_n = this._Rb_office_n;
				if (rb_office_n != null)
				{
					rb_office_n.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000E71B File Offset: 0x0000C91B
		// (set) Token: 0x06000190 RID: 400 RVA: 0x0000E728 File Offset: 0x0000C928
		internal virtual RadioButton Rb_office_s
		{
			[CompilerGenerated]
			get
			{
				return this._Rb_office_s;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_office_s_CheckedChanged);
				RadioButton rb_office_s = this._Rb_office_s;
				if (rb_office_s != null)
				{
					rb_office_s.CheckedChanged -= value2;
				}
				this._Rb_office_s = value;
				rb_office_s = this._Rb_office_s;
				if (rb_office_s != null)
				{
					rb_office_s.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000E76B File Offset: 0x0000C96B
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000E775 File Offset: 0x0000C975
		internal virtual Label Lb_office { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000E77E File Offset: 0x0000C97E
		// (set) Token: 0x06000194 RID: 404 RVA: 0x0000E788 File Offset: 0x0000C988
		internal virtual Panel PanelOffice { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000E791 File Offset: 0x0000C991
		// (set) Token: 0x06000196 RID: 406 RVA: 0x0000E79B File Offset: 0x0000C99B
		internal virtual Panel PanelPerifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000E7A4 File Offset: 0x0000C9A4
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000E7AE File Offset: 0x0000C9AE
		internal virtual Panel PanelMonitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000E7B7 File Offset: 0x0000C9B7
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000E7C1 File Offset: 0x0000C9C1
		internal virtual Label Lb_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000E7CA File Offset: 0x0000C9CA
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000E7D4 File Offset: 0x0000C9D4
		internal virtual RadioButton Rb_monitor_n
		{
			[CompilerGenerated]
			get
			{
				return this._Rb_monitor_n;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_monitor_n_CheckedChanged);
				MouseEventHandler value3 = new MouseEventHandler(this.Rb_monitor_n_Click);
				RadioButton rb_monitor_n = this._Rb_monitor_n;
				if (rb_monitor_n != null)
				{
					rb_monitor_n.CheckedChanged -= value2;
					rb_monitor_n.MouseClick -= value3;
				}
				this._Rb_monitor_n = value;
				rb_monitor_n = this._Rb_monitor_n;
				if (rb_monitor_n != null)
				{
					rb_monitor_n.CheckedChanged += value2;
					rb_monitor_n.MouseClick += value3;
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000E832 File Offset: 0x0000CA32
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000E83C File Offset: 0x0000CA3C
		internal virtual RadioButton Rb_monitor_s
		{
			[CompilerGenerated]
			get
			{
				return this._Rb_monitor_s;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Rb_monitor_s_CheckedChanged);
				RadioButton rb_monitor_s = this._Rb_monitor_s;
				if (rb_monitor_s != null)
				{
					rb_monitor_s.CheckedChanged -= value2;
				}
				this._Rb_monitor_s = value;
				rb_monitor_s = this._Rb_monitor_s;
				if (rb_monitor_s != null)
				{
					rb_monitor_s.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000E87F File Offset: 0x0000CA7F
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000E889 File Offset: 0x0000CA89
		internal virtual PictureBox Pb_perifericos_disco { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000E892 File Offset: 0x0000CA92
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x0000E89C File Offset: 0x0000CA9C
		internal virtual PictureBox Pb_perifericos_disco_externo { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000E8A5 File Offset: 0x0000CAA5
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000E8B0 File Offset: 0x0000CAB0
		internal virtual CheckBox Ckb_novo_utilizador_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_novo_utilizador_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Ckb_novo_utilizador_pc_CheckedChanged);
				CheckBox ckb_novo_utilizador_pc = this._Ckb_novo_utilizador_pc;
				if (ckb_novo_utilizador_pc != null)
				{
					ckb_novo_utilizador_pc.CheckedChanged -= value2;
				}
				this._Ckb_novo_utilizador_pc = value;
				ckb_novo_utilizador_pc = this._Ckb_novo_utilizador_pc;
				if (ckb_novo_utilizador_pc != null)
				{
					ckb_novo_utilizador_pc.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000E8F3 File Offset: 0x0000CAF3
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000E900 File Offset: 0x0000CB00
		internal virtual ComboBox Cb_utilizador_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_utilizador_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_utilizador_pc_SelectedIndexChanged);
				ComboBox cb_utilizador_pc = this._Cb_utilizador_pc;
				if (cb_utilizador_pc != null)
				{
					cb_utilizador_pc.SelectedIndexChanged -= value2;
				}
				this._Cb_utilizador_pc = value;
				cb_utilizador_pc = this._Cb_utilizador_pc;
				if (cb_utilizador_pc != null)
				{
					cb_utilizador_pc.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000E943 File Offset: 0x0000CB43
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000E950 File Offset: 0x0000CB50
		internal virtual ComboBox Cb_utilizador_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_utilizador_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_utilizador_monitor_SelectedIndexChanged);
				ComboBox cb_utilizador_monitor = this._Cb_utilizador_monitor;
				if (cb_utilizador_monitor != null)
				{
					cb_utilizador_monitor.SelectedIndexChanged -= value2;
				}
				this._Cb_utilizador_monitor = value;
				cb_utilizador_monitor = this._Cb_utilizador_monitor;
				if (cb_utilizador_monitor != null)
				{
					cb_utilizador_monitor.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000E993 File Offset: 0x0000CB93
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000E9A0 File Offset: 0x0000CBA0
		internal virtual CheckBox Ckb_novo_utilizador_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_novo_utilizador_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Ckb_novo_utilizador_monitor_CheckedChanged);
				CheckBox ckb_novo_utilizador_monitor = this._Ckb_novo_utilizador_monitor;
				if (ckb_novo_utilizador_monitor != null)
				{
					ckb_novo_utilizador_monitor.CheckedChanged -= value2;
				}
				this._Ckb_novo_utilizador_monitor = value;
				ckb_novo_utilizador_monitor = this._Ckb_novo_utilizador_monitor;
				if (ckb_novo_utilizador_monitor != null)
				{
					ckb_novo_utilizador_monitor.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000E9E3 File Offset: 0x0000CBE3
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000E9F0 File Offset: 0x0000CBF0
		internal virtual ComboBox Cb_utilizador_perifericos
		{
			[CompilerGenerated]
			get
			{
				return this._Cb_utilizador_perifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Cb_utilizador_perifericos_SelectedIndexChanged);
				ComboBox cb_utilizador_perifericos = this._Cb_utilizador_perifericos;
				if (cb_utilizador_perifericos != null)
				{
					cb_utilizador_perifericos.SelectedIndexChanged -= value2;
				}
				this._Cb_utilizador_perifericos = value;
				cb_utilizador_perifericos = this._Cb_utilizador_perifericos;
				if (cb_utilizador_perifericos != null)
				{
					cb_utilizador_perifericos.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000EA33 File Offset: 0x0000CC33
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0000EA40 File Offset: 0x0000CC40
		internal virtual CheckBox Ckb_novo_utilizador_perifericos
		{
			[CompilerGenerated]
			get
			{
				return this._Ckb_novo_utilizador_perifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Ckb_novo_utilizador_perifericos_CheckedChanged);
				CheckBox ckb_novo_utilizador_perifericos = this._Ckb_novo_utilizador_perifericos;
				if (ckb_novo_utilizador_perifericos != null)
				{
					ckb_novo_utilizador_perifericos.CheckedChanged -= value2;
				}
				this._Ckb_novo_utilizador_perifericos = value;
				ckb_novo_utilizador_perifericos = this._Ckb_novo_utilizador_perifericos;
				if (ckb_novo_utilizador_perifericos != null)
				{
					ckb_novo_utilizador_perifericos.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000EA83 File Offset: 0x0000CC83
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000EA90 File Offset: 0x0000CC90
		internal virtual NumericUpDown Nud_pc
		{
			[CompilerGenerated]
			get
			{
				return this._Nud_pc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Nud_pc_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.Nud_pc_TextChanged);
				MouseEventHandler value4 = new MouseEventHandler(this.Nud_pc_ValueChanged);
				NumericUpDown nud_pc = this._Nud_pc;
				if (nud_pc != null)
				{
					nud_pc.MouseUp -= value2;
					nud_pc.KeyUp -= value3;
					nud_pc.MouseClick -= value4;
				}
				this._Nud_pc = value;
				nud_pc = this._Nud_pc;
				if (nud_pc != null)
				{
					nud_pc.MouseUp += value2;
					nud_pc.KeyUp += value3;
					nud_pc.MouseClick += value4;
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000EB09 File Offset: 0x0000CD09
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000EB13 File Offset: 0x0000CD13
		internal virtual Label Lb_quantidade_pc { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000EB1C File Offset: 0x0000CD1C
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000EB28 File Offset: 0x0000CD28
		internal virtual NumericUpDown Nud_monitor
		{
			[CompilerGenerated]
			get
			{
				return this._Nud_monitor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Nud_Monitor_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.Nud_Monitor_TextChanged);
				MouseEventHandler value4 = new MouseEventHandler(this.Nud_Monitor_ValueChanged);
				NumericUpDown nud_monitor = this._Nud_monitor;
				if (nud_monitor != null)
				{
					nud_monitor.MouseUp -= value2;
					nud_monitor.KeyUp -= value3;
					nud_monitor.MouseClick -= value4;
				}
				this._Nud_monitor = value;
				nud_monitor = this._Nud_monitor;
				if (nud_monitor != null)
				{
					nud_monitor.MouseUp += value2;
					nud_monitor.KeyUp += value3;
					nud_monitor.MouseClick += value4;
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000EBA1 File Offset: 0x0000CDA1
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000EBAB File Offset: 0x0000CDAB
		internal virtual Label Lb_quantidade_monitor { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000EBC0 File Offset: 0x0000CDC0
		internal virtual NumericUpDown Nud_perifericos
		{
			[CompilerGenerated]
			get
			{
				return this._Nud_perifericos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.Nud_perifericos_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.Nud_perifericos_TextChanged);
				MouseEventHandler value4 = new MouseEventHandler(this.Nud_perifericos_ValueChanged);
				NumericUpDown nud_perifericos = this._Nud_perifericos;
				if (nud_perifericos != null)
				{
					nud_perifericos.MouseUp -= value2;
					nud_perifericos.KeyUp -= value3;
					nud_perifericos.MouseClick -= value4;
				}
				this._Nud_perifericos = value;
				nud_perifericos = this._Nud_perifericos;
				if (nud_perifericos != null)
				{
					nud_perifericos.MouseUp += value2;
					nud_perifericos.KeyUp += value3;
					nud_perifericos.MouseClick += value4;
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000EC39 File Offset: 0x0000CE39
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000EC43 File Offset: 0x0000CE43
		internal virtual Label Lb_quantidade_perifericos { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000EC4C File Offset: 0x0000CE4C
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000EC58 File Offset: 0x0000CE58
		internal virtual Button InserirComputadorSimilar
		{
			[CompilerGenerated]
			get
			{
				return this._InserirComputadorSimilar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirComputadorSimliar_Click);
				Button inserirComputadorSimilar = this._InserirComputadorSimilar;
				if (inserirComputadorSimilar != null)
				{
					inserirComputadorSimilar.Click -= value2;
				}
				this._InserirComputadorSimilar = value;
				inserirComputadorSimilar = this._InserirComputadorSimilar;
				if (inserirComputadorSimilar != null)
				{
					inserirComputadorSimilar.Click += value2;
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000EC9B File Offset: 0x0000CE9B
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000ECA8 File Offset: 0x0000CEA8
		internal virtual Button InserirMonitoresSimilar
		{
			[CompilerGenerated]
			get
			{
				return this._InserirMonitoresSimilar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirMonitoresSimilar_Click);
				Button inserirMonitoresSimilar = this._InserirMonitoresSimilar;
				if (inserirMonitoresSimilar != null)
				{
					inserirMonitoresSimilar.Click -= value2;
				}
				this._InserirMonitoresSimilar = value;
				inserirMonitoresSimilar = this._InserirMonitoresSimilar;
				if (inserirMonitoresSimilar != null)
				{
					inserirMonitoresSimilar.Click += value2;
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000ECEB File Offset: 0x0000CEEB
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000ECF8 File Offset: 0x0000CEF8
		internal virtual Button InserirPerifericosSimilar
		{
			[CompilerGenerated]
			get
			{
				return this._InserirPerifericosSimilar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.InserirPerifericosSimiliar_Click);
				Button inserirPerifericosSimilar = this._InserirPerifericosSimilar;
				if (inserirPerifericosSimilar != null)
				{
					inserirPerifericosSimilar.Click -= value2;
				}
				this._InserirPerifericosSimilar = value;
				inserirPerifericosSimilar = this._InserirPerifericosSimilar;
				if (inserirPerifericosSimilar != null)
				{
					inserirPerifericosSimilar.Click += value2;
				}
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000ED3C File Offset: 0x0000CF3C
		private void Computadores_Load(object sender, EventArgs e)
		{
			MyProject.Forms.Menu_app.EntradaDeComputadoresToolStripMenuItem.Enabled = false;
			MyProject.Forms.Menu_app.EntradaDeMonitoresToolStripMenuItem.Enabled = false;
			MyProject.Forms.Menu_app.EntradaDePeriféricosToolStripMenuItem.Enabled = false;
			this.Pb_pc_fixo.Visible = true;
			this.Rb_fixo.Checked = true;
			base.Height = 410;
			base.CenterToScreen();
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000EDBC File Offset: 0x0000CFBC
		public void Carregar(ref ComboBox obj_cb, string sql_select, string tabela)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados(sql_select, tabela);
			checked
			{
				int num = ds.Tables[tabela].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					obj_cb.Items.Insert(i, ds.Tables[0].Rows[i][0].ToString());
				}
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000EE30 File Offset: 0x0000D030
		public void Carregar_ocs(ref ComboBox obj_cb, string sql_select, string tabela)
		{
			DataSet ds = new DataSet();
			ds = acesso_bd.obter_dados_ocs(sql_select, tabela);
			checked
			{
				int num = ds.Tables[tabela].Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					obj_cb.Items.Insert(i, ds.Tables[0].Rows[i][0].ToString());
				}
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		private void Disable()
		{
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000EEA4 File Offset: 0x0000D0A4
		private void Limpar_pc()
		{
			this.Cb_marca_pc.Enabled = true;
			this.Cb_marca_pc.Items.Clear();
			this.Cb_modelo_pc.Items.Clear();
			this.Cb_modelo_pc.Enabled = false;
			this.Tb_pn_pc.Clear();
			this.Tb_pn_pc.Enabled = false;
			this.Tb_sn_pc.Clear();
			this.Tb_sn_pc.Enabled = false;
			this.Cb_utilizador_pc.Items.Clear();
			this.Cb_utilizador_pc.Enabled = false;
			this.Tb_utilizador_pc.Clear();
			this.Tb_utilizador_pc.Enabled = false;
			this.Ckb_novo_utilizador_pc.Checked = false;
			this.Ckb_novo_utilizador_pc.Enabled = false;
			this.Cb_departamento_pc.Items.Clear();
			this.Cb_departamento_pc.Enabled = false;
			this.Tb_empresa_pc.Clear();
			this.Tb_empresa_pc.Enabled = false;
			this.Dtpicker_compra_pc.Enabled = false;
			this.Ckb_compra_pc.Checked = false;
			this.Ckb_compra_pc.Enabled = false;
			this.Cb_fornecedor_pc.Items.Clear();
			this.Cb_fornecedor_pc.Enabled = false;
			this.Tb_factura_pc.Clear();
			this.Tb_factura_pc.Enabled = false;
			this.Rb_monitor_s.Enabled = false;
			this.Rb_perifericos_s.Enabled = false;
			this.Rb_office_s.Enabled = false;
			this.Nud_pc.Enabled = false;
			this.InserirComputador.Enabled = false;
			this.InserirComputadorSimilar.Enabled = false;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000F054 File Offset: 0x0000D254
		private void Limpar_monitor()
		{
			this.Cb_marca_monitor.Enabled = true;
			this.Cb_marca_monitor.Items.Clear();
			this.Cb_modelo_monitor.Items.Clear();
			this.Cb_modelo_monitor.Enabled = false;
			this.Tb_pn_monitor.Clear();
			this.Tb_pn_monitor.Enabled = false;
			this.Tb_sn_monitor.Clear();
			this.Tb_sn_monitor.Enabled = false;
			this.Cb_utilizador_monitor.Items.Clear();
			this.Cb_utilizador_monitor.Enabled = false;
			this.Tb_utilizador_monitor.Clear();
			this.Tb_utilizador_monitor.Enabled = false;
			this.Cb_departamento_monitor.Items.Clear();
			this.Cb_departamento_monitor.Enabled = false;
			this.Tb_empresa_monitor.Clear();
			this.Tb_empresa_monitor.Enabled = false;
			this.Dtpicker_compra_monitor.Enabled = false;
			this.Ckb_compra_monitor.Checked = false;
			this.Ckb_compra_monitor.Enabled = false;
			this.Cb_fornecedor_monitor.Items.Clear();
			this.Cb_fornecedor_monitor.Enabled = false;
			this.Tb_factura_monitor.Clear();
			this.Tb_factura_monitor.Enabled = false;
			this.Nud_monitor.Enabled = false;
			this.InserirMonitores.Enabled = false;
			this.InserirMonitoresSimilar.Enabled = false;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000F1C4 File Offset: 0x0000D3C4
		private void Limpar_perifericos()
		{
			this.Cb_tipo_perifericos.Enabled = true;
			this.Cb_tipo_perifericos.Items.Clear();
			this.Tb_sn_perifericos.Clear();
			this.Cb_utilizador_perifericos.Items.Clear();
			this.Tb_utilizador_perifericos.Clear();
			this.Cb_departamento_perifericos.Items.Clear();
			this.Cb_departamento_perifericos.Enabled = false;
			this.Tb_empresa_perifericos.Clear();
			this.Dtpicker_compra_perifericos.Enabled = false;
			this.Ckb_compra_perifericos.Checked = false;
			this.Ckb_compra_perifericos.Enabled = false;
			this.Cb_fornecedor_perifericos.Items.Clear();
			this.Cb_fornecedor_perifericos.Enabled = false;
			this.Tb_factura_perifericos.Clear();
			this.Tb_factura_perifericos.Enabled = false;
			this.Nud_perifericos.Enabled = false;
			this.InserirPerifericos.Enabled = false;
			this.InserirPerifericosSimilar.Enabled = false;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000F2C8 File Offset: 0x0000D4C8
		private void Ckb_compra_pc_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_compra_pc.Checked;
			if (@checked)
			{
				this.Dtpicker_compra_pc.Enabled = true;
			}
			else
			{
				this.Dtpicker_compra_pc.Enabled = false;
				this.Dtpicker_compra_pc.Value = DateTime.Today;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000F318 File Offset: 0x0000D518
		private void Ckb_compra_monitor_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_compra_monitor.Checked;
			if (@checked)
			{
				this.Dtpicker_compra_monitor.Enabled = true;
			}
			else
			{
				this.Dtpicker_compra_monitor.Enabled = false;
				this.Dtpicker_compra_monitor.Value = DateTime.Today;
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000F368 File Offset: 0x0000D568
		private void Cb_compra_perifericos_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_compra_perifericos.Checked;
			if (@checked)
			{
				this.Dtpicker_compra_perifericos.Enabled = true;
			}
			else
			{
				this.Dtpicker_compra_perifericos.Enabled = false;
				this.Dtpicker_compra_perifericos.Value = DateTime.Today;
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		private void Rb_fixo_CheckedChanged(object sender, EventArgs e)
		{
			this.Pb_pc_fixo.Visible = true;
			this.Pb_pc_portatil.Visible = false;
			this.Limpar_pc();
			this.Rb_monitor_n.Checked = true;
			this.Limpar_monitor();
			this.Rb_perifericos_n.Checked = true;
			this.Limpar_perifericos();
			this.Rb_office_n.Checked = true;
			this.Cb_marca_pc.Items.Clear();
			ComboBox cb_marca_pc = this.Cb_marca_pc;
			this.Carregar(ref cb_marca_pc, "select distinct marca from computadores where tipo=\"fixo\"", "marca");
			this.Cb_marca_pc = cb_marca_pc;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000F450 File Offset: 0x0000D650
		private void Rb_portatil_CheckedChanged(object sender, EventArgs e)
		{
			this.Pb_pc_portatil.Visible = true;
			this.Pb_pc_fixo.Visible = false;
			this.Limpar_pc();
			this.Rb_monitor_n.Checked = true;
			this.Limpar_monitor();
			this.Rb_perifericos_n.Checked = true;
			this.Limpar_perifericos();
			this.Rb_office_n.Checked = true;
			this.Cb_marca_pc.Items.Clear();
			ComboBox cb_marca_pc = this.Cb_marca_pc;
			this.Carregar(ref cb_marca_pc, "select distinct marca from computadores where tipo=\"portatil\"", "marca");
			this.Cb_marca_pc = cb_marca_pc;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000F4E7 File Offset: 0x0000D6E7
		private void Mostrar_computadores()
		{
			base.Height = 410;
			base.CenterToScreen();
			this.Gb_monitores.Visible = false;
			this.Gb_perifericos.Visible = false;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000F518 File Offset: 0x0000D718
		public void Mostrar_monitor()
		{
			base.Height = 690;
			base.CenterToScreen();
			this.Gb_monitores.Visible = true;
			bool flag = Operators.CompareString(this.Cb_marca_monitor.Text, "", false) == 0;
			if (flag)
			{
				this.Cb_marca_monitor.Enabled = true;
				this.Cb_marca_monitor.Items.Clear();
				ComboBox cb_marca_monitor = this.Cb_marca_monitor;
				this.Carregar(ref cb_marca_monitor, "select distinct marca from computadores where tipo=\"monitor\"", "marca");
				this.Cb_marca_monitor = cb_marca_monitor;
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000F5A8 File Offset: 0x0000D7A8
		private void Passar_dados_ut_emp_dep()
		{
			bool flag = Operators.CompareString(this.Cb_utilizador_pc.Text, "", false) != 0;
			if (flag)
			{
				this.Cb_utilizador_monitor.DropDownStyle = ComboBoxStyle.DropDown;
				this.Cb_utilizador_monitor.Text = this.Cb_utilizador_pc.Text;
				this.Cb_utilizador_monitor.Enabled = false;
				this.Cb_departamento_monitor.DropDownStyle = ComboBoxStyle.DropDown;
				this.Cb_departamento_monitor.Text = this.Cb_departamento_pc.Text;
				this.Cb_departamento_monitor.Enabled = false;
				this.Tb_empresa_monitor.Text = this.Tb_empresa_pc.Text;
				this.Tb_empresa_monitor.Enabled = false;
				this.Cb_utilizador_perifericos.DropDownStyle = ComboBoxStyle.DropDown;
				this.Cb_utilizador_perifericos.Text = this.Cb_utilizador_pc.Text;
				this.Cb_utilizador_perifericos.Enabled = false;
				this.Cb_departamento_perifericos.DropDownStyle = ComboBoxStyle.DropDown;
				this.Cb_departamento_perifericos.Text = this.Cb_departamento_pc.Text;
				this.Cb_departamento_perifericos.Enabled = false;
				this.Tb_empresa_perifericos.Text = this.Tb_empresa_pc.Text;
				this.Tb_empresa_perifericos.Enabled = false;
			}
			bool @checked = this.Ckb_novo_utilizador_pc.Checked;
			if (@checked)
			{
				this.Tb_utilizador_monitor.Text = this.Tb_utilizador_pc.Text;
				this.Tb_utilizador_monitor.Enabled = false;
				this.Cb_utilizador_monitor.Enabled = false;
				this.Cb_utilizador_monitor.Visible = false;
				this.Cb_departamento_monitor.DropDownStyle = ComboBoxStyle.DropDown;
				this.Cb_departamento_monitor.Text = this.Cb_departamento_pc.Text;
				this.Cb_departamento_monitor.Enabled = false;
				this.Tb_empresa_monitor.Text = this.Tb_empresa_pc.Text;
				this.Tb_empresa_monitor.Enabled = false;
				this.Tb_utilizador_perifericos.Text = this.Tb_utilizador_pc.Text;
				this.Tb_utilizador_perifericos.Enabled = false;
				this.Cb_utilizador_perifericos.Enabled = false;
				this.Cb_utilizador_perifericos.Visible = false;
				this.Cb_departamento_perifericos.DropDownStyle = ComboBoxStyle.DropDown;
				this.Cb_departamento_perifericos.Text = this.Cb_departamento_pc.Text;
				this.Cb_departamento_perifericos.Enabled = false;
				this.Tb_empresa_perifericos.Text = this.Tb_empresa_pc.Text;
				this.Tb_empresa_perifericos.Enabled = false;
			}
			string num = this.Nud_pc.Text;
			bool flag2 = Conversions.ToDouble(num) > 1.0;
			if (flag2)
			{
				this.Nud_monitor.Text = this.Nud_pc.Text;
			}
			else
			{
				this.Nud_monitor.Text = "1";
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000F86C File Offset: 0x0000DA6C
		public void Mostrar_perifericos_s_monitor()
		{
			this.Gb_monitores.Visible = false;
			this.Gb_perifericos.Visible = true;
			this.Gb_perifericos.Location = new Point(12, 376);
			base.Height = 690;
			base.CenterToScreen();
			bool flag = Operators.CompareString(this.Cb_tipo_perifericos.Text, "", false) == 0;
			if (flag)
			{
				this.Cb_tipo_perifericos.Enabled = true;
				this.Cb_tipo_perifericos.Items.Clear();
				ComboBox cb_tipo_perifericos = this.Cb_tipo_perifericos;
				this.Carregar(ref cb_tipo_perifericos, "select distinct tipo_perifericos from perifericos order by tipo_perifericos asc", "perifericos");
				this.Cb_tipo_perifericos = cb_tipo_perifericos;
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000F920 File Offset: 0x0000DB20
		private void Mostrar_perifericos_c_monitor()
		{
			this.Gb_perifericos.Visible = true;
			this.Gb_perifericos.Location = new Point(12, 667);
			base.Height = 990;
			base.CenterToScreen();
			bool flag = Operators.CompareString(this.Cb_tipo_perifericos.Text, "", false) == 0;
			if (flag)
			{
				this.Cb_tipo_perifericos.Enabled = true;
				this.Cb_tipo_perifericos.Items.Clear();
				ComboBox comboBox = this.Cb_tipo_perifericos;
				this.Carregar(ref comboBox, "select distinct tipo_perifericos from perifericos order by tipo_perifericos asc", "perifericos");
				this.Cb_tipo_perifericos = comboBox;
			}
			this.Gb_monitores.Visible = true;
			bool flag2 = Operators.CompareString(this.Cb_marca_monitor.Text, "", false) == 0;
			if (flag2)
			{
				this.Cb_marca_monitor.Enabled = true;
				this.Cb_marca_monitor.Items.Clear();
				ComboBox comboBox = this.Cb_marca_monitor;
				this.Carregar(ref comboBox, "select distinct marca from computadores where tipo=\"monitor\"", "marca");
				this.Cb_marca_monitor = comboBox;
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000FA34 File Offset: 0x0000DC34
		private void Rb_office_s_CheckedChanged(object sender, EventArgs e)
		{
			this.Lb_licenc_office.Visible = true;
			this.Cb_licenc_office.Visible = true;
			this.Lb_ref_licenc_office.Visible = true;
			this.Tb_ref_licenc_office.Visible = true;
			this.Cb_licenc_office.Items.Clear();
			ComboBox cb_licenc_office = this.Cb_licenc_office;
			this.Carregar(ref cb_licenc_office, "select distinct office from office", "office");
			this.Cb_licenc_office = cb_licenc_office;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000FAAC File Offset: 0x0000DCAC
		private void Rb_office_n_CheckedChanged(object sender, EventArgs e)
		{
			this.Lb_licenc_office.Visible = false;
			this.Cb_licenc_office.Visible = false;
			this.Cb_licenc_office.Text = "";
			this.Lb_ref_licenc_office.Visible = false;
			this.Tb_ref_licenc_office.Visible = false;
			this.Tb_ref_licenc_office.Clear();
			this.Cb_licenc_office.Items.Clear();
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000FB1C File Offset: 0x0000DD1C
		private void Rb_monitor_s_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Rb_perifericos_s.Checked;
			if (@checked)
			{
				this.Mostrar_perifericos_c_monitor();
				this.Passar_dados_ut_emp_dep();
			}
			else
			{
				this.Mostrar_monitor();
				this.Passar_dados_ut_emp_dep();
				this.InserirComputador.Enabled = false;
				this.InserirComputadorSimilar.Enabled = false;
				this.Nud_pc.Enabled = false;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000FB84 File Offset: 0x0000DD84
		private void Rb_perifericos_s_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Rb_monitor_s.Checked;
			if (@checked)
			{
				this.Mostrar_perifericos_c_monitor();
				this.Passar_dados_ut_emp_dep();
				bool flag = this.InserirMonitores.Enabled | this.InserirMonitoresSimilar.Enabled;
				if (flag)
				{
					this.Cb_fornecedor_monitor.Enabled = false;
					this.Tb_factura_monitor.Enabled = false;
					this.Nud_monitor.Enabled = false;
					this.InserirMonitores.Enabled = false;
				}
			}
			else
			{
				this.Mostrar_perifericos_s_monitor();
				this.Passar_dados_ut_emp_dep();
				this.InserirComputador.Enabled = false;
				this.InserirComputadorSimilar.Enabled = false;
				this.Nud_pc.Enabled = false;
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000FC3C File Offset: 0x0000DE3C
		private void Rb_monitor_n_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = this.Rb_monitor_n.Checked & this.Rb_perifericos_s.Checked;
			if (flag)
			{
				this.Mostrar_perifericos_s_monitor();
				this.Passar_dados_ut_emp_dep();
				bool flag2 = Operators.CompareString(this.Cb_fornecedor_perifericos.Text, "", false) != 0;
				if (flag2)
				{
					this.InserirPerifericos.Enabled = true;
				}
			}
			else
			{
				bool flag3 = this.Rb_monitor_n.Checked & this.Rb_perifericos_n.Checked;
				if (flag3)
				{
					this.Mostrar_computadores();
					this.Passar_dados_ut_emp_dep();
					this.Nud_pc.Enabled = true;
					bool flag4 = Conversions.ToDouble(this.Nud_monitor.Text) > 1.0;
					if (flag4)
					{
						this.InserirComputadorSimilar.Enabled = true;
					}
					else
					{
						this.InserirComputador.Enabled = true;
					}
				}
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000FD18 File Offset: 0x0000DF18
		private void Rb_perifericos_n_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Rb_monitor_s.Checked;
			if (@checked)
			{
				this.Mostrar_monitor();
				this.Passar_dados_ut_emp_dep();
				bool flag = Operators.CompareString(this.Cb_fornecedor_monitor.Text, "", false) != 0;
				if (flag)
				{
					this.InserirMonitores.Enabled = true;
				}
			}
			else
			{
				this.Mostrar_computadores();
				this.Passar_dados_ut_emp_dep();
				this.Nud_pc.Enabled = true;
				bool flag2 = Conversions.ToDouble(this.Nud_monitor.Text) > 1.0;
				if (flag2)
				{
					this.InserirComputadorSimilar.Enabled = true;
				}
				else
				{
					this.InserirComputador.Enabled = true;
				}
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000FDCD File Offset: 0x0000DFCD
		private void Rb_monitor_n_Click(object sender, EventArgs e)
		{
			this.Limpar_monitor();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000FDD7 File Offset: 0x0000DFD7
		private void Rb_perifericos_n_Click(object sender, EventArgs e)
		{
			this.Limpar_perifericos();
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000FDE4 File Offset: 0x0000DFE4
		private void Cb_marca_pc_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_modelo_pc.Enabled = true;
			this.Cb_modelo_pc.Items.Clear();
			bool @checked = this.Rb_fixo.Checked;
			if (@checked)
			{
				this.Cb_modelo_pc.Items.Clear();
				ComboBox cb_modelo_pc = this.Cb_modelo_pc;
				this.Carregar(ref cb_modelo_pc, "select distinct modelo from computadores where marca ='" + this.Cb_marca_pc.Text + "' and tipo=\"fixo\"", "modelo");
				this.Cb_modelo_pc = cb_modelo_pc;
			}
			else
			{
				this.Cb_modelo_pc.Items.Clear();
				ComboBox cb_modelo_pc = this.Cb_modelo_pc;
				this.Carregar(ref cb_modelo_pc, "select distinct modelo from computadores where marca ='" + this.Cb_marca_pc.Text + "' and tipo=\"portatil\"", "modelo");
				this.Cb_modelo_pc = cb_modelo_pc;
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000FEB4 File Offset: 0x0000E0B4
		private void Cb_modelo_pc_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Tb_pn_pc.Enabled = true;
			this.Tb_sn_pc.Enabled = true;
			this.Cb_utilizador_pc.Enabled = true;
			this.Ckb_novo_utilizador_pc.Enabled = true;
			this.Cb_marca_pc.Enabled = false;
			this.Cb_utilizador_pc.Items.Clear();
			ComboBox cb_utilizador_pc = this.Cb_utilizador_pc;
			this.Carregar_ocs(ref cb_utilizador_pc, "select distinct userid, fields_3 from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id where fields_3 =\"Alcanena\" order by userid asc", "utilizador_pc");
			this.Cb_utilizador_pc = cb_utilizador_pc;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000FF38 File Offset: 0x0000E138
		private void Cb_utilizador_pc_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_modelo_pc.Enabled = false;
			this.Tb_pn_pc.Enabled = false;
			this.Tb_sn_pc.Enabled = false;
			bool flag = Operators.CompareString(this.Cb_utilizador_pc.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Escolha um utilizador existente ou escolha um novo.", MsgBoxStyle.Exclamation, "Utilizador");
				this.Cb_departamento_pc.Enabled = false;
				this.Cb_departamento_pc.Items.Clear();
				this.Tb_empresa_pc.Clear();
			}
			else
			{
				this.Tb_empresa_pc.Clear();
				this.Cb_departamento_pc.Enabled = true;
				this.Cb_departamento_pc.Items.Clear();
				ComboBox cb_departamento_pc = this.Cb_departamento_pc;
				this.Carregar(ref cb_departamento_pc, "select departamento from grupos order by departamento asc", "departamento");
				this.Cb_departamento_pc = cb_departamento_pc;
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00010018 File Offset: 0x0000E218
		private void Ckb_novo_utilizador_pc_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_novo_utilizador_pc.Checked;
			if (@checked)
			{
				this.Cb_modelo_pc.Enabled = false;
				this.Tb_pn_pc.Enabled = false;
				this.Tb_sn_pc.Enabled = false;
				this.Cb_utilizador_pc.Enabled = false;
				this.Cb_utilizador_pc.Visible = false;
				this.Tb_utilizador_pc.Enabled = true;
				this.Tb_utilizador_pc.Visible = true;
				this.Tb_utilizador_pc.Text = "Utilizador";
				this.Cb_departamento_pc.Enabled = true;
				this.Cb_departamento_pc.Items.Clear();
				ComboBox comboBox = this.Cb_departamento_pc;
				this.Carregar(ref comboBox, "select departamento from grupos order by departamento asc", "departamento");
				this.Cb_departamento_pc = comboBox;
				this.Tb_empresa_pc.Clear();
			}
			else
			{
				this.Cb_departamento_pc.Enabled = false;
				this.Cb_utilizador_pc.Enabled = true;
				this.Cb_utilizador_pc.Visible = true;
				this.Tb_utilizador_pc.Enabled = false;
				this.Tb_utilizador_pc.Visible = false;
				this.Cb_utilizador_pc.Items.Clear();
				ComboBox comboBox = this.Cb_utilizador_pc;
				this.Carregar_ocs(ref comboBox, "select distinct userid, fields_3 from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id where fields_3 =\"Alcanena\"", "utilizador_pc");
				this.Cb_utilizador_pc = comboBox;
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00010169 File Offset: 0x0000E369
		private void Tb_utilizador_pc_mouseclick(object sender, EventArgs e)
		{
			this.Tb_utilizador_pc.Clear();
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00010178 File Offset: 0x0000E378
		private void Cb_departamento_pc_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_utilizador_pc.Enabled = false;
			this.Ckb_novo_utilizador_pc.Enabled = false;
			this.Tb_utilizador_pc.Enabled = false;
			DataSet ds = new DataSet();
			string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject("select empresa from grupos where departamento ='", this.Cb_departamento_pc.SelectedItem), "'"));
			ds = acesso_bd.obter_dados(sql, "material");
			this.Tb_empresa_pc.Text = ds.Tables[0].Rows[0][0].ToString();
			this.Cb_fornecedor_pc.Enabled = true;
			this.Cb_fornecedor_pc.Items.Clear();
			ComboBox cb_fornecedor_pc = this.Cb_fornecedor_pc;
			this.Carregar(ref cb_fornecedor_pc, "select distinct fornecedor from fornecedor", "fornecedor");
			this.Cb_fornecedor_pc = cb_fornecedor_pc;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00010254 File Offset: 0x0000E454
		private void Cb_fornecedor_pc_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_departamento_pc.Enabled = false;
			this.Tb_empresa_pc.Enabled = false;
			this.Tb_factura_pc.Enabled = true;
			this.Nud_pc.Enabled = true;
			this.Rb_monitor_s.Enabled = true;
			this.Rb_perifericos_s.Enabled = true;
			this.Rb_office_s.Enabled = true;
			this.Cb_licenc_office.Items.Clear();
			ComboBox cb_licenc_office = this.Cb_licenc_office;
			this.Carregar(ref cb_licenc_office, "select distinct office from office", "office");
			this.Cb_licenc_office = cb_licenc_office;
			this.InserirComputador.Enabled = true;
			this.Ckb_compra_pc.Enabled = true;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0001030A File Offset: 0x0000E50A
		private void Cb_licenc_office_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Tb_ref_licenc_office.Enabled = true;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0001031C File Offset: 0x0000E51C
		private void InserirComputador_Click(object sender, EventArgs e)
		{
			bool @checked = this.Rb_fixo.Checked;
			string tipo_computador;
			if (@checked)
			{
				tipo_computador = "Fixo";
			}
			else
			{
				tipo_computador = "Portatil";
			}
			bool checked2 = this.Ckb_novo_utilizador_pc.Checked;
			string utilizador_pc;
			if (checked2)
			{
				utilizador_pc = this.Tb_utilizador_pc.Text;
			}
			else
			{
				utilizador_pc = Conversions.ToString(this.Cb_utilizador_pc.SelectedItem);
			}
			bool flag = DateTime.Compare(this.Dtpicker_compra_pc.Value.Date, DateTime.Today) > 0;
			if (flag)
			{
				Interaction.MsgBox("Não pode dar entrada de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
				this.Dtpicker_compra_pc.Select();
			}
			else
			{
				DataSet ds = new DataSet();
				string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (tipo_computador,marca_pc,modelo_pc,pn_pc,sn_pc,utilizador_pc,departamento_pc,empresa_pc,fornecedor_pc,factura_pc,licenca_office,ref_licen_office,data_compra_pc,atu,data_hora,sistema_operativo) values ('" + tipo_computador + "', '", this.Cb_marca_pc.SelectedItem), "', '"), this.Cb_modelo_pc.SelectedItem), "', '"), this.Tb_pn_pc.Text), "',  '"), this.Tb_sn_pc.Text), "', '"), utilizador_pc), "', '"), this.Cb_departamento_pc.SelectedItem), "', '"), this.Tb_empresa_pc.Text), "', '"), this.Cb_fornecedor_pc.SelectedItem), "', '"), this.Tb_factura_pc.Text), "', '"), this.Cb_licenc_office.SelectedItem), "', '"), this.Tb_ref_licenc_office.Text), "',  '"), this.Dtpicker_compra_pc.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "','Windows 10')"));
				acesso_bd.inserir_logs(sql, "material_logs");
				this.pc_so = true;
				this.Comentario();
				this.Limpar_pc();
				this.Rb_fixo_CheckedChanged(this, new EventArgs());
				this.Rb_fixo.Checked = true;
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00010594 File Offset: 0x0000E794
		private void InserirComputadorSimliar_Click(object sender, EventArgs e)
		{
			bool @checked = this.Rb_fixo.Checked;
			string tipo_computador;
			if (@checked)
			{
				tipo_computador = "Fixo";
			}
			else
			{
				tipo_computador = "Portatil";
			}
			bool checked2 = this.Ckb_novo_utilizador_pc.Checked;
			string utilizador_pc;
			if (checked2)
			{
				utilizador_pc = this.Tb_utilizador_pc.Text;
			}
			else
			{
				utilizador_pc = Conversions.ToString(this.Cb_utilizador_pc.SelectedItem);
			}
			bool flag = DateTime.Compare(this.Dtpicker_compra_pc.Value.Date, DateTime.Today) > 0;
			if (flag)
			{
				Interaction.MsgBox("Não pode introduzir material novo com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
				this.Dtpicker_compra_pc.Select();
			}
			else
			{
				DataSet ds = new DataSet();
				bool checked3 = this.Ckb_novo_utilizador_pc.Checked;
				if (checked3)
				{
					string utilizador = this.Tb_utilizador_pc.Text;
				}
				else
				{
					string utilizador = this.Cb_utilizador_pc.Text;
				}
				string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (tipo_computador,marca_pc,modelo_pc,pn_pc,sn_pc,utilizador_pc,departamento_pc,empresa_pc,fornecedor_pc,factura_pc,licenca_office,ref_licen_office,data_compra_pc,atu,data_hora,sistema_operativo) values ('" + tipo_computador + "', '", this.Cb_marca_pc.SelectedItem), "', '"), this.Cb_modelo_pc.SelectedItem), "', '"), this.Tb_pn_pc.Text), "',  '"), this.Tb_sn_pc.Text), "', '"), utilizador_pc), "', '"), this.Cb_departamento_pc.SelectedItem), "', '"), this.Tb_empresa_pc.Text), "', '"), this.Cb_fornecedor_pc.SelectedItem), "', '"), this.Tb_factura_pc.Text), "', '"), this.Cb_licenc_office.SelectedItem), "', '"), this.Tb_ref_licenc_office.Text), "',  '"), this.Dtpicker_compra_pc.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "','Windows 10')"));
				acesso_bd.inserir_dados(sql, "material_logs");
			}
			this.Nud_pc.Minimum = 0m;
			string num = this.Nud_pc.Text;
			string subtra = Conversions.ToString(Conversions.ToDouble(num) - 1.0);
			this.Nud_pc.Value = Conversions.ToDecimal(subtra);
			this.Bloquear_similar_computador();
			this.Tb_sn_pc.Clear();
			this.Tb_sn_pc.Enabled = true;
			this.Tb_sn_pc.Focus();
			this.Nud_pc.Enabled = false;
			bool flag2 = Conversions.ToDouble(subtra) == 0.0;
			if (flag2)
			{
				base.Close();
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000108AC File Offset: 0x0000EAAC
		private void Bloquear_similar_computador()
		{
			this.Rb_fixo.Enabled = false;
			this.Rb_portatil.Enabled = false;
			this.Cb_marca_pc.Enabled = false;
			this.Cb_modelo_pc.Enabled = false;
			this.Tb_pn_pc.Enabled = false;
			this.Tb_sn_pc.Enabled = false;
			this.Cb_utilizador_pc.Enabled = false;
			this.Tb_utilizador_pc.Enabled = false;
			this.Ckb_novo_utilizador_pc.Enabled = false;
			this.Cb_departamento_pc.Enabled = false;
			this.Tb_empresa_pc.Enabled = false;
			this.Dtpicker_compra_pc.Enabled = false;
			this.Ckb_compra_pc.Enabled = false;
			this.Cb_fornecedor_pc.Enabled = false;
			this.Tb_factura_pc.Enabled = false;
			this.Rb_monitor_s.Enabled = false;
			this.Rb_monitor_n.Enabled = false;
			this.Rb_perifericos_s.Enabled = false;
			this.Rb_perifericos_n.Enabled = false;
			this.Rb_office_s.Enabled = false;
			this.Rb_office_n.Enabled = false;
			this.Cb_licenc_office.Enabled = false;
			this.Tb_ref_licenc_office.Enabled = false;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000109E8 File Offset: 0x0000EBE8
		private void Nud_pc_TextChanged(object sender, EventArgs e)
		{
			string num = this.Nud_pc.Text;
			bool flag = Operators.CompareString(num, "", false) == 0;
			if (flag)
			{
				this.Nud_pc.Text = "1";
				this.InserirComputador.Focus();
			}
			else
			{
				bool flag2 = Conversions.ToDouble(num) > 1.0;
				if (flag2)
				{
					this.InserirComputadorSimilar.Enabled = true;
					this.InserirComputador.Enabled = false;
					this.Rb_perifericos_n.Checked = true;
					this.Rb_perifericos_n.Enabled = false;
					this.Rb_perifericos_s.Enabled = false;
				}
				else
				{
					this.InserirComputadorSimilar.Enabled = false;
					this.InserirComputador.Enabled = true;
					this.Rb_perifericos_n.Enabled = true;
					this.Rb_perifericos_s.Enabled = true;
				}
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00010AC9 File Offset: 0x0000ECC9
		private void Nud_pc_ValueChanged(object sender, EventArgs e)
		{
			this.Nud_pc.Select(0, this.Nud_pc.Text.Length);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00010AEC File Offset: 0x0000ECEC
		private void Cb_marca_monitor_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_fornecedor_pc.Enabled = false;
			this.Tb_factura_pc.Enabled = false;
			this.Nud_pc.Enabled = false;
			this.Cb_modelo_monitor.Enabled = true;
			this.Cb_modelo_monitor.Items.Clear();
			ComboBox cb_modelo_monitor = this.Cb_modelo_monitor;
			this.Carregar(ref cb_modelo_monitor, "select distinct modelo from computadores where marca ='" + this.Cb_marca_monitor.Text + "' and tipo=\"monitor\"", "modelo");
			this.Cb_modelo_monitor = cb_modelo_monitor;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00010B78 File Offset: 0x0000ED78
		private void Cb_modelo_monitor_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Tb_pn_monitor.Enabled = true;
			this.Tb_sn_monitor.Enabled = true;
			bool flag = Operators.CompareString(this.Cb_utilizador_monitor.Text, "", false) != 0 | this.Ckb_novo_utilizador_pc.Checked;
			if (flag)
			{
				this.Cb_fornecedor_monitor.Enabled = true;
				this.Cb_fornecedor_monitor.Items.Clear();
				ComboBox comboBox = this.Cb_fornecedor_monitor;
				this.Carregar(ref comboBox, "select distinct fornecedor from fornecedor", "fornecedor");
				this.Cb_fornecedor_monitor = comboBox;
			}
			else
			{
				this.Cb_utilizador_monitor.Enabled = true;
				this.Ckb_novo_utilizador_monitor.Enabled = true;
				ComboBox comboBox = this.Cb_utilizador_monitor;
				this.Carregar_ocs(ref comboBox, "select distinct userid, fields_3 from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id where fields_3 =\"Alcanena\" order by userid asc", "utilizador_monitor");
				this.Cb_utilizador_monitor = comboBox;
			}
			this.Cb_marca_monitor.Enabled = false;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00010C58 File Offset: 0x0000EE58
		private void Cb_utilizador_monitor_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_modelo_monitor.Enabled = false;
			this.Tb_pn_monitor.Enabled = false;
			this.Tb_sn_monitor.Enabled = false;
			bool flag = Operators.CompareString(this.Cb_utilizador_monitor.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Escolha um utilizador existente ou escolha um novo.", MsgBoxStyle.Exclamation, "Utilizador");
				this.Cb_departamento_monitor.Enabled = false;
				this.Cb_departamento_monitor.Items.Clear();
				this.Tb_empresa_monitor.Clear();
			}
			else
			{
				this.Tb_empresa_monitor.Clear();
				this.Cb_departamento_monitor.Enabled = true;
				this.Cb_departamento_monitor.Items.Clear();
				ComboBox cb_departamento_monitor = this.Cb_departamento_monitor;
				this.Carregar(ref cb_departamento_monitor, "select departamento from grupos order by departamento asc", "departamento");
				this.Cb_departamento_monitor = cb_departamento_monitor;
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00010D38 File Offset: 0x0000EF38
		private void Ckb_novo_utilizador_monitor_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_novo_utilizador_monitor.Checked;
			if (@checked)
			{
				this.Cb_modelo_monitor.Enabled = false;
				this.Tb_pn_monitor.Enabled = false;
				this.Tb_sn_monitor.Enabled = false;
				this.Cb_utilizador_monitor.Enabled = false;
				this.Cb_utilizador_monitor.Visible = false;
				this.Tb_utilizador_monitor.Enabled = true;
				this.Tb_utilizador_monitor.Visible = true;
				this.Tb_utilizador_monitor.Text = "Utilizador";
				this.Cb_departamento_monitor.Enabled = true;
				this.Cb_departamento_monitor.Items.Clear();
				ComboBox comboBox = this.Cb_departamento_monitor;
				this.Carregar(ref comboBox, "select departamento from grupos order by departamento asc", "departamento");
				this.Cb_departamento_monitor = comboBox;
				this.Tb_empresa_monitor.Clear();
			}
			else
			{
				this.Cb_departamento_monitor.Enabled = false;
				this.Cb_utilizador_monitor.Enabled = true;
				this.Cb_utilizador_monitor.Visible = true;
				this.Tb_utilizador_monitor.Enabled = false;
				this.Tb_utilizador_monitor.Visible = false;
				this.Cb_utilizador_monitor.Items.Clear();
				ComboBox comboBox = this.Cb_utilizador_monitor;
				this.Carregar_ocs(ref comboBox, "select distinct userid, fields_3 from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id where fields_3 =\"Alcanena\"", "utilizador_monitor");
				this.Cb_utilizador_monitor = comboBox;
			}
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00010E89 File Offset: 0x0000F089
		private void Tb_utilizador_monitor_mouseclick(object sender, EventArgs e)
		{
			this.Tb_utilizador_monitor.Clear();
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00010E98 File Offset: 0x0000F098
		private void Cb_departamento_monitor_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_utilizador_monitor.Enabled = false;
			this.Ckb_novo_utilizador_monitor.Enabled = false;
			this.Tb_utilizador_monitor.Enabled = false;
			DataSet ds = new DataSet();
			string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject("select empresa from grupos where departamento ='", this.Cb_departamento_monitor.SelectedItem), "'"));
			ds = acesso_bd.obter_dados(sql, "material");
			this.Tb_empresa_monitor.Text = ds.Tables[0].Rows[0][0].ToString();
			this.Cb_fornecedor_monitor.Enabled = true;
			this.Cb_fornecedor_monitor.Items.Clear();
			ComboBox cb_fornecedor_monitor = this.Cb_fornecedor_monitor;
			this.Carregar(ref cb_fornecedor_monitor, "select distinct fornecedor from fornecedor", "fornecedor");
			this.Cb_fornecedor_monitor = cb_fornecedor_monitor;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00010F74 File Offset: 0x0000F174
		private void Cb_fornecedor_monitor_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.Cb_utilizador_monitor.Text, "", false) != 0 | this.Ckb_novo_utilizador_pc.Checked;
			if (flag)
			{
				this.Cb_modelo_monitor.Enabled = false;
				this.Tb_pn_monitor.Enabled = false;
				this.Tb_sn_monitor.Enabled = false;
				this.Cb_departamento_monitor.Enabled = false;
				this.Tb_empresa_monitor.Enabled = false;
			}
			this.Tb_factura_monitor.Enabled = true;
			bool flag2 = Conversions.ToDouble(this.Nud_monitor.Text) > 1.0;
			if (flag2)
			{
				this.Nud_monitor.Enabled = false;
				this.InserirMonitoresSimilar.Enabled = true;
				this.InserirComputador.Enabled = false;
				this.InserirComputadorSimilar.Enabled = false;
				this.InserirMonitores.Enabled = false;
			}
			else
			{
				this.Nud_monitor.Enabled = true;
				bool enabled = this.InserirPerifericos.Enabled;
				if (enabled)
				{
					this.InserirPerifericos.Focus();
				}
				else
				{
					this.InserirMonitores.Enabled = true;
				}
			}
			bool @checked = this.Rb_monitor_s.Checked;
			if (@checked)
			{
				this.Nud_monitor.Enabled = false;
			}
			this.Ckb_compra_monitor.Enabled = true;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000110C8 File Offset: 0x0000F2C8
		private void InserirMonitores_Click(object sender, EventArgs e)
		{
			bool enabled = this.Rb_monitor_s.Enabled;
			if (enabled)
			{
				bool @checked = this.Rb_fixo.Checked;
				string tipo_computador;
				if (@checked)
				{
					tipo_computador = "Fixo";
				}
				else
				{
					tipo_computador = "Portatil";
				}
				bool checked2 = this.Ckb_novo_utilizador_pc.Checked;
				string utilizador;
				if (checked2)
				{
					utilizador = this.Tb_utilizador_pc.Text;
				}
				else
				{
					utilizador = Conversions.ToString(this.Cb_utilizador_pc.SelectedItem);
				}
				bool flag = DateTime.Compare(this.Dtpicker_compra_pc.Value.Date, DateTime.Today) > 0 | DateTime.Compare(this.Dtpicker_compra_monitor.Value.Date, DateTime.Today) > 0;
				if (flag)
				{
					Interaction.MsgBox("Não pode dar entrada de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
					this.Dtpicker_compra_pc.Select();
				}
				else
				{
					string departamento = Conversions.ToString(this.Cb_departamento_pc.SelectedItem);
					string empresa = this.Tb_empresa_pc.Text;
					DataSet ds = new DataSet();
					string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (tipo_computador,marca_pc,modelo_pc,pn_pc,sn_pc,utilizador_pc,departamento_pc,empresa_pc,fornecedor_pc,factura_pc,licenca_office,ref_licen_office,data_compra_pc,marca_monitor,modelo_monitor,pn_monitor,sn_monitor,utilizador_monitor,departamento_monitor,empresa_monitor,fornecedor_monitor,factura_monitor,data_compra_monitor,atu,data_hora,sistema_operativo) values ('" + tipo_computador + "', '", this.Cb_marca_pc.SelectedItem), "', '"), this.Cb_modelo_pc.SelectedItem), "', '"), this.Tb_pn_pc.Text), "',  '"), this.Tb_sn_pc.Text), "', '"), utilizador), "', '"), departamento), "', '"), empresa), "', '"), this.Cb_fornecedor_pc.SelectedItem), "', '"), this.Tb_factura_pc.Text), "', '"), this.Cb_licenc_office.SelectedItem), "', '"), this.Tb_ref_licenc_office.Text), "',  '"), this.Dtpicker_compra_pc.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.Cb_marca_monitor.SelectedItem), "', '"), this.Cb_modelo_monitor.SelectedItem), "', '"), this.Tb_pn_monitor.Text), "',  '"), this.Tb_sn_monitor.Text), "', '"), utilizador), "', '"), departamento), "', '"), empresa), "', '"), this.Cb_fornecedor_monitor.SelectedItem), "', '"), this.Tb_factura_monitor.Text), "', '"), this.Dtpicker_compra_monitor.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "','Windows 10')"));
					acesso_bd.inserir_logs(sql, "registo_computadores");
					this.pc_so = true;
					this.Comentario();
					this.Limpar_pc();
					this.Limpar_monitor();
					this.Rb_fixo_CheckedChanged(this, new EventArgs());
					this.Rb_fixo.Checked = true;
				}
			}
			else
			{
				bool checked3 = this.Ckb_novo_utilizador_monitor.Checked;
				string utilizador_monitor;
				if (checked3)
				{
					utilizador_monitor = this.Tb_utilizador_monitor.Text;
				}
				else
				{
					utilizador_monitor = Conversions.ToString(this.Cb_utilizador_monitor.SelectedItem);
				}
				bool flag2 = DateTime.Compare(this.Dtpicker_compra_monitor.Value.Date, DateTime.Today) > 0;
				if (flag2)
				{
					Interaction.MsgBox("Não pode dar entrada de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
					this.Dtpicker_compra_monitor.Select();
				}
				else
				{
					DataSet ds2 = new DataSet();
					string sql2 = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (marca_monitor,modelo_monitor,pn_monitor,sn_monitor,utilizador_monitor,departamento_monitor,empresa_monitor,fornecedor_monitor,factura_monitor,data_compra_monitor,atu,data_hora) values ('", this.Cb_marca_monitor.SelectedItem), "', '"), this.Cb_modelo_monitor.SelectedItem), "', '"), this.Tb_pn_monitor.Text), "',  '"), this.Tb_sn_monitor.Text), "', '"), utilizador_monitor), "', '"), this.Cb_departamento_monitor.SelectedItem), "', '"), this.Tb_empresa_monitor.Text), "', '"), this.Cb_fornecedor_monitor.SelectedItem), "', '"), this.Tb_factura_monitor.Text), "', '"), this.Dtpicker_compra_monitor.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
					acesso_bd.inserir_logs(sql2, "registo_computadores");
					this.pc_so = false;
					this.Comentario();
					this.Limpar_monitor();
					this.Mostrar_monitor();
					base.Height = 340;
				}
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0001168C File Offset: 0x0000F88C
		private void InserirMonitoresSimilar_Click(object sender, EventArgs e)
		{
			bool enabled = this.Rb_monitor_s.Enabled;
			if (enabled)
			{
				bool @checked = this.Rb_fixo.Checked;
				string tipo_computador;
				if (@checked)
				{
					tipo_computador = "Fixo";
				}
				else
				{
					tipo_computador = "Portatil";
				}
				bool checked2 = this.Ckb_novo_utilizador_pc.Checked;
				string utilizador;
				if (checked2)
				{
					utilizador = this.Tb_utilizador_pc.Text;
				}
				else
				{
					utilizador = Conversions.ToString(this.Cb_utilizador_pc.SelectedItem);
				}
				bool flag = DateTime.Compare(this.Dtpicker_compra_pc.Value.Date, DateTime.Today) > 0 | DateTime.Compare(this.Dtpicker_compra_monitor.Value.Date, DateTime.Today) > 0;
				if (flag)
				{
					Interaction.MsgBox("Não pode dar entrada de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
					this.Dtpicker_compra_pc.Select();
				}
				else
				{
					string departamento = Conversions.ToString(this.Cb_departamento_pc.SelectedItem);
					string empresa = this.Tb_empresa_pc.Text;
					DataSet ds = new DataSet();
					string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (tipo_computador,marca_pc,modelo_pc,pn_pc,sn_pc,utilizador_pc,departamento_pc,empresa_pc,fornecedor_pc,factura_pc,licenca_office,ref_licen_office,data_compra_pc,marca_monitor,modelo_monitor,pn_monitor,sn_monitor,utilizador_monitor,departamento_monitor,empresa_monitor,fornecedor_monitor,factura_monitor,data_compra_monitor,atu,data_hora) values ('" + tipo_computador + "', '", this.Cb_marca_pc.SelectedItem), "', '"), this.Cb_modelo_pc.SelectedItem), "', '"), this.Tb_pn_pc.Text), "',  '"), this.Tb_sn_pc.Text), "', '"), utilizador), "', '"), departamento), "', '"), empresa), "', '"), this.Cb_fornecedor_pc.SelectedItem), "', '"), this.Tb_factura_pc.Text), "', '"), this.Cb_licenc_office.SelectedItem), "', '"), this.Tb_ref_licenc_office.Text), "',  '"), this.Dtpicker_compra_pc.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.Cb_marca_monitor.SelectedItem), "', '"), this.Cb_modelo_monitor.SelectedItem), "', '"), this.Tb_pn_monitor.Text), "',  '"), this.Tb_sn_monitor.Text), "', '"), utilizador), "', '"), departamento), "', '"), empresa), "', '"), this.Cb_fornecedor_monitor.SelectedItem), "', '"), this.Tb_factura_monitor.Text), "', '"), this.Dtpicker_compra_monitor.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
					acesso_bd.inserir_dados(sql, "registo_computadores");
				}
				this.Nud_monitor.Minimum = 0m;
				string num = this.Nud_monitor.Text;
				string subtra = Conversions.ToString(Conversions.ToDouble(num) - 1.0);
				this.Nud_monitor.Value = Conversions.ToDecimal(subtra);
				this.Bloquear_similar_computador();
				this.Rb_monitor_s.Enabled = true;
				this.Tb_sn_pc.Clear();
				this.Tb_sn_pc.Enabled = true;
				this.Tb_sn_pc.Focus();
				this.Nud_pc.Enabled = false;
				this.Bloquear_similar_monitor();
				this.Tb_sn_monitor.Clear();
				this.Tb_sn_monitor.Enabled = true;
				this.Nud_monitor.Enabled = false;
				bool flag2 = Conversions.ToDouble(subtra) == 0.0;
				if (flag2)
				{
					base.Close();
				}
			}
			else
			{
				bool flag3 = DateTime.Compare(this.Dtpicker_compra_monitor.Value.Date, DateTime.Today) > 0;
				if (flag3)
				{
					Interaction.MsgBox("Não pode introduzir material novo com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
					this.Dtpicker_compra_monitor.Select();
				}
				else
				{
					DataSet ds2 = new DataSet();
					bool checked3 = this.Ckb_novo_utilizador_monitor.Checked;
					string utilizador_monitor;
					if (checked3)
					{
						utilizador_monitor = this.Tb_utilizador_monitor.Text;
					}
					else
					{
						utilizador_monitor = this.Cb_utilizador_monitor.Text;
					}
					string sql2 = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (marca_monitor,modelo_monitor,pn_monitor,sn_monitor,utilizador_monitor,departamento_monitor,empresa_monitor,fornecedor_monitor,factura_monitor,data_compra_monitor,atu,data_hora) values ('", this.Cb_marca_monitor.SelectedItem), "', '"), this.Cb_modelo_monitor.SelectedItem), "', '"), this.Tb_pn_monitor.Text), "',  '"), this.Tb_sn_monitor.Text), "', '"), utilizador_monitor), "', '"), this.Cb_departamento_monitor.SelectedItem), "', '"), this.Tb_empresa_monitor.Text), "', '"), this.Cb_fornecedor_monitor.SelectedItem), "', '"), this.Tb_factura_monitor.Text), "', '"), this.Dtpicker_compra_monitor.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
					acesso_bd.inserir_dados(sql2, "registo_computadores");
				}
				this.Nud_monitor.Minimum = 0m;
				string num2 = this.Nud_monitor.Text;
				string subtra2 = Conversions.ToString(Conversions.ToDouble(num2) - 1.0);
				this.Nud_monitor.Value = Conversions.ToDecimal(subtra2);
				this.Bloquear_similar_monitor();
				this.Tb_sn_monitor.Clear();
				this.Tb_sn_monitor.Enabled = true;
				this.Tb_sn_monitor.Focus();
				this.Nud_monitor.Enabled = false;
				bool flag4 = Conversions.ToDouble(subtra2) == 0.0;
				if (flag4)
				{
					base.Close();
				}
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00011D6C File Offset: 0x0000FF6C
		private void Bloquear_similar_monitor()
		{
			this.Cb_marca_monitor.Enabled = false;
			this.Cb_modelo_monitor.Enabled = false;
			this.Tb_pn_monitor.Enabled = false;
			this.Tb_sn_monitor.Enabled = false;
			this.Cb_utilizador_monitor.Enabled = false;
			this.Tb_utilizador_monitor.Enabled = false;
			this.Ckb_novo_utilizador_monitor.Enabled = false;
			this.Cb_departamento_monitor.Enabled = false;
			this.Tb_empresa_monitor.Enabled = false;
			this.Dtpicker_compra_monitor.Enabled = false;
			this.Ckb_compra_monitor.Enabled = false;
			this.Cb_fornecedor_monitor.Enabled = false;
			this.Tb_factura_monitor.Enabled = false;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00011E24 File Offset: 0x00010024
		private void Nud_Monitor_TextChanged(object sender, EventArgs e)
		{
			string num = this.Nud_monitor.Text;
			bool flag = Operators.CompareString(num, "", false) == 0;
			if (flag)
			{
				this.Nud_monitor.Text = "1";
				this.InserirMonitores.Focus();
			}
			else
			{
				bool flag2 = Conversions.ToDouble(num) > 1.0;
				if (flag2)
				{
					this.InserirMonitoresSimilar.Enabled = true;
					this.InserirMonitores.Enabled = false;
				}
				else
				{
					this.InserirMonitoresSimilar.Enabled = false;
					this.InserirMonitores.Enabled = true;
				}
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00011EC1 File Offset: 0x000100C1
		private void Nud_Monitor_ValueChanged(object sender, EventArgs e)
		{
			this.Nud_monitor.Select(0, this.Nud_pc.Text.Length);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00011EE4 File Offset: 0x000100E4
		private void Cb_tipo_perifericos_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.Rb_monitor_n.Checked & this.Rb_perifericos_s.Checked;
			if (flag)
			{
				this.Cb_fornecedor_pc.Enabled = false;
				this.Tb_factura_pc.Enabled = false;
				this.Nud_pc.Enabled = false;
			}
			bool flag2 = this.Rb_monitor_s.Checked & this.Rb_perifericos_s.Checked;
			if (flag2)
			{
				this.Cb_fornecedor_monitor.Enabled = false;
				this.Tb_factura_monitor.Enabled = false;
				this.Nud_monitor.Enabled = false;
				this.InserirMonitores.Enabled = false;
				this.InserirMonitoresSimilar.Enabled = false;
			}
			this.Tb_sn_perifericos.Enabled = true;
			bool flag3 = Operators.CompareString(this.Cb_utilizador_perifericos.Text, "", false) != 0 | this.Ckb_novo_utilizador_pc.Checked;
			if (flag3)
			{
				this.Cb_fornecedor_perifericos.Enabled = true;
				this.Cb_fornecedor_perifericos.Items.Clear();
				ComboBox comboBox = this.Cb_fornecedor_perifericos;
				this.Carregar(ref comboBox, "select distinct fornecedor from fornecedor", "fornecedor");
				this.Cb_fornecedor_perifericos = comboBox;
			}
			else
			{
				this.Cb_utilizador_perifericos.Enabled = true;
				this.Ckb_novo_utilizador_perifericos.Enabled = true;
				ComboBox comboBox = this.Cb_utilizador_perifericos;
				this.Carregar_ocs(ref comboBox, "select distinct userid, fields_3 from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id where fields_3 =\"Alcanena\" order by userid asc", "utilizador_perifericos");
				this.Cb_utilizador_perifericos = comboBox;
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0001204C File Offset: 0x0001024C
		private void Cb_utilizador_perifericos_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_tipo_perifericos.Enabled = false;
			this.Tb_sn_perifericos.Enabled = false;
			bool flag = Operators.CompareString(this.Cb_utilizador_perifericos.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Escolha um utilizador existente ou escolha um novo.", MsgBoxStyle.Exclamation, "Utilizador");
				this.Cb_departamento_perifericos.Enabled = false;
				this.Cb_departamento_perifericos.Items.Clear();
				this.Tb_empresa_perifericos.Clear();
			}
			else
			{
				this.Tb_empresa_perifericos.Clear();
				this.Cb_departamento_perifericos.Enabled = true;
				this.Cb_departamento_perifericos.Items.Clear();
				ComboBox cb_departamento_perifericos = this.Cb_departamento_perifericos;
				this.Carregar(ref cb_departamento_perifericos, "select departamento from grupos order by departamento asc", "departamento");
				this.Cb_departamento_perifericos = cb_departamento_perifericos;
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00012120 File Offset: 0x00010320
		private void Ckb_novo_utilizador_perifericos_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.Ckb_novo_utilizador_perifericos.Checked;
			if (@checked)
			{
				this.Cb_tipo_perifericos.Enabled = false;
				this.Tb_sn_perifericos.Enabled = false;
				this.Cb_utilizador_perifericos.Enabled = false;
				this.Cb_utilizador_perifericos.Visible = false;
				this.Tb_utilizador_perifericos.Enabled = true;
				this.Tb_utilizador_perifericos.Visible = true;
				this.Tb_utilizador_perifericos.Text = "Utilizador";
				this.Cb_departamento_perifericos.Enabled = true;
				this.Cb_departamento_perifericos.Items.Clear();
				ComboBox comboBox = this.Cb_departamento_perifericos;
				this.Carregar(ref comboBox, "select departamento from grupos order by departamento asc", "departamento");
				this.Cb_departamento_perifericos = comboBox;
				this.Tb_empresa_perifericos.Clear();
			}
			else
			{
				this.Cb_departamento_perifericos.Enabled = false;
				this.Cb_utilizador_perifericos.Enabled = true;
				this.Cb_utilizador_perifericos.Visible = true;
				this.Tb_utilizador_perifericos.Enabled = false;
				this.Tb_utilizador_perifericos.Visible = false;
				this.Cb_utilizador_perifericos.Items.Clear();
				ComboBox comboBox = this.Cb_utilizador_perifericos;
				this.Carregar_ocs(ref comboBox, "select distinct userid, fields_3 from ocsweb.hardware tab_hardware Join ocsweb.accountinfo tab_accountinfo on tab_hardware.id=tab_accountinfo.hardware_id where fields_3 =\"Alcanena\"", "utilizador_perifericos");
				this.Cb_utilizador_perifericos = comboBox;
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00012264 File Offset: 0x00010464
		private void Tb_utilizador_perifericos_mouseclick(object sender, EventArgs e)
		{
			this.Tb_utilizador_perifericos.Clear();
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00012274 File Offset: 0x00010474
		private void Cb_departamento_perifericos_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Cb_utilizador_perifericos.Enabled = false;
			this.Ckb_novo_utilizador_perifericos.Enabled = false;
			this.Tb_utilizador_perifericos.Enabled = false;
			DataSet ds = new DataSet();
			string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject("select empresa from grupos where departamento ='", this.Cb_departamento_perifericos.SelectedItem), "'"));
			ds = acesso_bd.obter_dados(sql, "empresa");
			this.Tb_empresa_perifericos.Text = ds.Tables[0].Rows[0][0].ToString();
			this.Cb_fornecedor_perifericos.Enabled = true;
			this.Cb_fornecedor_perifericos.Items.Clear();
			ComboBox cb_fornecedor_perifericos = this.Cb_fornecedor_perifericos;
			this.Carregar(ref cb_fornecedor_perifericos, "select distinct fornecedor from fornecedor", "fornecedor");
			this.Cb_fornecedor_perifericos = cb_fornecedor_perifericos;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00012350 File Offset: 0x00010550
		private void Cb_fornecedor_perifericos_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.Cb_tipo_perifericos.Text, "", false) != 0 | this.Ckb_novo_utilizador_pc.Checked;
			if (flag)
			{
				this.Cb_tipo_perifericos.Enabled = false;
				this.Tb_sn_perifericos.Enabled = false;
			}
			else
			{
				this.Cb_departamento_perifericos.Enabled = false;
				this.Tb_empresa_perifericos.Enabled = false;
			}
			this.Tb_factura_perifericos.Enabled = true;
			this.Nud_perifericos.Enabled = true;
			this.InserirPerifericos.Enabled = true;
			this.Ckb_compra_perifericos.Enabled = true;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000123F4 File Offset: 0x000105F4
		private void InserirPerifericos_Click(object sender, EventArgs e)
		{
			bool @checked = this.Rb_perifericos_n.Checked;
			if (@checked)
			{
				bool checked2 = this.Ckb_novo_utilizador_perifericos.Checked;
				string utilizador_perifericos;
				if (checked2)
				{
					utilizador_perifericos = this.Tb_utilizador_perifericos.Text;
				}
				else
				{
					utilizador_perifericos = Conversions.ToString(this.Cb_utilizador_perifericos.SelectedItem);
				}
				bool flag = DateTime.Compare(this.Dtpicker_compra_perifericos.Value.Date, DateTime.Today) > 0;
				if (flag)
				{
					Interaction.MsgBox("Não pode dar entrada de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
					this.Dtpicker_compra_perifericos.Select();
				}
				else
				{
					DataSet ds = new DataSet();
					string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (tipo_perifericos,sn_perifericos,utilizador_perifericos,departamento_perifericos,empresa_perifericos,fornecedor_perifericos,factura_perifericos,data_compra_perifericos,atu,data_hora) values ('", this.Cb_tipo_perifericos.SelectedItem), "',  '"), this.Tb_sn_perifericos.Text), "', '"), utilizador_perifericos), "', '"), this.Cb_departamento_perifericos.SelectedItem), "', '"), this.Tb_empresa_perifericos.Text), "', '"), this.Cb_fornecedor_perifericos.SelectedItem), "', '"), this.Tb_factura_perifericos.Text), "', '"), this.Dtpicker_compra_perifericos.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
					acesso_bd.inserir_logs(sql, "registo_computadores");
					this.pc_so = false;
					this.Comentario();
					this.Limpar_perifericos();
					this.Mostrar_perifericos_s_monitor();
					this.Gb_perifericos.Location = new Point(12, 12);
					base.Height = 340;
				}
			}
			bool flag2 = this.Rb_monitor_s.Checked & this.Rb_perifericos_s.Checked;
			if (flag2)
			{
				bool checked3 = this.Rb_fixo.Checked;
				string tipo_computador;
				if (checked3)
				{
					tipo_computador = "Fixo";
				}
				else
				{
					tipo_computador = "Portatil";
				}
				bool checked4 = this.Ckb_novo_utilizador_pc.Checked;
				string utilizador;
				if (checked4)
				{
					utilizador = this.Tb_utilizador_pc.Text;
				}
				else
				{
					utilizador = Conversions.ToString(this.Cb_utilizador_pc.SelectedItem);
				}
				bool flag3 = DateTime.Compare(this.Dtpicker_compra_pc.Value.Date, DateTime.Today) > 0 | DateTime.Compare(this.Dtpicker_compra_monitor.Value.Date, DateTime.Today) > 0;
				if (flag3)
				{
					Interaction.MsgBox("Não pode dar entrada de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
					this.Dtpicker_compra_pc.Select();
				}
				else
				{
					string departamento = Conversions.ToString(this.Cb_departamento_pc.SelectedItem);
					string empresa = this.Tb_empresa_pc.Text;
					DataSet ds2 = new DataSet();
					string sql2 = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (tipo_computador,marca_pc,modelo_pc,pn_pc,sn_pc,utilizador_pc,departamento_pc,empresa_pc,fornecedor_pc,factura_pc,licenca_office,ref_licen_office,data_compra_pc,marca_monitor,modelo_monitor,pn_monitor,sn_monitor,utilizador_monitor,departamento_monitor,empresa_monitor,fornecedor_monitor,factura_monitor,data_compra_monitor,tipo_perifericos,sn_perifericos,utilizador_perifericos,departamento_perifericos,empresa_perifericos,fornecedor_perifericos,factura_perifericos,data_compra_perifericos,atu,data_hora,sistema_operativo) values ('" + tipo_computador + "', '", this.Cb_marca_pc.SelectedItem), "', '"), this.Cb_modelo_pc.SelectedItem), "', '"), this.Tb_pn_pc.Text), "',  '"), this.Tb_sn_pc.Text), "', '"), utilizador), "', '"), departamento), "', '"), empresa), "', '"), this.Cb_fornecedor_pc.SelectedItem), "', '"), this.Tb_factura_pc.Text), "', '"), this.Cb_licenc_office.SelectedItem), "', '"), this.Tb_ref_licenc_office.Text), "',  '"), this.Dtpicker_compra_pc.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.Cb_marca_monitor.SelectedItem), "', '"), this.Cb_modelo_monitor.SelectedItem), "', '"), this.Tb_pn_monitor.Text), "',  '"), this.Tb_sn_monitor.Text), "', '"), utilizador), "', '"), departamento), "', '"), empresa), "', '"), this.Cb_fornecedor_monitor.SelectedItem), "', '"), this.Tb_factura_monitor.Text), "', '"), this.Dtpicker_compra_monitor.Value.ToString("yyyy-MM-dd HH:mm:ss")), "','"), this.Cb_tipo_perifericos.SelectedItem), "',  '"), this.Tb_sn_perifericos.Text), "', '"), utilizador), "', '"), departamento), "', '"), this.Tb_empresa_perifericos.Text), "', '"), this.Cb_fornecedor_perifericos.SelectedItem), "', '"), this.Tb_factura_perifericos.Text), "', '"), this.Dtpicker_compra_perifericos.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "','Windows 10')"));
					acesso_bd.inserir_logs(sql2, "registo_computadores");
					this.pc_so = true;
					this.Comentario();
					this.Limpar_pc();
					this.Limpar_monitor();
					this.Limpar_perifericos();
					this.Rb_fixo_CheckedChanged(this, new EventArgs());
					this.Rb_fixo.Checked = true;
				}
			}
			bool flag4 = this.Rb_monitor_n.Checked & this.Rb_perifericos_s.Checked;
			if (flag4)
			{
				bool checked5 = this.Rb_fixo.Checked;
				string tipo_computador2;
				if (checked5)
				{
					tipo_computador2 = "Fixo";
				}
				else
				{
					tipo_computador2 = "Portatil";
				}
				bool checked6 = this.Ckb_novo_utilizador_pc.Checked;
				string utilizador2;
				if (checked6)
				{
					utilizador2 = this.Tb_utilizador_pc.Text;
				}
				else
				{
					utilizador2 = Conversions.ToString(this.Cb_utilizador_pc.SelectedItem);
				}
				bool flag5 = DateTime.Compare(this.Dtpicker_compra_pc.Value.Date, DateTime.Today) > 0 | DateTime.Compare(this.Dtpicker_compra_perifericos.Value.Date, DateTime.Today) > 0;
				if (flag5)
				{
					Interaction.MsgBox("Não pode dar entrada de material com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
					this.Dtpicker_compra_perifericos.Select();
				}
				else
				{
					string departamento2 = Conversions.ToString(this.Cb_departamento_pc.SelectedItem);
					string empresa2 = this.Tb_empresa_pc.Text;
					DataSet ds3 = new DataSet();
					string sql3 = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (tipo_computador,marca_pc,modelo_pc,pn_pc,sn_pc,utilizador_pc,departamento_pc,empresa_pc,fornecedor_pc,factura_pc,licenca_office,ref_licen_office,data_compra_pc,tipo_perifericos,sn_perifericos,utilizador_perifericos,departamento_perifericos,empresa_perifericos,fornecedor_perifericos,factura_perifericos,data_compra_perifericos,atu,data_hora,sistema_operativo) values ('" + tipo_computador2 + "', '", this.Cb_marca_pc.SelectedItem), "', '"), this.Cb_modelo_pc.SelectedItem), "', '"), this.Tb_pn_pc.Text), "',  '"), this.Tb_sn_pc.Text), "', '"), utilizador2), "', '"), this.Cb_departamento_pc.SelectedItem), "', '"), this.Tb_empresa_pc.Text), "', '"), this.Cb_fornecedor_pc.SelectedItem), "', '"), this.Tb_factura_pc.Text), "', '"), this.Cb_licenc_office.SelectedItem), "', '"), this.Tb_ref_licenc_office.Text), "',  '"), this.Dtpicker_compra_pc.Value.ToString("yyyy-MM-dd HH:mm:ss")), "','"), this.Cb_tipo_perifericos.SelectedItem), "',  '"), this.Tb_sn_perifericos.Text), "', '"), utilizador2), "', '"), departamento2), "', '"), this.Tb_empresa_perifericos.Text), "', '"), this.Cb_fornecedor_perifericos.SelectedItem), "', '"), this.Tb_factura_perifericos.Text), "', '"), this.Dtpicker_compra_perifericos.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "','Windows 10')"));
					acesso_bd.inserir_logs(sql3, "registo_computadores");
					this.pc_so = true;
					this.Comentario();
					this.Limpar_pc();
					this.Limpar_perifericos();
					this.Rb_fixo_CheckedChanged(this, new EventArgs());
					this.Rb_fixo.Checked = true;
				}
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00012E30 File Offset: 0x00011030
		private void InserirPerifericosSimiliar_Click(object sender, EventArgs e)
		{
			bool flag = DateTime.Compare(this.Dtpicker_compra_perifericos.Value.Date, DateTime.Today) > 0;
			if (flag)
			{
				Interaction.MsgBox("Não pode introduzir material novo com data superior ao presente dia!!!", MsgBoxStyle.Exclamation, null);
				this.Dtpicker_compra_perifericos.Select();
			}
			else
			{
				DataSet ds = new DataSet();
				bool @checked = this.Ckb_novo_utilizador_perifericos.Checked;
				string utilizador_perifericos;
				if (@checked)
				{
					utilizador_perifericos = this.Tb_utilizador_perifericos.Text;
				}
				else
				{
					utilizador_perifericos = Conversions.ToString(this.Cb_utilizador_perifericos.SelectedItem);
				}
				string sql = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject("insert into registo_computadores  (tipo_perifericos,sn_perifericos,utilizador_perifericos,departamento_perifericos,empresa_perifericos,fornecedor_perifericos,factura_perifericos,data_compra_perifericos,atu,data_hora) values ('", this.Cb_tipo_perifericos.SelectedItem), "',  '"), this.Tb_sn_perifericos.Text), "', '"), utilizador_perifericos), "', '"), this.Cb_departamento_perifericos.SelectedItem), "', '"), this.Tb_empresa_perifericos.Text), "', '"), this.Cb_fornecedor_perifericos.SelectedItem), "', '"), this.Tb_factura_perifericos.Text), "', '"), this.Dtpicker_compra_perifericos.Value.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), this.atu_login), "' , '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "')"));
				acesso_bd.inserir_dados(sql, "registo_computadores");
			}
			this.Nud_perifericos.Minimum = 0m;
			string num = this.Nud_perifericos.Text;
			string subtra = Conversions.ToString(Conversions.ToDouble(num) - 1.0);
			this.Nud_perifericos.Value = Conversions.ToDecimal(subtra);
			this.Bloquear_similar_perifericos();
			this.Tb_sn_perifericos.Clear();
			this.Tb_sn_perifericos.Enabled = true;
			this.Tb_sn_perifericos.Focus();
			this.Nud_perifericos.Enabled = false;
			bool flag2 = Conversions.ToDouble(subtra) == 0.0;
			if (flag2)
			{
				base.Close();
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00013084 File Offset: 0x00011284
		private void Bloquear_similar_perifericos()
		{
			this.Cb_tipo_perifericos.Enabled = false;
			this.Tb_sn_perifericos.Enabled = false;
			this.Cb_utilizador_perifericos.Enabled = false;
			this.Tb_utilizador_perifericos.Enabled = false;
			this.Ckb_novo_utilizador_perifericos.Enabled = false;
			this.Cb_departamento_perifericos.Enabled = false;
			this.Tb_empresa_perifericos.Enabled = false;
			this.Cb_fornecedor_perifericos.Enabled = false;
			this.Tb_factura_perifericos.Enabled = false;
			this.Dtpicker_compra_perifericos.Enabled = false;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00013114 File Offset: 0x00011314
		private void Nud_perifericos_TextChanged(object sender, EventArgs e)
		{
			string num = this.Nud_perifericos.Text;
			bool flag = Operators.CompareString(num, "", false) == 0;
			if (flag)
			{
				this.Nud_perifericos.Text = "1";
				this.InserirPerifericos.Focus();
			}
			else
			{
				bool flag2 = Conversions.ToDouble(num) > 1.0;
				if (flag2)
				{
					this.InserirPerifericosSimilar.Enabled = true;
					this.InserirPerifericos.Enabled = false;
				}
				else
				{
					this.InserirComputadorSimilar.Enabled = false;
					this.InserirComputador.Enabled = true;
				}
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x000131B1 File Offset: 0x000113B1
		private void Nud_perifericos_ValueChanged(object sender, EventArgs e)
		{
			this.Nud_perifericos.Select(0, this.Nud_perifericos.Text.Length);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000131D4 File Offset: 0x000113D4
		private void Fechar()
		{
			MyProject.Forms.Menu_app.EntradaDeComputadoresToolStripMenuItem.Enabled = true;
			MyProject.Forms.Menu_app.EntradaDeMonitoresToolStripMenuItem.Enabled = true;
			MyProject.Forms.Menu_app.EntradaDePeriféricosToolStripMenuItem.Enabled = true;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00013224 File Offset: 0x00011424
		public void Comentario()
		{
			bool flag = MessageBox.Show("Deseja inserir comentários nesta entrada?", "Opcional", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
			if (flag)
			{
				base.Enabled = false;
				MyProject.Forms.Computadores_observ.ShowDialog();
			}
		}

		// Token: 0x040000A7 RID: 167
		private object atu_login;

		// Token: 0x040000A8 RID: 168
		private string sqlstr;

		// Token: 0x040000A9 RID: 169
		private string sqlstr2;

		// Token: 0x040000AA RID: 170
		public string idreg_computadores;

		// Token: 0x040000AB RID: 171
		public bool pc_so;

		// Token: 0x040000AC RID: 172
		private DataSet ds;

		// Token: 0x040000AD RID: 173
		private string sql;
	}
}
