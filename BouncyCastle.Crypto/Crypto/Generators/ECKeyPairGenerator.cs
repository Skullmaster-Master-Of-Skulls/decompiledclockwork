using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.EC;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000347 RID: 839
	public class ECKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x06001644 RID: 5700 RVA: 0x0007F710 File Offset: 0x0007E710
		public ECKeyPairGenerator()
			: this("EC")
		{
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x0007F728 File Offset: 0x0007E728
		public ECKeyPairGenerator(string algorithm)
		{
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			this.algorithm = ECKeyParameters.VerifyAlgorithmName(algorithm);
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x0007F758 File Offset: 0x0007E758
		public void Init(KeyGenerationParameters parameters)
		{
			if (parameters is ECKeyGenerationParameters)
			{
				ECKeyGenerationParameters eckeyGenerationParameters = (ECKeyGenerationParameters)parameters;
				this.publicKeyParamSet = eckeyGenerationParameters.PublicKeyParamSet;
				this.parameters = eckeyGenerationParameters.DomainParameters;
			}
			else
			{
				int strength = parameters.Strength;
				DerObjectIdentifier derObjectIdentifier;
				if (strength <= 239)
				{
					if (strength == 192)
					{
						derObjectIdentifier = X9ObjectIdentifiers.Prime192v1;
						goto IL_00AA;
					}
					if (strength == 224)
					{
						derObjectIdentifier = SecObjectIdentifiers.SecP224r1;
						goto IL_00AA;
					}
					if (strength == 239)
					{
						derObjectIdentifier = X9ObjectIdentifiers.Prime239v1;
						goto IL_00AA;
					}
				}
				else
				{
					if (strength == 256)
					{
						derObjectIdentifier = X9ObjectIdentifiers.Prime256v1;
						goto IL_00AA;
					}
					if (strength == 384)
					{
						derObjectIdentifier = SecObjectIdentifiers.SecP384r1;
						goto IL_00AA;
					}
					if (strength == 521)
					{
						derObjectIdentifier = SecObjectIdentifiers.SecP521r1;
						goto IL_00AA;
					}
				}
				throw new InvalidParameterException("unknown key size.");
				IL_00AA:
				X9ECParameters x9ECParameters = ECKeyPairGenerator.FindECCurveByOid(derObjectIdentifier);
				this.publicKeyParamSet = derObjectIdentifier;
				this.parameters = new ECDomainParameters(x9ECParameters.Curve, x9ECParameters.G, x9ECParameters.N, x9ECParameters.H, x9ECParameters.GetSeed());
			}
			this.random = parameters.Random;
			if (this.random == null)
			{
				this.random = new SecureRandom();
			}
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x0007F868 File Offset: 0x0007E868
		public AsymmetricCipherKeyPair GenerateKeyPair()
		{
			BigInteger n = this.parameters.N;
			int num = n.BitLength >> 2;
			BigInteger bigInteger;
			do
			{
				bigInteger = new BigInteger(n.BitLength, this.random);
			}
			while (bigInteger.CompareTo(BigInteger.Two) < 0 || bigInteger.CompareTo(n) >= 0 || WNafUtilities.GetNafWeight(bigInteger) < num);
			ECPoint ecpoint = this.CreateBasePointMultiplier().Multiply(this.parameters.G, bigInteger);
			if (this.publicKeyParamSet != null)
			{
				return new AsymmetricCipherKeyPair(new ECPublicKeyParameters(this.algorithm, ecpoint, this.publicKeyParamSet), new ECPrivateKeyParameters(this.algorithm, bigInteger, this.publicKeyParamSet));
			}
			return new AsymmetricCipherKeyPair(new ECPublicKeyParameters(this.algorithm, ecpoint, this.parameters), new ECPrivateKeyParameters(this.algorithm, bigInteger, this.parameters));
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x0007F930 File Offset: 0x0007E930
		protected virtual ECMultiplier CreateBasePointMultiplier()
		{
			return new FixedPointCombMultiplier();
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x0007F944 File Offset: 0x0007E944
		internal static X9ECParameters FindECCurveByOid(DerObjectIdentifier oid)
		{
			X9ECParameters x9ECParameters = CustomNamedCurves.GetByOid(oid);
			if (x9ECParameters == null)
			{
				x9ECParameters = ECNamedCurveTable.GetByOid(oid);
			}
			return x9ECParameters;
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x0007F964 File Offset: 0x0007E964
		internal static ECPublicKeyParameters GetCorrespondingPublicKey(ECPrivateKeyParameters privKey)
		{
			ECDomainParameters ecdomainParameters = privKey.Parameters;
			ECPoint ecpoint = new FixedPointCombMultiplier().Multiply(ecdomainParameters.G, privKey.D);
			if (privKey.PublicKeyParamSet != null)
			{
				return new ECPublicKeyParameters(privKey.AlgorithmName, ecpoint, privKey.PublicKeyParamSet);
			}
			return new ECPublicKeyParameters(privKey.AlgorithmName, ecpoint, ecdomainParameters);
		}

		// Token: 0x04000E33 RID: 3635
		private readonly string algorithm;

		// Token: 0x04000E34 RID: 3636
		private ECDomainParameters parameters;

		// Token: 0x04000E35 RID: 3637
		private DerObjectIdentifier publicKeyParamSet;

		// Token: 0x04000E36 RID: 3638
		private SecureRandom random;
	}
}
