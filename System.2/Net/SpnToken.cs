using System;

namespace System.Net
{
	// Token: 0x0200020D RID: 525
	internal class SpnToken
	{
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x00066DC4 File Offset: 0x00064FC4
		// (set) Token: 0x0600138C RID: 5004 RVA: 0x00066DCC File Offset: 0x00064FCC
		internal bool IsTrusted
		{
			get
			{
				return this.isTrusted;
			}
			set
			{
				this.isTrusted = false;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00066DD5 File Offset: 0x00064FD5
		internal string Spn
		{
			get
			{
				return this.spn;
			}
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x00066DDD File Offset: 0x00064FDD
		internal SpnToken(string spn)
			: this(spn, true)
		{
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x00066DE7 File Offset: 0x00064FE7
		internal SpnToken(string spn, bool trusted)
		{
			this.spn = spn;
			this.isTrusted = trusted;
		}

		// Token: 0x04001553 RID: 5459
		private readonly string spn;

		// Token: 0x04001554 RID: 5460
		private bool isTrusted;
	}
}
