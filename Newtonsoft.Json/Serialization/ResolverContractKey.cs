using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000068 RID: 104
	internal struct ResolverContractKey : IEquatable<ResolverContractKey>
	{
		// Token: 0x060005DC RID: 1500 RVA: 0x00019194 File Offset: 0x00017394
		public ResolverContractKey(Type resolverType, Type contractType)
		{
			this._resolverType = resolverType;
			this._contractType = contractType;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000191A4 File Offset: 0x000173A4
		public override int GetHashCode()
		{
			return this._resolverType.GetHashCode() ^ this._contractType.GetHashCode();
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x000191BD File Offset: 0x000173BD
		public override bool Equals(object obj)
		{
			return obj is ResolverContractKey && this.Equals((ResolverContractKey)obj);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000191D5 File Offset: 0x000173D5
		public bool Equals(ResolverContractKey other)
		{
			return this._resolverType == other._resolverType && this._contractType == other._contractType;
		}

		// Token: 0x04000201 RID: 513
		private readonly Type _resolverType;

		// Token: 0x04000202 RID: 514
		private readonly Type _contractType;
	}
}
