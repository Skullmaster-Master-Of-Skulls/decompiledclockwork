using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x020006A5 RID: 1701
	internal sealed class RegexTree
	{
		// Token: 0x06003FA2 RID: 16290 RVA: 0x0010B392 File Offset: 0x00109592
		internal RegexTree(RegexNode root, Hashtable caps, int[] capnumlist, int captop, Hashtable capnames, string[] capslist, RegexOptions opts)
		{
			this._root = root;
			this._caps = caps;
			this._capnumlist = capnumlist;
			this._capnames = capnames;
			this._capslist = capslist;
			this._captop = captop;
			this._options = opts;
		}

		// Token: 0x04002E58 RID: 11864
		internal RegexNode _root;

		// Token: 0x04002E59 RID: 11865
		internal Hashtable _caps;

		// Token: 0x04002E5A RID: 11866
		internal int[] _capnumlist;

		// Token: 0x04002E5B RID: 11867
		internal Hashtable _capnames;

		// Token: 0x04002E5C RID: 11868
		internal string[] _capslist;

		// Token: 0x04002E5D RID: 11869
		internal RegexOptions _options;

		// Token: 0x04002E5E RID: 11870
		internal int _captop;
	}
}
