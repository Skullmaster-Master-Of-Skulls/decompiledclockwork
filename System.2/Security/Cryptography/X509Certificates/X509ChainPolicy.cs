using System;
using System.Globalization;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents the chain policy to be applied when building an X509 certificate chain. This class cannot be inherited.</summary>
	// Token: 0x02000472 RID: 1138
	public sealed class X509ChainPolicy
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainPolicy" /> class.</summary>
		// Token: 0x06002A34 RID: 10804 RVA: 0x000C0BFB File Offset: 0x000BEDFB
		public X509ChainPolicy()
		{
			this.Reset();
		}

		/// <summary>Gets a collection of object identifiers (OIDs) specifying which application policies or enhanced key usages (EKUs) the certificate must support.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.OidCollection" /> object.</returns>
		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x000C0C09 File Offset: 0x000BEE09
		public OidCollection ApplicationPolicy
		{
			get
			{
				return this.m_applicationPolicy;
			}
		}

		/// <summary>Gets a collection of object identifiers (OIDs) specifying which certificate policies the certificate must support.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.OidCollection" /> object.</returns>
		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x000C0C11 File Offset: 0x000BEE11
		public OidCollection CertificatePolicy
		{
			get
			{
				return this.m_certificatePolicy;
			}
		}

		/// <summary>Gets or sets values for X509 certificate revocation mode.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509RevocationMode" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Security.Cryptography.X509Certificates.X509RevocationMode" /> value supplied is not a valid flag.</exception>
		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x000C0C19 File Offset: 0x000BEE19
		// (set) Token: 0x06002A38 RID: 10808 RVA: 0x000C0C21 File Offset: 0x000BEE21
		public X509RevocationMode RevocationMode
		{
			get
			{
				return this.m_revocationMode;
			}
			set
			{
				if (value < X509RevocationMode.NoCheck || value > X509RevocationMode.Offline)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[] { "value" }));
				}
				this.m_revocationMode = value;
			}
		}

		/// <summary>Gets or sets values for X509 revocation flags.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509RevocationFlag" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Security.Cryptography.X509Certificates.X509RevocationFlag" /> value supplied is not a valid flag.</exception>
		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002A39 RID: 10809 RVA: 0x000C0C5A File Offset: 0x000BEE5A
		// (set) Token: 0x06002A3A RID: 10810 RVA: 0x000C0C62 File Offset: 0x000BEE62
		public X509RevocationFlag RevocationFlag
		{
			get
			{
				return this.m_revocationFlag;
			}
			set
			{
				if (value < X509RevocationFlag.EndCertificateOnly || value > X509RevocationFlag.ExcludeRoot)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[] { "value" }));
				}
				this.m_revocationFlag = value;
			}
		}

		/// <summary>Gets verification flags for the certificate.</summary>
		/// <returns>A value from the <see cref="T:System.Security.Cryptography.X509Certificates.X509VerificationFlags" /> enumeration.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Security.Cryptography.X509Certificates.X509VerificationFlags" /> value supplied is not a valid flag. <see cref="F:System.Security.Cryptography.X509Certificates.X509VerificationFlags.NoFlag" /> is the default value.</exception>
		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x000C0C9B File Offset: 0x000BEE9B
		// (set) Token: 0x06002A3C RID: 10812 RVA: 0x000C0CA3 File Offset: 0x000BEEA3
		public X509VerificationFlags VerificationFlags
		{
			get
			{
				return this.m_verificationFlags;
			}
			set
			{
				if (value < X509VerificationFlags.NoFlag || value > X509VerificationFlags.AllFlags)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[] { "value" }));
				}
				this.m_verificationFlags = value;
			}
		}

		/// <summary>Gets or sets the time for which the chain is to be validated.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> object.</returns>
		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x000C0CE0 File Offset: 0x000BEEE0
		// (set) Token: 0x06002A3E RID: 10814 RVA: 0x000C0CE8 File Offset: 0x000BEEE8
		public DateTime VerificationTime
		{
			get
			{
				return this.m_verificationTime;
			}
			set
			{
				this.m_verificationTime = value;
			}
		}

		/// <summary>Gets or sets the maximum amount of time to be spent during online revocation verification or downloading the certificate revocation list (CRL). A value of <see cref="F:System.TimeSpan.Zero" /> means there are no limits.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> object.</returns>
		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000C0CF1 File Offset: 0x000BEEF1
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x000C0CF9 File Offset: 0x000BEEF9
		public TimeSpan UrlRetrievalTimeout
		{
			get
			{
				return this.m_timeout;
			}
			set
			{
				this.m_timeout = value;
			}
		}

		/// <summary>Gets an object that represents an additional collection of certificates that can be searched by the chaining engine when validating a certificate chain.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> object.</returns>
		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000C0D02 File Offset: 0x000BEF02
		public X509Certificate2Collection ExtraStore
		{
			get
			{
				return this.m_extraStore;
			}
		}

		/// <summary>Resets the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainPolicy" /> members to their default values.</summary>
		// Token: 0x06002A42 RID: 10818 RVA: 0x000C0D0C File Offset: 0x000BEF0C
		public void Reset()
		{
			this.m_applicationPolicy = new OidCollection();
			this.m_certificatePolicy = new OidCollection();
			this.m_revocationMode = X509RevocationMode.Online;
			this.m_revocationFlag = X509RevocationFlag.ExcludeRoot;
			this.m_verificationFlags = X509VerificationFlags.NoFlag;
			this.m_verificationTime = DateTime.Now;
			this.m_timeout = new TimeSpan(0, 0, 0);
			this.m_extraStore = new X509Certificate2Collection();
		}

		// Token: 0x04002605 RID: 9733
		private OidCollection m_applicationPolicy;

		// Token: 0x04002606 RID: 9734
		private OidCollection m_certificatePolicy;

		// Token: 0x04002607 RID: 9735
		private X509RevocationMode m_revocationMode;

		// Token: 0x04002608 RID: 9736
		private X509RevocationFlag m_revocationFlag;

		// Token: 0x04002609 RID: 9737
		private DateTime m_verificationTime;

		// Token: 0x0400260A RID: 9738
		private TimeSpan m_timeout;

		// Token: 0x0400260B RID: 9739
		private X509Certificate2Collection m_extraStore;

		// Token: 0x0400260C RID: 9740
		private X509VerificationFlags m_verificationFlags;
	}
}
