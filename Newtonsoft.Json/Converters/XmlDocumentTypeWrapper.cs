using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E3 RID: 227
	internal class XmlDocumentTypeWrapper : XmlNodeWrapper, IXmlDocumentType, IXmlNode
	{
		// Token: 0x06000C51 RID: 3153 RVA: 0x00031AFD File Offset: 0x0002FCFD
		public XmlDocumentTypeWrapper(XmlDocumentType documentType)
			: base(documentType)
		{
			this._documentType = documentType;
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x00031B0D File Offset: 0x0002FD0D
		public string Name
		{
			get
			{
				return this._documentType.Name;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00031B1A File Offset: 0x0002FD1A
		public string System
		{
			get
			{
				return this._documentType.SystemId;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x00031B27 File Offset: 0x0002FD27
		public string Public
		{
			get
			{
				return this._documentType.PublicId;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00031B34 File Offset: 0x0002FD34
		public string InternalSubset
		{
			get
			{
				return this._documentType.InternalSubset;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x00031B41 File Offset: 0x0002FD41
		public override string LocalName
		{
			get
			{
				return "DOCTYPE";
			}
		}

		// Token: 0x040003CD RID: 973
		private readonly XmlDocumentType _documentType;
	}
}
