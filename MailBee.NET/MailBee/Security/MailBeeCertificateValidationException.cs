using System;
using System.Runtime.Serialization;

namespace MailBee.Security
{
	/// <summary>
	/// The exception which is thrown during TLS/SSL handshake when automatic certificate validation is enabled and
	/// the server certificate does not pass the specified validation conditions.
	/// <seealso cref="P:MailBee.Security.ClientServerCertificates.AutoValidation" />
	/// </summary>
	/// <remarks>To determine the exact conditions which failed to be met during validation, use <see cref="P:MailBee.Security.MailBeeCertificateValidationException.Status" /> property.</remarks>
	/// <example>The example is available in <see cref="T:MailBee.Security.ClientServerCertificates" /> topic.</example>
	// Token: 0x02000116 RID: 278
	[Serializable]
	public class MailBeeCertificateValidationException : MailBeeCertificateException
	{
		// Token: 0x0600091B RID: 2331 RVA: 0x0002A0FC File Offset: 0x000290FC
		internal MailBeeCertificateValidationException(CertificateValidationFlags A_0)
			: base(1110)
		{
			this._status = A_0;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0002A110 File Offset: 0x00029110
		protected MailBeeCertificateValidationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// A set of flags which indicate the validation conditions which have not been met during validation
		/// of the server certificate.
		/// </summary>
		/// <value>A bitwise combination of <see cref="T:MailBee.Security.CertificateValidationFlags" /> which indicate the problems with the server certificate.</value>
		/// <remarks>This value lists all <see cref="T:MailBee.Security.CertificateValidationFlags" /> the validation has failed for, regardless if
		/// <see cref="P:MailBee.Security.ClientServerCertificates.AutoValidation" /> property value listed them or not. For instance, if
		/// <see cref="P:MailBee.Security.ClientServerCertificates.AutoValidation" /> value was <see cref="F:MailBee.Security.CertificateValidationFlags.IsNotTimeValid" />
		/// and the validation process found that all the certificate fields are invalid (not just its datetime), <see cref="P:MailBee.Security.MailBeeCertificateValidationException.Status" />
		/// property will return <see cref="F:MailBee.Security.CertificateValidationFlags.All" />,
		/// not just <see cref="F:MailBee.Security.CertificateValidationFlags.IsNotTimeValid" />.
		/// Thus, <see cref="P:MailBee.Security.ClientServerCertificates.AutoValidation" /> only controls whether the exception should be thrown if certain
		/// validation conditions are not met but it does not affect the returned value of <see cref="P:MailBee.Security.MailBeeCertificateValidationException.Status" /> property.</remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.ClientServerCertificates" /> topic.</example>
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0002A11A File Offset: 0x0002911A
		public CertificateValidationFlags Status
		{
			get
			{
				return this._status;
			}
		}

		// Token: 0x0400070D RID: 1805
		private CertificateValidationFlags _status;
	}
}
