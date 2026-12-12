using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004D RID: 77
	internal class FSharpFunction
	{
		// Token: 0x060004F2 RID: 1266 RVA: 0x00015B85 File Offset: 0x00013D85
		public FSharpFunction(object instance, MethodCall<object, object> invoker)
		{
			this._instance = instance;
			this._invoker = invoker;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00015B9B File Offset: 0x00013D9B
		public object Invoke(params object[] args)
		{
			return this._invoker(this._instance, args);
		}

		// Token: 0x040001B7 RID: 439
		private readonly object _instance;

		// Token: 0x040001B8 RID: 440
		private readonly MethodCall<object, object> _invoker;
	}
}
