using System;
using System.Collections;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x0200026B RID: 619
	internal sealed class CanonicalAttributeManager
	{
		// Token: 0x060011DF RID: 4575 RVA: 0x0004F0CB File Offset: 0x0004E0CB
		public CanonicalAttributeManager()
		{
			this.Clear();
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x0004F0F2 File Offset: 0x0004E0F2
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x0004F0FA File Offset: 0x0004E0FA
		public void Add(XmlAttribute a)
		{
			this.Add(a.Prefix, a.LocalName, a.NamespaceURI, a.Value);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x0004F11C File Offset: 0x0004E11C
		public void Add(string prefix, string localName, string namespaceUri, string value)
		{
			CanonicalAttributeManager.AttributeEntry attributeEntry = this.pool.Take();
			if (attributeEntry == null)
			{
				attributeEntry = new CanonicalAttributeManager.AttributeEntry();
			}
			attributeEntry.Init(prefix, localName, namespaceUri, value);
			if (this.count == this.list.Length)
			{
				CanonicalAttributeManager.AttributeEntry[] array = new CanonicalAttributeManager.AttributeEntry[this.list.Length * 2];
				Array.Copy(this.list, 0, array, 0, this.count);
				this.list = array;
			}
			this.list[this.count++] = attributeEntry;
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x0004F1A0 File Offset: 0x0004E1A0
		public void Clear()
		{
			for (int i = 0; i < this.count; i++)
			{
				CanonicalAttributeManager.AttributeEntry attributeEntry = this.list[i];
				this.list[i] = null;
				attributeEntry.Clear();
				this.pool.Return(attributeEntry);
			}
			this.count = 0;
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x0004F1EC File Offset: 0x0004E1EC
		public void Encode(CanonicalEncoder encoder)
		{
			for (int i = 0; i < this.count; i++)
			{
				this.list[i].Encode(encoder);
			}
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0004F218 File Offset: 0x0004E218
		public string FindAttributeValue(string name, string namespaceUri)
		{
			for (int i = 0; i < this.count; i++)
			{
				CanonicalAttributeManager.AttributeEntry attributeEntry = this.list[i];
				if (attributeEntry._localName == name && attributeEntry._namespaceUri == namespaceUri)
				{
					return attributeEntry._value;
				}
			}
			return null;
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x0004F263 File Offset: 0x0004E263
		public string GetPrefix(int index)
		{
			if (index < 0 || index >= this.count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.list[index]._prefix;
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x0004F28A File Offset: 0x0004E28A
		public void Sort()
		{
			Array.Sort(this.list, 0, this.count, CanonicalAttributeManager.AttributeEntrySortOrder.Instance);
		}

		// Token: 0x04000AC4 RID: 2756
		private const int InitialListSize = 8;

		// Token: 0x04000AC5 RID: 2757
		private const int MaxPoolSize = 16;

		// Token: 0x04000AC6 RID: 2758
		private CanonicalAttributeManager.AttributeEntry[] list = new CanonicalAttributeManager.AttributeEntry[8];

		// Token: 0x04000AC7 RID: 2759
		private int count;

		// Token: 0x04000AC8 RID: 2760
		private readonly Pool<CanonicalAttributeManager.AttributeEntry> pool = new Pool<CanonicalAttributeManager.AttributeEntry>(16);

		// Token: 0x0200026C RID: 620
		private sealed class AttributeEntry
		{
			// Token: 0x060011E8 RID: 4584 RVA: 0x0004F2A3 File Offset: 0x0004E2A3
			public void Init(string prefix, string localName, string namespaceUri, string value)
			{
				this._prefix = prefix;
				this._localName = localName;
				this._namespaceUri = namespaceUri;
				this._value = value;
			}

			// Token: 0x060011E9 RID: 4585 RVA: 0x0004F2C2 File Offset: 0x0004E2C2
			public void Clear()
			{
				this._prefix = null;
				this._localName = null;
				this._namespaceUri = null;
				this._value = null;
			}

			// Token: 0x060011EA RID: 4586 RVA: 0x0004F2E0 File Offset: 0x0004E2E0
			public void Encode(CanonicalEncoder encoder)
			{
				encoder.Encode(' ');
				if (this._prefix == null || this._prefix.Length == 0)
				{
					encoder.Encode(this._localName);
				}
				else
				{
					encoder.Encode(this._prefix);
					encoder.Encode(':');
					encoder.Encode(this._localName);
				}
				encoder.Encode("=\"");
				encoder.EncodeWithTranslation(this._value, CanonicalEncoder.XmlStringType.AttributeValue);
				encoder.Encode('"');
			}

			// Token: 0x04000AC9 RID: 2761
			internal string _prefix;

			// Token: 0x04000ACA RID: 2762
			internal string _localName;

			// Token: 0x04000ACB RID: 2763
			internal string _namespaceUri;

			// Token: 0x04000ACC RID: 2764
			internal string _value;
		}

		// Token: 0x0200026D RID: 621
		private sealed class AttributeEntrySortOrder : IComparer
		{
			// Token: 0x060011EC RID: 4588 RVA: 0x0004F360 File Offset: 0x0004E360
			private AttributeEntrySortOrder()
			{
			}

			// Token: 0x1700048D RID: 1165
			// (get) Token: 0x060011ED RID: 4589 RVA: 0x0004F368 File Offset: 0x0004E368
			public static CanonicalAttributeManager.AttributeEntrySortOrder Instance
			{
				get
				{
					return CanonicalAttributeManager.AttributeEntrySortOrder.instance;
				}
			}

			// Token: 0x060011EE RID: 4590 RVA: 0x0004F370 File Offset: 0x0004E370
			public int Compare(object x, object y)
			{
				if (!(x is CanonicalAttributeManager.AttributeEntry))
				{
					throw new ArgumentException(SR.GetString("WSE2454"), "x");
				}
				if (!(y is CanonicalAttributeManager.AttributeEntry))
				{
					throw new ArgumentException(SR.GetString("WSE2455"), "y");
				}
				CanonicalAttributeManager.AttributeEntry attributeEntry = x as CanonicalAttributeManager.AttributeEntry;
				CanonicalAttributeManager.AttributeEntry attributeEntry2 = y as CanonicalAttributeManager.AttributeEntry;
				int num = string.CompareOrdinal(attributeEntry._namespaceUri, attributeEntry2._namespaceUri);
				if (num != 0)
				{
					return num;
				}
				return string.CompareOrdinal(attributeEntry._localName, attributeEntry2._localName);
			}

			// Token: 0x04000ACD RID: 2765
			private static CanonicalAttributeManager.AttributeEntrySortOrder instance = new CanonicalAttributeManager.AttributeEntrySortOrder();
		}
	}
}
