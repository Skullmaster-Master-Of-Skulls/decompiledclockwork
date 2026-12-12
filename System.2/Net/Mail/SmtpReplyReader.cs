using System;

namespace System.Net.Mail
{
	// Token: 0x02000293 RID: 659
	internal class SmtpReplyReader
	{
		// Token: 0x0600187A RID: 6266 RVA: 0x0007C811 File Offset: 0x0007AA11
		internal SmtpReplyReader(SmtpReplyReaderFactory reader)
		{
			this.reader = reader;
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0007C820 File Offset: 0x0007AA20
		internal IAsyncResult BeginReadLines(AsyncCallback callback, object state)
		{
			return this.reader.BeginReadLines(this, callback, state);
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0007C830 File Offset: 0x0007AA30
		internal IAsyncResult BeginReadLine(AsyncCallback callback, object state)
		{
			return this.reader.BeginReadLine(this, callback, state);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0007C840 File Offset: 0x0007AA40
		public void Close()
		{
			this.reader.Close(this);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0007C84E File Offset: 0x0007AA4E
		internal LineInfo[] EndReadLines(IAsyncResult result)
		{
			return this.reader.EndReadLines(result);
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0007C85C File Offset: 0x0007AA5C
		internal LineInfo EndReadLine(IAsyncResult result)
		{
			return this.reader.EndReadLine(result);
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x0007C86A File Offset: 0x0007AA6A
		internal LineInfo[] ReadLines()
		{
			return this.reader.ReadLines(this);
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0007C878 File Offset: 0x0007AA78
		internal LineInfo ReadLine()
		{
			return this.reader.ReadLine(this);
		}

		// Token: 0x0400184E RID: 6222
		private SmtpReplyReaderFactory reader;
	}
}
