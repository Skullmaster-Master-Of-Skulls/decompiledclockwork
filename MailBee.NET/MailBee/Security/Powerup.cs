using System;
using a;

namespace MailBee.Security
{
	/// <summary>
	/// Explains which features of MailBee.Security namespace require Security license.
	/// </summary>
	/// <remarks>
	/// Some features of MailBee.Security namespace become available for use only if MailBee.NET Security is specifically licensed
	/// (the license key is set in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property includes Security license).
	/// With Security fully unlocked, the developer can:
	/// <list type="bullet">
	/// <item><description>Assign client certificate when connecting to SSL-enabled mail server</description></item>
	/// <item><description>Examine the certificate of the SSL-enabled mail server</description></item>
	/// <item><description>Use S/MIME facilities, access certificates and certificate stores</description></item>
	/// <item><description>Impersonate another user account</description></item>
	/// </list>
	/// The only MailBee.Security feature which works even if Security license is not unlocked is the ability to
	/// connect to SSL-enabled mail servers. The application, however, will be unable to set or examine certificates
	/// involved in SSL handshake procedure.
	/// </remarks>
	// Token: 0x02000108 RID: 264
	public class Powerup
	{
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.Security.Powerup" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed.</exception>
		/// <remarks>
		/// <para>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</para>
		/// <para>This class on its own does not have any useful features. It mainly supports the licensing infrastructure.
		/// For instance, it lets you check how many days you still have in trial mode.</para>
		/// <note>You can avoid using <see cref="T:MailBee.Security.Powerup" /> class and unlock <see cref="T:MailBee.Security.Smime" /> and <see cref="T:MailBee.Security.Impersonation" />classes in Security namespace directly, by supplying the license key right in their constructor.
		/// See <see cref="M:MailBee.Security.Smime.#ctor(System.String)" /> and <see cref="M:MailBee.Security.Impersonation.#ctor(System.String)" /> constructors.</note>
		/// </remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.Security.Powerup" /> class.</overloads>
		// Token: 0x060008E7 RID: 2279 RVA: 0x00029DE5 File Offset: 0x00028DE5
		public Powerup()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.Security.Powerup" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed and the supplied license key is invalid.</exception>
		/// <remarks>This class on its own does not have any useful features. It mainly supports the licensing infrastructure.
		/// For instance, it lets you check how many days you still have in trial mode.
		/// <note>You can avoid using <see cref="T:MailBee.Security.Powerup" /> class and unlock <see cref="T:MailBee.Security.Smime" /> and <see cref="T:MailBee.Security.Impersonation" />classes in Security namespace directly, by supplying the license key right in their constructor.
		/// See <see cref="M:MailBee.Security.Smime.#ctor(System.String)" /> and <see cref="M:MailBee.Security.Impersonation.#ctor(System.String)" /> constructors.</note>
		/// </remarks>
		// Token: 0x060008E8 RID: 2280 RVA: 0x00029DEE File Offset: 0x00028DEE
		public Powerup(string licenseKey)
		{
			Powerup.a(licenseKey);
		}

		/// <summary>
		/// Assigns the license key.
		/// </summary>
		/// <value>A string value which contains the license key which unlocks Security Powerup.
		/// This property is write-only.</value>
		/// <exception cref="T:MailBee.MailBeeLicenseException">The license key is invalid.</exception>
		/// <remarks>
		/// <para>You can unlock Security Powerup by either setting this property to the valid
		/// permanent or trial license key or by adding MailBee.Security.Powerup.LicenseKey key
		/// in app.config, web.config, or machine.config file.</para>
		/// <para>This property is static (<b>Shared</b> in Visual Basic). If not set in the
		/// config file, this property must be set before any method or property or constructor
		/// which may check it gets called.</para>
		/// </remarks>
		/// <remarks>
		/// This property is obsolete. Use <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> instead.
		/// </remarks>
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00029DFC File Offset: 0x00028DFC
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x00029E08 File Offset: 0x00028E08
		[Obsolete("This property is obsolete. Use MailBee.Global.LicenseKey instead.")]
		public static string LicenseKey
		{
			get
			{
				return Resources.Instance.LicenseKeyIsWriteOnlyWarning;
			}
			set
			{
				Global.u = bn.a(value, typeof(Powerup));
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00029E1F File Offset: 0x00028E1F
		internal static bm License
		{
			get
			{
				return Global.u;
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00029E26 File Offset: 0x00028E26
		internal static void a(string A_0)
		{
			Global.a(typeof(Powerup), A_0);
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value indicating the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x00029E38 File Offset: 0x00028E38
		public int TrialDaysLeft
		{
			get
			{
				return Global.u.b();
			}
		}
	}
}
