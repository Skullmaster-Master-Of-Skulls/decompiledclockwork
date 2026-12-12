using System;

namespace System.Web.Profile
{
	/// <summary>Identifies the profile provider for a user-profile property.</summary>
	// Token: 0x02000157 RID: 343
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class ProfileProviderAttribute : Attribute
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Profile.ProfileProviderAttribute" /> class with the specified profile provider name.</summary>
		/// <param name="providerName">The name of the profile provider for the property.</param>
		// Token: 0x060013B2 RID: 5042 RVA: 0x00038E90 File Offset: 0x00037090
		public ProfileProviderAttribute(string providerName)
		{
			this._ProviderName = providerName;
		}

		/// <summary>Gets the name of the profile provider for the user-profile property.</summary>
		/// <returns>The name of the profile provider for the user-profile property.</returns>
		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060013B3 RID: 5043 RVA: 0x00038E9F File Offset: 0x0003709F
		public string ProviderName
		{
			get
			{
				return this._ProviderName;
			}
		}

		// Token: 0x040014EB RID: 5355
		private string _ProviderName;
	}
}
