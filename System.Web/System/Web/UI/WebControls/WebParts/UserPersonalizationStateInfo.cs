using System;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents the per-user personalization information for a page and a user. This class cannot be inherited.</summary>
	// Token: 0x02000572 RID: 1394
	[Serializable]
	public sealed class UserPersonalizationStateInfo : PersonalizationStateInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.UserPersonalizationStateInfo" /> class. </summary>
		/// <param name="path">The page that the information applies to. <paramref name="path" /> is an application-relative (using tilde syntax) virtual path.</param>
		/// <param name="lastUpdatedDate">The last date and time that the user information for a page was updated.</param>
		/// <param name="size">The size, in bytes, of the per-user state information for the page.</param>
		/// <param name="username">The user to whom the personalization information for the page applies.</param>
		/// <param name="lastActivityDate">The last time the user was active in the ASP.NET application.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" />, after trimming, is an empty string ("").- or - 
		///         <paramref name="username" />, after trimming, is an empty string ("").</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />.- or - 
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="size" /> is negative.</exception>
		// Token: 0x060046B8 RID: 18104 RVA: 0x000E9BAD File Offset: 0x000E7DAD
		public UserPersonalizationStateInfo(string path, DateTime lastUpdatedDate, int size, string username, DateTime lastActivityDate)
			: base(path, lastUpdatedDate, size)
		{
			this._username = StringUtil.CheckAndTrimString(username, "username");
			this._lastActivityDate = lastActivityDate.ToUniversalTime();
		}

		/// <summary>Gets the user name to which the personalization information for a page applies.</summary>
		/// <returns>The user name to which the personalization information for a page applies.</returns>
		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x060046B9 RID: 18105 RVA: 0x000E9BD7 File Offset: 0x000E7DD7
		public string Username
		{
			get
			{
				return this._username;
			}
		}

		/// <summary>Gets the last time the user was active in the ASP.NET application associated with a page.</summary>
		/// <returns>The last time the user was active in the ASP.NET application associated with a page.</returns>
		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x060046BA RID: 18106 RVA: 0x000E9BDF File Offset: 0x000E7DDF
		public DateTime LastActivityDate
		{
			get
			{
				return this._lastActivityDate.ToLocalTime();
			}
		}

		// Token: 0x040026B7 RID: 9911
		private string _username;

		// Token: 0x040026B8 RID: 9912
		private DateTime _lastActivityDate;
	}
}
