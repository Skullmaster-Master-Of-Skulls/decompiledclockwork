using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C9 RID: 969
	public class ParametersWithSalt : ICipherParameters
	{
		// Token: 0x060019FE RID: 6654 RVA: 0x0008F024 File Offset: 0x0008E024
		public ParametersWithSalt(ICipherParameters parameters, byte[] salt)
			: this(parameters, salt, 0, salt.Length)
		{
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x0008F040 File Offset: 0x0008E040
		public ParametersWithSalt(ICipherParameters parameters, byte[] salt, int saltOff, int saltLen)
		{
			this.salt = new byte[saltLen];
			this.parameters = parameters;
			Array.Copy(salt, saltOff, this.salt, 0, saltLen);
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x0008F078 File Offset: 0x0008E078
		public byte[] GetSalt()
		{
			return this.salt;
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x0008F08C File Offset: 0x0008E08C
		public ICipherParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04000FCC RID: 4044
		private byte[] salt;

		// Token: 0x04000FCD RID: 4045
		private ICipherParameters parameters;
	}
}
