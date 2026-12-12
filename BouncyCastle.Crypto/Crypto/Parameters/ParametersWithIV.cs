using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C7 RID: 967
	public class ParametersWithIV : ICipherParameters
	{
		// Token: 0x060019F5 RID: 6645 RVA: 0x0008EEF4 File Offset: 0x0008DEF4
		public ParametersWithIV(ICipherParameters parameters, byte[] iv)
			: this(parameters, iv, 0, iv.Length)
		{
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x0008EF10 File Offset: 0x0008DF10
		public ParametersWithIV(ICipherParameters parameters, byte[] iv, int ivOff, int ivLen)
		{
			if (iv == null)
			{
				throw new ArgumentNullException("iv");
			}
			this.parameters = parameters;
			this.iv = new byte[ivLen];
			Array.Copy(iv, ivOff, this.iv, 0, ivLen);
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x0008EF58 File Offset: 0x0008DF58
		public byte[] GetIV()
		{
			return (byte[])this.iv.Clone();
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x0008EF78 File Offset: 0x0008DF78
		public ICipherParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04000FC8 RID: 4040
		private readonly ICipherParameters parameters;

		// Token: 0x04000FC9 RID: 4041
		private readonly byte[] iv;
	}
}
