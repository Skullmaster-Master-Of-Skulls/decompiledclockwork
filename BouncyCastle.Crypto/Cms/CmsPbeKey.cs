using System;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200026C RID: 620
	public abstract class CmsPbeKey : ICipherParameters
	{
		// Token: 0x06000EED RID: 3821 RVA: 0x0003B0D4 File Offset: 0x0003A0D4
		[Obsolete("Use version taking 'char[]' instead")]
		public CmsPbeKey(string password, byte[] salt, int iterationCount)
			: this(password.ToCharArray(), salt, iterationCount)
		{
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0003B0F0 File Offset: 0x0003A0F0
		[Obsolete("Use version taking 'char[]' instead")]
		public CmsPbeKey(string password, AlgorithmIdentifier keyDerivationAlgorithm)
			: this(password.ToCharArray(), keyDerivationAlgorithm)
		{
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0003B10C File Offset: 0x0003A10C
		public CmsPbeKey(char[] password, byte[] salt, int iterationCount)
		{
			this.password = (char[])password.Clone();
			this.salt = Arrays.Clone(salt);
			this.iterationCount = iterationCount;
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0003B144 File Offset: 0x0003A144
		public CmsPbeKey(char[] password, AlgorithmIdentifier keyDerivationAlgorithm)
		{
			if (!keyDerivationAlgorithm.Algorithm.Equals(PkcsObjectIdentifiers.IdPbkdf2))
			{
				throw new ArgumentException("Unsupported key derivation algorithm: " + keyDerivationAlgorithm.Algorithm);
			}
			Pbkdf2Params instance = Pbkdf2Params.GetInstance(keyDerivationAlgorithm.Parameters.ToAsn1Object());
			this.password = (char[])password.Clone();
			this.salt = instance.GetSalt();
			this.iterationCount = instance.IterationCount.IntValue;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0003B1C0 File Offset: 0x0003A1C0
		~CmsPbeKey()
		{
			Array.Clear(this.password, 0, this.password.Length);
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x0003B208 File Offset: 0x0003A208
		[Obsolete("Will be removed")]
		public string Password
		{
			get
			{
				return new string(this.password);
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x0003B220 File Offset: 0x0003A220
		public byte[] Salt
		{
			get
			{
				return Arrays.Clone(this.salt);
			}
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0003B238 File Offset: 0x0003A238
		[Obsolete("Use 'Salt' property instead")]
		public byte[] GetSalt()
		{
			return this.Salt;
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x0003B24C File Offset: 0x0003A24C
		public int IterationCount
		{
			get
			{
				return this.iterationCount;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x0003B260 File Offset: 0x0003A260
		public string Algorithm
		{
			get
			{
				return "PKCS5S2";
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x0003B274 File Offset: 0x0003A274
		public string Format
		{
			get
			{
				return "RAW";
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0003B288 File Offset: 0x0003A288
		public byte[] GetEncoded()
		{
			return null;
		}

		// Token: 0x06000EF9 RID: 3833
		internal abstract KeyParameter GetEncoded(string algorithmOid);

		// Token: 0x0400095C RID: 2396
		internal readonly char[] password;

		// Token: 0x0400095D RID: 2397
		internal readonly byte[] salt;

		// Token: 0x0400095E RID: 2398
		internal readonly int iterationCount;
	}
}
