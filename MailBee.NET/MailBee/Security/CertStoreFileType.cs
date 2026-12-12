using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines types of certificate store files.
	/// </summary>
	/// <remarks>
	/// To save a certificate store into a file of a certain type, use <see cref="M:MailBee.Security.CertificateStore.SaveToFile(System.String,MailBee.Security.CertStoreFileType,System.String)" /> method.
	/// </remarks>
	// Token: 0x0200011C RID: 284
	public enum CertStoreFileType
	{
		/// <summary>
		/// Serialized storage (.SST file). May contain certificates with public keys only.
		/// </summary>
		// Token: 0x04000726 RID: 1830
		Sst = 1,
		/// <summary>
		/// PKCS #7 signed message (.P7B file). May contain certificates with public keys only.
		/// </summary>
		// Token: 0x04000727 RID: 1831
		P7b,
		/// <summary>
		/// Personal Information Exchange (.PFX, PKCS #12, .P12 file). May contain certificates with public and private keys and can be protected with a password.
		/// </summary>
		// Token: 0x04000728 RID: 1832
		Pfx
	}
}
