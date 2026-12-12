using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x02000782 RID: 1922
	internal class SimpleRecyclingCache
	{
		// Token: 0x06005CC1 RID: 23745 RVA: 0x00173E2C File Offset: 0x00172E2C
		internal SimpleRecyclingCache()
		{
			this.CreateHashtable();
		}

		// Token: 0x06005CC2 RID: 23746 RVA: 0x00173E3A File Offset: 0x00172E3A
		private void CreateHashtable()
		{
			SimpleRecyclingCache._hashtable = new Hashtable(100, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x170017CD RID: 6093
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

		// Token: 0x0400318F RID: 12687
		private const int MAX_SIZE = 100;

		// Token: 0x04003190 RID: 12688
		private static Hashtable _hashtable;
	}
}
