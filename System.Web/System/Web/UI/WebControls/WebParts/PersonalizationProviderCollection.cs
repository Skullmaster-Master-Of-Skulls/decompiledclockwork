using System;
using System.Configuration.Provider;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Stores references to <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationProvider" /> objects indexed by name. This class cannot be inherited. </summary>
	// Token: 0x0200055A RID: 1370
	public sealed class PersonalizationProviderCollection : ProviderCollection
	{
		/// <summary>Gets a personalization provider based on the specified name.</summary>
		/// <param name="name">The name of the personalization provider.</param>
		/// <returns>The name of the personalization provider.</returns>
		// Token: 0x1700148A RID: 5258
		public PersonalizationProvider this[string name]
		{
			get
			{
				return (PersonalizationProvider)base[name];
			}
		}

		/// <summary>Adds an instance of a class that implements <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationProvider" /> to the collection.</summary>
		/// <param name="provider">The personalization provider to be added.</param>
		/// <exception cref="T:System.ArgumentException">The provider specified is not a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationProvider" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="provider" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060045B5 RID: 17845 RVA: 0x000E5BD4 File Offset: 0x000E3DD4
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is PersonalizationProvider))
			{
				throw new ArgumentException(SR.GetString("Provider_must_implement_the_interface", new object[]
				{
					provider.GetType().FullName,
					"PersonalizationProvider"
				}));
			}
			base.Add(provider);
		}

		/// <summary>Copies the personalization providers in the collection to an array, starting at the specified index.</summary>
		/// <param name="array">The array to which the personalization providers are copied.</param>
		/// <param name="index">The location in the array at which to begin copying.</param>
		// Token: 0x060045B6 RID: 17846 RVA: 0x000E5C2C File Offset: 0x000E3E2C
		public void CopyTo(PersonalizationProvider[] array, int index)
		{
			base.CopyTo(array, index);
		}
	}
}
