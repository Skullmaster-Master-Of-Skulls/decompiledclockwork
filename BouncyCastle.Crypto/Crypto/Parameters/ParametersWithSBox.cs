using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003CA RID: 970
	public class ParametersWithSBox : ICipherParameters
	{
		// Token: 0x06001A02 RID: 6658 RVA: 0x0008F0A0 File Offset: 0x0008E0A0
		public ParametersWithSBox(ICipherParameters parameters, byte[] sBox)
		{
			this.parameters = parameters;
			this.sBox = sBox;
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x0008F0C4 File Offset: 0x0008E0C4
		public byte[] GetSBox()
		{
			return this.sBox;
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001A04 RID: 6660 RVA: 0x0008F0D8 File Offset: 0x0008E0D8
		public ICipherParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04000FCE RID: 4046
		private ICipherParameters parameters;

		// Token: 0x04000FCF RID: 4047
		private byte[] sBox;
	}
}
