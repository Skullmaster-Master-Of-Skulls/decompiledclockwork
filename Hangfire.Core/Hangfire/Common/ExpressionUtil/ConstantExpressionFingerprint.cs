using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x020000FD RID: 253
	[ExcludeFromCodeCoverage]
	internal sealed class ConstantExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x000167AC File Offset: 0x000149AC
		public ConstantExpressionFingerprint(ExpressionType nodeType, Type type)
			: base(nodeType, type)
		{
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000167B8 File Offset: 0x000149B8
		public override bool Equals(object obj)
		{
			ConstantExpressionFingerprint constantExpressionFingerprint = obj as ConstantExpressionFingerprint;
			return constantExpressionFingerprint != null && base.Equals(constantExpressionFingerprint);
		}
	}
}
