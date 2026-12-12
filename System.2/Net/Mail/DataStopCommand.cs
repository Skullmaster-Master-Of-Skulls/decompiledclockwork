using System;

namespace System.Net.Mail
{
	// Token: 0x02000280 RID: 640
	internal static class DataStopCommand
	{
		// Token: 0x060017FB RID: 6139 RVA: 0x0007A708 File Offset: 0x00078908
		private static void CheckResponse(SmtpStatusCode statusCode, string serverResponse)
		{
			if (statusCode <= SmtpStatusCode.InsufficientStorage)
			{
				if (statusCode == SmtpStatusCode.Ok)
				{
					return;
				}
				if (statusCode - SmtpStatusCode.LocalErrorInProcessing > 1)
				{
				}
			}
			else if (statusCode != SmtpStatusCode.ExceededStorageAllocation && statusCode != SmtpStatusCode.TransactionFailed)
			{
			}
			if (statusCode < (SmtpStatusCode)400)
			{
				throw new SmtpException(SR.GetString("net_webstatus_ServerProtocolViolation"), serverResponse);
			}
			throw new SmtpException(statusCode, serverResponse, true);
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x0007A765 File Offset: 0x00078965
		private static void PrepareCommand(SmtpConnection conn)
		{
			if (conn.IsStreamOpen)
			{
				throw new InvalidOperationException(SR.GetString("SmtpDataStreamOpen"));
			}
			conn.BufferBuilder.Append(SmtpCommands.DataStop);
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x0007A790 File Offset: 0x00078990
		internal static void Send(SmtpConnection conn)
		{
			DataStopCommand.PrepareCommand(conn);
			string text;
			SmtpStatusCode smtpStatusCode = CheckCommand.Send(conn, out text);
			DataStopCommand.CheckResponse(smtpStatusCode, text);
		}
	}
}
