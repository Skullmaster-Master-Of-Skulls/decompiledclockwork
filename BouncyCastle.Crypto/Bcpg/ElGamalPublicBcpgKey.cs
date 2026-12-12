using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200022C RID: 556
	public class ElGamalPublicBcpgKey : BcpgObject, IBcpgKey
	{
		// Token: 0x06000DC1 RID: 3521 RVA: 0x00036084 File Offset: 0x00035084
		public ElGamalPublicBcpgKey(BcpgInputStream bcpgIn)
		{
			this.p = new MPInteger(bcpgIn);
			this.g = new MPInteger(bcpgIn);
			this.y = new MPInteger(bcpgIn);
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x000360BC File Offset: 0x000350BC
		public ElGamalPublicBcpgKey(BigInteger p, BigInteger g, BigInteger y)
		{
			this.p = new MPInteger(p);
			this.g = new MPInteger(g);
			this.y = new MPInteger(y);
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x000360F4 File Offset: 0x000350F4
		public string Format
		{
			get
			{
				return "PGP";
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00036108 File Offset: 0x00035108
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x00036140 File Offset: 0x00035140
		public BigInteger P
		{
			get
			{
				return this.p.Value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x00036158 File Offset: 0x00035158
		public BigInteger G
		{
			get
			{
				return this.g.Value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x00036170 File Offset: 0x00035170
		public BigInteger Y
		{
			get
			{
				return this.y.Value;
			}
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00036188 File Offset: 0x00035188
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteObjects(new BcpgObject[] { this.p, this.g, this.y });
		}

		// Token: 0x04000843 RID: 2115
		internal MPInteger p;

		// Token: 0x04000844 RID: 2116
		internal MPInteger g;

		// Token: 0x04000845 RID: 2117
		internal MPInteger y;
	}
}
