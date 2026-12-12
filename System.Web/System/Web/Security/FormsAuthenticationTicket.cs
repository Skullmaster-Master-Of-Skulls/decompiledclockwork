using System;
using System.Runtime.Serialization;

namespace System.Web.Security
{
	/// <summary>Provides access to properties and values of the ticket used with forms authentication to identify users. This class cannot be inherited.</summary>
	// Token: 0x020005E0 RID: 1504
	[Serializable]
	public sealed class FormsAuthenticationTicket
	{
		/// <summary>Gets the version number of the ticket.</summary>
		/// <returns>The version number of the ticket. The default is 2.</returns>
		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x06004BFE RID: 19454 RVA: 0x001038AC File Offset: 0x00101AAC
		public int Version
		{
			get
			{
				return this._Version;
			}
		}

		/// <summary>Gets the user name associated with the forms-authentication ticket.</summary>
		/// <returns>The user name associated with the forms-authentication ticket.</returns>
		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x06004BFF RID: 19455 RVA: 0x001038B4 File Offset: 0x00101AB4
		public string Name
		{
			get
			{
				return this._Name;
			}
		}

		/// <summary>Gets the local date and time at which the forms-authentication ticket expires.</summary>
		/// <returns>The <see cref="T:System.DateTime" /> at which the forms-authentication ticket expires.</returns>
		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x06004C00 RID: 19456 RVA: 0x001038BC File Offset: 0x00101ABC
		public DateTime Expiration
		{
			get
			{
				return this._Expiration;
			}
		}

		/// <summary>Gets the local date and time at which the forms-authentication ticket was originally issued.</summary>
		/// <returns>The <see cref="T:System.DateTime" /> when the forms-authentication ticket was originally issued.</returns>
		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x06004C01 RID: 19457 RVA: 0x001038C4 File Offset: 0x00101AC4
		public DateTime IssueDate
		{
			get
			{
				return this._IssueDate;
			}
		}

		/// <summary>Gets a value indicating whether the cookie that contains the forms-authentication ticket information is persistent.</summary>
		/// <returns>
		///     <see langword="true" /> if a durable cookie (a cookie that is saved across browser sessions) was issued; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x06004C02 RID: 19458 RVA: 0x001038CC File Offset: 0x00101ACC
		public bool IsPersistent
		{
			get
			{
				return this._IsPersistent;
			}
		}

		/// <summary>Gets a value indicating whether the forms-authentication ticket has expired.</summary>
		/// <returns>
		///     <see langword="true" /> if the forms-authentication ticket has expired; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x06004C03 RID: 19459 RVA: 0x001038D4 File Offset: 0x00101AD4
		public bool Expired
		{
			get
			{
				return this.ExpirationUtc < DateTime.UtcNow;
			}
		}

		/// <summary>Gets a user-specific string stored with the ticket.</summary>
		/// <returns>A user-specific string stored with the ticket. The default is an empty string ("").</returns>
		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x06004C04 RID: 19460 RVA: 0x001038E6 File Offset: 0x00101AE6
		public string UserData
		{
			get
			{
				return this._UserData;
			}
		}

