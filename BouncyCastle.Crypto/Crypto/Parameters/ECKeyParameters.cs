using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003AF RID: 943
	public abstract class ECKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x0600197A RID: 6522 RVA: 0x0008DD38 File Offset: 0x0008CD38
		protected ECKeyParameters(string algorithm, bool isPrivate, ECDomainParameters parameters)
			: base(isPrivate)
		{
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			this.algorithm = ECKeyParameters.VerifyAlgorithmName(algorithm);
			this.parameters = parameters;
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x0008DD7C File Offset: 0x0008CD7C
		protected ECKeyParameters(string algorithm, bool isPrivate, DerObjectIdentifier publicKeyParamSet)
			: base(isPrivate)
		{
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			if (publicKeyParamSet == null)
			{
				throw new ArgumentNullException("publicKeyParamSet");
			}
			this.algorithm = ECKeyParameters.VerifyAlgorithmName(algorithm);
			this.parameters = ECKeyParameters.LookupParameters(publicKeyParamSet);
			this.publicKeyParamSet = publicKeyParamSet;
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600197C RID: 6524 RVA: 0x0008DDCC File Offset: 0x0008CDCC
		public string AlgorithmName
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600197D RID: 6525 RVA: 0x0008DDE0 File Offset: 0x0008CDE0
		public ECDomainParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x0008DDF4 File Offset: 0x0008CDF4
		public DerObjectIdentifier PublicKeyParamSet
		{
			get
			{
				return this.publicKeyParamSet;
			}
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x0008DE08 File Offset: 0x0008CE08
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ECDomainParameters ecdomainParameters = obj as ECDomainParameters;
			return ecdomainParameters != null && this.Equals(ecdomainParameters);
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x0008DE30 File Offset: 0x0008CE30
		protected bool Equals(ECKeyParameters other)
		{
			return this.parameters.Equals(other.parameters) && base.Equals(other);
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x0008DE5C File Offset: 0x0008CE5C
		public override int GetHashCode()
		{
			return this.parameters.GetHashCode() ^ base.GetHashCode();
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x0008DE7C File Offset: 0x0008CE7C
		internal ECKeyGenerationParameters CreateKeyGenerationParameters(SecureRandom random)
		{
			if (this.publicKeyParamSet != null)
			{
				return new ECKeyGenerationParameters(this.publicKeyParamSet, random);
			}
			return new ECKeyGenerationParameters(this.parameters, random);
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x0008DEAC File Offset: 0x0008CEAC
		internal static string VerifyAlgorithmName(string algorithm)
		{
			string text = Platform.ToUpperInvariant(algorithm);
			if (Array.IndexOf(ECKeyParameters.algorithms, algorithm, 0, ECKeyParameters.algorithms.Length) < 0)
			{
				throw new ArgumentException("unrecognised algorithm: " + algorithm, "algorithm");
			}
			return text;
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x0008DEF0 File Offset: 0x0008CEF0
		internal static ECDomainParameters LookupParameters(DerObjectIdentifier publicKeyParamSet)
		{
			if (publicKeyParamSet == null)
			{
				throw new ArgumentNullException("publicKeyParamSet");
			}
			ECDomainParameters ecdomainParameters = ECGost3410NamedCurves.GetByOid(publicKeyParamSet);
			if (ecdomainParameters == null)
			{
				X9ECParameters x9ECParameters = ECKeyPairGenerator.FindECCurveByOid(publicKeyParamSet);
				if (x9ECParameters == null)
				{
					throw new ArgumentException("OID is not a valid public key parameter set", "publicKeyParamSet");
				}
				ecdomainParameters = new ECDomainParameters(x9ECParameters.Curve, x9ECParameters.G, x9ECParameters.N, x9ECParameters.H, x9ECParameters.GetSeed());
			}
			return ecdomainParameters;
		}

		// Token: 0x04000F99 RID: 3993
		private static readonly string[] algorithms = new string[] { "EC", "ECDSA", "ECDH", "ECDHC", "ECGOST3410", "ECMQV" };

		// Token: 0x04000F9A RID: 3994
		private readonly string algorithm;

		// Token: 0x04000F9B RID: 3995
		private readonly ECDomainParameters parameters;

		// Token: 0x04000F9C RID: 3996
		private readonly DerObjectIdentifier publicKeyParamSet;
	}
}
