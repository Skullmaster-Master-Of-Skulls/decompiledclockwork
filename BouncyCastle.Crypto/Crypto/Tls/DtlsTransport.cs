using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000453 RID: 1107
	public class DtlsTransport : DatagramTransport
	{
		// Token: 0x06001DA4 RID: 7588 RVA: 0x0009D4B0 File Offset: 0x0009C4B0
		internal DtlsTransport(DtlsRecordLayer recordLayer)
		{
			this.mRecordLayer = recordLayer;
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x0009D4CC File Offset: 0x0009C4CC
		public virtual int GetReceiveLimit()
		{
			return this.mRecordLayer.GetReceiveLimit();
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x0009D4E4 File Offset: 0x0009C4E4
		public virtual int GetSendLimit()
		{
			return this.mRecordLayer.GetSendLimit();
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x0009D4FC File Offset: 0x0009C4FC
		public virtual int Receive(byte[] buf, int off, int len, int waitMillis)
		{
			int num;
			try
			{
				num = this.mRecordLayer.Receive(buf, off, len, waitMillis);
			}
			catch (TlsFatalAlert tlsFatalAlert)
			{
				this.mRecordLayer.Fail(tlsFatalAlert.AlertDescription);
				throw tlsFatalAlert;
			}
			catch (IOException ex)
			{
				this.mRecordLayer.Fail(80);
				throw ex;
			}
			catch (Exception ex2)
			{
				this.mRecordLayer.Fail(80);
				throw new TlsFatalAlert(80, ex2);
			}
			return num;
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x0009D5A4 File Offset: 0x0009C5A4
		public virtual void Send(byte[] buf, int off, int len)
		{
			try
			{
				this.mRecordLayer.Send(buf, off, len);
			}
			catch (TlsFatalAlert tlsFatalAlert)
			{
				this.mRecordLayer.Fail(tlsFatalAlert.AlertDescription);
				throw tlsFatalAlert;
			}
			catch (IOException ex)
			{
				this.mRecordLayer.Fail(80);
				throw ex;
			}
			catch (Exception ex2)
			{
				this.mRecordLayer.Fail(80);
				throw new TlsFatalAlert(80, ex2);
			}
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x0009D648 File Offset: 0x0009C648
		public virtual void Close()
		{
			this.mRecordLayer.Close();
		}

		// Token: 0x040012C6 RID: 4806
		private readonly DtlsRecordLayer mRecordLayer;
	}
}
