using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a tree of selected properties based on the $select query option.
	/// </summary>
	/// <remarks>
	/// When reading, it controls the template expansion in JSON Light.
	/// </remarks>
	// Token: 0x02000160 RID: 352
	internal sealed class SelectedPropertiesNode
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="selectClause">The string representation of the selected property hierarchy using 
		/// the same format as in the $select query option.</param>
		// Token: 0x0600099D RID: 2461 RVA: 0x0001DD2C File Offset: 0x0001BF2C
		internal SelectedPropertiesNode(string selectClause)
			: this(SelectedPropertiesNode.SelectionType.PartialSubtree)
		{
			string[] array = selectClause.Split(new char[] { ',' });
			foreach (string text in array)
			{
				string[] array3 = text.Split(new char[] { '/' });
				this.ParsePathSegment(array3, 0);
			}
		}

		/// <summary>
		/// Prevents a default instance of the <see cref="T:Microsoft.Data.OData.SelectedPropertiesNode" /> class from being created.
		/// </summary>
		/// <param name="selectionType">Type of the selection.</param>
		// Token: 0x0600099E RID: 2462 RVA: 0x0001DD8F File Offset: 0x0001BF8F
		private SelectedPropertiesNode(SelectedPropertiesNode.SelectionType selectionType)
		{
			this.selectionType = selectionType;
		}

		/// <summary>
		/// Creates a node from the given raw $select query option value.
		/// </summary>
		/// <param name="selectQueryOption">The value of the $select query option.</param>
		/// <returns>A tree representation of the selected properties specified in the query option.</returns>
		// Token: 0x0600099F RID: 2463 RVA: 0x0001DD9E File Offset: 0x0001BF9E
		internal static SelectedPropertiesNode Create(string selectQueryOption)
		{
			if (selectQueryOption == null)
			{
				return SelectedPropertiesNode.EntireSubtree;
			}
			selectQueryOption = selectQueryOption.Trim();
			if (selectQueryOption.Length == 0)
			{
				return SelectedPropertiesNode.Empty;
			}
			return new SelectedPropertiesNode(selectQueryOption);
		}

		/// <summary>
		/// Recursively combines the left and right nodes. Used when there are type segments present in the select paths which
		/// causes there to be multiple children for the same property/navigation.
		/// </summary>
		/// <param name="left">The left node.</param>
		/// <param name="right">The right node.</param>
		/// <returns>The combined node.</returns>
		// Token: 0x060009A0 RID: 2464 RVA: 0x0001DDC8 File Offset: 0x0001BFC8
		internal static SelectedPropertiesNode CombineNodes(SelectedPropertiesNode left, SelectedPropertiesNode right)
		{
			if (left.selectionType == SelectedPropertiesNode.SelectionType.EntireSubtree || right.selectionType == SelectedPropertiesNode.SelectionType.EntireSubtree)
			{
				return SelectedPropertiesNode.EntireSubtree;
			}
			if (left.selectionType == SelectedPropertiesNode.SelectionType.Empty)
			{
				return right;
			}
			if (right.selectionType == SelectedPropertiesNode.SelectionType.Empty)
			{
				return left;
			}
			SelectedPropertiesNode selectedPropertiesNode = new SelectedPropertiesNode(SelectedPropertiesNode.SelectionType.PartialSubtree)
			{
				hasWildcard = (left.hasWildcard | right.hasWildcard)
			};
			if (left.selectedProperties != null && right.selectedProperties != null)
			{
				selectedPropertiesNode.selectedProperties = SelectedPropertiesNode.CreateSelectedPropertiesHashSet(left.selectedProperties.AsEnumerable<string>().Concat<string>(right.selectedProperties));
			}
			else if (left.selectedProperties != null)
			{
				selectedPropertiesNode.selectedProperties = SelectedPropertiesNode.CreateSelectedPropertiesHashSet(left.selectedProperties);
			}
			else if (right.selectedProperties != null)
			{
				selectedPropertiesNode.selectedProperties = SelectedPropertiesNode.CreateSelectedPropertiesHashSet(right.selectedProperties);
			}
			if (left.children != null && right.children != null)
			{
				selectedPropertiesNode.children = new Dictionary<string, SelectedPropertiesNode>(left.children);
				using (Dictionary<string, SelectedPropertiesNode>.Enumerator enumerator = right.children.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, SelectedPropertiesNode> keyValuePair = enumerator.Current;
						SelectedPropertiesNode selectedPropertiesNode2;
						if (selectedPropertiesNode.children.TryGetValue(keyValuePair.Key, out selectedPropertiesNode2))
						{
							selectedPropertiesNode.children[keyValuePair.Key] = SelectedPropertiesNode.CombineNodes(selectedPropertiesNode2, keyValuePair.Value);
						}
						else
						{
							selectedPropertiesNode.children[keyValuePair.Key] = keyValuePair.Value;
						}
					}
					return selectedPropertiesNode;
				}
			}
			if (left.children != null)
			{
				selectedPropertiesNode.children = new Dictionary<string, SelectedPropertiesNode>(left.children);
			}
			else if (right.children != null)
			{
				selectedPropertiesNode.children = new Dictionary<string, SelectedPropertiesNode>(right.children);
			}
			return selectedPropertiesNode;
		}

		/// <summary>
		/// Gets the selected properties node for the specified navigation property.
		/// </summary>
		/// <param name="entityType">The current entity type.</param>
		/// <param name="navigationPropertyName">The name of the navigation property.</param>
		/// <returns>The selected properties node for the property with name <paramref name="navigationPropertyName" />.</returns>
		// Token: 0x060009A1 RID: 2465 RVA: 0x0001DF8C File Offset: 0x0001C18C
		internal SelectedPropertiesNode GetSelectedPropertiesForNavigationProperty(IEdmEntityType entityType, string navigationPropertyName)
		{
			if (this.selectionType == SelectedPropertiesNode.SelectionType.Empty)
			{
				return SelectedPropertiesNode.Empty;
			}
			if (this.selectionType == SelectedPropertiesNode.SelectionType.EntireSubtree)
			{
				return SelectedPropertiesNode.EntireSubtree;
			}
			if (entityType == null)
			{
				return SelectedPropertiesNode.EntireSubtree;
			}
			if (this.selectedProperties.Contains(navigationPropertyName))
			{
				return SelectedPropertiesNode.EntireSubtree;
			}
			if (this.children != null)
			{
				SelectedPropertiesNode empty;
				if (!this.children.TryGetValue(navigationPropertyName, out empty))
				{
					empty = SelectedPropertiesNode.Empty;
				}
				return (from typeSegmentChild in this.GetMatchingTypeSegments(entityType)
					select typeSegmentChild.GetSelectedPropertiesForNavigationProperty(entityType, navigationPropertyName)).Aggregate(empty, new Func<SelectedPropertiesNode, SelectedPropertiesNode, SelectedPropertiesNode>(SelectedPropertiesNode.CombineNodes));
			}
			return SelectedPropertiesNode.Empty;
		}

		/// <summary>
		/// Gets the selected navigation properties for the current node.
		/// </summary>
		/// <param name="entityType">The current entity type.</param>
		/// <returns>The set of selected navigation properties.</returns>
		// Token: 0x060009A2 RID: 2466 RVA: 0x0001E050 File Offset: 0x0001C250
		internal IEnumerable<IEdmNavigationProperty> GetSelectedNavigationProperties(IEdmEntityType entityType)
		{
			if (this.selectionType == SelectedPropertiesNode.SelectionType.Empty)
			{
				return SelectedPropertiesNode.EmptyNavigationProperties;
			}
			if (entityType == null)
			{
				return SelectedPropertiesNode.EmptyNavigationProperties;
			}
			if (this.selectionType == SelectedPropertiesNode.SelectionType.EntireSubtree || this.hasWildcard)
			{
				return entityType.NavigationProperties();
			}
			IEnumerable<string> enumerable = this.selectedProperties;
			if (this.children != null)
			{
				enumerable = this.children.Keys.Concat<string>(enumerable);
			}
			IEnumerable<IEdmNavigationProperty> enumerable2 = enumerable.Select<string, IEdmProperty>(new Func<string, IEdmProperty>(entityType.FindProperty)).OfType<IEdmNavigationProperty>();
			foreach (SelectedPropertiesNode selectedPropertiesNode in this.GetMatchingTypeSegments(entityType))
			{
				enumerable2 = enumerable2.Concat<IEdmNavigationProperty>(selectedPropertiesNode.GetSelectedNavigationProperties(entityType));
			}
			return enumerable2.Distinct<IEdmNavigationProperty>();
		}

		/// <summary>
		/// Gets the selected stream properties for the current node.
		/// </summary>
		/// <param name="entityType">The current entity type.</param>
		/// <returns>The selected stream properties.</returns>
		// Token: 0x060009A3 RID: 2467 RVA: 0x0001E140 File Offset: 0x0001C340
		internal IDictionary<string, IEdmStructuralProperty> GetSelectedStreamProperties(IEdmEntityType entityType)
		{
			if (this.selectionType == SelectedPropertiesNode.SelectionType.Empty)
			{
				return SelectedPropertiesNode.EmptyStreamProperties;
			}
			if (entityType == null)
			{
				return SelectedPropertiesNode.EmptyStreamProperties;
			}
			if (this.selectionType == SelectedPropertiesNode.SelectionType.EntireSubtree || this.hasWildcard)
			{
				return (from sp in entityType.StructuralProperties()
					where sp.Type.IsStream()
					select sp).ToDictionary<IEdmStructuralProperty, string>((IEdmStructuralProperty sp) => sp.Name, StringComparer.Ordinal);
			}
			IDictionary<string, IEdmStructuralProperty> dictionary = (from p in this.selectedProperties.Select<string, IEdmProperty>(new Func<string, IEdmProperty>(entityType.FindProperty)).OfType<IEdmStructuralProperty>()
				where p.Type.IsStream()
				select p).ToDictionary<IEdmStructuralProperty, string>((IEdmStructuralProperty p) => p.Name, StringComparer.Ordinal);
			foreach (SelectedPropertiesNode selectedPropertiesNode in this.GetMatchingTypeSegments(entityType))
			{
				IDictionary<string, IEdmStructuralProperty> selectedStreamProperties = selectedPropertiesNode.GetSelectedStreamProperties(entityType);
				foreach (KeyValuePair<string, IEdmStructuralProperty> keyValuePair in selectedStreamProperties)
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			return dictionary;
		}

		/// <summary>
		/// Determines whether or not the given operation is selected and takes type-segments into account.
		/// </summary>
		/// <param name="entityType">The current entity type.</param>
		/// <param name="operation">The operation.</param>
		/// <param name="mustBeContainerQualified">Whether or not the operation name must be container qualified in the $select string.</param>
		/// <returns>
		///   <c>true</c> if the operation is selected; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060009A4 RID: 2468 RVA: 0x0001E2DC File Offset: 0x0001C4DC
		internal bool IsOperationSelected(IEdmEntityType entityType, IEdmFunctionImport operation, bool mustBeContainerQualified)
		{
			mustBeContainerQualified = mustBeContainerQualified || entityType.FindProperty(operation.Name) != null;
			return this.IsOperationSelectedAtThisLevel(operation, mustBeContainerQualified) || this.GetMatchingTypeSegments(entityType).Any<SelectedPropertiesNode>((SelectedPropertiesNode typeSegment) => typeSegment.IsOperationSelectedAtThisLevel(operation, mustBeContainerQualified));
		}

		/// <summary>
		/// Gets an enumerable containing the given type and all of its base/ancestor types.
		/// </summary>
		/// <param name="entityType">The starting entity type. Will be included in the returned enumeration.</param>
		/// <returns>An enumerable containing the given type and all of its base/ancestor types.</returns>
		// Token: 0x060009A5 RID: 2469 RVA: 0x0001E44C File Offset: 0x0001C64C
		private static IEnumerable<IEdmEntityType> GetBaseTypesAndSelf(IEdmEntityType entityType)
		{
			for (IEdmEntityType currentType = entityType; currentType != null; currentType = currentType.BaseEntityType())
			{
				yield return currentType;
			}
			yield break;
		}

		/// <summary>
		/// Creates a new hash set for storing the names of selected properties.
		/// </summary>
		/// <param name="properties">The initial set of selected properties to store in the hash set.</param>
		/// <returns>The hash set.</returns>
		// Token: 0x060009A6 RID: 2470 RVA: 0x0001E46C File Offset: 0x0001C66C
		private static HashSet<string> CreateSelectedPropertiesHashSet(IEnumerable<string> properties)
		{
			HashSet<string> hashSet = SelectedPropertiesNode.CreateSelectedPropertiesHashSet();
			foreach (string text in properties)
			{
				hashSet.Add(text);
			}
			return hashSet;
		}

		/// <summary>
		/// Creates a new hash set for storing the names of selected properties.
		/// </summary>
		/// <returns>The hash set.</returns>
		// Token: 0x060009A7 RID: 2471 RVA: 0x0001E4BC File Offset: 0x0001C6BC
		private static HashSet<string> CreateSelectedPropertiesHashSet()
		{
			return new HashSet<string>(StringComparer.Ordinal);
		}

		/// <summary>
		/// Gets the possible identifiers that could cause the given operation to be selected.
		/// </summary>
		/// <param name="operation">The operation.</param>
		/// <param name="mustBeContainerQualified">Whether the operations must be container qualified.</param>
		/// <returns>The identifiers to look for in the $select string when determining if this action is selected.</returns>
		// Token: 0x060009A8 RID: 2472 RVA: 0x0001E734 File Offset: 0x0001C934
		private static IEnumerable<string> GetPossibleMatchesForSelectedOperation(IEdmFunctionImport operation, bool mustBeContainerQualified)
		{
			string operationName = operation.Name;
			string operationNameWithParameters = operation.NameWithParameters();
			if (!mustBeContainerQualified)
			{
				yield return operationName;
			}
			yield return operationNameWithParameters;
			string containerName = operation.Container.Name + ".";
			yield return containerName + "*";
			yield return containerName + operationName;
			yield return containerName + operationNameWithParameters;
			string qualifiedContainerName = operation.Container.FullName() + ".";
			yield return qualifiedContainerName + "*";
			yield return qualifiedContainerName + operationName;
			yield return qualifiedContainerName + operationNameWithParameters;
			yield break;
		}

		/// <summary>
		/// Gets the matching type segments for the given type based on this node's children.
		/// </summary>
		/// <param name="entityType">The entity type to match.</param>
		/// <returns>All child nodes which start with a type segment in the given types hierarchy.</returns>
		// Token: 0x060009A9 RID: 2473 RVA: 0x0001E944 File Offset: 0x0001CB44
		private IEnumerable<SelectedPropertiesNode> GetMatchingTypeSegments(IEdmEntityType entityType)
		{
			if (this.children != null)
			{
				foreach (IEdmEntityType currentType in SelectedPropertiesNode.GetBaseTypesAndSelf(entityType))
				{
					SelectedPropertiesNode typeSegmentChild;
					if (this.children.TryGetValue(currentType.FullName(), out typeSegmentChild))
					{
						if (typeSegmentChild.hasWildcard)
						{
							throw new ODataException(Strings.SelectedPropertiesNode_StarSegmentAfterTypeSegment);
						}
						yield return typeSegmentChild;
					}
				}
			}
			yield break;
		}

		/// <summary>
		/// Parses the segments of a path in the select clause.
		/// </summary>
		/// <param name="segments">The segments of the select path.</param>
		/// <param name="index">The index of the segment to parse.</param>
		// Token: 0x060009AA RID: 2474 RVA: 0x0001E968 File Offset: 0x0001CB68
		private void ParsePathSegment(string[] segments, int index)
		{
			string text = segments[index].Trim();
			if (this.selectedProperties == null)
			{
				this.selectedProperties = SelectedPropertiesNode.CreateSelectedPropertiesHashSet();
			}
			bool flag = string.CompareOrdinal("*", text) == 0;
			if (index != segments.Length - 1)
			{
				if (flag)
				{
					throw new ODataException(Strings.SelectedPropertiesNode_StarSegmentNotLastSegment);
				}
				SelectedPropertiesNode selectedPropertiesNode = this.EnsureChildAnnotation(text);
				selectedPropertiesNode.ParsePathSegment(segments, index + 1);
			}
			else
			{
				this.selectedProperties.Add(text);
			}
			this.hasWildcard = this.hasWildcard || flag;
		}

		/// <summary>
		/// Ensures that a child annotation for the specified segment name already exists; if not creates one.
		/// </summary>
		/// <param name="segmentName">The segment name to get the child annotation for.</param>
		/// <returns>The existing or newly created child annotation for the <paramref name="segmentName" />.</returns>
		// Token: 0x060009AB RID: 2475 RVA: 0x0001E9EC File Offset: 0x0001CBEC
		private SelectedPropertiesNode EnsureChildAnnotation(string segmentName)
		{
			if (this.children == null)
			{
				this.children = new Dictionary<string, SelectedPropertiesNode>(StringComparer.Ordinal);
			}
			SelectedPropertiesNode selectedPropertiesNode;
			if (!this.children.TryGetValue(segmentName, out selectedPropertiesNode))
			{
				selectedPropertiesNode = new SelectedPropertiesNode(SelectedPropertiesNode.SelectionType.PartialSubtree);
				this.children.Add(segmentName, selectedPropertiesNode);
			}
			return selectedPropertiesNode;
		}

		/// <summary>
		/// Determines whether or not the given operation is selected without taking type segments into account.
		/// </summary>
		/// <param name="operation">The operation.</param>
		/// <param name="mustBeContainerQualified">Whether the operations must be container qualified.</param>
		/// <returns>
		///   <c>true</c> if the operation is selected; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060009AC RID: 2476 RVA: 0x0001EA44 File Offset: 0x0001CC44
		private bool IsOperationSelectedAtThisLevel(IEdmFunctionImport operation, bool mustBeContainerQualified)
		{
			return this.selectionType != SelectedPropertiesNode.SelectionType.Empty && (this.selectionType == SelectedPropertiesNode.SelectionType.EntireSubtree || SelectedPropertiesNode.GetPossibleMatchesForSelectedOperation(operation, mustBeContainerQualified).Any<string>((string possibleMatch) => this.selectedProperties.Contains(possibleMatch)));
		}

		/// <summary>The separator character used to separate property names in a path.</summary>
		// Token: 0x04000385 RID: 901
		private const char PathSeparator = '/';

		/// <summary>The separator character used to separate paths from each other.</summary>
		// Token: 0x04000386 RID: 902
		private const char ItemSeparator = ',';

		/// <summary>Singleton which indicates that the nothing is selected.</summary>
		// Token: 0x04000387 RID: 903
		private static readonly SelectedPropertiesNode Empty = new SelectedPropertiesNode(SelectedPropertiesNode.SelectionType.Empty);

		/// <summary>Singleton which indicates that the entire subtree is selected.</summary>
		// Token: 0x04000388 RID: 904
		private static readonly SelectedPropertiesNode EntireSubtree = new SelectedPropertiesNode(SelectedPropertiesNode.SelectionType.EntireSubtree);

		/// <summary>An empty set of stream properties to return when nothing is selected.</summary>
		// Token: 0x04000389 RID: 905
		private static readonly Dictionary<string, IEdmStructuralProperty> EmptyStreamProperties = new Dictionary<string, IEdmStructuralProperty>(StringComparer.Ordinal);

		/// <summary>An empty set of navigation properties to return when nothing is selected.</summary>
		// Token: 0x0400038A RID: 906
		private static readonly IEnumerable<IEdmNavigationProperty> EmptyNavigationProperties = Enumerable.Empty<IEdmNavigationProperty>();

		/// <summary>The type of the current node.</summary>
		// Token: 0x0400038B RID: 907
		private readonly SelectedPropertiesNode.SelectionType selectionType;

		/// <summary>The list of selected properties at the current level.</summary>
		// Token: 0x0400038C RID: 908
		private HashSet<string> selectedProperties;

		/// <summary>A dictionary of property name to child nodes.</summary>
		// Token: 0x0400038D RID: 909
		private Dictionary<string, SelectedPropertiesNode> children;

		/// <summary>Indicates that this node had a wildcard selection and all properties at this level should be reported.</summary>
		// Token: 0x0400038E RID: 910
		private bool hasWildcard;

		/// <summary>
		/// Enum representing the different special cases of selection.
		/// </summary>
		// Token: 0x02000161 RID: 353
		private enum SelectionType
		{
			/// <summary>
			/// Represents the case where no properties are selected.
			/// </summary>
			// Token: 0x04000394 RID: 916
			Empty,
			/// <summary>
			/// Represents the case where an entire subtree is selected.
			/// </summary>
			// Token: 0x04000395 RID: 917
			EntireSubtree,
			/// <summary>
			/// The normal case where a partial subtree has been selected.
			/// </summary>
			// Token: 0x04000396 RID: 918
			PartialSubtree
		}
	}
}
