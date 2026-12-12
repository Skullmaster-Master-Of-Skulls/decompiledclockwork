using System;

namespace MailBee.AddressCheck
{
	/// <summary>
	/// Defines levels of e-mail address verification.
	/// </summary>
	/// <remarks>
	/// <para>The values of this type can be used as both input parameters (when they define how deeply the e-mail address
	/// check should go) and return values (when they show at which stage the verification procedure failed).</para>
	/// <para>For instance, if you set the desired level of verification to, let's say, <see cref="F:MailBee.AddressCheck.AddressValidationLevel.DnsQuery" />,
	/// it means MailBee will do syntax check and DNS MX query check. If both checks are OK, the return value will be <see cref="F:MailBee.AddressCheck.AddressValidationLevel.OK" />.
	/// Otherwise, the return value will be the level at which the verification failed. For instance, if it failed at syntax check
	/// against a regular expression pattern, the return value will be <see cref="F:MailBee.AddressCheck.AddressValidationLevel.RegexCheck" />.</para>
	/// <note>Use advanced methods of verification (<see cref="F:MailBee.AddressCheck.AddressValidationLevel.SmtpConnection" /> and <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SendAttempt" />) with care.
	/// See below the common pitfalls of e-mail address verification which involves making test SMTP connections.
	/// <list type="bullet">
	/// <item><description>If you're running the check from the machine which does not have a properly configured DNS PTR record (also known as rDNS),
	/// many servers will reject connections from you. Most computers sending spam do not have such DNS records and the lack of it makes other servers think you're a spammer.</description></item>
	/// <item><description>If the IP address of that machine is black-listed in some common RBL databases, you'll get the same results.</description></item>
	/// <item><description>Many servers may indicate some temporary problems even when you try to submit them a valid address. If you got an <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SendAttempt" /> error
	/// for some e-mail address, try to repeat the check in a few hours and if it fails too, next day. Only 3-4 consequtive <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SendAttempt" /> failures can prove that the e-mail address is really dead.
	/// This only applies to <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SendAttempt" /> checks. For instance, if the e-mail address has invalid syntax, this is not gonna change if you try again later.</description></item>
	/// <item><description>Opposite scenario, when <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SendAttempt" /> passes successfully, it still does not guarantee that the e-mail address is correct as some servers
	/// accept any name in their domain as valid address during SMTP session, but later send bounce to the sender. Unfortunately, there is no way to workaround this but to extend
	/// your system with some mailbox where bounces will arrive, you'll parse them, extract invalid addresses and remove them from your database.
	/// MailBee can provide some help with this, see <see cref="T:MailBee.BounceMail.DeliveryStatusParser" /> class for details.</description></item>
	/// </list>
	/// </note>
	/// </remarks>
	// Token: 0x02000089 RID: 137
	public enum AddressValidationLevel
	{
		/// <summary>
		/// Check e-mail address syntax only, via regular experssion (can be customized with
		/// <see cref="P:MailBee.AddressCheck.EmailAddressValidator.RegexPattern" /> property). Very fast and does not make any network queries.
		/// </summary>
		// Token: 0x04000220 RID: 544
		RegexCheck,
		/// <summary>
		/// In addition to syntax check, do DNS MX query against the domain name part of the e-mail address to determine which
		/// SMTP MX server is responsible for delivering e-mail to the given domain.
		/// Slower than just syntax check but more accurate as invalid domains are filtered out.
		/// </summary>
		// Token: 0x04000221 RID: 545
		DnsQuery,
		/// <summary>
		/// In addition to the previous option, make an attempt to connect to the SMTP MX server determined at the previous stage.
		/// If multiple MX servers have been detected and the server having the highest priority is not responding, will also try other MXes of this domain,
		/// in accordance with their priorities. Slower than just a DNS MX check but more accurate as it filters out the domains with dead SMTP MX servers.
		/// </summary>
		// Token: 0x04000222 RID: 546
		SmtpConnection,
		/// <summary>
		/// This method not just connects to SMTP MX server but also submits the sender and recipient (where the recipients is the e-mail address being examined)
		/// to that MX server. The slowest and the most accurate method.
		/// </summary>
		// Token: 0x04000223 RID: 547
		SendAttempt,
		/// <summary>
		/// <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.String)" /> method returns this value when the e-mail address check passed successfully.
		/// Has the same meaning for <see cref="P:MailBee.AddressCheck.VerifiedEventArgs.Result" /> property of <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> event.
		/// </summary>
		// Token: 0x04000224 RID: 548
		OK
	}
}
