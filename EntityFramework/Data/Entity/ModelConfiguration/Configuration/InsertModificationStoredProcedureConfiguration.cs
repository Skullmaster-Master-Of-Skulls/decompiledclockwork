using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Spatial;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration.Configuration
{
	/// <summary>
	/// Allows configuration to be performed for a stored procedure that is used to insert entities.
	/// </summary>
	/// <typeparam name="TEntityType">The type of the entity that the stored procedure can be used to insert.</typeparam>
	// Token: 0x020002BC RID: 700
	public class InsertModificationStoredProcedureConfiguration<TEntityType> : ModificationStoredProcedureConfigurationBase where TEntityType : class
	{
		// Token: 0x06001896 RID: 6294 RVA: 0x0007A711 File Offset: 0x00078911
		internal InsertModificationStoredProcedureConfiguration()
		{
		}

		/// <summary> Configures the name of the stored procedure. </summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="procedureName"> The stored procedure name. </param>
		// Token: 0x06001897 RID: 6295 RVA: 0x0007A719 File Offset: 0x00078919
		public InsertModificationStoredProcedureConfiguration<TEntityType> HasName(string procedureName)
		{
			Check.NotEmpty(procedureName, "procedureName");
			base.Configuration.HasName(procedureName);
			return this;
		}

		/// <summary>Configures the name of the stored procedure.</summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="procedureName">The stored procedure name.</param>
		/// <param name="schemaName">The schema name.</param>
		// Token: 0x06001898 RID: 6296 RVA: 0x0007A734 File Offset: 0x00078934
		public InsertModificationStoredProcedureConfiguration<TEntityType> HasName(string procedureName, string schemaName)
		{
			Check.NotEmpty(procedureName, "procedureName");
			Check.NotEmpty(schemaName, "schemaName");
			base.Configuration.HasName(procedureName, schemaName);
			return this;
		}

		/// <summary>Configures a parameter for this stored procedure.</summary>
		/// <typeparam name="TProperty">The type of the property to configure.</typeparam>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the parameter for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="parameterName">The name of the parameter.</param>
		// Token: 0x06001899 RID: 6297 RVA: 0x0007A75C File Offset: 0x0007895C
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Parameter<TProperty>(Expression<Func<TEntityType, TProperty>> propertyExpression, string parameterName) where TProperty : struct
		{
			Check.NotNull<Expression<Func<TEntityType, TProperty>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(parameterName, "parameterName");
			base.Configuration.Parameter(propertyExpression.GetComplexPropertyAccess(), parameterName, null, false);
			return this;
		}

		/// <summary>Configures a parameter for this stored procedure.</summary>
		/// <typeparam name="TProperty">The type of the property to configure.</typeparam>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the parameter for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="parameterName">The name of the parameter.</param>
		// Token: 0x0600189A RID: 6298 RVA: 0x0007A78B File Offset: 0x0007898B
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Parameter<TProperty>(Expression<Func<TEntityType, TProperty?>> propertyExpression, string parameterName) where TProperty : struct
		{
			Check.NotNull<Expression<Func<TEntityType, TProperty?>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(parameterName, "parameterName");
			base.Configuration.Parameter(propertyExpression.GetComplexPropertyAccess(), parameterName, null, false);
			return this;
		}

		/// <summary>Configures a parameter for this stored procedure.</summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the parameter for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="parameterName">The name of the parameter.</param>
		// Token: 0x0600189B RID: 6299 RVA: 0x0007A7BA File Offset: 0x000789BA
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Parameter(Expression<Func<TEntityType, string>> propertyExpression, string parameterName)
		{
			Check.NotNull<Expression<Func<TEntityType, string>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(parameterName, "parameterName");
			base.Configuration.Parameter(propertyExpression.GetComplexPropertyAccess(), parameterName, null, false);
			return this;
		}

		/// <summary>Configures a parameter for this stored procedure.</summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the parameter for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="parameterName">The name of the parameter.</param>
		// Token: 0x0600189C RID: 6300 RVA: 0x0007A7E9 File Offset: 0x000789E9
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Parameter(Expression<Func<TEntityType, byte[]>> propertyExpression, string parameterName)
		{
			Check.NotNull<Expression<Func<TEntityType, byte[]>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(parameterName, "parameterName");
			base.Configuration.Parameter(propertyExpression.GetComplexPropertyAccess(), parameterName, null, false);
			return this;
		}

		/// <summary>Configures a parameter for this stored procedure.</summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the parameter for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="parameterName">The name of the parameter.</param>
		// Token: 0x0600189D RID: 6301 RVA: 0x0007A818 File Offset: 0x00078A18
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Parameter(Expression<Func<TEntityType, DbGeography>> propertyExpression, string parameterName)
		{
			Check.NotNull<Expression<Func<TEntityType, DbGeography>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(parameterName, "parameterName");
			base.Configuration.Parameter(propertyExpression.GetComplexPropertyAccess(), parameterName, null, false);
			return this;
		}

		/// <summary>Configures a parameter for this stored procedure.</summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the parameter for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="parameterName">The name of the parameter.</param>
		// Token: 0x0600189E RID: 6302 RVA: 0x0007A847 File Offset: 0x00078A47
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Parameter(Expression<Func<TEntityType, DbGeometry>> propertyExpression, string parameterName)
		{
			Check.NotNull<Expression<Func<TEntityType, DbGeometry>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(parameterName, "parameterName");
			base.Configuration.Parameter(propertyExpression.GetComplexPropertyAccess(), parameterName, null, false);
			return this;
		}

		/// <summary>
		/// Configures a column of the result for this stored procedure to map to a property.
		/// This is used for database generated columns.
		/// </summary>
		/// <typeparam name="TProperty">The type of the property to configure.</typeparam>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the result for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="columnName">The name of the result column.</param>
		// Token: 0x0600189F RID: 6303 RVA: 0x0007A876 File Offset: 0x00078A76
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Result<TProperty>(Expression<Func<TEntityType, TProperty>> propertyExpression, string columnName) where TProperty : struct
		{
			Check.NotNull<Expression<Func<TEntityType, TProperty>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(columnName, "columnName");
			base.Configuration.Result(propertyExpression.GetSimplePropertyAccess(), columnName);
			return this;
		}

		/// <summary>
		/// Configures a column of the result for this stored procedure to map to a property.
		/// This is used for database generated columns.
		/// </summary>
		/// <typeparam name="TProperty">The type of the property to configure.</typeparam>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the result for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="columnName">The name of the result column.</param>
		// Token: 0x060018A0 RID: 6304 RVA: 0x0007A8A3 File Offset: 0x00078AA3
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Result<TProperty>(Expression<Func<TEntityType, TProperty?>> propertyExpression, string columnName) where TProperty : struct
		{
			Check.NotNull<Expression<Func<TEntityType, TProperty?>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(columnName, "columnName");
			base.Configuration.Result(propertyExpression.GetSimplePropertyAccess(), columnName);
			return this;
		}

		/// <summary>
		/// Configures a column of the result for this stored procedure to map to a property.
		/// This is used for database generated columns.
		/// </summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the result for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="columnName">The name of the result column.</param>
		// Token: 0x060018A1 RID: 6305 RVA: 0x0007A8D0 File Offset: 0x00078AD0
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Result(Expression<Func<TEntityType, string>> propertyExpression, string columnName)
		{
			Check.NotNull<Expression<Func<TEntityType, string>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(columnName, "columnName");
			base.Configuration.Result(propertyExpression.GetSimplePropertyAccess(), columnName);
			return this;
		}

		/// <summary>
		/// Configures a column of the result for this stored procedure to map to a property.
		/// This is used for database generated columns.
		/// </summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the result for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="columnName">The name of the result column.</param>
		// Token: 0x060018A2 RID: 6306 RVA: 0x0007A8FD File Offset: 0x00078AFD
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Result(Expression<Func<TEntityType, byte[]>> propertyExpression, string columnName)
		{
			Check.NotNull<Expression<Func<TEntityType, byte[]>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(columnName, "columnName");
			base.Configuration.Result(propertyExpression.GetSimplePropertyAccess(), columnName);
			return this;
		}

		/// <summary>
		/// Configures a column of the result for this stored procedure to map to a property.
		/// This is used for database generated columns.
		/// </summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the result for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="columnName">The name of the result column.</param>
		// Token: 0x060018A3 RID: 6307 RVA: 0x0007A92A File Offset: 0x00078B2A
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Result(Expression<Func<TEntityType, DbGeography>> propertyExpression, string columnName)
		{
			Check.NotNull<Expression<Func<TEntityType, DbGeography>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(columnName, "columnName");
			base.Configuration.Result(propertyExpression.GetSimplePropertyAccess(), columnName);
			return this;
		}

		/// <summary>
		/// Configures a column of the result for this stored procedure to map to a property.
		/// This is used for database generated columns.
		/// </summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="propertyExpression"> A lambda expression representing the property to configure the result for. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="columnName">The name of the result column.</param>
		// Token: 0x060018A4 RID: 6308 RVA: 0x0007A957 File Offset: 0x00078B57
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Result(Expression<Func<TEntityType, DbGeometry>> propertyExpression, string columnName)
		{
			Check.NotNull<Expression<Func<TEntityType, DbGeometry>>>(propertyExpression, "propertyExpression");
			Check.NotEmpty(columnName, "columnName");
			base.Configuration.Result(propertyExpression.GetSimplePropertyAccess(), columnName);
			return this;
		}

		/// <summary>Configures parameters for a relationship where the foreign key property is not included in the class.</summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="navigationPropertyExpression"> A lambda expression representing the navigation property for the relationship. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="associationModificationStoredProcedureConfigurationAction">A lambda expression that performs the configuration.</param>
		/// <typeparam name="TPrincipalEntityType">The type of the principal entity in the relationship.</typeparam>
		// Token: 0x060018A5 RID: 6309 RVA: 0x0007A984 File Offset: 0x00078B84
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Navigation<TPrincipalEntityType>(Expression<Func<TPrincipalEntityType, TEntityType>> navigationPropertyExpression, Action<AssociationModificationStoredProcedureConfiguration<TPrincipalEntityType>> associationModificationStoredProcedureConfigurationAction) where TPrincipalEntityType : class
		{
			Check.NotNull<Expression<Func<TPrincipalEntityType, TEntityType>>>(navigationPropertyExpression, "navigationPropertyExpression");
			Check.NotNull<Action<AssociationModificationStoredProcedureConfiguration<TPrincipalEntityType>>>(associationModificationStoredProcedureConfigurationAction, "associationModificationStoredProcedureConfigurationAction");
			AssociationModificationStoredProcedureConfiguration<TPrincipalEntityType> associationModificationStoredProcedureConfiguration = new AssociationModificationStoredProcedureConfiguration<TPrincipalEntityType>(navigationPropertyExpression.GetSimplePropertyAccess().Single<PropertyInfo>(), base.Configuration);
			associationModificationStoredProcedureConfigurationAction(associationModificationStoredProcedureConfiguration);
			return this;
		}

		/// <summary>Configures parameters for a relationship where the foreign key property is not included in the class.</summary>
		/// <returns> The same configuration instance so that multiple calls can be chained. </returns>
		/// <param name="navigationPropertyExpression"> A lambda expression representing the navigation property for the relationship. C#: t =&gt; t.MyProperty VB.Net: Function(t) t.MyProperty </param>
		/// <param name="associationModificationStoredProcedureConfigurationAction">A lambda expression that performs the configuration.</param>
		/// <typeparam name="TPrincipalEntityType">The type of the principal entity in the relationship.</typeparam>
		// Token: 0x060018A6 RID: 6310 RVA: 0x0007A9C8 File Offset: 0x00078BC8
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public InsertModificationStoredProcedureConfiguration<TEntityType> Navigation<TPrincipalEntityType>(Expression<Func<TPrincipalEntityType, ICollection<TEntityType>>> navigationPropertyExpression, Action<AssociationModificationStoredProcedureConfiguration<TPrincipalEntityType>> associationModificationStoredProcedureConfigurationAction) where TPrincipalEntityType : class
		{
			Check.NotNull<Expression<Func<TPrincipalEntityType, ICollection<TEntityType>>>>(navigationPropertyExpression, "navigationPropertyExpression");
			Check.NotNull<Action<AssociationModificationStoredProcedureConfiguration<TPrincipalEntityType>>>(associationModificationStoredProcedureConfigurationAction, "associationModificationStoredProcedureConfigurationAction");
			AssociationModificationStoredProcedureConfiguration<TPrincipalEntityType> associationModificationStoredProcedureConfiguration = new AssociationModificationStoredProcedureConfiguration<TPrincipalEntityType>(navigationPropertyExpression.GetSimplePropertyAccess().Single<PropertyInfo>(), base.Configuration);
			associationModificationStoredProcedureConfigurationAction(associationModificationStoredProcedureConfiguration);
			return this;
		}

		/// <inheritdoc />
		// Token: 0x060018A7 RID: 6311 RVA: 0x0007AA0C File Offset: 0x00078C0C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x060018A8 RID: 6312 RVA: 0x0007AA14 File Offset: 0x00078C14
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x060018A9 RID: 6313 RVA: 0x0007AA1D File Offset: 0x00078C1D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x060018AA RID: 6314 RVA: 0x0007AA25 File Offset: 0x00078C25
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}
	}
}
