using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000299 RID: 665
	public class RecipientInformationStore
	{
		// Token: 0x0600103D RID: 4157 RVA: 0x000416D4 File Offset: 0x000406D4
		public RecipientInformationStore(ICollection recipientInfos)
		{
			foreach (object obj in recipientInfos)
			{
				RecipientInformation recipientInformation = (RecipientInformation)obj;
				RecipientID recipientID = recipientInformation.RecipientID;
				IList list = (IList)this.table[recipientID];
				if (list == null)
				{
					list = (this.table[recipientID] = Platform.CreateArrayList(1));
				}
				list.Add(recipientInformation);
			}
			this.all = Platform.CreateArrayList(recipientInfos);
		}

		// Token: 0x17000374 RID: 884
		public RecipientInformation this[RecipientID selector]
		{
			get
			{
				return this.GetFirstRecipient(selector);
			}
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0004179C File Offset: 0x0004079C
		public RecipientInformation GetFirstRecipient(RecipientID selector)
		{
			IList list = (IList)this.table[selector];
			if (list != null)
			{
				return (RecipientInformation)list[0];
			}
			return null;
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x000417CC File Offset: 0x000407CC
		public int Count
		{
			get
			{
				return this.all.Count;
			}
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x000417E4 File Offset: 0x000407E4
		public ICollection GetRecipients()
		{
			return Platform.CreateArrayList(this.all);
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x000417FC File Offset: 0x000407FC
		public ICollection GetRecipients(RecipientID selector)
		{
			IList list = (IList)this.table[selector];
			if (list != null)
			{
				return Platform.CreateArrayList(list);
			}
			return Platform.CreateArrayList();
		}

		// Token: 0x040009F6 RID: 2550
		private readonly IList all;

		// Token: 0x040009F7 RID: 2551
		private readonly IDictionary table = Platform.CreateHashtable();
	}
}
