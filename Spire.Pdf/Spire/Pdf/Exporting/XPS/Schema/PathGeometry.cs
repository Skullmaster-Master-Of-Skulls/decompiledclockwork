using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001C4 RID: 452
	[XmlRoot("PathGeometry", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class PathGeometry
	{
		// Token: 0x06000CAE RID: 3246 RVA: 0x000CBC70 File Offset: 0x000CAC70
		public PathGeometry()
		{
			this.ᜃ = FillRule.EvenOdd;
		}

		/// <remarks />
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x000CBC8C File Offset: 0x000CAC8C
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x000CBCD0 File Offset: 0x000CACD0
		[XmlElement("PathGeometry.Transform")]
		public Transform PathGeometryTransform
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
		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x000CBD14 File Offset: 0x000CAD14
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x000CBD58 File Offset: 0x000CAD58
		[XmlElement("PathFigure")]
		public PathFigure[] PathFigure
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
		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x000CBD9C File Offset: 0x000CAD9C
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x000CBDE0 File Offset: 0x000CADE0
		[XmlAttribute]
		public string Figures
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
		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x000CBE24 File Offset: 0x000CAE24
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x000CBE68 File Offset: 0x000CAE68
		[XmlAttribute]
		[DefaultValue(FillRule.EvenOdd)]
		public FillRule FillRule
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
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x000CBEAC File Offset: 0x000CAEAC
		// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x000CBEF0 File Offset: 0x000CAEF0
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
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x000CBF34 File Offset: 0x000CAF34
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x000CBF78 File Offset: 0x000CAF78
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.microsoft.com/xps/2005/06/resourcedictionary-key")]
		public string Key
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

		// Token: 0x04000D19 RID: 3353
		private Transform ᜀ;

		// Token: 0x04000D1A RID: 3354
		private int[] \u2460\u009E\u00A4\u008F;

		// Token: 0x04000D1B RID: 3355
		private PathFigure[] ᜁ;

		// Token: 0x04000D1C RID: 3356
		private string ᜂ;

		// Token: 0x04000D1D RID: 3357
		private FillRule ᜃ;

		// Token: 0x04000D1E RID: 3358
		private string ᜄ;

		// Token: 0x04000D1F RID: 3359
		private string ᜅ;
	}
}
