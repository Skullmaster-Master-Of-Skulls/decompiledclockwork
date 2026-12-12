using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200024D RID: 589
	internal class BaseDigestCalculator : IDigestCalculator
	{
		// Token: 0x06000E5B RID: 3675 RVA: 0x00038774 File Offset: 0x00037774
		internal BaseDigestCalculator(byte[] digest)
		{
			this.digest = digest;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x00038790 File Offset: 0x00037790
		public byte[] GetDigest()
		{
			return Arrays.Clone(this.digest);
		}

		// Token: 0x040008F5 RID: 2293
		private readonly byte[] digest;
	}
}
