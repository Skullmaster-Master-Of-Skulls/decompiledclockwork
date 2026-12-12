using System;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Constants for the JSON Lite format.
	/// </summary>
	// Token: 0x02000169 RID: 361
	internal static class JsonLightConstants
	{
		/// <summary>The prefix for OData annotation names.</summary>
		// Token: 0x040003A8 RID: 936
		internal const string ODataAnnotationNamespacePrefix = "odata.";

		/// <summary>The separator of property annotations.</summary>
		// Token: 0x040003A9 RID: 937
		internal const char ODataPropertyAnnotationSeparatorChar = '@';

		/// <summary>The value 'true' for the OData null annotation.</summary>
		// Token: 0x040003AA RID: 938
		internal const string ODataNullAnnotationTrueValue = "true";

		/// <summary>The 'value' property name for the Json Light value property.</summary>
		// Token: 0x040003AB RID: 939
		internal const string ODataValuePropertyName = "value";

		/// <summary>The name of the property returned for a singleton $links query.</summary>
		// Token: 0x040003AC RID: 940
		internal const string ODataEntityReferenceLinkUrlName = "url";

		/// <summary>The name of the property returned for a URL of a workspace collection.</summary>
		// Token: 0x040003AD RID: 941
		internal const string ODataWorkspaceCollectionUrlName = "url";

		/// <summary>The name of the property returned for a name of a workspace collection.</summary>
		// Token: 0x040003AE RID: 942
		internal const string ODataWorkspaceCollectionNameName = "name";

		/// <summary>The 'name' property name of an annotation group declaration.</summary>
		// Token: 0x040003AF RID: 943
		internal const string ODataAnnotationGroupNamePropertyName = "name";

		/// <summary>The name of the $select query option.</summary>
		// Token: 0x040003B0 RID: 944
		internal const string MetadataUriSelectQueryOptionName = "$select";

		/// <summary>The '=' character used to separate a query option name from its value.</summary>
		// Token: 0x040003B1 RID: 945
		internal const char MetadataUriQueryOptionValueSeparator = '=';

		/// <summary>The '&amp;' separator character between query options.</summary>
		// Token: 0x040003B2 RID: 946
		internal const char MetadataUriQueryOptionSeparator = '&';

		/// <summary>The hash sign acting as fragment indicator in a metadata URI.</summary>
		// Token: 0x040003B3 RID: 947
		internal const char MetadataUriFragmentIndicator = '#';

		/// <summary>The slash sign used as separator in the fragment of a metadata URI.</summary>
		// Token: 0x040003B4 RID: 948
		internal const char MetadataUriFragmentPartSeparator = '/';

		/// <summary>The @Element token that indicates that the payload is a single item from a set.</summary>
		// Token: 0x040003B5 RID: 949
		internal const string MetadataUriFragmentItemSelector = "@Element";

		/// <summary>The '(' used to mark the start of function parameters in the fragment of a metadata URI.</summary>
		// Token: 0x040003B6 RID: 950
		internal const char FunctionParameterStart = '(';

		/// <summary>The ')' used to mark the end of function parameters in the fragment of a metadata URI.</summary>
		// Token: 0x040003B7 RID: 951
		internal const char FunctionParameterEnd = ')';

		/// <summary>The "," to use as the separator for the function parameters in the fragment of a metadata URI.</summary>
		// Token: 0x040003B8 RID: 952
		internal const string FunctionParameterSeparator = ",";

		/// <summary>The token that indicates the payload is a property with null value.</summary>
		// Token: 0x040003B9 RID: 953
		internal const string MetadataUriFragmentNull = "Edm.Null";
	}
}
