using System;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005E9 RID: 1513
	public class TrustAnchor
	{
		// Token: 0x06002FE1 RID: 12257 RVA: 0x00101260 File Offset: 0x00100260
		public TrustAnchor(X509Certificate trustedCert, byte[] nameConstraints)
		{
			if (trustedCert == null)
			{
				throw new ArgumentNullException("trustedCert");
			}
			this.trustedCert = trustedCert;
			this.pubKey = null;
			this.caName = null;
			this.caPrincipal = null;
			this.setNameConstraints(nameConstraints);
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x001012A4 File Offset: 0x001002A4
		public TrustAnchor(X509Name caPrincipal, AsymmetricKeyParameter pubKey, byte[] nameConstraints)
		{
			if (caPrincipal == null)
			{
				throw new ArgumentNullException("caPrincipal");
			}
			if (pubKey == null)
			{
				throw new ArgumentNullException("pubKey");
			}
			this.trustedCert = null;
			this.caPrincipal = caPrincipal;
			this.caName = caPrincipal.ToString();
			this.pubKey = pubKey;
			this.setNameConstraints(nameConstraints);
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x001012FC File Offset: 0x001002FC
		public TrustAnchor(string caName, AsymmetricKeyParameter pubKey, byte[] nameConstraints)
		{
			if (caName == null)
			{
				throw new ArgumentNullException("caName");
			}
			if (pubKey == null)
			{
				throw new ArgumentNullException("pubKey");
			}
			if (caName.Length == 0)
			{
				throw new ArgumentException("caName can not be an empty string");
			}
			this.caPrincipal = new X509Name(caName);
			this.pubKey = pubKey;
			this.caName = caName;
			this.trustedCert = null;
			this.setNameConstraints(nameConstraints);
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x00101368 File Offset: 0x00100368
		public X509Certificate TrustedCert
		{
			get
			{
				return this.trustedCert;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06002FE5 RID: 12261 RVA: 0x0010137C File Offset: 0x0010037C
		public X509Name CA
		{
			get
			{
				return this.caPrincipal;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x00101390 File Offset: 0x00100390
		public string CAName
		{
			get
			{
				return this.caName;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06002FE7 RID: 12263 RVA: 0x001013A4 File Offset: 0x001003A4
		public AsymmetricKeyParameter CAPublicKey
		{
			get
			{
				return this.pubKey;
			}
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x001013B8 File Offset: 0x001003B8
		private void setNameConstraints(byte[] bytes)
		{
			if (bytes == null)
			{
				this.ncBytes = null;
				this.nc = null;
				return;
			}
			this.ncBytes = (byte[])bytes.Clone();
			this.nc = NameConstraints.GetInstance(Asn1Object.FromByteArray(bytes));
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06002FE9 RID: 12265 RVA: 0x001013FC File Offset: 0x001003FC
		public byte[] GetNameConstraints
		{
			get
			{
				return Arrays.Clone(this.ncBytes);
			}
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x00101414 File Offset: 0x00100414
		public override string ToString()
		{
			string newLine = Platform.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			stringBuilder.Append(newLine);
			if (this.pubKey != null)
			{
				stringBuilder.Append("  Trusted CA Public Key: ").Append(this.pubKey).Append(newLine);
				stringBuilder.Append("  Trusted CA Issuer Name: ").Append(this.caName).Append(newLine);
			}
			else
			{
				stringBuilder.Append("  Trusted CA cert: ").Append(this.TrustedCert).Append(newLine);
			}
			if (this.nc != null)
			{
				stringBuilder.Append("  Name Constraints: ").Append(this.nc).Append(newLine);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001760 RID: 5984
		private readonly AsymmetricKeyParameter pubKey;

		// Token: 0x04001761 RID: 5985
		private readonly string caName;

		// Token: 0x04001762 RID: 5986
		private readonly X509Name caPrincipal;

		// Token: 0x04001763 RID: 5987
		private readonly X509Certificate trustedCert;

		// Token: 0x04001764 RID: 5988
		private byte[] ncBytes;

		// Token: 0x04001765 RID: 5989
		private NameConstraints nc;
	}
}
