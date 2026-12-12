using System;

namespace System.Net.Mail
{
	// Token: 0x02000283 RID: 643
	internal static class StartTlsCommand
	{
		// Token: 0x06001808 RID: 6152 RVA: 0x0007A9C4 File Offset: 0x00078BC4
		internal static IAsyncResult BeginSend(SmtpConnection conn, AsyncCallback callback, object state)
		{
			StartTlsCommand.PrepareCommand(conn);
			return CheckCommand.BeginSend(conn, callback, state);
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0007A9D4 File Offset: 0x00078BD4
		private static void CheckResponse(SmtpStatusCode statusCode, string response)
		{
			if (statusCode == SmtpStatusCode.ServiceReady)
			{
				return;
			}
			if (statusCode != SmtpStatusCode.ClientNotPermitted)
			{
			}
			if (statusCode < (SmtpStatusCode)400)
			{
				throw new SmtpException(SR.GetString("net_webstatus_ServerProtocolViolation"), response);
			}
			throw new SmtpException(statusCode, response, true);
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0007AA0C File Offset: 0x00078C0C
		internal static void EndSend(IAsyncResult result)
		{
			string text;
			SmtpStatusCode smtpStatusCode = (SmtpStatusCode)CheckCommand.EndSend(result, out text);
			StartTlsCommand.CheckResponse(smtpStatusCode, text);
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0007AA2E File Offset: 0x00078C2E
		private static void PrepareCommand(SmtpConnection conn)
		{
			if (conn.IsStreamOpen)
			{
				throw new InvalidOperationException(SR.GetString("SmtpDataStreamOpen"));
			}
			conn.BufferBuilder.Append(SmtpCommands.StartTls);
			conn.BufferBuilder.Append(SmtpCommands.CRLF);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x0007AA68 File Offset: 0x00078C68
		internal static void Send(SmtpConnection conn)
		{
			StartTlsCommand.PrepareCommand(conn);
			string text;
			SmtpStatusCode smtpStatusCode = CheckCommand.Send(conn, out text);
			StartTlsCommand.CheckResponse(smtpStatusCode, text);
		}
	}
}
