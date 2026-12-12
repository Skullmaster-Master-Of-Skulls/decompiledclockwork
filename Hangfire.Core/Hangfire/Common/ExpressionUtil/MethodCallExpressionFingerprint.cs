using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000108 RID: 264
	[ExcludeFromCodeCoverage]
	internal sealed class MethodCallExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x060006EA RID: 1770 RVA: 0x000171AC File Offset: 0x000153AC
		public MethodCallExpressionFingerprint(ExpressionType nodeType, Type type, MethodInfo method)
			: base(nodeType, type)
		{
			this.Method = method;
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x000171C0 File Offset: 0x000153C0
		public MethodInfo Method { get; }

		// Token: 0x060006EC RID: 1772 RVA: 0x000171C8 File Offset: 0x000153C8
		public override bool Equals(object obj)
		{
			MethodCallExpressionFingerprint methodCallExpressionFingerprint = obj as MethodCallExpressionFingerprint;
			return methodCallExpressionFingerprint != null && object.Equals(this.Method, methodCallExpressionFingerprint.Method) && base.Equals(methodCallExpressionFingerprint);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00017208 File Offset: 0x00015408
		internal override void AddToHashCodeCombiner(HashCodeCombiner combiner)
		{
			combiner.AddObject(this.Method);
			base.AddToHashCodeCombiner(combiner);
		}
	}
}
