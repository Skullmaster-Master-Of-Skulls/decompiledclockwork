using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A0 RID: 1440
	public class PgpOnePassSignatureList : PgpObject
	{
		// Token: 0x06002CCF RID: 11471 RVA: 0x000EC36C File Offset: 0x000EB36C
		public PgpOnePassSignatureList(PgpOnePassSignature[] sigs)
		{
			this.sigs = (PgpOnePassSignature[])sigs.Clone();
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000EC390 File Offset: 0x000EB390
		public PgpOnePassSignatureList(PgpOnePassSignature sig)
		{
			this.sigs = new PgpOnePassSignature[] { sig };
		}

		// Token: 0x17000783 RID: 1923
		public PgpOnePassSignature this[int index]
		{
			get
			{
				return this.sigs[index];
			}
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000EC3D0 File Offset: 0x000EB3D0
		[Obsolete("Use 'object[index]' syntax instead")]
		public PgpOnePassSignature Get(int index)
		{
			return this[index];
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002CD3 RID: 11475 RVA: 0x000EC3E4 File Offset: 0x000EB3E4
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.sigs.Length;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002CD4 RID: 11476 RVA: 0x000EC3FC File Offset: 0x000EB3FC
		public int Count
		{
			get
			{
				return this.sigs.Length;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06002CD5 RID: 11477 RVA: 0x000EC414 File Offset: 0x000EB414
		public bool IsEmpty
		{
			get
			{
				return this.sigs.Length == 0;
			}
		}

		// Token: 0x04001694 RID: 5780
		private readonly PgpOnePassSignature[] sigs;
	}
}
