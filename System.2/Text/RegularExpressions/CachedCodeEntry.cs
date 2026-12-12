using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000686 RID: 1670
	internal sealed class CachedCodeEntry
	{
		// Token: 0x06003DC4 RID: 15812 RVA: 0x000FCBB0 File Offset: 0x000FADB0
		internal CachedCodeEntry(string key, Hashtable capnames, string[] capslist, RegexCode code, Hashtable caps, int capsize, ExclusiveReference runner, SharedReference repl)
		{
			this._key = key;
			this._capnames = capnames;
			this._capslist = capslist;
			this._code = code;
			this._caps = caps;
			this._capsize = capsize;
			this._runnerref = runner;
			this._replref = repl;
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x000FCC00 File Offset: 0x000FAE00
		internal void AddCompiled(RegexRunnerFactory factory)
		{
			this._factory = factory;
			this._code = null;
		}

		// Token: 0x04002CC7 RID: 11463
		internal string _key;

		// Token: 0x04002CC8 RID: 11464
		internal RegexCode _code;

		// Token: 0x04002CC9 RID: 11465
		internal Hashtable _caps;

		// Token: 0x04002CCA RID: 11466
		internal Hashtable _capnames;

		// Token: 0x04002CCB RID: 11467
		internal string[] _capslist;

		// Token: 0x04002CCC RID: 11468
		internal int _capsize;

		// Token: 0x04002CCD RID: 11469
		internal RegexRunnerFactory _factory;

		// Token: 0x04002CCE RID: 11470
		internal ExclusiveReference _runnerref;

		// Token: 0x04002CCF RID: 11471
		internal SharedReference _replref;
	}
}
