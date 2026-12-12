using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines criteria of verification of e-mail message signatures.
	/// <seealso cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" />
	/// </summary>
	/// <remarks>
	/// <para><see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> and <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods of <see cref="T:MailBee.Security.Smime" /> class
	/// can be used to verify message signatures accordingly <see cref="T:MailBee.Security.MessageVerificationFlags" /> criteria.
	/// These methods take <see cref="T:MailBee.Security.MessageVerificationFlags" /> value as one of the input parameters and return another <see cref="T:MailBee.Security.MessageVerificationFlags" />
	/// value as one of the output parameters. The flags which have been set in the input value and remained in the output
	/// value indicate the verification tests which have not passed successfully.</para>
	/// <para>Thus, if certain <see cref="T:MailBee.Security.MessageVerificationFlags" /> was set in the input parameter, the corresponding test will be made
	/// and the resulting value will have the same flag set if the corresponding test failed. This means each flag
	/// has two meanings: as input parameter "what to test" and as output parameter "whether the test failed or succeeded".</para>
	/// <note>Testing whether the signature is <see cref="F:MailBee.Security.MessageVerificationFlags.Untrusted" /> actually checks if the signature certificate
	/// is issued by an organization (certification authority, CA) whose certificate is listed in the store of certification authorities. By default, they are
	/// <see cref="F:MailBee.Security.CertificateStore.IntermediateCA" /> and <see cref="F:MailBee.Security.CertificateStore.RootCA" />. If the valid certificate of the CA is not there,
	/// the certificate of the signature is considered not trusted. You can use <i>extraStore</i> parameter of <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> method to
	/// extend the list of CA stores if the CA certificate of the message signature resides in another location.</note>
	/// </remarks>
	// Token: 0x0200011F RID: 287
	[Flags]
	public enum MessageVerificationFlags
	{
		/// <summary>
		/// No criteria (the message signature successfully passed all the tests or the message was not signed and there were no tests to pass).
		/// </summary>
		// Token: 0x04000737 RID: 1847
		None = 0,
		/// <summary>
		/// The signature or content of the message was altered.
		/// </summary>
		// Token: 0x04000738 RID: 1848
		MessageTampered = 1,
		/// <summary>
		/// The signature of the message is expired.
		/// </summary>
		// Token: 0x04000739 RID: 1849
		SignatureExpired = 2,
		/// <summary>
		/// The e-mail address of the sender (<see cref="P:MailBee.Mime.EmailAddress.Email" /> value of <see cref="P:MailBee.Mime.MailMessage.From">MailMessage.From</see> object)
		/// does not match the <see cref="P:MailBee.Security.Certificate.EmailAddress" /> of the certificate used to sign the message.
		/// </summary>
		// Token: 0x0400073A RID: 1850
		SignerAndSenderDoNotMatch = 4,
		/// <summary>
		/// The certificate used to sign the message is not valid anymore.
		/// </summary>
		// Token: 0x0400073B RID: 1851
		CertificateRevoked = 8,
		/// <summary>
		/// The certificate used to sign the message is not trusted. In other words, it was issued by an organization
		/// which is not trusted itself because its certificate was not found in the certification authorities stores such as
		/// <see cref="F:MailBee.Security.CertificateStore.IntermediateCA" /> or <see cref="F:MailBee.Security.CertificateStore.RootCA" />.
		/// </summary>
		// Token: 0x0400073C RID: 1852
		Untrusted = 16,
		/// <summary>
		/// All the criteria listed above.
		/// </summary>
		// Token: 0x0400073D RID: 1853
		All = 31
	}
}
