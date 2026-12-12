using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Utilities
{
	// Token: 0x02000139 RID: 313
	public sealed class Dump
	{
		// Token: 0x0600078A RID: 1930 RVA: 0x0001F0A8 File Offset: 0x0001E0A8
		private Dump()
		{
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0001F0BC File Offset: 0x0001E0BC
		public static void Main(string[] args)
		{
			FileStream fileStream = File.OpenRead(args[0]);
			Asn1InputStream asn1InputStream = new Asn1InputStream(fileStream);
			Asn1Object asn1Object;
			while ((asn1Object = asn1InputStream.ReadObject()) != null)
			{
				Console.WriteLine(Asn1Dump.DumpAsString(asn1Object));
			}
			Platform.Dispose(asn1InputStream);
		}
	}
}
