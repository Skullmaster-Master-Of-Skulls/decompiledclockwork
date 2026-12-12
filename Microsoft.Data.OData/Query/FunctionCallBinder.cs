using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class that knows how to bind function call tokens.
	/// </summary>
	// Token: 0x0200002B RID: 43
	internal sealed class FunctionCallBinder
	{
		/// <summary>
		/// Constructs a FunctionCallBinder with the given method to be used binding the parent token if needed.
		/// </summary>
		/// <param name="bindMethod">Method to use for binding the parent token, if needed.</param>
		// Token: 0x06000112 RID: 274 RVA: 0x00005484 File Offset: 0x00003684
		internal FunctionCallBinder(MetadataBinder.QueryTokenVisitor bindMethod)
		{
			this.bindMethod = bindMethod;
		}

		/// <summary>
		/// Promotes types of arguments to match signature if possible.
		/// </summary>
		/// <param name="signature">The signature to match the types to.</param>
		/// <param name="argumentNodes">The types to promote.</param>
		// Token: 0x06000113 RID: 275 RVA: 0x00005494 File Offset: 0x00003694
		internal static void TypePromoteArguments(FunctionSignature signature, List<QueryNode> argumentNodes)
		{
			for (int i = 0; i < argumentNodes.Count; i++)
			{
				SingleValueNode singleValueNode = (SingleValueNode)argumentNodes[i];
				IEdmTypeReference edmTypeReference = signature.ArgumentTypes[i];
				argumentNodes[i] = MetadataBindingUtils.ConvertToTypeIfNeeded(singleValueNode, edmTypeReference);
			}
		}

		/// <summary>
		/// Checks that all arguments are SingleValueNodes
		/// </summary>
		/// <param name="functionName">The name of the function the arguments are from.</param>
		/// <param name="argumentNodes">The arguments to validate.</param>
		/// <returns>Returns the types of the arguments provided.</returns>
		// Token: 0x06000114 RID: 276 RVA: 0x000054D8 File Offset: 0x000036D8
		internal static IEdmTypeReference[] EnsureArgumentsAreSingleValue(string functionName, List<QueryNode> argumentNodes)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(functionName, "functionCallToken");
			ExceptionUtils.CheckArgumentNotNull<List<QueryNode>>(argumentNodes, "argumentNodes");
			IEdmTypeReference[] array = new IEdmTypeReference[argumentNodes.Count];
			for (int i = 0; i < argumentNodes.Count; i++)
			{
				SingleValueNode singleValueNode = argumentNodes[i] as SingleValueNode;
				if (singleValueNode == null)
				{
					throw new ODataException(Strings.MetadataBinder_FunctionArgumentNotSingleValue(functionName));
				}
				array[i] = singleValueNode.TypeReference;
			}
			return array;
		}

		/// <summary>
		/// Finds the signature that best matches the arguments
		/// </summary>
		/// <param name="functionName">The name of the function</param>
		/// <param name="argumentTypes">The types of the arguments</param>
		/// <param name="signatures">The signatures to match against</param>
		/// <returns>Returns the matching signature or throws</returns>
		// Token: 0x06000115 RID: 277 RVA: 0x00005564 File Offset: 0x00003764
		internal static FunctionSignatureWithReturnType MatchSignatureToBuiltInFunction(string functionName, IEdmTypeReference[] argumentTypes, FunctionSignatureWithReturnType[] signatures)
		{
			int argumentCount = argumentTypes.Length;
			FunctionSignatureWithReturnType functionSignatureWithReturnType;
			if (argumentTypes.All<IEdmTypeReference>((IEdmTypeReference a) => a == null) && argumentCount > 0)
			{
				functionSignatureWithReturnType = signatures.FirstOrDefault<FunctionSignatureWithReturnType>((FunctionSignatureWithReturnType candidateFunction) => candidateFunction.ArgumentTypes.Count<IEdmTypeReference>() == argumentCount);
				if (functionSignatureWithReturnType == null)
				{
					throw new ODataException(Strings.FunctionCallBinder_CannotFindASuitableOverload(functionName, argumentTypes.Count<IEdmTypeReference>()));
				}
				functionSignatureWithReturnType = new FunctionSignatureWithReturnType(null, functionSignatureWithReturnType.ArgumentTypes);
			}
			else
			{
				functionSignatureWithReturnType = TypePromotionUtils.FindBestFunctionSignature(signatures, argumentTypes);
				if (functionSignatureWithReturnType == null)
				{
					throw new ODataException(Strings.MetadataBinder_NoApplicableFunctionFound(functionName, BuiltInFunctions.BuildFunctionSignatureListDescription(functionName, signatures)));
				}
			}
			return functionSignatureWithReturnType;
		}

		/// <summary>
		/// Finds all signatures for the given function name.
		/// </summary>
		/// <param name="functionName">The function to get the signatures for.</param>
		/// <returns>The signatures which match the supplied function name.</returns>
		// Token: 0x06000116 RID: 278 RVA: 0x00005610 File Offset: 0x00003810
		internal static FunctionSignatureWithReturnType[] GetBuiltInFunctionSignatures(string functionName)
		{
			FunctionSignatureWithReturnType[] array;
			if (!BuiltInFunctions.TryGetBuiltInFunction(functionName, out array))
			{
				throw new ODataException(Strings.MetadataBinder_UnknownFunction(functionName));
			}
			return array;
		}

		/// <summary>
		/// Binds the token to a SingleValueFunctionCallNode
		/// </summary>
		/// <param name="functionCallToken">Token to bind</param>
		/// <param name="state">The current state of the binding algorithm</param>
		/// <returns>The resulting SingleValueFunctionCallNode</returns>
		// Token: 0x06000117 RID: 279 RVA: 0x00005644 File Offset: 0x00003844
		internal QueryNode BindFunctionCall(FunctionCallToken functionCallToken, BindingState state)
		{
			ExceptionUtils.CheckArgumentNotNull<FunctionCallToken>(functionCallToken, "functionCallToken");
			ExceptionUtils.CheckArgumentNotNull<string>(functionCallToken.Name, "functionCallToken.Name");
			QueryNode queryNode;
			if (functionCallToken.Source != null)
			{
				queryNode = this.bindMethod(functionCallToken.Source);
			}
			else
			{
				queryNode = NodeFactory.CreateRangeVariableReferenceNode(state.ImplicitRangeVariable);
			}
			QueryNode queryNode2;
			if (this.TryBindIdentifier(functionCallToken.Name, functionCallToken.Arguments, queryNode, state, out queryNode2))
			{
				return queryNode2;
			}
			if (this.TryBindIdentifier(functionCallToken.Name, functionCallToken.Arguments, null, state, out queryNode2))
			{
				return queryNode2;
			}
			List<QueryNode> list = new List<QueryNode>(functionCallToken.Arguments.Select<FunctionParameterToken, QueryNode>((FunctionParameterToken ar) => this.bindMethod(ar)));
			return FunctionCallBinder.BindAsBuiltInFunction(functionCallToken, state, list);
		}

		/// <summary>
		/// Try to bind an end path token as a function call. Used for bound functions without parameters
		/// that parse as end path tokens syntactically
		/// </summary>
		/// <param name="endPathToken">the end path token to bind</param>
		/// <param name="parent">the parent node to this end path token.</param>
		/// <param name="state">the current state of the binding algorithm</param>
		/// <param name="boundFunction">a single value function call node representing the function call, if it exists</param>
		/// <returns>true if we found a function for this token, false otherwise.</returns>
		// Token: 0x06000118 RID: 280 RVA: 0x000056EF File Offset: 0x000038EF
		internal bool TryBindEndPathAsFunctionCall(EndPathToken endPathToken, QueryNode parent, BindingState state, out QueryNode boundFunction)
		{
			return this.TryBindIdentifier(endPathToken.Identifier, null, parent, state, out boundFunction);
		}

		/// <summary>
		/// Try to bind an inner path token as a function call. Used for bound functions without parameters
		/// that parse as inner path tokens syntactically
		/// </summary>
		/// <param name="innerPathToken">the end path token to bind</param>
		/// <param name="parent">the parent node to this end path token.</param>
		/// <param name="state">the current state of the binding algorithm</param>
		/// <param name="boundFunction">a single value function call node representing the function call, if it exists</param>
		/// <returns>true if we found a function for this token, false otherwise.</returns>
		// Token: 0x06000119 RID: 281 RVA: 0x00005702 File Offset: 0x00003902
		internal bool TryBindInnerPathAsFunctionCall(InnerPathToken innerPathToken, QueryNode parent, BindingState state, out QueryNode boundFunction)
		{
			return this.TryBindIdentifier(innerPathToken.Identifier, null, parent, state, out boundFunction);
		}

		/// <summary>
		/// Try to bind a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.DottedIdentifierToken" /> as a function call. Used for container qualified functions without parameters.
		/// </summary>
		/// <param name="dottedIdentifierToken">the dotted identifier token to bind</param>
		/// <param name="parent">the semantically bound parent node for this dotted identifier</param>
		/// <param name="state">the current stat of the binding algorithm</param>
		/// <param name="boundFunction">a single value function call node representing the function call, if we found one.</param>
		/// <returns>true if we found a function for this token, false otherwise.</returns>
		// Token: 0x0600011A RID: 282 RVA: 0x00005715 File Offset: 0x00003915
		internal bool TryBindDottedIdentifierAsFunctionCall(DottedIdentifierToken dottedIdentifierToken, SingleValueNode parent, BindingState state, out QueryNode boundFunction)
		{
			return this.TryBindIdentifier(dottedIdentifierToken.Identifier, null, parent, state, out boundFunction);
		}

		/// <summary>
		/// Bind this function call token as a built in function
		/// </summary>
		/// <param name="functionCallToken">the function call token to bidn</param>
		/// <param name="state">the current state of the binding algorithm</param>
		/// <param name="argumentNodes">list of semantically bound arguments</param>
		/// <returns>A function call node bound to this function.</returns>
		// Token: 0x0600011B RID: 283 RVA: 0x00005728 File Offset: 0x00003928
		private static QueryNode BindAsBuiltInFunction(FunctionCallToken functionCallToken, BindingState state, List<QueryNode> argumentNodes)
		{
			if (functionCallToken.Source != null)
			{
				throw new ODataException(Strings.FunctionCallBinder_BuiltInFunctionMustHaveHaveNullParent(functionCallToken.Name));
			}
			if (FunctionCallBinder.IsUnboundFunction(functionCallToken.Name))
			{
				return FunctionCallBinder.CreateUnboundFunctionNode(functionCallToken, argumentNodes, state);
			}
			FunctionSignatureWithReturnType[] builtInFunctionSignatures = FunctionCallBinder.GetBuiltInFunctionSignatures(functionCallToken.Name);
			IEdmTypeReference[] array = FunctionCallBinder.EnsureArgumentsAreSingleValue(functionCallToken.Name, argumentNodes);
			FunctionSignatureWithReturnType functionSignatureWithReturnType = FunctionCallBinder.MatchSignatureToBuiltInFunction(functionCallToken.Name, array, builtInFunctionSignatures);
			if (functionSignatureWithReturnType.ReturnType != null)
			{
				FunctionCallBinder.TypePromoteArguments(functionSignatureWithReturnType, argumentNodes);
			}
			IEdmTypeReference returnType = functionSignatureWithReturnType.ReturnType;
			return new SingleValueFunctionCallNode(functionCallToken.Name, new ReadOnlyCollection<QueryNode>(argumentNodes), returnType);
		}

		/// <summary>
		/// Try to bind an identifier to a FunctionCallNode
		/// </summary>
		/// <param name="identifier">the identifier to bind</param>
		/// <param name="arguments">the semantically bound list of arguments.</param>
		/// <param name="parent">a semantically bound parent node.</param>
		/// <param name="state">the current state of the binding algorithm</param>
		/// <param name="boundFunction">a single value function call node representing this funciton call, if we found one.</param>
		/// <returns>true if we found a function for this token.</returns>
		// Token: 0x0600011C RID: 284 RVA: 0x000057CC File Offset: 0x000039CC
		private bool TryBindIdentifier(string identifier, IEnumerable<FunctionParameterToken> arguments, QueryNode parent, BindingState state, out QueryNode boundFunction)
		{
			boundFunction = null;
			IEdmType edmType = null;
			SingleValueNode singleValueNode = parent as SingleValueNode;
			if (singleValueNode != null)
			{
				if (singleValueNode.TypeReference != null)
				{
					edmType = singleValueNode.TypeReference.Definition;
				}
			}
			else
			{
				CollectionNode collectionNode = parent as CollectionNode;
				if (collectionNode != null)
				{
					edmType = collectionNode.CollectionType.Definition;
				}
			}
			if (!UriEdmHelpers.IsBindingTypeValid(edmType))
			{
				return false;
			}
			List<FunctionParameterToken> list = ((arguments == null) ? new List<FunctionParameterToken>() : arguments.ToList<FunctionParameterToken>());
			IEdmFunctionImport edmFunctionImport;
			if (!FunctionOverloadResolver.ResolveFunctionsFromList(identifier, list.Select<FunctionParameterToken, string>((FunctionParameterToken ar) => ar.ParameterName).ToList<string>(), edmType, state.Model, out edmFunctionImport))
			{
				return false;
			}
			if (singleValueNode != null && singleValueNode.TypeReference == null)
			{
				throw new ODataException(Strings.FunctionCallBinder_CallingFunctionOnOpenProperty(identifier));
			}
			if (edmFunctionImport.IsSideEffecting)
			{
				return false;
			}
			ICollection<FunctionParameterToken> collection;
			if (!FunctionParameterParser.TryParseFunctionParameters(list, state.Configuration, edmFunctionImport, out collection))
			{
				return false;
			}
			IEnumerable<QueryNode> enumerable = collection.Select<FunctionParameterToken, QueryNode>((FunctionParameterToken p) => this.bindMethod(p));
			IEdmTypeReference returnType = edmFunctionImport.ReturnType;
			IEdmEntitySet edmEntitySet = null;
			SingleEntityNode singleEntityNode = parent as SingleEntityNode;
			if (singleEntityNode != null)
			{
				edmEntitySet = edmFunctionImport.GetTargetEntitySet(singleEntityNode.EntitySet, state.Model);
			}
			if (returnType.IsEntity())
			{
				boundFunction = new SingleEntityFunctionCallNode(identifier, new IEdmFunctionImport[] { edmFunctionImport }, enumerable, (IEdmEntityTypeReference)returnType.Definition.ToTypeReference(), edmEntitySet, parent);
			}
			else if (returnType.IsEntityCollection())
			{
				IEdmCollectionTypeReference edmCollectionTypeReference = (IEdmCollectionTypeReference)returnType;
				boundFunction = new EntityCollectionFunctionCallNode(identifier, new IEdmFunctionImport[] { edmFunctionImport }, enumerable, edmCollectionTypeReference, edmEntitySet, parent);
			}
			else if (returnType.IsCollection())
			{
				IEdmCollectionTypeReference edmCollectionTypeReference2 = (IEdmCollectionTypeReference)returnType;
				boundFunction = new CollectionFunctionCallNode(identifier, new IEdmFunctionImport[] { edmFunctionImport }, enumerable, edmCollectionTypeReference2, parent);
			}
			else
			{
				boundFunction = new SingleValueFunctionCallNode(identifier, new IEdmFunctionImport[] { edmFunctionImport }, enumerable, returnType, parent);
			}
			return true;
		}

		/// <summary>
		/// Determines whether this is a function that we don't bind to a BuiltInFunction
		/// </summary>
		/// <param name="functionName">name of the function</param>
		/// <returns>true if this is a function that we don't bind</returns>
		// Token: 0x0600011D RID: 285 RVA: 0x000059A4 File Offset: 0x00003BA4
		private static bool IsUnboundFunction(string functionName)
		{
			return FunctionCallBinder.UnboundFunctionNames.Contains(functionName);
		}

		/// <summary>
		/// Build a SingleValueFunctionCallNode for a function that isn't bound to a BuiltInFunction
		/// </summary>
		/// <param name="functionCallToken">original query token for this function</param>
		/// <param name="args">list of already bound query nodes for this function</param>
		/// <param name="state">The current state of the binding algorithm.</param>
		/// <returns>A single value function call node bound to this function.</returns>
		// Token: 0x0600011E RID: 286 RVA: 0x000059B4 File Offset: 0x00003BB4
		private static SingleValueNode CreateUnboundFunctionNode(FunctionCallToken functionCallToken, List<QueryNode> args, BindingState state)
		{
			IEdmTypeReference edmTypeReference = null;
			string name;
			if ((name = functionCallToken.Name) != null)
			{
				if (!(name == "isof"))
				{
					if (name == "cast")
					{
						edmTypeReference = FunctionCallBinder.ValidateAndBuildCastArgs(state, ref args);
						if (edmTypeReference.IsEntity())
						{
							IEdmEntityTypeReference edmEntityTypeReference = edmTypeReference.AsEntity();
							SingleEntityNode singleEntityNode = args.ElementAt<QueryNode>(0) as SingleEntityNode;
							if (singleEntityNode != null)
							{
								return new SingleEntityFunctionCallNode(functionCallToken.Name, args, edmEntityTypeReference, singleEntityNode.EntitySet);
							}
						}
					}
				}
				else
				{
					edmTypeReference = FunctionCallBinder.ValidateAndBuildIsOfArgs(state, ref args);
				}
			}
			return new SingleValueFunctionCallNode(functionCallToken.Name, args, edmTypeReference);
		}

		/// <summary>
		/// Validate the args list (adding the implicit range variable if necessary), and determine the correct return type for a cast function
		/// </summary>
		/// <param name="state">current binding state, used to get the implicit range variable if necessary</param>
		/// <param name="args">list of arguments, could be changed</param>
		/// <returns>the return type from this cast function</returns>
		// Token: 0x0600011F RID: 287 RVA: 0x00005A3D File Offset: 0x00003C3D
		private static IEdmTypeReference ValidateAndBuildCastArgs(BindingState state, ref List<QueryNode> args)
		{
			return FunctionCallBinder.ValidateIsOfOrCast(state, true, ref args);
		}

		/// <summary>
		/// Validate the arguments (adding the implicit range variable if necessary), and determine the correct return type
		/// for an IsOf function
		/// </summary>
		/// <param name="state">the current state of the binding algorithm, used to get the implicit range variable if necessary</param>
		/// <param name="args">current list of args, can be changed</param>
		/// <returns>the correct return type for this function.</returns>
		// Token: 0x06000120 RID: 288 RVA: 0x00005A47 File Offset: 0x00003C47
		private static IEdmTypeReference ValidateAndBuildIsOfArgs(BindingState state, ref List<QueryNode> args)
		{
			return FunctionCallBinder.ValidateIsOfOrCast(state, false, ref args);
		}

		/// <summary>
		/// Validate the arguments to either isof or cast
		/// </summary>
		/// <param name="state">the current state of the binding algorithm</param>
		/// <param name="isCast">flag to indicate which function we're validating</param>
		/// <param name="args">the list of arguments, which could be changed</param>
		/// <returns>the return type of the function.</returns>
		// Token: 0x06000121 RID: 289 RVA: 0x00005A54 File Offset: 0x00003C54
		private static IEdmTypeReference ValidateIsOfOrCast(BindingState state, bool isCast, ref List<QueryNode> args)
		{
			if (args.Count != 1 && args.Count != 2)
			{
				throw new ODataErrorException(Strings.MetadataBinder_CastOrIsOfExpressionWithWrongNumberOfOperands(args.Count));
			}
			ConstantNode constantNode = args.Last<QueryNode>() as ConstantNode;
			IEdmTypeReference edmTypeReference = null;
			if (constantNode != null)
			{
				edmTypeReference = FunctionCallBinder.TryGetTypeReference(state.Model, constantNode.Value as string);
			}
			if (edmTypeReference == null)
			{
				throw new ODataException(Strings.MetadataBinder_CastOrIsOfFunctionWithoutATypeArgument);
			}
			if (edmTypeReference.IsCollection())
			{
				throw new ODataException(Strings.MetadataBinder_CastOrIsOfCollectionsNotSupported);
			}
			if (args.Count == 1)
			{
				args = new List<QueryNode>
				{
					new EntityRangeVariableReferenceNode(state.ImplicitRangeVariable.Name, state.ImplicitRangeVariable as EntityRangeVariable),
					args[0]
				};
			}
			else if (!(args[0] is SingleValueNode))
			{
				throw new ODataException(Strings.MetadataBinder_CastOrIsOfCollectionsNotSupported);
			}
			if (isCast)
			{
				return edmTypeReference;
			}
			return EdmCoreModel.Instance.GetBoolean(true);
		}

		/// <summary>
		/// Try to get an IEdmTypeReference for a given type as a string, returns null if none exists
		/// </summary>
		/// <param name="model">the model for validation</param>
		/// <param name="fullTypeName">the type name to find</param>
		/// <returns>an IEdmTypeReference for this type string.</returns>
		// Token: 0x06000122 RID: 290 RVA: 0x00005B44 File Offset: 0x00003D44
		private static IEdmTypeReference TryGetTypeReference(IEdmModel model, string fullTypeName)
		{
			IEdmTypeReference edmTypeReference = UriEdmHelpers.FindTypeFromModel(model, fullTypeName).ToTypeReference();
			if (edmTypeReference == null)
			{
				return UriEdmHelpers.FindCollectionTypeFromModel(model, fullTypeName);
			}
			return edmTypeReference;
		}

		/// <summary>
		/// Method to use for binding the parent node, if needed.
		/// </summary>
		// Token: 0x04000059 RID: 89
		private readonly MetadataBinder.QueryTokenVisitor bindMethod;

		/// <summary>
		/// The names of functions that we don't bind to BuiltInFunctions
		/// </summary>
		// Token: 0x0400005A RID: 90
		private static readonly string[] UnboundFunctionNames = new string[] { "cast", "isof" };
	}
}
