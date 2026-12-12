using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200041D RID: 1053
	public abstract class AlertLevel
	{
		// Token: 0x06001C56 RID: 7254 RVA: 0x000978C0 File Offset: 0x000968C0
		public static string GetName(byte alertDescription)
		{
			switch (alertDescription)
			{
			case 1:
				return "warning";
			case 2:
				return "fatal";
			default:
				return "UNKNOWN";
			}
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x000978F4 File Offset: 0x000968F4
		public static string GetText(byte alertDescription)
		{
			return string.Concat(new object[]
			{
				AlertLevel.GetName(alertDescription),
				"(",
				alertDescription,
				")"
			});
		}

		// Token: 0x04001110 RID: 4368
		public const byte warning = 1;

		// Token: 0x04001111 RID: 4369
		public const byte fatal = 2;
	}
}
