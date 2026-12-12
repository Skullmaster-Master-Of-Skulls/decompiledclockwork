using System;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Helper methods used by the OData reader for the JsonLight format.
	/// </summary>
	// Token: 0x0200013F RID: 319
	internal static class ODataJsonLightUtils
	{
		/// <summary>
		/// Determines if the specified property name is a name of a metadata reference property.
		/// </summary>
		/// <param name="propertyName">The name of the property.</param>
		/// <returns>true if <paramref name="propertyName" /> is a name of a metadata reference property, false otherwise.</returns>
		// Token: 0x06000880 RID: 2176 RVA: 0x0001B8A0 File Offset: 0x00019AA0
		internal static bool IsMetadataReferenceProperty(string propertyName)
		{
			return propertyName.IndexOf('#') >= 0;
		}

		/// <summary>
		/// Gets the fully qualified function import name from the metadata reference property name.
		/// </summary>
		/// <param name="metadataDocumentUri">The metadata document Uri.</param>
		/// <param name="metadataReferencePropertyName">The metadata reference property name.</param>
		/// <param name="firstParameterTypeName">The first parameter name, if any are present in the given string.</param>
		/// <returns>The fully qualified function import name.</returns>
		// Token: 0x06000881 RID: 2177 RVA: 0x0001B8B0 File Offset: 0x00019AB0
		internal static string GetFullyQualifiedFunctionImportName(Uri metadataDocumentUri, string metadataReferencePropertyName, out string firstParameterTypeName)
		{
			string text = ODataJsonLightUtils.GetUriFragmentFromMetadataReferencePropertyName(metadataDocumentUri, metadataReferencePropertyName);
			firstParameterTypeName = null;
			int num = text.IndexOf('(');
			if (num > -1)
			{
				string text2 = text.Substring(num + 1);
				text = text.Substring(0, num);
				firstParameterTypeName = text2.Split(ODataJsonLightUtils.ParameterSeparatorSplitCharacters).First<string>().Trim(ODataJsonLightUtils.CharactersToTrimFromParameters);
			}
			return text;
		}

		/// <summary>
		/// Gets the Uri fragment from the metadata reference property name.
		/// </summary>
		/// <param name="metadataDocumentUri">The metadata document Uri.</param>
		/// <param name="propertyName">The metadata reference property name.</param>
		/// <returns>The Uri fragment which corresponds to action/function names, etc.</returns>
		// Token: 0x06000882 RID: 2178 RVA: 0x0001B908 File Offset: 0x00019B08
		internal static string GetUriFragmentFromMetadataReferencePropertyName(Uri metadataDocumentUri, string propertyName)
		{
			return ODataJsonLightUtils.GetAbsoluteUriFromMetadataReferencePropertyName(metadataDocumentUri, propertyName).GetComponents(UriComponents.Fragment, UriFormat.Unescaped);
		}

		/// <summary>
		/// Converts the metadata reference property name to an absolute Uri.
		/// </summary>
		/// <param name="metadataDocumentUri">The metadata document uri.</param>
		/// <param name="propertyName">The metadata reference property name.</param>
		/// <returns>The absolute Uri for the metadata reference property name.</returns>
		// Token: 0x06000883 RID: 2179 RVA: 0x0001B926 File Offset: 0x00019B26
		internal static Uri GetAbsoluteUriFromMetadataReferencePropertyName(Uri metadataDocumentUri, string propertyName)
		{
			if (propertyName[0] == '#')
			{
				propertyName = UriUtils.EnsureEscapedFragment(propertyName);
				return new Uri(metadataDocumentUri, propertyName);
			}
			return new Uri(propertyName, UriKind.Absolute);
		}

		/// <summary>
		/// Calculates the metadata reference name for the given function import. When there is no overload to the function, this method will
		/// return the container qualified function import name.  When there is overload to the function this method will
		/// return FQFN([comma separated parameter type names]) to disambiguate between different overloads.
		/// </summary>
		/// <param name="functionImport">The function import in question.</param>
		/// <returns>The metadata reference name for the given function import.</returns>
		// Token: 0x06000884 RID: 2180 RVA: 0x0001B94C File Offset: 0x00019B4C
		internal static string GetMetadataReferenceName(IEdmFunctionImport functionImport)
		{
			string text = functionImport.FullName();
			bool flag = functionImport.Container.FindFunctionImports(functionImport.Name).Take<IEdmFunctionImport>(2).Count<IEdmFunctionImport>() > 1;
			if (flag)
			{
				text = functionImport.FullNameWithParameters();
			}
			return text;
		}

		/// <summary>
		/// Creates an ODataAction or ODataFunction from a function import.
		/// </summary>
		/// <param name="metadataDocumentUri">The metadata document uri.</param>
		/// <param name="metadataReferencePropertyName">The metadata reference property name.</param>
		/// <param name="functionImport">The function import to create the ODataOperation for.</param>
		/// <param name="isAction">true if the created ODataOperation is an ODataAction, false otherwise.</param>
		/// <returns>The created ODataAction or ODataFunction.</returns>
		// Token: 0x06000885 RID: 2181 RVA: 0x0001B98C File Offset: 0x00019B8C
		internal static ODataOperation CreateODataOperation(Uri metadataDocumentUri, string metadataReferencePropertyName, IEdmFunctionImport functionImport, out bool isAction)
		{
			isAction = functionImport.IsSideEffecting;
			ODataOperation odataOperation = (isAction ? new ODataAction() : new ODataFunction());
			odataOperation.Metadata = ODataJsonLightUtils.GetAbsoluteUriFromMetadataReferencePropertyName(metadataDocumentUri, metadataReferencePropertyName);
			return odataOperation;
		}

		/// <summary>
		/// The character array used for splitting apart the operation parameter type names in a metadata link. Contains ','.
		/// </summary>
		// Token: 0x04000349 RID: 841
		private static readonly char[] ParameterSeparatorSplitCharacters = new char[] { ","[0] };

		/// <summary>
		/// The set of characters to trim from the parameters of an operation. Contains '(' and ')'.
		/// </summary>
		// Token: 0x0400034A RID: 842
		private static readonly char[] CharactersToTrimFromParameters = new char[] { '(', ')' };
	}
}
