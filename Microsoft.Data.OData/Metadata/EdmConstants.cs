using System;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Constant values used in the EDM.
	/// </summary>
	// Token: 0x0200027A RID: 634
	internal static class EdmConstants
	{
		/// <summary>namespace for edm primitive types.</summary>
		// Token: 0x04000771 RID: 1905
		internal const string EdmNamespace = "Edm";

		/// <summary>edm binary primitive type name</summary>
		// Token: 0x04000772 RID: 1906
		internal const string EdmBinaryTypeName = "Edm.Binary";

		/// <summary>edm boolean primitive type name</summary>
		// Token: 0x04000773 RID: 1907
		internal const string EdmBooleanTypeName = "Edm.Boolean";

		/// <summary>edm byte primitive type name</summary>
		// Token: 0x04000774 RID: 1908
		internal const string EdmByteTypeName = "Edm.Byte";

		/// <summary>edm datetime primitive type name</summary>
		// Token: 0x04000775 RID: 1909
		internal const string EdmDateTimeTypeName = "Edm.DateTime";

		/// <summary>Represents a Time instance as an interval measured in milliseconds from an instance of DateTime.</summary>
		// Token: 0x04000776 RID: 1910
		internal const string EdmDateTimeOffsetTypeName = "Edm.DateTimeOffset";

		/// <summary>edm decimal primitive type name</summary>
		// Token: 0x04000777 RID: 1911
		internal const string EdmDecimalTypeName = "Edm.Decimal";

		/// <summary>edm double primitive type name</summary>
		// Token: 0x04000778 RID: 1912
		internal const string EdmDoubleTypeName = "Edm.Double";

		/// <summary>edm guid primitive type name</summary>
		// Token: 0x04000779 RID: 1913
		internal const string EdmGuidTypeName = "Edm.Guid";

		/// <summary>edm single primitive type name</summary>
		// Token: 0x0400077A RID: 1914
		internal const string EdmSingleTypeName = "Edm.Single";

		/// <summary>edm sbyte primitive type name</summary>
		// Token: 0x0400077B RID: 1915
		internal const string EdmSByteTypeName = "Edm.SByte";

		/// <summary>edm int16 primitive type name</summary>
		// Token: 0x0400077C RID: 1916
		internal const string EdmInt16TypeName = "Edm.Int16";

		/// <summary>edm int32 primitive type name</summary>
		// Token: 0x0400077D RID: 1917
		internal const string EdmInt32TypeName = "Edm.Int32";

		/// <summary>edm int64 primitive type name</summary>
		// Token: 0x0400077E RID: 1918
		internal const string EdmInt64TypeName = "Edm.Int64";

		/// <summary>edm string primitive type name</summary>
		// Token: 0x0400077F RID: 1919
		internal const string EdmStringTypeName = "Edm.String";

		/// <summary>Represents an interval measured in milliseconds.</summary>
		// Token: 0x04000780 RID: 1920
		internal const string EdmTimeTypeName = "Edm.Time";

		/// <summary>edm stream primitive type name</summary>
		// Token: 0x04000781 RID: 1921
		internal const string EdmStreamTypeName = "Edm.Stream";

		/// <summary>edm geography primitive type name</summary>
		// Token: 0x04000782 RID: 1922
		internal const string EdmGeographyTypeName = "Edm.Geography";

		/// <summary>Represents a geography Point type.</summary>
		// Token: 0x04000783 RID: 1923
		internal const string EdmPointTypeName = "Edm.GeographyPoint";

		/// <summary>Represents a geography LineString type.</summary>
		// Token: 0x04000784 RID: 1924
		internal const string EdmLineStringTypeName = "Edm.GeographyLineString";

		/// <summary>Represents a geography Polygon type.</summary>
		// Token: 0x04000785 RID: 1925
		internal const string EdmPolygonTypeName = "Edm.GeographyPolygon";

		/// <summary>Represents a geography GeomCollection type.</summary>
		// Token: 0x04000786 RID: 1926
		internal const string EdmGeographyCollectionTypeName = "Edm.GeographyCollection";

		/// <summary>Represents a geography MultiPolygon type.</summary>
		// Token: 0x04000787 RID: 1927
		internal const string EdmMultiPolygonTypeName = "Edm.GeographyMultiPolygon";

		/// <summary>Represents a geography MultiLineString type.</summary>
		// Token: 0x04000788 RID: 1928
		internal const string EdmMultiLineStringTypeName = "Edm.GeographyMultiLineString";

		/// <summary>Represents a geography MultiPoint type.</summary>
		// Token: 0x04000789 RID: 1929
		internal const string EdmMultiPointTypeName = "Edm.GeographyMultiPoint";

		/// <summary>Represents an arbitrary Geometry type.</summary>
		// Token: 0x0400078A RID: 1930
		internal const string EdmGeometryTypeName = "Edm.Geometry";

		/// <summary>Represents a geometry Point type.</summary>
		// Token: 0x0400078B RID: 1931
		internal const string EdmGeometryPointTypeName = "Edm.GeometryPoint";

		/// <summary>Represents a geometry LineString type.</summary>
		// Token: 0x0400078C RID: 1932
		internal const string EdmGeometryLineStringTypeName = "Edm.GeometryLineString";

		/// <summary>Represents a geometry Polygon type.</summary>
		// Token: 0x0400078D RID: 1933
		internal const string EdmGeometryPolygonTypeName = "Edm.GeometryPolygon";

		/// <summary>Represents a geometry GeomCollection type.</summary>
		// Token: 0x0400078E RID: 1934
		internal const string EdmGeometryCollectionTypeName = "Edm.GeometryCollection";

		/// <summary>Represents a geometry MultiPolygon type.</summary>
		// Token: 0x0400078F RID: 1935
		internal const string EdmGeometryMultiPolygonTypeName = "Edm.GeometryMultiPolygon";

		/// <summary>Represents a geometry MultiLineString type.</summary>
		// Token: 0x04000790 RID: 1936
		internal const string EdmGeometryMultiLineStringTypeName = "Edm.GeometryMultiLineString";

		/// <summary>Represents a geometry MultiPoint type.</summary>
		// Token: 0x04000791 RID: 1937
		internal const string EdmGeometryMultiPointTypeName = "Edm.GeometryMultiPoint";

		/// <summary>The namespace for Edmx V1.</summary>
		// Token: 0x04000792 RID: 1938
		internal const string EdmxVersion1Namespace = "http://schemas.microsoft.com/ado/2007/06/edmx";

		/// <summary>The namespace for Edmx V2.</summary>
		// Token: 0x04000793 RID: 1939
		internal const string EdmxVersion2Namespace = "http://schemas.microsoft.com/ado/2008/10/edmx";

		/// <summary>The namespace for Edmx V3.</summary>
		// Token: 0x04000794 RID: 1940
		internal const string EdmxVersion3Namespace = "http://schemas.microsoft.com/ado/2009/11/edmx";

		/// <summary>The element name of the top-level &lt;Edmx&gt; metadata envelope.</summary>
		// Token: 0x04000795 RID: 1941
		internal const string EdmxName = "Edmx";

		/// <summary>The attribute name used on entity types to indicate that they are MLEs.</summary>
		// Token: 0x04000796 RID: 1942
		internal const string HasStreamAttributeName = "HasStream";

		/// <summary>The attribute name used on service operations and primitive properties to indicate their MIME type.</summary>
		// Token: 0x04000797 RID: 1943
		internal const string MimeTypeAttributeName = "MimeType";

		/// <summary>The attribute name used on service operations to indicate their HTTP method.</summary>
		// Token: 0x04000798 RID: 1944
		internal const string HttpMethodAttributeName = "HttpMethod";

		/// <summary>The attribute name used on a service operation to indicate whether all instances of the binding parameter 
		/// type can be bound to that service operation.</summary>
		// Token: 0x04000799 RID: 1945
		internal const string IsAlwaysBindableAttributeName = "IsAlwaysBindable";

		/// <summary>The attribute name used on an entity container to mark it as the default entity container.</summary>
		// Token: 0x0400079A RID: 1946
		internal const string IsDefaultEntityContainerAttributeName = "IsDefaultEntityContainer";

		/// <summary>'true' literal</summary>
		// Token: 0x0400079B RID: 1947
		internal const string TrueLiteral = "true";

		/// <summary>'false' literal</summary>
		// Token: 0x0400079C RID: 1948
		internal const string FalseLiteral = "false";
	}
}
