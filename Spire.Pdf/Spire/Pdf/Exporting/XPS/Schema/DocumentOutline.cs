using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x0200019F RID: 415
	[XmlRoot("DocumentOutline", Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure", IsNullable = false)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06/documentstructure")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[Serializable]
	public class DocumentOutline
	{
		/// <remarks />
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x000C79E8 File Offset: 0x000C69E8
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x000C7A2C File Offset: 0x000C6A2C
		[XmlElement("OutlineEntry")]
		public OutlineEntry[] OutlineEntry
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
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x000C7A70 File Offset: 0x000C6A70
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x000C7AB4 File Offset: 0x000C6AB4
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
		public string lang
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

		// Token: 0x04000C15 RID: 3093
		private float \u25D9\u009C\u00A2\u0094;

		// Token: 0x04000C16 RID: 3094
		private string[] \u2593\u00A6\u0088\u009E;

		// Token: 0x04000C17 RID: 3095
		private OutlineEntry[] ᜀ;

		// Token: 0x04000C18 RID: 3096
		private string ᜁ;
	}
}
