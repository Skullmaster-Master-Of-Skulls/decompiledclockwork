using System;
using System.Security.Principal;

namespace System.Web.Security
{
	/// <summary>Exposes and updates membership user information stored in an Active Directory data store.</summary>
	// Token: 0x020005CC RID: 1484
	[Serializable]
	public class ActiveDirectoryMembershipUser : MembershipUser
	{
		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases.</summary>
		/// <returns>Always throws a <see cref="T:System.NotSupportedException" /> exception.</returns>
		/// <exception cref="T:System.NotSupportedException">any attempt to get or set the <see cref="P:System.Web.Security.ActiveDirectoryMembershipUser.LastLoginDate" />  property.</exception>
		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x06004B38 RID: 19256 RVA: 0x000FEE3D File Offset: 0x000FD03D
		// (set) Token: 0x06004B39 RID: 19257 RVA: 0x000FEE3D File Offset: 0x000FD03D
		public override DateTime LastLoginDate
		{
			get
			{
				throw new NotSupportedException(SR.GetString("ADMembership_UserProperty_not_supported", new object[] { "LastLoginDate" }));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("ADMembership_UserProperty_not_supported", new object[] { "LastLoginDate" }));
			}
		}

		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases</summary>
		/// <returns>Always throws a <see cref="T:System.NotSupportedException" /> exception.</returns>
		/// <exception cref="T:System.NotSupportedException">any attempt to get or set the <see cref="P:System.Web.Security.ActiveDirectoryMembershipUser.LastActivityDate" /> property.</exception>
		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x06004B3A RID: 19258 RVA: 0x000FEE5C File Offset: 0x000FD05C
		// (set) Token: 0x06004B3B RID: 19259 RVA: 0x000FEE5C File Offset: 0x000FD05C
		public override DateTime LastActivityDate
		{
			get
			{
				throw new NotSupportedException(SR.GetString("ADMembership_UserProperty_not_supported", new object[] { "LastActivityDate" }));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("ADMembership_UserProperty_not_supported", new object[] { "LastActivityDate" }));
			}
		}

		/// <summary>Gets or sets the e-mail address of the membership user.</summary>
		/// <returns>The e-mail address of the membership user.</returns>
		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x06004B3C RID: 19260 RVA: 0x000FEE7B File Offset: 0x000FD07B
		// (set) Token: 0x06004B3D RID: 19261 RVA: 0x000FEE83 File Offset: 0x000FD083
		public override string Email
		{
			get
			{
				return base.Email;
			}
			set
			{
				base.Email = value;
				this.emailModified = true;
			}
		}

		/// <summary>Gets or sets application-specific information for the membership user.</summary>
		/// <returns>Application-specific information for the Active Directory member stored in the <see langword="Comment" /> directory attribute.</returns>
		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x06004B3E RID: 19262 RVA: 0x000FEE93 File Offset: 0x000FD093
		// (set) Token: 0x06004B3F RID: 19263 RVA: 0x000FEE9B File Offset: 0x000FD09B
		public override string Comment
		{
			get
			{
				return base.Comment;
			}
			set
			{
				base.Comment = value;
				this.commentModified = true;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the membership user can be authenticated.</summary>
		/// <returns>
		///     <see langword="true" /> if the user can be authenticated; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x06004B40 RID: 19264 RVA: 0x000FEEAB File Offset: 0x000FD0AB
		// (set) Token: 0x06004B41 RID: 19265 RVA: 0x000FEEB3 File Offset: 0x000FD0B3
		public override bool IsApproved
		{
			get
			{
				return base.IsApproved;
			}
			set
			{
				base.IsApproved = value;
				this.isApprovedModified = true;
			}
		}

		/// <summary>Gets the user identifier from the Active Directory data store for the membership user.</summary>
		/// <returns>The user identifier from the Active Directory data store for the membership user.</returns>
		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06004B42 RID: 19266 RVA: 0x000FEEC3 File Offset: 0x000FD0C3
		public override object ProviderUserKey
		{
			get
			{
				if (this.sid == null && this.sidBinaryForm != null)
				{
					this.sid = new SecurityIdentifier(this.sidBinaryForm, 0);
				}
				return this.sid;
			}
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Web.Security.ActiveDirectoryMembershipUser" /> class with the specified property values.</summary>
		/// <param name="providerName">The <see cref="P:System.Web.Security.MembershipUser.ProviderName" /> for the membership user.</param>
		/// <param name="name">The <see cref="P:System.Web.Security.MembershipUser.UserName" /> for the membership user.</param>
		/// <param name="providerUserKey">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipUser.ProviderUserKey" /> for the membership user.</param>
		/// <param name="email">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipUser.Email" /> address of the membership user.</param>
		/// <param name="passwordQuestion">The <see cref="P:System.Web.Security.MembershipUser.PasswordQuestion" /> for the membership user.</param>
		/// <param name="comment">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipUser.Comment" /> for the membership user.</param>
		/// <param name="isApproved">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipUser.IsApproved" /> value for the membership user.</param>
		/// <param name="isLockedOut">The <see cref="P:System.Web.Security.MembershipUser.IsLockedOut" /> value for the membership user.</param>
		/// <param name="creationDate">The <see cref="P:System.Web.Security.MembershipUser.CreationDate" /> for the membership user.</param>
		/// <param name="lastLoginDate">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipUser.LastLoginDate" /> for the membership user. This parameter is not used.</param>
		/// <param name="lastActivityDate">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipUser.LastActivityDate" /> for the membership user. This parameter is not used.</param>
		/// <param name="lastPasswordChangedDate">The <see cref="P:System.Web.Security.MembershipUser.LastPasswordChangedDate" /> for the membership user.</param>
		/// <param name="lastLockoutDate">The <see cref="P:System.Web.Security.MembershipUser.LastLockoutDate" /> for the membership user.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="providerUserKey" /> is not a <see cref="T:System.Security.Principal.SecurityIdentifier" /> object.- or -
		///         <paramref name="providerName" /> is <see langword="null" /> and a provider is not set in the application's configuration file.</exception>
		// Token: 0x06004B43 RID: 19267 RVA: 0x000FEEF4 File Offset: 0x000FD0F4
		public ActiveDirectoryMembershipUser(string providerName, string name, object providerUserKey, string email, string passwordQuestion, string comment, bool isApproved, bool isLockedOut, DateTime creationDate, DateTime lastLoginDate, DateTime lastActivityDate, DateTime lastPasswordChangedDate, DateTime lastLockoutDate)
			: base(providerName, name, null, email, passwordQuestion, comment, isApproved, isLockedOut, creationDate, lastLoginDate, lastActivityDate, lastPasswordChangedDate, lastLockoutDate)
		{
			if (providerUserKey != null && !(providerUserKey is SecurityIdentifier))
			{
				throw new ArgumentException(SR.GetString("ADMembership_InvalidProviderUserKey"), "providerUserKey");
			}
			this.sid = (SecurityIdentifier)providerUserKey;
			if (this.sid != null)
			{
				this.sidBinaryForm = new byte[this.sid.BinaryLength];
				this.sid.GetBinaryForm(this.sidBinaryForm, 0);
			}
		}

		// Token: 0x06004B44 RID: 19268 RVA: 0x000FEF98 File Offset: 0x000FD198
		internal ActiveDirectoryMembershipUser(string providerName, string name, byte[] sidBinaryForm, object providerUserKey, string email, string passwordQuestion, string comment, bool isApproved, bool isLockedOut, DateTime creationDate, DateTime lastLoginDate, DateTime lastActivityDate, DateTime lastPasswordChangedDate, DateTime lastLockoutDate, bool valuesAreUpdated)
			: base(providerName, name, null, email, passwordQuestion, comment, isApproved, isLockedOut, creationDate, lastLoginDate, lastActivityDate, lastPasswordChangedDate, lastLockoutDate)
		{
			if (valuesAreUpdated)
			{
				this.emailModified = false;
				this.commentModified = false;
				this.isApprovedModified = false;
			}
			this.sidBinaryForm = sidBinaryForm;
			this.sid = (SecurityIdentifier)providerUserKey;
		}

		/// <summary>Initializes a new instance of an <see cref="T:System.Web.Security.ActiveDirectoryMembershipUser" /> object for a class that inherits the <see cref="T:System.Web.Security.ActiveDirectoryMembershipUser" /> class.</summary>
		// Token: 0x06004B45 RID: 19269 RVA: 0x000FF004 File Offset: 0x000FD204
		protected ActiveDirectoryMembershipUser()
		{
		}

		// Token: 0x0400288B RID: 10379
		internal bool emailModified = true;

		// Token: 0x0400288C RID: 10380
		internal bool commentModified = true;

		// Token: 0x0400288D RID: 10381
		internal bool isApprovedModified = true;

		// Token: 0x0400288E RID: 10382
		private byte[] sidBinaryForm;

		// Token: 0x0400288F RID: 10383
		[NonSerialized]
		private SecurityIdentifier sid;
	}
}
