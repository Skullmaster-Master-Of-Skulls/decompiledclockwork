using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents the definition of an EDM type.
	/// </summary>
	// Token: 0x02000182 RID: 386
	public abstract class EdmType : EdmElement, IEdmType, IEdmElement
	{
		/// <summary>
		/// Gets the kind of this type.
		/// </summary>
		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000883 RID: 2179
		public abstract EdmTypeKind TypeKind { get; }

		/// <summary>
		/// Returns the text representation of the current object.
		/// </summary>
		/// <returns>The text representation of the current object.</returns>
		// Token: 0x06000884 RID: 2180 RVA: 0x00017F3E File Offset: 0x0001613E
		public override string ToString()
		{
			return this.ToTraceString();
		}
	}
}
