using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x020000FF RID: 255
	[ExcludeFromCodeCoverage]
	internal abstract class ExpressionFingerprint
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x00016814 File Offset: 0x00014A14
		protected ExpressionFingerprint(ExpressionType nodeType, Type type)
		{
			this.NodeType = nodeType;
			this.Type = type;
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0001682C File Offset: 0x00014A2C
		public ExpressionType NodeType { get; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00016834 File Offset: 0x00014A34
		public Type Type { get; }

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001683C File Offset: 0x00014A3C
		internal virtual void AddToHashCodeCombiner(HashCodeCombiner combiner)
		{
			combiner.AddInt32((int)this.NodeType);
			combiner.AddObject(this.Type);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00016868 File Offset: 0x00014A68
		protected bool Equals(ExpressionFingerprint other)
		{
			return other != null && this.NodeType == other.NodeType && this.Type == other.Type;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00016894 File Offset: 0x00014A94
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ExpressionFingerprint);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x000168A4 File Offset: 0x00014AA4
		public override int GetHashCode()
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			this.AddToHashCodeCombiner(hashCodeCombiner);
			return hashCodeCombiner.CombinedHash;
		}
	}
}
