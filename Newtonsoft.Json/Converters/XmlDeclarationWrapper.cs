using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E2 RID: 226
	internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
	{
		// Token: 0x06000C4B RID: 3147 RVA: 0x00031AAA File Offset: 0x0002FCAA
		public XmlDeclarationWrapper(XmlDeclaration declaration)
			: base(declaration)
		{
			this._declaration = declaration;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00031ABA File Offset: 0x0002FCBA
		public string Version
		{
			get
			{
				return this._declaration.Version;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00031AC7 File Offset: 0x0002FCC7
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x00031AD4 File Offset: 0x0002FCD4
		public string Encoding
		{
			get
			{
				return this._declaration.Encoding;
			}
			set
			{
				this._declaration.Encoding = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x00031AE2 File Offset: 0x0002FCE2
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x00031AEF File Offset: 0x0002FCEF
		public string Standalone
		{
			get
			{
				return this._declaration.Standalone;
			}
			set
			{
				this._declaration.Standalone = value;
			}
		}

		// Token: 0x040003CC RID: 972
		private readonly XmlDeclaration _declaration;
	}
}
