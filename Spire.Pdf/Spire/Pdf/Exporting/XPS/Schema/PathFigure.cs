using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001C5 RID: 453
	[DebuggerStepThrough]
	[XmlRoot("PathFigure", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[Serializable]
	public class PathFigure
	{
		// Token: 0x06000CBB RID: 3259 RVA: 0x000CBFBC File Offset: 0x000CAFBC
		public PathFigure()
		{
			this.ᜁ = false;
			this.ᜃ = true;
		}

		/// <remarks />
		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x000CBFE0 File Offset: 0x000CAFE0
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x000CC024 File Offset: 0x000CB024
		[XmlElement("PolyLineSegment", typeof(PolyLineSegment))]
		[XmlElement("PolyQuadraticBezierSegment", typeof(PolyQuadraticBezierSegment))]
		[XmlElement("ArcSegment", typeof(ArcSegment))]
		[XmlElement("PolyBezierSegment", typeof(PolyBezierSegment))]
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
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x000CC068 File Offset: 0x000CB068
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x000CC0AC File Offset: 0x000CB0AC
		[DefaultValue(false)]
		[XmlAttribute]
		public bool IsClosed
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
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x000CC0F0 File Offset: 0x000CB0F0
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x000CC134 File Offset: 0x000CB134
		[XmlAttribute]
		public string StartPoint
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
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x000CC178 File Offset: 0x000CB178
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x000CC1BC File Offset: 0x000CB1BC
		[DefaultValue(true)]
		[XmlAttribute]
		public bool IsFilled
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

		// Token: 0x04000D20 RID: 3360
		private int \u2460\u0095\u008F\u00A0;

		// Token: 0x04000D21 RID: 3361
		private object[] ᜀ;

		// Token: 0x04000D22 RID: 3362
		private bool ᜁ;

		// Token: 0x04000D23 RID: 3363
		private byte[] \u25D9\u0095\u0084\u00AD;

		// Token: 0x04000D24 RID: 3364
		private string ᜂ;

		// Token: 0x04000D25 RID: 3365
		private long \u25D8\u00AF\u009E\u009A;

		// Token: 0x04000D26 RID: 3366
		private int[] \u25D8\u0087\u00AC\u00A3;

		// Token: 0x04000D27 RID: 3367
		private int[] \u2593\u009C\u00AB\u008D;

		// Token: 0x04000D28 RID: 3368
		private long \u2460\u009C\u008F\u0083;

		// Token: 0x04000D29 RID: 3369
		private bool ᜃ;
	}
}
