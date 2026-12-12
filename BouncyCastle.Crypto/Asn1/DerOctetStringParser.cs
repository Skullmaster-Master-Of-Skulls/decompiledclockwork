using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F2 RID: 498
	public class DerOctetStringParser : Asn1OctetStringParser, IAsn1Convertible
	{
		// Token: 0x06000C7A RID: 3194 RVA: 0x00031858 File Offset: 0x00030858
		internal DerOctetStringParser(DefiniteLengthInputStream stream)
		{
			this.stream = stream;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00031874 File Offset: 0x00030874
		public Stream GetOctetStream()
		{
			return this.stream;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00031888 File Offset: 0x00030888
		public Asn1Object ToAsn1Object()
		{
			Asn1Object asn1Object;
			try
			{
				asn1Object = new DerOctetString(this.stream.ToArray());
			}
			catch (IOException ex)
			{
				throw new InvalidOperationException("IOException converting stream to byte array: " + ex.Message, ex);
			}
			return asn1Object;
		}

		// Token: 0x040007CC RID: 1996
		private readonly DefiniteLengthInputStream stream;
	}
}
