using System;
using System.Configuration;
using System.Configuration.Provider;

namespace System.Web.Profile
{
	/// <summary>A collection of objects that inherit the <see cref="T:System.Web.Profile.ProfileProvider" /> abstract class.</summary>
	// Token: 0x0200016A RID: 362
	public sealed class ProfileProviderCollection : SettingsProviderCollection
	{
		/// <summary>Adds a profile provider to the collection.</summary>
		/// <param name="provider">The profile provider to add to the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="provider" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="provider" /> is not of a type that inherits the <see cref="T:System.Web.Profile.ProfileProvider" /> abstract class.</exception>
		// Token: 0x06001442 RID: 5186 RVA: 0x0003B49C File Offset: 0x0003969C
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is ProfileProvider))
			{
				throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[] { typeof(ProfileProvider).ToString() }), "provider");
			}
			base.Add(provider);
		}

		/// <summary>Returns the profile provider referenced by the specified provider name.</summary>
		/// <param name="name">The name of the profile provider.</param>
		/// <returns>An object that inherits the <see cref="T:System.Web.Profile.ProfileProvider" /> abstract class.</returns>
		// Token: 0x17000617 RID: 1559
		public ProfileProvider this[string name]
		{
			get
			{
				return (ProfileProvider)base[name];
			}
		}
	}
}
