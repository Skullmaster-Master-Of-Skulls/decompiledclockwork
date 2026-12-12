using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Spire.Pdf.Exporting.XPS.Schema
{
	/// <remarks />
	// Token: 0x020001C1 RID: 449
	[XmlType(Namespace = "http://schemas.microsoft.com/xps/2005/06")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlRoot("ResourceDictionary", Namespace = "http://schemas.microsoft.com/xps/2005/06", IsNullable = false)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ResourceDictionary
	{
		/// <remarks />
		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x000CADA0 File Offset: 0x000C9DA0
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x000CADE4 File Offset: 0x000C9DE4
		[XmlElement("VisualBrush", typeof(VisualBrush))]
		[XmlElement("Path", typeof(Path))]
		[XmlElement("RadialGradientBrush", typeof(RadialGradientBrush))]
		[XmlElement("Glyphs", typeof(Glyphs))]
		[XmlElement("SolidColorBrush", typeof(SolidColorBrush))]
		[XmlElement("LinearGradientBrush", typeof(LinearGradientBrush))]
		[XmlElement("ImageBrush", typeof(ImageBrush))]
		[XmlElement("Canvas", typeof(Canvas))]
		[XmlElement("MatrixTransform", typeof(MatrixTransform))]
		[XmlElement("PathGeometry", typeof(PathGeometry))]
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
		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x000CAE28 File Offset: 0x000C9E28
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x000CAE6C File Offset: 0x000C9E6C
		[XmlAttribute(DataType = "anyURI")]
		public string Source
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

		// Token: 0x04000CF4 RID: 3316
		private long \u25D9\u009E\u0082\u0084;

		// Token: 0x04000CF5 RID: 3317
		private int \u25D8\u0090\u0091\u00AC;

		// Token: 0x04000CF6 RID: 3318
		private object[] ᜀ;

		// Token: 0x04000CF7 RID: 3319
		private string ᜁ;
	}
}
