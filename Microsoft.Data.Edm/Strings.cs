using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	///    Strongly-typed and parameterized string resources.
	/// </summary>
	// Token: 0x02000243 RID: 579
	internal static class Strings
	{
		/// <summary>
		/// A string like "Unexpected primitive type kind."
		/// </summary>
		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x0002A4A3 File Offset: 0x000286A3
		internal static string EdmPrimitive_UnexpectedKind
		{
			get
			{
				return EntityRes.GetString("EdmPrimitive_UnexpectedKind");
			}
		}

		/// <summary>
		/// A string like "Annotations in the 'Documentation' namespace must implement 'IEdmDocumentation', but '{0}' does not."
		/// </summary>
		// Token: 0x06000D55 RID: 3413 RVA: 0x0002A4B0 File Offset: 0x000286B0
		internal static string Annotations_DocumentationPun(object p0)
		{
			return EntityRes.GetString("Annotations_DocumentationPun", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Annotation of type '{0}' cannot be interpreted as '{1}'."
		/// </summary>
		// Token: 0x06000D56 RID: 3414 RVA: 0x0002A4D4 File Offset: 0x000286D4
		internal static string Annotations_TypeMismatch(object p0, object p1)
		{
			return EntityRes.GetString("Annotations_TypeMismatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The annotation must have non-null target."
		/// </summary>
		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x0002A4FB File Offset: 0x000286FB
		internal static string Constructable_VocabularyAnnotationMustHaveTarget
		{
			get
			{
				return EntityRes.GetString("Constructable_VocabularyAnnotationMustHaveTarget");
			}
		}

		/// <summary>
		/// A string like "An entity type or a collection of an entity type is expected."
		/// </summary>
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x0002A507 File Offset: 0x00028707
		internal static string Constructable_EntityTypeOrCollectionOfEntityTypeExpected
		{
			get
			{
				return EntityRes.GetString("Constructable_EntityTypeOrCollectionOfEntityTypeExpected");
			}
		}

		/// <summary>
		/// A string like "Navigation target entity type must be '{0}'."
		/// </summary>
		// Token: 0x06000D59 RID: 3417 RVA: 0x0002A514 File Offset: 0x00028714
		internal static string Constructable_TargetMustBeStock(object p0)
		{
			return EntityRes.GetString("Constructable_TargetMustBeStock", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type '{0}' could not be converted to be a '{1}' type."
		/// </summary>
		// Token: 0x06000D5A RID: 3418 RVA: 0x0002A538 File Offset: 0x00028738
		internal static string TypeSemantics_CouldNotConvertTypeReference(object p0, object p1)
		{
			return EntityRes.GetString("TypeSemantics_CouldNotConvertTypeReference", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An element with type 'None' cannot be used in a model."
		/// </summary>
		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0002A55F File Offset: 0x0002875F
		internal static string EdmModel_CannotUseElementWithTypeNone
		{
			get
			{
				return EntityRes.GetString("EdmModel_CannotUseElementWithTypeNone");
			}
		}

		/// <summary>
		/// A string like "An element with type 'None' cannot be used in an entity container."
		/// </summary>
		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0002A56B File Offset: 0x0002876B
		internal static string EdmEntityContainer_CannotUseElementWithTypeNone
		{
			get
			{
				return EntityRes.GetString("EdmEntityContainer_CannotUseElementWithTypeNone");
			}
		}

		/// <summary>
		/// A string like "The value writer cannot write a value of kind '{0}'."
		/// </summary>
		// Token: 0x06000D5D RID: 3421 RVA: 0x0002A578 File Offset: 0x00028778
		internal static string ValueWriter_NonSerializableValue(object p0)
		{
			return EntityRes.GetString("ValueWriter_NonSerializableValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Value has already been set."
		/// </summary>
		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x0002A59B File Offset: 0x0002879B
		internal static string ValueHasAlreadyBeenSet
		{
			get
			{
				return EntityRes.GetString("ValueHasAlreadyBeenSet");
			}
		}

		/// <summary>
		/// A string like "Path segments must not contain '/' character."
		/// </summary>
		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0002A5A7 File Offset: 0x000287A7
		internal static string PathSegmentMustNotContainSlash
		{
			get
			{
				return EntityRes.GetString("PathSegmentMustNotContainSlash");
			}
		}

		/// <summary>
		/// A string like "Type '{0}' must have a single type annotation with term type '{1}'."
		/// </summary>
		// Token: 0x06000D60 RID: 3424 RVA: 0x0002A5B4 File Offset: 0x000287B4
		internal static string Edm_Evaluator_NoTermTypeAnnotationOnType(object p0, object p1)
		{
			return EntityRes.GetString("Edm_Evaluator_NoTermTypeAnnotationOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Type '{0}' must have a single value annotation with term '{1}'."
		/// </summary>
		// Token: 0x06000D61 RID: 3425 RVA: 0x0002A5DC File Offset: 0x000287DC
		internal static string Edm_Evaluator_NoValueAnnotationOnType(object p0, object p1)
		{
			return EntityRes.GetString("Edm_Evaluator_NoValueAnnotationOnType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Element must have a single value annotation with term '{0}'."
		/// </summary>
		// Token: 0x06000D62 RID: 3426 RVA: 0x0002A604 File Offset: 0x00028804
		internal static string Edm_Evaluator_NoValueAnnotationOnElement(object p0)
		{
			return EntityRes.GetString("Edm_Evaluator_NoValueAnnotationOnElement", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Expression with kind '{0}' cannot be evaluated."
		/// </summary>
		// Token: 0x06000D63 RID: 3427 RVA: 0x0002A628 File Offset: 0x00028828
		internal static string Edm_Evaluator_UnrecognizedExpressionKind(object p0)
		{
			return EntityRes.GetString("Edm_Evaluator_UnrecognizedExpressionKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Function '{0}' is not present in the execution environment."
		/// </summary>
		// Token: 0x06000D64 RID: 3428 RVA: 0x0002A64C File Offset: 0x0002884C
		internal static string Edm_Evaluator_UnboundFunction(object p0)
		{
			return EntityRes.GetString("Edm_Evaluator_UnboundFunction", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Path segment '{0}' has no binding in the execution environment."
		/// </summary>
		// Token: 0x06000D65 RID: 3429 RVA: 0x0002A670 File Offset: 0x00028870
		internal static string Edm_Evaluator_UnboundPath(object p0)
		{
			return EntityRes.GetString("Edm_Evaluator_UnboundPath", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Value fails to match type '{0}'."
		/// </summary>
		// Token: 0x06000D66 RID: 3430 RVA: 0x0002A694 File Offset: 0x00028894
		internal static string Edm_Evaluator_FailedTypeAssertion(object p0)
		{
			return EntityRes.GetString("Edm_Evaluator_FailedTypeAssertion", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The namespace '{0}' is a system namespace and cannot be used by non-system types. Please choose a different namespace."
		/// </summary>
		// Token: 0x06000D67 RID: 3431 RVA: 0x0002A6B8 File Offset: 0x000288B8
		internal static string EdmModel_Validator_Semantic_SystemNamespaceEncountered(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_SystemNamespaceEncountered", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity set '{0}' is based on type '{1}' that has no keys defined."
		/// </summary>
		// Token: 0x06000D68 RID: 3432 RVA: 0x0002A6DC File Offset: 0x000288DC
		internal static string EdmModel_Validator_Semantic_EntitySetTypeHasNoKeys(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EntitySetTypeHasNoKeys", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An end with the name '{0}' is already defined."
		/// </summary>
		// Token: 0x06000D69 RID: 3433 RVA: 0x0002A704 File Offset: 0x00028904
		internal static string EdmModel_Validator_Semantic_DuplicateEndName(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DuplicateEndName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The key specified in entity type '{0}' is not valid. Property '{1}' is referenced more than once in the key element."
		/// </summary>
		// Token: 0x06000D6A RID: 3434 RVA: 0x0002A728 File Offset: 0x00028928
		internal static string EdmModel_Validator_Semantic_DuplicatePropertyNameSpecifiedInEntityKey(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DuplicatePropertyNameSpecifiedInEntityKey", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The complex type '{0}' is marked as abstract. Abstract complex types are only supported in version 1.1 EDM models."
		/// </summary>
		// Token: 0x06000D6B RID: 3435 RVA: 0x0002A750 File Offset: 0x00028950
		internal static string EdmModel_Validator_Semantic_InvalidComplexTypeAbstract(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidComplexTypeAbstract", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The complex type '{0}' has a base type specified. Complex type inheritance is only supported in version 1.1 EDM models."
		/// </summary>
		// Token: 0x06000D6C RID: 3436 RVA: 0x0002A774 File Offset: 0x00028974
		internal static string EdmModel_Validator_Semantic_InvalidComplexTypePolymorphic(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidComplexTypePolymorphic", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The key part '{0}' for type '{1}' is not valid. All parts of the key must be non nullable."
		/// </summary>
		// Token: 0x06000D6D RID: 3437 RVA: 0x0002A798 File Offset: 0x00028998
		internal static string EdmModel_Validator_Semantic_InvalidKeyNullablePart(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidKeyNullablePart", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' in entity type '{1}' is not valid. All properties that are part of the entity key must be of primitive type."
		/// </summary>
		// Token: 0x06000D6E RID: 3438 RVA: 0x0002A7C0 File Offset: 0x000289C0
		internal static string EdmModel_Validator_Semantic_EntityKeyMustBeScalar(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EntityKeyMustBeScalar", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The key usage is not valid. '{0}' cannot define keys because one of its base classes '{1}' defines keys."
		/// </summary>
		// Token: 0x06000D6F RID: 3439 RVA: 0x0002A7E8 File Offset: 0x000289E8
		internal static string EdmModel_Validator_Semantic_InvalidKeyKeyDefinedInBaseClass(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidKeyKeyDefinedInBaseClass", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The entity type '{0}' has no key defined. Define the key for this entity type."
		/// </summary>
		// Token: 0x06000D70 RID: 3440 RVA: 0x0002A810 File Offset: 0x00028A10
		internal static string EdmModel_Validator_Semantic_KeyMissingOnEntityType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_KeyMissingOnEntityType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The navigation property '{0}' is not valid. The role '{1}' is not defined in relationship '{2}'."
		/// </summary>
		// Token: 0x06000D71 RID: 3441 RVA: 0x0002A834 File Offset: 0x00028A34
		internal static string EdmModel_Validator_Semantic_BadNavigationPropertyUndefinedRole(object p0, object p1, object p2)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_BadNavigationPropertyUndefinedRole", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The navigation property '{0}'is not valid. The from role and to role are the same."
		/// </summary>
		// Token: 0x06000D72 RID: 3442 RVA: 0x0002A860 File Offset: 0x00028A60
		internal static string EdmModel_Validator_Semantic_BadNavigationPropertyRolesCannotBeTheSame(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_BadNavigationPropertyRolesCannotBeTheSame", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The navigation property type could not be determined from the role '{0}'."
		/// </summary>
		// Token: 0x06000D73 RID: 3443 RVA: 0x0002A884 File Offset: 0x00028A84
		internal static string EdmModel_Validator_Semantic_BadNavigationPropertyCouldNotDetermineType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_BadNavigationPropertyCouldNotDetermineType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An on delete action can only be specified on one end of an association."
		/// </summary>
		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0002A8A7 File Offset: 0x00028AA7
		internal static string EdmModel_Validator_Semantic_InvalidOperationMultipleEndsInAssociation
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidOperationMultipleEndsInAssociation");
			}
		}

		/// <summary>
		/// A string like "The navigation property '{0}' cannot have 'OnDelete' specified since its multiplicity is '*'."
		/// </summary>
		// Token: 0x06000D75 RID: 3445 RVA: 0x0002A8B4 File Offset: 0x00028AB4
		internal static string EdmModel_Validator_Semantic_EndWithManyMultiplicityCannotHaveOperationsSpecified(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EndWithManyMultiplicityCannotHaveOperationsSpecified", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Each name and plural name in a relationship must be unique. '{0}' is already defined."
		/// </summary>
		// Token: 0x06000D76 RID: 3446 RVA: 0x0002A8D8 File Offset: 0x00028AD8
		internal static string EdmModel_Validator_Semantic_EndNameAlreadyDefinedDuplicate(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EndNameAlreadyDefinedDuplicate", new object[] { p0 });
		}

		/// <summary>
		/// A string like "In relationship '{0}', the principal and dependent role of the referential constraint refers to the same role in the relationship type."
		/// </summary>
		// Token: 0x06000D77 RID: 3447 RVA: 0x0002A8FC File Offset: 0x00028AFC
		internal static string EdmModel_Validator_Semantic_SameRoleReferredInReferentialConstraint(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_SameRoleReferredInReferentialConstraint", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The principal navigation property '{0}' has an invalid multiplicity. Valid values for the multiplicity of a principal end are '0..1' or '1'."
		/// </summary>
		// Token: 0x06000D78 RID: 3448 RVA: 0x0002A920 File Offset: 0x00028B20
		internal static string EdmModel_Validator_Semantic_NavigationPropertyPrincipalEndMultiplicityUpperBoundMustBeOne(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_NavigationPropertyPrincipalEndMultiplicityUpperBoundMustBeOne", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The multiplicity of the principal end '{0}' is not valid. Because all dependent properties of the end '{1}' are non-nullable, the multiplicity of the principal end must be '1'."
		/// </summary>
		// Token: 0x06000D79 RID: 3449 RVA: 0x0002A944 File Offset: 0x00028B44
		internal static string EdmModel_Validator_Semantic_InvalidMultiplicityOfPrincipalEndDependentPropertiesAllNonnullable(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidMultiplicityOfPrincipalEndDependentPropertiesAllNonnullable", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The multiplicity of the principal end '{0}' is not valid. Because all dependent properties of the end '{1}' are nullable, the multiplicity of the principal end must be '0..1'."
		/// </summary>
		// Token: 0x06000D7A RID: 3450 RVA: 0x0002A96C File Offset: 0x00028B6C
		internal static string EdmModel_Validator_Semantic_InvalidMultiplicityOfPrincipalEndDependentPropertiesAllNullable(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidMultiplicityOfPrincipalEndDependentPropertiesAllNullable", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The multiplicity of the dependent end '{0}' is not valid. Because the dependent properties represent the dependent end key, the multiplicity of the dependent end must be '0..1' or '1'."
		/// </summary>
		// Token: 0x06000D7B RID: 3451 RVA: 0x0002A994 File Offset: 0x00028B94
		internal static string EdmModel_Validator_Semantic_InvalidMultiplicityOfDependentEndMustBeZeroOneOrOne(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidMultiplicityOfDependentEndMustBeZeroOneOrOne", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The multiplicity of the dependent end '{0}' is not valid. Because the dependent properties don't represent the dependent end key, the the multiplicity of the dependent end must be '*'."
		/// </summary>
		// Token: 0x06000D7C RID: 3452 RVA: 0x0002A9B8 File Offset: 0x00028BB8
		internal static string EdmModel_Validator_Semantic_InvalidMultiplicityOfDependentEndMustBeMany(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidMultiplicityOfDependentEndMustBeMany", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The properties referred by the dependent role '{0}' must be a subset of the key of the entity type '{1}'."
		/// </summary>
		// Token: 0x06000D7D RID: 3453 RVA: 0x0002A9DC File Offset: 0x00028BDC
		internal static string EdmModel_Validator_Semantic_InvalidToPropertyInRelationshipConstraint(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidToPropertyInRelationshipConstraint", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The number of properties in the dependent and principal role in a relationship constraint must be exactly identical."
		/// </summary>
		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0002AA03 File Offset: 0x00028C03
		internal static string EdmModel_Validator_Semantic_MismatchNumberOfPropertiesinRelationshipConstraint
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_MismatchNumberOfPropertiesinRelationshipConstraint");
			}
		}

		/// <summary>
		/// A string like "The types of all properties in the dependent role of a referential constraint must be the same as the corresponding property types in the principal role. The type of property '{0}' on entity '{1}' does not match the type of property '{2}' on entity '{3}' in the referential constraint '{4}'."
		/// </summary>
		// Token: 0x06000D7F RID: 3455 RVA: 0x0002AA10 File Offset: 0x00028C10
		internal static string EdmModel_Validator_Semantic_TypeMismatchRelationshipConstraint(object p0, object p1, object p2, object p3, object p4)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_TypeMismatchRelationshipConstraint", new object[] { p0, p1, p2, p3, p4 });
		}

		/// <summary>
		/// A string like "There is no property with name '{0}' defined in the type referred to by role '{1}'."
		/// </summary>
		// Token: 0x06000D80 RID: 3456 RVA: 0x0002AA44 File Offset: 0x00028C44
		internal static string EdmModel_Validator_Semantic_InvalidPropertyInRelationshipConstraintDependentEnd(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidPropertyInRelationshipConstraintDependentEnd", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The principal end properties in the referential constraint of the association '{0}' do not match the key of the type referred to by role '{1}'."
		/// </summary>
		// Token: 0x06000D81 RID: 3457 RVA: 0x0002AA6C File Offset: 0x00028C6C
		internal static string EdmModel_Validator_Semantic_InvalidPropertyInRelationshipConstraintPrimaryEnd(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidPropertyInRelationshipConstraintPrimaryEnd", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' is of a complex type and is nullable. Nullable complex type properties are not supported in EDM versions 1.0 and 2.0."
		/// </summary>
		// Token: 0x06000D82 RID: 3458 RVA: 0x0002AA94 File Offset: 0x00028C94
		internal static string EdmModel_Validator_Semantic_NullableComplexTypeProperty(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_NullableComplexTypeProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property cannot be of type '{0}'. The property type must be a complex, a primitive or an enum type, or a collection of complex, primitive, or enum types."
		/// </summary>
		// Token: 0x06000D83 RID: 3459 RVA: 0x0002AAB8 File Offset: 0x00028CB8
		internal static string EdmModel_Validator_Semantic_InvalidPropertyType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidPropertyType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The function import '{0}' cannot be composable and side-effecting at the same time."
		/// </summary>
		// Token: 0x06000D84 RID: 3460 RVA: 0x0002AADC File Offset: 0x00028CDC
		internal static string EdmModel_Validator_Semantic_ComposableFunctionImportCannotBeSideEffecting(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_ComposableFunctionImportCannotBeSideEffecting", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The bindable function import '{0}' must have at least one parameter."
		/// </summary>
		// Token: 0x06000D85 RID: 3461 RVA: 0x0002AB00 File Offset: 0x00028D00
		internal static string EdmModel_Validator_Semantic_BindableFunctionImportMustHaveParameters(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_BindableFunctionImportMustHaveParameters", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The return type is not valid in function import '{0}'. In version 1.0 a function import can have no return type or return a collection of scalar values or a collection of entities."
		/// </summary>
		// Token: 0x06000D86 RID: 3462 RVA: 0x0002AB24 File Offset: 0x00028D24
		internal static string EdmModel_Validator_Semantic_FunctionImportWithUnsupportedReturnTypeV1(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportWithUnsupportedReturnTypeV1", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The return type is not valid in function import '{0}'. The function import can have no return type or return a scalar, a complex type, an entity type or a collection of those."
		/// </summary>
		// Token: 0x06000D87 RID: 3463 RVA: 0x0002AB48 File Offset: 0x00028D48
		internal static string EdmModel_Validator_Semantic_FunctionImportWithUnsupportedReturnTypeAfterV1(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportWithUnsupportedReturnTypeAfterV1", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The function import '{0}' returns entities but does not specify an entity set."
		/// </summary>
		// Token: 0x06000D88 RID: 3464 RVA: 0x0002AB6C File Offset: 0x00028D6C
		internal static string EdmModel_Validator_Semantic_FunctionImportReturnEntitiesButDoesNotSpecifyEntitySet(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportReturnEntitiesButDoesNotSpecifyEntitySet", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The function import '{0}' returns entities of type '{1}' that cannot exist in the entity set '{2}' specified for the function import."
		/// </summary>
		// Token: 0x06000D89 RID: 3465 RVA: 0x0002AB90 File Offset: 0x00028D90
		internal static string EdmModel_Validator_Semantic_FunctionImportEntityTypeDoesNotMatchEntitySet(object p0, object p1, object p2)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportEntityTypeDoesNotMatchEntitySet", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The function import '{0}' returns entities of type '{1}' that cannot be returned by the entity set path specified for the function import."
		/// </summary>
		// Token: 0x06000D8A RID: 3466 RVA: 0x0002ABBC File Offset: 0x00028DBC
		internal static string EdmModel_Validator_Semantic_FunctionImportEntityTypeDoesNotMatchEntitySet2(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportEntityTypeDoesNotMatchEntitySet2", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The function import '{0}' specifies an entity set expression of kind {1} which is not supported in this context. Function import entity set expression can be either an entity set reference or a path starting with a function import parameter and traversing navigation properties."
		/// </summary>
		// Token: 0x06000D8B RID: 3467 RVA: 0x0002ABE4 File Offset: 0x00028DE4
		internal static string EdmModel_Validator_Semantic_FunctionImportEntitySetExpressionKindIsInvalid(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportEntitySetExpressionKindIsInvalid", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The function import '{0}' specifies an entity set expression which is not valid. Function import entity set expression can be either an entity set reference or a path starting with a function import parameter and traversing navigation properties."
		/// </summary>
		// Token: 0x06000D8C RID: 3468 RVA: 0x0002AC0C File Offset: 0x00028E0C
		internal static string EdmModel_Validator_Semantic_FunctionImportEntitySetExpressionIsInvalid(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportEntitySetExpressionIsInvalid", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The function import '{0}' specifies an entity set but does not return entities."
		/// </summary>
		// Token: 0x06000D8D RID: 3469 RVA: 0x0002AC30 File Offset: 0x00028E30
		internal static string EdmModel_Validator_Semantic_FunctionImportSpecifiesEntitySetButNotEntityType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportSpecifiesEntitySetButNotEntityType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The composable function import '{0}' must specify a return type."
		/// </summary>
		// Token: 0x06000D8E RID: 3470 RVA: 0x0002AC54 File Offset: 0x00028E54
		internal static string EdmModel_Validator_Semantic_ComposableFunctionImportMustHaveReturnType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_ComposableFunctionImportMustHaveReturnType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Each parameter name in a function must be unique. The parameter name '{0}' is already defined."
		/// </summary>
		// Token: 0x06000D8F RID: 3471 RVA: 0x0002AC78 File Offset: 0x00028E78
		internal static string EdmModel_Validator_Semantic_ParameterNameAlreadyDefinedDuplicate(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_ParameterNameAlreadyDefinedDuplicate", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Each member name in an EntityContainer must be unique. A member with name '{0}' is already defined."
		/// </summary>
		// Token: 0x06000D90 RID: 3472 RVA: 0x0002AC9C File Offset: 0x00028E9C
		internal static string EdmModel_Validator_Semantic_DuplicateEntityContainerMemberName(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DuplicateEntityContainerMemberName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An element with the name '{0}' is already defined."
		/// </summary>
		// Token: 0x06000D91 RID: 3473 RVA: 0x0002ACC0 File Offset: 0x00028EC0
		internal static string EdmModel_Validator_Semantic_SchemaElementNameAlreadyDefined(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_SchemaElementNameAlreadyDefined", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The member name '{0}' cannot be used in a type with the same name. Member names cannot be the same as their enclosing type."
		/// </summary>
		// Token: 0x06000D92 RID: 3474 RVA: 0x0002ACE4 File Offset: 0x00028EE4
		internal static string EdmModel_Validator_Semantic_InvalidMemberNameMatchesTypeName(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidMemberNameMatchesTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Each property name in a type must be unique. Property name '{0}' is already defined."
		/// </summary>
		// Token: 0x06000D93 RID: 3475 RVA: 0x0002AD08 File Offset: 0x00028F08
		internal static string EdmModel_Validator_Semantic_PropertyNameAlreadyDefined(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_PropertyNameAlreadyDefined", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The base type kind of a structured type must be the same as its derived type."
		/// </summary>
		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0002AD2B File Offset: 0x00028F2B
		internal static string EdmModel_Validator_Semantic_BaseTypeMustHaveSameTypeKind
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_BaseTypeMustHaveSameTypeKind");
			}
		}

		/// <summary>
		/// A string like "Row types cannot have a base type."
		/// </summary>
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x0002AD37 File Offset: 0x00028F37
		internal static string EdmModel_Validator_Semantic_RowTypeMustNotHaveBaseType
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_RowTypeMustNotHaveBaseType");
			}
		}

		/// <summary>
		/// A string like "Functions are not supported prior to version 2.0."
		/// </summary>
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0002AD43 File Offset: 0x00028F43
		internal static string EdmModel_Validator_Semantic_FunctionsNotSupportedBeforeV2
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionsNotSupportedBeforeV2");
			}
		}

		/// <summary>
		/// A string like "The 'SideEffecting' setting of function imports is not supported before version 3.0."
		/// </summary>
		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x0002AD4F File Offset: 0x00028F4F
		internal static string EdmModel_Validator_Semantic_FunctionImportSideEffectingNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportSideEffectingNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "The 'Composable' setting of function imports is not supported before version 3.0."
		/// </summary>
		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0002AD5B File Offset: 0x00028F5B
		internal static string EdmModel_Validator_Semantic_FunctionImportComposableNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportComposableNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "The 'Bindable' setting of function imports is not supported before version 3.0."
		/// </summary>
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0002AD67 File Offset: 0x00028F67
		internal static string EdmModel_Validator_Semantic_FunctionImportBindableNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportBindableNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "The key property '{0}' must belong to the entity '{1}'."
		/// </summary>
		// Token: 0x06000D9A RID: 3482 RVA: 0x0002AD74 File Offset: 0x00028F74
		internal static string EdmModel_Validator_Semantic_KeyPropertyMustBelongToEntity(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_KeyPropertyMustBelongToEntity", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The dependent property '{0}' must belong to the dependent entity '{1}'."
		/// </summary>
		// Token: 0x06000D9B RID: 3483 RVA: 0x0002AD9C File Offset: 0x00028F9C
		internal static string EdmModel_Validator_Semantic_DependentPropertiesMustBelongToDependentEntity(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DependentPropertiesMustBelongToDependentEntity", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}' cannot belong to a type other than its declaring type. "
		/// </summary>
		// Token: 0x06000D9C RID: 3484 RVA: 0x0002ADC4 File Offset: 0x00028FC4
		internal static string EdmModel_Validator_Semantic_DeclaringTypeMustBeCorrect(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DeclaringTypeMustBeCorrect", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The named type '{0}' could not be found from the model being validated."
		/// </summary>
		// Token: 0x06000D9D RID: 3485 RVA: 0x0002ADE8 File Offset: 0x00028FE8
		internal static string EdmModel_Validator_Semantic_InaccessibleType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InaccessibleType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The named type '{0}' is ambiguous from the model being validated."
		/// </summary>
		// Token: 0x06000D9E RID: 3486 RVA: 0x0002AE0C File Offset: 0x0002900C
		internal static string EdmModel_Validator_Semantic_AmbiguousType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_AmbiguousType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type of the navigation property '{0}' is invalid. The navigation target type must be an entity type or a collection of entity type. The navigation target entity type must match the declaring type of the partner property."
		/// </summary>
		// Token: 0x06000D9F RID: 3487 RVA: 0x0002AE30 File Offset: 0x00029030
		internal static string EdmModel_Validator_Semantic_InvalidNavigationPropertyType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidNavigationPropertyType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The target multiplicity of the navigation property '{0}' is invalid. If a navigation property has 'ContainsTarget' set to true and declaring entity type of the property is the same or inherits from the target entity type, then the property represents a recursive containment and it must have an optional target represented by a collection or a nullable entity type."
		/// </summary>
		// Token: 0x06000DA0 RID: 3488 RVA: 0x0002AE54 File Offset: 0x00029054
		internal static string EdmModel_Validator_Semantic_NavigationPropertyWithRecursiveContainmentTargetMustBeOptional(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_NavigationPropertyWithRecursiveContainmentTargetMustBeOptional", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The source multiplicity of the navigation property '{0}' is invalid. If a navigation property has 'ContainsTarget' set to true and declaring entity type of the property is the same or inherits from the target entity type, then the property represents a recursive containment and the multiplicity of the navigation source must be zero or one."
		/// </summary>
		// Token: 0x06000DA1 RID: 3489 RVA: 0x0002AE78 File Offset: 0x00029078
		internal static string EdmModel_Validator_Semantic_NavigationPropertyWithRecursiveContainmentSourceMustBeFromZeroOrOne(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_NavigationPropertyWithRecursiveContainmentSourceMustBeFromZeroOrOne", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The source multiplicity of the navigation property '{0}' is invalid. If a navigation property has 'ContainsTarget' set to true and declaring entity type of the property is not the same as the target entity type, then the property represents a non-recursive containment and the multiplicity of the navigation source must be exactly one."
		/// </summary>
		// Token: 0x06000DA2 RID: 3490 RVA: 0x0002AE9C File Offset: 0x0002909C
		internal static string EdmModel_Validator_Semantic_NavigationPropertyWithNonRecursiveContainmentSourceMustBeFromOne(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_NavigationPropertyWithNonRecursiveContainmentSourceMustBeFromOne", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The 'ContainsTarget' setting of navigation properties is not supported before version 3.0."
		/// </summary>
		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0002AEBF File Offset: 0x000290BF
		internal static string EdmModel_Validator_Semantic_NavigationPropertyContainsTargetNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_NavigationPropertyContainsTargetNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "The mode of the parameter '{0}' in the function '{1}' is invalid. Only input parameters are allowed in functions."
		/// </summary>
		// Token: 0x06000DA4 RID: 3492 RVA: 0x0002AECC File Offset: 0x000290CC
		internal static string EdmModel_Validator_Semantic_OnlyInputParametersAllowedInFunctions(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_OnlyInputParametersAllowedInFunctions", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The mode of the parameter '{0}' in the function import '{1}' is invalid."
		/// </summary>
		// Token: 0x06000DA5 RID: 3493 RVA: 0x0002AEF4 File Offset: 0x000290F4
		internal static string EdmModel_Validator_Semantic_InvalidFunctionImportParameterMode(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidFunctionImportParameterMode", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The type '{0}' of parameter '{1}' is invalid. A function import parameter must be one of the following types: A simple type or complex type."
		/// </summary>
		// Token: 0x06000DA6 RID: 3494 RVA: 0x0002AF1C File Offset: 0x0002911C
		internal static string EdmModel_Validator_Semantic_FunctionImportParameterIncorrectType(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_FunctionImportParameterIncorrectType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The row type is invalid. A row must contain at least one property."
		/// </summary>
		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0002AF43 File Offset: 0x00029143
		internal static string EdmModel_Validator_Semantic_RowTypeMustHaveProperties
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_RowTypeMustHaveProperties");
			}
		}

		/// <summary>
		/// A string like "The complex type '{0}' is invalid. A complex type must contain at least one property."
		/// </summary>
		// Token: 0x06000DA8 RID: 3496 RVA: 0x0002AF50 File Offset: 0x00029150
		internal static string EdmModel_Validator_Semantic_ComplexTypeMustHaveProperties(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_ComplexTypeMustHaveProperties", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The dependent property '{0}' of navigation property '{1}' is a duplicate."
		/// </summary>
		// Token: 0x06000DA9 RID: 3497 RVA: 0x0002AF74 File Offset: 0x00029174
		internal static string EdmModel_Validator_Semantic_DuplicateDependentProperty(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DuplicateDependentProperty", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The scale value can range from 0 through the specified precision value."
		/// </summary>
		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x0002AF9B File Offset: 0x0002919B
		internal static string EdmModel_Validator_Semantic_ScaleOutOfRange
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_ScaleOutOfRange");
			}
		}

		/// <summary>
		/// A string like "Precision cannot be negative."
		/// </summary>
		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x0002AFA7 File Offset: 0x000291A7
		internal static string EdmModel_Validator_Semantic_PrecisionOutOfRange
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_PrecisionOutOfRange");
			}
		}

		/// <summary>
		/// A string like "The max length facet specifies the maximum length of an instance of the string type. For unicode equal to 'true', the max length can range from 1 to 2^30, or if 'false', 1 to 2^31."
		/// </summary>
		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0002AFB3 File Offset: 0x000291B3
		internal static string EdmModel_Validator_Semantic_StringMaxLengthOutOfRange
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_StringMaxLengthOutOfRange");
			}
		}

		/// <summary>
		/// A string like "Max length can range from 1 to 2^31."
		/// </summary>
		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0002AFBF File Offset: 0x000291BF
		internal static string EdmModel_Validator_Semantic_MaxLengthOutOfRange
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_MaxLengthOutOfRange");
			}
		}

		/// <summary>
		/// A string like "A property with a fixed concurrency mode cannot be of type '{0}'. The property type must be a primitive type."
		/// </summary>
		// Token: 0x06000DAE RID: 3502 RVA: 0x0002AFCC File Offset: 0x000291CC
		internal static string EdmModel_Validator_Semantic_InvalidPropertyTypeConcurrencyMode(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidPropertyTypeConcurrencyMode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property '{0}' in entity type '{1}' is not valid. Binary types are not allowed in entity keys before version 2.0."
		/// </summary>
		// Token: 0x06000DAF RID: 3503 RVA: 0x0002AFF0 File Offset: 0x000291F0
		internal static string EdmModel_Validator_Semantic_EntityKeyMustNotBeBinaryBeforeV2(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EntityKeyMustNotBeBinaryBeforeV2", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Enums are not supported prior to version 3.0."
		/// </summary>
		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x0002B017 File Offset: 0x00029217
		internal static string EdmModel_Validator_Semantic_EnumsNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_EnumsNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "The type of the value of enum member '{0}' must match the underlying type of the parent enum."
		/// </summary>
		// Token: 0x06000DB1 RID: 3505 RVA: 0x0002B024 File Offset: 0x00029224
		internal static string EdmModel_Validator_Semantic_EnumMemberTypeMustMatchEnumUnderlyingType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EnumMemberTypeMustMatchEnumUnderlyingType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Each member name of an enum type must be unique. Enum member name '{0}' is already defined."
		/// </summary>
		// Token: 0x06000DB2 RID: 3506 RVA: 0x0002B048 File Offset: 0x00029248
		internal static string EdmModel_Validator_Semantic_EnumMemberNameAlreadyDefined(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EnumMemberNameAlreadyDefined", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Value terms are not supported prior to version 3.0."
		/// </summary>
		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x0002B06B File Offset: 0x0002926B
		internal static string EdmModel_Validator_Semantic_ValueTermsNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_ValueTermsNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "Vocabulary annotations are not supported prior to version 3.0."
		/// </summary>
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0002B077 File Offset: 0x00029277
		internal static string EdmModel_Validator_Semantic_VocabularyAnnotationsNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_VocabularyAnnotationsNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "Open types are supported only in version 1.2 and after version 2.0."
		/// </summary>
		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0002B083 File Offset: 0x00029283
		internal static string EdmModel_Validator_Semantic_OpenTypesSupportedOnlyInV12AndAfterV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_OpenTypesSupportedOnlyInV12AndAfterV3");
			}
		}

		/// <summary>
		/// A string like "Only entity types can be open types."
		/// </summary>
		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x0002B08F File Offset: 0x0002928F
		internal static string EdmModel_Validator_Semantic_OpenTypesSupportedForEntityTypesOnly
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_OpenTypesSupportedForEntityTypesOnly");
			}
		}

		/// <summary>
		/// A string like "The string reference is invalid because if 'IsUnbounded' is true 'MaxLength' must be null."
		/// </summary>
		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x0002B09B File Offset: 0x0002929B
		internal static string EdmModel_Validator_Semantic_IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull");
			}
		}

		/// <summary>
		/// A string like "The declared name and namespace of the annotation must match the name and namespace of its xml value."
		/// </summary>
		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x0002B0A7 File Offset: 0x000292A7
		internal static string EdmModel_Validator_Semantic_InvalidElementAnnotationMismatchedTerm
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidElementAnnotationMismatchedTerm");
			}
		}

		/// <summary>
		/// A string like "The value of an annotation marked to be serialized as an xml element must have a well-formed xml value."
		/// </summary>
		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0002B0B3 File Offset: 0x000292B3
		internal static string EdmModel_Validator_Semantic_InvalidElementAnnotationValueInvalidXml
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidElementAnnotationValueInvalidXml");
			}
		}

		/// <summary>
		/// A string like "The value of an annotation marked to be serialized as an xml element must be IEdmStringValue."
		/// </summary>
		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x0002B0BF File Offset: 0x000292BF
		internal static string EdmModel_Validator_Semantic_InvalidElementAnnotationNotIEdmStringValue
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidElementAnnotationNotIEdmStringValue");
			}
		}

		/// <summary>
		/// A string like "The value of an annotation marked to be serialized as an xml element must be a string representing an xml element with non-empty name and namespace."
		/// </summary>
		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0002B0CB File Offset: 0x000292CB
		internal static string EdmModel_Validator_Semantic_InvalidElementAnnotationNullNamespaceOrName
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_InvalidElementAnnotationNullNamespaceOrName");
			}
		}

		/// <summary>
		/// A string like "Cannot assert the nullable type '{0}' as a non-nullable type."
		/// </summary>
		// Token: 0x06000DBC RID: 3516 RVA: 0x0002B0D8 File Offset: 0x000292D8
		internal static string EdmModel_Validator_Semantic_CannotAssertNullableTypeAsNonNullableType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_CannotAssertNullableTypeAsNonNullableType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Cannot promote the primitive type '{0}' to the specified primitive type '{1}'."
		/// </summary>
		// Token: 0x06000DBD RID: 3517 RVA: 0x0002B0FC File Offset: 0x000292FC
		internal static string EdmModel_Validator_Semantic_ExpressionPrimitiveKindCannotPromoteToAssertedType(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_ExpressionPrimitiveKindCannotPromoteToAssertedType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Null value cannot have a non-nullable type."
		/// </summary>
		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0002B123 File Offset: 0x00029323
		internal static string EdmModel_Validator_Semantic_NullCannotBeAssertedToBeANonNullableType
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_NullCannotBeAssertedToBeANonNullableType");
			}
		}

		/// <summary>
		/// A string like "The type of the expression is incompatible with the asserted type."
		/// </summary>
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0002B12F File Offset: 0x0002932F
		internal static string EdmModel_Validator_Semantic_ExpressionNotValidForTheAssertedType
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_ExpressionNotValidForTheAssertedType");
			}
		}

		/// <summary>
		/// A string like "A collection expression is incompatible with a non-collection type."
		/// </summary>
		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0002B13B File Offset: 0x0002933B
		internal static string EdmModel_Validator_Semantic_CollectionExpressionNotValidForNonCollectionType
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_CollectionExpressionNotValidForNonCollectionType");
			}
		}

		/// <summary>
		/// A string like "A primitive expression is incompatible with a non-primitive type."
		/// </summary>
		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x0002B147 File Offset: 0x00029347
		internal static string EdmModel_Validator_Semantic_PrimitiveConstantExpressionNotValidForNonPrimitiveType
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_PrimitiveConstantExpressionNotValidForNonPrimitiveType");
			}
		}

		/// <summary>
		/// A string like "A record expression is incompatible with a non-structured type."
		/// </summary>
		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x0002B153 File Offset: 0x00029353
		internal static string EdmModel_Validator_Semantic_RecordExpressionNotValidForNonStructuredType
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_RecordExpressionNotValidForNonStructuredType");
			}
		}

		/// <summary>
		/// A string like "The record expression does not have a constructor for a property named '{0}'."
		/// </summary>
		// Token: 0x06000DC3 RID: 3523 RVA: 0x0002B160 File Offset: 0x00029360
		internal static string EdmModel_Validator_Semantic_RecordExpressionMissingProperty(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_RecordExpressionMissingProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type of the record expression is not open and does not contain a property named '{0}'."
		/// </summary>
		// Token: 0x06000DC4 RID: 3524 RVA: 0x0002B184 File Offset: 0x00029384
		internal static string EdmModel_Validator_Semantic_RecordExpressionHasExtraProperties(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_RecordExpressionHasExtraProperties", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The annotated element '{0}' has multiple annotations with the term '{1}' and the qualifier '{2}'."
		/// </summary>
		// Token: 0x06000DC5 RID: 3525 RVA: 0x0002B1A8 File Offset: 0x000293A8
		internal static string EdmModel_Validator_Semantic_DuplicateAnnotation(object p0, object p1, object p2)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DuplicateAnnotation", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The function application provides '{0}' arguments, but the function '{1}' expects '{2}' arguments."
		/// </summary>
		// Token: 0x06000DC6 RID: 3526 RVA: 0x0002B1D4 File Offset: 0x000293D4
		internal static string EdmModel_Validator_Semantic_IncorrectNumberOfArguments(object p0, object p1, object p2)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_IncorrectNumberOfArguments", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "References to EDM stream type are not supported before version 3.0."
		/// </summary>
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0002B1FF File Offset: 0x000293FF
		internal static string EdmModel_Validator_Semantic_StreamTypeReferencesNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_StreamTypeReferencesNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "References to EDM spatial types are not supported before version 3.0."
		/// </summary>
		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0002B20B File Offset: 0x0002940B
		internal static string EdmModel_Validator_Semantic_SpatialTypeReferencesNotSupportedBeforeV3
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_SpatialTypeReferencesNotSupportedBeforeV3");
			}
		}

		/// <summary>
		/// A string like "Each entity container name in a function must be unique. The name '{0}' is already defined."
		/// </summary>
		// Token: 0x06000DC9 RID: 3529 RVA: 0x0002B218 File Offset: 0x00029418
		internal static string EdmModel_Validator_Semantic_DuplicateEntityContainerName(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DuplicateEntityContainerName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The primitive expression is not compatible with the asserted type."
		/// </summary>
		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0002B23B File Offset: 0x0002943B
		internal static string EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_ExpressionPrimitiveKindNotValidForAssertedType");
			}
		}

		/// <summary>
		/// A string like "The value of the integer constant is out of range for the asserted type."
		/// </summary>
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0002B247 File Offset: 0x00029447
		internal static string EdmModel_Validator_Semantic_IntegerConstantValueOutOfRange
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_IntegerConstantValueOutOfRange");
			}
		}

		/// <summary>
		/// A string like "The value of the string constant is '{0}' characters long, but the max length of its type is '{1}'."
		/// </summary>
		// Token: 0x06000DCC RID: 3532 RVA: 0x0002B254 File Offset: 0x00029454
		internal static string EdmModel_Validator_Semantic_StringConstantLengthOutOfRange(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_StringConstantLengthOutOfRange", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The value of the binary constant is '{0}' characters long, but the max length of its type is '{1}'."
		/// </summary>
		// Token: 0x06000DCD RID: 3533 RVA: 0x0002B27C File Offset: 0x0002947C
		internal static string EdmModel_Validator_Semantic_BinaryConstantLengthOutOfRange(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_BinaryConstantLengthOutOfRange", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "A type without other errors must not have kind of none."
		/// </summary>
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x0002B2A3 File Offset: 0x000294A3
		internal static string EdmModel_Validator_Semantic_TypeMustNotHaveKindOfNone
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Semantic_TypeMustNotHaveKindOfNone");
			}
		}

		/// <summary>
		/// A string like "A term without other errors must not have kind of none. The kind of term '{0}' is none."
		/// </summary>
		// Token: 0x06000DCF RID: 3535 RVA: 0x0002B2B0 File Offset: 0x000294B0
		internal static string EdmModel_Validator_Semantic_TermMustNotHaveKindOfNone(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_TermMustNotHaveKindOfNone", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A schema element without other errors must not have kind of none. The kind of schema element '{0}' is none."
		/// </summary>
		// Token: 0x06000DD0 RID: 3536 RVA: 0x0002B2D4 File Offset: 0x000294D4
		internal static string EdmModel_Validator_Semantic_SchemaElementMustNotHaveKindOfNone(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_SchemaElementMustNotHaveKindOfNone", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A property without other errors must not have kind of none. The kind of property '{0}' is none."
		/// </summary>
		// Token: 0x06000DD1 RID: 3537 RVA: 0x0002B2F8 File Offset: 0x000294F8
		internal static string EdmModel_Validator_Semantic_PropertyMustNotHaveKindOfNone(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_PropertyMustNotHaveKindOfNone", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A primitive type without other errors must not have kind of none. The kind of primitive type '{0}' is none."
		/// </summary>
		// Token: 0x06000DD2 RID: 3538 RVA: 0x0002B31C File Offset: 0x0002951C
		internal static string EdmModel_Validator_Semantic_PrimitiveTypeMustNotHaveKindOfNone(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_PrimitiveTypeMustNotHaveKindOfNone", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An entity container element without other errors must not have kind of none. The kind of entity container element '{0}' is none."
		/// </summary>
		// Token: 0x06000DD3 RID: 3539 RVA: 0x0002B340 File Offset: 0x00029540
		internal static string EdmModel_Validator_Semantic_EntityContainerElementMustNotHaveKindOfNone(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EntityContainerElementMustNotHaveKindOfNone", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity set '{0}' should have only a single mapping for the property '{1}'."
		/// </summary>
		// Token: 0x06000DD4 RID: 3540 RVA: 0x0002B364 File Offset: 0x00029564
		internal static string EdmModel_Validator_Semantic_DuplicateNavigationPropertyMapping(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_DuplicateNavigationPropertyMapping", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The mapping of the entity set '{0}' and navigation property '{1}' is invalid because the navigation property mapping must have a mapping with the navigation property's partner that points back to the originating entity set. "
		/// </summary>
		// Token: 0x06000DD5 RID: 3541 RVA: 0x0002B38C File Offset: 0x0002958C
		internal static string EdmModel_Validator_Semantic_EntitySetNavigationMappingMustBeBidirectional(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EntitySetNavigationMappingMustBeBidirectional", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The entity set '{0}' is invalid because it is contained by more than one navigation property."
		/// </summary>
		// Token: 0x06000DD6 RID: 3542 RVA: 0x0002B3B4 File Offset: 0x000295B4
		internal static string EdmModel_Validator_Semantic_EntitySetCanOnlyBeContainedByASingleNavigationProperty(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EntitySetCanOnlyBeContainedByASingleNavigationProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type annotation is missing a binding for the property '{0}'."
		/// </summary>
		// Token: 0x06000DD7 RID: 3543 RVA: 0x0002B3D8 File Offset: 0x000295D8
		internal static string EdmModel_Validator_Semantic_TypeAnnotationMissingRequiredProperty(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_TypeAnnotationMissingRequiredProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "They type of the type annotation is not open, and does not contain a property named '{0}'."
		/// </summary>
		// Token: 0x06000DD8 RID: 3544 RVA: 0x0002B3FC File Offset: 0x000295FC
		internal static string EdmModel_Validator_Semantic_TypeAnnotationHasExtraProperties(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_TypeAnnotationHasExtraProperties", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The underlying type of '{0}' is not valid. The underlying type of an enum type must be an integral type. "
		/// </summary>
		// Token: 0x06000DD9 RID: 3545 RVA: 0x0002B420 File Offset: 0x00029620
		internal static string EdmModel_Validator_Semantic_EnumMustHaveIntegralUnderlyingType(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EnumMustHaveIntegralUnderlyingType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The term '{0}' could not be found from the model being validated."
		/// </summary>
		// Token: 0x06000DDA RID: 3546 RVA: 0x0002B444 File Offset: 0x00029644
		internal static string EdmModel_Validator_Semantic_InaccessibleTerm(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InaccessibleTerm", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The target '{0}' could not be found from the model being validated."
		/// </summary>
		// Token: 0x06000DDB RID: 3547 RVA: 0x0002B468 File Offset: 0x00029668
		internal static string EdmModel_Validator_Semantic_InaccessibleTarget(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_InaccessibleTarget", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An element already has a direct value annotation with the namespace '{0}' and name '{1}'."
		/// </summary>
		// Token: 0x06000DDC RID: 3548 RVA: 0x0002B48C File Offset: 0x0002968C
		internal static string EdmModel_Validator_Semantic_ElementDirectValueAnnotationFullNameMustBeUnique(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_ElementDirectValueAnnotationFullNameMustBeUnique", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The association set '{0}' cannot assume an entity set for the role '{2}' because there are no entity sets for the role type '{1}'."
		/// </summary>
		// Token: 0x06000DDD RID: 3549 RVA: 0x0002B4B4 File Offset: 0x000296B4
		internal static string EdmModel_Validator_Semantic_NoEntitySetsFoundForType(object p0, object p1, object p2)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_NoEntitySetsFoundForType", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The association set '{0}' must specify an entity set for the role '{2}' because there are multiple entity sets for the role type '{1}'."
		/// </summary>
		// Token: 0x06000DDE RID: 3550 RVA: 0x0002B4E0 File Offset: 0x000296E0
		internal static string EdmModel_Validator_Semantic_CannotInferEntitySetWithMultipleSetsPerType(object p0, object p1, object p2)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_CannotInferEntitySetWithMultipleSetsPerType", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "Because the navigation property '{0}' is recursive, the mapping from the entity set '{1}' must point back to itself."
		/// </summary>
		// Token: 0x06000DDF RID: 3551 RVA: 0x0002B50C File Offset: 0x0002970C
		internal static string EdmModel_Validator_Semantic_EntitySetRecursiveNavigationPropertyMappingsMustPointBackToSourceEntitySet(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EntitySetRecursiveNavigationPropertyMappingsMustPointBackToSourceEntitySet", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The navigation property '{0}' is invalid because it indirectly contains itself."
		/// </summary>
		// Token: 0x06000DE0 RID: 3552 RVA: 0x0002B534 File Offset: 0x00029734
		internal static string EdmModel_Validator_Semantic_NavigationPropertyEntityMustNotIndirectlyContainItself(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_NavigationPropertyEntityMustNotIndirectlyContainItself", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The path cannot be resolved in the given context. The segment '{0}' failed to resolve."
		/// </summary>
		// Token: 0x06000DE1 RID: 3553 RVA: 0x0002B558 File Offset: 0x00029758
		internal static string EdmModel_Validator_Semantic_PathIsNotValidForTheGivenContext(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_PathIsNotValidForTheGivenContext", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity set '{1}' is not a valid destination for the navigation property '{0}' because it cannot hold an element of the target entity type."
		/// </summary>
		// Token: 0x06000DE2 RID: 3554 RVA: 0x0002B57C File Offset: 0x0002977C
		internal static string EdmModel_Validator_Semantic_EntitySetNavigationPropertyMappingMustPointToValidTargetForProperty(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Semantic_EntitySetNavigationPropertyMappingMustPointToValidTargetForProperty", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The name is missing or not valid."
		/// </summary>
		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0002B5A3 File Offset: 0x000297A3
		internal static string EdmModel_Validator_Syntactic_MissingName
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Syntactic_MissingName");
			}
		}

		/// <summary>
		/// A string like "The specified name must not be longer than 480 characters: '{0}'."
		/// </summary>
		// Token: 0x06000DE4 RID: 3556 RVA: 0x0002B5B0 File Offset: 0x000297B0
		internal static string EdmModel_Validator_Syntactic_EdmModel_NameIsTooLong(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_EdmModel_NameIsTooLong", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The specified name is not allowed: '{0}'."
		/// </summary>
		// Token: 0x06000DE5 RID: 3557 RVA: 0x0002B5D4 File Offset: 0x000297D4
		internal static string EdmModel_Validator_Syntactic_EdmModel_NameIsNotAllowed(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_EdmModel_NameIsNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The namespace name is missing or not valid."
		/// </summary>
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0002B5F7 File Offset: 0x000297F7
		internal static string EdmModel_Validator_Syntactic_MissingNamespaceName
		{
			get
			{
				return EntityRes.GetString("EdmModel_Validator_Syntactic_MissingNamespaceName");
			}
		}

		/// <summary>
		/// A string like "The specified name must not be longer than 480 characters: '{0}'."
		/// </summary>
		// Token: 0x06000DE7 RID: 3559 RVA: 0x0002B604 File Offset: 0x00029804
		internal static string EdmModel_Validator_Syntactic_EdmModel_NamespaceNameIsTooLong(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_EdmModel_NamespaceNameIsTooLong", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The specified namespace name is not allowed: '{0}'."
		/// </summary>
		// Token: 0x06000DE8 RID: 3560 RVA: 0x0002B628 File Offset: 0x00029828
		internal static string EdmModel_Validator_Syntactic_EdmModel_NamespaceNameIsNotAllowed(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_EdmModel_NamespaceNameIsNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value of the property '{0}.{1}' must not be null."
		/// </summary>
		// Token: 0x06000DE9 RID: 3561 RVA: 0x0002B64C File Offset: 0x0002984C
		internal static string EdmModel_Validator_Syntactic_PropertyMustNotBeNull(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_PropertyMustNotBeNull", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The property '{0}.{1}' of type '{2}' has value '{3}' that is not a valid enum member."
		/// </summary>
		// Token: 0x06000DEA RID: 3562 RVA: 0x0002B674 File Offset: 0x00029874
		internal static string EdmModel_Validator_Syntactic_EnumPropertyValueOutOfRange(object p0, object p1, object p2, object p3)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_EnumPropertyValueOutOfRange", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "An object with the value '{0}' of the '{1}.{2}' property must implement '{3}' interface."
		/// </summary>
		// Token: 0x06000DEB RID: 3563 RVA: 0x0002B6A4 File Offset: 0x000298A4
		internal static string EdmModel_Validator_Syntactic_InterfaceKindValueMismatch(object p0, object p1, object p2, object p3)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_InterfaceKindValueMismatch", new object[] { p0, p1, p2, p3 });
		}

		/// <summary>
		/// A string like "An object implementing '{0}' interface has type definition of kind '{1}'. The type reference interface must match to the kind of the  definition."
		/// </summary>
		// Token: 0x06000DEC RID: 3564 RVA: 0x0002B6D4 File Offset: 0x000298D4
		internal static string EdmModel_Validator_Syntactic_TypeRefInterfaceTypeKindValueMismatch(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_TypeRefInterfaceTypeKindValueMismatch", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The value '{0}' of the property '{1}.{2}' is not semantically valid. A semantically valid model must not contain elements of kind '{0}'."
		/// </summary>
		// Token: 0x06000DED RID: 3565 RVA: 0x0002B6FC File Offset: 0x000298FC
		internal static string EdmModel_Validator_Syntactic_InterfaceKindValueUnexpected(object p0, object p1, object p2)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_InterfaceKindValueUnexpected", new object[] { p0, p1, p2 });
		}

		/// <summary>
		/// A string like "The value of the enumeration the property '{0}.{1}' contains a null element. Enumeration properties must not contain null elements."
		/// </summary>
		// Token: 0x06000DEE RID: 3566 RVA: 0x0002B728 File Offset: 0x00029928
		internal static string EdmModel_Validator_Syntactic_EnumerableMustNotHaveNullElements(object p0, object p1)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_EnumerableMustNotHaveNullElements", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The partner of the navigation property '{0}' must not be the same property, and must point back to the navigation property."
		/// </summary>
		// Token: 0x06000DEF RID: 3567 RVA: 0x0002B750 File Offset: 0x00029950
		internal static string EdmModel_Validator_Syntactic_NavigationPartnerInvalid(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_NavigationPartnerInvalid", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The chain of base types of type '{0}' is cyclic."
		/// </summary>
		// Token: 0x06000DF0 RID: 3568 RVA: 0x0002B774 File Offset: 0x00029974
		internal static string EdmModel_Validator_Syntactic_InterfaceCriticalCycleInTypeHierarchy(object p0)
		{
			return EntityRes.GetString("EdmModel_Validator_Syntactic_InterfaceCriticalCycleInTypeHierarchy", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Single file provided but model cannot be serialized into single file."
		/// </summary>
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0002B797 File Offset: 0x00029997
		internal static string Serializer_SingleFileExpected
		{
			get
			{
				return EntityRes.GetString("Serializer_SingleFileExpected");
			}
		}

		/// <summary>
		/// A string like "Unknown Edm version."
		/// </summary>
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0002B7A3 File Offset: 0x000299A3
		internal static string Serializer_UnknownEdmVersion
		{
			get
			{
				return EntityRes.GetString("Serializer_UnknownEdmVersion");
			}
		}

		/// <summary>
		/// A string like "Unknown Edmx version."
		/// </summary>
		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0002B7AF File Offset: 0x000299AF
		internal static string Serializer_UnknownEdmxVersion
		{
			get
			{
				return EntityRes.GetString("Serializer_UnknownEdmxVersion");
			}
		}

		/// <summary>
		/// A string like "The function import '{0}' could not be serialized because its return type cannot be represented inline."
		/// </summary>
		// Token: 0x06000DF4 RID: 3572 RVA: 0x0002B7BC File Offset: 0x000299BC
		internal static string Serializer_NonInlineFunctionImportReturnType(object p0)
		{
			return EntityRes.GetString("Serializer_NonInlineFunctionImportReturnType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A referenced type can not be serialized with an invalid name. The name '{0}' is invalid."
		/// </summary>
		// Token: 0x06000DF5 RID: 3573 RVA: 0x0002B7E0 File Offset: 0x000299E0
		internal static string Serializer_ReferencedTypeMustHaveValidName(object p0)
		{
			return EntityRes.GetString("Serializer_ReferencedTypeMustHaveValidName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The annotation can not be serialized with an invalid target name. The name '{0}' is invalid."
		/// </summary>
		// Token: 0x06000DF6 RID: 3574 RVA: 0x0002B804 File Offset: 0x00029A04
		internal static string Serializer_OutOfLineAnnotationTargetMustHaveValidName(object p0)
		{
			return EntityRes.GetString("Serializer_OutOfLineAnnotationTargetMustHaveValidName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "No CSDL is written because no schema elements could be produced. This is likely because the model is empty."
		/// </summary>
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0002B827 File Offset: 0x00029A27
		internal static string Serializer_NoSchemasProduced
		{
			get
			{
				return EntityRes.GetString("Serializer_NoSchemasProduced");
			}
		}

		/// <summary>
		/// A string like "{0} does not contain a schema definition, or the XmlReader provided started at the end of the file."
		/// </summary>
		// Token: 0x06000DF8 RID: 3576 RVA: 0x0002B834 File Offset: 0x00029A34
		internal static string XmlParser_EmptyFile(object p0)
		{
			return EntityRes.GetString("XmlParser_EmptyFile", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The source XmlReader does not contain a schema definition or started at the end of the file."
		/// </summary>
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0002B857 File Offset: 0x00029A57
		internal static string XmlParser_EmptySchemaTextReader
		{
			get
			{
				return EntityRes.GetString("XmlParser_EmptySchemaTextReader");
			}
		}

		/// <summary>
		/// A string like "Required schema attribute '{0}' is not present on element '{1}'."
		/// </summary>
		// Token: 0x06000DFA RID: 3578 RVA: 0x0002B864 File Offset: 0x00029A64
		internal static string XmlParser_MissingAttribute(object p0, object p1)
		{
			return EntityRes.GetString("XmlParser_MissingAttribute", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The current schema element does not support text '{0}'."
		/// </summary>
		// Token: 0x06000DFB RID: 3579 RVA: 0x0002B88C File Offset: 0x00029A8C
		internal static string XmlParser_TextNotAllowed(object p0)
		{
			return EntityRes.GetString("XmlParser_TextNotAllowed", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The attribute '{0}' was not expected in the given context."
		/// </summary>
		// Token: 0x06000DFC RID: 3580 RVA: 0x0002B8B0 File Offset: 0x00029AB0
		internal static string XmlParser_UnexpectedAttribute(object p0)
		{
			return EntityRes.GetString("XmlParser_UnexpectedAttribute", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The schema element '{0}' was not expected in the given context."
		/// </summary>
		// Token: 0x06000DFD RID: 3581 RVA: 0x0002B8D4 File Offset: 0x00029AD4
		internal static string XmlParser_UnexpectedElement(object p0)
		{
			return EntityRes.GetString("XmlParser_UnexpectedElement", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Unused schema element: '{0}'."
		/// </summary>
		// Token: 0x06000DFE RID: 3582 RVA: 0x0002B8F8 File Offset: 0x00029AF8
		internal static string XmlParser_UnusedElement(object p0)
		{
			return EntityRes.GetString("XmlParser_UnusedElement", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Unexpected XML node type: {0}."
		/// </summary>
		// Token: 0x06000DFF RID: 3583 RVA: 0x0002B91C File Offset: 0x00029B1C
		internal static string XmlParser_UnexpectedNodeType(object p0)
		{
			return EntityRes.GetString("XmlParser_UnexpectedNodeType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The element '{0}' was unexpected for the root element. The root element should be {1}."
		/// </summary>
		// Token: 0x06000E00 RID: 3584 RVA: 0x0002B940 File Offset: 0x00029B40
		internal static string XmlParser_UnexpectedRootElement(object p0, object p1)
		{
			return EntityRes.GetString("XmlParser_UnexpectedRootElement", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The namespace '{0}' is invalid. The root element is expected to belong to one of the following namespaces: '{1}'."
		/// </summary>
		// Token: 0x06000E01 RID: 3585 RVA: 0x0002B968 File Offset: 0x00029B68
		internal static string XmlParser_UnexpectedRootElementWrongNamespace(object p0, object p1)
		{
			return EntityRes.GetString("XmlParser_UnexpectedRootElementWrongNamespace", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The root element has no namespace. The root element is expected to belong to one of the following namespaces: '{0}'."
		/// </summary>
		// Token: 0x06000E02 RID: 3586 RVA: 0x0002B990 File Offset: 0x00029B90
		internal static string XmlParser_UnexpectedRootElementNoNamespace(object p0)
		{
			return EntityRes.GetString("XmlParser_UnexpectedRootElementNoNamespace", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The alias '{0}' is not a valid simple name."
		/// </summary>
		// Token: 0x06000E03 RID: 3587 RVA: 0x0002B9B4 File Offset: 0x00029BB4
		internal static string CsdlParser_InvalidAlias(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidAlias", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Associations may have at most one constraint. Multiple constraints were specified for this association."
		/// </summary>
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x0002B9D7 File Offset: 0x00029BD7
		internal static string CsdlParser_AssociationHasAtMostOneConstraint
		{
			get
			{
				return EntityRes.GetString("CsdlParser_AssociationHasAtMostOneConstraint");
			}
		}

		/// <summary>
		/// A string like "The delete action '{0}' is not valid. Action must be: 'None', 'Cascade', or 'Restrict'."
		/// </summary>
		// Token: 0x06000E05 RID: 3589 RVA: 0x0002B9E4 File Offset: 0x00029BE4
		internal static string CsdlParser_InvalidDeleteAction(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidDeleteAction", new object[] { p0 });
		}

		/// <summary>
		/// A string like "An XML attribute or sub-element representing an EDM type is missing."
		/// </summary>
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x0002BA07 File Offset: 0x00029C07
		internal static string CsdlParser_MissingTypeAttributeOrElement
		{
			get
			{
				return EntityRes.GetString("CsdlParser_MissingTypeAttributeOrElement");
			}
		}

		/// <summary>
		/// A string like "The association '{0}' is not valid. Associations must contain exactly two end elements."
		/// </summary>
		// Token: 0x06000E07 RID: 3591 RVA: 0x0002BA14 File Offset: 0x00029C14
		internal static string CsdlParser_InvalidAssociationIncorrectNumberOfEnds(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidAssociationIncorrectNumberOfEnds", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The association set '{0}' is not valid. Association sets must contain at most two end elements."
		/// </summary>
		// Token: 0x06000E08 RID: 3592 RVA: 0x0002BA38 File Offset: 0x00029C38
		internal static string CsdlParser_InvalidAssociationSetIncorrectNumberOfEnds(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidAssociationSetIncorrectNumberOfEnds", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The concurrency mode '{0}' is not valid. Concurrency mode must be: 'None', or 'Fixed'."
		/// </summary>
		// Token: 0x06000E09 RID: 3593 RVA: 0x0002BA5C File Offset: 0x00029C5C
		internal static string CsdlParser_InvalidConcurrencyMode(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidConcurrencyMode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Parameter mode '{0}' is not valid. Parameter mode must be: 'In', 'Out', or 'InOut'."
		/// </summary>
		// Token: 0x06000E0A RID: 3594 RVA: 0x0002BA80 File Offset: 0x00029C80
		internal static string CsdlParser_InvalidParameterMode(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidParameterMode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "There is no Role with name '{0}' defined in relationship '{1}'."
		/// </summary>
		// Token: 0x06000E0B RID: 3595 RVA: 0x0002BAA4 File Offset: 0x00029CA4
		internal static string CsdlParser_InvalidEndRoleInRelationshipConstraint(object p0, object p1)
		{
			return EntityRes.GetString("CsdlParser_InvalidEndRoleInRelationshipConstraint", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The multiplicity '{0}' is not valid. Multiplicity must be: '*', '0..1', or '1'."
		/// </summary>
		// Token: 0x06000E0C RID: 3596 RVA: 0x0002BACC File Offset: 0x00029CCC
		internal static string CsdlParser_InvalidMultiplicity(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidMultiplicity", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Referential constraints requires one dependent role. Multiple dependent roles were specified for this referential constraint."
		/// </summary>
		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0002BAEF File Offset: 0x00029CEF
		internal static string CsdlParser_ReferentialConstraintRequiresOneDependent
		{
			get
			{
				return EntityRes.GetString("CsdlParser_ReferentialConstraintRequiresOneDependent");
			}
		}

		/// <summary>
		/// A string like "Referential constraints requires one principal role. Multiple principal roles were specified for this referential constraint."
		/// </summary>
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0002BAFB File Offset: 0x00029CFB
		internal static string CsdlParser_ReferentialConstraintRequiresOnePrincipal
		{
			get
			{
				return EntityRes.GetString("CsdlParser_ReferentialConstraintRequiresOnePrincipal");
			}
		}

		/// <summary>
		/// A string like "If expression must contain 3 operands, the first being a boolean test, the second being being evaluated if the first is true, and the third being evaluated if the first is false."
		/// </summary>
		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0002BB07 File Offset: 0x00029D07
		internal static string CsdlParser_InvalidIfExpressionIncorrectNumberOfOperands
		{
			get
			{
				return EntityRes.GetString("CsdlParser_InvalidIfExpressionIncorrectNumberOfOperands");
			}
		}

		/// <summary>
		/// A string like "The IsType expression must contain 1 operand."
		/// </summary>
		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0002BB13 File Offset: 0x00029D13
		internal static string CsdlParser_InvalidIsTypeExpressionIncorrectNumberOfOperands
		{
			get
			{
				return EntityRes.GetString("CsdlParser_InvalidIsTypeExpressionIncorrectNumberOfOperands");
			}
		}

		/// <summary>
		/// A string like "The AssertType expression must contain 1 operand."
		/// </summary>
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0002BB1F File Offset: 0x00029D1F
		internal static string CsdlParser_InvalidAssertTypeExpressionIncorrectNumberOfOperands
		{
			get
			{
				return EntityRes.GetString("CsdlParser_InvalidAssertTypeExpressionIncorrectNumberOfOperands");
			}
		}

		/// <summary>
		/// A string like "The LabeledElement expression must contain 1 operand."
		/// </summary>
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0002BB2B File Offset: 0x00029D2B
		internal static string CsdlParser_InvalidLabeledElementExpressionIncorrectNumberOfOperands
		{
			get
			{
				return EntityRes.GetString("CsdlParser_InvalidLabeledElementExpressionIncorrectNumberOfOperands");
			}
		}

		/// <summary>
		/// A string like "The type name '{0}' is invalid. The type name must be that of a primitive type, a fully qualified name or an inline 'Collection' or 'Ref' type."
		/// </summary>
		// Token: 0x06000E13 RID: 3603 RVA: 0x0002BB38 File Offset: 0x00029D38
		internal static string CsdlParser_InvalidTypeName(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidTypeName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The qualified name '{0}' is invalid. A qualified name must have a valid namespace or alias, and a valid name."
		/// </summary>
		// Token: 0x06000E14 RID: 3604 RVA: 0x0002BB5C File Offset: 0x00029D5C
		internal static string CsdlParser_InvalidQualifiedName(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidQualifiedName", new object[] { p0 });
		}

		/// <summary>
		/// A string like "A model could not be produced because no XML readers were provided."
		/// </summary>
		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0002BB7F File Offset: 0x00029D7F
		internal static string CsdlParser_NoReadersProvided
		{
			get
			{
				return EntityRes.GetString("CsdlParser_NoReadersProvided");
			}
		}

		/// <summary>
		/// A string like "A model could not be produced because one of the XML readers was null."
		/// </summary>
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0002BB8B File Offset: 0x00029D8B
		internal static string CsdlParser_NullXmlReader
		{
			get
			{
				return EntityRes.GetString("CsdlParser_NullXmlReader");
			}
		}

		/// <summary>
		/// A string like "'{0}' is not a valid entity set path."
		/// </summary>
		// Token: 0x06000E17 RID: 3607 RVA: 0x0002BB98 File Offset: 0x00029D98
		internal static string CsdlParser_InvalidEntitySetPath(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidEntitySetPath", new object[] { p0 });
		}

		/// <summary>
		/// A string like "'{0}' is not a valid enum member path."
		/// </summary>
		// Token: 0x06000E18 RID: 3608 RVA: 0x0002BBBC File Offset: 0x00029DBC
		internal static string CsdlParser_InvalidEnumMemberPath(object p0)
		{
			return EntityRes.GetString("CsdlParser_InvalidEnumMemberPath", new object[] { p0 });
		}

		/// <summary>
		/// A string like " There was a mismatch in the principal and dependent ends of the referential constraint."
		/// </summary>
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0002BBDF File Offset: 0x00029DDF
		internal static string CsdlSemantics_ReferentialConstraintMismatch
		{
			get
			{
				return EntityRes.GetString("CsdlSemantics_ReferentialConstraintMismatch");
			}
		}

		/// <summary>
		/// A string like "The enumeration member value exceeds the range of its data type 'http://www.w3.org/2001/XMLSchema:long'."
		/// </summary>
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0002BBEB File Offset: 0x00029DEB
		internal static string CsdlSemantics_EnumMemberValueOutOfRange
		{
			get
			{
				return EntityRes.GetString("CsdlSemantics_EnumMemberValueOutOfRange");
			}
		}

		/// <summary>
		/// A string like "The annotation target '{0}' could not be resolved because it cannot refer to an annotatable element."
		/// </summary>
		// Token: 0x06000E1B RID: 3611 RVA: 0x0002BBF8 File Offset: 0x00029DF8
		internal static string CsdlSemantics_ImpossibleAnnotationsTarget(object p0)
		{
			return EntityRes.GetString("CsdlSemantics_ImpossibleAnnotationsTarget", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The schema '{0}' contains the alias '{1}' more than once."
		/// </summary>
		// Token: 0x06000E1C RID: 3612 RVA: 0x0002BC1C File Offset: 0x00029E1C
		internal static string CsdlSemantics_DuplicateAlias(object p0, object p1)
		{
			return EntityRes.GetString("CsdlSemantics_DuplicateAlias", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "The EDMX version specified in the 'Version' attribute does not match the version corresponding to the namespace of the 'Edmx' element."
		/// </summary>
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x0002BC43 File Offset: 0x00029E43
		internal static string EdmxParser_EdmxVersionMismatch
		{
			get
			{
				return EntityRes.GetString("EdmxParser_EdmxVersionMismatch");
			}
		}

		/// <summary>
		/// A string like "The specified value of data service version is invalid."
		/// </summary>
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x0002BC4F File Offset: 0x00029E4F
		internal static string EdmxParser_EdmxDataServiceVersionInvalid
		{
			get
			{
				return EntityRes.GetString("EdmxParser_EdmxDataServiceVersionInvalid");
			}
		}

		/// <summary>
		/// A string like "The specified value of max data service version is invalid."
		/// </summary>
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x0002BC5B File Offset: 0x00029E5B
		internal static string EdmxParser_EdmxMaxDataServiceVersionInvalid
		{
			get
			{
				return EntityRes.GetString("EdmxParser_EdmxMaxDataServiceVersionInvalid");
			}
		}

		/// <summary>
		/// A string like "Unexpected {0} element while parsing Edmx. Edmx is expected to have at most one of 'Runtime' or 'DataServices' elements."
		/// </summary>
		// Token: 0x06000E20 RID: 3616 RVA: 0x0002BC68 File Offset: 0x00029E68
		internal static string EdmxParser_BodyElement(object p0)
		{
			return EntityRes.GetString("EdmxParser_BodyElement", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Encountered the following errors when parsing the EDMX document: \r\n{0}"
		/// </summary>
		// Token: 0x06000E21 RID: 3617 RVA: 0x0002BC8C File Offset: 0x00029E8C
		internal static string EdmParseException_ErrorsEncounteredInEdmx(object p0)
		{
			return EntityRes.GetString("EdmParseException_ErrorsEncounteredInEdmx", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid boolean. The value must be 'true' or 'false'."
		/// </summary>
		// Token: 0x06000E22 RID: 3618 RVA: 0x0002BCB0 File Offset: 0x00029EB0
		internal static string ValueParser_InvalidBoolean(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidBoolean", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid integer. The value must be a valid 32 bit integer."
		/// </summary>
		// Token: 0x06000E23 RID: 3619 RVA: 0x0002BCD4 File Offset: 0x00029ED4
		internal static string ValueParser_InvalidInteger(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidInteger", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid integer. The value must be a valid 64 bit integer."
		/// </summary>
		// Token: 0x06000E24 RID: 3620 RVA: 0x0002BCF8 File Offset: 0x00029EF8
		internal static string ValueParser_InvalidLong(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidLong", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid floating point value. "
		/// </summary>
		// Token: 0x06000E25 RID: 3621 RVA: 0x0002BD1C File Offset: 0x00029F1C
		internal static string ValueParser_InvalidFloatingPoint(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidFloatingPoint", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid integer. The value must be a valid 32 bit integer or 'Max'."
		/// </summary>
		// Token: 0x06000E26 RID: 3622 RVA: 0x0002BD40 File Offset: 0x00029F40
		internal static string ValueParser_InvalidMaxLength(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidMaxLength", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid SRID. The value must either be a 32 bit integer or 'Variable'."
		/// </summary>
		// Token: 0x06000E27 RID: 3623 RVA: 0x0002BD64 File Offset: 0x00029F64
		internal static string ValueParser_InvalidSrid(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidSrid", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid Guid. "
		/// </summary>
		// Token: 0x06000E28 RID: 3624 RVA: 0x0002BD88 File Offset: 0x00029F88
		internal static string ValueParser_InvalidGuid(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidGuid", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid decimal."
		/// </summary>
		// Token: 0x06000E29 RID: 3625 RVA: 0x0002BDAC File Offset: 0x00029FAC
		internal static string ValueParser_InvalidDecimal(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidDecimal", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid date time offset value."
		/// </summary>
		// Token: 0x06000E2A RID: 3626 RVA: 0x0002BDD0 File Offset: 0x00029FD0
		internal static string ValueParser_InvalidDateTimeOffset(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidDateTimeOffset", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid date time value."
		/// </summary>
		// Token: 0x06000E2B RID: 3627 RVA: 0x0002BDF4 File Offset: 0x00029FF4
		internal static string ValueParser_InvalidDateTime(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidDateTime", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid time value."
		/// </summary>
		// Token: 0x06000E2C RID: 3628 RVA: 0x0002BE18 File Offset: 0x0002A018
		internal static string ValueParser_InvalidTime(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidTime", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The value '{0}' is not a valid binary value. The value must be a hexadecimal string and must not be prefixed by '0x'."
		/// </summary>
		// Token: 0x06000E2D RID: 3629 RVA: 0x0002BE3C File Offset: 0x0002A03C
		internal static string ValueParser_InvalidBinary(object p0)
		{
			return EntityRes.GetString("ValueParser_InvalidBinary", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid multiplicity: '{0}'"
		/// </summary>
		// Token: 0x06000E2E RID: 3630 RVA: 0x0002BE60 File Offset: 0x0002A060
		internal static string UnknownEnumVal_Multiplicity(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_Multiplicity", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid schema element kind: '{0}'"
		/// </summary>
		// Token: 0x06000E2F RID: 3631 RVA: 0x0002BE84 File Offset: 0x0002A084
		internal static string UnknownEnumVal_SchemaElementKind(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_SchemaElementKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid type kind: '{0}'"
		/// </summary>
		// Token: 0x06000E30 RID: 3632 RVA: 0x0002BEA8 File Offset: 0x0002A0A8
		internal static string UnknownEnumVal_TypeKind(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_TypeKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid primitive kind: '{0}'"
		/// </summary>
		// Token: 0x06000E31 RID: 3633 RVA: 0x0002BECC File Offset: 0x0002A0CC
		internal static string UnknownEnumVal_PrimitiveKind(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_PrimitiveKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid container element kind: '{0}'"
		/// </summary>
		// Token: 0x06000E32 RID: 3634 RVA: 0x0002BEF0 File Offset: 0x0002A0F0
		internal static string UnknownEnumVal_ContainerElementKind(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_ContainerElementKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid edmx target: '{0}'"
		/// </summary>
		// Token: 0x06000E33 RID: 3635 RVA: 0x0002BF14 File Offset: 0x0002A114
		internal static string UnknownEnumVal_EdmxTarget(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_EdmxTarget", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid function parameter mode: '{0}'"
		/// </summary>
		// Token: 0x06000E34 RID: 3636 RVA: 0x0002BF38 File Offset: 0x0002A138
		internal static string UnknownEnumVal_FunctionParameterMode(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_FunctionParameterMode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid concurrency mode: '{0}'"
		/// </summary>
		// Token: 0x06000E35 RID: 3637 RVA: 0x0002BF5C File Offset: 0x0002A15C
		internal static string UnknownEnumVal_ConcurrencyMode(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_ConcurrencyMode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid property kind: '{0}'"
		/// </summary>
		// Token: 0x06000E36 RID: 3638 RVA: 0x0002BF80 File Offset: 0x0002A180
		internal static string UnknownEnumVal_PropertyKind(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_PropertyKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid term kind: '{0}'"
		/// </summary>
		// Token: 0x06000E37 RID: 3639 RVA: 0x0002BFA4 File Offset: 0x0002A1A4
		internal static string UnknownEnumVal_TermKind(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_TermKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Invalid expression kind: '{0}'"
		/// </summary>
		// Token: 0x06000E38 RID: 3640 RVA: 0x0002BFC8 File Offset: 0x0002A1C8
		internal static string UnknownEnumVal_ExpressionKind(object p0)
		{
			return EntityRes.GetString("UnknownEnumVal_ExpressionKind", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The name '{0}' is ambiguous."
		/// </summary>
		// Token: 0x06000E39 RID: 3641 RVA: 0x0002BFEC File Offset: 0x0002A1EC
		internal static string Bad_AmbiguousElementBinding(object p0)
		{
			return EntityRes.GetString("Bad_AmbiguousElementBinding", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E3A RID: 3642 RVA: 0x0002C010 File Offset: 0x0002A210
		internal static string Bad_UnresolvedType(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The complex type '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E3B RID: 3643 RVA: 0x0002C034 File Offset: 0x0002A234
		internal static string Bad_UnresolvedComplexType(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedComplexType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity type '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E3C RID: 3644 RVA: 0x0002C058 File Offset: 0x0002A258
		internal static string Bad_UnresolvedEntityType(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedEntityType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The primitive type '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E3D RID: 3645 RVA: 0x0002C07C File Offset: 0x0002A27C
		internal static string Bad_UnresolvedPrimitiveType(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedPrimitiveType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The function '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E3E RID: 3646 RVA: 0x0002C0A0 File Offset: 0x0002A2A0
		internal static string Bad_UnresolvedFunction(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedFunction", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The function '{0}' could not be resolved because more than one function could be used for this application."
		/// </summary>
		// Token: 0x06000E3F RID: 3647 RVA: 0x0002C0C4 File Offset: 0x0002A2C4
		internal static string Bad_AmbiguousFunction(object p0)
		{
			return EntityRes.GetString("Bad_AmbiguousFunction", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The function '{0}' could not be resolved because none of the functions with that name take the correct set of parameters."
		/// </summary>
		// Token: 0x06000E40 RID: 3648 RVA: 0x0002C0E8 File Offset: 0x0002A2E8
		internal static string Bad_FunctionParametersDontMatch(object p0)
		{
			return EntityRes.GetString("Bad_FunctionParametersDontMatch", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity set '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E41 RID: 3649 RVA: 0x0002C10C File Offset: 0x0002A30C
		internal static string Bad_UnresolvedEntitySet(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedEntitySet", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity container '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E42 RID: 3650 RVA: 0x0002C130 File Offset: 0x0002A330
		internal static string Bad_UnresolvedEntityContainer(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedEntityContainer", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The enum type '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E43 RID: 3651 RVA: 0x0002C154 File Offset: 0x0002A354
		internal static string Bad_UnresolvedEnumType(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedEnumType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The enum member '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E44 RID: 3652 RVA: 0x0002C178 File Offset: 0x0002A378
		internal static string Bad_UnresolvedEnumMember(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedEnumMember", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The property '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E45 RID: 3653 RVA: 0x0002C19C File Offset: 0x0002A39C
		internal static string Bad_UnresolvedProperty(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedProperty", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The parameter '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E46 RID: 3654 RVA: 0x0002C1C0 File Offset: 0x0002A3C0
		internal static string Bad_UnresolvedParameter(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedParameter", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The labeled element '{0}' could not be found."
		/// </summary>
		// Token: 0x06000E47 RID: 3655 RVA: 0x0002C1E4 File Offset: 0x0002A3E4
		internal static string Bad_UnresolvedLabeledElement(object p0)
		{
			return EntityRes.GetString("Bad_UnresolvedLabeledElement", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity '{0}' is invalid because its base type is cyclic."
		/// </summary>
		// Token: 0x06000E48 RID: 3656 RVA: 0x0002C208 File Offset: 0x0002A408
		internal static string Bad_CyclicEntity(object p0)
		{
			return EntityRes.GetString("Bad_CyclicEntity", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The complex type '{0}' is invalid because its base type is cyclic."
		/// </summary>
		// Token: 0x06000E49 RID: 3657 RVA: 0x0002C22C File Offset: 0x0002A42C
		internal static string Bad_CyclicComplex(object p0)
		{
			return EntityRes.GetString("Bad_CyclicComplex", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The entity container '{0}' is invalid because its extends hierarchy is cyclic."
		/// </summary>
		// Token: 0x06000E4A RID: 3658 RVA: 0x0002C250 File Offset: 0x0002A450
		internal static string Bad_CyclicEntityContainer(object p0)
		{
			return EntityRes.GetString("Bad_CyclicEntityContainer", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The association end '{0}' could not be computed."
		/// </summary>
		// Token: 0x06000E4B RID: 3659 RVA: 0x0002C274 File Offset: 0x0002A474
		internal static string Bad_UncomputableAssociationEnd(object p0)
		{
			return EntityRes.GetString("Bad_UncomputableAssociationEnd", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The same rule cannot be in the same rule set twice."
		/// </summary>
		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x0002C297 File Offset: 0x0002A497
		internal static string RuleSet_DuplicateRulesExistInRuleSet
		{
			get
			{
				return EntityRes.GetString("RuleSet_DuplicateRulesExistInRuleSet");
			}
		}

		/// <summary>
		/// A string like "Conversion of EDM values to a CLR type with type code {0} is not supported."
		/// </summary>
		// Token: 0x06000E4D RID: 3661 RVA: 0x0002C2A4 File Offset: 0x0002A4A4
		internal static string EdmToClr_UnsupportedTypeCode(object p0)
		{
			return EntityRes.GetString("EdmToClr_UnsupportedTypeCode", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Conversion of an EDM structured value is supported only to a CLR class."
		/// </summary>
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0002C2C7 File Offset: 0x0002A4C7
		internal static string EdmToClr_StructuredValueMappedToNonClass
		{
			get
			{
				return EntityRes.GetString("EdmToClr_StructuredValueMappedToNonClass");
			}
		}

		/// <summary>
		/// A string like "Cannot initialize a property '{0}' on an object of type '{1}'. The property already has a value."
		/// </summary>
		// Token: 0x06000E4F RID: 3663 RVA: 0x0002C2D4 File Offset: 0x0002A4D4
		internal static string EdmToClr_IEnumerableOfTPropertyAlreadyHasValue(object p0, object p1)
		{
			return EntityRes.GetString("EdmToClr_IEnumerableOfTPropertyAlreadyHasValue", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "An EDM structured value contains multiple values for the property '{0}'. Conversion of an EDM structured value with duplicate property values is not supported."
		/// </summary>
		// Token: 0x06000E50 RID: 3664 RVA: 0x0002C2FC File Offset: 0x0002A4FC
		internal static string EdmToClr_StructuredPropertyDuplicateValue(object p0)
		{
			return EntityRes.GetString("EdmToClr_StructuredPropertyDuplicateValue", new object[] { p0 });
		}

		/// <summary>
		/// A string like "Conversion of an EDM value of the type '{0}' to the CLR type '{1}' is not supported."
		/// </summary>
		// Token: 0x06000E51 RID: 3665 RVA: 0x0002C320 File Offset: 0x0002A520
		internal static string EdmToClr_CannotConvertEdmValueToClrType(object p0, object p1)
		{
			return EntityRes.GetString("EdmToClr_CannotConvertEdmValueToClrType", new object[] { p0, p1 });
		}

		/// <summary>
		/// A string like "Conversion of an edm collection value to the CLR type '{0}' is not supported. EDM collection values can be converted to System.Collections.Generic.IEnumerable&lt;T&gt;, System.Collections.Generic.IList&lt;T&gt; or System.Collections.Generic.ICollection&lt;T&gt;."
		/// </summary>
		// Token: 0x06000E52 RID: 3666 RVA: 0x0002C348 File Offset: 0x0002A548
		internal static string EdmToClr_CannotConvertEdmCollectionValueToClrType(object p0)
		{
			return EntityRes.GetString("EdmToClr_CannotConvertEdmCollectionValueToClrType", new object[] { p0 });
		}

		/// <summary>
		/// A string like "The type '{0}' of the object returned by the TryCreateObjectInstance delegate is not assignable to the expected type '{1}'."
		/// </summary>
		// Token: 0x06000E53 RID: 3667 RVA: 0x0002C36C File Offset: 0x0002A56C
		internal static string EdmToClr_TryCreateObjectInstanceReturnedWrongObject(object p0, object p1)
		{
			return EntityRes.GetString("EdmToClr_TryCreateObjectInstanceReturnedWrongObject", new object[] { p0, p1 });
		}
	}
}
