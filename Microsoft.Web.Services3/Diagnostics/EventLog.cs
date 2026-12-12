using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Web.Services3.Diagnostics
{
	// Token: 0x0200007B RID: 123
	public sealed class EventLog
	{
		// Token: 0x0600041E RID: 1054 RVA: 0x00010A65 File Offset: 0x0000FA65
		private EventLog()
		{
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00010A70 File Offset: 0x0000FA70
		private static void WriteEntry(string message, EventLogEntryType type)
		{
			try
			{
				EventLog._aLog.Source = "Microsoft WSE 3.0";
				EventLog._aLog.WriteEntry(message, type);
			}
			catch
			{
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00010AB0 File Offset: 0x0000FAB0
		public static void WriteError(string message)
		{
			EventLog.WriteEntry(message, EventLogEntryType.Error);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00010AB9 File Offset: 0x0000FAB9
		public static void WriteWarning(string message)
		{
			EventLog.WriteEntry(message, EventLogEntryType.Warning);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00010AC4 File Offset: 0x0000FAC4
		public static void WriteLog(Exception ex)
		{
			if (ex == null)
			{
				throw new ArgumentNullException("ex");
			}
			EventLog.WriteError(SR.GetString("WSE050", new object[] { ex.ToString() }));
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00010B00 File Offset: 0x0000FB00
		public static void WriteFailedFaultProcessingEntry(Pipeline outputPipeline, SoapContext requestContext, Exception originalException, Exception processingFailureException)
		{
			if (outputPipeline == null)
			{
				throw new ArgumentNullException("outputPipeline");
			}
			if (requestContext == null)
			{
				throw new ArgumentNullException("requestContext");
			}
			if (processingFailureException == null)
			{
				throw new ArgumentNullException("processingFailureException");
			}
			SoapEnvelope soapEnvelope = new SoapEnvelope(originalException, outputPipeline.Actor, requestContext.Envelope.SoapVersion);
			soapEnvelope.Context.Addressing.SetFaultResponseHeaders(requestContext.Addressing);
			soapEnvelope.Context.Addressing.GetXml(soapEnvelope);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "An error occured processing an outgoing fault response.\r\n\r\n", new object[0]);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Details of the error causing the processing failure:\r\n{0}\r\n\r\n", new object[] { processingFailureException.ToString() });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "The SOAP fault that was being processed follows:\r\n", new object[0]);
			StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			soapEnvelope.WriteTo(new XmlTextWriter(stringWriter)
			{
				Formatting = Formatting.Indented,
				IndentChar = ' ',
				Indentation = 4
			});
			EventLog.WriteError(stringBuilder.ToString());
		}

		// Token: 0x0400042C RID: 1068
		private static EventLog _aLog = new EventLog();
	}
}
