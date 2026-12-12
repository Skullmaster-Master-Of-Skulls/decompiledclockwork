using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001B9 RID: 441
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[XmlRoot("ImageBrush", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[Serializable]
	public class ImageBrush
	{
		// Token: 0x06000C1D RID: 3101 RVA: 0x000C9708 File Offset: 0x000C8708
		public ImageBrush()
		{
			this.ᜁ = 1.0;
			this.ᜆ = TileMode.None;
			this.ᜇ = ViewUnits.Absolute;
			this.ᜈ = ViewUnits.Absolute;
		}

		/// <remarks />
		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x000C9740 File Offset: 0x000C8740
		// (set) Token: 0x06000C1F RID: 3103 RVA: 0x000C9784 File Offset: 0x000C8784
		[XmlElement("ImageBrush.Transform")]
		public Transform ImageBrushTransform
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
		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x000C97C8 File Offset: 0x000C87C8
		// (set) Token: 0x06000C21 RID: 3105 RVA: 0x000C980C File Offset: 0x000C880C
		[XmlAttribute]
		[DefaultValue(1)]
		public double Opacity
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
		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x000C9850 File Offset: 0x000C8850
		// (set) Token: 0x06000C23 RID: 3107 RVA: 0x000C9894 File Offset: 0x000C8894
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
		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x000C98D8 File Offset: 0x000C88D8
		// (set) Token: 0x06000C25 RID: 3109 RVA: 0x000C991C File Offset: 0x000C891C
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
		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x000C9960 File Offset: 0x000C8960
		// (set) Token: 0x06000C27 RID: 3111 RVA: 0x000C99A4 File Offset: 0x000C89A4
		[XmlAttribute]
		public string Viewbox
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
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x000C99E8 File Offset: 0x000C89E8
		// (set) Token: 0x06000C29 RID: 3113 RVA: 0x000C9A2C File Offset: 0x000C8A2C
		[XmlAttribute]
		public string Viewport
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
		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x000C9A70 File Offset: 0x000C8A70
		// (set) Token: 0x06000C2B RID: 3115 RVA: 0x000C9AB4 File Offset: 0x000C8AB4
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
		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x000C9AF8 File Offset: 0x000C8AF8
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x000C9B3C File Offset: 0x000C8B3C
		[XmlAttribute]
		public ViewUnits ViewboxUnits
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
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x000C9B80 File Offset: 0x000C8B80
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x000C9BC4 File Offset: 0x000C8BC4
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
		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x000C9C08 File Offset: 0x000C8C08
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x000C9C4C File Offset: 0x000C8C4C
		[XmlAttribute]
		public string ImageSource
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

		// Token: 0x04000CA7 RID: 3239
		private byte \u25D9\u009B\u008A\u00A6;

		// Token: 0x04000CA8 RID: 3240
		private Transform ᜀ;

		// Token: 0x04000CA9 RID: 3241
		private double ᜁ;

		// Token: 0x04000CAA RID: 3242
		private string ᜂ;

		// Token: 0x04000CAB RID: 3243
		private string[] \u2593\u0095\u0098\u0094;

		// Token: 0x04000CAC RID: 3244
		private string ᜃ;

		// Token: 0x04000CAD RID: 3245
		private string ᜄ;

		// Token: 0x04000CAE RID: 3246
		private string ᜅ;

		// Token: 0x04000CAF RID: 3247
		private bool[] \u25D9\u009E\u009F\u00AE;

		// Token: 0x04000CB0 RID: 3248
		private TileMode ᜆ;

		// Token: 0x04000CB1 RID: 3249
		private string[] \u25D8\u0080\u00A0\u007F;

		// Token: 0x04000CB2 RID: 3250
		private int[] \u25D9\u009A\u0087\u00A4;

		// Token: 0x04000CB3 RID: 3251
		private ViewUnits ᜇ;

		// Token: 0x04000CB4 RID: 3252
		private ViewUnits ᜈ;

		// Token: 0x04000CB5 RID: 3253
		private string ᜉ;
	}
}
