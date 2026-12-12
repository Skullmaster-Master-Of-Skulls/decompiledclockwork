using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents a references to a type.
	/// </summary>
	// Token: 0x0200006E RID: 110
	public interface IEdmTypeReference : IEdmElement
	{
		/// <summary>
		/// Gets a value indicating whether this type is nullable.
		/// </summary>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001CA RID: 458
		bool IsNullable { get; }

		/// <summary>
		/// Gets the definition to which this type refers.
		/// </summary>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001CB RID: 459
		IEdmType Definition { get; }
	}
}
