using System;

namespace System.Spatial
{
	/// <summary>
	///    Strongly-typed and parameterized string resources.
	/// </summary>
	// Token: 0x0200008E RID: 142
	internal static class Strings
	{
		/// <summary>
		/// A string like "The queue doesn't contain an item with the priority {0}."
		/// </summary>
		// Token: 0x0600037F RID: 895 RVA: 0x00009BE8 File Offset: 0x00007DE8
		internal static string PriorityQueueDoesNotContainItem(object p0)
		{
			return TextRes.GetString("PriorityQueueDoesNotContainItem", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The operation is not valid on an empty queue."
		/// </summary>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00009C0B File Offset: 0x00007E0B
		internal static string PriorityQueueOperationNotValidOnEmptyQueue
		{
			get
			{
				return TextRes.GetString("PriorityQueueOperationNotValidOnEmptyQueue");
			}
		}

		/// <summary>
		/// A string like "An item with the same priority already exists."
		/// </summary>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00009C17 File Offset: 0x00007E17
		internal static string PriorityQueueEnqueueExistingPriority
		{
			get
			{
				return TextRes.GetString("PriorityQueueEnqueueExistingPriority");
			}
		}

		/// <summary>
		/// A string like "No operations are registered. Please provide operations using SpatialImplementation.CurrentImplementation.Operations property."
		/// </summary>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00009C23 File Offset: 0x00007E23
		internal static string SpatialImplementation_NoRegisteredOperations
		{
			get
			{
				return TextRes.GetString("SpatialImplementation_NoRegisteredOperations");
			}
		}

		/// <summary>
		/// A string like "The value '{0}' is not valid for the coordinate '{1}'."
		/// </summary>
		// Token: 0x06000383 RID: 899 RVA: 0x00009C30 File Offset: 0x00007E30
		internal static string InvalidPointCoordinate(object p0, object p1)
		{
			return TextRes.GetString("InvalidPointCoordinate", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Access to the coordinate properties of an empty point is not supported."
		/// </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00009C57 File Offset: 0x00007E57
		internal static string Point_AccessCoordinateWhenEmpty
		{
			get
			{
				return TextRes.GetString("Point_AccessCoordinateWhenEmpty");
			}
		}

		/// <summary>
		/// A string like "The builder cannot create an instance until all pipeline calls are completed."
		/// </summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00009C63 File Offset: 0x00007E63
		internal static string SpatialBuilder_CannotCreateBeforeDrawn
		{
			get
			{
				return TextRes.GetString("SpatialBuilder_CannotCreateBeforeDrawn");
			}
		}

		/// <summary>
		/// A string like "Incorrect GML Format: The XmlReader instance encountered an unexpected element "{0}"."
		/// </summary>
		// Token: 0x06000386 RID: 902 RVA: 0x00009C70 File Offset: 0x00007E70
		internal static string GmlReader_UnexpectedElement(object p0)
		{
			return TextRes.GetString("GmlReader_UnexpectedElement", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Incorrect GML Format: the XmlReader instance is expected to be at the start of a GML element."
		/// </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00009C93 File Offset: 0x00007E93
		internal static string GmlReader_ExpectReaderAtElement
		{
			get
			{
				return TextRes.GetString("GmlReader_ExpectReaderAtElement");
			}
		}

		/// <summary>
		/// A string like "Incorrect GML Format: unknown spatial type tag "{0}"."
		/// </summary>
		// Token: 0x06000388 RID: 904 RVA: 0x00009CA0 File Offset: 0x00007EA0
		internal static string GmlReader_InvalidSpatialType(object p0)
		{
			return TextRes.GetString("GmlReader_InvalidSpatialType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Incorrect GML Format: a LinearRing element must not be empty."
		/// </summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00009CC3 File Offset: 0x00007EC3
		internal static string GmlReader_EmptyRingsNotAllowed
		{
			get
			{
				return TextRes.GetString("GmlReader_EmptyRingsNotAllowed");
			}
		}

		/// <summary>
		/// A string like "Incorrect GML Format: a pos element must contain at least two coordinates."
		/// </summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00009CCF File Offset: 0x00007ECF
		internal static string GmlReader_PosNeedTwoNumbers
		{
			get
			{
				return TextRes.GetString("GmlReader_PosNeedTwoNumbers");
			}
		}

		/// <summary>
		/// A string like "Incorrect GML Format: a posList element must contain an even number of coordinates."
		/// </summary>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00009CDB File Offset: 0x00007EDB
		internal static string GmlReader_PosListNeedsEvenCount
		{
			get
			{
				return TextRes.GetString("GmlReader_PosListNeedsEvenCount");
			}
		}

		/// <summary>
		/// A string like "Incorrect GML Format: a srsName attribute must begin with the namespace "{0}"."
		/// </summary>
		// Token: 0x0600038C RID: 908 RVA: 0x00009CE8 File Offset: 0x00007EE8
		internal static string GmlReader_InvalidSrsName(object p0)
		{
			return TextRes.GetString("GmlReader_InvalidSrsName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The attribute '{0}' on element '{1}' is not supported."
		/// </summary>
		// Token: 0x0600038D RID: 909 RVA: 0x00009D0C File Offset: 0x00007F0C
		internal static string GmlReader_InvalidAttribute(object p0, object p1)
		{
			return TextRes.GetString("GmlReader_InvalidAttribute", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Expecting token type "{0}" with text "{1}" but found "{2}"."
		/// </summary>
		// Token: 0x0600038E RID: 910 RVA: 0x00009D34 File Offset: 0x00007F34
		internal static string WellKnownText_UnexpectedToken(object p0, object p1, object p2)
		{
			return TextRes.GetString("WellKnownText_UnexpectedToken", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Unexpected character '{0}' found in text."
		/// </summary>
		// Token: 0x0600038F RID: 911 RVA: 0x00009D60 File Offset: 0x00007F60
		internal static string WellKnownText_UnexpectedCharacter(object p0)
		{
			return TextRes.GetString("WellKnownText_UnexpectedCharacter", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Unknown Tagged Text "{0}"."
		/// </summary>
		// Token: 0x06000390 RID: 912 RVA: 0x00009D84 File Offset: 0x00007F84
		internal static string WellKnownText_UnknownTaggedText(object p0)
		{
			return TextRes.GetString("WellKnownText_UnknownTaggedText", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The WellKnownTextReader is configured to allow only two dimensions, and a third dimension was encountered."
		/// </summary>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00009DA7 File Offset: 0x00007FA7
		internal static string WellKnownText_TooManyDimensions
		{
			get
			{
				return TextRes.GetString("WellKnownText_TooManyDimensions");
			}
		}

		/// <summary>
		/// A string like "Invalid spatial data: An instance of spatial type can have only one unique CoordinateSystem for all of its coordinates."
		/// </summary>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00009DB3 File Offset: 0x00007FB3
		internal static string Validator_SridMismatch
		{
			get
			{
				return TextRes.GetString("Validator_SridMismatch");
			}
		}

		/// <summary>
		/// A string like "Invalid spatial data: Invalid spatial type "{0}"."
		/// </summary>
		// Token: 0x06000393 RID: 915 RVA: 0x00009DC0 File Offset: 0x00007FC0
		internal static string Validator_InvalidType(object p0)
		{
			return TextRes.GetString("Validator_InvalidType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid spatial data: the spatial type "FullGlobe" cannot be part of a collection type."
		/// </summary>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00009DE3 File Offset: 0x00007FE3
		internal static string Validator_FullGlobeInCollection
		{
			get
			{
				return TextRes.GetString("Validator_FullGlobeInCollection");
			}
		}

		/// <summary>
		/// A string like "Invalid spatial data: the spatial type "LineString" must contain at least two points."
		/// </summary>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00009DEF File Offset: 0x00007FEF
		internal static string Validator_LineStringNeedsTwoPoints
		{
			get
			{
				return TextRes.GetString("Validator_LineStringNeedsTwoPoints");
			}
		}

		/// <summary>
		/// A string like "Invalid spatial data: the spatial type "FullGlobe" cannot contain figures."
		/// </summary>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00009DFB File Offset: 0x00007FFB
		internal static string Validator_FullGlobeCannotHaveElements
		{
			get
			{
				return TextRes.GetString("Validator_FullGlobeCannotHaveElements");
			}
		}

		/// <summary>
		/// A string like "Invalid spatial data: only {0} levels of nesting are supported in collection types."
		/// </summary>
		// Token: 0x06000397 RID: 919 RVA: 0x00009E08 File Offset: 0x00008008
		internal static string Validator_NestingOverflow(object p0)
		{
			return TextRes.GetString("Validator_NestingOverflow", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid spatial data: the coordinates ({0} {1} {2} {3}) are not valid."
		/// </summary>
		// Token: 0x06000398 RID: 920 RVA: 0x00009E2C File Offset: 0x0000802C
		internal static string Validator_InvalidPointCoordinate(object p0, object p1, object p2, object p3)
		{
			return TextRes.GetString("Validator_InvalidPointCoordinate", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "Invalid spatial data: expected call to "{0}" but got call to "{1}"."
		/// </summary>
		// Token: 0x06000399 RID: 921 RVA: 0x00009E5C File Offset: 0x0000805C
		internal static string Validator_UnexpectedCall(object p0, object p1)
		{
			return TextRes.GetString("Validator_UnexpectedCall", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Invalid spatial data: expected call to "{0}" or "{1}" but got call to "{2}"."
		/// </summary>
		// Token: 0x0600039A RID: 922 RVA: 0x00009E84 File Offset: 0x00008084
		internal static string Validator_UnexpectedCall2(object p0, object p1, object p2)
		{
			return TextRes.GetString("Validator_UnexpectedCall2", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Invalid spatial data: A polygon ring must contain at least four points, and the last point must be equal to the first point."
		/// </summary>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00009EAF File Offset: 0x000080AF
		internal static string Validator_InvalidPolygonPoints
		{
			get
			{
				return TextRes.GetString("Validator_InvalidPolygonPoints");
			}
		}

		/// <summary>
		/// A string like "Invalid latitude coordinate {0}. A latitude coordinate must be a value between -90.0 and +90.0 degrees."
		/// </summary>
		// Token: 0x0600039C RID: 924 RVA: 0x00009EBC File Offset: 0x000080BC
		internal static string Validator_InvalidLatitudeCoordinate(object p0)
		{
			return TextRes.GetString("Validator_InvalidLatitudeCoordinate", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid longitude coordinate {0}. A longitude coordinate must be a value between -15069.0 and +15069.0 degrees"
		/// </summary>
		// Token: 0x0600039D RID: 925 RVA: 0x00009EE0 File Offset: 0x000080E0
		internal static string Validator_InvalidLongitudeCoordinate(object p0)
		{
			return TextRes.GetString("Validator_InvalidLongitudeCoordinate", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A geography operation was called while processing a geometric shape."
		/// </summary>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00009F03 File Offset: 0x00008103
		internal static string Validator_UnexpectedGeography
		{
			get
			{
				return TextRes.GetString("Validator_UnexpectedGeography");
			}
		}

		/// <summary>
		/// A string like "A geometry operation was called while processing a geographic shape."
		/// </summary>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00009F0F File Offset: 0x0000810F
		internal static string Validator_UnexpectedGeometry
		{
			get
			{
				return TextRes.GetString("Validator_UnexpectedGeometry");
			}
		}

		/// <summary>
		/// A string like "Invalid GeoJSON. The '{0}' member is required, but was not found."
		/// </summary>
		// Token: 0x060003A0 RID: 928 RVA: 0x00009F1C File Offset: 0x0000811C
		internal static string GeoJsonReader_MissingRequiredMember(object p0)
		{
			return TextRes.GetString("GeoJsonReader_MissingRequiredMember", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid GeoJSON. A position must contain at least two and no more than four elements."
		/// </summary>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00009F3F File Offset: 0x0000813F
		internal static string GeoJsonReader_InvalidPosition
		{
			get
			{
				return TextRes.GetString("GeoJsonReader_InvalidPosition");
			}
		}

		/// <summary>
		/// A string like "Invalid GeoJSON. The value '{0}' is not a valid value for the 'type' member."
		/// </summary>
		// Token: 0x060003A2 RID: 930 RVA: 0x00009F4C File Offset: 0x0000814C
		internal static string GeoJsonReader_InvalidTypeName(object p0)
		{
			return TextRes.GetString("GeoJsonReader_InvalidTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid GeoJSON. A null value was found in an array element where nulls are not allowed."
		/// </summary>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00009F6F File Offset: 0x0000816F
		internal static string GeoJsonReader_InvalidNullElement
		{
			get
			{
				return TextRes.GetString("GeoJsonReader_InvalidNullElement");
			}
		}

		/// <summary>
		/// A string like "Invalid GeoJSON. A non-numeric value was found in an array element where a numeric value was expected."
		/// </summary>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00009F7B File Offset: 0x0000817B
		internal static string GeoJsonReader_ExpectedNumeric
		{
			get
			{
				return TextRes.GetString("GeoJsonReader_ExpectedNumeric");
			}
		}

		/// <summary>
		/// A string like "Invalid GeoJSON. A primitive value was found in an array element where an array was expected."
		/// </summary>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00009F87 File Offset: 0x00008187
		internal static string GeoJsonReader_ExpectedArray
		{
			get
			{
				return TextRes.GetString("GeoJsonReader_ExpectedArray");
			}
		}

		/// <summary>
		/// A string like "Invalid GeoJSON. The value '{0}' is not a recognized CRS type."
		/// </summary>
		// Token: 0x060003A6 RID: 934 RVA: 0x00009F94 File Offset: 0x00008194
		internal static string GeoJsonReader_InvalidCrsType(object p0)
		{
			return TextRes.GetString("GeoJsonReader_InvalidCrsType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid GeoJSON. The value '{0}' is not a recognized CRS name."
		/// </summary>
		// Token: 0x060003A7 RID: 935 RVA: 0x00009FB8 File Offset: 0x000081B8
		internal static string GeoJsonReader_InvalidCrsName(object p0)
		{
			return TextRes.GetString("GeoJsonReader_InvalidCrsName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot read the value '{0}' for the property '{1}' as a quoted JSON string value."
		/// </summary>
		// Token: 0x060003A8 RID: 936 RVA: 0x00009FDC File Offset: 0x000081DC
		internal static string JsonReaderExtensions_CannotReadPropertyValueAsString(object p0, object p1)
		{
			return TextRes.GetString("JsonReaderExtensions_CannotReadPropertyValueAsString", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Cannot read the value '{0}' as a JSON object."
		/// </summary>
		// Token: 0x060003A9 RID: 937 RVA: 0x0000A004 File Offset: 0x00008204
		internal static string JsonReaderExtensions_CannotReadValueAsJsonObject(object p0)
		{
			return TextRes.GetString("JsonReaderExtensions_CannotReadValueAsJsonObject", new object[] { p0 });
		}
	}
}
