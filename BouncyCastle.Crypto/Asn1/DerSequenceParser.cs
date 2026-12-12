using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F5 RID: 501
	public class DerSequenceParser : Asn1SequenceParser, IAsn1Convertible
	{
		// Token: 0x06000C8C RID: 3212 RVA: 0x00031B84 File Offset: 0x00030B84
		internal DerSequenceParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00031BA0 File Offset: 0x00030BA0
		public IAsn1Convertible ReadObject()
		{
			return this._parser.ReadObject();
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00031BB8 File Offset: 0x00030BB8
		public Asn1Object ToAsn1Object()
		{
			return new DerSequence(this._parser.ReadVector());
		}

		// Token: 0x040007CF RID: 1999
		private readonly Asn1StreamParser _parser;
	}
}
