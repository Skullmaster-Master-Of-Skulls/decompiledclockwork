using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001C9 RID: 457
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[XmlRoot("PolyLineSegment", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class PolyLineSegment
	{
		// Token: 0x06000CD6 RID: 3286 RVA: 0x000CC678 File Offset: 0x000CB678
		public PolyLineSegment()
		{
			this.ᜁ = true;
		}

		/// <remarks />
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x000CC694 File Offset: 0x000CB694
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x000CC6D8 File Offset: 0x000CB6D8
		[XmlAttribute]
		public string Points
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
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x000CC71C File Offset: 0x000CB71C
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x000CC760 File Offset: 0x000CB760
		[DefaultValue(true)]
		[XmlAttribute]
		public bool IsStroked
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

		// Token: 0x04000D39 RID: 3385
		private byte \u2609\u008F\u00AF\u0099;

		// Token: 0x04000D3A RID: 3386
		private string ᜀ;

		// Token: 0x04000D3B RID: 3387
		private float[] \u25D8\u0088\u008F\u009C;

		// Token: 0x04000D3C RID: 3388
		private bool ᜁ;
	}
}
