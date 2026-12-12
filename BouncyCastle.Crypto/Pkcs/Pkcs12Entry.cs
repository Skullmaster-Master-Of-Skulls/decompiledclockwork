using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005C6 RID: 1478
	public abstract class Pkcs12Entry
	{
		// Token: 0x06002E66 RID: 11878 RVA: 0x000F4BC0 File Offset: 0x000F3BC0
		protected internal Pkcs12Entry(IDictionary attributes)
		{
			this.attributes = attributes;
			foreach (object obj in attributes)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (!(dictionaryEntry.Key is string))
				{
					throw new ArgumentException("Attribute keys must be of type: " + typeof(string).FullName, "attributes");
				}
				if (!(dictionaryEntry.Value is Asn1Encodable))
				{
					throw new ArgumentException("Attribute values must be of type: " + typeof(Asn1Encodable).FullName, "attributes");
				}
			}
		}

		// Token: 0x06002E67 RID: 11879 RVA: 0x000F4C90 File Offset: 0x000F3C90
		[Obsolete("Use 'object[index]' syntax instead")]
		public Asn1Encodable GetBagAttribute(DerObjectIdentifier oid)
		{
			return (Asn1Encodable)this.attributes[oid.Id];
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x000F4CB4 File Offset: 0x000F3CB4
		[Obsolete("Use 'object[index]' syntax instead")]
		public Asn1Encodable GetBagAttribute(string oid)
		{
			return (Asn1Encodable)this.attributes[oid];
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x000F4CD4 File Offset: 0x000F3CD4
		[Obsolete("Use 'BagAttributeKeys' property")]
		public IEnumerator GetBagAttributeKeys()
		{
			return this.attributes.Keys.GetEnumerator();
		}

		// Token: 0x170007B5 RID: 1973
		public Asn1Encodable this[DerObjectIdentifier oid]
		{
			get
			{
				return (Asn1Encodable)this.attributes[oid.Id];
			}
		}

		// Token: 0x170007B6 RID: 1974
		public Asn1Encodable this[string oid]
		{
			get
			{
				return (Asn1Encodable)this.attributes[oid];
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002E6C RID: 11884 RVA: 0x000F4D38 File Offset: 0x000F3D38
		public IEnumerable BagAttributeKeys
		{
			get
			{
				return new EnumerableProxy(this.attributes.Keys);
			}
		}

		// Token: 0x04001702 RID: 5890
		private readonly IDictionary attributes;
	}
}
