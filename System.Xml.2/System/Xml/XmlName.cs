using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000112 RID: 274
	internal class XmlName : IXmlSchemaInfo
	{
		// Token: 0x06001319 RID: 4889 RVA: 0x0004FE6D File Offset: 0x0004E06D
		public static XmlName Create(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo)
		{
			if (schemaInfo == null)
			{
				return new XmlName(prefix, localName, ns, hashCode, ownerDoc, next);
			}
			return new XmlNameEx(prefix, localName, ns, hashCode, ownerDoc, next, schemaInfo);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0004FE90 File Offset: 0x0004E090
		internal XmlName(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next)
		{
			this.prefix = prefix;
			this.localName = localName;
			this.ns = ns;
			this.name = null;
			this.hashCode = hashCode;
			this.ownerDoc = ownerDoc;
			this.next = next;
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x0004FECC File Offset: 0x0004E0CC
		public string LocalName
		{
			get
			{
				return this.localName;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x0004FED4 File Offset: 0x0004E0D4
		public string NamespaceURI
		{
			get
			{
				return this.ns;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x0004FEDC File Offset: 0x0004E0DC
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x0004FEE4 File Offset: 0x0004E0E4
		public int HashCode
		{
			get
			{
				return this.hashCode;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x0004FEEC File Offset: 0x0004E0EC
		public XmlDocument OwnerDocument
		{
			get
			{
				return this.ownerDoc;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x0004FEF4 File Offset: 0x0004E0F4
		public string Name
		{
			get
			{
				if (this.name == null)
				{
					if (this.prefix.Length > 0)
					{
						if (this.localName.Length > 0)
						{
							string text = this.prefix + ":" + this.localName;
							XmlNameTable nameTable = this.ownerDoc.NameTable;
							lock (nameTable)
							{
								if (this.name == null)
								{
									this.name = this.ownerDoc.NameTable.Add(text);
								}
								goto IL_0099;
							}
						}
						this.name = this.prefix;
					}
					else
					{
						this.name = this.localName;
					}
				}
				IL_0099:
				return this.name;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x0004FFB0 File Offset: 0x0004E1B0
		public virtual XmlSchemaValidity Validity
		{
			get
			{
				return XmlSchemaValidity.NotKnown;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x0004FFB3 File Offset: 0x0004E1B3
		public virtual bool IsDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x0004FFB6 File Offset: 0x0004E1B6
		public virtual bool IsNil
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x0004FFB9 File Offset: 0x0004E1B9
		public virtual XmlSchemaSimpleType MemberType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x0004FFBC File Offset: 0x0004E1BC
		public virtual XmlSchemaType SchemaType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x0004FFBF File Offset: 0x0004E1BF
		public virtual XmlSchemaElement SchemaElement
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x0004FFC2 File Offset: 0x0004E1C2
		public virtual XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0004FFC5 File Offset: 0x0004E1C5
		public virtual bool Equals(IXmlSchemaInfo schemaInfo)
		{
			return schemaInfo == null;
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x0004FFCC File Offset: 0x0004E1CC
		public static int GetHashCode(string name)
		{
			int num = 0;
			if (name != null)
			{
				for (int i = name.Length - 1; i >= 0; i--)
				{
					char c = name[i];
					if (c == ':')
					{
						break;
					}
					num += (num << 7) ^ (int)c;
				}
				num -= num >> 17;
				num -= num >> 11;
				num -= num >> 5;
			}
			return num;
		}

		// Token: 0x0400054E RID: 1358
		private string prefix;

		// Token: 0x0400054F RID: 1359
		private string localName;

		// Token: 0x04000550 RID: 1360
		private string ns;

		// Token: 0x04000551 RID: 1361
		private string name;

		// Token: 0x04000552 RID: 1362
		private int hashCode;

		// Token: 0x04000553 RID: 1363
		internal XmlDocument ownerDoc;

		// Token: 0x04000554 RID: 1364
		internal XmlName next;
	}
}
