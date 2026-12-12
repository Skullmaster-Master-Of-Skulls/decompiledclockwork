using System;
using System.Collections;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000186 RID: 390
	internal class NonceTable
	{
		// Token: 0x06000C56 RID: 3158 RVA: 0x000368C3 File Offset: 0x000358C3
		public NonceTable(TimeSpan replayWindow)
		{
			this._replayWindow = replayWindow;
			this._table = new Hashtable();
			this._orderedList = new ArrayList();
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x000368E8 File Offset: 0x000358E8
		public void Process(string nonceString)
		{
			lock (this._table)
			{
				this.Purge();
				if (this._table.Contains(nonceString))
				{
					throw new InvalidOperationException(SR.GetString("WSE559", new object[] { nonceString }));
				}
				DateTime dateTime = DateTime.UtcNow + this._replayWindow + WebServicesConfiguration.SecurityConfiguration.TimeToleranceInSeconds;
				this._table.Add(nonceString, null);
				this._orderedList.Add(new NonceTable.NonceTableEntry(nonceString, dateTime));
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0003698C File Offset: 0x0003598C
		private void Purge()
		{
			int num = this._orderedList.Count;
			for (int i = 0; i < this._orderedList.Count; i++)
			{
				NonceTable.NonceTableEntry nonceTableEntry = (NonceTable.NonceTableEntry)this._orderedList[i];
				if (!nonceTableEntry.IsExpired)
				{
					num = i;
					break;
				}
				this._table.Remove(nonceTableEntry.Nonce);
			}
			if (num > 0)
			{
				this._orderedList.RemoveRange(0, num);
			}
		}

		// Token: 0x0400078B RID: 1931
		private TimeSpan _replayWindow;

		// Token: 0x0400078C RID: 1932
		private Hashtable _table;

		// Token: 0x0400078D RID: 1933
		private ArrayList _orderedList;

		// Token: 0x02000187 RID: 391
		private class NonceTableEntry
		{
			// Token: 0x06000C59 RID: 3161 RVA: 0x000369FD File Offset: 0x000359FD
			public NonceTableEntry(string nonce, DateTime expirationTime)
			{
				this._nonce = nonce;
				this._expirationTime = expirationTime;
			}

			// Token: 0x170002B4 RID: 692
			// (get) Token: 0x06000C5A RID: 3162 RVA: 0x00036A1E File Offset: 0x00035A1E
			public string Nonce
			{
				get
				{
					return this._nonce;
				}
			}

			// Token: 0x170002B5 RID: 693
			// (get) Token: 0x06000C5B RID: 3163 RVA: 0x00036A26 File Offset: 0x00035A26
			public bool IsExpired
			{
				get
				{
					return DateTime.UtcNow > this._expirationTime;
				}
			}

			// Token: 0x0400078E RID: 1934
			private string _nonce;

			// Token: 0x0400078F RID: 1935
			private DateTime _expirationTime = DateTime.MaxValue;
		}
	}
}
