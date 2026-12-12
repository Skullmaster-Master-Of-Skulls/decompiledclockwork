using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200069D RID: 1693
	[Serializable]
	internal class MatchEnumerator : IEnumerator
	{
		// Token: 0x06003F0A RID: 16138 RVA: 0x00106F48 File Offset: 0x00105148
		internal MatchEnumerator(MatchCollection matchcoll)
		{
			this._matchcoll = matchcoll;
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x00106F58 File Offset: 0x00105158
		public bool MoveNext()
		{
			if (this._done)
			{
				return false;
			}
			this._match = this._matchcoll.GetMatch(this._curindex);
			this._curindex++;
			if (this._match == null)
			{
				this._done = true;
				return false;
			}
			return true;
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x00106FA6 File Offset: 0x001051A6
		public object Current
		{
			get
			{
				if (this._match == null)
				{
					throw new InvalidOperationException(SR.GetString("EnumNotStarted"));
				}
				return this._match;
			}
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x00106FC6 File Offset: 0x001051C6
		public void Reset()
		{
			this._curindex = 0;
			this._done = false;
			this._match = null;
		}

		// Token: 0x04002DE6 RID: 11750
		internal MatchCollection _matchcoll;

		// Token: 0x04002DE7 RID: 11751
		internal Match _match;

		// Token: 0x04002DE8 RID: 11752
		internal int _curindex;

		// Token: 0x04002DE9 RID: 11753
		internal bool _done;
	}
}
