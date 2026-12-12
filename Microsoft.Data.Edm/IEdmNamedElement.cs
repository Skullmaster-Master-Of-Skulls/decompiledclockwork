using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Common base interface for all named EDM elements.
	/// </summary>
	// Token: 0x0200002D RID: 45
	public interface IEdmNamedElement : IEdmElement
	{
		/// <summary>
		/// Gets the name of this element.
		/// </summary>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000095 RID: 149
		string Name { get; }
	}
}
