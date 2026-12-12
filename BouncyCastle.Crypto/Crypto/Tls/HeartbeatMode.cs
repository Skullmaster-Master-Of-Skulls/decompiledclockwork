using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000461 RID: 1121
	public abstract class HeartbeatMode
	{
		// Token: 0x06001DC4 RID: 7620 RVA: 0x0009DA60 File Offset: 0x0009CA60
		public static bool IsValid(byte heartbeatMode)
		{
			return heartbeatMode >= 1 && heartbeatMode <= 2;
		}

		// Token: 0x04001323 RID: 4899
		public const byte peer_allowed_to_send = 1;

		// Token: 0x04001324 RID: 4900
		public const byte peer_not_allowed_to_send = 2;
	}
}
