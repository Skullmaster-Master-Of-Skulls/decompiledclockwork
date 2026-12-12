using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Interface for all EDM elements that can be located.
	/// </summary>
	// Token: 0x02000039 RID: 57
	public interface IEdmLocatable
	{
		/// <summary>
		/// Gets the location of this element.
		/// </summary>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000BB RID: 187
		EdmLocation Location { get; }
	}
}
