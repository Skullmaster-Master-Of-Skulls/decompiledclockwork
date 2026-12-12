using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Configuration.Types;
using System.Data.Entity.ModelConfiguration.Edm;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Convention to configure a type as a complex type if it has no primary key, no mapped base type and no navigation properties.
	/// </summary>
	// Token: 0x020007F1 RID: 2033
	public class ComplexTypeDiscoveryConvention : IConceptualModelConvention<EdmModel>, IConvention
	{
		/// <inheritdoc />
		// Token: 0x06005C32 RID: 23602 RVA: 0x0018D8E4 File Offset: 0x0018BAE4
		[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
		public virtual void Apply(EdmModel item, DbModel model)
		{
			Check.NotNull<EdmModel>(item, "item");
			Check.NotNull<DbModel>(model, "model");
			var enumerable = from entityType in item.EntityTypes
				where entityType.KeyProperties.Count == 0 && entityType.BaseType == null
				let entityTypeConfiguration = entityType.GetConfiguration() as EntityTypeConfiguration
				where (entityTypeConfiguration == null || (!entityTypeConfiguration.IsExplicitEntity && entityTypeConfiguration.IsStructuralConfigurationOnly)) && !entityType.Members.Where<EdmMember>(new Func<EdmMember, bool>(Helper.IsNavigationProperty)).Any<EdmMember>()
				let matchingAssociations = from associationType in item.AssociationTypes
					where associationType.SourceEnd.GetEntityType() == entityType || associationType.TargetEnd.GetEntityType() == entityType
					let declaringEnd = (associationType.SourceEnd.GetEntityType() == entityType) ? associationType.SourceEnd : associationType.TargetEnd
					let declaringEntity = associationType.GetOtherEnd(declaringEnd).GetEntityType()
					let navigationProperties = from NavigationProperty n in declaringEntity.Members.Where<EdmMember>(new Func<EdmMember, bool>(Helper.IsNavigationProperty))
						where n.ResultEnd.GetEntityType() == entityType
						select n
					select new
					{
						DeclaringEnd = declaringEnd,
						AssociationType = associationType,
						DeclaringEntityType = declaringEntity,
						NavigationProperties = navigationProperties.ToList<NavigationProperty>()
					}
				where matchingAssociations.All(delegate(a)
				{
					if (a.AssociationType.Constraint == null && a.AssociationType.GetConfiguration() == null && !a.AssociationType.IsSelfReferencing() && a.DeclaringEnd.IsOptional())
					{
						return a.NavigationProperties.All<NavigationProperty>((NavigationProperty n) => n.GetConfiguration() == null);
					}
					return false;
				})
				select new
				{
					EntityType = entityType,
					MatchingAssociations = matchingAssociations.ToList()
				};
			foreach (var anon in enumerable.ToList())
			{
				ComplexType complexType = item.AddComplexType(anon.EntityType.Name, anon.EntityType.NamespaceName);
				foreach (EdmProperty edmProperty in anon.EntityType.DeclaredProperties)
				{
					complexType.AddMember(edmProperty);
				}
				foreach (MetadataProperty metadataProperty in anon.EntityType.Annotations)
				{
					complexType.GetMetadataProperties().Add(metadataProperty);
				}
				foreach (var anon2 in anon.MatchingAssociations)
				{
					foreach (NavigationProperty navigationProperty in anon2.NavigationProperties)
					{
						if (anon2.DeclaringEntityType.Members.Where<EdmMember>(new Func<EdmMember, bool>(Helper.IsNavigationProperty)).Contains(navigationProperty))
						{
							anon2.DeclaringEntityType.RemoveMember(navigationProperty);
							EdmProperty edmProperty2 = anon2.DeclaringEntityType.AddComplexProperty(navigationProperty.Name, complexType);
							foreach (MetadataProperty metadataProperty2 in navigationProperty.Annotations)
							{
								edmProperty2.GetMetadataProperties().Add(metadataProperty2);
							}
						}
					}
					item.RemoveAssociationType(anon2.AssociationType);
				}
				item.RemoveEntityType(anon.EntityType);
			}
		}
	}
}
