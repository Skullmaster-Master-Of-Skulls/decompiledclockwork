using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020000C8 RID: 200
	internal class XmlAsyncCheckReaderWithLineInfoNSSchema : XmlAsyncCheckReaderWithLineInfoNS, IXmlSchemaInfo
	{
		// Token: 0x06000759 RID: 1881 RVA: 0x000188F1 File Offset: 0x00016AF1
		public XmlAsyncCheckReaderWithLineInfoNSSchema(XmlReader reader)
			: base(reader)
		{
			this.readerAsIXmlSchemaInfo = (IXmlSchemaInfo)reader;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00018906 File Offset: 0x00016B06
		XmlSchemaValidity IXmlSchemaInfo.Validity
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.Validity;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00018913 File Offset: 0x00016B13
		bool IXmlSchemaInfo.IsDefault
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.IsDefault;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00018920 File Offset: 0x00016B20
		bool IXmlSchemaInfo.IsNil
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.IsNil;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0001892D File Offset: 0x00016B2D
		XmlSchemaSimpleType IXmlSchemaInfo.MemberType
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.MemberType;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x0001893A File Offset: 0x00016B3A
		XmlSchemaType IXmlSchemaInfo.SchemaType
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.SchemaType;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00018947 File Offset: 0x00016B47
		XmlSchemaElement IXmlSchemaInfo.SchemaElement
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.SchemaElement;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00018954 File Offset: 0x00016B54
		XmlSchemaAttribute IXmlSchemaInfo.SchemaAttribute
		{
			get
			{
				return this.readerAsIXmlSchemaInfo.SchemaAttribute;
			}
		}

		// Token: 0x040002DF RID: 735
		private readonly IXmlSchemaInfo readerAsIXmlSchemaInfo;
	}
}
