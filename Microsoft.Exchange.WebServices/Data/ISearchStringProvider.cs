using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Interface defined for types that can produce a string representation for use in search filters.
	/// </summary>
	// Token: 0x02000039 RID: 57
	public interface ISearchStringProvider
	{
		/// <summary>
		/// Get a string representation for using this instance in a search filter.
		/// </summary>
		/// <returns>String representation of instance.</returns>
		// Token: 0x0600029B RID: 667
		string GetSearchString();
	}
}
