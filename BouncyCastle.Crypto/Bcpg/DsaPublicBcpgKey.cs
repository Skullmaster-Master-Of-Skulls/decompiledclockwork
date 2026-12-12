using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000226 RID: 550
	public class DsaPublicBcpgKey : BcpgObject, IBcpgKey
	{
		// Token: 0x06000D98 RID: 3480 RVA: 0x00035A40 File Offset: 0x00034A40
		public DsaPublicBcpgKey(BcpgInputStream bcpgIn)
		{
			this.p = new MPInteger(bcpgIn);
			this.q = new MPInteger(bcpgIn);
			this.g = new MPInteger(bcpgIn);
			this.y = new MPInteger(bcpgIn);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00035A84 File Offset: 0x00034A84
		public DsaPublicBcpgKey(BigInteger p, BigInteger q, BigInteger g, BigInteger y)
		{
			this.p = new MPInteger(p);
			this.q = new MPInteger(q);
			this.g = new MPInteger(g);
			this.y = new MPInteger(y);
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00035AC8 File Offset: 0x00034AC8
		public string Format
		{
			get
			{
				return "PGP";
			}
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00035ADC File Offset: 0x00034ADC
		public override byte[] GetEncoded()
		{
			byte[] array;
			try
			{
				array = base.GetEncoded();
			}
			catch (Exception)
			{
				array = null;
			}
			return array;
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00035B14 File Offset: 0x00034B14
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteObjects(new BcpgObject[] { this.p, this.q, this.g, this.y });
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00035B54 File Offset: 0x00034B54
		public BigInteger G
		{
			get
			{
				return this.g.Value;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x00035B6C File Offset: 0x00034B6C
		public BigInteger P
		{
			get
			{
				return this.p.Value;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x00035B84 File Offset: 0x00034B84
		public BigInteger Q
		{
			get
			{
				return this.q.Value;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00035B9C File Offset: 0x00034B9C
		public BigInteger Y
		{
			get
			{
				return this.y.Value;
			}
		}

		// Token: 0x04000838 RID: 2104
		private readonly MPInteger p;

		// Token: 0x04000839 RID: 2105
		private readonly MPInteger q;

		// Token: 0x0400083A RID: 2106
		private readonly MPInteger g;

		// Token: 0x0400083B RID: 2107
		private readonly MPInteger y;
	}
}
