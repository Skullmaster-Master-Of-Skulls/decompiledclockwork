using System;
using System.Collections;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.CryptoPro
{
	// Token: 0x0200007D RID: 125
	public sealed class ECGost3410NamedCurves
	{
		// Token: 0x06000367 RID: 871 RVA: 0x0000D680 File Offset: 0x0000C680
		private ECGost3410NamedCurves()
		{
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000D694 File Offset: 0x0000C694
		static ECGost3410NamedCurves()
		{
			BigInteger bigInteger = new BigInteger("115792089237316195423570985008687907853269984665640564039457584007913129639319");
			BigInteger bigInteger2 = new BigInteger("115792089237316195423570985008687907853073762908499243225378155805079068850323");
			FpCurve fpCurve = new FpCurve(bigInteger, new BigInteger("115792089237316195423570985008687907853269984665640564039457584007913129639316"), new BigInteger("166"), bigInteger2, BigInteger.One);
			ECDomainParameters ecdomainParameters = new ECDomainParameters(fpCurve, fpCurve.CreatePoint(new BigInteger("1"), new BigInteger("64033881142927202683649881450433473985931760268884941288852745803908878638612")), bigInteger2);
			ECGost3410NamedCurves.parameters[CryptoProObjectIdentifiers.GostR3410x2001CryptoProA] = ecdomainParameters;
			bigInteger = new BigInteger("115792089237316195423570985008687907853269984665640564039457584007913129639319");
			bigInteger2 = new BigInteger("115792089237316195423570985008687907853073762908499243225378155805079068850323");
			fpCurve = new FpCurve(bigInteger, new BigInteger("115792089237316195423570985008687907853269984665640564039457584007913129639316"), new BigInteger("166"), bigInteger2, BigInteger.One);
			ecdomainParameters = new ECDomainParameters(fpCurve, fpCurve.CreatePoint(new BigInteger("1"), new BigInteger("64033881142927202683649881450433473985931760268884941288852745803908878638612")), bigInteger2);
			ECGost3410NamedCurves.parameters[CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchA] = ecdomainParameters;
			bigInteger = new BigInteger("57896044618658097711785492504343953926634992332820282019728792003956564823193");
			bigInteger2 = new BigInteger("57896044618658097711785492504343953927102133160255826820068844496087732066703");
			fpCurve = new FpCurve(bigInteger, new BigInteger("57896044618658097711785492504343953926634992332820282019728792003956564823190"), new BigInteger("28091019353058090096996979000309560759124368558014865957655842872397301267595"), bigInteger2, BigInteger.One);
			ecdomainParameters = new ECDomainParameters(fpCurve, fpCurve.CreatePoint(new BigInteger("1"), new BigInteger("28792665814854611296992347458380284135028636778229113005756334730996303888124")), bigInteger2);
			ECGost3410NamedCurves.parameters[CryptoProObjectIdentifiers.GostR3410x2001CryptoProB] = ecdomainParameters;
			bigInteger = new BigInteger("70390085352083305199547718019018437841079516630045180471284346843705633502619");
			bigInteger2 = new BigInteger("70390085352083305199547718019018437840920882647164081035322601458352298396601");
			fpCurve = new FpCurve(bigInteger, new BigInteger("70390085352083305199547718019018437841079516630045180471284346843705633502616"), new BigInteger("32858"), bigInteger2, BigInteger.One);
			ecdomainParameters = new ECDomainParameters(fpCurve, fpCurve.CreatePoint(new BigInteger("0"), new BigInteger("29818893917731240733471273240314769927240550812383695689146495261604565990247")), bigInteger2);
			ECGost3410NamedCurves.parameters[CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchB] = ecdomainParameters;
			bigInteger = new BigInteger("70390085352083305199547718019018437841079516630045180471284346843705633502619");
			bigInteger2 = new BigInteger("70390085352083305199547718019018437840920882647164081035322601458352298396601");
			fpCurve = new FpCurve(bigInteger, new BigInteger("70390085352083305199547718019018437841079516630045180471284346843705633502616"), new BigInteger("32858"), bigInteger2, BigInteger.One);
			ecdomainParameters = new ECDomainParameters(fpCurve, fpCurve.CreatePoint(new BigInteger("0"), new BigInteger("29818893917731240733471273240314769927240550812383695689146495261604565990247")), bigInteger2);
			ECGost3410NamedCurves.parameters[CryptoProObjectIdentifiers.GostR3410x2001CryptoProC] = ecdomainParameters;
			ECGost3410NamedCurves.objIds["GostR3410-2001-CryptoPro-A"] = CryptoProObjectIdentifiers.GostR3410x2001CryptoProA;
			ECGost3410NamedCurves.objIds["GostR3410-2001-CryptoPro-B"] = CryptoProObjectIdentifiers.GostR3410x2001CryptoProB;
			ECGost3410NamedCurves.objIds["GostR3410-2001-CryptoPro-C"] = CryptoProObjectIdentifiers.GostR3410x2001CryptoProC;
			ECGost3410NamedCurves.objIds["GostR3410-2001-CryptoPro-XchA"] = CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchA;
			ECGost3410NamedCurves.objIds["GostR3410-2001-CryptoPro-XchB"] = CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchB;
			ECGost3410NamedCurves.names[CryptoProObjectIdentifiers.GostR3410x2001CryptoProA] = "GostR3410-2001-CryptoPro-A";
			ECGost3410NamedCurves.names[CryptoProObjectIdentifiers.GostR3410x2001CryptoProB] = "GostR3410-2001-CryptoPro-B";
			ECGost3410NamedCurves.names[CryptoProObjectIdentifiers.GostR3410x2001CryptoProC] = "GostR3410-2001-CryptoPro-C";
			ECGost3410NamedCurves.names[CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchA] = "GostR3410-2001-CryptoPro-XchA";
			ECGost3410NamedCurves.names[CryptoProObjectIdentifiers.GostR3410x2001CryptoProXchB] = "GostR3410-2001-CryptoPro-XchB";
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000D994 File Offset: 0x0000C994
		public static ECDomainParameters GetByOid(DerObjectIdentifier oid)
		{
			return (ECDomainParameters)ECGost3410NamedCurves.parameters[oid];
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000D9B4 File Offset: 0x0000C9B4
		public static IEnumerable Names
		{
			get
			{
				return new EnumerableProxy(ECGost3410NamedCurves.names.Values);
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000D9D0 File Offset: 0x0000C9D0
		public static ECDomainParameters GetByName(string name)
		{
			DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)ECGost3410NamedCurves.objIds[name];
			if (derObjectIdentifier != null)
			{
				return (ECDomainParameters)ECGost3410NamedCurves.parameters[derObjectIdentifier];
			}
			return null;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000DA04 File Offset: 0x0000CA04
		public static string GetName(DerObjectIdentifier oid)
		{
			return (string)ECGost3410NamedCurves.names[oid];
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000DA24 File Offset: 0x0000CA24
		public static DerObjectIdentifier GetOid(string name)
		{
			return (DerObjectIdentifier)ECGost3410NamedCurves.objIds[name];
		}

		// Token: 0x040001F5 RID: 501
		internal static readonly IDictionary objIds = Platform.CreateHashtable();

		// Token: 0x040001F6 RID: 502
		internal static readonly IDictionary parameters = Platform.CreateHashtable();

		// Token: 0x040001F7 RID: 503
		internal static readonly IDictionary names = Platform.CreateHashtable();
	}
}
