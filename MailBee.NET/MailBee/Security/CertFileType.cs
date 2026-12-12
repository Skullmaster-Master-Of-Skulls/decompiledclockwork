using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines types of certificate files and data.
	/// <seealso cref="M:MailBee.Security.Certificate.SaveToFile(System.String,MailBee.Security.CertFileType,System.String)" />
	/// </summary>
	/// <remarks>To open a certificate file of a certain type, use
	/// <see cref="M:MailBee.Security.Certificate.#ctor(System.String,MailBee.Security.CertFileType,System.String)">Certificate(string, CertFileType, string)</see>
	/// constructor. To open a certificate from memory, use
	/// <see cref="M:MailBee.Security.Certificate.#ctor(System.Byte[],MailBee.Security.CertFileType,System.String)">Certificate(byte[], CertFileType, string)</see>
	/// constructor. To save an existing certificate into a file of a certain type, use
	/// <see cref="M:MailBee.Security.Certificate.SaveToFile(System.String,MailBee.Security.CertFileType,System.String)" /> method.</remarks>
	// Token: 0x02000120 RID: 288
	public enum CertFileType
	{
		/// <summary>
		/// The certificate file or data in X.509 format (.CER file). May contain public key only.
		/// </summary>
		// Token: 0x0400073F RID: 1855
		Cer,
		/// <summary>
		/// The certificate file or data in PKCS #7 format (.P7B file). May contain public key only.
		/// </summary>
		// Token: 0x04000740 RID: 1856
		P7b,
		/// <summary>
		/// The certificate file or data in Personal Information Exchange format (.PFX file). May contain both public and private keys.
		/// </summary>
		// Token: 0x04000741 RID: 1857
		Pfx
	}
}
