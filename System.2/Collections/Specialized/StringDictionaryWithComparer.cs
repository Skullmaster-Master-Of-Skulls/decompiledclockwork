using System;

namespace System.Collections.Specialized
{
	// Token: 0x020003B7 RID: 951
	[Serializable]
	internal class StringDictionaryWithComparer : StringDictionary
	{
		// Token: 0x060023CD RID: 9165 RVA: 0x000A8805 File Offset: 0x000A6A05
		public StringDictionaryWithComparer()
			: this(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000A8812 File Offset: 0x000A6A12
		public StringDictionaryWithComparer(IEqualityComparer comparer)
		{
			base.ReplaceHashtable(new Hashtable(comparer));
		}

		// Token: 0x17000912 RID: 2322
		public override string this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return (string)this.contents[key];
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this.contents[key] = value;
			}
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000A8864 File Offset: 0x000A6A64
		public override void Add(string key, string value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Add(key, value);
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000A8881 File Offset: 0x000A6A81
		public override bool ContainsKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this.contents.ContainsKey(key);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000A889D File Offset: 0x000A6A9D
		public override void Remove(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Remove(key);
		}
	}
}
