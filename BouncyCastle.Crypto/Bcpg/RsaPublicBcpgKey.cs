using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200023B RID: 571
	public class RsaPublicBcpgKey : BcpgObject, IBcpgKey
	{
		// Token: 0x06000E00 RID: 3584 RVA: 0x00036D30 File Offset: 0x00035D30
		public RsaPublicBcpgKey(BcpgInputStream bcpgIn)
		{
			this.n = new MPInteger(bcpgIn);
			this.e = new MPInteger(bcpgIn);
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x00036D5C File Offset: 0x00035D5C
		public RsaPublicBcpgKey(BigInteger n, BigInteger e)
		{
			this.n = new MPInteger(n);
			this.e = new MPInteger(e);
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00036D88 File Offset: 0x00035D88
		public BigInteger PublicExponent
		{
			get
			{
				return this.e.Value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00036DA0 File Offset: 0x00035DA0
		public BigInteger Modulus
		{
			get
			{
				return this.n.Value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00036DB8 File Offset: 0x00035DB8
		public string Format
		{
			get
			{
				return "PGP";
			}
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x00036DCC File Offset: 0x00035DCC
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

		// Token: 0x06000E06 RID: 3590 RVA: 0x00036E04 File Offset: 0x00035E04
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteObjects(new BcpgObject[] { this.n, this.e });
		}

		// Token: 0x04000898 RID: 2200
		private readonly MPInteger n;

		// Token: 0x04000899 RID: 2201
		private readonly MPInteger e;
	}
}
