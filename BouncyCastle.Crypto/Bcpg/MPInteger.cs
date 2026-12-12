using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000233 RID: 563
	public class MPInteger : BcpgObject
	{
		// Token: 0x06000DDE RID: 3550 RVA: 0x000364DC File Offset: 0x000354DC
		public MPInteger(BcpgInputStream bcpgIn)
		{
			if (bcpgIn == null)
			{
				throw new ArgumentNullException("bcpgIn");
			}
			int num = (bcpgIn.ReadByte() << 8) | bcpgIn.ReadByte();
			byte[] array = new byte[(num + 7) / 8];
			bcpgIn.ReadFully(array);
			this.val = new BigInteger(1, array);
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0003652C File Offset: 0x0003552C
		public MPInteger(BigInteger val)
		{
			if (val == null)
			{
				throw new ArgumentNullException("val");
			}
			if (val.SignValue < 0)
			{
				throw new ArgumentException("Values must be positive", "val");
			}
			this.val = val;
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x00036570 File Offset: 0x00035570
		public BigInteger Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00036584 File Offset: 0x00035584
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteShort((short)this.val.BitLength);
			bcpgOut.Write(this.val.ToByteArrayUnsigned());
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x000365B4 File Offset: 0x000355B4
		internal static void Encode(BcpgOutputStream bcpgOut, BigInteger val)
		{
			bcpgOut.WriteShort((short)val.BitLength);
			bcpgOut.Write(val.ToByteArrayUnsigned());
		}

		// Token: 0x0400085A RID: 2138
		private readonly BigInteger val;
	}
}
