using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001C2 RID: 450
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlRoot("Glyphs", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[DebuggerStepThrough]
	[Serializable]
	public class Glyphs
	{
		// Token: 0x06000C7A RID: 3194 RVA: 0x000CAEC4 File Offset: 0x000C9EC4
		public Glyphs()
		{
			int num = 13;
			base..ctor();
			this.ᜄ = PdfNamedAction.b("뮊", num);
			this.ᜌ = false;
			this.ᜏ = StyleSimulations.None;
			this.\u1712 = 1.0;
		}

		/// <remarks />
		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x000CAF14 File Offset: 0x000C9F14
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x000CAF58 File Offset: 0x000C9F58
		[XmlElement("Glyphs.RenderTransform")]
		public Transform GlyphsRenderTransform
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
		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x000CAF9C File Offset: 0x000C9F9C
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x000CAFE0 File Offset: 0x000C9FE0
		[XmlElement("Glyphs.Clip")]
		public Geometry GlyphsClip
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
		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x000CB024 File Offset: 0x000CA024
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x000CB068 File Offset: 0x000CA068
		[XmlElement("Glyphs.OpacityMask")]
		public Brush GlyphsOpacityMask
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
		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x000CB0AC File Offset: 0x000CA0AC
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x000CB0F0 File Offset: 0x000CA0F0
		[XmlElement("Glyphs.Fill")]
		public Brush GlyphsFill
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
		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x000CB134 File Offset: 0x000CA134
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x000CB178 File Offset: 0x000CA178
		[DefaultValue("0")]
		[XmlAttribute(DataType = "integer")]
		public string BidiLevel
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
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x000CB1BC File Offset: 0x000CA1BC
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x000CB200 File Offset: 0x000CA200
		[XmlAttribute]
		public string CaretStops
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
		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x000CB244 File Offset: 0x000CA244
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x000CB288 File Offset: 0x000CA288
		[XmlAttribute]
		public string DeviceFontName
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
		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x000CB2CC File Offset: 0x000CA2CC
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x000CB310 File Offset: 0x000CA310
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
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x000CB354 File Offset: 0x000CA354
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x000CB398 File Offset: 0x000CA398
		[XmlAttribute]
		public double FontRenderingEmSize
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
		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x000CB3DC File Offset: 0x000CA3DC
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x000CB420 File Offset: 0x000CA420
		[XmlAttribute(DataType = "anyURI")]
		public string FontUri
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
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x000CB464 File Offset: 0x000CA464
		// (set) Token: 0x06000C90 RID: 3216 RVA: 0x000CB4A8 File Offset: 0x000CA4A8
		[XmlAttribute]
		public double OriginX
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
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x000CB4EC File Offset: 0x000CA4EC
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x000CB530 File Offset: 0x000CA530
		[XmlAttribute]
		public double OriginY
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
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x000CB574 File Offset: 0x000CA574
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x000CB5B8 File Offset: 0x000CA5B8
		[XmlAttribute]
		[DefaultValue(false)]
		public bool IsSideways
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
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x000CB5FC File Offset: 0x000CA5FC
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x000CB640 File Offset: 0x000CA640
		[XmlAttribute]
		public string Indices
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
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x000CB684 File Offset: 0x000CA684
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x000CB6C8 File Offset: 0x000CA6C8
		[XmlAttribute]
		public string UnicodeString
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
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x000CB70C File Offset: 0x000CA70C
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x000CB750 File Offset: 0x000CA750
		[DefaultValue(StyleSimulations.None)]
		[XmlAttribute]
		public StyleSimulations StyleSimulations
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
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x000CB794 File Offset: 0x000CA794
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x000CB7D8 File Offset: 0x000CA7D8
		[XmlAttribute]
		public string RenderTransform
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
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x000CB81C File Offset: 0x000CA81C
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x000CB860 File Offset: 0x000CA860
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
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x000CB8A4 File Offset: 0x000CA8A4
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x000CB8E8 File Offset: 0x000CA8E8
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
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x000CB92C File Offset: 0x000CA92C
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x000CB970 File Offset: 0x000CA970
		[XmlAttribute]
		public string OpacityMask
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
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x000CB9B4 File Offset: 0x000CA9B4
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x000CB9F8 File Offset: 0x000CA9F8
		[XmlAttribute(DataType = "ID")]
		public string Name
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
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x000CBA3C File Offset: 0x000CAA3C
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x000CBA80 File Offset: 0x000CAA80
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
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x000CBAC4 File Offset: 0x000CAAC4
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x000CBB08 File Offset: 0x000CAB08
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
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x000CBB4C File Offset: 0x000CAB4C
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x000CBB90 File Offset: 0x000CAB90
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

		// Token: 0x04000CF8 RID: 3320
		private Transform ᜀ;

		// Token: 0x04000CF9 RID: 3321
		private Geometry ᜁ;

		// Token: 0x04000CFA RID: 3322
		private byte \u25D9\u00A8\u008A\u00AE;

		// Token: 0x04000CFB RID: 3323
		private Brush ᜂ;

		// Token: 0x04000CFC RID: 3324
		private Brush ᜃ;

		// Token: 0x04000CFD RID: 3325
		private byte[] \u25D8\u0089ª\u008D;

		// Token: 0x04000CFE RID: 3326
		private string ᜄ;

		// Token: 0x04000CFF RID: 3327
		private string ᜅ;

		// Token: 0x04000D00 RID: 3328
		private string ᜆ;

		// Token: 0x04000D01 RID: 3329
		private string ᜇ;

		// Token: 0x04000D02 RID: 3330
		private double ᜈ;

		// Token: 0x04000D03 RID: 3331
		private string ᜉ;

		// Token: 0x04000D04 RID: 3332
		private byte \u2593\u00A0\u00A8\u00AD;

		// Token: 0x04000D05 RID: 3333
		private double ᜊ;

		// Token: 0x04000D06 RID: 3334
		private double ᜋ;

		// Token: 0x04000D07 RID: 3335
		private bool ᜌ;

		// Token: 0x04000D08 RID: 3336
		private string ᜍ;

		// Token: 0x04000D09 RID: 3337
		private string ᜎ;

		// Token: 0x04000D0A RID: 3338
		private int \u25D9\u009F\u00A0ª;

		// Token: 0x04000D0B RID: 3339
		private StyleSimulations ᜏ;

		// Token: 0x04000D0C RID: 3340
		private string ᜐ;

		// Token: 0x04000D0D RID: 3341
		private int \u2593\u0084\u008B\u00A6;

		// Token: 0x04000D0E RID: 3342
		private string ᜑ;

		// Token: 0x04000D0F RID: 3343
		private double \u1712;

		// Token: 0x04000D10 RID: 3344
		private string \u1713;

		// Token: 0x04000D11 RID: 3345
		private string \u1714;

		// Token: 0x04000D12 RID: 3346
		private string \u1715;

		// Token: 0x04000D13 RID: 3347
		private string \u1716;

		// Token: 0x04000D14 RID: 3348
		private int[] \u2609\u0094\u0083\u00A1;

		// Token: 0x04000D15 RID: 3349
		private string \u1717;
	}
}
