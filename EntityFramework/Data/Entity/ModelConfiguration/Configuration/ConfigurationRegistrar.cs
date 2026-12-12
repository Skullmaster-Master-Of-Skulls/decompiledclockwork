using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.ModelConfiguration.Configuration.Types;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration.Configuration
{
	/// <summary>
	/// Allows derived configuration classes for entities and complex types to be registered with a
	/// <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	/// <remarks>
	/// Derived configuration classes are created by deriving from <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.Types.EntityTypeConfiguration" />
	/// or <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.Types.ComplexTypeConfiguration" /> and using a type to be included in the model as the generic
	/// parameter.
	/// Configuration can be performed without creating derived configuration classes via the Entity and ComplexType
	/// methods on <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </remarks>
	// Token: 0x020007AA RID: 1962
	public class ConfigurationRegistrar
	{
		// Token: 0x06005887 RID: 22663 RVA: 0x0017C48B File Offset: 0x0017A68B
		internal ConfigurationRegistrar(ModelConfiguration modelConfiguration)
		{
			this._modelConfiguration = modelConfiguration;
		}

		/// <summary>
		/// Discovers all types that inherit from <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.Types.EntityTypeConfiguration" /> or
		/// <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.Types.ComplexTypeConfiguration" /> in the given assembly and adds an instance
		/// of each discovered type to this registrar.
		/// </summary>
		/// <remarks>
		/// Note that only types that are abstract or generic type definitions are skipped. Every
		/// type that is discovered and added must provide a parameterless constructor.
		/// </remarks>
		/// <param name="assembly">The assembly containing model configurations to add.</param>
		/// <returns>The same ConfigurationRegistrar instance so that multiple calls can be chained.</returns>
		// Token: 0x06005888 RID: 22664 RVA: 0x0017C49A File Offset: 0x0017A69A
		public virtual ConfigurationRegistrar AddFromAssembly(Assembly assembly)
		{
			Check.NotNull<Assembly>(assembly, "assembly");
			new ConfigurationTypesFinder().AddConfigurationTypesToModel(assembly.GetAccessibleTypes(), this._modelConfiguration);
			return this;
		}

		/// <summary>
		/// Adds an <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.Types.EntityTypeConfiguration" /> to the <see cref="T:System.Data.Entity.DbModelBuilder" />.
		/// Only one <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.Types.EntityTypeConfiguration" /> can be added for each type in a model.
		/// </summary>
		/// <typeparam name="TEntityType"> The entity type being configured. </typeparam>
		/// <param name="entityTypeConfiguration"> The entity type configuration to be added. </param>
		/// <returns> The same ConfigurationRegistrar instance so that multiple calls can be chained. </returns>
		// Token: 0x06005889 RID: 22665 RVA: 0x0017C4BF File Offset: 0x0017A6BF
		public virtual ConfigurationRegistrar Add<TEntityType>(EntityTypeConfiguration<TEntityType> entityTypeConfiguration) where TEntityType : class
		{
			Check.NotNull<EntityTypeConfiguration<TEntityType>>(entityTypeConfiguration, "entityTypeConfiguration");
			this._modelConfiguration.Add((EntityTypeConfiguration)entityTypeConfiguration.Configuration);
			return this;
		}

		/// <summary>
		/// Adds an <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.Types.ComplexTypeConfiguration" /> to the <see cref="T:System.Data.Entity.DbModelBuilder" />.
		/// Only one <see cref="T:System.Data.Entity.ModelConfiguration.Configuration.Types.ComplexTypeConfiguration" /> can be added for each type in a model.
		/// </summary>
		/// <typeparam name="TComplexType"> The complex type being configured. </typeparam>
		/// <param name="complexTypeConfiguration"> The complex type configuration to be added </param>
		/// <returns> The same ConfigurationRegistrar instance so that multiple calls can be chained. </returns>
		// Token: 0x0600588A RID: 22666 RVA: 0x0017C4E4 File Offset: 0x0017A6E4
		public virtual ConfigurationRegistrar Add<TComplexType>(ComplexTypeConfiguration<TComplexType> complexTypeConfiguration) where TComplexType : class
		{
			Check.NotNull<ComplexTypeConfiguration<TComplexType>>(complexTypeConfiguration, "complexTypeConfiguration");
			this._modelConfiguration.Add((ComplexTypeConfiguration)complexTypeConfiguration.Configuration);
			return this;
		}

		// Token: 0x0600588B RID: 22667 RVA: 0x0017C509 File Offset: 0x0017A709
		internal virtual IEnumerable<Type> GetConfiguredTypes()
		{
			return this._modelConfiguration.ConfiguredTypes.ToList<Type>();
		}

		/// <inheritdoc />
		// Token: 0x0600588C RID: 22668 RVA: 0x0017C51B File Offset: 0x0017A71B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x0600588D RID: 22669 RVA: 0x0017C523 File Offset: 0x0017A723
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x0600588E RID: 22670 RVA: 0x0017C52C File Offset: 0x0017A72C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x0600588F RID: 22671 RVA: 0x0017C534 File Offset: 0x0017A734
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04002382 RID: 9090
		private readonly ModelConfiguration _modelConfiguration;
	}
}
