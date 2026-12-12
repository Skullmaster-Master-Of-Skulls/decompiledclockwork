using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.EC.Custom.Djb;
using Org.BouncyCastle.Math.EC.Custom.Sec;
using Org.BouncyCastle.Math.EC.Endo;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Crypto.EC
{
	// Token: 0x020002DD RID: 733
	public sealed class CustomNamedCurves
	{
		// Token: 0x060012FE RID: 4862 RVA: 0x00057B3C File Offset: 0x00056B3C
		private CustomNamedCurves()
		{
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00057B50 File Offset: 0x00056B50
		private static BigInteger FromHex(string hex)
		{
			return new BigInteger(1, Hex.Decode(hex));
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x00057B6C File Offset: 0x00056B6C
		private static ECCurve ConfigureCurve(ECCurve curve)
		{
			return curve;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x00057B7C File Offset: 0x00056B7C
		private static ECCurve ConfigureCurveGlv(ECCurve c, GlvTypeBParameters p)
		{
			return c.Configure().SetEndomorphism(new GlvTypeBEndomorphism(c, p)).Create();
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00057BA0 File Offset: 0x00056BA0
		private static void DefineCurve(string name, X9ECParametersHolder holder)
		{
			CustomNamedCurves.names.Add(name);
			name = Platform.ToUpperInvariant(name);
			CustomNamedCurves.nameToCurve.Add(name, holder);
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00057BD0 File Offset: 0x00056BD0
		private static void DefineCurveWithOid(string name, DerObjectIdentifier oid, X9ECParametersHolder holder)
		{
			CustomNamedCurves.names.Add(name);
			CustomNamedCurves.oidToName.Add(oid, name);
			CustomNamedCurves.oidToCurve.Add(oid, holder);
			name = Platform.ToUpperInvariant(name);
			CustomNamedCurves.nameToOid.Add(name, oid);
			CustomNamedCurves.nameToCurve.Add(name, holder);
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00057C24 File Offset: 0x00056C24
		private static void DefineCurveAlias(string name, DerObjectIdentifier oid)
		{
			object obj = CustomNamedCurves.oidToCurve[oid];
			if (obj == null)
			{
				throw new InvalidOperationException();
			}
			name = Platform.ToUpperInvariant(name);
			CustomNamedCurves.nameToOid.Add(name, oid);
			CustomNamedCurves.nameToCurve.Add(name, obj);
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00057C68 File Offset: 0x00056C68
		static CustomNamedCurves()
		{
			CustomNamedCurves.DefineCurve("curve25519", CustomNamedCurves.Curve25519Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp128r1", SecObjectIdentifiers.SecP128r1, CustomNamedCurves.SecP128R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp160k1", SecObjectIdentifiers.SecP160k1, CustomNamedCurves.SecP160K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp160r1", SecObjectIdentifiers.SecP160r1, CustomNamedCurves.SecP160R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp160r2", SecObjectIdentifiers.SecP160r2, CustomNamedCurves.SecP160R2Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp192k1", SecObjectIdentifiers.SecP192k1, CustomNamedCurves.SecP192K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp192r1", SecObjectIdentifiers.SecP192r1, CustomNamedCurves.SecP192R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp224k1", SecObjectIdentifiers.SecP224k1, CustomNamedCurves.SecP224K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp224r1", SecObjectIdentifiers.SecP224r1, CustomNamedCurves.SecP224R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp256k1", SecObjectIdentifiers.SecP256k1, CustomNamedCurves.SecP256K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp256r1", SecObjectIdentifiers.SecP256r1, CustomNamedCurves.SecP256R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp384r1", SecObjectIdentifiers.SecP384r1, CustomNamedCurves.SecP384R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("secp521r1", SecObjectIdentifiers.SecP521r1, CustomNamedCurves.SecP521R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect113r1", SecObjectIdentifiers.SecT113r1, CustomNamedCurves.SecT113R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect113r2", SecObjectIdentifiers.SecT113r2, CustomNamedCurves.SecT113R2Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect131r1", SecObjectIdentifiers.SecT131r1, CustomNamedCurves.SecT131R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect131r2", SecObjectIdentifiers.SecT131r2, CustomNamedCurves.SecT131R2Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect163k1", SecObjectIdentifiers.SecT163k1, CustomNamedCurves.SecT163K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect163r1", SecObjectIdentifiers.SecT163r1, CustomNamedCurves.SecT163R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect163r2", SecObjectIdentifiers.SecT163r2, CustomNamedCurves.SecT163R2Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect193r1", SecObjectIdentifiers.SecT193r1, CustomNamedCurves.SecT193R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect193r2", SecObjectIdentifiers.SecT193r2, CustomNamedCurves.SecT193R2Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect233k1", SecObjectIdentifiers.SecT233k1, CustomNamedCurves.SecT233K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect233r1", SecObjectIdentifiers.SecT233r1, CustomNamedCurves.SecT233R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect239k1", SecObjectIdentifiers.SecT239k1, CustomNamedCurves.SecT239K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect283k1", SecObjectIdentifiers.SecT283k1, CustomNamedCurves.SecT283K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect283r1", SecObjectIdentifiers.SecT283r1, CustomNamedCurves.SecT283R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect409k1", SecObjectIdentifiers.SecT409k1, CustomNamedCurves.SecT409K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect409r1", SecObjectIdentifiers.SecT409r1, CustomNamedCurves.SecT409R1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect571k1", SecObjectIdentifiers.SecT571k1, CustomNamedCurves.SecT571K1Holder.Instance);
			CustomNamedCurves.DefineCurveWithOid("sect571r1", SecObjectIdentifiers.SecT571r1, CustomNamedCurves.SecT571R1Holder.Instance);
			CustomNamedCurves.DefineCurveAlias("B-163", SecObjectIdentifiers.SecT163r2);
			CustomNamedCurves.DefineCurveAlias("B-233", SecObjectIdentifiers.SecT233r1);
			CustomNamedCurves.DefineCurveAlias("B-283", SecObjectIdentifiers.SecT283r1);
			CustomNamedCurves.DefineCurveAlias("B-409", SecObjectIdentifiers.SecT409r1);
			CustomNamedCurves.DefineCurveAlias("B-571", SecObjectIdentifiers.SecT571r1);
			CustomNamedCurves.DefineCurveAlias("K-163", SecObjectIdentifiers.SecT163k1);
			CustomNamedCurves.DefineCurveAlias("K-233", SecObjectIdentifiers.SecT233k1);
			CustomNamedCurves.DefineCurveAlias("K-283", SecObjectIdentifiers.SecT283k1);
			CustomNamedCurves.DefineCurveAlias("K-409", SecObjectIdentifiers.SecT409k1);
			CustomNamedCurves.DefineCurveAlias("K-571", SecObjectIdentifiers.SecT571k1);
			CustomNamedCurves.DefineCurveAlias("P-192", SecObjectIdentifiers.SecP192r1);
			CustomNamedCurves.DefineCurveAlias("P-224", SecObjectIdentifiers.SecP224r1);
			CustomNamedCurves.DefineCurveAlias("P-256", SecObjectIdentifiers.SecP256r1);
			CustomNamedCurves.DefineCurveAlias("P-384", SecObjectIdentifiers.SecP384r1);
			CustomNamedCurves.DefineCurveAlias("P-521", SecObjectIdentifiers.SecP521r1);
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00057FF0 File Offset: 0x00056FF0
		public static X9ECParameters GetByName(string name)
		{
			X9ECParametersHolder x9ECParametersHolder = (X9ECParametersHolder)CustomNamedCurves.nameToCurve[Platform.ToUpperInvariant(name)];
			if (x9ECParametersHolder != null)
			{
				return x9ECParametersHolder.Parameters;
			}
			return null;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00058020 File Offset: 0x00057020
		public static X9ECParameters GetByOid(DerObjectIdentifier oid)
		{
			X9ECParametersHolder x9ECParametersHolder = (X9ECParametersHolder)CustomNamedCurves.oidToCurve[oid];
			if (x9ECParametersHolder != null)
			{
				return x9ECParametersHolder.Parameters;
			}
			return null;
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0005804C File Offset: 0x0005704C
		public static DerObjectIdentifier GetOid(string name)
		{
			return (DerObjectIdentifier)CustomNamedCurves.nameToOid[Platform.ToUpperInvariant(name)];
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00058070 File Offset: 0x00057070
		public static string GetName(DerObjectIdentifier oid)
		{
			return (string)CustomNamedCurves.oidToName[oid];
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x00058090 File Offset: 0x00057090
		public static IEnumerable Names
		{
			get
			{
				return new EnumerableProxy(CustomNamedCurves.names);
			}
		}

		// Token: 0x04000BC6 RID: 3014
		private static readonly IDictionary nameToCurve = Platform.CreateHashtable();

		// Token: 0x04000BC7 RID: 3015
		private static readonly IDictionary nameToOid = Platform.CreateHashtable();

		// Token: 0x04000BC8 RID: 3016
		private static readonly IDictionary oidToCurve = Platform.CreateHashtable();

		// Token: 0x04000BC9 RID: 3017
		private static readonly IDictionary oidToName = Platform.CreateHashtable();

		// Token: 0x04000BCA RID: 3018
		private static readonly IList names = Platform.CreateArrayList();

		// Token: 0x020002DE RID: 734
		internal class Curve25519Holder : X9ECParametersHolder
		{
			// Token: 0x0600130B RID: 4875 RVA: 0x000580A8 File Offset: 0x000570A8
			private Curve25519Holder()
			{
			}

			// Token: 0x0600130C RID: 4876 RVA: 0x000580BC File Offset: 0x000570BC
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new Curve25519());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("042AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD245A20AE19A1B8A086B4E01EDD2C7748D14C923D4D7E6D7C61B229E9C5A27ECED3D9"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BCB RID: 3019
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Curve25519Holder();
		}

		// Token: 0x020002DF RID: 735
		internal class SecP128R1Holder : X9ECParametersHolder
		{
			// Token: 0x0600130E RID: 4878 RVA: 0x00058114 File Offset: 0x00057114
			private SecP128R1Holder()
			{
			}

			// Token: 0x0600130F RID: 4879 RVA: 0x00058128 File Offset: 0x00057128
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("000E0D4D696E6768756151750CC03A4473D03679");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP128R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04161FF7528B899B2D0C28607CA52C5B86CF5AC8395BAFEB13C02DA292DDED7A83"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BCC RID: 3020
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP128R1Holder();
		}

		// Token: 0x020002E0 RID: 736
		internal class SecP160K1Holder : X9ECParametersHolder
		{
			// Token: 0x06001311 RID: 4881 RVA: 0x00058188 File Offset: 0x00057188
			private SecP160K1Holder()
			{
			}

			// Token: 0x06001312 RID: 4882 RVA: 0x0005819C File Offset: 0x0005719C
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				GlvTypeBParameters glvTypeBParameters = new GlvTypeBParameters(new BigInteger("9ba48cba5ebcb9b6bd33b92830b2a2e0e192f10a", 16), new BigInteger("c39c6c3b3a36d7701b9c71a1f5804ae5d0003f4", 16), new BigInteger[]
				{
					new BigInteger("9162fbe73984472a0a9e", 16),
					new BigInteger("-96341f1138933bc2f505", 16)
				}, new BigInteger[]
				{
					new BigInteger("127971af8721782ecffa3", 16),
					new BigInteger("9162fbe73984472a0a9e", 16)
				}, new BigInteger("9162fbe73984472a0a9d0590", 16), new BigInteger("96341f1138933bc2f503fd44", 16), 176);
				ECCurve eccurve = CustomNamedCurves.ConfigureCurveGlv(new SecP160K1Curve(), glvTypeBParameters);
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("043B4C382CE37AA192A4019E763036F4F5DD4D7EBB938CF935318FDCED6BC28286531733C3F03C4FEE"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BCD RID: 3021
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP160K1Holder();
		}

		// Token: 0x020002E1 RID: 737
		internal class SecP160R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001314 RID: 4884 RVA: 0x00058284 File Offset: 0x00057284
			private SecP160R1Holder()
			{
			}

			// Token: 0x06001315 RID: 4885 RVA: 0x00058298 File Offset: 0x00057298
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("1053CDE42C14D696E67687561517533BF3F83345");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP160R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("044A96B5688EF573284664698968C38BB913CBFC8223A628553168947D59DCC912042351377AC5FB32"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BCE RID: 3022
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP160R1Holder();
		}

		// Token: 0x020002E2 RID: 738
		internal class SecP160R2Holder : X9ECParametersHolder
		{
			// Token: 0x06001317 RID: 4887 RVA: 0x000582F8 File Offset: 0x000572F8
			private SecP160R2Holder()
			{
			}

			// Token: 0x06001318 RID: 4888 RVA: 0x0005830C File Offset: 0x0005730C
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("B99B99B099B323E02709A4D696E6768756151751");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP160R2Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0452DCB034293A117E1F4FF11B30F7199D3144CE6DFEAFFEF2E331F296E071FA0DF9982CFEA7D43F2E"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BCF RID: 3023
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP160R2Holder();
		}

		// Token: 0x020002E3 RID: 739
		internal class SecP192K1Holder : X9ECParametersHolder
		{
			// Token: 0x0600131A RID: 4890 RVA: 0x0005836C File Offset: 0x0005736C
			private SecP192K1Holder()
			{
			}

			// Token: 0x0600131B RID: 4891 RVA: 0x00058380 File Offset: 0x00057380
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				GlvTypeBParameters glvTypeBParameters = new GlvTypeBParameters(new BigInteger("bb85691939b869c1d087f601554b96b80cb4f55b35f433c2", 16), new BigInteger("3d84f26c12238d7b4f3d516613c1759033b1a5800175d0b1", 16), new BigInteger[]
				{
					new BigInteger("71169be7330b3038edb025f1", 16),
					new BigInteger("-b3fb3400dec5c4adceb8655c", 16)
				}, new BigInteger[]
				{
					new BigInteger("12511cfe811d0f4e6bc688b4d", 16),
					new BigInteger("71169be7330b3038edb025f1", 16)
				}, new BigInteger("71169be7330b3038edb025f1d0f9", 16), new BigInteger("b3fb3400dec5c4adceb8655d4c94", 16), 208);
				ECCurve eccurve = CustomNamedCurves.ConfigureCurveGlv(new SecP192K1Curve(), glvTypeBParameters);
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04DB4FF10EC057E9AE26B07D0280B7F4341DA5D1B1EAE06C7D9B2F2F6D9C5628A7844163D015BE86344082AA88D95E2F9D"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD0 RID: 3024
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP192K1Holder();
		}

		// Token: 0x020002E4 RID: 740
		internal class SecP192R1Holder : X9ECParametersHolder
		{
			// Token: 0x0600131D RID: 4893 RVA: 0x00058468 File Offset: 0x00057468
			private SecP192R1Holder()
			{
			}

			// Token: 0x0600131E RID: 4894 RVA: 0x0005847C File Offset: 0x0005747C
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("3045AE6FC8422F64ED579528D38120EAE12196D5");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP192R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04188DA80EB03090F67CBF20EB43A18800F4FF0AFD82FF101207192B95FFC8DA78631011ED6B24CDD573F977A11E794811"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD1 RID: 3025
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP192R1Holder();
		}

		// Token: 0x020002E5 RID: 741
		internal class SecP224K1Holder : X9ECParametersHolder
		{
			// Token: 0x06001320 RID: 4896 RVA: 0x000584DC File Offset: 0x000574DC
			private SecP224K1Holder()
			{
			}

			// Token: 0x06001321 RID: 4897 RVA: 0x000584F0 File Offset: 0x000574F0
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				GlvTypeBParameters glvTypeBParameters = new GlvTypeBParameters(new BigInteger("fe0e87005b4e83761908c5131d552a850b3f58b749c37cf5b84d6768", 16), new BigInteger("60dcd2104c4cbc0be6eeefc2bdd610739ec34e317f9b33046c9e4788", 16), new BigInteger[]
				{
					new BigInteger("6b8cf07d4ca75c88957d9d670591", 16),
					new BigInteger("-b8adf1378a6eb73409fa6c9c637d", 16)
				}, new BigInteger[]
				{
					new BigInteger("1243ae1b4d71613bc9f780a03690e", 16),
					new BigInteger("6b8cf07d4ca75c88957d9d670591", 16)
				}, new BigInteger("6b8cf07d4ca75c88957d9d67059037a4", 16), new BigInteger("b8adf1378a6eb73409fa6c9c637ba7f5", 16), 240);
				ECCurve eccurve = CustomNamedCurves.ConfigureCurveGlv(new SecP224K1Curve(), glvTypeBParameters);
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04A1455B334DF099DF30FC28A169A467E9E47075A90F7E650EB6B7A45C7E089FED7FBA344282CAFBD6F7E319F7C0B0BD59E2CA4BDB556D61A5"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD2 RID: 3026
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP224K1Holder();
		}

		// Token: 0x020002E6 RID: 742
		internal class SecP224R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001323 RID: 4899 RVA: 0x000585D8 File Offset: 0x000575D8
			private SecP224R1Holder()
			{
			}

			// Token: 0x06001324 RID: 4900 RVA: 0x000585EC File Offset: 0x000575EC
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("BD71344799D5C7FCDC45B59FA3B9AB8F6A948BC5");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP224R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04B70E0CBD6BB4BF7F321390B94A03C1D356C21122343280D6115C1D21BD376388B5F723FB4C22DFE6CD4375A05A07476444D5819985007E34"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD3 RID: 3027
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP224R1Holder();
		}

		// Token: 0x020002E7 RID: 743
		internal class SecP256K1Holder : X9ECParametersHolder
		{
			// Token: 0x06001326 RID: 4902 RVA: 0x0005864C File Offset: 0x0005764C
			private SecP256K1Holder()
			{
			}

			// Token: 0x06001327 RID: 4903 RVA: 0x00058660 File Offset: 0x00057660
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				GlvTypeBParameters glvTypeBParameters = new GlvTypeBParameters(new BigInteger("7ae96a2b657c07106e64479eac3434e99cf0497512f58995c1396c28719501ee", 16), new BigInteger("5363ad4cc05c30e0a5261c028812645a122e22ea20816678df02967c1b23bd72", 16), new BigInteger[]
				{
					new BigInteger("3086d221a7d46bcde86c90e49284eb15", 16),
					new BigInteger("-e4437ed6010e88286f547fa90abfe4c3", 16)
				}, new BigInteger[]
				{
					new BigInteger("114ca50f7a8e2f3f657c1108d9d44cfd8", 16),
					new BigInteger("3086d221a7d46bcde86c90e49284eb15", 16)
				}, new BigInteger("3086d221a7d46bcde86c90e49284eb153dab", 16), new BigInteger("e4437ed6010e88286f547fa90abfe4c42212", 16), 272);
				ECCurve eccurve = CustomNamedCurves.ConfigureCurveGlv(new SecP256K1Curve(), glvTypeBParameters);
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0479BE667EF9DCBBAC55A06295CE870B07029BFCDB2DCE28D959F2815B16F81798483ADA7726A3C4655DA4FBFC0E1108A8FD17B448A68554199C47D08FFB10D4B8"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD4 RID: 3028
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP256K1Holder();
		}

		// Token: 0x020002E8 RID: 744
		internal class SecP256R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001329 RID: 4905 RVA: 0x00058748 File Offset: 0x00057748
			private SecP256R1Holder()
			{
			}

			// Token: 0x0600132A RID: 4906 RVA: 0x0005875C File Offset: 0x0005775C
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("C49D360886E704936A6678E1139D26B7819F7E90");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP256R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("046B17D1F2E12C4247F8BCE6E563A440F277037D812DEB33A0F4A13945D898C2964FE342E2FE1A7F9B8EE7EB4A7C0F9E162BCE33576B315ECECBB6406837BF51F5"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD5 RID: 3029
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP256R1Holder();
		}

		// Token: 0x020002E9 RID: 745
		internal class SecP384R1Holder : X9ECParametersHolder
		{
			// Token: 0x0600132C RID: 4908 RVA: 0x000587BC File Offset: 0x000577BC
			private SecP384R1Holder()
			{
			}

			// Token: 0x0600132D RID: 4909 RVA: 0x000587D0 File Offset: 0x000577D0
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("A335926AA319A27A1D00896A6773A4827ACDAC73");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP384R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04AA87CA22BE8B05378EB1C71EF320AD746E1D3B628BA79B9859F741E082542A385502F25DBF55296C3A545E3872760AB73617DE4A96262C6F5D9E98BF9292DC29F8F41DBD289A147CE9DA3113B5F0B8C00A60B1CE1D7E819D7A431D7C90EA0E5F"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD6 RID: 3030
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP384R1Holder();
		}

		// Token: 0x020002EA RID: 746
		internal class SecP521R1Holder : X9ECParametersHolder
		{
			// Token: 0x0600132F RID: 4911 RVA: 0x00058830 File Offset: 0x00057830
			private SecP521R1Holder()
			{
			}

			// Token: 0x06001330 RID: 4912 RVA: 0x00058844 File Offset: 0x00057844
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("D09E8800291CB85396CC6717393284AAA0DA64BA");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP521R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0400C6858E06B70404E9CD9E3ECB662395B4429C648139053FB521F828AF606B4D3DBAA14B5E77EFE75928FE1DC127A2FFA8DE3348B3C1856A429BF97E7E31C2E5BD66011839296A789A3BC0045C8A5FB42C7D1BD998F54449579B446817AFBD17273E662C97EE72995EF42640C550B9013FAD0761353C7086A272C24088BE94769FD16650"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD7 RID: 3031
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecP521R1Holder();
		}

		// Token: 0x020002EB RID: 747
		internal class SecT113R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001332 RID: 4914 RVA: 0x000588A4 File Offset: 0x000578A4
			private SecT113R1Holder()
			{
			}

			// Token: 0x06001333 RID: 4915 RVA: 0x000588B8 File Offset: 0x000578B8
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("10E723AB14D696E6768756151756FEBF8FCB49A9");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT113R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04009D73616F35F4AB1407D73562C10F00A52830277958EE84D1315ED31886"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD8 RID: 3032
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT113R1Holder();
		}

		// Token: 0x020002EC RID: 748
		internal class SecT113R2Holder : X9ECParametersHolder
		{
			// Token: 0x06001335 RID: 4917 RVA: 0x00058918 File Offset: 0x00057918
			private SecT113R2Holder()
			{
			}

			// Token: 0x06001336 RID: 4918 RVA: 0x0005892C File Offset: 0x0005792C
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("10C0FB15760860DEF1EEF4D696E676875615175D");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT113R2Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0401A57A6A7B26CA5EF52FCDB816479700B3ADC94ED1FE674C06E695BABA1D"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BD9 RID: 3033
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT113R2Holder();
		}

		// Token: 0x020002ED RID: 749
		internal class SecT131R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001338 RID: 4920 RVA: 0x0005898C File Offset: 0x0005798C
			private SecT131R1Holder()
			{
			}

			// Token: 0x06001339 RID: 4921 RVA: 0x000589A0 File Offset: 0x000579A0
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("4D696E676875615175985BD3ADBADA21B43A97E2");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT131R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("040081BAF91FDF9833C40F9C181343638399078C6E7EA38C001F73C8134B1B4EF9E150"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BDA RID: 3034
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT131R1Holder();
		}

		// Token: 0x020002EE RID: 750
		internal class SecT131R2Holder : X9ECParametersHolder
		{
			// Token: 0x0600133B RID: 4923 RVA: 0x00058A00 File Offset: 0x00057A00
			private SecT131R2Holder()
			{
			}

			// Token: 0x0600133C RID: 4924 RVA: 0x00058A14 File Offset: 0x00057A14
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("985BD3ADBAD4D696E676875615175A21B43A97E3");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT131R2Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("040356DCD8F2F95031AD652D23951BB366A80648F06D867940A5366D9E265DE9EB240F"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BDB RID: 3035
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT131R2Holder();
		}

		// Token: 0x020002EF RID: 751
		internal class SecT163K1Holder : X9ECParametersHolder
		{
			// Token: 0x0600133E RID: 4926 RVA: 0x00058A74 File Offset: 0x00057A74
			private SecT163K1Holder()
			{
			}

			// Token: 0x0600133F RID: 4927 RVA: 0x00058A88 File Offset: 0x00057A88
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT163K1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0402FE13C0537BBC11ACAA07D793DE4E6D5E5C94EEE80289070FB05D38FF58321F2E800536D538CCDAA3D9"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BDC RID: 3036
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT163K1Holder();
		}

		// Token: 0x020002F0 RID: 752
		internal class SecT163R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001341 RID: 4929 RVA: 0x00058AE0 File Offset: 0x00057AE0
			private SecT163R1Holder()
			{
			}

			// Token: 0x06001342 RID: 4930 RVA: 0x00058AF4 File Offset: 0x00057AF4
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("24B7B137C8A14D696E6768756151756FD0DA2E5C");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT163R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("040369979697AB43897789566789567F787A7876A65400435EDB42EFAFB2989D51FEFCE3C80988F41FF883"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BDD RID: 3037
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT163R1Holder();
		}

		// Token: 0x020002F1 RID: 753
		internal class SecT163R2Holder : X9ECParametersHolder
		{
			// Token: 0x06001344 RID: 4932 RVA: 0x00058B54 File Offset: 0x00057B54
			private SecT163R2Holder()
			{
			}

			// Token: 0x06001345 RID: 4933 RVA: 0x00058B68 File Offset: 0x00057B68
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("85E25BFE5C86226CDB12016F7553F9D0E693A268");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT163R2Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0403F0EBA16286A2D57EA0991168D4994637E8343E3600D51FBC6C71A0094FA2CDD545B11C5C0C797324F1"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BDE RID: 3038
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT163R2Holder();
		}

		// Token: 0x020002F2 RID: 754
		internal class SecT193R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001347 RID: 4935 RVA: 0x00058BC8 File Offset: 0x00057BC8
			private SecT193R1Holder()
			{
			}

			// Token: 0x06001348 RID: 4936 RVA: 0x00058BDC File Offset: 0x00057BDC
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("103FAEC74D696E676875615175777FC5B191EF30");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT193R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0401F481BC5F0FF84A74AD6CDF6FDEF4BF6179625372D8C0C5E10025E399F2903712CCF3EA9E3A1AD17FB0B3201B6AF7CE1B05"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BDF RID: 3039
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT193R1Holder();
		}

		// Token: 0x020002F3 RID: 755
		internal class SecT193R2Holder : X9ECParametersHolder
		{
			// Token: 0x0600134A RID: 4938 RVA: 0x00058C3C File Offset: 0x00057C3C
			private SecT193R2Holder()
			{
			}

			// Token: 0x0600134B RID: 4939 RVA: 0x00058C50 File Offset: 0x00057C50
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("10B7B4D696E676875615175137C8A16FD0DA2211");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT193R2Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0400D9B67D192E0367C803F39E1A7E82CA14A651350AAE617E8F01CE94335607C304AC29E7DEFBD9CA01F596F927224CDECF6C"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE0 RID: 3040
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT193R2Holder();
		}

		// Token: 0x020002F4 RID: 756
		internal class SecT233K1Holder : X9ECParametersHolder
		{
			// Token: 0x0600134D RID: 4941 RVA: 0x00058CB0 File Offset: 0x00057CB0
			private SecT233K1Holder()
			{
			}

			// Token: 0x0600134E RID: 4942 RVA: 0x00058CC4 File Offset: 0x00057CC4
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT233K1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04017232BA853A7E731AF129F22FF4149563A419C26BF50A4C9D6EEFAD612601DB537DECE819B7F70F555A67C427A8CD9BF18AEB9B56E0C11056FAE6A3"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE1 RID: 3041
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT233K1Holder();
		}

		// Token: 0x020002F5 RID: 757
		internal class SecT233R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001350 RID: 4944 RVA: 0x00058D1C File Offset: 0x00057D1C
			private SecT233R1Holder()
			{
			}

			// Token: 0x06001351 RID: 4945 RVA: 0x00058D30 File Offset: 0x00057D30
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("74D59FF07F6B413D0EA14B344B20A2DB049B50C3");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT233R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0400FAC9DFCBAC8313BB2139F1BB755FEF65BC391F8B36F8F8EB7371FD558B01006A08A41903350678E58528BEBF8A0BEFF867A7CA36716F7E01F81052"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE2 RID: 3042
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT233R1Holder();
		}

		// Token: 0x020002F6 RID: 758
		internal class SecT239K1Holder : X9ECParametersHolder
		{
			// Token: 0x06001353 RID: 4947 RVA: 0x00058D90 File Offset: 0x00057D90
			private SecT239K1Holder()
			{
			}

			// Token: 0x06001354 RID: 4948 RVA: 0x00058DA4 File Offset: 0x00057DA4
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT239K1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0429A0B6A887A983E9730988A68727A8B2D126C44CC2CC7B2A6555193035DC76310804F12E549BDB011C103089E73510ACB275FC312A5DC6B76553F0CA"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE3 RID: 3043
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT239K1Holder();
		}

		// Token: 0x020002F7 RID: 759
		internal class SecT283K1Holder : X9ECParametersHolder
		{
			// Token: 0x06001356 RID: 4950 RVA: 0x00058DFC File Offset: 0x00057DFC
			private SecT283K1Holder()
			{
			}

			// Token: 0x06001357 RID: 4951 RVA: 0x00058E10 File Offset: 0x00057E10
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT283K1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("040503213F78CA44883F1A3B8162F188E553CD265F23C1567A16876913B0C2AC245849283601CCDA380F1C9E318D90F95D07E5426FE87E45C0E8184698E45962364E34116177DD2259"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE4 RID: 3044
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT283K1Holder();
		}

		// Token: 0x020002F8 RID: 760
		internal class SecT283R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001359 RID: 4953 RVA: 0x00058E68 File Offset: 0x00057E68
			private SecT283R1Holder()
			{
			}

			// Token: 0x0600135A RID: 4954 RVA: 0x00058E7C File Offset: 0x00057E7C
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("77E2B07370EB0F832A6DD5B62DFC88CD06BB84BE");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT283R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("0405F939258DB7DD90E1934F8C70B0DFEC2EED25B8557EAC9C80E2E198F8CDBECD86B1205303676854FE24141CB98FE6D4B20D02B4516FF702350EDDB0826779C813F0DF45BE8112F4"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE5 RID: 3045
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT283R1Holder();
		}

		// Token: 0x020002F9 RID: 761
		internal class SecT409K1Holder : X9ECParametersHolder
		{
			// Token: 0x0600135C RID: 4956 RVA: 0x00058EDC File Offset: 0x00057EDC
			private SecT409K1Holder()
			{
			}

			// Token: 0x0600135D RID: 4957 RVA: 0x00058EF0 File Offset: 0x00057EF0
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT409K1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("040060F05F658F49C1AD3AB1890F7184210EFD0987E307C84C27ACCFB8F9F67CC2C460189EB5AAAA62EE222EB1B35540CFE902374601E369050B7C4E42ACBA1DACBF04299C3460782F918EA427E6325165E9EA10E3DA5F6C42E9C55215AA9CA27A5863EC48D8E0286B"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE6 RID: 3046
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT409K1Holder();
		}

		// Token: 0x020002FA RID: 762
		internal class SecT409R1Holder : X9ECParametersHolder
		{
			// Token: 0x0600135F RID: 4959 RVA: 0x00058F48 File Offset: 0x00057F48
			private SecT409R1Holder()
			{
			}

			// Token: 0x06001360 RID: 4960 RVA: 0x00058F5C File Offset: 0x00057F5C
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("4099B5A457F9D69F79213D094C4BCD4D4262210B");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT409R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04015D4860D088DDB3496B0C6064756260441CDE4AF1771D4DB01FFE5B34E59703DC255A868A1180515603AEAB60794E54BB7996A70061B1CFAB6BE5F32BBFA78324ED106A7636B9C5A7BD198D0158AA4F5488D08F38514F1FDF4B4F40D2181B3681C364BA0273C706"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE7 RID: 3047
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT409R1Holder();
		}

		// Token: 0x020002FB RID: 763
		internal class SecT571K1Holder : X9ECParametersHolder
		{
			// Token: 0x06001362 RID: 4962 RVA: 0x00058FBC File Offset: 0x00057FBC
			private SecT571K1Holder()
			{
			}

			// Token: 0x06001363 RID: 4963 RVA: 0x00058FD0 File Offset: 0x00057FD0
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = null;
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT571K1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("04026EB7A859923FBC82189631F8103FE4AC9CA2970012D5D46024804801841CA44370958493B205E647DA304DB4CEB08CBBD1BA39494776FB988B47174DCA88C7E2945283A01C89720349DC807F4FBF374F4AEADE3BCA95314DD58CEC9F307A54FFC61EFC006D8A2C9D4979C0AC44AEA74FBEBBB9F772AEDCB620B01A7BA7AF1B320430C8591984F601CD4C143EF1C7A3"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE8 RID: 3048
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT571K1Holder();
		}

		// Token: 0x020002FC RID: 764
		internal class SecT571R1Holder : X9ECParametersHolder
		{
			// Token: 0x06001365 RID: 4965 RVA: 0x00059028 File Offset: 0x00058028
			private SecT571R1Holder()
			{
			}

			// Token: 0x06001366 RID: 4966 RVA: 0x0005903C File Offset: 0x0005803C
			protected override X9ECParameters CreateParameters()
			{
				byte[] array = Hex.Decode("2AA058F73A0E33AB486B0F610410C53A7F132310");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecT571R1Curve());
				X9ECPoint x9ECPoint = new X9ECPoint(eccurve, Hex.Decode("040303001D34B856296C16C0D40D3CD7750A93D1D2955FA80AA5F40FC8DB7B2ABDBDE53950F4C0D293CDD711A35B67FB1499AE60038614F1394ABFA3B4C850D927E1E7769C8EEC2D19037BF27342DA639B6DCCFFFEB73D69D78C6C27A6009CBBCA1980F8533921E8A684423E43BAB08A576291AF8F461BB2A8B3531D2F0485C19B16E2F1516E23DD3C1A4827AF1B8AC15B"));
				return new X9ECParameters(eccurve, x9ECPoint, eccurve.Order, eccurve.Cofactor, array);
			}

			// Token: 0x04000BE9 RID: 3049
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.SecT571R1Holder();
		}
	}
}
