using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001D4 RID: 468
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlRoot("Path", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[Serializable]
	public class Path
	{
		// Token: 0x06000D16 RID: 3350 RVA: 0x000CD6B0 File Offset: 0x000CC6B0
		public Path()
		{
			this.ᜊ = 1.0;
			this.ᜎ = DashCap.Flat;
			this.ᜏ = 0.0;
			this.ᜐ = LineCap.Flat;
			this.ᜑ = LineCap.Flat;
			this.\u1712 = LineJoin.Miter;
			this.\u1713 = 10.0;
			this.\u1714 = 1.0;
		}

		/// <remarks />
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x000CD71C File Offset: 0x000CC71C
		// (set) Token: 0x06000D18 RID: 3352 RVA: 0x000CD760 File Offset: 0x000CC760
		[XmlElement("Path.RenderTransform")]
		public Transform PathRenderTransform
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
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x000CD7A4 File Offset: 0x000CC7A4
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x000CD7E8 File Offset: 0x000CC7E8
		[XmlElement("Path.Clip")]
		public Geometry PathClip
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
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x000CD82C File Offset: 0x000CC82C
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x000CD870 File Offset: 0x000CC870
		[XmlElement("Path.OpacityMask")]
		public Brush PathOpacityMask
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
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x000CD8B4 File Offset: 0x000CC8B4
		// (set) Token: 0x06000D1E RID: 3358 RVA: 0x000CD8F8 File Offset: 0x000CC8F8
		[XmlElement("Path.Fill")]
		public Brush PathFill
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
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x000CD93C File Offset: 0x000CC93C
		// (set) Token: 0x06000D20 RID: 3360 RVA: 0x000CD980 File Offset: 0x000CC980
		[XmlElement("Path.Stroke")]
		public Brush PathStroke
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
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x000CD9C4 File Offset: 0x000CC9C4
		// (set) Token: 0x06000D22 RID: 3362 RVA: 0x000CDA08 File Offset: 0x000CCA08
		[XmlElement("Path.Data")]
		public Geometry PathData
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
		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x000CDA4C File Offset: 0x000CCA4C
		// (set) Token: 0x06000D24 RID: 3364 RVA: 0x000CDA90 File Offset: 0x000CCA90
		[XmlAttribute]
		public string Data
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
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x000CDAD4 File Offset: 0x000CCAD4
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x000CDB18 File Offset: 0x000CCB18
		[XmlAttribute]
		public string Fill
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
		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x000CDB5C File Offset: 0x000CCB5C
		// (set) Token: 0x06000D28 RID: 3368 RVA: 0x000CDBA0 File Offset: 0x000CCBA0
		[XmlAttribute]
		public string RenderTransform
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
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x000CDBE4 File Offset: 0x000CCBE4
		// (set) Token: 0x06000D2A RID: 3370 RVA: 0x000CDC28 File Offset: 0x000CCC28
		[XmlAttribute]
		public string Clip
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
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x000CDC6C File Offset: 0x000CCC6C
		// (set) Token: 0x06000D2C RID: 3372 RVA: 0x000CDCB0 File Offset: 0x000CCCB0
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
		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x000CDCF4 File Offset: 0x000CCCF4
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x000CDD38 File Offset: 0x000CCD38
		[XmlAttribute]
		public string OpacityMask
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

		/// <remarks />
		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x000CDD7C File Offset: 0x000CCD7C
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x000CDDC0 File Offset: 0x000CCDC0
		[XmlAttribute]
		public string Stroke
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
				return this.ᜌ;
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
				this.ᜌ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x000CDE04 File Offset: 0x000CCE04
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x000CDE48 File Offset: 0x000CCE48
		[XmlAttribute]
		public string StrokeDashArray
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
				return this.ᜍ;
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
				this.ᜍ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x000CDE8C File Offset: 0x000CCE8C
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x000CDED0 File Offset: 0x000CCED0
		[XmlAttribute]
		[DefaultValue(DashCap.Flat)]
		public DashCap StrokeDashCap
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
				return this.ᜎ;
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
				this.ᜎ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x000CDF14 File Offset: 0x000CCF14
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x000CDF58 File Offset: 0x000CCF58
		[XmlAttribute]
		[DefaultValue(0)]
		public double StrokeDashOffset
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
				return this.ᜏ;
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
				this.ᜏ = value;
			}
		}

		/// <remarks />
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x000CDF9C File Offset: 0x000CCF9C
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x000CDFE0 File Offset: 0x000CCFE0
		[DefaultValue(LineCap.Flat)]
		[XmlAttribute]
		public LineCap StrokeEndLineCap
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
				return this.ᜐ;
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
				this.ᜐ = value;
			}
		}

		/// <remarks />
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x000CE024 File Offset: 0x000CD024
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x000CE068 File Offset: 0x000CD068
		[XmlAttribute]
		[DefaultValue(LineCap.Flat)]
		public LineCap StrokeStartLineCap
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
				return this.ᜑ;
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
				this.ᜑ = value;
			}
		}

		/// <remarks />
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x000CE0AC File Offset: 0x000CD0AC
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x000CE0F0 File Offset: 0x000CD0F0
		[DefaultValue(LineJoin.Miter)]
		[XmlAttribute]
		public LineJoin StrokeLineJoin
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
				return this.\u1712;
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
				this.\u1712 = value;
			}
		}

		/// <remarks />
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x000CE134 File Offset: 0x000CD134
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x000CE178 File Offset: 0x000CD178
		[DefaultValue(10)]
		[XmlAttribute]
		public double StrokeMiterLimit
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
				return this.\u1713;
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
				this.\u1713 = value;
			}
		}

		/// <remarks />
		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x000CE1BC File Offset: 0x000CD1BC
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x000CE200 File Offset: 0x000CD200
		[DefaultValue(1)]
		[XmlAttribute]
		public double StrokeThickness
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
				return this.\u1714;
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
				this.\u1714 = value;
			}
		}

		/// <remarks />
		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x000CE244 File Offset: 0x000CD244
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x000CE288 File Offset: 0x000CD288
		[XmlAttribute(DataType = "ID")]
		public string Name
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
				return this.\u1715;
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
				this.\u1715 = value;
			}
		}

		/// <remarks />
		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x000CE2CC File Offset: 0x000CD2CC
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x000CE310 File Offset: 0x000CD310
		[XmlAttribute("FixedPage.NavigateUri", DataType = "anyURI")]
		public string FixedPageNavigateUri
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
				return this.\u1716;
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
				this.\u1716 = value;
			}
		}

		/// <remarks />
		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x000CE354 File Offset: 0x000CD354
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x000CE398 File Offset: 0x000CD398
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
				return this.\u1717;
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
				this.\u1717 = value;
			}
		}

		/// <remarks />
		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x000CE3DC File Offset: 0x000CD3DC
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x000CE420 File Offset: 0x000CD420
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
				return this.\u1718;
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
				this.\u1718 = value;
			}
		}

		/// <remarks />
		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x000CE464 File Offset: 0x000CD464
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x000CE4A8 File Offset: 0x000CD4A8
		[XmlAttribute("AutomationProperties.Name")]
		public string AutomationPropertiesName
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
				return this.\u1719;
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
				this.\u1719 = value;
			}
		}

		/// <remarks />
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x000CE4EC File Offset: 0x000CD4EC
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x000CE530 File Offset: 0x000CD530
		[XmlAttribute("AutomationProperties.HelpText")]
		public string AutomationPropertiesHelpText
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
				return this.\u171A;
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
				this.\u171A = value;
			}
		}

		/// <remarks />
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x000CE574 File Offset: 0x000CD574
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x000CE5B8 File Offset: 0x000CD5B8
		[XmlAttribute]
		public bool SnapsToDevicePixels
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
				return this.\u171B;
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
				this.\u171B = value;
			}
		}

		/// <remarks />
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x000CE5FC File Offset: 0x000CD5FC
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x000CE640 File Offset: 0x000CD640
		[XmlIgnore]
		public bool SnapsToDevicePixelsSpecified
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
				return this.\u171C;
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
				this.\u171C = value;
			}
		}

		// Token: 0x04000D7D RID: 3453
		private Transform ᜀ;

		// Token: 0x04000D7E RID: 3454
		private Geometry ᜁ;

		// Token: 0x04000D7F RID: 3455
		private Brush ᜂ;

		// Token: 0x04000D80 RID: 3456
		private Brush ᜃ;

		// Token: 0x04000D81 RID: 3457
		private Brush ᜄ;

		// Token: 0x04000D82 RID: 3458
		private Geometry ᜅ;

		// Token: 0x04000D83 RID: 3459
		private string ᜆ;

		// Token: 0x04000D84 RID: 3460
		private string ᜇ;

		// Token: 0x04000D85 RID: 3461
		private string ᜈ;

		// Token: 0x04000D86 RID: 3462
		private string ᜉ;

		// Token: 0x04000D87 RID: 3463
		private double ᜊ;

		// Token: 0x04000D88 RID: 3464
		private float[] \u2593\u008D\u0083\u0094;

		// Token: 0x04000D89 RID: 3465
		private string ᜋ;

		// Token: 0x04000D8A RID: 3466
		private float[] \u25D8\u009F\u0095\u00A9;

		// Token: 0x04000D8B RID: 3467
		private string ᜌ;

		// Token: 0x04000D8C RID: 3468
		private string ᜍ;

		// Token: 0x04000D8D RID: 3469
		private DashCap ᜎ;

		// Token: 0x04000D8E RID: 3470
		private double ᜏ;

		// Token: 0x04000D8F RID: 3471
		private LineCap ᜐ;

		// Token: 0x04000D90 RID: 3472
		private byte[] \u2593\u00A0\u00AF\u00A6;

		// Token: 0x04000D91 RID: 3473
		private LineCap ᜑ;

		// Token: 0x04000D92 RID: 3474
		private LineJoin \u1712;

		// Token: 0x04000D93 RID: 3475
		private double \u1713;

		// Token: 0x04000D94 RID: 3476
		private double \u1714;

		// Token: 0x04000D95 RID: 3477
		private string \u1715;

		// Token: 0x04000D96 RID: 3478
		private string \u1716;

		// Token: 0x04000D97 RID: 3479
		private string \u1717;

		// Token: 0x04000D98 RID: 3480
		private string \u1718;

		// Token: 0x04000D99 RID: 3481
		private string \u1719;

		// Token: 0x04000D9A RID: 3482
		private string \u171A;

		// Token: 0x04000D9B RID: 3483
		private bool \u171B;

		// Token: 0x04000D9C RID: 3484
		private bool \u171C;
	}
}
