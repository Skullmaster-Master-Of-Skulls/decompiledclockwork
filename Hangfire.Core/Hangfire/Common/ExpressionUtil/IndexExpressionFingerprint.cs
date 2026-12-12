using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000105 RID: 261
	[ExcludeFromCodeCoverage]
	internal sealed class IndexExpressionFingerprint : ExpressionFingerprint
	{
		// Token: 0x060006E0 RID: 1760 RVA: 0x00017090 File Offset: 0x00015290
		public IndexExpressionFingerprint(ExpressionType nodeType, Type type, PropertyInfo indexer)
			: base(nodeType, type)
		{
			this.Indexer = indexer;
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x000170A4 File Offset: 0x000152A4
		public PropertyInfo Indexer { get; }

		// Token: 0x060006E2 RID: 1762 RVA: 0x000170AC File Offset: 0x000152AC
		public override bool Equals(object obj)
		{
			IndexExpressionFingerprint indexExpressionFingerprint = obj as IndexExpressionFingerprint;
			return indexExpressionFingerprint != null && object.Equals(this.Indexer, indexExpressionFingerprint.Indexer) && base.Equals(indexExpressionFingerprint);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x000170EC File Offset: 0x000152EC
		internal override void AddToHashCodeCombiner(HashCodeCombiner combiner)
		{
			combiner.AddObject(this.Indexer);
			base.AddToHashCodeCombiner(combiner);
		}
	}
}
