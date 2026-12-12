using System;
using System.IO;
using System.Text;
using System.Web.Services.Diagnostics;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	// Token: 0x0200012F RID: 303
	internal class XmlReturnWriter : MimeReturnWriter
	{
		// Token: 0x06000A20 RID: 2592 RVA: 0x000456B8 File Offset: 0x000438B8
		public override void Initialize(object o)
		{
			this.xmlSerializer = (XmlSerializer)o;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x000455C1 File Offset: 0x000437C1
		public override object[] GetInitializers(LogicalMethodInfo[] methodInfos)
		{
			return XmlReturn.GetInitializers(methodInfos);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000455C9 File Offset: 0x000437C9
		public override object GetInitializer(LogicalMethodInfo methodInfo)
		{
			return XmlReturn.GetInitializer(methodInfo);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000456C8 File Offset: 0x000438C8
		internal override void Write(HttpResponse response, Stream outputStream, object returnValue)
		{
			Encoding encoding = new UTF8Encoding(false);
			response.ContentType = ContentType.Compose("text/xml", encoding);
			StreamWriter streamWriter = new StreamWriter(outputStream, encoding);
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "Write", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter(Tracing.TraceId("TraceWriteResponse"), traceMethod, new TraceMethod(this.xmlSerializer, "Serialize", new object[] { streamWriter, returnValue }));
			}
			this.xmlSerializer.Serialize(streamWriter, returnValue);
			if (Tracing.On)
			{
				Tracing.Exit(Tracing.TraceId("TraceWriteResponse"), traceMethod);
			}
		}

		// Token: 0x040005FB RID: 1531
		private XmlSerializer xmlSerializer;
	}
}
