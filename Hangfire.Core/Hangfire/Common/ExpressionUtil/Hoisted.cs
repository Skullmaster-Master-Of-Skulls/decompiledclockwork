using System;
using System.Collections.Generic;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000103 RID: 259
	// (Invoke) Token: 0x060006D9 RID: 1753
	internal delegate TValue Hoisted<in TModel, out TValue>(TModel model, List<object> capturedConstants);
}
