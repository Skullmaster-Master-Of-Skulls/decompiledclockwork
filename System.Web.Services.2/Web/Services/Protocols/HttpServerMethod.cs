using System;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000E0 RID: 224
	internal class HttpServerMethod
	{
		// Token: 0x040004F6 RID: 1270
		internal string name;

		// Token: 0x040004F7 RID: 1271
		internal LogicalMethodInfo methodInfo;

		// Token: 0x040004F8 RID: 1272
		internal Type[] readerTypes;

		// Token: 0x040004F9 RID: 1273
		internal object[] readerInitializers;

		// Token: 0x040004FA RID: 1274
		internal Type writerType;

		// Token: 0x040004FB RID: 1275
		internal object writerInitializer;
	}
}
