using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001D8 RID: 472
	public class BerOctetStringParser : Asn1OctetStringParser, IAsn1Convertible
	{
		// Token: 0x06000BCB RID: 3019 RVA: 0x0002F4CC File Offset: 0x0002E4CC
		internal BerOctetStringParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0002F4E8 File Offset: 0x0002E4E8
		public Stream GetOctetStream()
		{
			return new ConstructedOctetStream(this._parser);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0002F500 File Offset: 0x0002E500
		public Asn1Object ToAsn1Object()
		{
			Asn1Object asn1Object;
			try
			{
				asn1Object = new BerOctetString(Streams.ReadAll(this.GetOctetStream()));
			}
			catch (IOException ex)
			{
				throw new Asn1ParsingException("IOException converting stream to byte array: " + ex.Message, ex);
			}
			return asn1Object;
		}

		// Token: 0x040007A8 RID: 1960
		private readonly Asn1StreamParser _parser;
	}
}
