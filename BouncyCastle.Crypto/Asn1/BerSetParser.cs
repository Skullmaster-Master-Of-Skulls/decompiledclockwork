using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001E1 RID: 481
	public class BerSetParser : Asn1SetParser, IAsn1Convertible
	{
		// Token: 0x06000BF6 RID: 3062 RVA: 0x0002FC80 File Offset: 0x0002EC80
		internal BerSetParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0002FC9C File Offset: 0x0002EC9C
		public IAsn1Convertible ReadObject()
		{
			return this._parser.ReadObject();
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0002FCB4 File Offset: 0x0002ECB4
		public Asn1Object ToAsn1Object()
		{
			return new BerSet(this._parser.ReadVector(), false);
		}

		// Token: 0x040007AE RID: 1966
		private readonly Asn1StreamParser _parser;
	}
}
