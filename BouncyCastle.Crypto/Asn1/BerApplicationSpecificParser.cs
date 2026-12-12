using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001CE RID: 462
	public class BerApplicationSpecificParser : IAsn1ApplicationSpecificParser, IAsn1Convertible
	{
		// Token: 0x06000B8A RID: 2954 RVA: 0x0002EB04 File Offset: 0x0002DB04
		internal BerApplicationSpecificParser(int tag, Asn1StreamParser parser)
		{
			this.tag = tag;
			this.parser = parser;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0002EB28 File Offset: 0x0002DB28
		public IAsn1Convertible ReadObject()
		{
			return this.parser.ReadObject();
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0002EB40 File Offset: 0x0002DB40
		public Asn1Object ToAsn1Object()
		{
			return new BerApplicationSpecific(this.tag, this.parser.ReadVector());
		}

		// Token: 0x04000799 RID: 1945
		private readonly int tag;

		// Token: 0x0400079A RID: 1946
		private readonly Asn1StreamParser parser;
	}
}
