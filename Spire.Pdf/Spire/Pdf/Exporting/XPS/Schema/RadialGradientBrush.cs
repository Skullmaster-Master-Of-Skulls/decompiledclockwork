using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001D2 RID: 466
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[XmlRoot("RadialGradientBrush", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[DesignerCategory("code")]
	[Serializable]
	public class RadialGradientBrush
	{
		// Token: 0x06000CFD RID: 3325 RVA: 0x000CD018 File Offset: 0x000CC018
		public RadialGradientBrush()
		{
			this.ᜂ = 1.0;
			this.ᜄ = ClrIntMode.SRgbLinearInterpolation;
			this.ᜅ = SpreadMethod.Pad;
			this.ᜆ = MappingMode.Absolute;
		}

		/// <remarks />
		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x000CD050 File Offset: 0x000CC050
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x000CD094 File Offset: 0x000CC094
		[XmlElement("RadialGradientBrush.Transform")]
		public Transform RadialGradientBrushTransform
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
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x000CD0D8 File Offset: 0x000CC0D8
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x000CD11C File Offset: 0x000CC11C
		[XmlArray("RadialGradientBrush.GradientStops")]
		[XmlArrayItem("GradientStop", IsNullable = false)]
		public GradientStop[] RadialGradientBrushGradientStops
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
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x000CD160 File Offset: 0x000CC160
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x000CD1A4 File Offset: 0x000CC1A4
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
		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x000CD1E8 File Offset: 0x000CC1E8
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x000CD22C File Offset: 0x000CC22C
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/xps/2005/06/resourcedictionary-key")]
		public string Key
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
		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x000CD270 File Offset: 0x000CC270
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x000CD2B4 File Offset: 0x000CC2B4
		[DefaultValue(ClrIntMode.SRgbLinearInterpolation)]
		[XmlAttribute]
		public ClrIntMode ColorInterpolationMode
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
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x000CD2F8 File Offset: 0x000CC2F8
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x000CD33C File Offset: 0x000CC33C
		[DefaultValue(SpreadMethod.Pad)]
		[XmlAttribute]
		public SpreadMethod SpreadMethod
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

		/// <remarks />
		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x000CD380 File Offset: 0x000CC380
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x000CD3C4 File Offset: 0x000CC3C4
		[XmlAttribute]
		public MappingMode MappingMode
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x000CD408 File Offset: 0x000CC408
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x000CD44C File Offset: 0x000CC44C
		[XmlAttribute]
		public string Transform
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
				return this.ᜇ;
			}
			set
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
				this.ᜇ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x000CD490 File Offset: 0x000CC490
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x000CD4D4 File Offset: 0x000CC4D4
		[XmlAttribute]
		public string Center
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
				return this.ᜈ;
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
				this.ᜈ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x000CD518 File Offset: 0x000CC518
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x000CD55C File Offset: 0x000CC55C
		[XmlAttribute]
		public string GradientOrigin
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
				return this.ᜉ;
			}
			set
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
				this.ᜉ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x000CD5A0 File Offset: 0x000CC5A0
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x000CD5E4 File Offset: 0x000CC5E4
		[XmlAttribute]
		public double RadiusX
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
				return this.ᜊ;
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
				this.ᜊ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x000CD628 File Offset: 0x000CC628
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x000CD66C File Offset: 0x000CC66C
		[XmlAttribute]
		public double RadiusY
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
				return this.ᜋ;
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
				this.ᜋ = value;
			}
		}

		// Token: 0x04000D6A RID: 3434
		private Transform ᜀ;

		// Token: 0x04000D6B RID: 3435
		private GradientStop[] ᜁ;

		// Token: 0x04000D6C RID: 3436
		private double ᜂ;

		// Token: 0x04000D6D RID: 3437
		private string ᜃ;

		// Token: 0x04000D6E RID: 3438
		private ClrIntMode ᜄ;

		// Token: 0x04000D6F RID: 3439
		private long[] \u2593\u0099\u009E\u009F;

		// Token: 0x04000D70 RID: 3440
		private SpreadMethod ᜅ;

		// Token: 0x04000D71 RID: 3441
		private MappingMode ᜆ;

		// Token: 0x04000D72 RID: 3442
		private float[] \u25D9\u00AB\u00AE\u0097;

		// Token: 0x04000D73 RID: 3443
		private string ᜇ;

		// Token: 0x04000D74 RID: 3444
		private string ᜈ;

		// Token: 0x04000D75 RID: 3445
		private string ᜉ;

		// Token: 0x04000D76 RID: 3446
		private double ᜊ;

		// Token: 0x04000D77 RID: 3447
		private double ᜋ;
	}
}
