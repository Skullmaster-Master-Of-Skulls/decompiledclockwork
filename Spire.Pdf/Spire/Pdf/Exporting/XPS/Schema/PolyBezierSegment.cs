using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001C8 RID: 456
	[XmlRoot("PolyBezierSegment", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class PolyBezierSegment
	{
		// Token: 0x06000CD1 RID: 3281 RVA: 0x000CC54C File Offset: 0x000CB54C
		public PolyBezierSegment()
		{
			this.ᜁ = true;
		}

		/// <remarks />
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x000CC568 File Offset: 0x000CB568
		// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x000CC5AC File Offset: 0x000CB5AC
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
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x000CC5F0 File Offset: 0x000CB5F0
		// (set) Token: 0x06000CD5 RID: 3285 RVA: 0x000CC634 File Offset: 0x000CB634
		[XmlAttribute]
		[DefaultValue(true)]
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

		// Token: 0x04000D36 RID: 3382
		private long \u25D8\u0092\u009F\u00A3;

		// Token: 0x04000D37 RID: 3383
		private string ᜀ;

		// Token: 0x04000D38 RID: 3384
		private bool ᜁ;
	}
}
