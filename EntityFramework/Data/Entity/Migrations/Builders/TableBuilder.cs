using System;
using System.ComponentModel;
using System.Data.Entity.Migrations.Model;
using System.Data.Entity.ModelConfiguration.Utilities;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Data.Entity.Migrations.Builders
{
	/// <summary>
	/// Helper class that is used to further configure a table being created from a CreateTable call on
	/// <see cref="T:System.Data.Entity.Migrations.DbMigration" />
	/// .
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	/// <typeparam name="TColumns">The type that represents the table's columns.</typeparam>
	// Token: 0x020006CB RID: 1739
	public class TableBuilder<TColumns>
	{
		/// <summary>
		/// Initializes a new instance of the TableBuilder class.
		/// </summary>
		/// <param name="createTableOperation"> The table creation operation to be further configured. </param>
		/// <param name="migration"> The migration the table is created in. </param>
		// Token: 0x0600450B RID: 17675 RVA: 0x0014587D File Offset: 0x00143A7D
		public TableBuilder(CreateTableOperation createTableOperation, DbMigration migration)
		{
			Check.NotNull<CreateTableOperation>(createTableOperation, "createTableOperation");
			this._createTableOperation = createTableOperation;
			this._migration = migration;
		}

		/// <summary>
		/// Specifies a primary key for the table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="keyExpression"> A lambda expression representing the property to be used as the primary key. C#: t =&gt; t.Id VB.Net: Function(t) t.Id If the primary key is made up of multiple properties then specify an anonymous type including the properties. C#: t =&gt; new { t.Id1, t.Id2 } VB.Net: Function(t) New With { t.Id1, t.Id2 } </param>
		/// <param name="name"> The name of the primary key. If null is supplied, a default name will be generated. </param>
		/// <param name="clustered"> A value indicating whether or not this is a clustered primary key. </param>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		/// <returns> Itself, so that multiple calls can be chained. </returns>
		// Token: 0x0600450C RID: 17676 RVA: 0x00145918 File Offset: 0x00143B18
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public TableBuilder<TColumns> PrimaryKey(Expression<Func<TColumns, object>> keyExpression, string name = null, bool clustered = true, object anonymousArguments = null)
		{
			Check.NotNull<Expression<Func<TColumns, object>>>(keyExpression, "keyExpression");
			AddPrimaryKeyOperation addPrimaryKeyOperation = new AddPrimaryKeyOperation(anonymousArguments)
			{
				Name = name,
				IsClustered = clustered
			};
			(from p in keyExpression.GetSimplePropertyAccessList()
				select this._createTableOperation.Columns.Single<ColumnModel>((ColumnModel c) => c.ApiPropertyInfo == p.Single<PropertyInfo>())).Each<ColumnModel>(delegate(ColumnModel c)
			{
				addPrimaryKeyOperation.Columns.Add(c.Name);
			});
			this._createTableOperation.PrimaryKey = addPrimaryKeyOperation;
			return this;
		}

		/// <summary>
		/// Specifies an index to be created on the table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="indexExpression"> A lambda expression representing the property to be indexed. C#: t =&gt; t.PropertyOne VB.Net: Function(t) t.PropertyOne If multiple properties are to be indexed then specify an anonymous type including the properties. C#: t =&gt; new { t.PropertyOne, t.PropertyTwo } VB.Net: Function(t) New With { t.PropertyOne, t.PropertyTwo } </param>
		/// <param name="name"> The name of the index. </param>
		/// <param name="unique"> A value indicating whether or not this is a unique index. </param>
		/// <param name="clustered"> A value indicating whether or not this is a clustered index. </param>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		/// <returns> Itself, so that multiple calls can be chained. </returns>
		// Token: 0x0600450D RID: 17677 RVA: 0x00145A10 File Offset: 0x00143C10
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public TableBuilder<TColumns> Index(Expression<Func<TColumns, object>> indexExpression, string name = null, bool unique = false, bool clustered = false, object anonymousArguments = null)
		{
			Check.NotNull<Expression<Func<TColumns, object>>>(indexExpression, "indexExpression");
			CreateIndexOperation createIndexOperation = new CreateIndexOperation(anonymousArguments)
			{
				Name = name,
				Table = this._createTableOperation.Name,
				IsUnique = unique,
				IsClustered = clustered
			};
			(from p in indexExpression.GetSimplePropertyAccessList()
				select this._createTableOperation.Columns.Single<ColumnModel>((ColumnModel c) => c.ApiPropertyInfo == p.Single<PropertyInfo>())).Each<ColumnModel>(delegate(ColumnModel c)
			{
				createIndexOperation.Columns.Add(c.Name);
			});
			this._migration.AddOperation(createIndexOperation);
			return this;
		}

		/// <summary>
		/// Specifies a foreign key constraint to be created on the table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="principalTable"> Name of the table that the foreign key constraint targets. </param>
		/// <param name="dependentKeyExpression"> A lambda expression representing the properties of the foreign key. C#: t =&gt; t.PropertyOne VB.Net: Function(t) t.PropertyOne If multiple properties make up the foreign key then specify an anonymous type including the properties. C#: t =&gt; new { t.PropertyOne, t.PropertyTwo } VB.Net: Function(t) New With { t.PropertyOne, t.PropertyTwo } </param>
		/// <param name="cascadeDelete"> A value indicating whether or not cascade delete should be configured on the foreign key constraint. </param>
		/// <param name="name"> The name of this foreign key constraint. If no name is supplied, a default name will be calculated. </param>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		/// <returns> Itself, so that multiple calls can be chained. </returns>
		// Token: 0x0600450E RID: 17678 RVA: 0x00145B20 File Offset: 0x00143D20
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public TableBuilder<TColumns> ForeignKey(string principalTable, Expression<Func<TColumns, object>> dependentKeyExpression, bool cascadeDelete = false, string name = null, object anonymousArguments = null)
		{
			Check.NotEmpty(principalTable, "principalTable");
			Check.NotNull<Expression<Func<TColumns, object>>>(dependentKeyExpression, "dependentKeyExpression");
			AddForeignKeyOperation addForeignKeyOperation = new AddForeignKeyOperation(anonymousArguments)
			{
				Name = name,
				PrincipalTable = principalTable,
				DependentTable = this._createTableOperation.Name,
				CascadeDelete = cascadeDelete
			};
			(from p in dependentKeyExpression.GetSimplePropertyAccessList()
				select this._createTableOperation.Columns.Single<ColumnModel>((ColumnModel c) => c.ApiPropertyInfo == p.Single<PropertyInfo>())).Each<ColumnModel>(delegate(ColumnModel c)
			{
				addForeignKeyOperation.DependentColumns.Add(c.Name);
			});
			this._migration.AddOperation(addForeignKeyOperation);
			return this;
		}

		/// <inheritdoc />
		// Token: 0x0600450F RID: 17679 RVA: 0x00145BC2 File Offset: 0x00143DC2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06004510 RID: 17680 RVA: 0x00145BCA File Offset: 0x00143DCA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06004511 RID: 17681 RVA: 0x00145BD3 File Offset: 0x00143DD3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06004512 RID: 17682 RVA: 0x00145BDB File Offset: 0x00143DDB
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		/// <summary>
		/// Creates a shallow copy of the current <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>A shallow copy of the current <see cref="T:System.Object" />.</returns>
		// Token: 0x06004513 RID: 17683 RVA: 0x00145BE3 File Offset: 0x00143DE3
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected new object MemberwiseClone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x04001965 RID: 6501
		private readonly CreateTableOperation _createTableOperation;

		// Token: 0x04001966 RID: 6502
		private readonly DbMigration _migration;
	}
}
