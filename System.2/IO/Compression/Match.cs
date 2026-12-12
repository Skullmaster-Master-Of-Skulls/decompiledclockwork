using System;

namespace System.IO.Compression
{
	// Token: 0x02000434 RID: 1076
	internal class Match
	{
		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x000B9656 File Offset: 0x000B7856
		// (set) Token: 0x06002847 RID: 10311 RVA: 0x000B965E File Offset: 0x000B785E
		internal MatchState State
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = value;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x000B9667 File Offset: 0x000B7867
		// (set) Token: 0x06002849 RID: 10313 RVA: 0x000B966F File Offset: 0x000B786F
		internal int Position
		{
			get
			{
				return this.pos;
			}
			set
			{
				this.pos = value;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x000B9678 File Offset: 0x000B7878
		// (set) Token: 0x0600284B RID: 10315 RVA: 0x000B9680 File Offset: 0x000B7880
		internal int Length
		{
			get
			{
				return this.len;
			}
			set
			{
				this.len = value;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x000B9689 File Offset: 0x000B7889
		// (set) Token: 0x0600284D RID: 10317 RVA: 0x000B9691 File Offset: 0x000B7891
		internal byte Symbol
		{
			get
			{
				return this.symbol;
			}
			set
			{
				this.symbol = value;
			}
		}

		// Token: 0x04002214 RID: 8724
		private MatchState state;

		// Token: 0x04002215 RID: 8725
		private int pos;

		// Token: 0x04002216 RID: 8726
		private int len;

		// Token: 0x04002217 RID: 8727
		private byte symbol;
	}
}
