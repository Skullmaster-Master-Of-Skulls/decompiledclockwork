using System;

namespace Microsoft.Data.Edm.Validation
{
	/// <summary>
	/// EdmLib validation error codes
	/// </summary>
	// Token: 0x0200023E RID: 574
	public enum EdmErrorCode
	{
		/// <summary>
		/// Invalid error code
		/// </summary>
		// Token: 0x04000688 RID: 1672
		InvalidErrorCodeValue,
		/// <summary>
		/// References to EDM stream type are not supported before version 3.0.
		/// </summary>
		// Token: 0x04000689 RID: 1673
		StreamTypeReferencesNotSupportedBeforeV3,
		/// <summary>
		/// References to EDM spatial types are not supported before version 3.0.
		/// </summary>
		// Token: 0x0400068A RID: 1674
		SpatialTypeReferencesNotSupportedBeforeV3 = 3,
		/// <summary>
		/// An exception was thrown by the underlying xml reader.
		/// </summary>
		// Token: 0x0400068B RID: 1675
		XmlError = 5,
		/// <summary>
		/// Encountered an XML node that was never used
		/// </summary>
		// Token: 0x0400068C RID: 1676
		UnexpectedXmlNodeType = 8,
		/// <summary>
		/// Encountered an XML attribute that was never used
		/// </summary>
		// Token: 0x0400068D RID: 1677
		UnexpectedXmlAttribute,
		/// <summary>
		/// Encountered an XML element that was never used
		/// </summary>
		// Token: 0x0400068E RID: 1678
		UnexpectedXmlElement,
		/// <summary>
		/// Text was found in a location it was not allowed in
		/// </summary>
		// Token: 0x0400068F RID: 1679
		TextNotAllowed,
		/// <summary>
		/// An empty file was provided to the parser
		/// </summary>
		// Token: 0x04000690 RID: 1680
		EmptyFile,
		/// <summary>
		/// An XML element was missing a required attribute
		/// </summary>
		// Token: 0x04000691 RID: 1681
		MissingAttribute = 15,
		/// <summary>
		/// Invalid Name
		/// </summary>
		// Token: 0x04000692 RID: 1682
		InvalidName = 17,
		/// <summary>
		/// An XML attribute or element representing EDM type is missing.
		/// </summary>
		// Token: 0x04000693 RID: 1683
		MissingType,
		/// <summary>
		/// Element name is already defined in this context.
		/// </summary>
		// Token: 0x04000694 RID: 1684
		AlreadyDefined,
		/// <summary>
		/// The specified version number is not valid.
		/// </summary>
		// Token: 0x04000695 RID: 1685
		InvalidVersionNumber = 25,
		/// <summary>
		/// Malformed boolean value.
		/// </summary>
		// Token: 0x04000696 RID: 1686
		InvalidBoolean = 27,
		/// <summary>
		/// The property contains an error.
		/// </summary>
		// Token: 0x04000697 RID: 1687
		BadProperty = 42,
		/// <summary>
		/// The type of this property is invalid for the given context.
		/// </summary>
		// Token: 0x04000698 RID: 1688
		InvalidPropertyType = 44,
		/// <summary> 
		/// Precision out of range 
		/// </summary>
		// Token: 0x04000699 RID: 1689
		PrecisionOutOfRange = 51,
		/// <summary> 
		/// Scale out of range 
		/// </summary>
		// Token: 0x0400069A RID: 1690
		ScaleOutOfRange,
		/// <summary>
		/// Name is too long.
		/// </summary>
		// Token: 0x0400069B RID: 1691
		NameTooLong = 60,
		/// <summary>
		/// The provided association is invalid
		/// </summary>
		// Token: 0x0400069C RID: 1692
		InvalidAssociation = 62,
		/// <summary>
		/// Navigation property contains errors.
		/// </summary>
		// Token: 0x0400069D RID: 1693
		BadNavigationProperty = 74,
		/// <summary>
		/// Entity key is invalid.
		/// </summary>
		// Token: 0x0400069E RID: 1694
		InvalidKey,
		/// <summary>
		/// The value of the property must not be null.
		/// </summary>
		// Token: 0x0400069F RID: 1695
		InterfaceCriticalPropertyValueMustNotBeNull,
		/// <summary>
		/// An object with an interface kind property does not implement the interface corresponding to the value of that property.
		/// For example this error will be reported for an object that implements <see cref="T:Microsoft.Data.Edm.IEdmType" /> interface with kind property reporting <see cref="T:Microsoft.Data.Edm.EdmTypeKind" />.Entity, 
		/// but does not implement <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> interface.
		/// </summary>
		// Token: 0x040006A0 RID: 1696
		InterfaceCriticalKindValueMismatch,
		/// <summary>
		/// The value of an interface kind property is not semantically valid. A semantically valid model must not contain elements of kind 'None'.
		/// </summary>
		// Token: 0x040006A1 RID: 1697
		InterfaceCriticalKindValueUnexpected,
		/// <summary>
		/// An enumeration property must not contain null elements.
		/// </summary>
		// Token: 0x040006A2 RID: 1698
		InterfaceCriticalEnumerableMustNotHaveNullElements,
		/// <summary>
		/// The value of the enum type property is out of range.
		/// </summary>
		// Token: 0x040006A3 RID: 1699
		InterfaceCriticalEnumPropertyValueOutOfRange,
		/// <summary>
		/// If property P1 is a navigation property and P2 is its parnter, then partner property of P2 must be P1.
		/// </summary>
		// Token: 0x040006A4 RID: 1700
		InterfaceCriticalNavigationPartnerInvalid,
		/// <summary>
		/// A chain of base types is cyclic.
		/// </summary>
		// Token: 0x040006A5 RID: 1701
		InterfaceCriticalCycleInTypeHierarchy,
		/// <summary>
		/// Multiplicity value was malformed
		/// </summary>
		// Token: 0x040006A6 RID: 1702
		InvalidMultiplicity = 92,
		/// <summary>
		/// The value for the Action attribute is invalid or not allowed in the current context
		/// </summary>
		// Token: 0x040006A7 RID: 1703
		InvalidAction = 96,
		/// <summary>
		/// An error occured processing the OnDelete element
		/// </summary>
		// Token: 0x040006A8 RID: 1704
		InvalidOnDelete,
		/// <summary>
		/// No complex type with that name exists.
		/// </summary>
		// Token: 0x040006A9 RID: 1705
		BadUnresolvedComplexType,
		/// <summary>
		/// The extent name used in the EntittyContainerType End does not match the name of any of the EntityContainerProperties in the containing EntityContainer
		/// </summary>
		// Token: 0x040006AA RID: 1706
		InvalidEndEntitySet = 100,
		/// <summary>
		/// Function import specifies an entity set expression which is not supported in this context. Function import entity set expression can be either an entity set reference or a path starting with a function import parameter and traversing navigation properties.
		/// </summary>
		// Token: 0x040006AB RID: 1707
		FunctionImportEntitySetExpressionIsInvalid = 103,
		/// <summary>
		/// The target entity set must be able to hold an entity that is valid for the navigation property of a mapping.
		/// </summary>
		// Token: 0x040006AC RID: 1708
		EntitySetNavigationPropertyMappingMustPointToValidTargetForProperty = 109,
		/// <summary>
		/// Invalid role value in the relationship constraint
		/// </summary>
		// Token: 0x040006AD RID: 1709
		InvalidRoleInRelationshipConstraint,
		/// <summary>
		/// Invalid Property in relationship constraint
		/// </summary>
		// Token: 0x040006AE RID: 1710
		InvalidPropertyInRelationshipConstraint,
		/// <summary> 
		/// Type mismatch between ToProperty and FromProperty in the relationship constraint
		/// </summary>
		// Token: 0x040006AF RID: 1711
		TypeMismatchRelationshipConstraint,
		/// <summary> 
		/// Invalid multiplicty of the principal end of a navigation.
		/// </summary>
		// Token: 0x040006B0 RID: 1712
		InvalidMultiplicityOfPrincipalEnd,
		/// <summary> 
		/// The number of properties in the FromProperty and ToProperty in the relationship constraint must be identical
		/// </summary>
		// Token: 0x040006B1 RID: 1713
		MismatchNumberOfPropertiesInRelationshipConstraint,
		/// <summary> 
		/// Invalid multiplicty of the dependent end of a navigation.
		/// </summary>
		// Token: 0x040006B2 RID: 1714
		InvalidMultiplicityOfDependentEnd = 116,
		/// <summary>
		/// Open types are supported only in version 1.2 and after version 2.0. Only entity types can be open.
		/// </summary>
		// Token: 0x040006B3 RID: 1715
		OpenTypeNotSupported,
		/// <summary>
		/// Vocabulary annotations are not supported before EDM 3.0
		/// </summary>
		// Token: 0x040006B4 RID: 1716
		VocabularyAnnotationsNotSupportedBeforeV3,
		/// <summary> 
		/// Same role referred in the ToRole and FromRole of a referential constraint 
		/// </summary>
		// Token: 0x040006B5 RID: 1717
		SameRoleReferredInReferentialConstraint,
		/// <summary> 
		/// Properties that are part of entity key must be of scalar type
		/// </summary>
		// Token: 0x040006B6 RID: 1718
		EntityKeyMustBeScalar = 128,
		/// <summary> 
		/// Binary type properties which are part of entity key are currently supported before V2.0 
		/// </summary>
		// Token: 0x040006B7 RID: 1719
		EntityKeyMustNotBeBinary,
		/// <summary>
		/// End with * multiplicity cannot have operations specified
		/// </summary>
		// Token: 0x040006B8 RID: 1720
		EndWithManyMultiplicityCannotHaveOperationsSpecified = 132,
		/// <summary>
		/// EntitySet type has no keys
		/// </summary>
		// Token: 0x040006B9 RID: 1721
		EntitySetTypeHasNoKeys,
		/// <summary>
		/// ConcurrencyMode value was malformed
		/// </summary>
		// Token: 0x040006BA RID: 1722
		InvalidConcurrencyMode = 144,
		/// <summary>
		/// Conurency can't change for any sub types of an EntitySet type.
		/// </summary>
		// Token: 0x040006BB RID: 1723
		ConcurrencyRedefinedOnSubtypeOfEntitySetType,
		/// <summary>
		/// In version 1.0 function import can have no return type or return a collection of scalars or a collection of entities.
		/// In all other versions function import can have no return type or return a scalar, a complex type, an entity type or a collection of those.
		/// </summary>
		// Token: 0x040006BC RID: 1724
		FunctionImportUnsupportedReturnType,
		/// <summary>
		/// Composable function import cannot be side-effecting.
		/// </summary>
		// Token: 0x040006BD RID: 1725
		ComposableFunctionImportCannotBeSideEffecting,
		/// <summary>
		/// Function import specifies entity type return but no entity set.
		/// </summary>
		// Token: 0x040006BE RID: 1726
		FunctionImportReturnsEntitiesButDoesNotSpecifyEntitySet,
		/// <summary>
		/// Function import specifies entity type that does not derive from element type of entity set.
		/// </summary>
		// Token: 0x040006BF RID: 1727
		FunctionImportEntityTypeDoesNotMatchEntitySet,
		/// <summary>
		/// Function import specifies a binding to an entity set but does not return entities.
		/// </summary>
		// Token: 0x040006C0 RID: 1728
		FunctionImportSpecifiesEntitySetButDoesNotReturnEntityType,
		/// <summary>
		/// A composable function import must have return type.
		/// </summary>
		// Token: 0x040006C1 RID: 1729
		ComposableFunctionImportMustHaveReturnType = 152,
		/// <summary>
		/// Same Entity Set Taking part in the same role of the relationship set in two different relationship sets
		/// </summary>
		// Token: 0x040006C2 RID: 1730
		SimilarRelationshipEnd,
		/// <summary>
		/// Entity key refers to the same property twice
		/// </summary>
		// Token: 0x040006C3 RID: 1731
		DuplicatePropertySpecifiedInEntityKey,
		/// <summary> 
		/// Nullable complex Type not supported in version 1.0 and 2.0.
		/// </summary>
		// Token: 0x040006C4 RID: 1732
		NullableComplexTypeProperty = 157,
		/// <summary>
		/// No Key defined on Entity Type 
		/// </summary>
		// Token: 0x040006C5 RID: 1733
		KeyMissingOnEntityType = 159,
		/// <summary>
		/// Need not specify system namespace in using 
		/// </summary>
		// Token: 0x040006C6 RID: 1734
		SystemNamespaceEncountered = 161,
		/// <summary> 
		/// Invalid qualification specified for type 
		/// </summary>
		// Token: 0x040006C7 RID: 1735
		InvalidNamespaceName = 163,
		/// <summary>
		/// The value for an enumeration type member is ouf of range.
		/// </summary>
		// Token: 0x040006C8 RID: 1736
		EnumMemberValueOutOfRange = 206,
		/// <summary>
		/// The entity container name has already been assigned to a different entity container.
		/// </summary>
		// Token: 0x040006C9 RID: 1737
		DuplicateEntityContainerMemberName = 218,
		/// <summary>
		/// Complex types were not allowed to be abstract here.
		/// </summary>
		// Token: 0x040006CA RID: 1738
		InvalidAbstractComplexType = 220,
		/// <summary>
		/// Complex types cannot have base types in this version.
		/// </summary>
		// Token: 0x040006CB RID: 1739
		InvalidPolymorphicComplexType,
		/// <summary>
		/// A navigation property without direct containment cannot contain its declaring entity indirectly.
		/// </summary>
		// Token: 0x040006CC RID: 1740
		NavigationPropertyEntityMustNotIndirectlyContainItself,
		/// <summary>
		/// If a navigation property mapping is of a recursive navigation property, the mapping must point back to the same entity set.
		/// </summary>
		// Token: 0x040006CD RID: 1741
		EntitySetRecursiveNavigationPropertyMappingsMustPointBackToSourceEntitySet,
		/// <summary>
		/// Name collision makes this name ambiguous.
		/// </summary>
		// Token: 0x040006CE RID: 1742
		BadAmbiguousElementBinding,
		/// <summary>
		/// Could not find a type with this name.
		/// </summary>
		// Token: 0x040006CF RID: 1743
		BadUnresolvedType,
		/// <summary>
		/// Could not find a primitive type with this name.
		/// </summary>
		// Token: 0x040006D0 RID: 1744
		BadUnresolvedPrimitiveType,
		/// <summary>
		/// This complex type is part of a cycle.
		/// </summary>
		// Token: 0x040006D1 RID: 1745
		BadCyclicComplex,
		/// <summary>
		/// This Entity Container is bad because some part of its extends hierarchy is part of a cycle.
		/// </summary>
		// Token: 0x040006D2 RID: 1746
		BadCyclicEntityContainer,
		/// <summary>
		/// This entity type is part of a cycle.
		/// </summary>
		// Token: 0x040006D3 RID: 1747
		BadCyclicEntity,
		/// <summary>
		/// Could not convert type reference to the requested type.
		/// </summary>
		// Token: 0x040006D4 RID: 1748
		TypeSemanticsCouldNotConvertTypeReference,
		/// <summary>
		/// This entity set became invalid because the entity that it was of the type of was removed from the model.
		/// </summary>
		// Token: 0x040006D5 RID: 1749
		ConstructibleEntitySetTypeInvalidFromEntityTypeRemoval,
		/// <summary>
		/// Could not find an EntityContainer with that name.
		/// </summary>
		// Token: 0x040006D6 RID: 1750
		BadUnresolvedEntityContainer,
		/// <summary>
		/// Could not find an EntitySet with that name.
		/// </summary>
		// Token: 0x040006D7 RID: 1751
		BadUnresolvedEntitySet,
		/// <summary>
		/// Could not find a property with that name
		/// </summary>
		// Token: 0x040006D8 RID: 1752
		BadUnresolvedProperty,
		/// <summary>
		/// Could not find an association end with that name
		/// </summary>
		// Token: 0x040006D9 RID: 1753
		BadNonComputableAssociationEnd,
		/// <summary>
		/// Type of the navigation property was invalid because the association of the navigation property was invalid.
		/// </summary>
		// Token: 0x040006DA RID: 1754
		NavigationPropertyTypeInvalidBecauseOfBadAssociation,
		/// <summary>
		/// The base type of an entity must also be an entity.
		/// </summary>
		// Token: 0x040006DB RID: 1755
		EntityMustHaveEntityBaseType,
		/// <summary>
		/// The base type of a complex type must also be complex.
		/// </summary>
		// Token: 0x040006DC RID: 1756
		ComplexTypeMustHaveComplexBaseType,
		/// <summary>
		/// Could not find a function with this name.
		/// </summary>
		// Token: 0x040006DD RID: 1757
		BadUnresolvedFunction,
		/// <summary>
		/// Rows cannot have base types.
		/// </summary>
		// Token: 0x040006DE RID: 1758
		RowTypeMustNotHaveBaseType,
		/// <summary>
		/// The role of an association set end must be an association end belonging to the association type that defines the associaiton set.
		/// </summary>
		// Token: 0x040006DF RID: 1759
		AssociationSetEndRoleMustBelongToSetElementType,
		/// <summary>
		/// Every property in an entity key must be a property of the entity.
		/// </summary>
		// Token: 0x040006E0 RID: 1760
		KeyPropertyMustBelongToEntity,
		/// <summary>
		/// The principal end of a referential constraint must be one of the ends of the association that defined the referential constraint.
		/// </summary>
		// Token: 0x040006E1 RID: 1761
		ReferentialConstraintPrincipalEndMustBelongToAssociation,
		/// <summary>
		/// Dependent properties of a referential constraint must belong to the dependent entity set.
		/// </summary>
		// Token: 0x040006E2 RID: 1762
		DependentPropertiesMustBelongToDependentEntity,
		/// <summary>
		/// If a structured type declares a property, that properties declaring type must be the declaring structured type.
		/// </summary>
		// Token: 0x040006E3 RID: 1763
		DeclaringTypeMustBeCorrect,
		/// <summary>
		/// Functions are not supported before version 2.0.
		/// </summary>
		// Token: 0x040006E4 RID: 1764
		FunctionsNotSupportedBeforeV2 = 256,
		/// <summary>
		/// Value terms are not supported before EDM 3.0
		/// </summary>
		// Token: 0x040006E5 RID: 1765
		ValueTermsNotSupportedBeforeV3,
		/// <summary>
		/// Navigation property has a type that is not an entity or collection of entities.
		/// </summary>
		// Token: 0x040006E6 RID: 1766
		InvalidNavigationPropertyType,
		/// <summary>
		/// Underlying type of the enumeration type is bad because the enumeration type is bad.
		/// </summary>
		// Token: 0x040006E7 RID: 1767
		UnderlyingTypeIsBadBecauseEnumTypeIsBad = 261,
		/// <summary>
		/// The type of the entity set on this association end is inconsistent with the association end.
		/// </summary>
		// Token: 0x040006E8 RID: 1768
		InvalidAssociationSetEndSetWrongType,
		/// <summary>
		/// Only function parameters with mode of In are allowed in function imports.
		/// </summary>
		// Token: 0x040006E9 RID: 1769
		OnlyInputParametersAllowedInFunctions,
		/// <summary>
		/// Complex types must contain at least one property.
		/// </summary>
		// Token: 0x040006EA RID: 1770
		ComplexTypeMustHaveProperties,
		/// <summary>
		/// Unsupported function import parameter type.
		/// </summary>
		// Token: 0x040006EB RID: 1771
		FunctionImportParameterIncorrectType,
		/// <summary>
		/// A row type must contain at least one property.
		/// </summary>
		// Token: 0x040006EC RID: 1772
		RowTypeMustHaveProperties,
		/// <summary>
		/// A referential constraint cannot have multiple dependent properties with the same name.
		/// </summary>
		// Token: 0x040006ED RID: 1773
		DuplicateDependentProperty,
		/// <summary>
		/// Bindable function import must have at least one parameter.
		/// </summary>
		// Token: 0x040006EE RID: 1774
		BindableFunctionImportMustHaveParameters,
		/// <summary>
		/// Function imports with side-effecting setting are not supported before version 3.0.
		/// </summary>
		// Token: 0x040006EF RID: 1775
		FunctionImportSideEffectingNotSupportedBeforeV3,
		/// <summary>
		/// Function imports with composable setting are not supported before version 3.0.
		/// </summary>
		// Token: 0x040006F0 RID: 1776
		FunctionImportComposableNotSupportedBeforeV3,
		/// <summary>
		/// Function imports with bindable setting are not supported before version 3.0.
		/// </summary>
		// Token: 0x040006F1 RID: 1777
		FunctionImportBindableNotSupportedBeforeV3,
		/// <summary>
		/// Max length is out of range.
		/// </summary>
		// Token: 0x040006F2 RID: 1778
		MaxLengthOutOfRange,
		/// <summary>
		/// Binding context for Path expression does not supply an entity type
		/// </summary>
		// Token: 0x040006F3 RID: 1779
		PathExpressionHasNoEntityContext = 274,
		/// <summary>
		/// Invalid value for SRID
		/// </summary>
		// Token: 0x040006F4 RID: 1780
		InvalidSrid,
		/// <summary>
		/// Invalid value for max length
		/// </summary>
		// Token: 0x040006F5 RID: 1781
		InvalidMaxLength,
		/// <summary>
		/// Invalid value for long
		/// </summary>
		// Token: 0x040006F6 RID: 1782
		InvalidLong,
		/// <summary>
		/// Invalid value for integer
		/// </summary>
		// Token: 0x040006F7 RID: 1783
		InvalidInteger,
		/// <summary>
		/// Invalid association set
		/// </summary>
		// Token: 0x040006F8 RID: 1784
		InvalidAssociationSet,
		/// <summary>
		/// Invalid parameter mode
		/// </summary>
		// Token: 0x040006F9 RID: 1785
		InvalidParameterMode,
		/// <summary>
		/// No entity type with that name exists.
		/// </summary>
		// Token: 0x040006FA RID: 1786
		BadUnresolvedEntityType,
		/// <summary>
		/// Value is invalid
		/// </summary>
		// Token: 0x040006FB RID: 1787
		InvalidValue,
		/// <summary>
		/// Binary value is invalid.
		/// </summary>
		// Token: 0x040006FC RID: 1788
		InvalidBinary,
		/// <summary>
		/// Floating point value is invalid.
		/// </summary>
		// Token: 0x040006FD RID: 1789
		InvalidFloatingPoint,
		/// <summary>
		/// DateTime value is invalid.
		/// </summary>
		// Token: 0x040006FE RID: 1790
		InvalidDateTime,
		/// <summary>
		/// DateTimeOffset value is invalid.
		/// </summary>
		// Token: 0x040006FF RID: 1791
		InvalidDateTimeOffset,
		/// <summary>
		/// Decimal value is invalid.
		/// </summary>
		// Token: 0x04000700 RID: 1792
		InvalidDecimal,
		/// <summary>
		/// Guid value is invalid.
		/// </summary>
		// Token: 0x04000701 RID: 1793
		InvalidGuid,
		/// <summary>
		/// The type kind None is not semantically valid. A semantically valid model must not contain elements of type kind None.
		/// </summary>
		// Token: 0x04000702 RID: 1794
		InvalidTypeKindNone,
		/// <summary>
		/// The if expression is invalid because it does not have 3 elements.
		/// </summary>
		// Token: 0x04000703 RID: 1795
		InvalidIfExpressionIncorrectNumberOfOperands,
		/// <summary>
		/// Enums were present in a model with a version below 3.0
		/// </summary>
		// Token: 0x04000704 RID: 1796
		EnumsNotSupportedBeforeV3,
		/// <summary>
		/// The type of an enum member value must match the underlying of the parent enum.
		/// </summary>
		// Token: 0x04000705 RID: 1797
		EnumMemberTypeMustMatchEnumUnderlyingType,
		/// <summary>
		/// The IsType expression is invalid because it does not have 1 element.
		/// </summary>
		// Token: 0x04000706 RID: 1798
		InvalidIsTypeExpressionIncorrectNumberOfOperands,
		/// <summary>
		/// The type name is not fully qualified and not a primitive.
		/// </summary>
		// Token: 0x04000707 RID: 1799
		InvalidTypeName,
		/// <summary>
		/// The term name is not fully qualified.
		/// </summary>
		// Token: 0x04000708 RID: 1800
		InvalidQualifiedName,
		/// <summary>
		/// No model was parsed because no XmlReaders were provided.
		/// </summary>
		// Token: 0x04000709 RID: 1801
		NoReadersProvided,
		/// <summary>
		/// Model could not be parsed because one of the XmlReaders was null.
		/// </summary>
		// Token: 0x0400070A RID: 1802
		NullXmlReader,
		/// <summary>
		/// IsUnbounded cannot be true if MaxLength is non-null.
		/// </summary>
		// Token: 0x0400070B RID: 1803
		IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull,
		/// <summary>
		/// ImmediateValueAnnotation is invalid as an element annotation.
		/// </summary>
		// Token: 0x0400070C RID: 1804
		InvalidElementAnnotation,
		/// <summary>
		/// The LabeledElement expression is invalid because it does not have 1 element.
		/// </summary>
		// Token: 0x0400070D RID: 1805
		InvalidLabeledElementExpressionIncorrectNumberOfOperands,
		/// <summary>
		/// Could not find a LabeledElement with that name
		/// </summary>
		// Token: 0x0400070E RID: 1806
		BadUnresolvedLabeledElement,
		/// <summary>
		/// Could not find a enum member with that name
		/// </summary>
		// Token: 0x0400070F RID: 1807
		BadUnresolvedEnumMember,
		/// <summary>
		/// The AssertType expression is invalid because it does not have 1 element.
		/// </summary>
		// Token: 0x04000710 RID: 1808
		InvalidAssertTypeExpressionIncorrectNumberOfOperands,
		/// <summary>
		/// Could not find a Parameter with that name
		/// </summary>
		// Token: 0x04000711 RID: 1809
		BadUnresolvedParameter,
		/// <summary>
		/// A navigation property with <see cref="P:Microsoft.Data.Edm.IEdmNavigationProperty.ContainsTarget" /> = true must point to an optional target.
		/// </summary>
		// Token: 0x04000712 RID: 1810
		NavigationPropertyWithRecursiveContainmentTargetMustBeOptional,
		/// <summary>
		/// If a navigation property has <see cref="P:Microsoft.Data.Edm.IEdmNavigationProperty.ContainsTarget" /> = true and the target entity type is the same as 
		/// the declaring type of the property, then the multiplicity of the source of navigation is Zero-Or-One.
		/// </summary>
		// Token: 0x04000713 RID: 1811
		NavigationPropertyWithRecursiveContainmentSourceMustBeFromZeroOrOne,
		/// <summary>
		/// If a navigation property has <see cref="P:Microsoft.Data.Edm.IEdmNavigationProperty.ContainsTarget" /> = true and the target entity type is defferent than
		/// the declaring type of the property, then the multiplicity of the source of navigation is One.
		/// </summary>
		// Token: 0x04000714 RID: 1812
		NavigationPropertyWithNonRecursiveContainmentSourceMustBeFromOne,
		/// <summary>
		/// Navigation properties with <see cref="P:Microsoft.Data.Edm.IEdmNavigationProperty.ContainsTarget" /> setting are not supported before version 3.0.
		/// </summary>
		// Token: 0x04000715 RID: 1813
		NavigationPropertyContainsTargetNotSupportedBeforeV3,
		/// <summary>
		/// The annotation target path cannot possibly refer to an annotable element.
		/// </summary>
		// Token: 0x04000716 RID: 1814
		ImpossibleAnnotationsTarget,
		/// <summary>
		/// A nullable type is not valid if a non-nullable type is required.
		/// </summary>
		// Token: 0x04000717 RID: 1815
		CannotAssertNullableTypeAsNonNullableType,
		/// <summary>
		/// The expression is a primitive constant, and cannot be valid for an non-primitive type.
		/// </summary>
		// Token: 0x04000718 RID: 1816
		CannotAssertPrimitiveExpressionAsNonPrimitiveType,
		/// <summary>
		/// The primitive type is not valid for the requested type.
		/// </summary>
		// Token: 0x04000719 RID: 1817
		ExpressionPrimitiveKindNotValidForAssertedType,
		/// <summary>
		/// Null is not valid in a non nullable expression.
		/// </summary>
		// Token: 0x0400071A RID: 1818
		NullCannotBeAssertedToBeANonNullableType,
		/// <summary>
		/// The expression is not valid for the asserted type.
		/// </summary>
		// Token: 0x0400071B RID: 1819
		ExpressionNotValidForTheAssertedType,
		/// <summary>
		/// A collection expression is not valid for a non-collection type.
		/// </summary>
		// Token: 0x0400071C RID: 1820
		CollectionExpressionNotValidForNonCollectionType,
		/// <summary>
		/// A record expression is not valid for a non-structured type.
		/// </summary>
		// Token: 0x0400071D RID: 1821
		RecordExpressionNotValidForNonStructuredType,
		/// <summary>
		/// The record expression does not have all of the properties required for the specified type.
		/// </summary>
		// Token: 0x0400071E RID: 1822
		RecordExpressionMissingRequiredProperty,
		/// <summary>
		/// The record expression's type is not open, but the record expression has extra properties.
		/// </summary>
		// Token: 0x0400071F RID: 1823
		RecordExpressionHasExtraProperties,
		/// <summary>
		/// Target has multiple annotations with the same term and same qualifier.
		/// </summary>
		// Token: 0x04000720 RID: 1824
		DuplicateAnnotation,
		/// <summary>
		/// Function application has wrong number of arguments for the function being applied.
		/// </summary>
		// Token: 0x04000721 RID: 1825
		IncorrectNumberOfArguments,
		/// <summary>
		/// Is it invalid to have multiple using statements with the same alias in a single schema element.
		/// </summary>
		// Token: 0x04000722 RID: 1826
		DuplicateAlias,
		/// <summary>
		/// A model cannot be serialized to CSDL if it has references to types without fully qualified names.
		/// </summary>
		// Token: 0x04000723 RID: 1827
		ReferencedTypeMustHaveValidName,
		/// <summary>
		/// The model could not be serialized because multiple schemas were produced and only a single output stream was found.
		/// </summary>
		// Token: 0x04000724 RID: 1828
		SingleFileExpected,
		/// <summary>
		/// The Edmx version is not valid.
		/// </summary>
		// Token: 0x04000725 RID: 1829
		UnknownEdmxVersion,
		/// <summary>
		/// The EdmVersion is not valid.
		/// </summary>
		// Token: 0x04000726 RID: 1830
		UnknownEdmVersion,
		/// <summary>
		/// Nothing was written because no schemas were produced.
		/// </summary>
		// Token: 0x04000727 RID: 1831
		NoSchemasProduced,
		/// <summary>
		/// Model has multiple entity containers with the same name.
		/// </summary>
		// Token: 0x04000728 RID: 1832
		DuplicateEntityContainerName,
		/// <summary>
		/// The container name of a container element must be the full name of the container entity container.
		/// </summary>
		// Token: 0x04000729 RID: 1833
		ContainerElementContainerNameIncorrect,
		/// <summary>
		/// A primitive constant expression is not valid for a non-primitive type.
		/// </summary>
		// Token: 0x0400072A RID: 1834
		PrimitiveConstantExpressionNotValidForNonPrimitiveType,
		/// <summary>
		/// The value of the integer constant is out of range for the asserted type.
		/// </summary>
		// Token: 0x0400072B RID: 1835
		IntegerConstantValueOutOfRange,
		/// <summary>
		/// The length of the string constant is too large for the asserted type.
		/// </summary>
		// Token: 0x0400072C RID: 1836
		StringConstantLengthOutOfRange,
		/// <summary>
		/// The length of the binary constant is too large for the asserted type.
		/// </summary>
		// Token: 0x0400072D RID: 1837
		BinaryConstantLengthOutOfRange,
		/// <summary>
		/// None is not a valid mode for a function import parameter.
		/// </summary>
		// Token: 0x0400072E RID: 1838
		InvalidFunctionImportParameterMode,
		/// <summary>
		/// A type without other errors must not have kind of none.
		/// </summary>
		// Token: 0x0400072F RID: 1839
		TypeMustNotHaveKindOfNone,
		/// <summary>
		/// A primitive type without other errors must not have kind of none.
		/// </summary>
		// Token: 0x04000730 RID: 1840
		PrimitiveTypeMustNotHaveKindOfNone,
		/// <summary>
		/// A property without other errors must not have kind of none.
		/// </summary>
		// Token: 0x04000731 RID: 1841
		PropertyMustNotHaveKindOfNone,
		/// <summary>
		/// A term without other errors must not have kind of none.
		/// </summary>
		// Token: 0x04000732 RID: 1842
		TermMustNotHaveKindOfNone,
		/// <summary>
		/// A schema element without other errors must not have kind of none.
		/// </summary>
		// Token: 0x04000733 RID: 1843
		SchemaElementMustNotHaveKindOfNone,
		/// <summary>
		/// An entity container element without other errors must not have kind of none.
		/// </summary>
		// Token: 0x04000734 RID: 1844
		EntityContainerElementMustNotHaveKindOfNone,
		/// <summary>
		/// A binary value must have content.
		/// </summary>
		// Token: 0x04000735 RID: 1845
		BinaryValueCannotHaveEmptyValue,
		/// <summary>
		/// There can only be a single navigation property mapping with containment that targets a particular entity set.
		/// </summary>
		// Token: 0x04000736 RID: 1846
		EntitySetCanOnlyBeContainedByASingleNavigationProperty,
		/// <summary>
		/// The navigation properties partner does not point back to the correct type.
		/// </summary>
		// Token: 0x04000737 RID: 1847
		InconsistentNavigationPropertyPartner,
		/// <summary>
		/// An entity set can only have one navigation property with containment.
		/// </summary>
		// Token: 0x04000738 RID: 1848
		EntitySetCanOnlyHaveSingleNavigationPropertyWithContainment,
		/// <summary>
		/// If a navigation property is traversed from an entity set, and then it's partner is traversed from the target of the first mapping, the destination should be the originating entity set.
		/// </summary>
		// Token: 0x04000739 RID: 1849
		EntitySetNavigationMappingMustBeBidirectional,
		/// <summary>
		/// There can only be a single mapping from a given EntitySet with a particular navigation property.
		/// </summary>
		// Token: 0x0400073A RID: 1850
		DuplicateNavigationPropertyMapping,
		/// <summary>
		/// An entity set must have a mapping for all of the navigation properties in its element type.
		/// </summary>
		// Token: 0x0400073B RID: 1851
		AllNavigationPropertiesMustBeMapped,
		/// <summary>
		/// Type annotation does not have a property binding for all required properties.
		/// </summary>
		// Token: 0x0400073C RID: 1852
		TypeAnnotationMissingRequiredProperty,
		/// <summary>
		/// Type annotation has a property binding for a non-existant property and its type is not open.
		/// </summary>
		// Token: 0x0400073D RID: 1853
		TypeAnnotationHasExtraProperties,
		/// <summary>
		/// Time value is invalid.
		/// </summary>
		// Token: 0x0400073E RID: 1854
		InvalidTime,
		/// <summary>
		/// The primitive type is invalid.
		/// </summary>
		// Token: 0x0400073F RID: 1855
		InvalidPrimitiveValue,
		/// <summary>
		/// An Enum type must have an underlying type of integer.
		/// </summary>
		// Token: 0x04000740 RID: 1856
		EnumMustHaveIntegerUnderlyingType,
		/// <summary>
		/// Could not find a term with this name.
		/// </summary>
		// Token: 0x04000741 RID: 1857
		BadUnresolvedTerm,
		/// <summary>
		/// The principal properties of a referential constraint must match the key of the referential constraint.
		/// </summary>
		// Token: 0x04000742 RID: 1858
		BadPrincipalPropertiesInReferentialConstraint,
		/// <summary>
		/// A direct value annotation with the same name and namespace already exists.
		/// </summary>
		// Token: 0x04000743 RID: 1859
		DuplicateDirectValueAnnotationFullName,
		/// <summary>
		/// AssociationSetEnd cannot infer an entity set because no set exists of the given type.
		/// </summary>
		// Token: 0x04000744 RID: 1860
		NoEntitySetsFoundForType,
		/// <summary>
		/// AssociationSetEnd cannot infer an entity set because more than one set exists of the given type.
		/// </summary>
		// Token: 0x04000745 RID: 1861
		CannotInferEntitySetWithMultipleSetsPerType,
		/// <summary>
		/// Invalid entity set path.
		/// </summary>
		// Token: 0x04000746 RID: 1862
		InvalidEntitySetPath,
		/// <summary>
		/// Invalid enum member path.
		/// </summary>
		// Token: 0x04000747 RID: 1863
		InvalidEnumMemberPath,
		/// <summary>
		/// An annotation qualifier must be a simple name.
		/// </summary>
		// Token: 0x04000748 RID: 1864
		QualifierMustBeSimpleName,
		/// <summary>
		/// Enum type could not be resolved.
		/// </summary>
		// Token: 0x04000749 RID: 1865
		BadUnresolvedEnumType,
		/// <summary>
		/// Could not find a target with this name.
		/// </summary>
		// Token: 0x0400074A RID: 1866
		BadUnresolvedTarget,
		/// <summary>
		/// Path cannot be resolved in the given context.
		/// </summary>
		// Token: 0x0400074B RID: 1867
		PathIsNotValidForTheGivenContext
	}
}
