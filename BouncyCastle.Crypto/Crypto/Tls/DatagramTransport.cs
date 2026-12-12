using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000437 RID: 1079
	public interface DatagramTransport
	{
		// Token: 0x06001CD3 RID: 7379
		int GetReceiveLimit();

		// Token: 0x06001CD4 RID: 7380
		int GetSendLimit();

		// Token: 0x06001CD5 RID: 7381
		int Receive(byte[] buf, int off, int len, int waitMillis);

		// Token: 0x06001CD6 RID: 7382
		void Send(byte[] buf, int off, int len);

		// Token: 0x06001CD7 RID: 7383
		void Close();
	}
}
