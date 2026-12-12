using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Core.Common.EntitySql;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Ensures that all metadata in a given expression tree is from the specified metadata workspace,
	/// potentially rebinding and rebuilding the expressions to appropriate replacement metadata where necessary.
	/// </summary>
	// Token: 0x02000122 RID: 290
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rebinder")]
	public class DbExpressionRebinder : DefaultExpressionVisitor
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x0002EB4F File Offset: 0x0002CD4F
		internal DbExpressionRebinder()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionRebinder" /> class.</summary>
		/// <param name="targetWorkspace">The target workspace.</param>
		// Token: 0x06000924 RID: 2340 RVA: 0x0002EB57 File Offset: 0x0002CD57
		protected DbExpressionRebinder(MetadataWorkspace targetWorkspace)
		{
			this._metadata = targetWorkspace;
			this._perspective = new ModelPerspective(targetWorkspace);
		}

		/// <summary>Implements the visitor pattern for the entity set.</summary>
		/// <returns>The implemented visitor pattern.</returns>
		/// <param name="entitySet">The entity set.</param>
		// Token: 0x06000925 RID: 2341 RVA: 0x0002EB74 File Offset: 0x0002CD74
		protected override EntitySetBase VisitEntitySet(EntitySetBase entitySet)
		{
			EntityContainer entityContainer;
			if (!this._metadata.TryGetEntityContainer(entitySet.EntityContainer.Name, entitySet.EntityContainer.DataSpace, out entityContainer))
			{
				throw new ArgumentException(Strings.Cqt_Copier_EntityContainerNotFound(entitySet.EntityContainer.Name));
			}
			EntitySetBase entitySetBase = null;
			if (entityContainer.BaseEntitySets.TryGetValue(entitySet.Name, false, out entitySetBase) && entitySetBase != null && entitySet.BuiltInTypeKind == entitySetBase.BuiltInTypeKind)
			{
				return entitySetBase;
			}
			throw new ArgumentException(Strings.Cqt_Copier_EntitySetNotFound(entitySet.EntityContainer.Name, entitySet.Name));
		}

		/// <summary>Implements the visitor pattern for the function.</summary>
		/// <returns>The implemented visitor pattern.</returns>
		/// <param name="functionMetadata">The function metadata.</param>
		// Token: 0x06000926 RID: 2342 RVA: 0x0002EC04 File Offset: 0x0002CE04
		protected override EdmFunction VisitFunction(EdmFunction functionMetadata)
		{
			List<TypeUsage> list = new List<TypeUsage>(functionMetadata.Parameters.Count);
			foreach (FunctionParameter functionParameter in functionMetadata.Parameters)
			{
				TypeUsage typeUsage = this.VisitTypeUsage(functionParameter.TypeUsage);
				list.Add(typeUsage);
			}
			IList<EdmFunction> list2;
			if (DataSpace.SSpace == functionMetadata.DataSpace)
			{
				EdmFunction edmFunction = null;
				if (this._metadata.TryGetFunction(functionMetadata.Name, functionMetadata.NamespaceName, list.ToArray(), false, functionMetadata.DataSpace, out edmFunction) && edmFunction != null)
				{
					return edmFunction;
				}
			}
			else if (this._perspective.TryGetFunctionByName(functionMetadata.NamespaceName, functionMetadata.Name, false, out list2))
			{
				bool flag;
				EdmFunction edmFunction2 = FunctionOverloadResolver.ResolveFunctionOverloads(list2, list, false, out flag);
				if (!flag && edmFunction2 != null)
				{
					return edmFunction2;
				}
			}
			throw new ArgumentException(Strings.Cqt_Copier_FunctionNotFound(TypeHelpers.GetFullName(functionMetadata.NamespaceName, functionMetadata.Name)));
		}

		/// <summary>Implements the visitor pattern for the type.</summary>
		/// <returns>The implemented visitor pattern.</returns>
		/// <param name="type">The type.</param>
		// Token: 0x06000927 RID: 2343 RVA: 0x0002ED28 File Offset: 0x0002CF28
		protected override EdmType VisitType(EdmType type)
		{
			EdmType edmType = type;
			if (BuiltInTypeKind.RefType == type.BuiltInTypeKind)
			{
				RefType refType = (RefType)type;
				EntityType entityType = (EntityType)this.VisitType(refType.ElementType);
				if (!object.ReferenceEquals(refType.ElementType, entityType))
				{
					edmType = new RefType(entityType);
				}
			}
			else if (BuiltInTypeKind.CollectionType == type.BuiltInTypeKind)
			{
				CollectionType collectionType = (CollectionType)type;
				TypeUsage typeUsage = this.VisitTypeUsage(collectionType.TypeUsage);
				if (!object.ReferenceEquals(collectionType.TypeUsage, typeUsage))
				{
					edmType = new CollectionType(typeUsage);
				}
			}
			else if (BuiltInTypeKind.RowType == type.BuiltInTypeKind)
			{
				RowType rowType = (RowType)type;
				List<KeyValuePair<string, TypeUsage>> list = null;
				for (int i = 0; i < rowType.Properties.Count; i++)
				{
					EdmProperty edmProperty = rowType.Properties[i];
					TypeUsage typeUsage2 = this.VisitTypeUsage(edmProperty.TypeUsage);
					if (!object.ReferenceEquals(edmProperty.TypeUsage, typeUsage2))
					{
						if (list == null)
						{
							list = new List<KeyValuePair<string, TypeUsage>>(rowType.Properties.Select<EdmProperty, KeyValuePair<string, TypeUsage>>((EdmProperty prop) => new KeyValuePair<string, TypeUsage>(prop.Name, prop.TypeUsage)));
						}
						list[i] = new KeyValuePair<string, TypeUsage>(edmProperty.Name, typeUsage2);
					}
				}
				if (list != null)
				{
					IEnumerable<EdmProperty> enumerable = list.Select<KeyValuePair<string, TypeUsage>, EdmProperty>((KeyValuePair<string, TypeUsage> propInfo) => new EdmProperty(propInfo.Key, propInfo.Value));
					edmType = new RowType(enumerable, rowType.InitializerMetadata);
				}
			}
			else if (!this._metadata.TryGetType(type.Name, type.NamespaceName, type.DataSpace, out edmType) || edmType == null)
			{
				throw new ArgumentException(Strings.Cqt_Copier_TypeNotFound(TypeHelpers.GetFullName(type.NamespaceName, type.Name)));
			}
			return edmType;
		}

		/// <summary>Implements the visitor pattern for the type usage.</summary>
		/// <returns>The implemented visitor pattern.</returns>
		/// <param name="type">The type.</param>
		// Token: 0x06000928 RID: 2344 RVA: 0x0002EEE4 File Offset: 0x0002D0E4
		protected override TypeUsage VisitTypeUsage(TypeUsage type)
		{
			EdmType edmType = this.VisitType(type.EdmType);
			if (object.ReferenceEquals(edmType, type.EdmType))
			{
				return type;
			}
			Facet[] array = new Facet[type.Facets.Count];
			int num = 0;
			foreach (Facet facet in type.Facets)
			{
				array[num] = facet;
				num++;
			}
			return TypeUsage.Create(edmType, array);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0002EF70 File Offset: 0x0002D170
		private static bool TryGetMember<TMember>(DbExpression instance, string memberName, out TMember member) where TMember : EdmMember
		{
			member = default(TMember);
			StructuralType structuralType = instance.ResultType.EdmType as StructuralType;
			if (structuralType != null)
			{
				EdmMember edmMember = null;
				if (structuralType.Members.TryGetValue(memberName, false, out edmMember))
				{
					member = edmMember as TMember;
				}
			}
			return member != null;
		}

		/// <summary>Implements the visitor pattern for retrieving an instance property.</summary>
		/// <returns>The implemented visitor.</returns>
		/// <param name="expression">The expression.</param>
		// Token: 0x0600092A RID: 2346 RVA: 0x0002EFD0 File Offset: 0x0002D1D0
		public override DbExpression Visit(DbPropertyExpression expression)
		{
			Check.NotNull<DbPropertyExpression>(expression, "expression");
			DbExpression dbExpression = expression;
			DbExpression dbExpression2 = this.VisitExpression(expression.Instance);
			if (!object.ReferenceEquals(expression.Instance, dbExpression2))
			{
				if (Helper.IsRelationshipEndMember(expression.Property))
				{
					RelationshipEndMember relationshipEndMember;
					if (!DbExpressionRebinder.TryGetMember<RelationshipEndMember>(dbExpression2, expression.Property.Name, out relationshipEndMember))
					{
						EdmType edmType = dbExpression2.ResultType.EdmType;
						throw new ArgumentException(Strings.Cqt_Copier_EndNotFound(expression.Property.Name, TypeHelpers.GetFullName(edmType.NamespaceName, edmType.Name)));
					}
					dbExpression = dbExpression2.Property(relationshipEndMember);
				}
				else if (Helper.IsNavigationProperty(expression.Property))
				{
					NavigationProperty navigationProperty;
					if (!DbExpressionRebinder.TryGetMember<NavigationProperty>(dbExpression2, expression.Property.Name, out navigationProperty))
					{
						EdmType edmType2 = dbExpression2.ResultType.EdmType;
						throw new ArgumentException(Strings.Cqt_Copier_NavPropertyNotFound(expression.Property.Name, TypeHelpers.GetFullName(edmType2.NamespaceName, edmType2.Name)));
					}
					dbExpression = dbExpression2.Property(navigationProperty);
				}
				else
				{
					EdmProperty edmProperty;
					if (!DbExpressionRebinder.TryGetMember<EdmProperty>(dbExpression2, expression.Property.Name, out edmProperty))
					{
						EdmType edmType3 = dbExpression2.ResultType.EdmType;
						throw new ArgumentException(Strings.Cqt_Copier_PropertyNotFound(expression.Property.Name, TypeHelpers.GetFullName(edmType3.NamespaceName, edmType3.Name)));
					}
					dbExpression = dbExpression2.Property(edmProperty);
				}
			}
			return dbExpression;
		}

		// Token: 0x0400028B RID: 651
		private readonly MetadataWorkspace _metadata;

		// Token: 0x0400028C RID: 652
		private readonly Perspective _perspective;
	}
}
