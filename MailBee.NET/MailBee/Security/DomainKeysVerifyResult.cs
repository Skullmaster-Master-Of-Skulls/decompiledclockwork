using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines the return values of <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" /> method.
	/// </summary>
	/// <remarks>
	/// <para>Some errors are considered a problem with the system running MailBee
	/// and thus by default MailBee will throw <see cref="T:MailBee.Security.MailBeeDomainKeysException" /> in case of such errors.
	/// To suppress exceptions and get all errors as the method's return values, disable
	/// <see cref="P:MailBee.Security.DomainKeys.ThrowExceptions">DomainKeys.ThrowExceptions</see> (or <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions">MailMessage.ThrowExceptions</see>
	/// if you using <see cref="M:MailBee.Mime.MailMessage.DomainKeysVerify">MailMessage.DomainKeysVerify</see> method).</para>
	/// <note>In case of a FIPS-compliant system, enable <see cref="P:MailBee.Global.FipsMode" /> to make MailBee always use FIPS-compliant methods.
	/// If you don't do that, MailBee will fall back to a FIPS-compliant method only after the default method fails, and this degrades performance a bit.
	/// However, in .NET 2.0/3.5 the SHA256 method (which is used in DKIM) is available only as FIPS-noncompliant implementation. On a FIPS system,
	/// it's recommended to always use MailBee.NET.dll for .NET 4.0+ along with the corresponding .NET Framework.</note>
	/// </remarks>
	// Token: 0x02000103 RID: 259
	public enum DomainKeysVerifyResult
	{
		/// <summary>
		/// The DomainKeys signature of the message is valid and up to date.
		/// </summary>
		// Token: 0x040006E3 RID: 1763
		OK,
		/// <summary>
		/// The message is not signed with DomainKeys signature.
		/// </summary>
		// Token: 0x040006E4 RID: 1764
		MessageNotSigned,
		/// <summary>
		/// The DomainKeys signature tag in the message headers is invalid.
		/// </summary>
		// Token: 0x040006E5 RID: 1765
		SignatureInvalidTag,
		/// <summary>
		/// The DomainKeys signature is expired.
		/// </summary>
		// Token: 0x040006E6 RID: 1766
		SignatureExpired,
		/// <summary>
		/// The DomainKeys signature refers to a non-existent sender domain.
		/// </summary>
		// Token: 0x040006E7 RID: 1767
		DomainInvalid,
		/// <summary>
		/// DNS query could not be performed. Perhaps, all <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> (supplied in <i>dnsRequestor</i> parameter
		/// of <see cref="M:MailBee.Security.DomainKeys.Verify(MailBee.Mime.MailMessage,MailBee.SmtpMail.Smtp)" /> method) are dead. By default, MailBee throws <see cref="T:MailBee.Security.MailBeeDomainKeysException" /> in case of this error.
		/// </summary>
		// Token: 0x040006E8 RID: 1768
		DnsQueryFailed,
		/// <summary>
		/// The DomainKeys DNS record of the sender domain is incorrect.
		/// </summary>
		// Token: 0x040006E9 RID: 1769
		DnsEntryInvalidTag,
		/// <summary>
		/// The DomainKeys signature of the message is invalid.
		/// </summary>
		// Token: 0x040006EA RID: 1770
		SignatureInvalid,
		/// <summary>
		/// The public key contained in DomainKeys DNS record of the sender domain has wrong format.
		/// </summary>
		// Token: 0x040006EB RID: 1771
		PublicKeyBadFormat,
		/// <summary>
		/// It's not possible to verify the given DKIM signature because it uses SHA256 while the current system does not support SHA256 algorithm
		/// (usually, in case of .NET Framework prior to 4.0 on a FIPS-enabled system). By default, MailBee throws <see cref="T:MailBee.Security.MailBeeDomainKeysException" /> in case of this error.
		/// With MailBee.NET.dll for .NET 4.0+ this error will never occur, regardless whether Windows operates in FIPS mode or not.
		/// </summary>
		// Token: 0x040006EC RID: 1772
		Sha256NotSupported
	}
}
