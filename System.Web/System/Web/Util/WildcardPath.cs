using System;
using System.Text.RegularExpressions;

namespace System.Web.Util
{
	// Token: 0x0200022D RID: 557
	internal abstract class WildcardPath : Wildcard
	{
		// Token: 0x06001A79 RID: 6777 RVA: 0x0005334B File Offset: 0x0005154B
		internal WildcardPath(string pattern, bool caseInsensitive)
			: base(pattern, caseInsensitive)
		{
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x00053355 File Offset: 0x00051555
		internal bool IsSuffix(string input)
		{
			this.EnsureSuffix();
			return this._suffix.IsMatch(input);
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x00053369 File Offset: 0x00051569
		protected void EnsureSuffix()
		{
			if (this._suffix != null)
			{
				return;
			}
			this._suffix = this.SuffixFromWildcard(this._pattern, this._caseInsensitive);
		}

		// Token: 0x06001A7C RID: 6780
		protected abstract Regex SuffixFromWildcard(string pattern, bool caseInsensitive);

		// Token: 0x06001A7D RID: 6781
		protected abstract Regex[][] DirsFromWildcard(string pattern);

		// Token: 0x06001A7E RID: 6782
		protected abstract string[] SplitDirs(string input);

		// Token: 0x04001840 RID: 6208
		private Regex _suffix;
	}
}
