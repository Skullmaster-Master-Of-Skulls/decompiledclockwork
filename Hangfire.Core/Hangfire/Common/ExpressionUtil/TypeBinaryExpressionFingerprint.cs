using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x0200010A RID: 266
	[ExcludeFromCodeCoverage]
	internal sealed class TypeBinaryExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x060006F2 RID: 1778 RVA: 0x0001728C File Offset: 0x0001548C
		public TypeBinaryExpressionFingerprint(ExpressionType nodeType, Type type, Type typeOperand)
			: base(nodeType, type)
		{
			this.TypeOperand = typeOperand;
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x000172A0 File Offset: 0x000154A0
		public Type TypeOperand { get; }

		// Token: 0x060006F4 RID: 1780 RVA: 0x000172A8 File Offset: 0x000154A8
		public override bool Equals(object obj)
		{
			TypeBinaryExpressionFingerprint typeBinaryExpressionFingerprint = obj as TypeBinaryExpressionFingerprint;
			return typeBinaryExpressionFingerprint != null && this.TypeOperand == typeBinaryExpressionFingerprint.TypeOperand && base.Equals(typeBinaryExpressionFingerprint);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x000172E8 File Offset: 0x000154E8
		internal override void AddToHashCodeCombiner(HashCodeCombiner combiner)
		{
			combiner.AddObject(this.TypeOperand);
			base.AddToHashCodeCombiner(combiner);
		}
	}
}
