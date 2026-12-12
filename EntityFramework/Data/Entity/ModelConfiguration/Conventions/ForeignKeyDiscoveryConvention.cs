using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Edm;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.ModelConfiguration.Conventions
{
	/// <summary>
	/// Base class for conventions that discover foreign key properties.
	/// </summary>
	// Token: 0x020007F9 RID: 2041
	public abstract class ForeignKeyDiscoveryConvention : IConceptualModelConvention<AssociationType>, IConvention
	{
		/// <summary>
		/// Returns <c>true</c> if the convention supports pairs of entity types that have multiple associations defined between them.
		/// </summary>
		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06005C55 RID: 23637 RVA: 0x0018E55F File Offset: 0x0018C75F
		protected virtual bool SupportsMultipleAssociations
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// When overriden returns <c>true</c> if <paramref name="dependentProperty" /> should be part of the foreign key.
		/// </summary>
		/// <param name="associationType"> The association type being configured. </param>
		/// <param name="dependentAssociationEnd"> The dependent end. </param>
		/// <param name="dependentProperty"> The candidate property on the dependent end. </param>
		/// <param name="principalEntityType"> The principal end entity type. </param>
		/// <param name="principalKeyProperty"> A key property on the principal end that is a candidate target for the foreign key. </param>
		/// <returns>true if dependentProperty should be a part of the foreign key; otherwise, false.</returns>
		// Token: 0x06005C56 RID: 23638
		protected abstract bool MatchDependentKeyProperty(AssociationType associationType, AssociationEndMember dependentAssociationEnd, EdmProperty dependentProperty, EntityType principalEntityType, EdmProperty principalKeyProperty);

		/// <inheritdoc />
		// Token: 0x06005C57 RID: 23639 RVA: 0x0018E718 File Offset: 0x0018C918
		[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
		public virtual void Apply(AssociationType item, DbModel model)
		{
			Check.NotNull<AssociationType>(item, "item");
			Check.NotNull<DbModel>(model, "model");
			if (item.Constraint != null || item.IsIndependent() || (item.IsOneToOne() && item.IsSelfReferencing()))
			{
				return;
			}
			AssociationEndMember principalEnd;
			AssociationEndMember dependentEnd;
			if (!item.TryGuessPrincipalAndDependentEnds(out principalEnd, out dependentEnd))
			{
				return;
			}
			IEnumerable<EdmProperty> enumerable = principalEnd.GetEntityType().KeyProperties();
			if (!enumerable.Any<EdmProperty>())
			{
				return;
			}
			if (!this.SupportsMultipleAssociations && model.ConceptualModel.GetAssociationTypesBetween(principalEnd.GetEntityType(), dependentEnd.GetEntityType()).Count<AssociationType>() > 1)
			{
				return;
			}
			IEnumerable<EdmProperty> enumerable2 = from p in enumerable
				from d in dependentEnd.GetEntityType().DeclaredProperties
				where this.MatchDependentKeyProperty(item, dependentEnd, d, principalEnd.GetEntityType(), p) && p.UnderlyingPrimitiveType == d.UnderlyingPrimitiveType
				select d;
			if (!enumerable2.Any<EdmProperty>() || enumerable2.Count<EdmProperty>() != enumerable.Count<EdmProperty>())
			{
				return;
			}
			IEnumerable<EdmProperty> enumerable3 = dependentEnd.GetEntityType().KeyProperties();
			bool flag = enumerable3.Count<EdmProperty>() == enumerable2.Count<EdmProperty>() && enumerable3.All<EdmProperty>(new Func<EdmProperty, bool>(enumerable2.Contains<EdmProperty>));
			if ((dependentEnd.IsMany() || item.IsSelfReferencing()) && flag)
			{
				return;
			}
			if (!dependentEnd.IsMany() && !flag)
			{
				return;
			}
			ReferentialConstraint referentialConstraint = new ReferentialConstraint(principalEnd, dependentEnd, enumerable.ToList<EdmProperty>(), enumerable2.ToList<EdmProperty>());
			item.Constraint = referentialConstraint;
			if (principalEnd.IsRequired())
			{
				referentialConstraint.ToProperties.Each<EdmProperty, bool>((EdmProperty p) => p.Nullable = false);
			}
		}
	}
}
