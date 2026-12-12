using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000106 RID: 262
	[ExcludeFromCodeCoverage]
	internal sealed class LambdaExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x060006E4 RID: 1764 RVA: 0x00017104 File Offset: 0x00015304
		public LambdaExpressionFingerprint(ExpressionType nodeType, Type type)
			: base(nodeType, type)
		{
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00017110 File Offset: 0x00015310
		public override bool Equals(object obj)
		{
			LambdaExpressionFingerprint lambdaExpressionFingerprint = obj as LambdaExpressionFingerprint;
			return lambdaExpressionFingerprint != null && base.Equals(lambdaExpressionFingerprint);
		}
	}
}
