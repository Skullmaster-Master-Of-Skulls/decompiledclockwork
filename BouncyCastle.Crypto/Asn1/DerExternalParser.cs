using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001EC RID: 492
	public class DerExternalParser : Asn1Encodable
	{
		// Token: 0x06000C46 RID: 3142 RVA: 0x00030D04 File Offset: 0x0002FD04
		public DerExternalParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00030D20 File Offset: 0x0002FD20
		public IAsn1Convertible ReadObject()
		{
			return this._parser.ReadObject();
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00030D38 File Offset: 0x0002FD38
		public override Asn1Object ToAsn1Object()
		{
			return new DerExternal(this._parser.ReadVector());
		}

		// Token: 0x040007C4 RID: 1988
		private readonly Asn1StreamParser _parser;
	}
}
