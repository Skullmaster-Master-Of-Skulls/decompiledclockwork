using System;
using System.Xml;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EA RID: 234
	internal class XDeclarationWrapper : XObjectWrapper, IXmlDeclaration, IXmlNode
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00031E0A File Offset: 0x0003000A
		internal XDeclaration Declaration { get; }

		// Token: 0x06000C89 RID: 3209 RVA: 0x00031E12 File Offset: 0x00030012
		public XDeclarationWrapper(XDeclaration declaration)
			: base(null)
		{
			this.Declaration = declaration;
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x00031E22 File Offset: 0x00030022
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.XmlDeclaration;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00031E26 File Offset: 0x00030026
		public string Version
		{
			get
			{
				return this.Declaration.Version;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x00031E33 File Offset: 0x00030033
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x00031E40 File Offset: 0x00030040
		public string Encoding
		{
			get
			{
				return this.Declaration.Encoding;
			}
			set
			{
				this.Declaration.Encoding = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00031E4E File Offset: 0x0003004E
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x00031E5B File Offset: 0x0003005B
		public string Standalone
		{
			get
			{
				return this.Declaration.Standalone;
			}
			set
			{
				this.Declaration.Standalone = value;
			}
		}
	}
}
