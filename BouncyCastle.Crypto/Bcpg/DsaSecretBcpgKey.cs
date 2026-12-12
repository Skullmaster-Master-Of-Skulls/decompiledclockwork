using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000227 RID: 551
	public class DsaSecretBcpgKey : BcpgObject, IBcpgKey
	{
		// Token: 0x06000DA1 RID: 3489 RVA: 0x00035BB4 File Offset: 0x00034BB4
		public DsaSecretBcpgKey(BcpgInputStream bcpgIn)
		{
			this.x = new MPInteger(bcpgIn);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00035BD4 File Offset: 0x00034BD4
		public DsaSecretBcpgKey(BigInteger x)
		{
			this.x = new MPInteger(x);
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x00035BF4 File Offset: 0x00034BF4
		public string Format
		{
			get
			{
				return "PGP";
			}
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x00035C08 File Offset: 0x00034C08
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

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00035C40 File Offset: 0x00034C40
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteObject(this.x);
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00035C5C File Offset: 0x00034C5C
		public BigInteger X
		{
			get
			{
				return this.x.Value;
			}
		}

		// Token: 0x0400083C RID: 2108
		internal MPInteger x;
	}
}
