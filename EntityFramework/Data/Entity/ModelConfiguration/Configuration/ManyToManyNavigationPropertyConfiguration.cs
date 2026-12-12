using System;
using System.ComponentModel;
using System.Data.Entity.ModelConfiguration.Configuration.Properties.Navigation;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.ModelConfiguration.Configuration
{
	/// <summary>
	/// Configures a many:many relationship.
	/// This configuration functionality is available via the Code First Fluent API, see <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	/// <typeparam name="TEntityType">The type of the parent entity of the navigation property specified in the HasMany call.</typeparam>
	/// <typeparam name="TTargetEntityType">The type of the parent entity of the navigation property specified in the WithMany call.</typeparam>
	// Token: 0x020007D0 RID: 2000
	public class ManyToManyNavigationPropertyConfiguration<TEntityType, TTargetEntityType> where TEntityType : class where TTargetEntityType : class
	{
		// Token: 0x06005AD4 RID: 23252 RVA: 0x00187519 File Offset: 0x00185719
		internal ManyToManyNavigationPropertyConfiguration(NavigationPropertyConfiguration navigationPropertyConfiguration)
		{
			this._navigationPropertyConfiguration = navigationPropertyConfiguration;
		}

		/// <summary>
		/// Configures the foreign key column(s) and table used to store the relationship.
		/// </summary>
		/// <param name="configurationAction"> Action that configures the foreign key column(s) and table. </param>
		/// <returns>The same <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.ManyToManyNavigationPropertyConfiguration`2" /> instance so that multiple calls can be chained.</returns>
		// Token: 0x06005AD5 RID: 23253 RVA: 0x00187528 File Offset: 0x00185728
		public ManyToManyNavigationPropertyConfiguration<TEntityType, TTargetEntityType> Map(Action<ManyToManyAssociationMappingConfiguration> configurationAction)
		{
			Check.NotNull<Action<ManyToManyAssociationMappingConfiguration>>(configurationAction, "configurationAction");
			ManyToManyAssociationMappingConfiguration manyToManyAssociationMappingConfiguration = new ManyToManyAssociationMappingConfiguration();
			configurationAction(manyToManyAssociationMappingConfiguration);
			this._navigationPropertyConfiguration.AssociationMappingConfiguration = manyToManyAssociationMappingConfiguration;
			return this;
		}

		/// <summary>
		/// Configures stored procedures to be used for modifying this relationship.
		/// The default conventions for procedure and parameter names will be used.
		/// </summary>
		/// <returns>The same <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.ManyToManyNavigationPropertyConfiguration`2" /> instance so that multiple calls can be chained.</returns>
		// Token: 0x06005AD6 RID: 23254 RVA: 0x0018755B File Offset: 0x0018575B
		public ManyToManyNavigationPropertyConfiguration<TEntityType, TTargetEntityType> MapToStoredProcedures()
		{
			if (this._navigationPropertyConfiguration.ModificationStoredProceduresConfiguration == null)
			{
				this._navigationPropertyConfiguration.ModificationStoredProceduresConfiguration = new ModificationStoredProceduresConfiguration();
			}
			return this;
		}

		/// <summary> 
		/// Configures stored procedures to be used for modifying this relationship. 
		/// </summary>
		/// <param name="modificationStoredProcedureMappingConfigurationAction">
		/// Configuration to override the default conventions for procedure and parameter names.
		/// </param>
		/// <returns>The same <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.ManyToManyNavigationPropertyConfiguration`2" /> instance so that multiple calls can be chained.</returns>
		// Token: 0x06005AD7 RID: 23255 RVA: 0x0018757C File Offset: 0x0018577C
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public ManyToManyNavigationPropertyConfiguration<TEntityType, TTargetEntityType> MapToStoredProcedures(Action<ManyToManyModificationStoredProceduresConfiguration<TEntityType, TTargetEntityType>> modificationStoredProcedureMappingConfigurationAction)
		{
			Check.NotNull<Action<ManyToManyModificationStoredProceduresConfiguration<TEntityType, TTargetEntityType>>>(modificationStoredProcedureMappingConfigurationAction, "modificationStoredProcedureMappingConfigurationAction");
			ManyToManyModificationStoredProceduresConfiguration<TEntityType, TTargetEntityType> manyToManyModificationStoredProceduresConfiguration = new ManyToManyModificationStoredProceduresConfiguration<TEntityType, TTargetEntityType>();
			modificationStoredProcedureMappingConfigurationAction(manyToManyModificationStoredProceduresConfiguration);
			if (this._navigationPropertyConfiguration.ModificationStoredProceduresConfiguration == null)
			{
				this._navigationPropertyConfiguration.ModificationStoredProceduresConfiguration = manyToManyModificationStoredProceduresConfiguration.Configuration;
			}
			else
			{
				this._navigationPropertyConfiguration.ModificationStoredProceduresConfiguration.Merge(manyToManyModificationStoredProceduresConfiguration.Configuration, true);
			}
			return this;
		}

		/// <inheritdoc />
		// Token: 0x06005AD8 RID: 23256 RVA: 0x001875DA File Offset: 0x001857DA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06005AD9 RID: 23257 RVA: 0x001875E2 File Offset: 0x001857E2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06005ADA RID: 23258 RVA: 0x001875EB File Offset: 0x001857EB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06005ADB RID: 23259 RVA: 0x001875F3 File Offset: 0x001857F3
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04002435 RID: 9269
		private readonly NavigationPropertyConfiguration _navigationPropertyConfiguration;
	}
}
