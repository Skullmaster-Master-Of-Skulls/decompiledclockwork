using System;
using System.Text.RegularExpressions;

namespace System.Web.Configuration
{
	// Token: 0x020006B6 RID: 1718
	internal class CheckPair
	{
		// Token: 0x06005320 RID: 21280 RVA: 0x00124548 File Offset: 0x00122748
		internal CheckPair(string header, string match, bool nonMatch)
		{
			this._header = header;
			this._match = match;
			this._nonMatch = nonMatch;
			Regex regex = new Regex(match);
		}

		// Token: 0x06005321 RID: 21281 RVA: 0x00124578 File Offset: 0x00122778
		internal CheckPair(string header, string match)
		{
			this._header = header;
			this._match = match;
			this._nonMatch = false;
			Regex regex = new Regex(match);
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x06005322 RID: 21282 RVA: 0x001245A7 File Offset: 0x001227A7
		public string Header
		{
			get
			{
				return this._header;
			}
		}

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x06005323 RID: 21283 RVA: 0x001245AF File Offset: 0x001227AF
		public string MatchString
		{
			get
			{
				return this._match;
			}
		}

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x06005324 RID: 21284 RVA: 0x001245B7 File Offset: 0x001227B7
		public bool NonMatch
		{
			get
			{
				return this._nonMatch;
			}
		}

		// Token: 0x04002B9F RID: 11167
		private string _header;

		// Token: 0x04002BA0 RID: 11168
		private string _match;

		// Token: 0x04002BA1 RID: 11169
		private bool _nonMatch;
	}
}
