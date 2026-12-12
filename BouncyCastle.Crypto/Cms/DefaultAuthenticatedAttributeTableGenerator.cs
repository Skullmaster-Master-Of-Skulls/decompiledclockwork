using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000283 RID: 643
	public class DefaultAuthenticatedAttributeTableGenerator : CmsAttributeTableGenerator
	{
		// Token: 0x06000FB4 RID: 4020 RVA: 0x0003F3F8 File Offset: 0x0003E3F8
		public DefaultAuthenticatedAttributeTableGenerator()
		{
			this.table = Platform.CreateHashtable();
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0003F418 File Offset: 0x0003E418
		public DefaultAuthenticatedAttributeTableGenerator(AttributeTable attributeTable)
		{
			if (attributeTable != null)
			{
				this.table = attributeTable.ToDictionary();
				return;
			}
			this.table = Platform.CreateHashtable();
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0003F448 File Offset: 0x0003E448
		protected virtual IDictionary CreateStandardAttributeTable(IDictionary parameters)
		{
			IDictionary dictionary = Platform.CreateHashtable(this.table);
			if (!dictionary.Contains(CmsAttributes.ContentType))
			{
				DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)parameters[CmsAttributeTableParameter.ContentType];
				Org.BouncyCastle.Asn1.Cms.Attribute attribute = new Org.BouncyCastle.Asn1.Cms.Attribute(CmsAttributes.ContentType, new DerSet(derObjectIdentifier));
				dictionary[attribute.AttrType] = attribute;
			}
			if (!dictionary.Contains(CmsAttributes.MessageDigest))
			{
				byte[] array = (byte[])parameters[CmsAttributeTableParameter.Digest];
				Org.BouncyCastle.Asn1.Cms.Attribute attribute2 = new Org.BouncyCastle.Asn1.Cms.Attribute(CmsAttributes.MessageDigest, new DerSet(new DerOctetString(array)));
				dictionary[attribute2.AttrType] = attribute2;
			}
			return dictionary;
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0003F4E4 File Offset: 0x0003E4E4
		public virtual AttributeTable GetAttributes(IDictionary parameters)
		{
			IDictionary dictionary = this.CreateStandardAttributeTable(parameters);
			return new AttributeTable(dictionary);
		}

		// Token: 0x040009C4 RID: 2500
		private readonly IDictionary table;
	}
}
