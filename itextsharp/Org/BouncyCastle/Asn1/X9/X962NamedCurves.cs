using System;
using System.Collections;
using System.Globalization;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Asn1.X9
{
	/// table of the current named curves defined in X.962 EC-DSA.
	// Token: 0x020003E7 RID: 999
	public sealed class X962NamedCurves
	{
		// Token: 0x060022AC RID: 8876 RVA: 0x000D6C6E File Offset: 0x000D5C6E
		private X962NamedCurves()
		{
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x000D6C76 File Offset: 0x000D5C76
		private static void DefineCurve(string name, DerObjectIdentifier oid, X9ECParametersHolder holder)
		{
			X962NamedCurves.objIds.Add(name, oid);
			X962NamedCurves.names.Add(oid, name);
			X962NamedCurves.curves.Add(oid, holder);
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x000D6C9C File Offset: 0x000D5C9C
		static X962NamedCurves()
		{
			X962NamedCurves.DefineCurve("prime192v1", X9ObjectIdentifiers.Prime192v1, X962NamedCurves.Prime192v1Holder.Instance);
			X962NamedCurves.DefineCurve("prime192v2", X9ObjectIdentifiers.Prime192v2, X962NamedCurves.Prime192v2Holder.Instance);
			X962NamedCurves.DefineCurve("prime192v3", X9ObjectIdentifiers.Prime192v3, X962NamedCurves.Prime192v3Holder.Instance);
			X962NamedCurves.DefineCurve("prime239v1", X9ObjectIdentifiers.Prime239v1, X962NamedCurves.Prime239v1Holder.Instance);
			X962NamedCurves.DefineCurve("prime239v2", X9ObjectIdentifiers.Prime239v2, X962NamedCurves.Prime239v2Holder.Instance);
			X962NamedCurves.DefineCurve("prime239v3", X9ObjectIdentifiers.Prime239v3, X962NamedCurves.Prime239v3Holder.Instance);
			X962NamedCurves.DefineCurve("prime256v1", X9ObjectIdentifiers.Prime256v1, X962NamedCurves.Prime256v1Holder.Instance);
			X962NamedCurves.DefineCurve("c2pnb163v1", X9ObjectIdentifiers.C2Pnb163v1, X962NamedCurves.C2pnb163v1Holder.Instance);
			X962NamedCurves.DefineCurve("c2pnb163v2", X9ObjectIdentifiers.C2Pnb163v2, X962NamedCurves.C2pnb163v2Holder.Instance);
			X962NamedCurves.DefineCurve("c2pnb163v3", X9ObjectIdentifiers.C2Pnb163v3, X962NamedCurves.C2pnb163v3Holder.Instance);
			X962NamedCurves.DefineCurve("c2pnb176w1", X9ObjectIdentifiers.C2Pnb176w1, X962NamedCurves.C2pnb176w1Holder.Instance);
			X962NamedCurves.DefineCurve("c2tnb191v1", X9ObjectIdentifiers.C2Tnb191v1, X962NamedCurves.C2tnb191v1Holder.Instance);
			X962NamedCurves.DefineCurve("c2tnb191v2", X9ObjectIdentifiers.C2Tnb191v2, X962NamedCurves.C2tnb191v2Holder.Instance);
			X962NamedCurves.DefineCurve("c2tnb191v3", X9ObjectIdentifiers.C2Tnb191v3, X962NamedCurves.C2tnb191v3Holder.Instance);
			X962NamedCurves.DefineCurve("c2pnb208w1", X9ObjectIdentifiers.C2Pnb208w1, X962NamedCurves.C2pnb208w1Holder.Instance);
			X962NamedCurves.DefineCurve("c2tnb239v1", X9ObjectIdentifiers.C2Tnb239v1, X962NamedCurves.C2tnb239v1Holder.Instance);
			X962NamedCurves.DefineCurve("c2tnb239v2", X9ObjectIdentifiers.C2Tnb239v2, X962NamedCurves.C2tnb239v2Holder.Instance);
			X962NamedCurves.DefineCurve("c2tnb239v3", X9ObjectIdentifiers.C2Tnb239v3, X962NamedCurves.C2tnb239v3Holder.Instance);
			X962NamedCurves.DefineCurve("c2pnb272w1", X9ObjectIdentifiers.C2Pnb272w1, X962NamedCurves.C2pnb272w1Holder.Instance);
			X962NamedCurves.DefineCurve("c2pnb304w1", X9ObjectIdentifiers.C2Pnb304w1, X962NamedCurves.C2pnb304w1Holder.Instance);
			X962NamedCurves.DefineCurve("c2tnb359v1", X9ObjectIdentifiers.C2Tnb359v1, X962NamedCurves.C2tnb359v1Holder.Instance);
			X962NamedCurves.DefineCurve("c2pnb368w1", X9ObjectIdentifiers.C2Pnb368w1, X962NamedCurves.C2pnb368w1Holder.Instance);
			X962NamedCurves.DefineCurve("c2tnb431r1", X9ObjectIdentifiers.C2Tnb431r1, X962NamedCurves.C2tnb431r1Holder.Instance);
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x000D6E94 File Offset: 0x000D5E94
		public static X9ECParameters GetByName(string name)
		{
			DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)X962NamedCurves.objIds[name.ToLower(CultureInfo.InvariantCulture)];
			if (derObjectIdentifier != null)
			{
				return X962NamedCurves.GetByOid(derObjectIdentifier);
			}
			return null;
		}

		/// return the X9ECParameters object for the named curve represented by
		/// the passed in object identifier. Null if the curve isn't present.
		///
		/// @param oid an object identifier representing a named curve, if present.
		// Token: 0x060022B0 RID: 8880 RVA: 0x000D6EC8 File Offset: 0x000D5EC8
		public static X9ECParameters GetByOid(DerObjectIdentifier oid)
		{
			X9ECParametersHolder x9ECParametersHolder = (X9ECParametersHolder)X962NamedCurves.curves[oid];
			if (x9ECParametersHolder != null)
			{
				return x9ECParametersHolder.Parameters;
			}
			return null;
		}

		/// return the object identifier signified by the passed in name. Null
		/// if there is no object identifier associated with name.
		///
		/// @return the object identifier associated with name, if present.
		// Token: 0x060022B1 RID: 8881 RVA: 0x000D6EF1 File Offset: 0x000D5EF1
		public static DerObjectIdentifier GetOid(string name)
		{
			return (DerObjectIdentifier)X962NamedCurves.objIds[name.ToLower(CultureInfo.InvariantCulture)];
		}

		/// return the named curve name represented by the given object identifier.
		// Token: 0x060022B2 RID: 8882 RVA: 0x000D6F0D File Offset: 0x000D5F0D
		public static string GetName(DerObjectIdentifier oid)
		{
			return (string)X962NamedCurves.names[oid];
		}

		/// returns an enumeration containing the name strings for curves
		/// contained in this structure.
		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060022B3 RID: 8883 RVA: 0x000D6F1F File Offset: 0x000D5F1F
		public static IEnumerable Names
		{
			get
			{
				return new EnumerableProxy(X962NamedCurves.objIds.Keys);
			}
		}

		// Token: 0x040017B8 RID: 6072
		private static readonly Hashtable objIds = new Hashtable();

		// Token: 0x040017B9 RID: 6073
		private static readonly Hashtable curves = new Hashtable();

		// Token: 0x040017BA RID: 6074
		private static readonly Hashtable names = new Hashtable();

		// Token: 0x020003E8 RID: 1000
		internal class Prime192v1Holder : X9ECParametersHolder
		{
			// Token: 0x060022B4 RID: 8884 RVA: 0x000D6F30 File Offset: 0x000D5F30
			private Prime192v1Holder()
			{
			}

			// Token: 0x060022B5 RID: 8885 RVA: 0x000D6F38 File Offset: 0x000D5F38
			protected override X9ECParameters CreateParameters()
			{
				ECCurve eccurve = new FpCurve(new BigInteger("6277101735386680763835789423207666416083908700390324961279"), new BigInteger("fffffffffffffffffffffffffffffffefffffffffffffffc", 16), new BigInteger("64210519e59c80e70fa7e9ab72243049feb8deecc146b9b1", 16));
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("03188da80eb03090f67cbf20eb43a18800f4ff0afd82ff1012")), new BigInteger("ffffffffffffffffffffffff99def836146bc9b1b4d22831", 16), BigInteger.One, Hex.Decode("3045AE6FC8422f64ED579528D38120EAE12196D5"));
			}

			// Token: 0x040017BB RID: 6075
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.Prime192v1Holder();
		}

		// Token: 0x020003E9 RID: 1001
		internal class Prime192v2Holder : X9ECParametersHolder
		{
			// Token: 0x060022B7 RID: 8887 RVA: 0x000D6FAA File Offset: 0x000D5FAA
			private Prime192v2Holder()
			{
			}

			// Token: 0x060022B8 RID: 8888 RVA: 0x000D6FB4 File Offset: 0x000D5FB4
			protected override X9ECParameters CreateParameters()
			{
				ECCurve eccurve = new FpCurve(new BigInteger("6277101735386680763835789423207666416083908700390324961279"), new BigInteger("fffffffffffffffffffffffffffffffefffffffffffffffc", 16), new BigInteger("cc22d6dfb95c6b25e49c0d6364a4e5980c393aa21668d953", 16));
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("03eea2bae7e1497842f2de7769cfe9c989c072ad696f48034a")), new BigInteger("fffffffffffffffffffffffe5fb1a724dc80418648d8dd31", 16), BigInteger.One, Hex.Decode("31a92ee2029fd10d901b113e990710f0d21ac6b6"));
			}

			// Token: 0x040017BC RID: 6076
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.Prime192v2Holder();
		}

		// Token: 0x020003EA RID: 1002
		internal class Prime192v3Holder : X9ECParametersHolder
		{
			// Token: 0x060022BA RID: 8890 RVA: 0x000D7026 File Offset: 0x000D6026
			private Prime192v3Holder()
			{
			}

			// Token: 0x060022BB RID: 8891 RVA: 0x000D7030 File Offset: 0x000D6030
			protected override X9ECParameters CreateParameters()
			{
				ECCurve eccurve = new FpCurve(new BigInteger("6277101735386680763835789423207666416083908700390324961279"), new BigInteger("fffffffffffffffffffffffffffffffefffffffffffffffc", 16), new BigInteger("22123dc2395a05caa7423daeccc94760a7d462256bd56916", 16));
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("027d29778100c65a1da1783716588dce2b8b4aee8e228f1896")), new BigInteger("ffffffffffffffffffffffff7a62d031c83f4294f640ec13", 16), BigInteger.One, Hex.Decode("c469684435deb378c4b65ca9591e2a5763059a2e"));
			}

			// Token: 0x040017BD RID: 6077
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.Prime192v3Holder();
		}

		// Token: 0x020003EB RID: 1003
		internal class Prime239v1Holder : X9ECParametersHolder
		{
			// Token: 0x060022BD RID: 8893 RVA: 0x000D70A2 File Offset: 0x000D60A2
			private Prime239v1Holder()
			{
			}

			// Token: 0x060022BE RID: 8894 RVA: 0x000D70AC File Offset: 0x000D60AC
			protected override X9ECParameters CreateParameters()
			{
				ECCurve eccurve = new FpCurve(new BigInteger("883423532389192164791648750360308885314476597252960362792450860609699839"), new BigInteger("7fffffffffffffffffffffff7fffffffffff8000000000007ffffffffffc", 16), new BigInteger("6b016c3bdcf18941d0d654921475ca71a9db2fb27d1d37796185c2942c0a", 16));
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("020ffa963cdca8816ccc33b8642bedf905c3d358573d3f27fbbd3b3cb9aaaf")), new BigInteger("7fffffffffffffffffffffff7fffff9e5e9a9f5d9071fbd1522688909d0b", 16), BigInteger.One, Hex.Decode("e43bb460f0b80cc0c0b075798e948060f8321b7d"));
			}

			// Token: 0x040017BE RID: 6078
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.Prime239v1Holder();
		}

		// Token: 0x020003EC RID: 1004
		internal class Prime239v2Holder : X9ECParametersHolder
		{
			// Token: 0x060022C0 RID: 8896 RVA: 0x000D711E File Offset: 0x000D611E
			private Prime239v2Holder()
			{
			}

			// Token: 0x060022C1 RID: 8897 RVA: 0x000D7128 File Offset: 0x000D6128
			protected override X9ECParameters CreateParameters()
			{
				ECCurve eccurve = new FpCurve(new BigInteger("883423532389192164791648750360308885314476597252960362792450860609699839"), new BigInteger("7fffffffffffffffffffffff7fffffffffff8000000000007ffffffffffc", 16), new BigInteger("617fab6832576cbbfed50d99f0249c3fee58b94ba0038c7ae84c8c832f2c", 16));
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("0238af09d98727705120c921bb5e9e26296a3cdcf2f35757a0eafd87b830e7")), new BigInteger("7fffffffffffffffffffffff800000cfa7e8594377d414c03821bc582063", 16), BigInteger.One, Hex.Decode("e8b4011604095303ca3b8099982be09fcb9ae616"));
			}

			// Token: 0x040017BF RID: 6079
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.Prime239v2Holder();
		}

		// Token: 0x020003ED RID: 1005
		internal class Prime239v3Holder : X9ECParametersHolder
		{
			// Token: 0x060022C3 RID: 8899 RVA: 0x000D719A File Offset: 0x000D619A
			private Prime239v3Holder()
			{
			}

			// Token: 0x060022C4 RID: 8900 RVA: 0x000D71A4 File Offset: 0x000D61A4
			protected override X9ECParameters CreateParameters()
			{
				ECCurve eccurve = new FpCurve(new BigInteger("883423532389192164791648750360308885314476597252960362792450860609699839"), new BigInteger("7fffffffffffffffffffffff7fffffffffff8000000000007ffffffffffc", 16), new BigInteger("255705fa2a306654b1f4cb03d6a750a30c250102d4988717d9ba15ab6d3e", 16));
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("036768ae8e18bb92cfcf005c949aa2c6d94853d0e660bbf854b1c9505fe95a")), new BigInteger("7fffffffffffffffffffffff7fffff975deb41b3a6057c3c432146526551", 16), BigInteger.One, Hex.Decode("7d7374168ffe3471b60a857686a19475d3bfa2ff"));
			}

			// Token: 0x040017C0 RID: 6080
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.Prime239v3Holder();
		}

		// Token: 0x020003EE RID: 1006
		internal class Prime256v1Holder : X9ECParametersHolder
		{
			// Token: 0x060022C6 RID: 8902 RVA: 0x000D7216 File Offset: 0x000D6216
			private Prime256v1Holder()
			{
			}

			// Token: 0x060022C7 RID: 8903 RVA: 0x000D7220 File Offset: 0x000D6220
			protected override X9ECParameters CreateParameters()
			{
				ECCurve eccurve = new FpCurve(new BigInteger("115792089210356248762697446949407573530086143415290314195533631308867097853951"), new BigInteger("ffffffff00000001000000000000000000000000fffffffffffffffffffffffc", 16), new BigInteger("5ac635d8aa3a93e7b3ebbd55769886bc651d06b0cc53b0f63bce3c3e27d2604b", 16));
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("036b17d1f2e12c4247f8bce6e563a440f277037d812deb33a0f4a13945d898c296")), new BigInteger("ffffffff00000000ffffffffffffffffbce6faada7179e84f3b9cac2fc632551", 16), BigInteger.One, Hex.Decode("c49d360886e704936a6678e1139d26b7819f7e90"));
			}

			// Token: 0x040017C1 RID: 6081
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.Prime256v1Holder();
		}

		// Token: 0x020003EF RID: 1007
		internal class C2pnb163v1Holder : X9ECParametersHolder
		{
			// Token: 0x060022C9 RID: 8905 RVA: 0x000D7292 File Offset: 0x000D6292
			private C2pnb163v1Holder()
			{
			}

			// Token: 0x060022CA RID: 8906 RVA: 0x000D729C File Offset: 0x000D629C
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("0400000000000000000001E60FC8821CC74DAEAFC1", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(2L);
				ECCurve eccurve = new F2mCurve(163, 1, 2, 8, new BigInteger("072546B5435234A422E0789675F432C89435DE5242", 16), new BigInteger("00C9517D06D5240D3CFF38C74B20B6CD4D6F9DD4D9", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("0307AF69989546103D79329FCC3D74880F33BBE803CB")), bigInteger, bigInteger2, Hex.Decode("D2COFB15760860DEF1EEF4D696E6768756151754"));
			}

			// Token: 0x040017C2 RID: 6082
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2pnb163v1Holder();
		}

		// Token: 0x020003F0 RID: 1008
		internal class C2pnb163v2Holder : X9ECParametersHolder
		{
			// Token: 0x060022CC RID: 8908 RVA: 0x000D7314 File Offset: 0x000D6314
			private C2pnb163v2Holder()
			{
			}

			// Token: 0x060022CD RID: 8909 RVA: 0x000D731C File Offset: 0x000D631C
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("03FFFFFFFFFFFFFFFFFFFDF64DE1151ADBB78F10A7", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(2L);
				ECCurve eccurve = new F2mCurve(163, 1, 2, 8, new BigInteger("0108B39E77C4B108BED981ED0E890E117C511CF072", 16), new BigInteger("0667ACEB38AF4E488C407433FFAE4F1C811638DF20", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("030024266E4EB5106D0A964D92C4860E2671DB9B6CC5")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017C3 RID: 6083
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2pnb163v2Holder();
		}

		// Token: 0x020003F1 RID: 1009
		internal class C2pnb163v3Holder : X9ECParametersHolder
		{
			// Token: 0x060022CF RID: 8911 RVA: 0x000D738B File Offset: 0x000D638B
			private C2pnb163v3Holder()
			{
			}

			// Token: 0x060022D0 RID: 8912 RVA: 0x000D7394 File Offset: 0x000D6394
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("03FFFFFFFFFFFFFFFFFFFE1AEE140F110AFF961309", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(2L);
				ECCurve eccurve = new F2mCurve(163, 1, 2, 8, new BigInteger("07A526C63D3E25A256A007699F5447E32AE456B50E", 16), new BigInteger("03F7061798EB99E238FD6F1BF95B48FEEB4854252B", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("0202F9F87B7C574D0BDECF8A22E6524775F98CDEBDCB")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017C4 RID: 6084
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2pnb163v3Holder();
		}

		// Token: 0x020003F2 RID: 1010
		internal class C2pnb176w1Holder : X9ECParametersHolder
		{
			// Token: 0x060022D2 RID: 8914 RVA: 0x000D7403 File Offset: 0x000D6403
			private C2pnb176w1Holder()
			{
			}

			// Token: 0x060022D3 RID: 8915 RVA: 0x000D740C File Offset: 0x000D640C
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("010092537397ECA4F6145799D62B0A19CE06FE26AD", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(65390L);
				ECCurve eccurve = new F2mCurve(176, 1, 2, 43, new BigInteger("00E4E6DB2995065C407D9D39B8D0967B96704BA8E9C90B", 16), new BigInteger("005DDA470ABE6414DE8EC133AE28E9BBD7FCEC0AE0FFF2", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("038D16C2866798B600F9F08BB4A8E860F3298CE04A5798")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017C5 RID: 6085
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2pnb176w1Holder();
		}

		// Token: 0x020003F3 RID: 1011
		internal class C2tnb191v1Holder : X9ECParametersHolder
		{
			// Token: 0x060022D5 RID: 8917 RVA: 0x000D7480 File Offset: 0x000D6480
			private C2tnb191v1Holder()
			{
			}

			// Token: 0x060022D6 RID: 8918 RVA: 0x000D7488 File Offset: 0x000D6488
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("40000000000000000000000004A20E90C39067C893BBB9A5", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(2L);
				ECCurve eccurve = new F2mCurve(191, 9, new BigInteger("2866537B676752636A68F56554E12640276B649EF7526267", 16), new BigInteger("2E45EF571F00786F67B0081B9495A3D95462F5DE0AA185EC", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("0236B3DAF8A23206F9C4F299D7B21A9C369137F2C84AE1AA0D")), bigInteger, bigInteger2, Hex.Decode("4E13CA542744D696E67687561517552F279A8C84"));
			}

			// Token: 0x040017C6 RID: 6086
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2tnb191v1Holder();
		}

		// Token: 0x020003F4 RID: 1012
		internal class C2tnb191v2Holder : X9ECParametersHolder
		{
			// Token: 0x060022D8 RID: 8920 RVA: 0x000D74FF File Offset: 0x000D64FF
			private C2tnb191v2Holder()
			{
			}

			// Token: 0x060022D9 RID: 8921 RVA: 0x000D7508 File Offset: 0x000D6508
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("20000000000000000000000050508CB89F652824E06B8173", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(4L);
				ECCurve eccurve = new F2mCurve(191, 9, new BigInteger("401028774D7777C7B7666D1366EA432071274F89FF01E718", 16), new BigInteger("0620048D28BCBD03B6249C99182B7C8CD19700C362C46A01", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("023809B2B7CC1B28CC5A87926AAD83FD28789E81E2C9E3BF10")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017C7 RID: 6087
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2tnb191v2Holder();
		}

		// Token: 0x020003F5 RID: 1013
		internal class C2tnb191v3Holder : X9ECParametersHolder
		{
			// Token: 0x060022DB RID: 8923 RVA: 0x000D7576 File Offset: 0x000D6576
			private C2tnb191v3Holder()
			{
			}

			// Token: 0x060022DC RID: 8924 RVA: 0x000D7580 File Offset: 0x000D6580
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("155555555555555555555555610C0B196812BFB6288A3EA3", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(6L);
				ECCurve eccurve = new F2mCurve(191, 9, new BigInteger("6C01074756099122221056911C77D77E77A777E7E7E77FCB", 16), new BigInteger("71FE1AF926CF847989EFEF8DB459F66394D90F32AD3F15E8", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("03375D4CE24FDE434489DE8746E71786015009E66E38A926DD")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017C8 RID: 6088
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2tnb191v3Holder();
		}

		// Token: 0x020003F6 RID: 1014
		internal class C2pnb208w1Holder : X9ECParametersHolder
		{
			// Token: 0x060022DE RID: 8926 RVA: 0x000D75EE File Offset: 0x000D65EE
			private C2pnb208w1Holder()
			{
			}

			// Token: 0x060022DF RID: 8927 RVA: 0x000D75F8 File Offset: 0x000D65F8
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("0101BAF95C9723C57B6C21DA2EFF2D5ED588BDD5717E212F9D", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(65096L);
				ECCurve eccurve = new F2mCurve(208, 1, 2, 83, new BigInteger("0", 16), new BigInteger("00C8619ED45A62E6212E1160349E2BFA844439FAFC2A3FD1638F9E", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("0289FDFBE4ABE193DF9559ECF07AC0CE78554E2784EB8C1ED1A57A")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017C9 RID: 6089
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2pnb208w1Holder();
		}

		// Token: 0x020003F7 RID: 1015
		internal class C2tnb239v1Holder : X9ECParametersHolder
		{
			// Token: 0x060022E1 RID: 8929 RVA: 0x000D766C File Offset: 0x000D666C
			private C2tnb239v1Holder()
			{
			}

			// Token: 0x060022E2 RID: 8930 RVA: 0x000D7674 File Offset: 0x000D6674
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("2000000000000000000000000000000F4D42FFE1492A4993F1CAD666E447", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(4L);
				ECCurve eccurve = new F2mCurve(239, 36, new BigInteger("32010857077C5431123A46B808906756F543423E8D27877578125778AC76", 16), new BigInteger("790408F2EEDAF392B012EDEFB3392F30F4327C0CA3F31FC383C422AA8C16", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("0257927098FA932E7C0A96D3FD5B706EF7E5F5C156E16B7E7C86038552E91D")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017CA RID: 6090
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2tnb239v1Holder();
		}

		// Token: 0x020003F8 RID: 1016
		internal class C2tnb239v2Holder : X9ECParametersHolder
		{
			// Token: 0x060022E4 RID: 8932 RVA: 0x000D76E2 File Offset: 0x000D66E2
			private C2tnb239v2Holder()
			{
			}

			// Token: 0x060022E5 RID: 8933 RVA: 0x000D76EC File Offset: 0x000D66EC
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("1555555555555555555555555555553C6F2885259C31E3FCDF154624522D", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(6L);
				ECCurve eccurve = new F2mCurve(239, 36, new BigInteger("4230017757A767FAE42398569B746325D45313AF0766266479B75654E65F", 16), new BigInteger("5037EA654196CFF0CD82B2C14A2FCF2E3FF8775285B545722F03EACDB74B", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("0228F9D04E900069C8DC47A08534FE76D2B900B7D7EF31F5709F200C4CA205")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017CB RID: 6091
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2tnb239v2Holder();
		}

		// Token: 0x020003F9 RID: 1017
		internal class C2tnb239v3Holder : X9ECParametersHolder
		{
			// Token: 0x060022E7 RID: 8935 RVA: 0x000D775A File Offset: 0x000D675A
			private C2tnb239v3Holder()
			{
			}

			// Token: 0x060022E8 RID: 8936 RVA: 0x000D7764 File Offset: 0x000D6764
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("0CCCCCCCCCCCCCCCCCCCCCCCCCCCCCAC4912D2D9DF903EF9888B8A0E4CFF", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(10L);
				ECCurve eccurve = new F2mCurve(239, 36, new BigInteger("01238774666A67766D6676F778E676B66999176666E687666D8766C66A9F", 16), new BigInteger("6A941977BA9F6A435199ACFC51067ED587F519C5ECB541B8E44111DE1D40", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("0370F6E9D04D289C4E89913CE3530BFDE903977D42B146D539BF1BDE4E9C92")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017CC RID: 6092
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2tnb239v3Holder();
		}

		// Token: 0x020003FA RID: 1018
		internal class C2pnb272w1Holder : X9ECParametersHolder
		{
			// Token: 0x060022EA RID: 8938 RVA: 0x000D77D3 File Offset: 0x000D67D3
			private C2pnb272w1Holder()
			{
			}

			// Token: 0x060022EB RID: 8939 RVA: 0x000D77DC File Offset: 0x000D67DC
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("0100FAF51354E0E39E4892DF6E319C72C8161603FA45AA7B998A167B8F1E629521", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(65286L);
				ECCurve eccurve = new F2mCurve(272, 1, 3, 56, new BigInteger("0091A091F03B5FBA4AB2CCF49C4EDD220FB028712D42BE752B2C40094DBACDB586FB20", 16), new BigInteger("7167EFC92BB2E3CE7C8AAAFF34E12A9C557003D7C73A6FAF003F99F6CC8482E540F7", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("026108BABB2CEEBCF787058A056CBE0CFE622D7723A289E08A07AE13EF0D10D171DD8D")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017CD RID: 6093
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2pnb272w1Holder();
		}

		// Token: 0x020003FB RID: 1019
		internal class C2pnb304w1Holder : X9ECParametersHolder
		{
			// Token: 0x060022ED RID: 8941 RVA: 0x000D7850 File Offset: 0x000D6850
			private C2pnb304w1Holder()
			{
			}

			// Token: 0x060022EE RID: 8942 RVA: 0x000D7858 File Offset: 0x000D6858
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("0101D556572AABAC800101D556572AABAC8001022D5C91DD173F8FB561DA6899164443051D", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(65070L);
				ECCurve eccurve = new F2mCurve(304, 1, 2, 11, new BigInteger("00FD0D693149A118F651E6DCE6802085377E5F882D1B510B44160074C1288078365A0396C8E681", 16), new BigInteger("00BDDB97E555A50A908E43B01C798EA5DAA6788F1EA2794EFCF57166B8C14039601E55827340BE", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("02197B07845E9BE2D96ADB0F5F3C7F2CFFBD7A3EB8B6FEC35C7FD67F26DDF6285A644F740A2614")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017CE RID: 6094
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2pnb304w1Holder();
		}

		// Token: 0x020003FC RID: 1020
		internal class C2tnb359v1Holder : X9ECParametersHolder
		{
			// Token: 0x060022F0 RID: 8944 RVA: 0x000D78CC File Offset: 0x000D68CC
			private C2tnb359v1Holder()
			{
			}

			// Token: 0x060022F1 RID: 8945 RVA: 0x000D78D4 File Offset: 0x000D68D4
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("01AF286BCA1AF286BCA1AF286BCA1AF286BCA1AF286BC9FB8F6B85C556892C20A7EB964FE7719E74F490758D3B", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(76L);
				ECCurve eccurve = new F2mCurve(359, 68, new BigInteger("5667676A654B20754F356EA92017D946567C46675556F19556A04616B567D223A5E05656FB549016A96656A557", 16), new BigInteger("2472E2D0197C49363F1FE7F5B6DB075D52B6947D135D8CA445805D39BC345626089687742B6329E70680231988", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("033C258EF3047767E7EDE0F1FDAA79DAEE3841366A132E163ACED4ED2401DF9C6BDCDE98E8E707C07A2239B1B097")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017CF RID: 6095
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2tnb359v1Holder();
		}

		// Token: 0x020003FD RID: 1021
		internal class C2pnb368w1Holder : X9ECParametersHolder
		{
			// Token: 0x060022F3 RID: 8947 RVA: 0x000D7943 File Offset: 0x000D6943
			private C2pnb368w1Holder()
			{
			}

			// Token: 0x060022F4 RID: 8948 RVA: 0x000D794C File Offset: 0x000D694C
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("010090512DA9AF72B08349D98A5DD4C7B0532ECA51CE03E2D10F3B7AC579BD87E909AE40A6F131E9CFCE5BD967", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(65392L);
				ECCurve eccurve = new F2mCurve(368, 1, 2, 85, new BigInteger("00E0D2EE25095206F5E2A4F9ED229F1F256E79A0E2B455970D8D0D865BD94778C576D62F0AB7519CCD2A1A906AE30D", 16), new BigInteger("00FC1217D4320A90452C760A58EDCD30C8DD069B3C34453837A34ED50CB54917E1C2112D84D164F444F8F74786046A", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("021085E2755381DCCCE3C1557AFA10C2F0C0C2825646C5B34A394CBCFA8BC16B22E7E789E927BE216F02E1FB136A5F")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017D0 RID: 6096
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2pnb368w1Holder();
		}

		// Token: 0x020003FE RID: 1022
		internal class C2tnb431r1Holder : X9ECParametersHolder
		{
			// Token: 0x060022F6 RID: 8950 RVA: 0x000D79C0 File Offset: 0x000D69C0
			private C2tnb431r1Holder()
			{
			}

			// Token: 0x060022F7 RID: 8951 RVA: 0x000D79C8 File Offset: 0x000D69C8
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("0340340340340340340340340340340340340340340340340340340323C313FAB50589703B5EC68D3587FEC60D161CC149C1AD4A91", 16);
				BigInteger bigInteger2 = BigInteger.ValueOf(10080L);
				ECCurve eccurve = new F2mCurve(431, 120, new BigInteger("1A827EF00DD6FC0E234CAF046C6A5D8A85395B236CC4AD2CF32A0CADBDC9DDF620B0EB9906D0957F6C6FEACD615468DF104DE296CD8F", 16), new BigInteger("10D9B4A3D9047D8B154359ABFB1B7F5485B04CEB868237DDC9DEDA982A679A5A919B626D4E50A8DD731B107A9962381FB5D807BF2618", 16), bigInteger, bigInteger2);
				return new X9ECParameters(eccurve, eccurve.DecodePoint(Hex.Decode("02120FC05D3C67A99DE161D2F4092622FECA701BE4F50F4758714E8A87BBF2A658EF8C21E7C5EFE965361F6C2999C0C247B0DBD70CE6B7")), bigInteger, bigInteger2, null);
			}

			// Token: 0x040017D1 RID: 6097
			internal static readonly X9ECParametersHolder Instance = new X962NamedCurves.C2tnb431r1Holder();
		}
	}
}
