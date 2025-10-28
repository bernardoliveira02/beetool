using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace BeeTool
{
	/// <summary>
	/// Represents a strongly typed in-memory cache of data.
	/// </summary>
	// Token: 0x0200000F RID: 15
	[DesignerCategory("code")]
	[ToolboxItem(true)]
	[XmlSchemaProvider("GetTypedDataSetSchema")]
	[XmlRoot("DataSet1")]
	[HelpKeyword("vs.data.DataSet")]
	[Serializable]
	public class DataSet1 : DataSet
	{
		// Token: 0x0600023B RID: 571 RVA: 0x000150E0 File Offset: 0x000132E0
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataSet1()
		{
			this._schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
			base.BeginInit();
			this.InitClass();
			CollectionChangeEventHandler schemaChangedHandler = new CollectionChangeEventHandler(this.SchemaChanged);
			base.Tables.CollectionChanged += schemaChangedHandler;
			base.Relations.CollectionChanged += schemaChangedHandler;
			base.EndInit();
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00015138 File Offset: 0x00013338
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected DataSet1(SerializationInfo info, StreamingContext context) : base(info, context, false)
		{
			this._schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
			bool flag = base.IsBinarySerialized(info, context);
			if (flag)
			{
				this.InitVars(false);
				CollectionChangeEventHandler schemaChangedHandler = new CollectionChangeEventHandler(this.SchemaChanged);
				this.Tables.CollectionChanged += schemaChangedHandler;
				this.Relations.CollectionChanged += schemaChangedHandler;
			}
			else
			{
				string strSchema = Conversions.ToString(info.GetValue("XmlSchema", typeof(string)));
				bool flag2 = base.DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema;
				if (flag2)
				{
					DataSet ds = new DataSet();
					ds.ReadXmlSchema(new XmlTextReader(new StringReader(strSchema)));
					base.DataSetName = ds.DataSetName;
					base.Prefix = ds.Prefix;
					base.Namespace = ds.Namespace;
					base.Locale = ds.Locale;
					base.CaseSensitive = ds.CaseSensitive;
					base.EnforceConstraints = ds.EnforceConstraints;
					base.Merge(ds, false, MissingSchemaAction.Add);
					this.InitVars();
				}
				else
				{
					base.ReadXmlSchema(new XmlTextReader(new StringReader(strSchema)));
				}
				base.GetSerializationData(info, context);
				CollectionChangeEventHandler schemaChangedHandler2 = new CollectionChangeEventHandler(this.SchemaChanged);
				base.Tables.CollectionChanged += schemaChangedHandler2;
				this.Relations.CollectionChanged += schemaChangedHandler2;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00015290 File Offset: 0x00013490
		// (set) Token: 0x0600023E RID: 574 RVA: 0x000152A8 File Offset: 0x000134A8
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public override SchemaSerializationMode SchemaSerializationMode
		{
			get
			{
				return this._schemaSerializationMode;
			}
			set
			{
				this._schemaSerializationMode = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600023F RID: 575 RVA: 0x000152B4 File Offset: 0x000134B4
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new DataTableCollection Tables
		{
			get
			{
				return base.Tables;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000240 RID: 576 RVA: 0x000152CC File Offset: 0x000134CC
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new DataRelationCollection Relations
		{
			get
			{
				return base.Relations;
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000152E4 File Offset: 0x000134E4
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void InitializeDerivedDataSet()
		{
			base.BeginInit();
			this.InitClass();
			base.EndInit();
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000152FC File Offset: 0x000134FC
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataSet Clone()
		{
			DataSet1 cln = (DataSet1)base.Clone();
			cln.InitVars();
			cln.SchemaSerializationMode = this.SchemaSerializationMode;
			return cln;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00015330 File Offset: 0x00013530
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override bool ShouldSerializeTables()
		{
			return false;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00015344 File Offset: 0x00013544
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override bool ShouldSerializeRelations()
		{
			return false;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00015358 File Offset: 0x00013558
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void ReadXmlSerializable(XmlReader reader)
		{
			bool flag = base.DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema;
			if (flag)
			{
				this.Reset();
				DataSet ds = new DataSet();
				ds.ReadXml(reader);
				base.DataSetName = ds.DataSetName;
				base.Prefix = ds.Prefix;
				base.Namespace = ds.Namespace;
				base.Locale = ds.Locale;
				base.CaseSensitive = ds.CaseSensitive;
				base.EnforceConstraints = ds.EnforceConstraints;
				base.Merge(ds, false, MissingSchemaAction.Add);
				this.InitVars();
			}
			else
			{
				base.ReadXml(reader);
				this.InitVars();
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x000153FC File Offset: 0x000135FC
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override XmlSchema GetSchemaSerializable()
		{
			MemoryStream stream = new MemoryStream();
			base.WriteXmlSchema(new XmlTextWriter(stream, null));
			stream.Position = 0L;
			return XmlSchema.Read(new XmlTextReader(stream), null);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00015437 File Offset: 0x00013637
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			this.InitVars(true);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000EEA1 File Offset: 0x0000D0A1
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars(bool initTable)
		{
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00015442 File Offset: 0x00013642
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			base.DataSetName = "DataSet1";
			base.Prefix = "";
			base.Namespace = "http://tempuri.org/DataSet1.xsd";
			base.EnforceConstraints = true;
			this.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0001547C File Offset: 0x0001367C
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void SchemaChanged(object sender, CollectionChangeEventArgs e)
		{
			bool flag = e.Action == CollectionChangeAction.Remove;
			if (flag)
			{
				this.InitVars();
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x000154A0 File Offset: 0x000136A0
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
		{
			DataSet1 ds = new DataSet1();
			XmlSchemaComplexType type = new XmlSchemaComplexType();
			XmlSchemaSequence sequence = new XmlSchemaSequence();
			XmlSchemaAny any = new XmlSchemaAny();
			any.Namespace = ds.Namespace;
			sequence.Items.Add(any);
			type.Particle = sequence;
			XmlSchema dsSchema = ds.GetSchemaSerializable();
			bool flag = xs.Contains(dsSchema.TargetNamespace);
			if (flag)
			{
				MemoryStream s = new MemoryStream();
				MemoryStream s2 = new MemoryStream();
				try
				{
					dsSchema.Write(s);
					foreach (object obj in xs.Schemas(dsSchema.TargetNamespace))
					{
						XmlSchema schema = (XmlSchema)obj;
						s2.SetLength(0L);
						schema.Write(s2);
						bool flag2 = s.Length == s2.Length;
						if (flag2)
						{
							s.Position = 0L;
							s2.Position = 0L;
							while (s.Position != s.Length && s.ReadByte() == s2.ReadByte())
							{
							}
							bool flag3 = s.Position == s.Length;
							if (flag3)
							{
								return type;
							}
						}
					}
				}
				finally
				{
					bool flag4 = s != null;
					if (flag4)
					{
						s.Close();
					}
					bool flag5 = s2 != null;
					if (flag5)
					{
						s2.Close();
					}
				}
			}
			xs.Add(dsSchema);
			return type;
		}

		// Token: 0x040000C8 RID: 200
		private SchemaSerializationMode _schemaSerializationMode;
	}
}
