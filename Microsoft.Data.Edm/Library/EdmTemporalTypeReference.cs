using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a reference to an EDM temporal (Time, DateTime, DateTimeOffset) type.
	/// </summary>
	// Token: 0x0200010C RID: 268
	public class EdmTemporalTypeReference : EdmPrimitiveTypeReference, IEdmTemporalTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmTemporalTypeReference" /> class.
		/// </summary>
		/// <param name="definition">The type this reference refers to.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		// Token: 0x0600051F RID: 1311 RVA: 0x0000CB90 File Offset: 0x0000AD90
		public EdmTemporalTypeReference(IEdmPrimitiveType definition, bool isNullable)
			: this(definition, isNullable, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmTemporalTypeReference" /> class.
		/// </summary>
		/// <param name="definition">The type this reference refers to.</param>
		/// <param name="isNullable">Denotes whether the type can be nullable.</param>
		/// <param name="precision">Precision of values with this type.</param>
		// Token: 0x06000520 RID: 1312 RVA: 0x0000CBAE File Offset: 0x0000ADAE
		public EdmTemporalTypeReference(IEdmPrimitiveType definition, bool isNullable, int? precision)
			: base(definition, isNullable)
		{
			this.precision = precision;
		}

		/// <summary>
		/// Gets the precision of this temporal type.
		/// </summary>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0000CBBF File Offset: 0x0000ADBF
		public int? Precision
		{
			get
			{
				return this.precision;
			}
		}

		// Token: 0x040001E5 RID: 485
		private readonly int? precision;
	}
}
