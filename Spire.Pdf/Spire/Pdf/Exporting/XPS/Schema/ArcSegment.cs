using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001C6 RID: 454
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DesignerCategory("code")]
	[XmlRoot("ArcSegment", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[Serializable]
	public class ArcSegment
	{
		// Token: 0x06000CC4 RID: 3268 RVA: 0x000CC200 File Offset: 0x000CB200
		public ArcSegment()
		{
			this.ᜅ = true;
		}

		/// <remarks />
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x000CC21C File Offset: 0x000CB21C
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x000CC260 File Offset: 0x000CB260
		[XmlAttribute]
		public string Point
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
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x000CC2A4 File Offset: 0x000CB2A4
		// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x000CC2E8 File Offset: 0x000CB2E8
		[XmlAttribute]
		public string Size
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
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x000CC32C File Offset: 0x000CB32C
		// (set) Token: 0x06000CCA RID: 3274 RVA: 0x000CC370 File Offset: 0x000CB370
		[XmlAttribute]
		public double RotationAngle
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
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x000CC3B4 File Offset: 0x000CB3B4
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x000CC3F8 File Offset: 0x000CB3F8
		[XmlAttribute]
		public bool IsLargeArc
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

		/// <remarks />
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x000CC43C File Offset: 0x000CB43C
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x000CC480 File Offset: 0x000CB480
		[XmlAttribute]
		public SweepDirection SweepDirection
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
				return this.ᜄ;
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
				this.ᜄ = value;
			}
		}

		/// <remarks />
		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x000CC4C4 File Offset: 0x000CB4C4
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x000CC508 File Offset: 0x000CB508
		[DefaultValue(true)]
		[XmlAttribute]
		public bool IsStroked
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		// Token: 0x04000D2A RID: 3370
		private string ᜀ;

		// Token: 0x04000D2B RID: 3371
		private string ᜁ;

		// Token: 0x04000D2C RID: 3372
		private float \u2460\u00AC\u0082ª;

		// Token: 0x04000D2D RID: 3373
		private float[] \u25D9\u009A\u00AB\u0093;

		// Token: 0x04000D2E RID: 3374
		private bool[] \u2593\u009A\u0086\u0096;

		// Token: 0x04000D2F RID: 3375
		private double ᜂ;

		// Token: 0x04000D30 RID: 3376
		private bool ᜃ;

		// Token: 0x04000D31 RID: 3377
		private SweepDirection ᜄ;

		// Token: 0x04000D32 RID: 3378
		private bool ᜅ;
	}
}
