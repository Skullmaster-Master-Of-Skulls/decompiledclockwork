using System;
using System.ComponentModel;
using System.Data.Entity.ModelConfiguration.Configuration.Properties.Navigation;
using System.Data.Entity.ModelConfiguration.Utilities;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration.Configuration
{
	/// <summary>
	/// Configures a relationship that can support foreign key properties that are exposed in the object model.
	/// This configuration functionality is available via the Code First Fluent API, see <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	/// <typeparam name="TDependentEntityType"> The dependent entity type. </typeparam>
	// Token: 0x020007CD RID: 1997
	public class DependentNavigationPropertyConfiguration<TDependentEntityType> : ForeignKeyNavigationPropertyConfiguration where TDependentEntityType : class
	{
		// Token: 0x06005AA1 RID: 23201 RVA: 0x00186790 File Offset: 0x00184990
		internal DependentNavigationPropertyConfiguration(NavigationPropertyConfiguration navigationPropertyConfiguration)
			: base(navigationPropertyConfiguration)
		{
		}

		/// <summary>
		/// Configures the relationship to use foreign key property(s) that are exposed in the object model.
		/// If the foreign key property(s) are not exposed in the object model then use the Map method.
		/// </summary>
		/// <typeparam name="TKey"> The type of the key. </typeparam>
		/// <param name="foreignKeyExpression"> A lambda expression representing the property to be used as the foreign key. If the foreign key is made up of multiple properties then specify an anonymous type including the properties. When using multiple foreign key properties, the properties must be specified in the same order that the the primary key properties were configured for the principal entity type. </param>
		/// <returns> A configuration object that can be used to further configure the relationship. </returns>
		// Token: 0x06005AA2 RID: 23202 RVA: 0x001867A1 File Offset: 0x001849A1
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public CascadableNavigationPropertyConfiguration HasForeignKey<TKey>(Expression<Func<TDependentEntityType, TKey>> foreignKeyExpression)
		{
			Check.NotNull<Expression<Func<TDependentEntityType, TKey>>>(foreignKeyExpression, "foreignKeyExpression");
			base.NavigationPropertyConfiguration.Constraint = new ForeignKeyConstraintConfiguration(from p in foreignKeyExpression.GetSimplePropertyAccessList()
				select p.Single<PropertyInfo>());
			return this;
		}

		/// <inheritdoc />
		// Token: 0x06005AA3 RID: 23203 RVA: 0x001867D7 File Offset: 0x001849D7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06005AA4 RID: 23204 RVA: 0x001867DF File Offset: 0x001849DF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06005AA5 RID: 23205 RVA: 0x001867E8 File Offset: 0x001849E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06005AA6 RID: 23206 RVA: 0x001867F0 File Offset: 0x001849F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}
	}
}
