using System;
using System.Text.RegularExpressions;

namespace System.Web.Util
{
	// Token: 0x0200022C RID: 556
	internal class Wildcard
	{
		// Token: 0x06001A74 RID: 6772 RVA: 0x000531F4 File Offset: 0x000513F4
		internal Wildcard(string pattern, bool caseInsensitive)
		{
			this._pattern = pattern;
			this._caseInsensitive = caseInsensitive;
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x0005320C File Offset: 0x0005140C
		internal bool IsMatch(string input)
		{
			this.EnsureRegex();
			return this._regex.IsMatch(input);
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x0005322D File Offset: 0x0005142D
		protected void EnsureRegex()
		{
			if (this._regex != null)
			{
				return;
			}
			this._regex = this.RegexFromWildcard(this._pattern, this._caseInsensitive);
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x00053250 File Offset: 0x00051450
		protected virtual Regex RegexFromWildcard(string pattern, bool caseInsensitive)
		{
			RegexOptions regexOptions;
			if (pattern.Length > 0 && pattern[0] == '*')
			{
				regexOptions = RegexOptions.Singleline | RegexOptions.RightToLeft;
			}
			else
			{
				regexOptions = RegexOptions.Singleline;
			}
			if (caseInsensitive)
			{
				regexOptions |= RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
			}
			pattern = Wildcard.metaRegex.Replace(pattern, "\\$0");
			pattern = Wildcard.questRegex.Replace(pattern, ".");
			pattern = Wildcard.starRegex.Replace(pattern, ".*");
			pattern = Wildcard.commaRegex.Replace(pattern, "\\z|\\A");
			return new Regex("\\A" + pattern + "\\z", regexOptions);
		}

		// Token: 0x04001837 RID: 6199
		internal string _pattern;

		// Token: 0x04001838 RID: 6200
		internal bool _caseInsensitive;

		// Token: 0x04001839 RID: 6201
		internal Regex _regex;

		// Token: 0x0400183A RID: 6202
		protected static Regex metaRegex = new Regex("[\\+\\{\\\\\\[\\|\\(\\)\\.\\^\\$]");

		// Token: 0x0400183B RID: 6203
		protected static Regex questRegex = new Regex("\\?");

		// Token: 0x0400183C RID: 6204
		protected static Regex starRegex = new Regex("\\*");

		// Token: 0x0400183D RID: 6205
		protected static Regex commaRegex = new Regex(",");

		// Token: 0x0400183E RID: 6206
		protected static Regex slashRegex = new Regex("(?=/)");

		// Token: 0x0400183F RID: 6207
		protected static Regex backslashRegex = new Regex("(?=[\\\\:])");
	}
}
