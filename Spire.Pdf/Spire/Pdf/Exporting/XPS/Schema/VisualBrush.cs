using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001BD RID: 445
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DebuggerStepThrough]
	[XmlRoot("VisualBrush", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[Serializable]
	public class VisualBrush
	{
		// Token: 0x06000C35 RID: 3125 RVA: 0x000C9D2C File Offset: 0x000C8D2C
		public VisualBrush()
		{
			this.ᜂ = 1.0;
			this.ᜇ = TileMode.None;
			this.ᜈ = ViewUnits.Absolute;
			this.ᜉ = ViewUnits.Absolute;
		}

		/// <remarks />
		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x000C9D64 File Offset: 0x000C8D64
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x000C9DA8 File Offset: 0x000C8DA8
		[XmlElement("VisualBrush.Transform")]
		public Transform VisualBrushTransform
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
		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x000C9DEC File Offset: 0x000C8DEC
		// (set) Token: 0x06000C39 RID: 3129 RVA: 0x000C9E30 File Offset: 0x000C8E30
		[XmlElement("VisualBrush.Visual")]
		public Visual VisualBrushVisual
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
		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x000C9E74 File Offset: 0x000C8E74
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x000C9EB8 File Offset: 0x000C8EB8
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
		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x000C9EFC File Offset: 0x000C8EFC
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x000C9F40 File Offset: 0x000C8F40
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
		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x000C9F84 File Offset: 0x000C8F84
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x000C9FC8 File Offset: 0x000C8FC8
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
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x000CA00C File Offset: 0x000C900C
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x000CA050 File Offset: 0x000C9050
		[XmlAttribute]
		public string Viewbox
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
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x000CA094 File Offset: 0x000C9094
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x000CA0D8 File Offset: 0x000C90D8
		[XmlAttribute]
		public string Viewport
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
		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x000CA11C File Offset: 0x000C911C
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x000CA160 File Offset: 0x000C9160
		[DefaultValue(TileMode.None)]
		[XmlAttribute]
		public TileMode TileMode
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
		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x000CA1A4 File Offset: 0x000C91A4
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x000CA1E8 File Offset: 0x000C91E8
		[XmlAttribute]
		public ViewUnits ViewboxUnits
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
		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x000CA22C File Offset: 0x000C922C
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x000CA270 File Offset: 0x000C9270
		[XmlAttribute]
		public ViewUnits ViewportUnits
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
		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x000CA2B4 File Offset: 0x000C92B4
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x000CA2F8 File Offset: 0x000C92F8
		[XmlAttribute]
		public string Visual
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

		// Token: 0x04000CC4 RID: 3268
		private Transform ᜀ;

		// Token: 0x04000CC5 RID: 3269
		private Visual ᜁ;

		// Token: 0x04000CC6 RID: 3270
		private int \u25D8\u00A6\u00A4\u00A9;

		// Token: 0x04000CC7 RID: 3271
		private double ᜂ;

		// Token: 0x04000CC8 RID: 3272
		private string ᜃ;

		// Token: 0x04000CC9 RID: 3273
		private string ᜄ;

		// Token: 0x04000CCA RID: 3274
		private string ᜅ;

		// Token: 0x04000CCB RID: 3275
		private string ᜆ;

		// Token: 0x04000CCC RID: 3276
		private TileMode ᜇ;

		// Token: 0x04000CCD RID: 3277
		private ViewUnits ᜈ;

		// Token: 0x04000CCE RID: 3278
		private ViewUnits ᜉ;

		// Token: 0x04000CCF RID: 3279
		private string ᜊ;
	}
}
