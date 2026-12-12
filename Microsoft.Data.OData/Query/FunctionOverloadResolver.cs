using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.Metadata;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Helper class to help bind function overloads. 
	/// This is shared between path and filter/orderby function resolution.
	/// </summary>
	// Token: 0x0200001B RID: 27
	internal static class FunctionOverloadResolver
	{
		/// <summary>
		/// Given a list of possible functions and a list of parameter names, choose a single function that exactly matches
		/// the parameter names. If more than one function matches, throw.
		/// </summary>
		/// <remarks>
		/// Binding parameters will be ignored in this method. Only non-binding parameters are matched.
		/// </remarks>
		/// <param name="functionImports">The list of function imports to search.</param>
		/// <param name="parameters">The list of non-binding parameter names to match.</param>
		/// <param name="functionName">Name of the function. Only used for error strings.</param>
		/// <returns>A single function import that matches the parameter names exactly.</returns>
		// Token: 0x060000AA RID: 170 RVA: 0x00003CCC File Offset: 0x00001ECC
		internal static IEdmFunctionImport ResolveOverloadsByParameterNames(ICollection<IEdmFunctionImport> functionImports, ICollection<string> parameters, string functionName)
		{
			IEdmFunctionImport edmFunctionImport = null;
			foreach (IEdmFunctionImport edmFunctionImport2 in functionImports)
			{
				IEnumerable<IEdmFunctionParameter> enumerable = edmFunctionImport2.Parameters;
				if (edmFunctionImport2.IsBindable)
				{
					enumerable = enumerable.Skip<IEdmFunctionParameter>(1);
				}
				List<IEdmFunctionParameter> list = enumerable.ToList<IEdmFunctionParameter>();
				if (list.Count == parameters.Count)
				{
					if (!list.Any<IEdmFunctionParameter>((IEdmFunctionParameter p) => parameters.All<string>((string k) => k != p.Name)))
					{
						if (edmFunctionImport != null)
						{
							throw new ODataException(Strings.FunctionOverloadResolver_NoSingleMatchFound(functionName, string.Join(", ", parameters.ToArray<string>())));
						}
						edmFunctionImport = edmFunctionImport2;
					}
				}
			}
			return edmFunctionImport;
		}

		/// <summary>
		/// Try to resolve a function from the given inputs.
		/// </summary>
		/// <param name="identifier">The identifier of the function that we're trying to find</param>
		/// <param name="parameterNames">the names of the parameters to search for.</param>
		/// <param name="bindingType">the type of the previous segment</param>
		/// <param name="model">the model to use to look up the function import</param>
		/// <param name="matchingFunctionImport">The single matching function found.</param>
		/// <returns>True if a function was matched, false otherwise. Will throw if the model has illegal function imports.</returns>
		// Token: 0x060000AB RID: 171 RVA: 0x00003DB0 File Offset: 0x00001FB0
		internal static bool ResolveFunctionsFromList(string identifier, IList<string> parameterNames, IEdmType bindingType, IEdmModel model, out IEdmFunctionImport matchingFunctionImport)
		{
			if (bindingType != null && bindingType.IsOpenType() && !identifier.Contains("."))
			{
				matchingFunctionImport = null;
				return false;
			}
			IODataUriParserModelExtensions iodataUriParserModelExtensions = model as IODataUriParserModelExtensions;
			if (iodataUriParserModelExtensions != null)
			{
				matchingFunctionImport = iodataUriParserModelExtensions.FindFunctionImportByBindingParameterType(bindingType, identifier, parameterNames);
				return matchingFunctionImport != null;
			}
			IList<IEdmFunctionImport> list = model.FindFunctionImportsBySpecificBindingParameterType(bindingType, identifier).ToList<IEdmFunctionImport>();
			if (list.Count == 0)
			{
				matchingFunctionImport = null;
				return false;
			}
			if (!list.AllHaveEqualReturnTypeAndAttributes())
			{
				throw new ODataException(Strings.RequestUriProcessor_FoundInvalidFunctionImport(identifier));
			}
			if (!list.Any<IEdmFunctionImport>((IEdmFunctionImport f) => f.IsSideEffecting))
			{
				matchingFunctionImport = FunctionOverloadResolver.ResolveOverloadsByParameterNames(list, parameterNames, identifier);
				return matchingFunctionImport != null;
			}
			if (list.Count > 1)
			{
				throw new ODataException(Strings.FunctionOverloadResolver_MultipleActionOverloads(identifier));
			}
			if (parameterNames.Count<string>() != 0)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.RequestUriProcessor_SegmentDoesNotSupportKeyPredicates(identifier));
			}
			matchingFunctionImport = list.Single<IEdmFunctionImport>();
			return true;
		}
	}
}
