using System;

namespace NCrontab
{
	// Token: 0x0200012B RID: 299
	// (Invoke) Token: 0x060007B2 RID: 1970
	internal delegate T CrontabFieldAccumulator<T>(int start, int end, int interval, T successs, Func<ExceptionProvider, T> onError);
}
