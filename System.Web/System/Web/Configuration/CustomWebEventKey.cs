using System;

namespace System.Web.Configuration
{
	// Token: 0x020006D0 RID: 1744
	internal class CustomWebEventKey
	{
		// Token: 0x06005402 RID: 21506 RVA: 0x00126B4C File Offset: 0x00124D4C
		internal CustomWebEventKey(Type eventType, int eventCode)
		{
			this._type = eventType;
			this._eventCode = eventCode;
		}

		// Token: 0x04002C31 RID: 11313
		internal Type _type;

		// Token: 0x04002C32 RID: 11314
		internal int _eventCode;
	}
}
