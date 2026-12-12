using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200022B RID: 555
	public class ECSecretBcpgKey : BcpgObject, IBcpgKey
	{
		// Token: 0x06000DBB RID: 3515 RVA: 0x00035FC4 File Offset: 0x00034FC4
		public ECSecretBcpgKey(BcpgInputStream bcpgIn)
		{
			this.x = new MPInteger(bcpgIn);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00035FE4 File Offset: 0x00034FE4
		public ECSecretBcpgKey(BigInteger x)
		{
			this.x = new MPInteger(x);
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x00036004 File Offset: 0x00035004
		public string Format
		{
			get
			{
				return "PGP";
			}
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x00036018 File Offset: 0x00035018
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

		// Token: 0x06000DBF RID: 3519 RVA: 0x00036050 File Offset: 0x00035050
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteObject(this.x);
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0003606C File Offset: 0x0003506C
		public virtual BigInteger X
		{
			get
			{
				return this.x.Value;
			}
		}

		// Token: 0x04000842 RID: 2114
		internal MPInteger x;
	}
}
