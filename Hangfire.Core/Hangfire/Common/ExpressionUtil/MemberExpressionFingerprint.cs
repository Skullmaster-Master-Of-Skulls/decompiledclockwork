using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000107 RID: 263
	[ExcludeFromCodeCoverage]
	internal sealed class MemberExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x060006E6 RID: 1766 RVA: 0x00017138 File Offset: 0x00015338
		public MemberExpressionFingerprint(ExpressionType nodeType, Type type, MemberInfo member)
			: base(nodeType, type)
		{
			this.Member = member;
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x0001714C File Offset: 0x0001534C
		public MemberInfo Member { get; }

		// Token: 0x060006E8 RID: 1768 RVA: 0x00017154 File Offset: 0x00015354
		public override bool Equals(object obj)
		{
			MemberExpressionFingerprint memberExpressionFingerprint = obj as MemberExpressionFingerprint;
			return memberExpressionFingerprint != null && object.Equals(this.Member, memberExpressionFingerprint.Member) && base.Equals(memberExpressionFingerprint);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00017194 File Offset: 0x00015394
		internal override void AddToHashCodeCombiner(HashCodeCombiner combiner)
		{
			combiner.AddObject(this.Member);
			base.AddToHashCodeCombiner(combiner);
		}
	}
}
