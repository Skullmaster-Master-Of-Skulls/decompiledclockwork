using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.Unity.Configuration.ConfigurationHelpers
{
	/// <summary>
	/// Specialization of <see cref="T:Microsoft.Practices.Unity.Configuration.ConfigurationHelpers.DeserializableConfigurationElementCollectionBase`1" />
	/// that provides a canned implementation of <see cref="M:System.Configuration.ConfigurationElementCollection.CreateNewElement" />.
	/// </summary>
	/// <typeparam name="TElement">Type of configuration element in the collection.</typeparam>
	// Token: 0x02000005 RID: 5
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Deserializable", Justification = "It is spelled correctly.")]
	public abstract class DeserializableConfigurationElementCollection<TElement> : DeserializableConfigurationElementCollectionBase<TElement> where TElement : DeserializableConfigurationElement, new()
	{
		/// <summary>
		/// When overridden in a derived class, creates a new <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		// Token: 0x06000016 RID: 22 RVA: 0x00002320 File Offset: 0x00000520
		protected override ConfigurationElement CreateNewElement()
		{
			return new TElement();
		}
	}
}
