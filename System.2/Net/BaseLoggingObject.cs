using System;

namespace System.Net
{
	// Token: 0x020001C1 RID: 449
	internal class BaseLoggingObject
	{
		// Token: 0x060011A1 RID: 4513 RVA: 0x0005FF8C File Offset: 0x0005E18C
		internal BaseLoggingObject()
		{
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0005FF94 File Offset: 0x0005E194
		internal virtual void EnterFunc(string funcname)
		{
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0005FF96 File Offset: 0x0005E196
		internal virtual void LeaveFunc(string funcname)
		{
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0005FF98 File Offset: 0x0005E198
		internal virtual void DumpArrayToConsole()
		{
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x0005FF9A File Offset: 0x0005E19A
		internal virtual void PrintLine(string msg)
		{
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x0005FF9C File Offset: 0x0005E19C
		internal virtual void DumpArray(bool shouldClose)
		{
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0005FF9E File Offset: 0x0005E19E
		internal virtual void DumpArrayToFile(bool shouldClose)
		{
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0005FFA0 File Offset: 0x0005E1A0
		internal virtual void Flush()
		{
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0005FFA2 File Offset: 0x0005E1A2
		internal virtual void Flush(bool close)
		{
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0005FFA4 File Offset: 0x0005E1A4
		internal virtual void LoggingMonitorTick()
		{
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0005FFA6 File Offset: 0x0005E1A6
		internal virtual void Dump(byte[] buffer)
		{
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0005FFA8 File Offset: 0x0005E1A8
		internal virtual void Dump(byte[] buffer, int length)
		{
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0005FFAA File Offset: 0x0005E1AA
		internal virtual void Dump(byte[] buffer, int offset, int length)
		{
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x0005FFAC File Offset: 0x0005E1AC
		internal virtual void Dump(IntPtr pBuffer, int offset, int length)
		{
		}
	}
}
