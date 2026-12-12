using System;

namespace System.Web.Profile
{
	/// <summary>Identifies whether a profile property can be set or accessed for an anonymous user.</summary>
	// Token: 0x02000158 RID: 344
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class SettingsAllowAnonymousAttribute : Attribute
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Profile.SettingsAllowAnonymousAttribute" /> class and specifies whether to allow anonymous access to the associated profile property.</summary>
		/// <param name="allow">
		///       <see langword="true" /> if anonymous users can access the associated profile property; otherwise <see langword="false" />.</param>
		// Token: 0x060013B4 RID: 5044 RVA: 0x00038EA7 File Offset: 0x000370A7
		public SettingsAllowAnonymousAttribute(bool allow)
		{
			this._Allow = allow;
		}

		/// <summary>Gets a value indicating whether the associated property of a custom profile implementation can be accessed if the user is an anonymous user.</summary>
		/// <returns>
		///     <see langword="true" /> if anonymous users can access the associated profile property; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x00038EB6 File Offset: 0x000370B6
		public bool Allow
		{
			get
			{
				return this._Allow;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="P:System.Web.Profile.SettingsAllowAnonymousAttribute.Allow" /> property is set to the default value.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.Profile.SettingsAllowAnonymousAttribute.Allow" /> property is set to the default value; otherwise <see langword="false" />.</returns>
		// Token: 0x060013B6 RID: 5046 RVA: 0x00038EBE File Offset: 0x000370BE
		public override bool IsDefaultAttribute()
		{
			return !this._Allow;
		}

		// Token: 0x040014EC RID: 5356
		private bool _Allow;
	}
}
