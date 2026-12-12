using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI
{
	// Token: 0x020002CE RID: 718
	internal static class OrderedDictionaryStateHelper
	{
		// Token: 0x06002056 RID: 8278 RVA: 0x00067CB4 File Offset: 0x00065EB4
		public static void LoadViewState(IOrderedDictionary dictionary, ArrayList state)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			if (state != null)
			{
				for (int i = 0; i < state.Count; i++)
				{
					Pair pair = (Pair)state[i];
					dictionary.Add(pair.First, pair.Second);
				}
			}
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x00067D10 File Offset: 0x00065F10
		public static ArrayList SaveViewState(IOrderedDictionary dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			ArrayList arrayList = new ArrayList(dictionary.Count);
			foreach (object obj in dictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				arrayList.Add(new Pair(dictionaryEntry.Key, dictionaryEntry.Value));
			}
			return arrayList;
		}
	}
}
