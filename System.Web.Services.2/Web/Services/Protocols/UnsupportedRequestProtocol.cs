using System;
using System.IO;

namespace System.Web.Services.Protocols
{
	// Token: 0x0200012B RID: 299
	internal class UnsupportedRequestProtocol : ServerProtocol
	{
		// Token: 0x06000A0A RID: 2570 RVA: 0x00045398 File Offset: 0x00043598
		internal UnsupportedRequestProtocol(int httpCode)
		{
			this.httpCode = httpCode;
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x000453A7 File Offset: 0x000435A7
		internal int HttpCode
		{
			get
			{
				return this.httpCode;
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0002DE54 File Offset: 0x0002C054
		internal override bool Initialize()
		{
			return true;
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x00007222 File Offset: 0x00005422
		internal override bool IsOneWay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x00002BE8 File Offset: 0x00000DE8
		internal override LogicalMethodInfo MethodInfo
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x00002BE8 File Offset: 0x00000DE8
		internal override ServerType ServerType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00037E19 File Offset: 0x00036019
		internal override object[] ReadParameters()
		{
			return new object[0];
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0000722D File Offset: 0x0000542D
		internal override void WriteReturns(object[] returnValues, Stream outputStream)
		{
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00007222 File Offset: 0x00005422
		internal override bool WriteException(Exception e, Stream outputStream)
		{
			return false;
		}

		// Token: 0x040005F9 RID: 1529
		private int httpCode;
	}
}
