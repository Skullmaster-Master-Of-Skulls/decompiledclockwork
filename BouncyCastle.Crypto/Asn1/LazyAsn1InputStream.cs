using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001FF RID: 511
	public class LazyAsn1InputStream : Asn1InputStream
	{
		// Token: 0x06000CD5 RID: 3285 RVA: 0x00032860 File Offset: 0x00031860
		public LazyAsn1InputStream(byte[] input)
			: base(input)
		{
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00032874 File Offset: 0x00031874
		public LazyAsn1InputStream(Stream inputStream)
			: base(inputStream)
		{
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00032888 File Offset: 0x00031888
		internal override DerSequence CreateDerSequence(DefiniteLengthInputStream dIn)
		{
			return new LazyDerSequence(dIn.ToArray());
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x000328A0 File Offset: 0x000318A0
		internal override DerSet CreateDerSet(DefiniteLengthInputStream dIn)
		{
			return new LazyDerSet(dIn.ToArray());
		}
	}
}
