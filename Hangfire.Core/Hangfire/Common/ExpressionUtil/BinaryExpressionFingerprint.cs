using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x020000FA RID: 250
	[ExcludeFromCodeCoverage]
	internal sealed class BinaryExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x06000696 RID: 1686 RVA: 0x000166FC File Offset: 0x000148FC
		public BinaryExpressionFingerprint(ExpressionType nodeType, Type type, MethodInfo method)
			: base(nodeType, type)
		{
			this.Method = method;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00016710 File Offset: 0x00014910
		public MethodInfo Method { get; }

		// Token: 0x06000698 RID: 1688 RVA: 0x00016718 File Offset: 0x00014918
		public override bool Equals(object obj)
		{
			BinaryExpressionFingerprint binaryExpressionFingerprint = obj as BinaryExpressionFingerprint;
			return binaryExpressionFingerprint != null && object.Equals(this.Method, binaryExpressionFingerprint.Method) && base.Equals(binaryExpressionFingerprint);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00016758 File Offset: 0x00014958
		internal override void AddToHashCodeCombiner(HashCodeCombiner combiner)
		{
			combiner.AddObject(this.Method);
			base.AddToHashCodeCombiner(combiner);
		}
	}
}
