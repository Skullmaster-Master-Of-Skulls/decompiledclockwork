using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200069B RID: 1691
	internal class MatchSparse : Match
	{
		// Token: 0x06003EFE RID: 16126 RVA: 0x00106D12 File Offset: 0x00104F12
		internal MatchSparse(Regex regex, Hashtable caps, int capcount, string text, int begpos, int len, int startpos)
			: base(regex, capcount, text, begpos, len, startpos)
		{
			this._caps = caps;
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06003EFF RID: 16127 RVA: 0x00106D2B File Offset: 0x00104F2B
		public override GroupCollection Groups
		{
			get
			{
				if (this._groupcoll == null)
				{
					this._groupcoll = new GroupCollection(this, this._caps);
				}
				return this._groupcoll;
			}
		}

		// Token: 0x04002DDC RID: 11740
		internal new Hashtable _caps;
	}
}
