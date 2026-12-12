using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x020000FC RID: 252
	[ExcludeFromCodeCoverage]
	internal sealed class ConditionalExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x0600069B RID: 1691 RVA: 0x00016778 File Offset: 0x00014978
		public ConditionalExpressionFingerprint(ExpressionType nodeType, Type type)
			: base(nodeType, type)
		{
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00016784 File Offset: 0x00014984
		public override bool Equals(object obj)
		{
			ConditionalExpressionFingerprint conditionalExpressionFingerprint = obj as ConditionalExpressionFingerprint;
			return conditionalExpressionFingerprint != null && base.Equals(conditionalExpressionFingerprint);
		}
	}
}
