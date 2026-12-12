using System;
using System.Text.RegularExpressions;

namespace System.Web.Util
{
	// Token: 0x0200079C RID: 1948
	internal abstract class WildcardPath : Wildcard
	{
		// Token: 0x06005D69 RID: 23913 RVA: 0x0017634B File Offset: 0x0017534B
		internal WildcardPath(string pattern, bool caseInsensitive)
			: base(pattern, caseInsensitive)
		{
		}

		// Token: 0x06005D6A RID: 23914 RVA: 0x00176355 File Offset: 0x00175355
		internal bool IsSuffix(string input)
		{
			this.EnsureSuffix();
			return this._suffix.IsMatch(input);
		}

		// Token: 0x06005D6B RID: 23915 RVA: 0x00176369 File Offset: 0x00175369
		protected void EnsureSuffix()
		{
			if (this._suffix != null)
			{
				return;
			}
			this._suffix = this.SuffixFromWildcard(this._pattern, this._caseInsensitive);
		}

		// Token: 0x06005D6C RID: 23916
		protected abstract Regex SuffixFromWildcard(string pattern, bool caseInsensitive);

		// Token: 0x06005D6D RID: 23917
		protected abstract Regex[][] DirsFromWildcard(string pattern);

		// Token: 0x06005D6E RID: 23918
		protected abstract string[] SplitDirs(string input);

		// Token: 0x040031DA RID: 12762
		private Regex _suffix;
	}
}
