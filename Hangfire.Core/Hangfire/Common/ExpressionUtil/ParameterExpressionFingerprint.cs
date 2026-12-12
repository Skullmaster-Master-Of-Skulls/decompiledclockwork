using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000109 RID: 265
	[ExcludeFromCodeCoverage]
	internal sealed class ParameterExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x060006EE RID: 1774 RVA: 0x00017220 File Offset: 0x00015420
		public ParameterExpressionFingerprint(ExpressionType nodeType, Type type, int parameterIndex)
			: base(nodeType, type)
		{
			this.ParameterIndex = parameterIndex;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00017234 File Offset: 0x00015434
		public int ParameterIndex { get; }

		// Token: 0x060006F0 RID: 1776 RVA: 0x0001723C File Offset: 0x0001543C
		public override bool Equals(object obj)
		{
			ParameterExpressionFingerprint parameterExpressionFingerprint = obj as ParameterExpressionFingerprint;
			return parameterExpressionFingerprint != null && this.ParameterIndex == parameterExpressionFingerprint.ParameterIndex && base.Equals(parameterExpressionFingerprint);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00017274 File Offset: 0x00015474
		internal override void AddToHashCodeCombiner(HashCodeCombiner combiner)
		{
			combiner.AddInt32(this.ParameterIndex);
			base.AddToHashCodeCombiner(combiner);
		}
	}
}
