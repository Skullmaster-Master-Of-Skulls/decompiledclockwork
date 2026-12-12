using System;

namespace System.Net.Mail
{
	// Token: 0x02000284 RID: 644
	internal static class MailCommand
	{
		// Token: 0x0600180D RID: 6157 RVA: 0x0007AA8B File Offset: 0x00078C8B
		internal static IAsyncResult BeginSend(SmtpConnection conn, byte[] command, MailAddress from, bool allowUnicode, AsyncCallback callback, object state)
		{
			MailCommand.PrepareCommand(conn, command, from, allowUnicode);
			return CheckCommand.BeginSend(conn, callback, state);
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0007AAA0 File Offset: 0x00078CA0
		private static void CheckResponse(SmtpStatusCode statusCode, string response)
		{
			if (statusCode == SmtpStatusCode.Ok)
			{
				return;
			}
			if (statusCode - SmtpStatusCode.LocalErrorInProcessing > 1 && statusCode != SmtpStatusCode.ExceededStorageAllocation)
			{
			}
			if (statusCode < (SmtpStatusCode)400)
			{
				throw new SmtpException(SR.GetString("net_webstatus_ServerProtocolViolation"), response);
			}
			throw new SmtpException(statusCode, response, true);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0007AAE0 File Offset: 0x00078CE0
		internal static void EndSend(IAsyncResult result)
		{
			string text;
			SmtpStatusCode smtpStatusCode = (SmtpStatusCode)CheckCommand.EndSend(result, out text);
			MailCommand.CheckResponse(smtpStatusCode, text);
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0007AB04 File Offset: 0x00078D04
		private static void PrepareCommand(SmtpConnection conn, byte[] command, MailAddress from, bool allowUnicode)
		{
			if (conn.IsStreamOpen)
			{
				throw new InvalidOperationException(SR.GetString("SmtpDataStreamOpen"));
			}
			conn.BufferBuilder.Append(command);
			string smtpAddress = from.GetSmtpAddress(allowUnicode);
			conn.BufferBuilder.Append(smtpAddress, allowUnicode);
			if (allowUnicode)
			{
				conn.BufferBuilder.Append(" BODY=8BITMIME SMTPUTF8");
			}
			conn.BufferBuilder.Append(SmtpCommands.CRLF);
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x0007AB70 File Offset: 0x00078D70
		internal static void Send(SmtpConnection conn, byte[] command, MailAddress from, bool allowUnicode)
		{
			MailCommand.PrepareCommand(conn, command, from, allowUnicode);
			string text;
			SmtpStatusCode smtpStatusCode = CheckCommand.Send(conn, out text);
			MailCommand.CheckResponse(smtpStatusCode, text);
		}
	}
}
