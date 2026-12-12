using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200040D RID: 1037
	public abstract class AbstractTlsPeer : TlsPeer
	{
		// Token: 0x06001B99 RID: 7065 RVA: 0x000968FC File Offset: 0x000958FC
		public virtual bool ShouldUseGmtUnixTime()
		{
			return false;
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x0009690C File Offset: 0x0009590C
		public virtual void NotifySecureRenegotiation(bool secureRenegotiation)
		{
			if (!secureRenegotiation)
			{
				throw new TlsFatalAlert(40);
			}
		}

		// Token: 0x06001B9B RID: 7067
		public abstract TlsCompression GetCompression();

		// Token: 0x06001B9C RID: 7068
		public abstract TlsCipher GetCipher();

		// Token: 0x06001B9D RID: 7069 RVA: 0x00096924 File Offset: 0x00095924
		public virtual void NotifyAlertRaised(byte alertLevel, byte alertDescription, string message, Exception cause)
		{
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x00096934 File Offset: 0x00095934
		public virtual void NotifyAlertReceived(byte alertLevel, byte alertDescription)
		{
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x00096944 File Offset: 0x00095944
		public virtual void NotifyHandshakeComplete()
		{
		}
	}
}
