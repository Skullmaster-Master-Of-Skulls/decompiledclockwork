using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library.Values;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// An <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> implementation of an OData entry or complex value.
	/// </summary>
	// Token: 0x0200017E RID: 382
	internal sealed class ODataEdmNullValue : EdmValue, IEdmNullValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Creates a new Edm null value with the specified type.
		/// </summary>
		/// <param name="type">The type of the null value (if available).</param>
		// Token: 0x06000AC3 RID: 2755 RVA: 0x00023FCC File Offset: 0x000221CC
		internal ODataEdmNullValue(IEdmTypeReference type)
			: base(type)
		{
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00023FD5 File Offset: 0x000221D5
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.Null;
			}
		}

		/// <summary>Static, un-typed <see cref="T:Microsoft.Data.Edm.Values.IEdmNullValue" /> instance for use in ODataLib.</summary>
		// Token: 0x040003FE RID: 1022
		internal static ODataEdmNullValue UntypedInstance = new ODataEdmNullValue(null);
	}
}
