using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001B8 RID: 440
	[DebuggerStepThrough]
	[XmlRoot("SolidColorBrush", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[Serializable]
	public class SolidColorBrush
	{
		// Token: 0x06000C16 RID: 3094 RVA: 0x000C954C File Offset: 0x000C854C
		public SolidColorBrush()
		{
			this.ᜀ = 1.0;
		}

		/// <remarks />
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x000C9570 File Offset: 0x000C8570
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x000C95B4 File Offset: 0x000C85B4
		[XmlAttribute]
		[DefaultValue(1)]
		public double Opacity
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
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x000C95F8 File Offset: 0x000C85F8
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x000C963C File Offset: 0x000C863C
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/xps/2005/06/resourcedictionary-key")]
		public string Key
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
		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x000C9680 File Offset: 0x000C8680
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x000C96C4 File Offset: 0x000C86C4
		[XmlAttribute]
		public string Color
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

		// Token: 0x04000CA1 RID: 3233
		private double ᜀ;

		// Token: 0x04000CA2 RID: 3234
		private float[] \u2593\u0080\u0083\u007F;

		// Token: 0x04000CA3 RID: 3235
		private string ᜁ;

		// Token: 0x04000CA4 RID: 3236
		private byte[] \u2460\u00A2\u0095\u0088;

		// Token: 0x04000CA5 RID: 3237
		private byte \u25D9ª\u00A5\u0098;

		// Token: 0x04000CA6 RID: 3238
		private string ᜂ;
	}
}
