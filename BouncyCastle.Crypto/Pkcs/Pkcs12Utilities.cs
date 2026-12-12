using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005CF RID: 1487
	public class Pkcs12Utilities
	{
		// Token: 0x06002EBC RID: 11964 RVA: 0x000F7850 File Offset: 0x000F6850
		public static byte[] ConvertToDefiniteLength(byte[] berPkcs12File)
		{
			Pfx pfx = new Pfx(Asn1Sequence.GetInstance(Asn1Object.FromByteArray(berPkcs12File)));
			return pfx.GetEncoded("DER");
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x000F787C File Offset: 0x000F687C
		public static byte[] ConvertToDefiniteLength(byte[] berPkcs12File, char[] passwd)
		{
			Pfx pfx = new Pfx(Asn1Sequence.GetInstance(Asn1Object.FromByteArray(berPkcs12File)));
			ContentInfo contentInfo = pfx.AuthSafe;
			Asn1OctetString instance = Asn1OctetString.GetInstance(contentInfo.Content);
			Asn1Object asn1Object = Asn1Object.FromByteArray(instance.GetOctets());
			contentInfo = new ContentInfo(contentInfo.ContentType, new DerOctetString(asn1Object.GetEncoded("DER")));
			MacData macData = pfx.MacData;
			try
			{
				int intValue = macData.IterationCount.IntValue;
				byte[] octets = Asn1OctetString.GetInstance(contentInfo.Content).GetOctets();
				byte[] array = Pkcs12Store.CalculatePbeMac(macData.Mac.AlgorithmID.Algorithm, macData.GetSalt(), intValue, passwd, false, octets);
				AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(macData.Mac.AlgorithmID.Algorithm, DerNull.Instance);
				DigestInfo digestInfo = new DigestInfo(algorithmIdentifier, array);
				macData = new MacData(digestInfo, macData.GetSalt(), intValue);
			}
			catch (Exception ex)
			{
				throw new IOException("error constructing MAC: " + ex.ToString());
			}
			pfx = new Pfx(contentInfo, macData);
			return pfx.GetEncoded("DER");
		}
	}
}
