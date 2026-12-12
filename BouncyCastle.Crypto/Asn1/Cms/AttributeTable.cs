using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000038 RID: 56
	public class AttributeTable
	{
		// Token: 0x06000155 RID: 341 RVA: 0x000065B8 File Offset: 0x000055B8
		[Obsolete]
		public AttributeTable(Hashtable attrs)
		{
			this.attributes = Platform.CreateHashtable(attrs);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000065D8 File Offset: 0x000055D8
		public AttributeTable(IDictionary attrs)
		{
			this.attributes = Platform.CreateHashtable(attrs);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000065F8 File Offset: 0x000055F8
		public AttributeTable(Asn1EncodableVector v)
		{
			this.attributes = Platform.CreateHashtable(v.Count);
			foreach (object obj in v)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				Attribute instance = Attribute.GetInstance(asn1Encodable);
				this.AddAttribute(instance);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00006678 File Offset: 0x00005678
		public AttributeTable(Asn1Set s)
		{
			this.attributes = Platform.CreateHashtable(s.Count);
			for (int num = 0; num != s.Count; num++)
			{
				Attribute instance = Attribute.GetInstance(s[num]);
				this.AddAttribute(instance);
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000066C4 File Offset: 0x000056C4
		public AttributeTable(Attributes attrs)
			: this(Asn1Set.GetInstance(attrs.ToAsn1Object()))
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000066E4 File Offset: 0x000056E4
		private void AddAttribute(Attribute a)
		{
			DerObjectIdentifier attrType = a.AttrType;
			object obj = this.attributes[attrType];
			if (obj == null)
			{
				this.attributes[attrType] = a;
				return;
			}
			IList list;
			if (obj is Attribute)
			{
				list = Platform.CreateArrayList();
				list.Add(obj);
				list.Add(a);
			}
			else
			{
				list = (IList)obj;
				list.Add(a);
			}
			this.attributes[attrType] = list;
		}

		// Token: 0x1700004B RID: 75
		public Attribute this[DerObjectIdentifier oid]
		{
			get
			{
				object obj = this.attributes[oid];
				if (obj is IList)
				{
					return (Attribute)((IList)obj)[0];
				}
				return (Attribute)obj;
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006790 File Offset: 0x00005790
		[Obsolete("Use 'object[oid]' syntax instead")]
		public Attribute Get(DerObjectIdentifier oid)
		{
			return this[oid];
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000067A4 File Offset: 0x000057A4
		public Asn1EncodableVector GetAll(DerObjectIdentifier oid)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			object obj = this.attributes[oid];
			if (obj is IList)
			{
				using (IEnumerator enumerator = ((IList)obj).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj2 = enumerator.Current;
						Attribute attribute = (Attribute)obj2;
						asn1EncodableVector.Add(new Asn1Encodable[] { attribute });
					}
					return asn1EncodableVector;
				}
			}
			if (obj != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { (Attribute)obj });
			}
			return asn1EncodableVector;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000685C File Offset: 0x0000585C
		public int Count
		{
			get
			{
				int num = 0;
				foreach (object obj in this.attributes.Values)
				{
					if (obj is IList)
					{
						num += ((IList)obj).Count;
					}
					else
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000068DC File Offset: 0x000058DC
		public IDictionary ToDictionary()
		{
			return Platform.CreateHashtable(this.attributes);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000068F4 File Offset: 0x000058F4
		[Obsolete("Use 'ToDictionary' instead")]
		public Hashtable ToHashtable()
		{
			return new Hashtable(this.attributes);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000690C File Offset: 0x0000590C
		public Asn1EncodableVector ToAsn1EncodableVector()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in this.attributes.Values)
			{
				if (obj is IList)
				{
					using (IEnumerator enumerator2 = ((IList)obj).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							asn1EncodableVector.Add(new Asn1Encodable[] { Attribute.GetInstance(obj2) });
						}
						continue;
					}
				}
				asn1EncodableVector.Add(new Asn1Encodable[] { Attribute.GetInstance(obj) });
			}
			return asn1EncodableVector;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00006A08 File Offset: 0x00005A08
		public Attributes ToAttributes()
		{
			return new Attributes(this.ToAsn1EncodableVector());
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00006A20 File Offset: 0x00005A20
		public AttributeTable Add(DerObjectIdentifier attrType, Asn1Encodable attrValue)
		{
			AttributeTable attributeTable = new AttributeTable(this.attributes);
			attributeTable.AddAttribute(new Attribute(attrType, new DerSet(attrValue)));
			return attributeTable;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006A4C File Offset: 0x00005A4C
		public AttributeTable Remove(DerObjectIdentifier attrType)
		{
			AttributeTable attributeTable = new AttributeTable(this.attributes);
			attributeTable.attributes.Remove(attrType);
			return attributeTable;
		}

		// Token: 0x040000E8 RID: 232
		private readonly IDictionary attributes;
	}
}
