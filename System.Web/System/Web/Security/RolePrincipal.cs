using System;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Claims;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web.Hosting;
using System.Web.Security.Cryptography;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Represents security information for the current HTTP request, including role membership. This class cannot be inherited.</summary>
	// Token: 0x020005F3 RID: 1523
	[Serializable]
	public class RolePrincipal : ClaimsPrincipal, ISerializable
	{
		/// <summary>Instantiates a <see cref="T:System.Web.Security.RolePrincipal" /> object for the specified <paramref name="identity" /> with role information from the specified <paramref name="encryptedTicket" />.</summary>
		/// <param name="identity">The user identity to create the <see cref="T:System.Web.Security.RolePrincipal" /> for.</param>
		/// <param name="encryptedTicket">A string that contains encrypted role information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="identity" /> is <see langword="null" />.-or-
		///         <paramref name="encryptedTicket" /> is <see langword="null" />.</exception>
		// Token: 0x06004CC3 RID: 19651 RVA: 0x00106528 File Offset: 0x00104728
		public RolePrincipal(IIdentity identity, string encryptedTicket)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (encryptedTicket == null)
			{
				throw new ArgumentNullException("encryptedTicket");
			}
			this._Identity = identity;
			this._ProviderName = Roles.Provider.Name;
			if (identity.IsAuthenticated)
			{
				this.InitFromEncryptedTicket(encryptedTicket);
				return;
			}
			this.Init();
		}

		/// <summary>Instantiates a <see cref="T:System.Web.Security.RolePrincipal" /> object for the specified <paramref name="identity" />.</summary>
		/// <param name="identity">The user identity to create the <see cref="T:System.Web.Security.RolePrincipal" /> for.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="identity" /> is <see langword="null" />.</exception>
		// Token: 0x06004CC4 RID: 19652 RVA: 0x00106584 File Offset: 0x00104784
		public RolePrincipal(IIdentity identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			this._Identity = identity;
			this.Init();
		}

		/// <summary>Instantiates a <see cref="T:System.Web.Security.RolePrincipal" /> object for the specified <paramref name="identity" /> using the specified <paramref name="providerName" />.</summary>
		/// <param name="providerName">The name of the role provider for the user.</param>
		/// <param name="identity">The user identity to create the <see cref="T:System.Web.Security.RolePrincipal" /> for.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="identity" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="providerName" /> is <see langword="null" />.-or-
		///         <paramref name="providerName" /> refers to a role provider that does not exist in the configuration for the application.</exception>
		// Token: 0x06004CC5 RID: 19653 RVA: 0x001065A8 File Offset: 0x001047A8
		public RolePrincipal(string providerName, IIdentity identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (providerName == null)
			{
				throw new ArgumentException(SR.GetString("Role_provider_name_invalid"), "providerName");
			}
			this._ProviderName = providerName;
			if (Roles.Providers[providerName] == null)
			{
				throw new ArgumentException(SR.GetString("Role_provider_name_invalid"), "providerName");
			}
			this._Identity = identity;
			this.Init();
		}

		/// <summary>Instantiates a <see cref="T:System.Web.Security.RolePrincipal" /> object for the specified <paramref name="identity" /> using the specified <paramref name="providerName" /> and role information from the specified <paramref name="encryptedTicket" />.</summary>
		/// <param name="providerName">The name of the role provider for the user.</param>
		/// <param name="identity">The user identity to create the <see cref="T:System.Web.Security.RolePrincipal" /> for.</param>
		/// <param name="encryptedTicket">A string that contains encrypted role information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="identity" /> is <see langword="null" />.-or-
		///         <paramref name="encryptedTicket" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="providerName" /> is <see langword="null" />.-or-
		///         <paramref name="providerName" /> refers to a role provider that does not exist in the configuration for the application.</exception>
		// Token: 0x06004CC6 RID: 19654 RVA: 0x00106618 File Offset: 0x00104818
		public RolePrincipal(string providerName, IIdentity identity, string encryptedTicket)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (encryptedTicket == null)
			{
				throw new ArgumentNullException("encryptedTicket");
			}
			if (providerName == null)
			{
				throw new ArgumentException(SR.GetString("Role_provider_name_invalid"), "providerName");
			}
			this._ProviderName = providerName;
			if (Roles.Providers[this._ProviderName] == null)
			{
				throw new ArgumentException(SR.GetString("Role_provider_name_invalid"), "providerName");
			}
			this._Identity = identity;
			if (identity.IsAuthenticated)
			{
				this.InitFromEncryptedTicket(encryptedTicket);
				return;
			}
			this.Init();
		}

		// Token: 0x06004CC7 RID: 19655 RVA: 0x001066AC File Offset: 0x001048AC
		private void InitFromEncryptedTicket(string encryptedTicket)
		{
			if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
			{
				EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_BEGIN, HttpContext.Current.WorkerRequest);
			}
			if (!string.IsNullOrEmpty(encryptedTicket))
			{
				byte[] array = CookieProtectionHelper.Decode(Roles.CookieProtectionValue, encryptedTicket, Purpose.RolePrincipal_Ticket);
				if (array != null)
				{
					RolePrincipal rolePrincipal = null;
					MemoryStream memoryStream = null;
					try
					{
						memoryStream = new MemoryStream(array);
						rolePrincipal = new BinaryFormatter().Deserialize(memoryStream) as RolePrincipal;
					}
					catch
					{
					}
					finally
					{
						memoryStream.Close();
					}
					if (rolePrincipal != null && StringUtil.EqualsIgnoreCase(rolePrincipal._Username, this._Identity.Name) && StringUtil.EqualsIgnoreCase(rolePrincipal._ProviderName, this._ProviderName) && !(DateTime.UtcNow > rolePrincipal._ExpireDate))
					{
						this._Version = rolePrincipal._Version;
						this._ExpireDate = rolePrincipal._ExpireDate;
						this._IssueDate = rolePrincipal._IssueDate;
						this._IsRoleListCached = rolePrincipal._IsRoleListCached;
						this._CachedListChanged = false;
						this._Username = rolePrincipal._Username;
						this._Roles = rolePrincipal._Roles;
						this.RenewIfOld();
						if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
						{
							EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_END, HttpContext.Current.WorkerRequest, "RolePrincipal", this._Identity.Name);
						}
						return;
					}
				}
			}
			this.Init();
			this._CachedListChanged = true;
			if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
			{
				EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_END, HttpContext.Current.WorkerRequest, "RolePrincipal", this._Identity.Name);
			}
		}

		// Token: 0x06004CC8 RID: 19656 RVA: 0x00106868 File Offset: 0x00104A68
		private void Init()
		{
			this._Version = 1;
			this._IssueDate = DateTime.UtcNow;
			this._ExpireDate = DateTime.UtcNow.AddMinutes((double)Roles.CookieTimeout);
			this._IsRoleListCached = false;
			this._CachedListChanged = false;
			if (this._ProviderName == null)
			{
				this._ProviderName = Roles.Provider.Name;
			}
			if (this._Roles == null)
			{
				this._Roles = new HybridDictionary(true);
			}
			if (this._Identity != null)
			{
				this._Username = this._Identity.Name;
			}
			this.AddIdentityAttachingRoles(this._Identity);
		}

		// Token: 0x06004CC9 RID: 19657 RVA: 0x00106900 File Offset: 0x00104B00
		[SecuritySafeCritical]
		private void AddIdentityAttachingRoles(IIdentity identity)
		{
			ClaimsIdentity claimsIdentity;
			if (identity is ClaimsIdentity)
			{
				claimsIdentity = (identity as ClaimsIdentity).Clone();
			}
			else
			{
				claimsIdentity = new ClaimsIdentity(identity);
			}
			this.AttachRoleClaims(claimsIdentity);
			base.AddIdentity(claimsIdentity);
		}

		// Token: 0x06004CCA RID: 19658 RVA: 0x0010693C File Offset: 0x00104B3C
		[SecuritySafeCritical]
		private void AttachRoleClaims(ClaimsIdentity claimsIdentity)
		{
			RoleClaimProvider roleClaimProvider = new RoleClaimProvider(this, claimsIdentity);
			if (RolePrincipal.s_type == null)
			{
				RolePrincipal.s_type = typeof(DynamicRoleClaimProvider);
			}
			RolePrincipal.s_type.InvokeMember("AddDynamicRoleClaims", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { claimsIdentity, roleClaimProvider.Claims }, CultureInfo.InvariantCulture);
		}

		/// <summary>Gets the version number of the roles cookie.</summary>
		/// <returns>The version number of the roles cookie.</returns>
		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x06004CCB RID: 19659 RVA: 0x0010699C File Offset: 0x00104B9C
		public int Version
		{
			get
			{
				return this._Version;
			}
		}

		/// <summary>Gets the date and time when the roles cookie will expire.</summary>
		/// <returns>The <see cref="T:System.DateTime" /> value when the roles cookie will expire.</returns>
		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x06004CCC RID: 19660 RVA: 0x001069A4 File Offset: 0x00104BA4
		public DateTime ExpireDate
		{
			get
			{
				return this._ExpireDate.ToLocalTime();
			}
		}

		/// <summary>Gets the date and time that the roles cookie was issued.</summary>
		/// <returns>The <see cref="T:System.DateTime" /> that the roles cookie was issued.</returns>
		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x06004CCD RID: 19661 RVA: 0x001069B1 File Offset: 0x00104BB1
		public DateTime IssueDate
		{
			get
			{
				return this._IssueDate.ToLocalTime();
			}
		}

		/// <summary>Gets a value indicating whether the roles cookie has expired.</summary>
		/// <returns>
		///     <see langword="true" /> if the roles cookie has expired; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001699 RID: 5785
		// (get) Token: 0x06004CCE RID: 19662 RVA: 0x001069BE File Offset: 0x00104BBE
		public bool Expired
		{
			get
			{
				return this._ExpireDate < DateTime.UtcNow;
			}
		}

		/// <summary>Gets the path for the cached role names cookie.</summary>
		/// <returns>The path of the cookie where role names are cached. The default is /.</returns>
		// Token: 0x1700169A RID: 5786
		// (get) Token: 0x06004CCF RID: 19663 RVA: 0x001069D0 File Offset: 0x00104BD0
		public string CookiePath
		{
			get
			{
				return Roles.CookiePath;
			}
		}

		/// <summary>Gets the security identity for the current HTTP request.</summary>
		/// <returns>The security identity for the current HTTP request.</returns>
		// Token: 0x1700169B RID: 5787
		// (get) Token: 0x06004CD0 RID: 19664 RVA: 0x001069D7 File Offset: 0x00104BD7
		public override IIdentity Identity
		{
			get
			{
				return this._Identity;
			}
		}

		/// <summary>Gets a value indicating whether the list of roles for the user has been cached in a cookie.</summary>
		/// <returns>
		///     <see langword="true" /> if role names are cached in a cookie; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700169C RID: 5788
		// (get) Token: 0x06004CD1 RID: 19665 RVA: 0x001069DF File Offset: 0x00104BDF
		public bool IsRoleListCached
		{
			get
			{
				return this._IsRoleListCached;
			}
		}

		/// <summary>Gets a value indicating whether the list of role names cached with the <see cref="T:System.Web.Security.RolePrincipal" /> object has been modified.</summary>
		/// <returns>
		///     <see langword="true" /> if the list of role names cached with the <see cref="T:System.Web.Security.RolePrincipal" /> object has been modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x06004CD2 RID: 19666 RVA: 0x001069E7 File Offset: 0x00104BE7
		public bool CachedListChanged
		{
			get
			{
				return this._CachedListChanged;
			}
		}

		/// <summary>Gets the name of the role provider that stores and retrieves role information for the user.</summary>
		/// <returns>The name of the role provider that stores and retrieves role information for the user.</returns>
		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x06004CD3 RID: 19667 RVA: 0x001069EF File Offset: 0x00104BEF
		public string ProviderName
		{
			get
			{
				return this._ProviderName;
			}
		}

		/// <summary>Returns the role information cached with the <see cref="T:System.Web.Security.RolePrincipal" /> object encrypted based on the <see cref="P:System.Web.Security.Roles.CookieProtectionValue" />.</summary>
		/// <returns>The role information cached with the <see cref="T:System.Web.Security.RolePrincipal" /> object encrypted based on the <see cref="P:System.Web.Security.Roles.CookieProtectionValue" />.</returns>
		// Token: 0x06004CD4 RID: 19668 RVA: 0x001069F8 File Offset: 0x00104BF8
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public string ToEncryptedTicket()
		{
			if (!Roles.Enabled)
			{
				return null;
			}
			if (this._Identity != null && !this._Identity.IsAuthenticated)
			{
				return null;
			}
			if (this._Identity == null && string.IsNullOrEmpty(this._Username))
			{
				return null;
			}
			if (this._Roles.Count > Roles.MaxCachedResults)
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = null;
			IIdentity identity = this._Identity;
			try
			{
				this._Identity = null;
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				bool serializingForCookie = RolePrincipal._serializingForCookie;
				try
				{
					RolePrincipal._serializingForCookie = true;
					binaryFormatter.Serialize(memoryStream, this);
				}
				finally
				{
					RolePrincipal._serializingForCookie = serializingForCookie;
				}
				array = memoryStream.ToArray();
			}
			finally
			{
				memoryStream.Close();
				this._Identity = identity;
			}
			return CookieProtectionHelper.Encode(Roles.CookieProtectionValue, array, Purpose.RolePrincipal_Ticket);
		}

		// Token: 0x06004CD5 RID: 19669 RVA: 0x00106AD0 File Offset: 0x00104CD0
		private void RenewIfOld()
		{
			if (!Roles.CookieSlidingExpiration)
			{
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			TimeSpan timeSpan = utcNow - this._IssueDate;
			TimeSpan timeSpan2 = this._ExpireDate - utcNow;
			if (timeSpan2 > timeSpan)
			{
				return;
			}
			this._ExpireDate = utcNow + (this._ExpireDate - this._IssueDate);
			this._IssueDate = utcNow;
			this._CachedListChanged = true;
		}

		/// <summary>Gets a list of roles that the <see cref="T:System.Web.Security.RolePrincipal" /> is a member of.</summary>
		/// <returns>The list of roles that the <see cref="T:System.Web.Security.RolePrincipal" /> is a member of.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see cref="P:System.Web.Security.RolePrincipal.Identity" /> property is <see langword="null" />.</exception>
		// Token: 0x06004CD6 RID: 19670 RVA: 0x00106B3C File Offset: 0x00104D3C
		public string[] GetRoles()
		{
			if (this._Identity == null)
			{
				throw new ProviderException(SR.GetString("Role_Principal_not_fully_constructed"));
			}
			if (!this._Identity.IsAuthenticated)
			{
				return new string[0];
			}
			string[] array;
			if (!this._IsRoleListCached || !this._GetRolesCalled)
			{
				this._Roles.Clear();
				array = Roles.Providers[this._ProviderName].GetRolesForUser(this.Identity.Name);
				foreach (string text in array)
				{
					if (this._Roles[text] == null)
					{
						this._Roles.Add(text, string.Empty);
					}
				}
				this._IsRoleListCached = true;
				this._CachedListChanged = true;
				this._GetRolesCalled = true;
				return array;
			}
			array = new string[this._Roles.Count];
			int num = 0;
			foreach (object obj in this._Roles.Keys)
			{
				string text2 = (string)obj;
				array[num++] = text2;
			}
			return array;
		}

		/// <summary>Gets a value indicating whether the user represented by the <see cref="T:System.Web.Security.RolePrincipal" /> is in the specified role.</summary>
		/// <param name="role">The role to search for.</param>
		/// <returns>
		///     <see langword="true" /> if user represented by the <see cref="T:System.Web.Security.RolePrincipal" /> is in the specified role; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see cref="P:System.Web.Security.RolePrincipal.Identity" /> property is <see langword="null" />.</exception>
		// Token: 0x06004CD7 RID: 19671 RVA: 0x00106C70 File Offset: 0x00104E70
		public override bool IsInRole(string role)
		{
			if (this._Identity == null)
			{
				throw new ProviderException(SR.GetString("Role_Principal_not_fully_constructed"));
			}
			if (!this._Identity.IsAuthenticated || role == null)
			{
				return false;
			}
			role = role.Trim();
			if (!this.IsRoleListCached)
			{
				this._Roles.Clear();
				string[] rolesForUser = Roles.Providers[this._ProviderName].GetRolesForUser(this.Identity.Name);
				foreach (string text in rolesForUser)
				{
					if (this._Roles[text] == null)
					{
						this._Roles.Add(text, string.Empty);
					}
				}
				this._IsRoleListCached = true;
				this._CachedListChanged = true;
			}
			return this._Roles[role] != null || base.IsInRole(role);
		}

		/// <summary>Marks the cached role list as having been changed.</summary>
		// Token: 0x06004CD8 RID: 19672 RVA: 0x00106D3B File Offset: 0x00104F3B
		public void SetDirty()
		{
			this._IsRoleListCached = false;
			this._CachedListChanged = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Security.RolePrincipal" /> class using information that is contained in the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object and using the specified streaming context.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to populate with data.</param>
		/// <param name="context">The destination for this serialization.</param>
		// Token: 0x06004CD9 RID: 19673 RVA: 0x00106D4C File Offset: 0x00104F4C
		protected RolePrincipal(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this._Version = info.GetInt32("_Version");
			this._ExpireDate = info.GetDateTime("_ExpireDate");
			this._IssueDate = info.GetDateTime("_IssueDate");
			try
			{
				this._Identity = info.GetValue("_Identity", typeof(IIdentity)) as IIdentity;
			}
			catch
			{
			}
			this._ProviderName = info.GetString("_ProviderName");
			this._Username = info.GetString("_Username");
			this._IsRoleListCached = info.GetBoolean("_IsRoleListCached");
			this._Roles = new HybridDictionary(true);
			string @string = info.GetString("_AllRoles");
			if (@string != null)
			{
				foreach (string text in @string.Split(new char[] { ',' }))
				{
					if (this._Roles[text] == null)
					{
						this._Roles.Add(text, string.Empty);
					}
				}
			}
			bool flag = false;
			foreach (ClaimsIdentity claimsIdentity in base.Identities)
			{
				if (claimsIdentity != null)
				{
					this.AttachRoleClaims(claimsIdentity);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.AddIdentityAttachingRoles(new ClaimsIdentity(this._Identity));
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Runtime.Serialization.ISerializationSurrogate.GetObjectData(System.Object,System.Runtime.Serialization.SerializationInfo,System.Runtime.Serialization.StreamingContext)" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="context">The destination for this serialization.</param>
		// Token: 0x06004CDA RID: 19674 RVA: 0x00106EC0 File Offset: 0x001050C0
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data that is required in order to serialize the target object using the specified streaming context.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to populate with data.</param>
		/// <param name="context">The destination for this serialization.</param>
		// Token: 0x06004CDB RID: 19675 RVA: 0x00106ECC File Offset: 0x001050CC
		protected override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (!RolePrincipal._serializingForCookie)
			{
				base.GetObjectData(info, context);
			}
			info.AddValue("_Version", this._Version);
			info.AddValue("_ExpireDate", this._ExpireDate);
			info.AddValue("_IssueDate", this._IssueDate);
			try
			{
				info.AddValue("_Identity", this._Identity);
			}
			catch
			{
			}
			info.AddValue("_ProviderName", this._ProviderName);
			info.AddValue("_Username", (this._Identity == null) ? this._Username : this._Identity.Name);
			info.AddValue("_IsRoleListCached", this._IsRoleListCached);
			if (this._Roles.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder(this._Roles.Count * 10);
				foreach (object obj in this._Roles.Keys)
				{
					stringBuilder.Append((string)obj + ",");
				}
				string text = stringBuilder.ToString();
				info.AddValue("_AllRoles", text.Substring(0, text.Length - 1));
				return;
			}
			info.AddValue("_AllRoles", string.Empty);
		}

		// Token: 0x04002913 RID: 10515
		[NonSerialized]
		private static Type s_type;

		// Token: 0x04002914 RID: 10516
		private int _Version;

		// Token: 0x04002915 RID: 10517
		private DateTime _ExpireDate;

		// Token: 0x04002916 RID: 10518
		private DateTime _IssueDate;

		// Token: 0x04002917 RID: 10519
		private IIdentity _Identity;

		// Token: 0x04002918 RID: 10520
		private string _ProviderName;

		// Token: 0x04002919 RID: 10521
		private string _Username;

		// Token: 0x0400291A RID: 10522
		private bool _IsRoleListCached;

		// Token: 0x0400291B RID: 10523
		private bool _CachedListChanged;

		// Token: 0x0400291C RID: 10524
		[ThreadStatic]
		private static bool _serializingForCookie;

		// Token: 0x0400291D RID: 10525
		[NonSerialized]
		private HybridDictionary _Roles;

		// Token: 0x0400291E RID: 10526
		[NonSerialized]
		private bool _GetRolesCalled;
	}
}
