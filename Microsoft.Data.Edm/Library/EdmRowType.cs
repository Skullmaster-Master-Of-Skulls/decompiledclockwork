using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a definition of an EDM row type.
	/// </summary>
	// Token: 0x020001DB RID: 475
	public class EdmRowType : EdmStructuredType, IEdmRowType, IEdmStructuredType, IEdmType, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmRowType" /> class.
		/// </summary>
		// Token: 0x06000B4D RID: 2893 RVA: 0x00020E7B File Offset: 0x0001F07B
		public EdmRowType()
			: base(false, false, null)
		{
		}

		/// <summary>
		/// Gets the kind of this type.
		/// </summary>
		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x00020E86 File Offset: 0x0001F086
		public override EdmTypeKind TypeKind
		{
			get
			{
				return EdmTypeKind.Row;
			}
		}
	}
}
