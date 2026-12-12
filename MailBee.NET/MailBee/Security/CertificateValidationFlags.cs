using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines flags indicating errors of certificate validation.
	/// <seealso cref="M:MailBee.Security.Certificate.Validate" />
	/// <seealso cref="P:MailBee.Security.ClientServerCertificates.AutoValidation" />
	/// </summary>
	/// <remarks>
	/// <para><see cref="M:MailBee.Security.Certificate.Validate" /> method returns <see cref="T:MailBee.Security.CertificateValidationFlags" /> value
	/// for the given certificate.</para>
	/// <para>When checking S/MIME signatures of e-mail messages, you can use <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> method
	/// which can perform complex verification of the message signature including validating its certificate.</para>
	/// <para>When making SSL connections to mail servers, you can set <see cref="P:MailBee.Security.ClientServerCertificates.AutoValidation" /> property
	/// to tell MailBee to automatically validate the server certificate accordingly the specified criteria and throw
	/// <see cref="T:MailBee.Security.MailBeeCertificateValidationException" /> if the validation process fails for any of the criteria.</para>
	/// </remarks>
	// Token: 0x02000121 RID: 289
	[Flags]
	public enum CertificateValidationFlags
	{
		/// <summary>
		/// No errors.
		/// </summary>
		// Token: 0x04000743 RID: 1859
		None = 0,
		/// <summary>
		/// This certificate or one of the certificates in the certificate chain is not time-valid.
		/// </summary>
		// Token: 0x04000744 RID: 1860
		IsNotTimeValid = 1,
		/// <summary>
		/// Certificates in the chain are not properly time-nested.
		/// </summary>
		// Token: 0x04000745 RID: 1861
		IsNotTimeNested = 2,
		/// <summary>
		/// Trust for this certificate or one of the certificates in the chain has been revoked.
		/// </summary>
		// Token: 0x04000746 RID: 1862
		IsRevoked = 4,
		/// <summary>
		/// The certificate or one of the certificates in the chain does not have a valid signature.
		/// </summary>
		// Token: 0x04000747 RID: 1863
		IsNotSignatureValid = 8,
		/// <summary>
		/// The certificate or the chain is not valid in its proposed usage.
		/// </summary>
		// Token: 0x04000748 RID: 1864
		IsNotValidForUsage = 16,
		/// <summary>
		/// The certificate or the chain is based on an untrusted root.
		/// </summary>
		// Token: 0x04000749 RID: 1865
		IsUntrustedRoot = 32,
		/// <summary>
		/// The revocation status of the certificate or one of the certificates in the chain is unknown.
		/// </summary>
		// Token: 0x0400074A RID: 1866
		RevocationStatusUnknown = 64,
		/// <summary>
		/// One of the certificates in the chain was issued by a certification authority which had certified the original certificate.
		/// </summary>
		// Token: 0x0400074B RID: 1867
		IsCyclic = 128,
		/// <summary>
		/// The certificate chain is not complete.
		/// </summary>
		// Token: 0x0400074C RID: 1868
		IsPartialChain = 65536,
		/// <summary>
		/// A CTL used to create this chain was not time-valid.
		/// </summary>
		// Token: 0x0400074D RID: 1869
		IsNotTimeValidCtl = 131072,
		/// <summary>
		/// A CTL used to create this chain did not have a valid signature.
		/// </summary>
		// Token: 0x0400074E RID: 1870
		IsNotSignatureValidCtl = 262144,
		/// <summary>
		/// A CTL used to create this chain is not valid for this usage.
		/// </summary>
		// Token: 0x0400074F RID: 1871
		IsNotValidForUsageCtl = 524288,
		/// <summary>
		/// Certificate name mismatch.
		/// </summary>
		// Token: 0x04000750 RID: 1872
		NameMismatch = 16777216,
		/// <summary>
		/// All the flags listed above.
		/// </summary>
		// Token: 0x04000751 RID: 1873
		All = 17760447
	}
}
