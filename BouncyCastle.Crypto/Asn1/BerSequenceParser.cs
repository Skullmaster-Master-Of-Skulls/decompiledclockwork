using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001DD RID: 477
	public class BerSequenceParser : Asn1SequenceParser, IAsn1Convertible
	{
		// Token: 0x06000BE0 RID: 3040 RVA: 0x0002F8B8 File Offset: 0x0002E8B8
		internal BerSequenceParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0002F8D4 File Offset: 0x0002E8D4
		public IAsn1Convertible ReadObject()
		{
			return this._parser.ReadObject();
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0002F8EC File Offset: 0x0002E8EC
		public Asn1Object ToAsn1Object()
		{
			return new BerSequence(this._parser.ReadVector());
		}

		// Token: 0x040007AB RID: 1963
		private readonly Asn1StreamParser _parser;
	}
}
