using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000113 RID: 275
	internal sealed class XmlNameEx : XmlName
	{
		// Token: 0x0600132A RID: 4906 RVA: 0x0005001C File Offset: 0x0004E21C
		internal XmlNameEx(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo)
			: base(prefix, localName, ns, hashCode, ownerDoc, next)
		{
			this.SetValidity(schemaInfo.Validity);
			this.SetIsDefault(schemaInfo.IsDefault);
			this.SetIsNil(schemaInfo.IsNil);
			this.memberType = schemaInfo.MemberType;
			this.schemaType = schemaInfo.SchemaType;
			this.decl = ((schemaInfo.SchemaElement != null) ? schemaInfo.SchemaElement : schemaInfo.SchemaAttribute);
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x00050098 File Offset: 0x0004E298
		public override XmlSchemaValidity Validity
		{
			get
			{
				if (!this.ownerDoc.CanReportValidity)
				{
					return XmlSchemaValidity.NotKnown;
				}
				return (XmlSchemaValidity)(this.flags & 3);
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x000500B1 File Offset: 0x0004E2B1
		public override bool IsDefault
		{
			get
			{
				return (this.flags & 4) > 0;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x000500BE File Offset: 0x0004E2BE
		public override bool IsNil
		{
			get
			{
				return (this.flags & 8) > 0;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x000500CB File Offset: 0x0004E2CB
		public override XmlSchemaSimpleType MemberType
		{
			get
			{
				return this.memberType;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x000500D3 File Offset: 0x0004E2D3
		public override XmlSchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x000500DB File Offset: 0x0004E2DB
		public override XmlSchemaElement SchemaElement
		{
			get
			{
				return this.decl as XmlSchemaElement;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x000500E8 File Offset: 0x0004E2E8
		public override XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return this.decl as XmlSchemaAttribute;
			}
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000500F5 File Offset: 0x0004E2F5
		public void SetValidity(XmlSchemaValidity value)
		{
			this.flags = (byte)(((int)this.flags & -4) | (int)((byte)value));
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0005010A File Offset: 0x0004E30A
		public void SetIsDefault(bool value)
		{
			if (value)
			{
				this.flags |= 4;
				return;
			}
			this.flags = (byte)((int)this.flags & -5);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0005012F File Offset: 0x0004E32F
		public void SetIsNil(bool value)
		{
			if (value)
			{
				this.flags |= 8;
				return;
			}
			this.flags = (byte)((int)this.flags & -9);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00050154 File Offset: 0x0004E354
		public override bool Equals(IXmlSchemaInfo schemaInfo)
		{
			return schemaInfo != null && schemaInfo.Validity == (XmlSchemaValidity)(this.flags & 3) && schemaInfo.IsDefault == (this.flags & 4) > 0 && schemaInfo.IsNil == (this.flags & 8) > 0 && schemaInfo.MemberType == this.memberType && schemaInfo.SchemaType == this.schemaType && schemaInfo.SchemaElement == this.decl as XmlSchemaElement && schemaInfo.SchemaAttribute == this.decl as XmlSchemaAttribute;
		}

		// Token: 0x04000555 RID: 1365
		private byte flags;

		// Token: 0x04000556 RID: 1366
		private XmlSchemaSimpleType memberType;

		// Token: 0x04000557 RID: 1367
		private XmlSchemaType schemaType;

		// Token: 0x04000558 RID: 1368
		private object decl;

		// Token: 0x04000559 RID: 1369
		private const byte ValidityMask = 3;

		// Token: 0x0400055A RID: 1370
		private const byte IsDefaultBit = 4;

		// Token: 0x0400055B RID: 1371
		private const byte IsNilBit = 8;
	}
}
