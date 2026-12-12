using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// Primitive Types as defined by EDM
	/// </summary>
	// Token: 0x020004F6 RID: 1270
	public enum PrimitiveTypeKind
	{
		/// <summary>
		/// Binary Type Kind
		/// </summary>
		// Token: 0x040011F3 RID: 4595
		Binary,
		/// <summary>
		/// Boolean Type Kind
		/// </summary>
		// Token: 0x040011F4 RID: 4596
		Boolean,
		/// <summary>
		/// Byte Type Kind
		/// </summary>
		// Token: 0x040011F5 RID: 4597
		Byte,
		/// <summary>
		/// DateTime Type Kind
		/// </summary>
		// Token: 0x040011F6 RID: 4598
		DateTime,
		/// <summary>
		/// Decimal Type Kind
		/// </summary>
		// Token: 0x040011F7 RID: 4599
		Decimal,
		/// <summary>
		/// Double Type Kind
		/// </summary>
		// Token: 0x040011F8 RID: 4600
		Double,
		/// <summary>
		/// Guid Type Kind
		/// </summary>
		// Token: 0x040011F9 RID: 4601
		Guid,
		/// <summary>
		/// Single Type Kind
		/// </summary>
		// Token: 0x040011FA RID: 4602
		Single,
		/// <summary>
		/// SByte Type Kind
		/// </summary>
		// Token: 0x040011FB RID: 4603
		SByte,
		/// <summary>
		/// Int16 Type Kind
		/// </summary>
		// Token: 0x040011FC RID: 4604
		Int16,
		/// <summary>
		/// Int32 Type Kind
		/// </summary>
		// Token: 0x040011FD RID: 4605
		Int32,
		/// <summary>
		/// Int64 Type Kind
		/// </summary>
		// Token: 0x040011FE RID: 4606
		Int64,
		/// <summary>
		/// String Type Kind
		/// </summary>
		// Token: 0x040011FF RID: 4607
		String,
		/// <summary>
		/// Time Type Kind
		/// </summary>
		// Token: 0x04001200 RID: 4608
		Time,
		/// <summary>
		/// DateTimeOffset Type Kind
		/// </summary>
		// Token: 0x04001201 RID: 4609
		DateTimeOffset,
		/// <summary>
		/// Geometry Type Kind
		/// </summary>
		// Token: 0x04001202 RID: 4610
		Geometry,
		/// <summary>
		/// Geography Type Kind
		/// </summary>
		// Token: 0x04001203 RID: 4611
		Geography,
		/// <summary>
		/// Geometric point type kind
		/// </summary>
		// Token: 0x04001204 RID: 4612
		GeometryPoint,
		/// <summary>
		/// Geometric linestring type kind
		/// </summary>
		// Token: 0x04001205 RID: 4613
		GeometryLineString,
		/// <summary>
		/// Geometric polygon type kind
		/// </summary>
		// Token: 0x04001206 RID: 4614
		GeometryPolygon,
		/// <summary>
		/// Geometric multi-point type kind
		/// </summary>
		// Token: 0x04001207 RID: 4615
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
		[SuppressMessage("Microsoft.Naming", "CA1702", MessageId = "MultiPoint")]
		GeometryMultiPoint,
		/// <summary>
		/// Geometric multi-linestring type kind
		/// </summary>
		// Token: 0x04001208 RID: 4616
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
		[SuppressMessage("Microsoft.Naming", "CA1702", MessageId = "MultiLine")]
		GeometryMultiLineString,
		/// <summary>
		/// Geometric multi-polygon type kind
		/// </summary>
		// Token: 0x04001209 RID: 4617
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
		GeometryMultiPolygon,
		/// <summary>
		/// Geometric collection type kind
		/// </summary>
		// Token: 0x0400120A RID: 4618
		GeometryCollection,
		/// <summary>
		/// Geographic point type kind
		/// </summary>
		// Token: 0x0400120B RID: 4619
		GeographyPoint,
		/// <summary>
		/// Geographic linestring type kind
		/// </summary>
		// Token: 0x0400120C RID: 4620
		GeographyLineString,
		/// <summary>
		/// Geographic polygon type kind
		/// </summary>
		// Token: 0x0400120D RID: 4621
		GeographyPolygon,
		/// <summary>
		/// Geographic multi-point type kind
		/// </summary>
		// Token: 0x0400120E RID: 4622
		[SuppressMessage("Microsoft.Naming", "CA1702", MessageId = "MultiPoint")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
		GeographyMultiPoint,
		/// <summary>
		/// Geographic multi-linestring type kind
		/// </summary>
		// Token: 0x0400120F RID: 4623
		[SuppressMessage("Microsoft.Naming", "CA1702", MessageId = "MultiLine")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
		GeographyMultiLineString,
		/// <summary>
		/// Geographic multi-polygon type kind
		/// </summary>
		// Token: 0x04001210 RID: 4624
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
		GeographyMultiPolygon,
		/// <summary>
		/// Geographic collection type kind
		/// </summary>
		// Token: 0x04001211 RID: 4625
		GeographyCollection
	}
}
