using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x0200021F RID: 543
	internal class SimpleRecyclingCache
	{
		// Token: 0x06001A15 RID: 6677 RVA: 0x00051A17 File Offset: 0x0004FC17
		internal SimpleRecyclingCache()
		{
			this.CreateHashtable();
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x00051A25 File Offset: 0x0004FC25
		private void CreateHashtable()
		{
			SimpleRecyclingCache._hashtable = new Hashtable(100, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000770 RID: 1904
		internal object this[object key]
		{
			get
			{
				return SimpleRecyclingCache._hashtable[key];
			}
			set
			{
				lock (this)
				{
					if (SimpleRecyclingCache._hashtable.Count >= 100)
					{
						SimpleRecyclingCache._hashtable.Clear();
					}
					SimpleRecyclingCache._hashtable[key] = value;
				}
			}
		}

		// Token: 0x04001811 RID: 6161
		private const int MAX_SIZE = 100;

		// Token: 0x04001812 RID: 6162
		private static Hashtable _hashtable;
	}
}
