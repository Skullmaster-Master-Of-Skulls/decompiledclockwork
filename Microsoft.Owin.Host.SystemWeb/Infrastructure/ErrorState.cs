using System;
using System.Runtime.ExceptionServices;

namespace Microsoft.Owin.Host.SystemWeb.Infrastructure
{
	// Token: 0x02000016 RID: 22
	internal class ErrorState
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00004998 File Offset: 0x00002B98
		private ErrorState(ExceptionDispatchInfo exceptionDispatchInfo)
		{
			this._exceptionDispatchInfo = exceptionDispatchInfo;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000049A8 File Offset: 0x00002BA8
		public static ErrorState Capture(Exception exception)
		{
			ExceptionDispatchInfo exceptionDispatchInfo = ExceptionDispatchInfo.Capture(exception);
			return new ErrorState(exceptionDispatchInfo);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000049C2 File Offset: 0x00002BC2
		public void Rethrow()
		{
			this._exceptionDispatchInfo.Throw();
		}

		// Token: 0x0400004C RID: 76
		private readonly ExceptionDispatchInfo _exceptionDispatchInfo;
	}
}
