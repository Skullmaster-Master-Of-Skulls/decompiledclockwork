using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F7 RID: 503
	public class DerSetParser : Asn1SetParser, IAsn1Convertible
	{
		// Token: 0x06000C94 RID: 3220 RVA: 0x00031C70 File Offset: 0x00030C70
		internal DerSetParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00031C8C File Offset: 0x00030C8C
		public IAsn1Convertible ReadObject()
		{
			return this._parser.ReadObject();
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00031CA4 File Offset: 0x00030CA4
		public Asn1Object ToAsn1Object()
		{
			return new DerSet(this._parser.ReadVector(), false);
		}

		// Token: 0x040007D1 RID: 2001
		private readonly Asn1StreamParser _parser;
	}
}
