using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200022D RID: 557
	public class ElGamalSecretBcpgKey : BcpgObject, IBcpgKey
	{
		// Token: 0x06000DC9 RID: 3529 RVA: 0x000361C0 File Offset: 0x000351C0
		public ElGamalSecretBcpgKey(BcpgInputStream bcpgIn)
		{
			this.x = new MPInteger(bcpgIn);
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x000361E0 File Offset: 0x000351E0
		public ElGamalSecretBcpgKey(BigInteger x)
		{
			this.x = new MPInteger(x);
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00036200 File Offset: 0x00035200
		public string Format
		{
			get
			{
				return "PGP";
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00036214 File Offset: 0x00035214
		public BigInteger X
		{
			get
			{
				return this.x.Value;
			}
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0003622C File Offset: 0x0003522C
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

		// Token: 0x06000DCE RID: 3534 RVA: 0x00036264 File Offset: 0x00035264
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteObject(this.x);
		}

		// Token: 0x04000846 RID: 2118
		internal MPInteger x;
	}
}
