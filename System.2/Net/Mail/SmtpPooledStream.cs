using System;

namespace System.Net.Mail
{
	// Token: 0x02000297 RID: 663
	internal class SmtpPooledStream : PooledStream
	{
		// Token: 0x06001890 RID: 6288 RVA: 0x0007CE1B File Offset: 0x0007B01B
		internal SmtpPooledStream(ConnectionPool connectionPool, TimeSpan lifetime, bool checkLifetime)
			: base(connectionPool, lifetime, checkLifetime)
		{
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x0007CE28 File Offset: 0x0007B028
		protected override void Dispose(bool disposing)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, "SmtpPooledStream::Dispose #" + ValidationHelper.HashString(this));
			}
			if (disposing && base.NetworkStream.Connected)
			{
				this.Write(SmtpCommands.Quit, 0, SmtpCommands.Quit.Length);
				this.Flush();
				byte[] array = new byte[80];
				int num = this.Read(array, 0, 80);
			}
			base.Dispose(disposing);
			if (Logging.On)
			{
				Logging.Exit(Logging.Web, "SmtpPooledStream::Dispose #" + ValidationHelper.HashString(this));
			}
		}

		// Token: 0x04001875 RID: 6261
		internal bool previouslyUsed;

		// Token: 0x04001876 RID: 6262
		internal bool dsnEnabled;

		// Token: 0x04001877 RID: 6263
		internal bool serverSupportsEai;

		// Token: 0x04001878 RID: 6264
		internal ICredentialsByHost creds;

		// Token: 0x04001879 RID: 6265
		private const int safeBufferLength = 80;
	}
}
