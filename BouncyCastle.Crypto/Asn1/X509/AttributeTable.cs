using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200014C RID: 332
	public class AttributeTable
	{
		// Token: 0x06000811 RID: 2065 RVA: 0x00020BA4 File Offset: 0x0001FBA4
		public AttributeTable(IDictionary attrs)
		{
			this.attributes = Platform.CreateHashtable(attrs);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00020BC4 File Offset: 0x0001FBC4
		[Obsolete]
		public AttributeTable(Hashtable attrs)
		{
			this.attributes = Platform.CreateHashtable(attrs);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00020BE4 File Offset: 0x0001FBE4
		public AttributeTable(Asn1EncodableVector v)
		{
			this.attributes = Platform.CreateHashtable(v.Count);
			for (int num = 0; num != v.Count; num++)
			{
				AttributeX509 instance = AttributeX509.GetInstance(v[num]);
				this.attributes.Add(instance.AttrType, instance);
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00020C38 File Offset: 0x0001FC38
		public AttributeTable(Asn1Set s)
		{
			this.attributes = Platform.CreateHashtable(s.Count);
			for (int num = 0; num != s.Count; num++)
			{
				AttributeX509 instance = AttributeX509.GetInstance(s[num]);
				this.attributes.Add(instance.AttrType, instance);
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00020C8C File Offset: 0x0001FC8C
		public AttributeX509 Get(DerObjectIdentifier oid)
		{
			return (AttributeX509)this.attributes[oid];
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00020CAC File Offset: 0x0001FCAC
		[Obsolete("Use 'ToDictionary' instead")]
		public Hashtable ToHashtable()
		{
			return new Hashtable(this.attributes);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00020CC4 File Offset: 0x0001FCC4
		public IDictionary ToDictionary()
		{
			return Platform.CreateHashtable(this.attributes);
		}

		// Token: 0x040005A4 RID: 1444
		private readonly IDictionary attributes;
	}
}
