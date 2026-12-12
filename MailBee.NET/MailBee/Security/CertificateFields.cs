using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines certificate fields available for search with <see cref="M:MailBee.Security.CertificateStore.FindCertificates(System.String,MailBee.Security.CertificateFields)" /> method.
	/// <seealso cref="M:MailBee.Security.CertificateStore.FindCertificates(System.String,MailBee.Security.CertificateFields)" />
	/// </summary>
	// Token: 0x0200011E RID: 286
	[Flags]
	public enum CertificateFields
	{
		/// <summary>
		/// Corresponds to <see cref="P:MailBee.Security.Certificate.Name" /> field.
		/// </summary>
		// Token: 0x0400072E RID: 1838
		Name = 1,
		/// <summary>
		/// Corresponds to <see cref="P:MailBee.Security.Certificate.Subject" /> field.
		/// </summary>
		// Token: 0x0400072F RID: 1839
		Subject = 2,
		/// <summary>
		/// Corresponds to <see cref="P:MailBee.Security.Certificate.IssuerDetails" /> field.
		/// </summary>
		// Token: 0x04000730 RID: 1840
		Issuer = 4,
		/// <summary>
		/// Corresponds to <see cref="P:MailBee.Security.Certificate.SerialNumberString" /> field.
		/// </summary>
		// Token: 0x04000731 RID: 1841
		SerialNumber = 8,
		/// <summary>
		/// Corresponds to <see cref="P:MailBee.Security.Certificate.PublicKeyString" /> field.
		/// </summary>
		// Token: 0x04000732 RID: 1842
		PublicKey = 16,
		/// <summary>
		/// Corresponds to <see cref="P:MailBee.Security.Certificate.EmailAddress" /> field.
		/// </summary>
		// Token: 0x04000733 RID: 1843
		EmailAddress = 32,
		/// <summary>
		/// Corresponds to <see cref="P:MailBee.Security.Certificate.Thumbprint" /> field.
		/// </summary>
		// Token: 0x04000734 RID: 1844
		Thumbprint = 64,
		/// <summary>
		/// All of the fields listed above.
		/// </summary>
		// Token: 0x04000735 RID: 1845
		All = 127
	}
}
