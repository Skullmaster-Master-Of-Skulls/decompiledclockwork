using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001CD RID: 461
	[XmlRoot("LinearGradientBrush", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[Serializable]
	public class LinearGradientBrush
	{
		// Token: 0x06000CE3 RID: 3299 RVA: 0x000CC96C File Offset: 0x000CB96C
		public LinearGradientBrush()
		{
			this.ᜂ = 1.0;
			this.ᜄ = ClrIntMode.SRgbLinearInterpolation;
			this.ᜅ = SpreadMethod.None;
			this.ᜆ = MappingMode.Absolute;
		}

		/// <remarks />
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x000CC9A4 File Offset: 0x000CB9A4
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x000CC9E8 File Offset: 0x000CB9E8
		[XmlElement("LinearGradientBrush.Transform")]
		public Transform LinearGradientBrushTransform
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
		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x000CCA2C File Offset: 0x000CBA2C
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x000CCA70 File Offset: 0x000CBA70
		[XmlArray("LinearGradientBrush.GradientStops")]
		[XmlArrayItem("GradientStop", IsNullable = false)]
		public GradientStop[] LinearGradientBrushGradientStops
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
		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x000CCAB4 File Offset: 0x000CBAB4
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x000CCAF8 File Offset: 0x000CBAF8
		[DefaultValue(1)]
		[XmlAttribute]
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
		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x000CCB3C File Offset: 0x000CBB3C
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x000CCB80 File Offset: 0x000CBB80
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
		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x000CCBC4 File Offset: 0x000CBBC4
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x000CCC08 File Offset: 0x000CBC08
		[XmlAttribute]
		[DefaultValue(ClrIntMode.SRgbLinearInterpolation)]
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
		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x000CCC4C File Offset: 0x000CBC4C
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x000CCC90 File Offset: 0x000CBC90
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
		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x000CCCD4 File Offset: 0x000CBCD4
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x000CCD18 File Offset: 0x000CBD18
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
		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x000CCD5C File Offset: 0x000CBD5C
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x000CCDA0 File Offset: 0x000CBDA0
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
		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x000CCDE4 File Offset: 0x000CBDE4
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x000CCE28 File Offset: 0x000CBE28
		[XmlAttribute]
		public string StartPoint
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
		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x000CCE6C File Offset: 0x000CBE6C
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x000CCEB0 File Offset: 0x000CBEB0
		[XmlAttribute]
		public string EndPoint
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

		// Token: 0x04000D49 RID: 3401
		private long \u25D8\u00A5\u0084\u009A;

		// Token: 0x04000D4A RID: 3402
		private Transform ᜀ;

		// Token: 0x04000D4B RID: 3403
		private GradientStop[] ᜁ;

		// Token: 0x04000D4C RID: 3404
		private double ᜂ;

		// Token: 0x04000D4D RID: 3405
		private byte[] \u2460\u0090\u00A2\u0080;

		// Token: 0x04000D4E RID: 3406
		private string ᜃ;

		// Token: 0x04000D4F RID: 3407
		private ClrIntMode ᜄ;

		// Token: 0x04000D50 RID: 3408
		private SpreadMethod ᜅ;

		// Token: 0x04000D51 RID: 3409
		private float \u25D8\u00A2\u007F\u00A6;

		// Token: 0x04000D52 RID: 3410
		private MappingMode ᜆ;

		// Token: 0x04000D53 RID: 3411
		private byte[] \u2593\u00A6\u0095\u00A1;

		// Token: 0x04000D54 RID: 3412
		private string[] \u25D8\u008B\u0095\u0099;

		// Token: 0x04000D55 RID: 3413
		private long \u25D8\u0087\u008D\u0086;

		// Token: 0x04000D56 RID: 3414
		private string ᜇ;

		// Token: 0x04000D57 RID: 3415
		private string ᜈ;

		// Token: 0x04000D58 RID: 3416
		private string ᜉ;
	}
}
