using System;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.Edm.Library.Values
{
	/// <summary>
	/// Represents an EDM enumeration type value.
	/// </summary>
	// Token: 0x0200018F RID: 399
	public class EdmEnumValue : EdmValue, IEdmEnumValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmEnumValue" /> class. 
		/// </summary>
		/// <param name="type">A reference to the enumeration type that describes this value.</param>
		/// <param name="member">The enumeration type value.</param>
		// Token: 0x060008C3 RID: 2243 RVA: 0x00018362 File Offset: 0x00016562
		public EdmEnumValue(IEdmEnumTypeReference type, IEdmEnumMember member)
			: this(type, member.Value)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmEnumValue" /> class. 
		/// </summary>
		/// <param name="type">A reference to the enumeration type that describes this value.</param>
		/// <param name="value">The underlying type value.</param>
		// Token: 0x060008C4 RID: 2244 RVA: 0x00018371 File Offset: 0x00016571
		public EdmEnumValue(IEdmEnumTypeReference type, IEdmPrimitiveValue value)
			: base(type)
		{
			this.value = value;
		}

		/// <summary>
		/// Gets the underlying type value of the enumeration type.
		/// </summary>
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00018381 File Offset: 0x00016581
		public IEdmPrimitiveValue Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00018389 File Offset: 0x00016589
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.Enum;
			}
		}

		// Token: 0x04000455 RID: 1109
		private readonly IEdmPrimitiveValue value;
	}
}
