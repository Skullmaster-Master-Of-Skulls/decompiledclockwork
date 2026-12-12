using System;
using System.Collections.Generic;
using System.Data.Services.Common;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Annotation stored on an entity type to hold entity property mapping information.
	/// </summary>
	// Token: 0x02000205 RID: 517
	internal sealed class ODataEntityPropertyMappingCache
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="mappings">The EPM mappings to create the cache for.</param>
		/// <param name="model">The EDM model.</param>
		/// <param name="totalMappingCount">The total number of entity property mappings 
		/// for the entity type that this cache is created for (on the type itself and all its base types).</param>
		// Token: 0x06000FD6 RID: 4054 RVA: 0x00039E24 File Offset: 0x00038024
		internal ODataEntityPropertyMappingCache(ODataEntityPropertyMappingCollection mappings, IEdmModel model, int totalMappingCount)
		{
			this.mappings = mappings;
			this.model = model;
			this.totalMappingCount = totalMappingCount;
			this.mappingsForInheritedProperties = new List<EntityPropertyMappingAttribute>();
			this.mappingsForDeclaredProperties = ((mappings == null) ? new List<EntityPropertyMappingAttribute>() : new List<EntityPropertyMappingAttribute>(mappings));
			this.epmTargetTree = new EpmTargetTree();
			this.epmSourceTree = new EpmSourceTree(this.epmTargetTree);
		}

		/// <summary>
		/// Inherited EntityPropertyMapping attributes.
		/// </summary>
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x00039E89 File Offset: 0x00038089
		internal List<EntityPropertyMappingAttribute> MappingsForInheritedProperties
		{
			get
			{
				return this.mappingsForInheritedProperties;
			}
		}

		/// <summary>
		/// Own EntityPropertyMapping attributes.
		/// </summary>
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x00039E91 File Offset: 0x00038091
		internal List<EntityPropertyMappingAttribute> MappingsForDeclaredProperties
		{
			get
			{
				return this.mappingsForDeclaredProperties;
			}
		}

		/// <summary>
		/// EPM source tree for the type this annotation belongs to.
		/// </summary>
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00039E99 File Offset: 0x00038099
		internal EpmSourceTree EpmSourceTree
		{
			get
			{
				return this.epmSourceTree;
			}
		}

		/// <summary>
		/// EPM target tree for the type this annotation belongs to.
		/// </summary>
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x00039EA1 File Offset: 0x000380A1
		internal EpmTargetTree EpmTargetTree
		{
			get
			{
				return this.epmTargetTree;
			}
		}

		/// <summary>
		/// All EntityPropertyMapping attributes.
		/// </summary>
		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x00039EA9 File Offset: 0x000380A9
		internal IEnumerable<EntityPropertyMappingAttribute> AllMappings
		{
			get
			{
				return this.MappingsForDeclaredProperties.Concat<EntityPropertyMappingAttribute>(this.MappingsForInheritedProperties);
			}
		}

		/// <summary>
		/// The total number of entity property mappings for the entity type that this cache is created for (on the type itself and all its base types).
		/// </summary>
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x00039EBC File Offset: 0x000380BC
		internal int TotalMappingCount
		{
			get
			{
				return this.totalMappingCount;
			}
		}

		/// <summary>
		/// Initializes the EPM annotation with EPM information from the specified type.
		/// </summary>
		/// <param name="definingEntityType">Entity type to use the EPM infromation from.</param>
		/// <param name="affectedEntityType">Entity type for this the EPM information is being built.</param>
		// Token: 0x06000FDD RID: 4061 RVA: 0x00039EC4 File Offset: 0x000380C4
		internal void BuildEpmForType(IEdmEntityType definingEntityType, IEdmEntityType affectedEntityType)
		{
			if (definingEntityType.BaseType != null)
			{
				this.BuildEpmForType(definingEntityType.BaseEntityType(), affectedEntityType);
			}
			ODataEntityPropertyMappingCollection entityPropertyMappings = this.model.GetEntityPropertyMappings(definingEntityType);
			if (entityPropertyMappings == null)
			{
				return;
			}
			foreach (EntityPropertyMappingAttribute entityPropertyMappingAttribute in entityPropertyMappings)
			{
				this.epmSourceTree.Add(new EntityPropertyMappingInfo(entityPropertyMappingAttribute, definingEntityType, affectedEntityType));
				if (definingEntityType == affectedEntityType && !ODataEntityPropertyMappingCache.PropertyExistsOnType(affectedEntityType, entityPropertyMappingAttribute))
				{
					this.MappingsForInheritedProperties.Add(entityPropertyMappingAttribute);
					this.MappingsForDeclaredProperties.Remove(entityPropertyMappingAttribute);
				}
			}
		}

		/// <summary>
		/// Checks whether the current cache is dirty with respect to the <paramref name="propertyMappings" />.
		/// </summary>
		/// <param name="propertyMappings">The EPM mappings to check this cache against.</param>
		/// <returns>true if the <paramref name="propertyMappings" /> are not the same as the ones the cache has been created for (or have changed).</returns>
		// Token: 0x06000FDE RID: 4062 RVA: 0x00039F64 File Offset: 0x00038164
		internal bool IsDirty(ODataEntityPropertyMappingCollection propertyMappings)
		{
			return (this.mappings != null || propertyMappings != null) && (!object.ReferenceEquals(this.mappings, propertyMappings) || this.mappings.Count != propertyMappings.Count);
		}

		/// <summary>
		/// Does given property in the attribute exist in the specified type.
		/// </summary>
		/// <param name="structuredType">The type to inspect.</param>
		/// <param name="epmAttribute">Attribute which has PropertyName.</param>
		/// <returns>true if property exists in the specified type, false otherwise.</returns>
		// Token: 0x06000FDF RID: 4063 RVA: 0x00039FB4 File Offset: 0x000381B4
		private static bool PropertyExistsOnType(IEdmStructuredType structuredType, EntityPropertyMappingAttribute epmAttribute)
		{
			int num = epmAttribute.SourcePath.IndexOf('/');
			string propertyToLookFor = ((num == -1) ? epmAttribute.SourcePath : epmAttribute.SourcePath.Substring(0, num));
			return structuredType.DeclaredProperties.Any<IEdmProperty>((IEdmProperty p) => p.Name == propertyToLookFor);
		}

		/// <summary>
		/// A list of the EPM mappings this cache was constructed for. 
		/// Used to determine whether the cache is dirty or not.
		/// </summary>
		// Token: 0x040005BC RID: 1468
		private readonly ODataEntityPropertyMappingCollection mappings;

		/// <summary>
		/// Inherited EntityPropertyMapping attributes.
		/// </summary>
		// Token: 0x040005BD RID: 1469
		private readonly List<EntityPropertyMappingAttribute> mappingsForInheritedProperties;

		/// <summary>
		/// Own EntityPropertyMapping attributes.
		/// </summary>
		// Token: 0x040005BE RID: 1470
		private readonly List<EntityPropertyMappingAttribute> mappingsForDeclaredProperties;

		/// <summary>
		/// EPM source tree for the type this annotation belongs to.
		/// </summary>
		// Token: 0x040005BF RID: 1471
		private readonly EpmSourceTree epmSourceTree;

		/// <summary>
		/// EPM target tree for the type this annotation belongs to.
		/// </summary>
		// Token: 0x040005C0 RID: 1472
		private readonly EpmTargetTree epmTargetTree;

		/// <summary>
		/// EDM model.
		/// </summary>
		// Token: 0x040005C1 RID: 1473
		private readonly IEdmModel model;

		/// <summary>The total number of entity property mappings for the entity type that this cache is created for (on the type itself and all its base types).</summary>
		// Token: 0x040005C2 RID: 1474
		private readonly int totalMappingCount;
	}
}
