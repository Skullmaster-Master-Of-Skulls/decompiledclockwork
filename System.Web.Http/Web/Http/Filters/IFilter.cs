using System;

namespace System.Web.Http.Filters
{
	/// <summary>Defines the methods that are used in a filter.</summary>
	// Token: 0x02000072 RID: 114
	public interface IFilter
	{
		/// <summary>Gets or sets a value indicating whether more than one instance of the indicated attribute can be specified for a single program element.</summary>
		/// <returns>true if more than one instance is allowed to be specified; otherwise, false. The default is false.</returns>
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000318 RID: 792
		bool AllowMultiple { get; }
	}
}
