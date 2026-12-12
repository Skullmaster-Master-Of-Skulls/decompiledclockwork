using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000695 RID: 1685
	internal sealed class RegexPrefix
	{
		// Token: 0x06003EA8 RID: 16040 RVA: 0x00104C44 File Offset: 0x00102E44
		internal RegexPrefix(string prefix, bool ci)
		{
			this._prefix = prefix;
			this._caseInsensitive = ci;
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06003EA9 RID: 16041 RVA: 0x00104C5A File Offset: 0x00102E5A
		internal string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06003EAA RID: 16042 RVA: 0x00104C62 File Offset: 0x00102E62
		internal bool CaseInsensitive
		{
			get
			{
				return this._caseInsensitive;
			}
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06003EAB RID: 16043 RVA: 0x00104C6A File Offset: 0x00102E6A
		internal static RegexPrefix Empty
		{
			get
			{
				return RegexPrefix._empty;
			}
		}

		// Token: 0x04002DB8 RID: 11704
		internal string _prefix;

		// Token: 0x04002DB9 RID: 11705
		internal bool _caseInsensitive;

		// Token: 0x04002DBA RID: 11706
		internal static RegexPrefix _empty = new RegexPrefix(string.Empty, false);
	}
}
