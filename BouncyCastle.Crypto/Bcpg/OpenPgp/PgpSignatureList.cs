using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005AD RID: 1453
	public class PgpSignatureList : PgpObject
	{
		// Token: 0x06002DC3 RID: 11715 RVA: 0x000F1AFC File Offset: 0x000F0AFC
		public PgpSignatureList(PgpSignature[] sigs)
		{
			this.sigs = (PgpSignature[])sigs.Clone();
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000F1B20 File Offset: 0x000F0B20
		public PgpSignatureList(PgpSignature sig)
		{
			this.sigs = new PgpSignature[] { sig };
		}

		// Token: 0x170007A9 RID: 1961
		public PgpSignature this[int index]
		{
			get
			{
				return this.sigs[index];
			}
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x000F1B60 File Offset: 0x000F0B60
		[Obsolete("Use 'object[index]' syntax instead")]
		public PgpSignature Get(int index)
		{
			return this[index];
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x000F1B74 File Offset: 0x000F0B74
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.sigs.Length;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x000F1B8C File Offset: 0x000F0B8C
		public int Count
		{
			get
			{
				return this.sigs.Length;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x000F1BA4 File Offset: 0x000F0BA4
		public bool IsEmpty
		{
			get
			{
				return this.sigs.Length == 0;
			}
		}

		// Token: 0x040016CB RID: 5835
		private PgpSignature[] sigs;
	}
}
