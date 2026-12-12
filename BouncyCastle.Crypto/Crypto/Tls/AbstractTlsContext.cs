using System;
using System.Threading;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000411 RID: 1041
	internal abstract class AbstractTlsContext : TlsContext
	{
		// Token: 0x06001BD6 RID: 7126 RVA: 0x00096C58 File Offset: 0x00095C58
		private static long NextCounterValue()
		{
			return Interlocked.Increment(ref AbstractTlsContext.counter);
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x00096C70 File Offset: 0x00095C70
		internal AbstractTlsContext(SecureRandom secureRandom, SecurityParameters securityParameters)
		{
			IDigest digest = TlsUtilities.CreateHash(4);
			byte[] array = new byte[digest.GetDigestSize()];
			secureRandom.NextBytes(array);
			this.mNonceRandom = new DigestRandomGenerator(digest);
			this.mNonceRandom.AddSeedMaterial(AbstractTlsContext.NextCounterValue());
			this.mNonceRandom.AddSeedMaterial(Times.NanoTime());
			this.mNonceRandom.AddSeedMaterial(array);
			this.mSecureRandom = secureRandom;
			this.mSecurityParameters = securityParameters;
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x00096D00 File Offset: 0x00095D00
		public virtual IRandomGenerator NonceRandomGenerator
		{
			get
			{
				return this.mNonceRandom;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x00096D14 File Offset: 0x00095D14
		public virtual SecureRandom SecureRandom
		{
			get
			{
				return this.mSecureRandom;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x00096D28 File Offset: 0x00095D28
		public virtual SecurityParameters SecurityParameters
		{
			get
			{
				return this.mSecurityParameters;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001BDB RID: 7131
		public abstract bool IsServer { get; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x00096D3C File Offset: 0x00095D3C
		public virtual ProtocolVersion ClientVersion
		{
			get
			{
				return this.mClientVersion;
			}
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x00096D50 File Offset: 0x00095D50
		internal virtual void SetClientVersion(ProtocolVersion clientVersion)
		{
			this.mClientVersion = clientVersion;
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x00096D64 File Offset: 0x00095D64
		public virtual ProtocolVersion ServerVersion
		{
			get
			{
				return this.mServerVersion;
			}
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00096D78 File Offset: 0x00095D78
		internal virtual void SetServerVersion(ProtocolVersion serverVersion)
		{
			this.mServerVersion = serverVersion;
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x00096D8C File Offset: 0x00095D8C
		public virtual TlsSession ResumableSession
		{
			get
			{
				return this.mSession;
			}
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x00096DA0 File Offset: 0x00095DA0
		internal virtual void SetResumableSession(TlsSession session)
		{
			this.mSession = session;
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001BE2 RID: 7138 RVA: 0x00096DB4 File Offset: 0x00095DB4
		// (set) Token: 0x06001BE3 RID: 7139 RVA: 0x00096DC8 File Offset: 0x00095DC8
		public virtual object UserObject
		{
			get
			{
				return this.mUserObject;
			}
			set
			{
				this.mUserObject = value;
			}
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x00096DDC File Offset: 0x00095DDC
		public virtual byte[] ExportKeyingMaterial(string asciiLabel, byte[] context_value, int length)
		{
			if (context_value != null && !TlsUtilities.IsValidUint16(context_value.Length))
			{
				throw new ArgumentException("must have length less than 2^16 (or be null)", "context_value");
			}
			SecurityParameters securityParameters = this.SecurityParameters;
			byte[] clientRandom = securityParameters.ClientRandom;
			byte[] serverRandom = securityParameters.ServerRandom;
			int num = clientRandom.Length + serverRandom.Length;
			if (context_value != null)
			{
				num += 2 + context_value.Length;
			}
			byte[] array = new byte[num];
			int num2 = 0;
			Array.Copy(clientRandom, 0, array, num2, clientRandom.Length);
			num2 += clientRandom.Length;
			Array.Copy(serverRandom, 0, array, num2, serverRandom.Length);
			num2 += serverRandom.Length;
			if (context_value != null)
			{
				TlsUtilities.WriteUint16(context_value.Length, array, num2);
				num2 += 2;
				Array.Copy(context_value, 0, array, num2, context_value.Length);
				num2 += context_value.Length;
			}
			if (num2 != num)
			{
				throw new InvalidOperationException("error in calculation of seed for export");
			}
			return TlsUtilities.PRF(this, securityParameters.MasterSecret, asciiLabel, array, length);
		}

		// Token: 0x040010D3 RID: 4307
		private static long counter = Times.NanoTime();

		// Token: 0x040010D4 RID: 4308
		private readonly IRandomGenerator mNonceRandom;

		// Token: 0x040010D5 RID: 4309
		private readonly SecureRandom mSecureRandom;

		// Token: 0x040010D6 RID: 4310
		private readonly SecurityParameters mSecurityParameters;

		// Token: 0x040010D7 RID: 4311
		private ProtocolVersion mClientVersion = null;

		// Token: 0x040010D8 RID: 4312
		private ProtocolVersion mServerVersion = null;

		// Token: 0x040010D9 RID: 4313
		private TlsSession mSession = null;

		// Token: 0x040010DA RID: 4314
		private object mUserObject = null;
	}
}
