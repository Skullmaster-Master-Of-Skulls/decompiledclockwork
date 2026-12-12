using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x020000FE RID: 254
	[ExcludeFromCodeCoverage]
	internal sealed class DefaultExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x0600069F RID: 1695 RVA: 0x000167E0 File Offset: 0x000149E0
		public DefaultExpressionFingerprint(ExpressionType nodeType, Type type)
			: base(nodeType, type)
		{
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000167EC File Offset: 0x000149EC
		public override bool Equals(object obj)
		{
			DefaultExpressionFingerprint defaultExpressionFingerprint = obj as DefaultExpressionFingerprint;
			return defaultExpressionFingerprint != null && base.Equals(defaultExpressionFingerprint);
		}
	}
}
