using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Tree representing the sourceName properties in all the EntityPropertyMappingAttributes for a type.
	/// </summary>
	// Token: 0x02000212 RID: 530
	internal sealed class EpmSourceTree
	{
		/// <summary>
		/// Constructor which creates an empty root.
		/// </summary>
		/// <param name="epmTargetTree">Target xml tree</param>
		// Token: 0x06001056 RID: 4182 RVA: 0x0003BE45 File Offset: 0x0003A045
		internal EpmSourceTree(EpmTargetTree epmTargetTree)
		{
			this.root = new EpmSourcePathSegment();
			this.epmTargetTree = epmTargetTree;
		}

		/// <summary>
		/// Root of the tree
		/// </summary>
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x0003BE5F File Offset: 0x0003A05F
		internal EpmSourcePathSegment Root
		{
			get
			{
				return this.root;
			}
		}

		/// <summary>
		/// Adds a path to the source and target tree which is obtained by looking at the EntityPropertyMappingAttribute in the <paramref name="epmInfo" />
		/// </summary>
		/// <param name="epmInfo">EnitityPropertyMappingInfo holding the source path</param>
		// Token: 0x06001058 RID: 4184 RVA: 0x0003BE84 File Offset: 0x0003A084
		internal void Add(EntityPropertyMappingInfo epmInfo)
		{
			List<EpmSourcePathSegment> list = new List<EpmSourcePathSegment>();
			EpmSourcePathSegment epmSourcePathSegment = this.Root;
			EpmSourcePathSegment epmSourcePathSegment2 = null;
			IEdmType edmType = epmInfo.ActualPropertyType;
			string[] array = epmInfo.Attribute.SourcePath.Split(new char[] { '/' });
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				string propertyName = array[i];
				if (propertyName.Length == 0)
				{
					throw new ODataException(Strings.EpmSourceTree_InvalidSourcePath(epmInfo.DefiningType.ODataFullName(), epmInfo.Attribute.SourcePath));
				}
				IEdmTypeReference propertyType = EpmSourceTree.GetPropertyType(edmType, propertyName);
				IEdmType edmType2 = ((propertyType == null) ? null : propertyType.Definition);
				if (edmType2 == null && i < num - 1)
				{
					throw new ODataException(Strings.EpmSourceTree_OpenComplexPropertyCannotBeMapped(propertyName, edmType.ODataFullName()));
				}
				edmType = edmType2;
				epmSourcePathSegment2 = epmSourcePathSegment.SubProperties.SingleOrDefault<EpmSourcePathSegment>((EpmSourcePathSegment e) => e.PropertyName == propertyName);
				if (epmSourcePathSegment2 != null)
				{
					epmSourcePathSegment = epmSourcePathSegment2;
				}
				else
				{
					EpmSourcePathSegment epmSourcePathSegment3 = new EpmSourcePathSegment(propertyName);
					epmSourcePathSegment.SubProperties.Add(epmSourcePathSegment3);
					epmSourcePathSegment = epmSourcePathSegment3;
				}
				list.Add(epmSourcePathSegment);
			}
			if (edmType != null && !edmType.IsODataPrimitiveTypeKind())
			{
				throw new ODataException(Strings.EpmSourceTree_EndsWithNonPrimitiveType(epmSourcePathSegment.PropertyName));
			}
			if (epmSourcePathSegment2 != null)
			{
				if (epmSourcePathSegment2.EpmInfo.DefiningTypesAreEqual(epmInfo))
				{
					throw new ODataException(Strings.EpmSourceTree_DuplicateEpmAttributesWithSameSourceName(epmInfo.DefiningType.ODataFullName(), epmInfo.Attribute.SourcePath));
				}
				this.epmTargetTree.Remove(epmSourcePathSegment2.EpmInfo);
			}
			epmInfo.SetPropertyValuePath(list.ToArray());
			epmSourcePathSegment.EpmInfo = epmInfo;
			this.epmTargetTree.Add(epmInfo);
		}

		/// <summary>
		/// Validates the source tree.
		/// </summary>
		/// <param name="entityType">The entity type for which the validation is performed.</param>
		// Token: 0x06001059 RID: 4185 RVA: 0x0003C031 File Offset: 0x0003A231
		internal void Validate(IEdmEntityType entityType)
		{
			EpmSourceTree.Validate(this.Root, entityType);
		}

		/// <summary>
		/// Validates the specified segment and all its subsegments.
		/// </summary>
		/// <param name="pathSegment">The path segment to validate.</param>
		/// <param name="type">The type of the property represented by this segment (null for open properties).</param>
		// Token: 0x0600105A RID: 4186 RVA: 0x0003C040 File Offset: 0x0003A240
		private static void Validate(EpmSourcePathSegment pathSegment, IEdmType type)
		{
			foreach (EpmSourcePathSegment epmSourcePathSegment in pathSegment.SubProperties)
			{
				IEdmTypeReference propertyType = EpmSourceTree.GetPropertyType(type, epmSourcePathSegment.PropertyName);
				IEdmType edmType = ((propertyType == null) ? null : propertyType.Definition);
				EpmSourceTree.Validate(epmSourcePathSegment, edmType);
			}
		}

		/// <summary>
		/// Returns the type of the property on the specified type.
		/// </summary>
		/// <param name="type">The type to look for the property on.</param>
		/// <param name="propertyName">The name of the property to look for.</param>
		/// <returns>The type of the property specified.</returns>
		// Token: 0x0600105B RID: 4187 RVA: 0x0003C0B0 File Offset: 0x0003A2B0
		private static IEdmTypeReference GetPropertyType(IEdmType type, string propertyName)
		{
			IEdmStructuredType edmStructuredType = type as IEdmStructuredType;
			IEdmProperty edmProperty = ((edmStructuredType == null) ? null : edmStructuredType.FindProperty(propertyName));
			if (edmProperty != null)
			{
				IEdmTypeReference type2 = edmProperty.Type;
				if (type2.IsNonEntityCollectionType())
				{
					throw new ODataException(Strings.EpmSourceTree_CollectionPropertyCannotBeMapped(propertyName, type.ODataFullName()));
				}
				if (type2.IsStream())
				{
					throw new ODataException(Strings.EpmSourceTree_StreamPropertyCannotBeMapped(propertyName, type.ODataFullName()));
				}
				if (type2.IsSpatial())
				{
					throw new ODataException(Strings.EpmSourceTree_SpatialTypeCannotBeMapped(propertyName, type.ODataFullName()));
				}
				return edmProperty.Type;
			}
			else
			{
				if (type != null && !type.IsOpenType())
				{
					throw new ODataException(Strings.EpmSourceTree_MissingPropertyOnType(propertyName, type.ODataFullName()));
				}
				return null;
			}
		}

		/// <summary>
		/// Root of the tree.
		/// </summary>
		// Token: 0x040005FA RID: 1530
		private readonly EpmSourcePathSegment root;

		/// <summary>
		/// <see cref="T:Microsoft.Data.OData.Metadata.EpmTargetTree" /> corresponding to this tree.
		/// </summary>
		// Token: 0x040005FB RID: 1531
		private readonly EpmTargetTree epmTargetTree;
	}
}
