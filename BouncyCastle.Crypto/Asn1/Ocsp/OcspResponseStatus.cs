using System;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D0 RID: 208
	public class OcspResponseStatus : DerEnumerated
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x00015D1C File Offset: 0x00014D1C
		public OcspResponseStatus(int value)
			: base(value)
		{
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00015D30 File Offset: 0x00014D30
		public OcspResponseStatus(DerEnumerated value)
			: base(value.Value.IntValue)
		{
		}

		// Token: 0x04000377 RID: 887
		public const int Successful = 0;

		// Token: 0x04000378 RID: 888
		public const int MalformedRequest = 1;

		// Token: 0x04000379 RID: 889
		public const int InternalError = 2;

		// Token: 0x0400037A RID: 890
		public const int TryLater = 3;

		// Token: 0x0400037B RID: 891
		public const int SignatureRequired = 5;

		// Token: 0x0400037C RID: 892
		public const int Unauthorized = 6;
	}
}
