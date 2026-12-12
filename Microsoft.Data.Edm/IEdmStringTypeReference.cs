using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents a reference to an EDM string type.
	/// </summary>
	// Token: 0x02000108 RID: 264
	public interface IEdmStringTypeReference : IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
	{
		/// <summary>
		/// Gets a value indicating whether this string type specifies fixed length.
		/// </summary>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600050F RID: 1295
		bool? IsFixedLength { get; }

		/// <summary>
		/// Gets a value indicating whether this string type specifies the maximum allowed length.
		/// </summary>
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000510 RID: 1296
		bool IsUnbounded { get; }

		/// <summary>
		/// Gets the maximum length of this string type.
		/// </summary>
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000511 RID: 1297
		int? MaxLength { get; }

		/// <summary>
		/// Gets a value indicating whether this string type supports unicode encoding.
		/// </summary>
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000512 RID: 1298
		bool? IsUnicode { get; }

		/// <summary>
		/// Gets a string representing the collation of this string type.
		/// </summary>
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000513 RID: 1299
		string Collation { get; }
	}
}
