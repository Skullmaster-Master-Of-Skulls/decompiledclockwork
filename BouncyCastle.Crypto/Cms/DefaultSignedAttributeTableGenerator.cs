using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000284 RID: 644
	public class DefaultSignedAttributeTableGenerator : CmsAttributeTableGenerator
	{
		// Token: 0x06000FB8 RID: 4024 RVA: 0x0003F500 File Offset: 0x0003E500
		public DefaultSignedAttributeTableGenerator()
		{
			this.table = Platform.CreateHashtable();
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0003F520 File Offset: 0x0003E520
		public DefaultSignedAttributeTableGenerator(AttributeTable attributeTable)
		{
			if (attributeTable != null)
			{
				this.table = attributeTable.ToDictionary();
				return;
			}
			this.table = Platform.CreateHashtable();
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0003F550 File Offset: 0x0003E550
		protected virtual Hashtable createStandardAttributeTable(IDictionary parameters)
		{
			Hashtable hashtable = new Hashtable(this.table);
			this.DoCreateStandardAttributeTable(parameters, hashtable);
			return hashtable;
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0003F574 File Offset: 0x0003E574
		private void DoCreateStandardAttributeTable(IDictionary parameters, IDictionary std)
		{
			if (parameters.Contains(CmsAttributeTableParameter.ContentType) && !std.Contains(CmsAttributes.ContentType))
			{
				DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)parameters[CmsAttributeTableParameter.ContentType];
				Org.BouncyCastle.Asn1.Cms.Attribute attribute = new Org.BouncyCastle.Asn1.Cms.Attribute(CmsAttributes.ContentType, new DerSet(derObjectIdentifier));
				std[attribute.AttrType] = attribute;
			}
			if (!std.Contains(CmsAttributes.SigningTime))
			{
				Org.BouncyCastle.Asn1.Cms.Attribute attribute2 = new Org.BouncyCastle.Asn1.Cms.Attribute(CmsAttributes.SigningTime, new DerSet(new Time(DateTime.UtcNow)));
				std[attribute2.AttrType] = attribute2;
			}
			if (!std.Contains(CmsAttributes.MessageDigest))
			{
				byte[] array = (byte[])parameters[CmsAttributeTableParameter.Digest];
				Org.BouncyCastle.Asn1.Cms.Attribute attribute3 = new Org.BouncyCastle.Asn1.Cms.Attribute(CmsAttributes.MessageDigest, new DerSet(new DerOctetString(array)));
				std[attribute3.AttrType] = attribute3;
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0003F648 File Offset: 0x0003E648
		public virtual AttributeTable GetAttributes(IDictionary parameters)
		{
			IDictionary dictionary = this.createStandardAttributeTable(parameters);
			return new AttributeTable(dictionary);
		}

		// Token: 0x040009C5 RID: 2501
		private readonly IDictionary table;
	}
}
