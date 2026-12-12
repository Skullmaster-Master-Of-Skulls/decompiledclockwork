using System;
using System.Configuration.Provider;

namespace System.Web.Security
{
	/// <summary>A collection of objects that inherit the <see cref="T:System.Web.Security.RoleProvider" /> abstract class.</summary>
	// Token: 0x020005F5 RID: 1525
	public sealed class RoleProviderCollection : ProviderCollection
	{
		/// <summary>Adds a role provider to the collection.</summary>
		/// <param name="provider">The role provider to add to the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="provider" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="provider" /> is not of a type that inherits the <see cref="T:System.Web.Security.RoleProvider" /> abstract class.</exception>
		// Token: 0x06004D07 RID: 19719 RVA: 0x00108094 File Offset: 0x00106294
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is RoleProvider))
			{
				throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[] { typeof(RoleProvider).ToString() }), "provider");
			}
			base.Add(provider);
		}

		/// <summary>Gets the role provider in the collection referenced by the specified provider name.</summary>
		/// <param name="name">The name of the role provider.</param>
		/// <returns>An object that inherits the <see cref="T:System.Web.Security.RoleProvider" /> abstract class.</returns>
		// Token: 0x170016AD RID: 5805
		public RoleProvider this[string name]
		{
			get
			{
				return (RoleProvider)base[name];
			}
		}

		/// <summary>Copies the role provider collection to a one-dimensional array.</summary>
		/// <param name="array">A one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Web.Security.RoleProviderCollection" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06004D09 RID: 19721 RVA: 0x001080FC File Offset: 0x001062FC
		public void CopyTo(RoleProvider[] array, int index)
		{
			base.CopyTo(array, index);
		}
	}
}
