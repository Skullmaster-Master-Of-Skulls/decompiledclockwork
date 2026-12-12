using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Defines Edm values
	/// </summary>
	// Token: 0x0200012B RID: 299
	public enum EdmValueKind
	{
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmBinaryValue" />. 
		/// </summary>
		// Token: 0x0400020F RID: 527
		Binary,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmBooleanValue" />. 
		/// </summary>
		// Token: 0x04000210 RID: 528
		Boolean,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmCollectionValue" />. 
		/// </summary>
		// Token: 0x04000211 RID: 529
		Collection,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmDateTimeOffsetValue" />. 
		/// </summary>
		// Token: 0x04000212 RID: 530
		DateTimeOffset,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmDateTimeValue" />. 
		/// </summary>
		// Token: 0x04000213 RID: 531
		DateTime,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmDecimalValue" />. 
		/// </summary>
		// Token: 0x04000214 RID: 532
		Decimal,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmEnumValue" />. 
		/// </summary>
		// Token: 0x04000215 RID: 533
		Enum,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmFloatingValue" />. 
		/// </summary>
		// Token: 0x04000216 RID: 534
		Floating,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmGuidValue" />. 
		/// </summary>
		// Token: 0x04000217 RID: 535
		Guid,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmIntegerValue" />. 
		/// </summary>
		// Token: 0x04000218 RID: 536
		Integer,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmNullValue" />. 
		/// </summary>
		// Token: 0x04000219 RID: 537
		Null,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmStringValue" />. 
		/// </summary>
		// Token: 0x0400021A RID: 538
		String,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmStructuredValue" />. 
		/// </summary>
		// Token: 0x0400021B RID: 539
		Structured,
		/// <summary>
		/// Represents a value implementing <see cref="T:Microsoft.Data.Edm.Values.IEdmTimeValue" />. 
		/// </summary>
		// Token: 0x0400021C RID: 540
		Time,
		/// <summary>
		/// Represents a value with an unknown or error kind.
		/// </summary>
		// Token: 0x0400021D RID: 541
		None
	}
}
