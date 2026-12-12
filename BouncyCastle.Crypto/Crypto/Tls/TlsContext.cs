using System;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000410 RID: 1040
	public interface TlsContext
	{
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001BCC RID: 7116
		IRandomGenerator NonceRandomGenerator { get; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001BCD RID: 7117
		SecureRandom SecureRandom { get; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001BCE RID: 7118
		SecurityParameters SecurityParameters { get; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001BCF RID: 7119
		bool IsServer { get; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001BD0 RID: 7120
		ProtocolVersion ClientVersion { get; }

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001BD1 RID: 7121
		ProtocolVersion ServerVersion { get; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001BD2 RID: 7122
		TlsSession ResumableSession { get; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001BD3 RID: 7123
		// (set) Token: 0x06001BD4 RID: 7124
		object UserObject { get; set; }

		// Token: 0x06001BD5 RID: 7125
		byte[] ExportKeyingMaterial(string asciiLabel, byte[] context_value, int length);
	}
}
