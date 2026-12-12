using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001AE RID: 430
	[XmlRoot("TableCellStructure", Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure", IsNullable = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure")]
	[DesignerCategory("code")]
	[Serializable]
	public class TableCell
	{
		// Token: 0x06000BE2 RID: 3042 RVA: 0x000C88EC File Offset: 0x000C78EC
		public TableCell()
		{
			this.ᜂ = 1;
			this.ᜃ = 1;
		}

		/// <remarks />
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x000C8910 File Offset: 0x000C7910
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x000C8954 File Offset: 0x000C7954
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("ParagraphStructure", typeof(Paragraph))]
		[XmlElement("TableStructure", typeof(Table))]
		[XmlElement("ListStructure", typeof(List))]
		[XmlElement("FigureStructure", typeof(Figure))]
		public object[] Items
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <remarks />
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x000C8998 File Offset: 0x000C7998
		// (set) Token: 0x06000BE6 RID: 3046 RVA: 0x000C89DC File Offset: 0x000C79DC
		[XmlElement("ItemsElementName")]
		[XmlIgnore]
		public ItemsChoiceType[] ItemsElementName
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ = value;
			}
		}

		/// <remarks />
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x000C8A20 File Offset: 0x000C7A20
		// (set) Token: 0x06000BE8 RID: 3048 RVA: 0x000C8A64 File Offset: 0x000C7A64
		[DefaultValue(1)]
		[XmlAttribute]
		public int RowSpan
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜂ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <remarks />
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x000C8AA8 File Offset: 0x000C7AA8
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x000C8AEC File Offset: 0x000C7AEC
		[XmlAttribute]
		[DefaultValue(1)]
		public int ColumnSpan
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜃ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜃ = value;
			}
		}

		// Token: 0x04000C62 RID: 3170
		private byte \u25D9\u009E\u0091\u0097;

		// Token: 0x04000C63 RID: 3171
		private object[] ᜀ;

		// Token: 0x04000C64 RID: 3172
		private float[] \u25D9\u009B\u00A2\u00AE;

		// Token: 0x04000C65 RID: 3173
		private ItemsChoiceType[] ᜁ;

		// Token: 0x04000C66 RID: 3174
		private bool \u25D9\u009A\u0082\u0080;

		// Token: 0x04000C67 RID: 3175
		private string \u2460\u00A5\u0099\u00AD;

		// Token: 0x04000C68 RID: 3176
		private int ᜂ;

		// Token: 0x04000C69 RID: 3177
		private int ᜃ;
	}
}
