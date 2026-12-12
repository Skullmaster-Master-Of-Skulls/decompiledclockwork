using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001BF RID: 447
	[XmlRoot("Canvas", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class Canvas
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x000CA3D8 File Offset: 0x000C93D8
		public Canvas()
		{
			this.ᜇ = 1.0;
		}

		/// <remarks />
		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x000CA3FC File Offset: 0x000C93FC
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x000CA440 File Offset: 0x000C9440
		[XmlElement("Canvas.Resources")]
		public Resources CanvasResources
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
		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x000CA484 File Offset: 0x000C9484
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x000CA4C8 File Offset: 0x000C94C8
		[XmlElement("Canvas.RenderTransform")]
		public Transform CanvasRenderTransform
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
		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x000CA50C File Offset: 0x000C950C
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x000CA550 File Offset: 0x000C9550
		[XmlElement("Canvas.Clip")]
		public Geometry CanvasClip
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
		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x000CA594 File Offset: 0x000C9594
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x000CA5D8 File Offset: 0x000C95D8
		[XmlElement("Canvas.OpacityMask")]
		public Brush CanvasOpacityMask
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
		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x000CA61C File Offset: 0x000C961C
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x000CA660 File Offset: 0x000C9660
		[XmlElement("Glyphs", typeof(Glyphs))]
		[XmlElement("Canvas", typeof(Canvas))]
		[XmlElement("Path", typeof(Path))]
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
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x000CA6A4 File Offset: 0x000C96A4
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x000CA6E8 File Offset: 0x000C96E8
		[XmlAttribute]
		public string RenderTransform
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
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x000CA72C File Offset: 0x000C972C
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x000CA770 File Offset: 0x000C9770
		[XmlAttribute]
		public string Clip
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
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x000CA7B4 File Offset: 0x000C97B4
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x000CA7F8 File Offset: 0x000C97F8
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
		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x000CA83C File Offset: 0x000C983C
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x000CA880 File Offset: 0x000C9880
		[XmlAttribute]
		public string OpacityMask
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
		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x000CA8C4 File Offset: 0x000C98C4
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x000CA908 File Offset: 0x000C9908
		[XmlAttribute(DataType = "ID")]
		public string Name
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
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x000CA94C File Offset: 0x000C994C
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x000CA990 File Offset: 0x000C9990
		[XmlAttribute("RenderOptions.EdgeMode")]
		public EdgeMode RenderOptionsEdgeMode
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
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x000CA9D4 File Offset: 0x000C99D4
		// (set) Token: 0x06000C67 RID: 3175 RVA: 0x000CAA18 File Offset: 0x000C9A18
		[XmlIgnore]
		public bool RenderOptionsEdgeModeSpecified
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
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x000CAA5C File Offset: 0x000C9A5C
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x000CAAA0 File Offset: 0x000C9AA0
		[XmlAttribute("FixedPage.NavigateUri", DataType = "anyURI")]
		public string FixedPageNavigateUri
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
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x000CAAE4 File Offset: 0x000C9AE4
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x000CAB28 File Offset: 0x000C9B28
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
		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x000CAB6C File Offset: 0x000C9B6C
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x000CABB0 File Offset: 0x000C9BB0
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
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x000CABF4 File Offset: 0x000C9BF4
		// (set) Token: 0x06000C6F RID: 3183 RVA: 0x000CAC38 File Offset: 0x000C9C38
		[XmlAttribute("AutomationProperties.Name")]
		public string AutomationPropertiesName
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
		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x000CAC7C File Offset: 0x000C9C7C
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x000CACC0 File Offset: 0x000C9CC0
		[XmlAttribute("AutomationProperties.HelpText")]
		public string AutomationPropertiesHelpText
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

		// Token: 0x04000CD7 RID: 3287
		private bool \u25D8\u00AB\u008C\u009C;

		// Token: 0x04000CD8 RID: 3288
		private Resources ᜀ;

		// Token: 0x04000CD9 RID: 3289
		private Transform ᜁ;

		// Token: 0x04000CDA RID: 3290
		private Geometry ᜂ;

		// Token: 0x04000CDB RID: 3291
		private Brush ᜃ;

		// Token: 0x04000CDC RID: 3292
		private object[] ᜄ;

		// Token: 0x04000CDD RID: 3293
		private string ᜅ;

		// Token: 0x04000CDE RID: 3294
		private long[] \u2609\u0085\u009F\u00AF;

		// Token: 0x04000CDF RID: 3295
		private string ᜆ;

		// Token: 0x04000CE0 RID: 3296
		private double ᜇ;

		// Token: 0x04000CE1 RID: 3297
		private string ᜈ;

		// Token: 0x04000CE2 RID: 3298
		private string ᜉ;

		// Token: 0x04000CE3 RID: 3299
		private EdgeMode ᜊ;

		// Token: 0x04000CE4 RID: 3300
		private bool ᜋ;

		// Token: 0x04000CE5 RID: 3301
		private float[] \u25D9\u007F\u009A\u00A8;

		// Token: 0x04000CE6 RID: 3302
		private string ᜌ;

		// Token: 0x04000CE7 RID: 3303
		private long \u25D9\u00AB\u00A5\u0092;

		// Token: 0x04000CE8 RID: 3304
		private byte[] \u25D9\u00AD\u0086\u00AD;

		// Token: 0x04000CE9 RID: 3305
		private string ᜍ;

		// Token: 0x04000CEA RID: 3306
		private string ᜎ;

		// Token: 0x04000CEB RID: 3307
		private string ᜏ;

		// Token: 0x04000CEC RID: 3308
		private byte[] \u2593\u00A1\u0081\u0087;

		// Token: 0x04000CED RID: 3309
		private string ᜐ;

		// Token: 0x04000CEE RID: 3310
		internal object ᜑ;
	}
}
