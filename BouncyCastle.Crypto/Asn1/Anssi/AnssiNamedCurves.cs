using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Asn1.Anssi
{
	// Token: 0x02000002 RID: 2
	public class AnssiNamedCurves
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		private static ECCurve ConfigureCurve(ECCurve curve)
		{
			return curve;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020E0 File Offset: 0x000010E0
		private static BigInteger FromHex(string hex)
		{
			return new BigInteger(1, Hex.Decode(hex));
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020FC File Offset: 0x000010FC
		private static void DefineCurve(string name, DerObjectIdentifier oid, X9ECParametersHolder holder)
		{
			AnssiNamedCurves.objIds.Add(Platform.ToUpperInvariant(name), oid);
			AnssiNamedCurves.names.Add(oid, name);
			AnssiNamedCurves.curves.Add(oid, holder);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002134 File Offset: 0x00001134
		static AnssiNamedCurves()
		{
			AnssiNamedCurves.DefineCurve("FRP256v1", AnssiObjectIdentifiers.FRP256v1, AnssiNamedCurves.Frp256v1Holder.Instance);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002174 File Offset: 0x00001174
		public static X9ECParameters GetByName(string name)
		{
			DerObjectIdentifier oid = AnssiNamedCurves.GetOid(name);
			if (oid != null)
			{
				return AnssiNamedCurves.GetByOid(oid);
			}
			return null;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002194 File Offset: 0x00001194
		public static X9ECParameters GetByOid(DerObjectIdentifier oid)
		{
			X9ECParametersHolder x9ECParametersHolder = (X9ECParametersHolder)AnssiNamedCurves.curves[oid];
			if (x9ECParametersHolder != null)
			{
				return x9ECParametersHolder.Parameters;
			}
			return null;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021C0 File Offset: 0x000011C0
		public static DerObjectIdentifier GetOid(string name)
		{
			return (DerObjectIdentifier)AnssiNamedCurves.objIds[Platform.ToUpperInvariant(name)];
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021E4 File Offset: 0x000011E4
		public static string GetName(DerObjectIdentifier oid)
		{
			return (string)AnssiNamedCurves.names[oid];
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002204 File Offset: 0x00001204
		public static IEnumerable Names
		{
			get
			{
				return new EnumerableProxy(AnssiNamedCurves.names.Values);
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IDictionary objIds = Platform.CreateHashtable();

		// Token: 0x04000002 RID: 2
		private static readonly IDictionary curves = Platform.CreateHashtable();

		// Token: 0x04000003 RID: 3
		private static readonly IDictionary names = Platform.CreateHashtable();

		// Token: 0x02000004 RID: 4
		internal class Frp256v1Holder : X9ECParametersHolder
		{
			// Token: 0x0600000E RID: 14 RVA: 0x000022A0 File Offset: 0x000012A0
			private Frp256v1Holder()
			{
			}

			// Token: 0x0600000F RID: 15 RVA: 0x000022B4 File Offset: 0x000012B4
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = AnssiNamedCurves.FromHex("F1FD178C0B3AD58F10126DE8CE42435B3961ADBCABC8CA6DE8FCF353D86E9C03");
				BigInteger bigInteger2 = AnssiNamedCurves.FromHex("F1FD178C0B3AD58F10126DE8CE42435B3961ADBCABC8CA6DE8FCF353D86E9C00");
				BigInteger bigInteger3 = AnssiNamedCurves.FromHex("EE353FCA5428A9300D4ABA754A44C00FDFEC0C9AE4B1A1803075ED967B7BB73F");
				byte[] array = null;
				BigInteger bigInteger4 = AnssiNamedCurves.FromHex("F1FD178C0B3AD58F10126DE8CE42435B53DC67E140D2BF941FFDD459C6D655E1");
				BigInteger one = BigInteger.One;
				ECCurve eccurve = AnssiNamedCurves.ConfigureCurve(new FpCurve(bigInteger, bigInteger2, bigInteger3, bigInteger4, one));
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04B6B3D4C356C139EB31183D4749D423958C27D2DCAF98B70164C97A2DD98F5CFF6142E0F7C8B204911F9271F0F3ECEF8C2701C307E8E4C9E183115A1554062CFB"));
				return new X9ECParameters(eccurve, x9ECPoint, bigInteger4, one, array);
			}

			// Token: 0x04000005 RID: 5
			internal static readonly X9ECParametersHolder Instance = new AnssiNamedCurves.Frp256v1Holder();
		}
	}
}
