using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001A0 RID: 416
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DesignerCategory("code")]
	[XmlRoot("OutlineEntry", Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure", IsNullable = false)]
	[DebuggerStepThrough]
	[Serializable]
	public class OutlineEntry
	{
		// Token: 0x06000BA4 RID: 2980 RVA: 0x000C7B0C File Offset: 0x000C6B0C
		public OutlineEntry()
		{
			this.ᜀ = 1;
		}

		/// <remarks />
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x000C7B28 File Offset: 0x000C6B28
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x000C7B6C File Offset: 0x000C6B6C
		[DefaultValue(1)]
		[XmlAttribute]
		public int OutlineLevel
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
		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x000C7BB0 File Offset: 0x000C6BB0
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x000C7BF4 File Offset: 0x000C6BF4
		[XmlAttribute(DataType = "anyURI")]
		public string OutlineTarget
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
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x000C7C38 File Offset: 0x000C6C38
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x000C7C7C File Offset: 0x000C6C7C
		[XmlAttribute]
		public string Description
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
		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x000C7CC0 File Offset: 0x000C6CC0
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x000C7D04 File Offset: 0x000C6D04
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
		public string lang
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

		// Token: 0x04000C19 RID: 3097
		private int ᜀ;

		// Token: 0x04000C1A RID: 3098
		private int[] \u25D8\u00A2\u008E\u0087;

		// Token: 0x04000C1B RID: 3099
		private string ᜁ;

		// Token: 0x04000C1C RID: 3100
		private long \u25D9\u0099\u0084\u009B;

		// Token: 0x04000C1D RID: 3101
		private string ᜂ;

		// Token: 0x04000C1E RID: 3102
		private long \u25D8\u0097\u009F\u0097;

		// Token: 0x04000C1F RID: 3103
		private byte \u25D8\u00AF\u00A8\u0082;

		// Token: 0x04000C20 RID: 3104
		private byte[] \u25D9\u0083\u0087ª;

		// Token: 0x04000C21 RID: 3105
		private string ᜃ;
	}
}
