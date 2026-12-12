using System;

namespace System.Web.Services.Description
{
	// Token: 0x0200004E RID: 78
	internal class DelegateInfo
	{
		// Token: 0x06000220 RID: 544 RVA: 0x00008F5B File Offset: 0x0000715B
		internal DelegateInfo(string handlerType, string handlerArgs)
		{
			this.handlerType = handlerType;
			this.handlerArgs = handlerArgs;
		}

		// Token: 0x0400028B RID: 651
		internal string handlerType;

		// Token: 0x0400028C RID: 652
		internal string handlerArgs;
	}
}
