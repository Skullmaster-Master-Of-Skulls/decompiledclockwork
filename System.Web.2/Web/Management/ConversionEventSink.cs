using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Web.Management
{
	// Token: 0x020002CB RID: 715
	internal class ConversionEventSink : ITypeLibExporterNotifySink
	{
		// Token: 0x060024B2 RID: 9394 RVA: 0x0009CE00 File Offset: 0x0009BE00
		public void ReportEvent(ExporterEventKind eventKind, int eventCode, string eventMsg)
		{
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x0009CE02 File Offset: 0x0009BE02
		public object ResolveRef(Assembly assemblyReference)
		{
			return null;
		}
	}
}