		/// <summary>Gets the cookie path for the forms-authentication ticket.</summary>
		/// <returns>The cookie path for the forms-authentication ticket.</returns>
		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x06004C05 RID: 19461 RVA: 0x001038EE File Offset: 0x00101AEE
		public string CookiePath
		{
			get
			{
				return this._CookiePath;
			}
		}

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06004C06 RID: 19462 RVA: 0x001038F8 File Offset: 0x00101AF8
		internal DateTime ExpirationUtc
		{
			get
			{
				if (!this._ExpirationUtcHasValue)
				{
					return this.Expiration.ToUniversalTime();
				}
				return this._ExpirationUtc;
			}
		}

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x06004C07 RID: 19463 RVA: 0x00103924 File Offset: 0x00101B24
		internal DateTime IssueDateUtc
		{
			get
			{
				if (!this._IssueDateUtcHasValue)
				{
					return this.IssueDate.ToUniversalTime();
				}
				return this._IssueDateUtc;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.FormsAuthenticationTicket" /> class with cookie name, version, expiration date, issue date, persistence, and user-specific data. The cookie path is set to the default value established in the application's configuration file.</summary>
		/// <param name="version">The version number of the ticket.</param>
		/// <param name="name">The user name associated with the ticket.</param>
		/// <param name="issueDate">The local date and time at which the ticket was issued.</param>
		/// <param name="expiration">The local date and time at which the ticket expires.</param>
		/// <param name="isPersistent">
		///       <see langword="true" /> if the ticket will be stored in a persistent cookie (saved across browser sessions); otherwise, <see langword="false" />. If the ticket is stored in the URL, this value is ignored.</param>
		/// <param name="userData">The user-specific data to be stored with the ticket.</param>
		// Token: 0x06004C08 RID: 19464 RVA: 0x0010394E File Offset: 0x00101B4E
		public FormsAuthenticationTicket(int version, string name, DateTime issueDate, DateTime expiration, bool isPersistent, string userData)
		{
			this._Version = version;
			this._Name = name;
			this._Expiration = expiration;
			this._IssueDate = issueDate;
			this._IsPersistent = isPersistent;
			this._UserData = userData;
			this._CookiePath = FormsAuthentication.FormsCookiePath;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.FormsAuthenticationTicket" /> class with cookie name, version, directory path, issue date, expiration date, persistence, and user-defined data.</summary>
		/// <param name="version">The version number of the ticket. </param>
		/// <param name="name">The user name associated with the ticket. </param>
		/// <param name="issueDate">The local date and time at which the ticket was issued. </param>
		/// <param name="expiration">The local date and time at which the ticket expires. </param>
		/// <param name="isPersistent">
		///       <see langword="true" /> if the ticket will be stored in a persistent cookie (saved across browser sessions); otherwise, <see langword="false" />. If the ticket is stored in the URL, this value is ignored.</param>
		/// <param name="userData">The user-specific data to be stored with the ticket. </param>
		/// <param name="cookiePath">The path for the ticket when stored in a cookie. </param>
		// Token: 0x06004C09 RID: 19465 RVA: 0x0010398E File Offset: 0x00101B8E
		public FormsAuthenticationTicket(int version, string name, DateTime issueDate, DateTime expiration, bool isPersistent, string userData, string cookiePath)
		{
			this._Version = version;
			this._Name = name;
			this._Expiration = expiration;
			this._IssueDate = issueDate;
			this._IsPersistent = isPersistent;
			this._UserData = userData;
			this._CookiePath = cookiePath;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.FormsAuthenticationTicket" /> class using a cookie name and expiration information.</summary>
		/// <param name="name">The user name associated with the ticket.</param>
		/// <param name="isPersistent">
		///       <see langword="true" /> if the ticket will be stored in a persistent cookie (saved across browser sessions); otherwise, <see langword="false" />. If the ticket is stored in the URL, this value is ignored.</param>
		/// <param name="timeout">The time, in minutes, for which the authentication ticket is valid.</param>
		// Token: 0x06004C0A RID: 19466 RVA: 0x001039CC File Offset: 0x00101BCC
		public FormsAuthenticationTicket(string name, bool isPersistent, int timeout)
		{
			this._Version = 2;
			this._Name = name;
			this._IssueDateUtcHasValue = true;
			this._IssueDateUtc = DateTime.UtcNow;
			this._IssueDate = DateTime.Now;
			this._IsPersistent = isPersistent;
			this._UserData = "";
			this._ExpirationUtcHasValue = true;
			this._ExpirationUtc = this._IssueDateUtc.AddMinutes((double)timeout);
			this._Expiration = this._IssueDate.AddMinutes((double)timeout);
			this._CookiePath = FormsAuthentication.FormsCookiePath;
		}

		// Token: 0x06004C0B RID: 19467 RVA: 0x00103A54 File Offset: 0x00101C54
		internal static FormsAuthenticationTicket FromUtc(int version, string name, DateTime issueDateUtc, DateTime expirationUtc, bool isPersistent, string userData, string cookiePath)
		{
			return new FormsAuthenticationTicket(version, name, issueDateUtc.ToLocalTime(), expirationUtc.ToLocalTime(), isPersistent, userData, cookiePath)
			{
				_IssueDateUtcHasValue = true,
				_IssueDateUtc = issueDateUtc,
				_ExpirationUtcHasValue = true,
				_ExpirationUtc = expirationUtc
			};
		}

		// Token: 0x040028E3 RID: 10467
		private int _Version;

		// Token: 0x040028E4 RID: 10468
		private string _Name;

		// Token: 0x040028E5 RID: 10469
		private DateTime _Expiration;

		// Token: 0x040028E6 RID: 10470
		private DateTime _IssueDate;

		// Token: 0x040028E7 RID: 10471
		private bool _IsPersistent;

		// Token: 0x040028E8 RID: 10472
		private string _UserData;

		// Token: 0x040028E9 RID: 10473
		private string _CookiePath;

		// Token: 0x040028EA RID: 10474
		[OptionalField(VersionAdded = 2)]
		private int _InternalVersion;

		// Token: 0x040028EB RID: 10475
		[OptionalField(VersionAdded = 2)]
		private byte[] _InternalData;

		// Token: 0x040028EC RID: 10476
		[NonSerialized]
		private bool _ExpirationUtcHasValue;

		// Token: 0x040028ED RID: 10477
		[NonSerialized]
		private DateTime _ExpirationUtc;

		// Token: 0x040028EE RID: 10478
		[NonSerialized]
		private bool _IssueDateUtcHasValue;

		// Token: 0x040028EF RID: 10479
		[NonSerialized]
		private DateTime _IssueDateUtc;
	}
}
