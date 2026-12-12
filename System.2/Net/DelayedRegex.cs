using System;
using System.Text.RegularExpressions;

namespace System.Net
{
	// Token: 0x02000186 RID: 390
	[Serializable]
	internal class DelayedRegex
	{
		// Token: 0x06000E73 RID: 3699 RVA: 0x0004B9AC File Offset: 0x00049BAC
		internal DelayedRegex(string regexString)
		{
			if (regexString == null)
			{
				throw new ArgumentNullException("regexString");
			}
			this._AsString = regexString;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0004B9C9 File Offset: 0x00049BC9
		internal DelayedRegex(Regex regex)
		{
			if (regex == null)
			{
				throw new ArgumentNullException("regex");
			}
			this._AsRegex = regex;
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x0004B9E6 File Offset: 0x00049BE6
		internal Regex AsRegex
		{
			get
			{
				if (this._AsRegex == null)
				{
					this._AsRegex = new Regex(this._AsString + "[/]?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);
				}
				return this._AsRegex;
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0004BA18 File Offset: 0x00049C18
		public override string ToString()
		{
			if (this._AsString == null)
			{
				return this._AsString = this._AsRegex.ToString();
			}
			return this._AsString;
		}

		// Token: 0x04001260 RID: 4704
		private Regex _AsRegex;

		// Token: 0x04001261 RID: 4705
		private string _AsString;
	}
}
