using System;
using System.Text.RegularExpressions;

namespace System.Web.Configuration
{
	// Token: 0x020006D1 RID: 1745
	internal class DelayedRegex
	{
		// Token: 0x06005403 RID: 21507 RVA: 0x00126B62 File Offset: 0x00124D62
		internal DelayedRegex(string s)
		{
			this._regex = null;
			this._regstring = s;
		}

		// Token: 0x06005404 RID: 21508 RVA: 0x00126B78 File Offset: 0x00124D78
		internal Match Match(string s)
		{
			this.EnsureRegex();
			return this._regex.Match(s);
		}

		// Token: 0x06005405 RID: 21509 RVA: 0x00126B8C File Offset: 0x00124D8C
		internal int GroupNumberFromName(string name)
		{
			this.EnsureRegex();
			return this._regex.GroupNumberFromName(name);
		}

		// Token: 0x06005406 RID: 21510 RVA: 0x00126BA0 File Offset: 0x00124DA0
		internal void EnsureRegex()
		{
			string regstring = this._regstring;
			if (this._regex == null)
			{
				this._regex = new Regex(regstring);
				this._regstring = null;
			}
		}

		// Token: 0x04002C33 RID: 11315
		private string _regstring;

		// Token: 0x04002C34 RID: 11316
		private Regex _regex;
	}
}
