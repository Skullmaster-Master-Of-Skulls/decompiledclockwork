using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000100 RID: 256
	[ExcludeFromCodeCoverage]
	internal sealed class ExpressionFingerprintChain : IEquatable<ExpressionFingerprintChain>
	{
		// Token: 0x060006A8 RID: 1704 RVA: 0x000168C8 File Offset: 0x00014AC8
		public bool Equals(ExpressionFingerprintChain other)
		{
			if (this.Elements.Count != ((other != null) ? new int?(other.Elements.Count) : null))
			{
				return false;
			}
			for (int i = 0; i < this.Elements.Count; i++)
			{
				if (!object.Equals(this.Elements[i], other.Elements[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001696C File Offset: 0x00014B6C
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ExpressionFingerprintChain);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0001697C File Offset: 0x00014B7C
		public override int GetHashCode()
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			this.Elements.ForEach(new Action<ExpressionFingerprint>(hashCodeCombiner.AddFingerprint));
			return hashCodeCombiner.CombinedHash;
		}

		// Token: 0x04000218 RID: 536
		public readonly List<ExpressionFingerprint> Elements = new List<ExpressionFingerprint>();
	}
}
