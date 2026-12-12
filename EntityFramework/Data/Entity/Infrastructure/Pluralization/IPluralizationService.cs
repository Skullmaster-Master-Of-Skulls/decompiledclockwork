using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Pluralization
{
	/// <summary>
	/// Pluralization services to be used by the EF runtime implement this interface.
	/// By default the <see cref="T:System.Data.Entity.Infrastructure.Pluralization.EnglishPluralizationService" /> is used, but the pluralization service to use
	/// can be set in a class derived from <see cref="T:System.Data.Entity.DbConfiguration" />.
	/// </summary>
	// Token: 0x0200028C RID: 652
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pluralization")]
	public interface IPluralizationService
	{
		/// <summary>
		/// Pluralize a word using the service.
		/// </summary>
		/// <param name="word">The word to pluralize.</param>
		/// <returns>The pluralized word </returns>
		// Token: 0x060016CC RID: 5836
		string Pluralize(string word);

		/// <summary>
		/// Singularize a word using the service.
		/// </summary>
		/// <param name="word">The word to singularize.</param>
		/// <returns>The singularized word.</returns>
		// Token: 0x060016CD RID: 5837
		string Singularize(string word);
	}
}
