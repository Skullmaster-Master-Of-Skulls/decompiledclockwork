using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x0200010B RID: 267
	[ExcludeFromCodeCoverage]
	internal sealed class UnaryExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x060006F6 RID: 1782 RVA: 0x00017300 File Offset: 0x00015500
		public UnaryExpressionFingerprint(ExpressionType nodeType, Type type, MethodInfo method)
			: base(nodeType, type)
		{
			this.Method = method;
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00017314 File Offset: 0x00015514
		public MethodInfo Method { get; }

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001731C File Offset: 0x0001551C
		public override bool Equals(object obj)
		{
			UnaryExpressionFingerprint unaryExpressionFingerprint = obj as UnaryExpressionFingerprint;
			return unaryExpressionFingerprint != null && object.Equals(this.Method, unaryExpressionFingerprint.Method) && base.Equals(unaryExpressionFingerprint);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001735C File Offset: 0x0001555C
		internal override void AddToHashCodeCombiner(HashCodeCombiner combiner)
		{
			combiner.AddObject(this.Method);
			base.AddToHashCodeCombiner(combiner);
		}
	}
}
