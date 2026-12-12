using System;

namespace System.Web.Profile
{
	/// <summary>Provides information about a user profile.</summary>
	// Token: 0x02000161 RID: 353
	[Serializable]
	public class ProfileInfo
	{
		/// <summary>Creates an instance of the <see cref="T:System.Web.Profile.ProfileInfo" /> class with the specified property values.</summary>
		/// <param name="username">The user name for the profile.</param>
		/// <param name="isAnonymous">
		///       <see langword="true" /> to indicate the profile is for an anonymous user; <see langword="false" /> to indicate the profile is for an authenticated user.</param>
		/// <param name="lastActivityDate">The last date and time when the profile was read or updated.</param>
		/// <param name="lastUpdatedDate">The last date and time when the profile was updated.</param>
		/// <param name="size">The size of the profile information and values stored in the data source.</param>
		// Token: 0x060013ED RID: 5101 RVA: 0x0003A5D8 File Offset: 0x000387D8
		public ProfileInfo(string username, bool isAnonymous, DateTime lastActivityDate, DateTime lastUpdatedDate, int size)
		{
			if (username != null)
			{
				username = username.Trim();
			}
			this._UserName = username;
			if (lastActivityDate.Kind == DateTimeKind.Local)
			{
				lastActivityDate = lastActivityDate.ToUniversalTime();
			}
			this._LastActivityDate = lastActivityDate;
			if (lastUpdatedDate.Kind == DateTimeKind.Local)
			{
				lastUpdatedDate = lastUpdatedDate.ToUniversalTime();
			}
			this._LastUpdatedDate = lastUpdatedDate;
			this._IsAnonymous = isAnonymous;
			this._Size = size;
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.Profile.ProfileInfo" /> object for a class that inherits the <see cref="T:System.Web.Profile.ProfileInfo" /> class.</summary>
		// Token: 0x060013EE RID: 5102 RVA: 0x000030B5 File Offset: 0x000012B5
		protected ProfileInfo()
		{
		}

		/// <summary>Gets the user name for the profile.</summary>
		/// <returns>The user name for the profile.</returns>
		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x0003A641 File Offset: 0x00038841
		public virtual string UserName
		{
			get
			{
				return this._UserName;
			}
		}

		/// <summary>Gets the last date and time when the profile was read or updated.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> that represents the last date and time when the profile was read or updated.</returns>
		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x0003A649 File Offset: 0x00038849
		public virtual DateTime LastActivityDate
		{
			get
			{
				return this._LastActivityDate.ToLocalTime();
			}
		}

		/// <summary>Gets the last date and time when the profile was updated.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> that represents the last date and time when the profile was updated.</returns>
		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x0003A656 File Offset: 0x00038856
		public virtual DateTime LastUpdatedDate
		{
			get
			{
				return this._LastUpdatedDate.ToLocalTime();
			}
		}

		/// <summary>Gets whether the user name for the profile is anonymous.</summary>
		/// <returns>
		///     <see langword="true" /> if the user name for the profile is anonymous; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x0003A663 File Offset: 0x00038863
		public virtual bool IsAnonymous
		{
			get
			{
				return this._IsAnonymous;
			}
		}

		/// <summary>Gets the size of the profile property names and values stored in the data source.</summary>
		/// <returns>The size of the profile property names and values stored in the data source.</returns>
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0003A66B File Offset: 0x0003886B
		public virtual int Size
		{
			get
			{
				return this._Size;
			}
		}

		// Token: 0x04001509 RID: 5385
		private string _UserName;

		// Token: 0x0400150A RID: 5386
		private DateTime _LastActivityDate;

		// Token: 0x0400150B RID: 5387
		private DateTime _LastUpdatedDate;

		// Token: 0x0400150C RID: 5388
		private bool _IsAnonymous;

		// Token: 0x0400150D RID: 5389
		private int _Size;
	}
}
