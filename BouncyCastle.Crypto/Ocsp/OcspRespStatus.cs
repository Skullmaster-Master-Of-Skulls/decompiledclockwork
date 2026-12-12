using System;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x0200057B RID: 1403
	public abstract class OcspRespStatus
	{
		// Token: 0x04001614 RID: 5652
		public const int Successful = 0;

		// Token: 0x04001615 RID: 5653
		public const int MalformedRequest = 1;

		// Token: 0x04001616 RID: 5654
		public const int InternalError = 2;

		// Token: 0x04001617 RID: 5655
		public const int TryLater = 3;

		// Token: 0x04001618 RID: 5656
		public const int SigRequired = 5;

		// Token: 0x04001619 RID: 5657
		public const int Unauthorized = 6;
	}
}
