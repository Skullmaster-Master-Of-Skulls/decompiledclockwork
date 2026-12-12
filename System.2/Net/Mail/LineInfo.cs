using System;

namespace System.Net.Mail
{
	// Token: 0x02000287 RID: 647
	internal struct LineInfo
	{
		// Token: 0x06001818 RID: 6168 RVA: 0x0007AE31 File Offset: 0x00079031
		internal LineInfo(SmtpStatusCode statusCode, string line)
		{
			this.statusCode = statusCode;
			this.line = line;
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x0007AE41 File Offset: 0x00079041
		internal string Line
		{
			get
			{
				return this.line;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x0007AE49 File Offset: 0x00079049
		internal SmtpStatusCode StatusCode
		{
			get
			{
				return this.statusCode;
			}
		}

		// Token: 0x0400181F RID: 6175
		private string line;

		// Token: 0x04001820 RID: 6176
		private SmtpStatusCode statusCode;
	}
}
