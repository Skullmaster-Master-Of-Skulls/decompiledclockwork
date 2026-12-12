using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000460 RID: 1120
	public abstract class HeartbeatMessageType
	{
		// Token: 0x06001DC2 RID: 7618 RVA: 0x0009DA30 File Offset: 0x0009CA30
		public static bool IsValid(byte heartbeatMessageType)
		{
			return heartbeatMessageType >= 1 && heartbeatMessageType <= 2;
		}

		// Token: 0x04001321 RID: 4897
		public const byte heartbeat_request = 1;

		// Token: 0x04001322 RID: 4898
		public const byte heartbeat_response = 2;
	}
}
