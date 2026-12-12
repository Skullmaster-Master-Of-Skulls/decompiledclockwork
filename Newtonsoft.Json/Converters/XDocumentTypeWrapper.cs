using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EB RID: 235
	internal class XDocumentTypeWrapper : XObjectWrapper, IXmlDocumentType, IXmlNode
	{
		// Token: 0x06000C90 RID: 3216 RVA: 0x00031E69 File Offset: 0x00030069
		public XDocumentTypeWrapper(XDocumentType documentType)
			: base(documentType)
		{
			this._documentType = documentType;
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00031E79 File Offset: 0x00030079
		public string Name
		{
			get
			{
				return this._documentType.Name;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00031E86 File Offset: 0x00030086
		public string System
		{
			get
			{
				return this._documentType.SystemId;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x00031E93 File Offset: 0x00030093
		public string Public
		{
			get
			{
				return this._documentType.PublicId;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00031EA0 File Offset: 0x000300A0
		public string InternalSubset
		{
			get
			{
				return this._documentType.InternalSubset;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x00031EAD File Offset: 0x000300AD
		public override string LocalName
		{
			get
			{
				return "DOCTYPE";
			}
		}

		// Token: 0x040003D2 RID: 978
		private readonly XDocumentType _documentType;
	}
}
