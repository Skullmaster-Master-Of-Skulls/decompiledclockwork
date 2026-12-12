using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Asn1.TeleTrust
{
	// Token: 0x02000123 RID: 291
	public class TeleTrusTNamedCurves
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x0001C938 File Offset: 0x0001B938
		private static ECCurve ConfigureCurve(ECCurve curve)
		{
			return curve;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001C948 File Offset: 0x0001B948
		private static void DefineCurve(string name, DerObjectIdentifier oid, X9ECParametersHolder holder)
		{
			TeleTrusTNamedCurves.objIds.Add(Platform.ToUpperInvariant(name), oid);
			TeleTrusTNamedCurves.names.Add(oid, name);
			TeleTrusTNamedCurves.curves.Add(oid, holder);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0001C980 File Offset: 0x0001B980
		static TeleTrusTNamedCurves()
		{
			TeleTrusTNamedCurves.DefineCurve("brainpoolP160r1", TeleTrusTObjectIdentifiers.BrainpoolP160R1, TeleTrusTNamedCurves.BrainpoolP160r1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP160t1", TeleTrusTObjectIdentifiers.BrainpoolP160T1, TeleTrusTNamedCurves.BrainpoolP160t1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP192r1", TeleTrusTObjectIdentifiers.BrainpoolP192R1, TeleTrusTNamedCurves.BrainpoolP192r1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP192t1", TeleTrusTObjectIdentifiers.BrainpoolP192T1, TeleTrusTNamedCurves.BrainpoolP192t1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP224r1", TeleTrusTObjectIdentifiers.BrainpoolP224R1, TeleTrusTNamedCurves.BrainpoolP224r1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP224t1", TeleTrusTObjectIdentifiers.BrainpoolP224T1, TeleTrusTNamedCurves.BrainpoolP224t1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP256r1", TeleTrusTObjectIdentifiers.BrainpoolP256R1, TeleTrusTNamedCurves.BrainpoolP256r1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP256t1", TeleTrusTObjectIdentifiers.BrainpoolP256T1, TeleTrusTNamedCurves.BrainpoolP256t1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP320r1", TeleTrusTObjectIdentifiers.BrainpoolP320R1, TeleTrusTNamedCurves.BrainpoolP320r1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP320t1", TeleTrusTObjectIdentifiers.BrainpoolP320T1, TeleTrusTNamedCurves.BrainpoolP320t1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP384r1", TeleTrusTObjectIdentifiers.BrainpoolP384R1, TeleTrusTNamedCurves.BrainpoolP384r1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP384t1", TeleTrusTObjectIdentifiers.BrainpoolP384T1, TeleTrusTNamedCurves.BrainpoolP384t1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP512r1", TeleTrusTObjectIdentifiers.BrainpoolP512R1, TeleTrusTNamedCurves.BrainpoolP512r1Holder.Instance);
			TeleTrusTNamedCurves.DefineCurve("brainpoolP512t1", TeleTrusTObjectIdentifiers.BrainpoolP512T1, TeleTrusTNamedCurves.BrainpoolP512t1Holder.Instance);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0001CAC4 File Offset: 0x0001BAC4
		public static X9ECParameters GetByName(string name)
		{
			DerObjectIdentifier oid = TeleTrusTNamedCurves.GetOid(name);
			if (oid != null)
			{
				return TeleTrusTNamedCurves.GetByOid(oid);
			}
			return null;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0001CAE4 File Offset: 0x0001BAE4
		public static X9ECParameters GetByOid(DerObjectIdentifier oid)
		{
			X9ECParametersHolder x9ECParametersHolder = (X9ECParametersHolder)TeleTrusTNamedCurves.curves[oid];
			if (x9ECParametersHolder != null)
			{
				return x9ECParametersHolder.Parameters;
			}
			return null;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0001CB10 File Offset: 0x0001BB10
		public static DerObjectIdentifier GetOid(string name)
		{
			return (DerObjectIdentifier)TeleTrusTNamedCurves.objIds[Platform.ToUpperInvariant(name)];
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0001CB34 File Offset: 0x0001BB34
		public static string GetName(DerObjectIdentifier oid)
		{
			return (string)TeleTrusTNamedCurves.names[oid];
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x0001CB54 File Offset: 0x0001BB54
		public static IEnumerable Names
		{
			get
			{
				return new EnumerableProxy(TeleTrusTNamedCurves.names.Values);
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0001CB70 File Offset: 0x0001BB70
		public static DerObjectIdentifier GetOid(short curvesize, bool twisted)
		{
			return TeleTrusTNamedCurves.GetOid(string.Concat(new object[]
			{
				"brainpoolP",
				curvesize,
				twisted ? "t" : "r",
				"1"
			}));
		}

		// Token: 0x04000519 RID: 1305
		private static readonly IDictionary objIds = Platform.CreateHashtable();

		// Token: 0x0400051A RID: 1306
		private static readonly IDictionary curves = Platform.CreateHashtable();

		// Token: 0x0400051B RID: 1307
		private static readonly IDictionary names = Platform.CreateHashtable();

		// Token: 0x02000124 RID: 292
		internal class BrainpoolP160r1Holder : X9ECParametersHolder
		{
			// Token: 0x0600072A RID: 1834 RVA: 0x0001CBD0 File Offset: 0x0001BBD0
			private BrainpoolP160r1Holder()
			{
			}

			// Token: 0x0600072B RID: 1835 RVA: 0x0001CBE4 File Offset: 0x0001BBE4
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("E95E4A5F737059DC60DF5991D45029409E60FC09", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("E95E4A5F737059DC60DFC7AD95B3D8139515620F", 16), new BigInteger("340E7BE2A280EB74E2BE61BADA745D97E8F7C300", 16), new BigInteger("1E589A8595423412134FAA2DBDEC95C8D8675E58", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("04BED5AF16EA3F6A4F62938C4631EB5AF7BDBCDBC31667CB477A1A8EC338F94741669C976316DA6321")), bigInteger, bigInteger2);
			}

			// Token: 0x0400051C RID: 1308
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP160r1Holder();
		}

		// Token: 0x02000125 RID: 293
		internal class BrainpoolP160t1Holder : X9ECParametersHolder
		{
			// Token: 0x0600072D RID: 1837 RVA: 0x0001CC6C File Offset: 0x0001BC6C
			private BrainpoolP160t1Holder()
			{
			}

			// Token: 0x0600072E RID: 1838 RVA: 0x0001CC80 File Offset: 0x0001BC80
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("E95E4A5F737059DC60DF5991D45029409E60FC09", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("E95E4A5F737059DC60DFC7AD95B3D8139515620F", 16), new BigInteger("E95E4A5F737059DC60DFC7AD95B3D8139515620C", 16), new BigInteger("7A556B6DAE535B7B51ED2C4D7DAA7A0B5C55F380", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("04B199B13B9B34EFC1397E64BAEB05ACC265FF2378ADD6718B7C7C1961F0991B842443772152C9E0AD")), bigInteger, bigInteger2);
			}

			// Token: 0x0400051D RID: 1309
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP160t1Holder();
		}

		// Token: 0x02000126 RID: 294
		internal class BrainpoolP192r1Holder : X9ECParametersHolder
		{
			// Token: 0x06000730 RID: 1840 RVA: 0x0001CD08 File Offset: 0x0001BD08
			private BrainpoolP192r1Holder()
			{
			}

			// Token: 0x06000731 RID: 1841 RVA: 0x0001CD1C File Offset: 0x0001BD1C
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("C302F41D932A36CDA7A3462F9E9E916B5BE8F1029AC4ACC1", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("C302F41D932A36CDA7A3463093D18DB78FCE476DE1A86297", 16), new BigInteger("6A91174076B1E0E19C39C031FE8685C1CAE040E5C69A28EF", 16), new BigInteger("469A28EF7C28CCA3DC721D044F4496BCCA7EF4146FBF25C9", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("04C0A0647EAAB6A48753B033C56CB0F0900A2F5C4853375FD614B690866ABD5BB88B5F4828C1490002E6773FA2FA299B8F")), bigInteger, bigInteger2);
			}

			// Token: 0x0400051E RID: 1310
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP192r1Holder();
		}

		// Token: 0x02000127 RID: 295
		internal class BrainpoolP192t1Holder : X9ECParametersHolder
		{
			// Token: 0x06000733 RID: 1843 RVA: 0x0001CDA4 File Offset: 0x0001BDA4
			private BrainpoolP192t1Holder()
			{
			}

			// Token: 0x06000734 RID: 1844 RVA: 0x0001CDB8 File Offset: 0x0001BDB8
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("C302F41D932A36CDA7A3462F9E9E916B5BE8F1029AC4ACC1", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("C302F41D932A36CDA7A3463093D18DB78FCE476DE1A86297", 16), new BigInteger("C302F41D932A36CDA7A3463093D18DB78FCE476DE1A86294", 16), new BigInteger("13D56FFAEC78681E68F9DEB43B35BEC2FB68542E27897B79", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("043AE9E58C82F63C30282E1FE7BBF43FA72C446AF6F4618129097E2C5667C2223A902AB5CA449D0084B7E5B3DE7CCC01C9")), bigInteger, bigInteger2);
			}

			// Token: 0x0400051F RID: 1311
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP192t1Holder();
		}

		// Token: 0x02000128 RID: 296
		internal class BrainpoolP224r1Holder : X9ECParametersHolder
		{
			// Token: 0x06000736 RID: 1846 RVA: 0x0001CE40 File Offset: 0x0001BE40
			private BrainpoolP224r1Holder()
			{
			}

			// Token: 0x06000737 RID: 1847 RVA: 0x0001CE54 File Offset: 0x0001BE54
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("D7C134AA264366862A18302575D0FB98D116BC4B6DDEBCA3A5A7939F", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("D7C134AA264366862A18302575D1D787B09F075797DA89F57EC8C0FF", 16), new BigInteger("68A5E62CA9CE6C1C299803A6C1530B514E182AD8B0042A59CAD29F43", 16), new BigInteger("2580F63CCFE44138870713B1A92369E33E2135D266DBB372386C400B", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("040D9029AD2C7E5CF4340823B2A87DC68C9E4CE3174C1E6EFDEE12C07D58AA56F772C0726F24C6B89E4ECDAC24354B9E99CAA3F6D3761402CD")), bigInteger, bigInteger2);
			}

			// Token: 0x04000520 RID: 1312
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP224r1Holder();
		}

		// Token: 0x02000129 RID: 297
		internal class BrainpoolP224t1Holder : X9ECParametersHolder
		{
			// Token: 0x06000739 RID: 1849 RVA: 0x0001CEDC File Offset: 0x0001BEDC
			private BrainpoolP224t1Holder()
			{
			}

			// Token: 0x0600073A RID: 1850 RVA: 0x0001CEF0 File Offset: 0x0001BEF0
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("D7C134AA264366862A18302575D0FB98D116BC4B6DDEBCA3A5A7939F", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("D7C134AA264366862A18302575D1D787B09F075797DA89F57EC8C0FF", 16), new BigInteger("D7C134AA264366862A18302575D1D787B09F075797DA89F57EC8C0FC", 16), new BigInteger("4B337D934104CD7BEF271BF60CED1ED20DA14C08B3BB64F18A60888D", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("046AB1E344CE25FF3896424E7FFE14762ECB49F8928AC0C76029B4D5800374E9F5143E568CD23F3F4D7C0D4B1E41C8CC0D1C6ABD5F1A46DB4C")), bigInteger, bigInteger2);
			}

			// Token: 0x04000521 RID: 1313
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP224t1Holder();
		}

		// Token: 0x0200012A RID: 298
		internal class BrainpoolP256r1Holder : X9ECParametersHolder
		{
			// Token: 0x0600073C RID: 1852 RVA: 0x0001CF78 File Offset: 0x0001BF78
			private BrainpoolP256r1Holder()
			{
			}

			// Token: 0x0600073D RID: 1853 RVA: 0x0001CF8C File Offset: 0x0001BF8C
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("A9FB57DBA1EEA9BC3E660A909D838D718C397AA3B561A6F7901E0E82974856A7", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("A9FB57DBA1EEA9BC3E660A909D838D726E3BF623D52620282013481D1F6E5377", 16), new BigInteger("7D5A0975FC2C3057EEF67530417AFFE7FB8055C126DC5C6CE94A4B44F330B5D9", 16), new BigInteger("26DC5C6CE94A4B44F330B5D9BBD77CBF958416295CF7E1CE6BCCDC18FF8C07B6", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("048BD2AEB9CB7E57CB2C4B482FFC81B7AFB9DE27E1E3BD23C23A4453BD9ACE3262547EF835C3DAC4FD97F8461A14611DC9C27745132DED8E545C1D54C72F046997")), bigInteger, bigInteger2);
			}

			// Token: 0x04000522 RID: 1314
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP256r1Holder();
		}

		// Token: 0x0200012B RID: 299
		internal class BrainpoolP256t1Holder : X9ECParametersHolder
		{
			// Token: 0x0600073F RID: 1855 RVA: 0x0001D014 File Offset: 0x0001C014
			private BrainpoolP256t1Holder()
			{
			}

			// Token: 0x06000740 RID: 1856 RVA: 0x0001D028 File Offset: 0x0001C028
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("A9FB57DBA1EEA9BC3E660A909D838D718C397AA3B561A6F7901E0E82974856A7", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("A9FB57DBA1EEA9BC3E660A909D838D726E3BF623D52620282013481D1F6E5377", 16), new BigInteger("A9FB57DBA1EEA9BC3E660A909D838D726E3BF623D52620282013481D1F6E5374", 16), new BigInteger("662C61C430D84EA4FE66A7733D0B76B7BF93EBC4AF2F49256AE58101FEE92B04", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("04A3E8EB3CC1CFE7B7732213B23A656149AFA142C47AAFBC2B79A191562E1305F42D996C823439C56D7F7B22E14644417E69BCB6DE39D027001DABE8F35B25C9BE")), bigInteger, bigInteger2);
			}

			// Token: 0x04000523 RID: 1315
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP256t1Holder();
		}

		// Token: 0x0200012C RID: 300
		internal class BrainpoolP320r1Holder : X9ECParametersHolder
		{
			// Token: 0x06000742 RID: 1858 RVA: 0x0001D0B0 File Offset: 0x0001C0B0
			private BrainpoolP320r1Holder()
			{
			}

			// Token: 0x06000743 RID: 1859 RVA: 0x0001D0C4 File Offset: 0x0001C0C4
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("D35E472036BC4FB7E13C785ED201E065F98FCFA5B68F12A32D482EC7EE8658E98691555B44C59311", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("D35E472036BC4FB7E13C785ED201E065F98FCFA6F6F40DEF4F92B9EC7893EC28FCD412B1F1B32E27", 16), new BigInteger("3EE30B568FBAB0F883CCEBD46D3F3BB8A2A73513F5EB79DA66190EB085FFA9F492F375A97D860EB4", 16), new BigInteger("520883949DFDBC42D3AD198640688A6FE13F41349554B49ACC31DCCD884539816F5EB4AC8FB1F1A6", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("0443BD7E9AFB53D8B85289BCC48EE5BFE6F20137D10A087EB6E7871E2A10A599C710AF8D0D39E2061114FDD05545EC1CC8AB4093247F77275E0743FFED117182EAA9C77877AAAC6AC7D35245D1692E8EE1")), bigInteger, bigInteger2);
			}

			// Token: 0x04000524 RID: 1316
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP320r1Holder();
		}

		// Token: 0x0200012D RID: 301
		internal class BrainpoolP320t1Holder : X9ECParametersHolder
		{
			// Token: 0x06000745 RID: 1861 RVA: 0x0001D14C File Offset: 0x0001C14C
			private BrainpoolP320t1Holder()
			{
			}

			// Token: 0x06000746 RID: 1862 RVA: 0x0001D160 File Offset: 0x0001C160
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("D35E472036BC4FB7E13C785ED201E065F98FCFA5B68F12A32D482EC7EE8658E98691555B44C59311", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("D35E472036BC4FB7E13C785ED201E065F98FCFA6F6F40DEF4F92B9EC7893EC28FCD412B1F1B32E27", 16), new BigInteger("D35E472036BC4FB7E13C785ED201E065F98FCFA6F6F40DEF4F92B9EC7893EC28FCD412B1F1B32E24", 16), new BigInteger("A7F561E038EB1ED560B3D147DB782013064C19F27ED27C6780AAF77FB8A547CEB5B4FEF422340353", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("04925BE9FB01AFC6FB4D3E7D4990010F813408AB106C4F09CB7EE07868CC136FFF3357F624A21BED5263BA3A7A27483EBF6671DBEF7ABB30EBEE084E58A0B077AD42A5A0989D1EE71B1B9BC0455FB0D2C3")), bigInteger, bigInteger2);
			}

			// Token: 0x04000525 RID: 1317
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP320t1Holder();
		}

		// Token: 0x0200012E RID: 302
		internal class BrainpoolP384r1Holder : X9ECParametersHolder
		{
			// Token: 0x06000748 RID: 1864 RVA: 0x0001D1E8 File Offset: 0x0001C1E8
			private BrainpoolP384r1Holder()
			{
			}

			// Token: 0x06000749 RID: 1865 RVA: 0x0001D1FC File Offset: 0x0001C1FC
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("8CB91E82A3386D280F5D6F7E50E641DF152F7109ED5456B31F166E6CAC0425A7CF3AB6AF6B7FC3103B883202E9046565", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("8CB91E82A3386D280F5D6F7E50E641DF152F7109ED5456B412B1DA197FB71123ACD3A729901D1A71874700133107EC53", 16), new BigInteger("7BC382C63D8C150C3C72080ACE05AFA0C2BEA28E4FB22787139165EFBA91F90F8AA5814A503AD4EB04A8C7DD22CE2826", 16), new BigInteger("4A8C7DD22CE28268B39B55416F0447C2FB77DE107DCD2A62E880EA53EEB62D57CB4390295DBC9943AB78696FA504C11", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("041D1C64F068CF45FFA2A63A81B7C13F6B8847A3E77EF14FE3DB7FCAFE0CBD10E8E826E03436D646AAEF87B2E247D4AF1E8ABE1D7520F9C2A45CB1EB8E95CFD55262B70B29FEEC5864E19C054FF99129280E4646217791811142820341263C5315")), bigInteger, bigInteger2);
			}

			// Token: 0x04000526 RID: 1318
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP384r1Holder();
		}

		// Token: 0x0200012F RID: 303
		internal class BrainpoolP384t1Holder : X9ECParametersHolder
		{
			// Token: 0x0600074B RID: 1867 RVA: 0x0001D284 File Offset: 0x0001C284
			private BrainpoolP384t1Holder()
			{
			}

			// Token: 0x0600074C RID: 1868 RVA: 0x0001D298 File Offset: 0x0001C298
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("8CB91E82A3386D280F5D6F7E50E641DF152F7109ED5456B31F166E6CAC0425A7CF3AB6AF6B7FC3103B883202E9046565", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("8CB91E82A3386D280F5D6F7E50E641DF152F7109ED5456B412B1DA197FB71123ACD3A729901D1A71874700133107EC53", 16), new BigInteger("8CB91E82A3386D280F5D6F7E50E641DF152F7109ED5456B412B1DA197FB71123ACD3A729901D1A71874700133107EC50", 16), new BigInteger("7F519EADA7BDA81BD826DBA647910F8C4B9346ED8CCDC64E4B1ABD11756DCE1D2074AA263B88805CED70355A33B471EE", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("0418DE98B02DB9A306F2AFCD7235F72A819B80AB12EBD653172476FECD462AABFFC4FF191B946A5F54D8D0AA2F418808CC25AB056962D30651A114AFD2755AD336747F93475B7A1FCA3B88F2B6A208CCFE469408584DC2B2912675BF5B9E582928")), bigInteger, bigInteger2);
			}

			// Token: 0x04000527 RID: 1319
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP384t1Holder();
		}

		// Token: 0x02000130 RID: 304
		internal class BrainpoolP512r1Holder : X9ECParametersHolder
		{
			// Token: 0x0600074E RID: 1870 RVA: 0x0001D320 File Offset: 0x0001C320
			private BrainpoolP512r1Holder()
			{
			}

			// Token: 0x0600074F RID: 1871 RVA: 0x0001D334 File Offset: 0x0001C334
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("AADD9DB8DBE9C48B3FD4E6AE33C9FC07CB308DB3B3C9D20ED6639CCA70330870553E5C414CA92619418661197FAC10471DB1D381085DDADDB58796829CA90069", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("AADD9DB8DBE9C48B3FD4E6AE33C9FC07CB308DB3B3C9D20ED6639CCA703308717D4D9B009BC66842AECDA12AE6A380E62881FF2F2D82C68528AA6056583A48F3", 16), new BigInteger("7830A3318B603B89E2327145AC234CC594CBDD8D3DF91610A83441CAEA9863BC2DED5D5AA8253AA10A2EF1C98B9AC8B57F1117A72BF2C7B9E7C1AC4D77FC94CA", 16), new BigInteger("3DF91610A83441CAEA9863BC2DED5D5AA8253AA10A2EF1C98B9AC8B57F1117A72BF2C7B9E7C1AC4D77FC94CADC083E67984050B75EBAE5DD2809BD638016F723", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("0481AEE4BDD82ED9645A21322E9C4C6A9385ED9F70B5D916C1B43B62EEF4D0098EFF3B1F78E2D0D48D50D1687B93B97D5F7C6D5047406A5E688B352209BCB9F8227DDE385D566332ECC0EABFA9CF7822FDF209F70024A57B1AA000C55B881F8111B2DCDE494A5F485E5BCA4BD88A2763AED1CA2B2FA8F0540678CD1E0F3AD80892")), bigInteger, bigInteger2);
			}

			// Token: 0x04000528 RID: 1320
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP512r1Holder();
		}

		// Token: 0x02000131 RID: 305
		internal class BrainpoolP512t1Holder : X9ECParametersHolder
		{
			// Token: 0x06000751 RID: 1873 RVA: 0x0001D3BC File Offset: 0x0001C3BC
			private BrainpoolP512t1Holder()
			{
			}

			// Token: 0x06000752 RID: 1874 RVA: 0x0001D3D0 File Offset: 0x0001C3D0
			protected override X9ECParameters CreateParameters()
			{
				BigInteger bigInteger = new BigInteger("AADD9DB8DBE9C48B3FD4E6AE33C9FC07CB308DB3B3C9D20ED6639CCA70330870553E5C414CA92619418661197FAC10471DB1D381085DDADDB58796829CA90069", 16);
				BigInteger bigInteger2 = new BigInteger("01", 16);
				ECCurve eccurve = TeleTrusTNamedCurves.ConfigureCurve(new FpCurve(new BigInteger("AADD9DB8DBE9C48B3FD4E6AE33C9FC07CB308DB3B3C9D20ED6639CCA703308717D4D9B009BC66842AECDA12AE6A380E62881FF2F2D82C68528AA6056583A48F3", 16), new BigInteger("AADD9DB8DBE9C48B3FD4E6AE33C9FC07CB308DB3B3C9D20ED6639CCA703308717D4D9B009BC66842AECDA12AE6A380E62881FF2F2D82C68528AA6056583A48F0", 16), new BigInteger("7CBBBCF9441CFAB76E1890E46884EAE321F70C0BCB4981527897504BEC3E36A62BCDFA2304976540F6450085F2DAE145C22553B465763689180EA2571867423E", 16), bigInteger, bigInteger2));
				return new X9ECParameters(eccurve, new X9ECPoint(eccurve, Hex.Decode("04640ECE5C12788717B9C1BA06CBC2A6FEBA85842458C56DDE9DB1758D39C0313D82BA51735CDB3EA499AA77A7D6943A64F7A3F25FE26F06B51BAA2696FA9035DA5B534BD595F5AF0FA2C892376C84ACE1BB4E3019B71634C01131159CAE03CEE9D9932184BEEF216BD71DF2DADF86A627306ECFF96DBB8BACE198B61E00F8B332")), bigInteger, bigInteger2);
			}

			// Token: 0x04000529 RID: 1321
			internal static readonly X9ECParametersHolder Instance = new TeleTrusTNamedCurves.BrainpoolP512t1Holder();
		}
	}
}
