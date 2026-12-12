using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.Migrations.Builders;
using System.Data.Entity.Migrations.Edm;
using System.Data.Entity.Migrations.Infrastructure;
using System.Data.Entity.Migrations.Model;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;

namespace System.Data.Entity.Migrations
{
	/// <summary>
	/// Base class for code-based migrations.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x020006CC RID: 1740
	public abstract class DbMigration : IDbMigration
	{
		/// <summary>
		/// Operations to be performed during the upgrade process.
		/// </summary>
		// Token: 0x06004517 RID: 17687
		public abstract void Up();

		/// <summary>
		/// Operations to be performed during the downgrade process.
		/// </summary>
		// Token: 0x06004518 RID: 17688 RVA: 0x00145BEB File Offset: 0x00143DEB
		public virtual void Down()
		{
		}

		/// <summary>
		/// Adds an operation to create a new stored procedure.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the stored procedure. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="body">The body of the stored procedure.</param>
		/// <param name="anonymousArguments">
		/// The additional arguments that may be processed by providers. Use anonymous type syntax
		/// to specify arguments. For example, 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004519 RID: 17689 RVA: 0x00145C53 File Offset: 0x00143E53
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public void CreateStoredProcedure(string name, string body, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.CreateStoredProcedure<object>(name, (ParameterBuilder _) => new { }, body, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to create a new stored procedure.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the stored procedure. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="parametersAction">The action that specifies the parameters of the stored procedure.</param>
		/// <param name="body">The body of the stored procedure.</param>
		/// <param name="anonymousArguments">
		/// The additional arguments that may be processed by providers. Use anonymous type syntax
		/// to specify arguments. For example, 'new { SampleArgument = "MyValue" }'.
		/// </param>
		/// <typeparam name="TParameters">
		/// The parameters in this create stored procedure operation. You do not need to specify this
		/// type, it will be inferred from the <paramref name="parametersAction" /> parameter you supply.
		/// </typeparam>
		// Token: 0x0600451A RID: 17690 RVA: 0x00145CE4 File Offset: 0x00143EE4
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public void CreateStoredProcedure<TParameters>(string name, Func<ParameterBuilder, TParameters> parametersAction, string body, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			Check.NotNull<Func<ParameterBuilder, TParameters>>(parametersAction, "parametersAction");
			CreateProcedureOperation createProcedureOperation = new CreateProcedureOperation(name, body, anonymousArguments);
			this.AddOperation(createProcedureOperation);
			TParameters parameters = parametersAction(new ParameterBuilder());
			parameters.GetType().GetNonIndexerProperties().Each<PropertyInfo>(delegate(PropertyInfo p, int i)
			{
				ParameterModel parameterModel = p.GetValue(parameters, null) as ParameterModel;
				if (parameterModel != null)
				{
					if (string.IsNullOrWhiteSpace(parameterModel.Name))
					{
						parameterModel.Name = p.Name;
					}
					createProcedureOperation.Parameters.Add(parameterModel);
				}
			});
		}

		/// <summary>
		/// Adds an operation to alter a stored procedure.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the stored procedure. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="body">The body of the stored procedure.</param>
		/// <param name="anonymousArguments">
		/// The additional arguments that may be processed by providers. Use anonymous type syntax
		/// to specify arguments. For example, 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600451B RID: 17691 RVA: 0x00145D69 File Offset: 0x00143F69
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public void AlterStoredProcedure(string name, string body, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.AlterStoredProcedure<object>(name, (ParameterBuilder _) => new { }, body, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to alter a stored procedure.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <typeparam name="TParameters">
		/// The parameters in this alter stored procedure operation. You do not need to specify this
		/// type, it will be inferred from the <paramref name="parametersAction" /> parameter you supply.
		/// </typeparam>
		/// <param name="name">
		/// The name of the stored procedure. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="parametersAction">The action that specifies the parameters of the stored procedure.</param>
		/// <param name="body">The body of the stored procedure.</param>
		/// <param name="anonymousArguments">
		/// The additional arguments that may be processed by providers. Use anonymous type syntax
		/// to specify arguments. For example, 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600451C RID: 17692 RVA: 0x00145DFC File Offset: 0x00143FFC
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public void AlterStoredProcedure<TParameters>(string name, Func<ParameterBuilder, TParameters> parametersAction, string body, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			Check.NotNull<Func<ParameterBuilder, TParameters>>(parametersAction, "parametersAction");
			AlterProcedureOperation alterProcedureOperation = new AlterProcedureOperation(name, body, anonymousArguments);
			this.AddOperation(alterProcedureOperation);
			TParameters parameters = parametersAction(new ParameterBuilder());
			parameters.GetType().GetNonIndexerProperties().Each<PropertyInfo>(delegate(PropertyInfo p, int i)
			{
				ParameterModel parameterModel = p.GetValue(parameters, null) as ParameterModel;
				if (parameterModel != null)
				{
					if (string.IsNullOrWhiteSpace(parameterModel.Name))
					{
						parameterModel.Name = p.Name;
					}
					alterProcedureOperation.Parameters.Add(parameterModel);
				}
			});
		}

		/// <summary>
		/// Adds an operation to drop an existing stored procedure with the specified name.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the procedure to drop. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="anonymousArguments">
		/// The additional arguments that may be processed by providers. Use anonymous type syntax
		/// to specify arguments. For example, 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600451D RID: 17693 RVA: 0x00145E7A File Offset: 0x0014407A
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public void DropStoredProcedure(string name, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.AddOperation(new DropProcedureOperation(name, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to create a new table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <typeparam name="TColumns">
		/// The columns in this create table operation. You do not need to specify this type, it will
		/// be inferred from the columnsAction parameter you supply.
		/// </typeparam>
		/// <param name="name"> The name of the table. Schema name is optional, if no schema is specified then dbo is assumed. </param>
		/// <param name="columnsAction">
		/// An action that specifies the columns to be included in the table. i.e. t =&gt; new { Id =
		/// t.Int(identity: true), Name = t.String() }
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		/// <returns> An object that allows further configuration of the table creation operation. </returns>
		// Token: 0x0600451E RID: 17694 RVA: 0x00145E95 File Offset: 0x00144095
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal TableBuilder<TColumns> CreateTable<TColumns>(string name, Func<ColumnBuilder, TColumns> columnsAction, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			Check.NotNull<Func<ColumnBuilder, TColumns>>(columnsAction, "columnsAction");
			return this.CreateTable<TColumns>(name, columnsAction, null, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to create a new table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <typeparam name="TColumns">
		/// The columns in this create table operation. You do not need to specify this type, it will
		/// be inferred from the columnsAction parameter you supply.
		/// </typeparam>
		/// <param name="name"> The name of the table. Schema name is optional, if no schema is specified then dbo is assumed. </param>
		/// <param name="columnsAction">
		/// An action that specifies the columns to be included in the table. i.e. t =&gt; new { Id =
		/// t.Int(identity: true), Name = t.String() }
		/// </param>
		/// <param name="annotations">Custom annotations that exist on the table to be created. May be null or empty.</param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		/// <returns> An object that allows further configuration of the table creation operation. </returns>
		// Token: 0x0600451F RID: 17695 RVA: 0x00145EBC File Offset: 0x001440BC
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal TableBuilder<TColumns> CreateTable<TColumns>(string name, Func<ColumnBuilder, TColumns> columnsAction, IDictionary<string, object> annotations, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			Check.NotNull<Func<ColumnBuilder, TColumns>>(columnsAction, "columnsAction");
			CreateTableOperation createTableOperation = new CreateTableOperation(name, annotations, anonymousArguments);
			this.AddOperation(createTableOperation);
			DbMigration.AddColumns<TColumns>(columnsAction(new ColumnBuilder()), createTableOperation.Columns);
			return new TableBuilder<TColumns>(createTableOperation, this);
		}

		/// <summary>
		/// Adds an operation to handle changes in the annotations defined on tables.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <typeparam name="TColumns">
		/// The columns in this operation. You do not need to specify this type, it will
		/// be inferred from the columnsAction parameter you supply.
		/// </typeparam>
		/// <param name="name"> The name of the table. Schema name is optional, if no schema is specified then dbo is assumed. </param>
		/// <param name="columnsAction">
		/// An action that specifies the columns to be included in the table. i.e. t =&gt; new { Id =
		/// t.Int(identity: true), Name = t.String() }
		/// </param>
		/// <param name="annotations">The custom annotations on the table that have changed.</param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004520 RID: 17696 RVA: 0x00145F10 File Offset: 0x00144110
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void AlterTableAnnotations<TColumns>(string name, Func<ColumnBuilder, TColumns> columnsAction, IDictionary<string, AnnotationValues> annotations, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			Check.NotNull<Func<ColumnBuilder, TColumns>>(columnsAction, "columnsAction");
			AlterTableOperation alterTableOperation = new AlterTableOperation(name, annotations, anonymousArguments);
			DbMigration.AddColumns<TColumns>(columnsAction(new ColumnBuilder()), alterTableOperation.Columns);
			this.AddOperation(alterTableOperation);
		}

		// Token: 0x06004521 RID: 17697 RVA: 0x00145FB8 File Offset: 0x001441B8
		private static void AddColumns<TColumns>(TColumns columns, ICollection<ColumnModel> columnModels)
		{
			columns.GetType().GetNonIndexerProperties().Each<PropertyInfo>(delegate(PropertyInfo p, int i)
			{
				ColumnModel columnModel = p.GetValue(columns, null) as ColumnModel;
				if (columnModel != null)
				{
					columnModel.ApiPropertyInfo = p;
					if (string.IsNullOrWhiteSpace(columnModel.Name))
					{
						columnModel.Name = p.Name;
					}
					columnModels.Add(columnModel);
				}
			});
		}

		/// <summary>
		/// Adds an operation to create a new foreign key constraint.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="dependentTable">
		/// The table that contains the foreign key column. Schema name is optional, if no schema is
		/// specified then dbo is assumed.
		/// </param>
		/// <param name="dependentColumn"> The foreign key column. </param>
		/// <param name="principalTable">
		/// The table that contains the column this foreign key references. Schema name is optional,
		/// if no schema is specified then dbo is assumed.
		/// </param>
		/// <param name="principalColumn">
		/// The column this foreign key references. If no value is supplied the primary key of the
		/// principal table will be referenced.
		/// </param>
		/// <param name="cascadeDelete">
		/// A value indicating if cascade delete should be configured for the foreign key
		/// relationship. If no value is supplied, cascade delete will be off.
		/// </param>
		/// <param name="name">
		/// The name of the foreign key constraint in the database. If no value is supplied a unique name will
		/// be generated.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004522 RID: 17698 RVA: 0x00146000 File Offset: 0x00144200
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void AddForeignKey(string dependentTable, string dependentColumn, string principalTable, string principalColumn = null, bool cascadeDelete = false, string name = null, object anonymousArguments = null)
		{
			Check.NotEmpty(dependentTable, "dependentTable");
			Check.NotEmpty(dependentColumn, "dependentColumn");
			Check.NotEmpty(principalTable, "principalTable");
			this.AddForeignKey(dependentTable, new string[] { dependentColumn }, principalTable, (principalColumn != null) ? new string[] { principalColumn } : null, cascadeDelete, name, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to create a new foreign key constraint.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="dependentTable">
		/// The table that contains the foreign key columns. Schema name is optional, if no schema is
		/// specified then dbo is assumed.
		/// </param>
		/// <param name="dependentColumns"> The foreign key columns. </param>
		/// <param name="principalTable">
		/// The table that contains the columns this foreign key references. Schema name is optional,
		/// if no schema is specified then dbo is assumed.
		/// </param>
		/// <param name="principalColumns">
		/// The columns this foreign key references. If no value is supplied the primary key of the
		/// principal table will be referenced.
		/// </param>
		/// <param name="cascadeDelete">
		/// A value indicating if cascade delete should be configured for the foreign key
		/// relationship. If no value is supplied, cascade delete will be off.
		/// </param>
		/// <param name="name">
		/// The name of the foreign key constraint in the database. If no value is supplied a unique name will
		/// be generated.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004523 RID: 17699 RVA: 0x00146090 File Offset: 0x00144290
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void AddForeignKey(string dependentTable, string[] dependentColumns, string principalTable, string[] principalColumns = null, bool cascadeDelete = false, string name = null, object anonymousArguments = null)
		{
			Check.NotEmpty(dependentTable, "dependentTable");
			Check.NotNull<string[]>(dependentColumns, "dependentColumns");
			Check.NotEmpty(principalTable, "principalTable");
			if (!dependentColumns.Any<string>())
			{
				throw new ArgumentException(Strings.CollectionEmpty("dependentColumns", "AddForeignKey"));
			}
			AddForeignKeyOperation addForeignKeyOperation = new AddForeignKeyOperation(anonymousArguments)
			{
				DependentTable = dependentTable,
				PrincipalTable = principalTable,
				CascadeDelete = cascadeDelete,
				Name = name
			};
			dependentColumns.Each<string>(delegate(string c)
			{
				addForeignKeyOperation.DependentColumns.Add(c);
			});
			if (principalColumns != null)
			{
				principalColumns.Each<string>(delegate(string c)
				{
					addForeignKeyOperation.PrincipalColumns.Add(c);
				});
			}
			this.AddOperation(addForeignKeyOperation);
		}

		/// <summary>
		/// Adds an operation to drop a foreign key constraint based on its name.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="dependentTable">
		/// The table that contains the foreign key column. Schema name is optional, if no schema is
		/// specified then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the foreign key constraint in the database. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004524 RID: 17700 RVA: 0x00146150 File Offset: 0x00144350
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropForeignKey(string dependentTable, string name, object anonymousArguments = null)
		{
			Check.NotEmpty(dependentTable, "dependentTable");
			Check.NotEmpty(name, "name");
			DropForeignKeyOperation dropForeignKeyOperation = new DropForeignKeyOperation(anonymousArguments)
			{
				DependentTable = dependentTable,
				Name = name
			};
			this.AddOperation(dropForeignKeyOperation);
		}

		/// <summary>
		/// Adds an operation to drop a foreign key constraint based on the column it targets.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="dependentTable">
		/// The table that contains the foreign key column. Schema name is optional, if no schema is
		/// specified then dbo is assumed.
		/// </param>
		/// <param name="dependentColumn"> The foreign key column. </param>
		/// <param name="principalTable">
		/// The table that contains the column this foreign key references. Schema name is optional,
		/// if no schema is specified then dbo is assumed.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004525 RID: 17701 RVA: 0x00146194 File Offset: 0x00144394
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropForeignKey(string dependentTable, string dependentColumn, string principalTable, object anonymousArguments = null)
		{
			Check.NotEmpty(dependentTable, "dependentTable");
			Check.NotEmpty(dependentColumn, "dependentColumn");
			Check.NotEmpty(principalTable, "principalTable");
			this.DropForeignKey(dependentTable, new string[] { dependentColumn }, principalTable, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to drop a foreign key constraint based on the column it targets.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="dependentTable">
		/// The table that contains the foreign key column.
		/// Schema name is optional, if no schema is specified then dbo is assumed.
		/// </param>
		/// <param name="dependentColumn">The foreign key column.</param>
		/// <param name="principalTable">
		/// The table that contains the column this foreign key references.
		/// Schema name is optional, if no schema is specified then dbo is assumed.
		/// </param>
		/// <param name="principalColumn">The columns this foreign key references.</param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers.
		/// Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004526 RID: 17702 RVA: 0x001461DC File Offset: 0x001443DC
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "principalColumn")]
		[Obsolete("The principalColumn parameter is no longer required and can be removed.")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropForeignKey(string dependentTable, string dependentColumn, string principalTable, string principalColumn, object anonymousArguments = null)
		{
			Check.NotEmpty(dependentTable, "dependentTable");
			Check.NotEmpty(dependentColumn, "dependentColumn");
			Check.NotEmpty(principalTable, "principalTable");
			this.DropForeignKey(dependentTable, new string[] { dependentColumn }, principalTable, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to drop a foreign key constraint based on the columns it targets.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="dependentTable">
		/// The table that contains the foreign key columns. Schema name is optional, if no schema is
		/// specified then dbo is assumed.
		/// </param>
		/// <param name="dependentColumns"> The foreign key columns. </param>
		/// <param name="principalTable">
		/// The table that contains the columns this foreign key references. Schema name is optional,
		/// if no schema is specified then dbo is assumed.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004527 RID: 17703 RVA: 0x00146240 File Offset: 0x00144440
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropForeignKey(string dependentTable, string[] dependentColumns, string principalTable, object anonymousArguments = null)
		{
			Check.NotEmpty(dependentTable, "dependentTable");
			Check.NotNull<string[]>(dependentColumns, "dependentColumns");
			Check.NotEmpty(principalTable, "principalTable");
			if (!dependentColumns.Any<string>())
			{
				throw new ArgumentException(Strings.CollectionEmpty("dependentColumns", "DropForeignKey"));
			}
			DropForeignKeyOperation dropForeignKeyOperation = new DropForeignKeyOperation(anonymousArguments)
			{
				DependentTable = dependentTable,
				PrincipalTable = principalTable
			};
			dependentColumns.Each<string>(delegate(string c)
			{
				dropForeignKeyOperation.DependentColumns.Add(c);
			});
			this.AddOperation(dropForeignKeyOperation);
		}

		/// <summary>
		/// Adds an operation to drop a table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the table to be dropped. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004528 RID: 17704 RVA: 0x001462CF File Offset: 0x001444CF
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropTable(string name, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.DropTable(name, null, null, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to drop a table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the table to be dropped. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="removedColumnAnnotations">Custom annotations that exist on columns of the table that is being dropped. May be null or empty.</param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004529 RID: 17705 RVA: 0x001462E7 File Offset: 0x001444E7
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropTable(string name, IDictionary<string, IDictionary<string, object>> removedColumnAnnotations, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.DropTable(name, null, removedColumnAnnotations, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to drop a table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the table to be dropped. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="removedAnnotations">Custom annotations that exist on the table that is being dropped. May be null or empty.</param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600452A RID: 17706 RVA: 0x001462FF File Offset: 0x001444FF
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropTable(string name, IDictionary<string, object> removedAnnotations, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.DropTable(name, removedAnnotations, null, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to drop a table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the table to be dropped. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="removedAnnotations">Custom annotations that exist on the table that is being dropped. May be null or empty.</param>
		/// <param name="removedColumnAnnotations">Custom annotations that exist on columns of the table that is being dropped. May be null or empty.</param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600452B RID: 17707 RVA: 0x00146317 File Offset: 0x00144517
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		protected internal void DropTable(string name, IDictionary<string, object> removedAnnotations, IDictionary<string, IDictionary<string, object>> removedColumnAnnotations, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.AddOperation(new DropTableOperation(name, removedAnnotations, removedColumnAnnotations, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to move a table to a new schema.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the table to be moved. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="newSchema"> The schema the table is to be moved to. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600452C RID: 17708 RVA: 0x00146335 File Offset: 0x00144535
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void MoveTable(string name, string newSchema, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.AddOperation(new MoveTableOperation(name, newSchema, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to move a stored procedure to a new schema.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the stored procedure to be moved. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="newSchema"> The schema the stored procedure is to be moved to. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600452D RID: 17709 RVA: 0x00146351 File Offset: 0x00144551
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void MoveStoredProcedure(string name, string newSchema, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			this.AddOperation(new MoveProcedureOperation(name, newSchema, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to rename a table. To change the schema of a table use MoveTable.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the table to be renamed. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="newName">
		/// The new name for the table. Schema name is optional, if no schema is specified then dbo is
		/// assumed.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600452E RID: 17710 RVA: 0x0014636D File Offset: 0x0014456D
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void RenameTable(string name, string newName, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			Check.NotEmpty(newName, "newName");
			this.AddOperation(new RenameTableOperation(name, newName, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to rename a stored procedure. To change the schema of a stored procedure use MoveStoredProcedure
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="name">
		/// The name of the stored procedure to be renamed. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="newName">
		/// The new name for the stored procedure. Schema name is optional, if no schema is specified then
		/// dbo is assumed.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600452F RID: 17711 RVA: 0x00146395 File Offset: 0x00144595
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void RenameStoredProcedure(string name, string newName, object anonymousArguments = null)
		{
			Check.NotEmpty(name, "name");
			Check.NotEmpty(newName, "newName");
			this.AddOperation(new RenameProcedureOperation(name, newName, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to rename a column.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table that contains the column to be renamed. Schema name is optional, if no
		/// schema is specified then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the column to be renamed. </param>
		/// <param name="newName"> The new name for the column. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004530 RID: 17712 RVA: 0x001463BD File Offset: 0x001445BD
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void RenameColumn(string table, string name, string newName, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			Check.NotEmpty(newName, "newName");
			this.AddOperation(new RenameColumnOperation(table, name, newName, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to add a column to an existing table.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table to add the column to. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the column to be added. </param>
		/// <param name="columnAction">
		/// An action that specifies the column to be added. i.e. c =&gt; c.Int(nullable: false,
		/// defaultValue: 3)
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004531 RID: 17713 RVA: 0x001463F4 File Offset: 0x001445F4
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void AddColumn(string table, string name, Func<ColumnBuilder, ColumnModel> columnAction, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			Check.NotNull<Func<ColumnBuilder, ColumnModel>>(columnAction, "columnAction");
			ColumnModel columnModel = columnAction(new ColumnBuilder());
			columnModel.Name = name;
			this.AddOperation(new AddColumnOperation(table, columnModel, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to drop an existing column.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table to drop the column from. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the column to be dropped. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004532 RID: 17714 RVA: 0x00146447 File Offset: 0x00144647
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropColumn(string table, string name, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			this.DropColumn(table, name, null, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to drop an existing column.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table to drop the column from. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the column to be dropped. </param>
		/// <param name="removedAnnotations">Custom annotations that exist on the column that is being dropped. May be null or empty.</param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004533 RID: 17715 RVA: 0x0014646B File Offset: 0x0014466B
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropColumn(string table, string name, IDictionary<string, object> removedAnnotations, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			this.AddOperation(new DropColumnOperation(table, name, removedAnnotations, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to alter the definition of an existing column.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table the column exists in. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the column to be changed. </param>
		/// <param name="columnAction">
		/// An action that specifies the new definition for the column. i.e. c =&gt; c.String(nullable:
		/// false, defaultValue: "none")
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004534 RID: 17716 RVA: 0x00146498 File Offset: 0x00144698
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void AlterColumn(string table, string name, Func<ColumnBuilder, ColumnModel> columnAction, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			Check.NotNull<Func<ColumnBuilder, ColumnModel>>(columnAction, "columnAction");
			ColumnModel columnModel = columnAction(new ColumnBuilder());
			columnModel.Name = name;
			this.AddOperation(new AlterColumnOperation(table, columnModel, false, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to create a new primary key.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The table that contains the primary key column. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="column"> The primary key column. </param>
		/// <param name="name">
		/// The name of the primary key in the database. If no value is supplied a unique name will be
		/// generated.
		/// </param>
		/// <param name="clustered"> A value indicating whether or not this is a clustered primary key. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004535 RID: 17717 RVA: 0x001464EC File Offset: 0x001446EC
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void AddPrimaryKey(string table, string column, string name = null, bool clustered = true, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(column, "column");
			this.AddPrimaryKey(table, new string[] { column }, name, clustered, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to create a new primary key based on multiple columns.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The table that contains the primary key columns. Schema name is optional, if no schema is
		/// specified then dbo is assumed.
		/// </param>
		/// <param name="columns"> The primary key columns. </param>
		/// <param name="name">
		/// The name of the primary key in the database. If no value is supplied a unique name will be
		/// generated.
		/// </param>
		/// <param name="clustered"> A value indicating whether or not this is a clustered primary key. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004536 RID: 17718 RVA: 0x00146544 File Offset: 0x00144744
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void AddPrimaryKey(string table, string[] columns, string name = null, bool clustered = true, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotNull<string[]>(columns, "columns");
			if (!columns.Any<string>())
			{
				throw new ArgumentException(Strings.CollectionEmpty("columns", "AddPrimaryKey"));
			}
			AddPrimaryKeyOperation addPrimaryKeyOperation = new AddPrimaryKeyOperation(anonymousArguments)
			{
				Table = table,
				Name = name,
				IsClustered = clustered
			};
			columns.Each<string>(delegate(string c)
			{
				addPrimaryKeyOperation.Columns.Add(c);
			});
			this.AddOperation(addPrimaryKeyOperation);
		}

		/// <summary>
		/// Adds an operation to drop an existing primary key that does not have the default name.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The table that contains the primary key column. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the primary key to be dropped. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004537 RID: 17719 RVA: 0x001465D0 File Offset: 0x001447D0
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropPrimaryKey(string table, string name, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			DropPrimaryKeyOperation dropPrimaryKeyOperation = new DropPrimaryKeyOperation(anonymousArguments)
			{
				Table = table,
				Name = name
			};
			this.AddOperation(dropPrimaryKeyOperation);
		}

		/// <summary>
		/// Adds an operation to drop an existing primary key that was created with the default name.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The table that contains the primary key column. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004538 RID: 17720 RVA: 0x00146614 File Offset: 0x00144814
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropPrimaryKey(string table, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			DropPrimaryKeyOperation dropPrimaryKeyOperation = new DropPrimaryKeyOperation(anonymousArguments)
			{
				Table = table
			};
			this.AddOperation(dropPrimaryKeyOperation);
		}

		/// <summary>
		/// Adds an operation to create an index on a single column.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table to create the index on. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="column"> The name of the column to create the index on. </param>
		/// <param name="unique">
		/// A value indicating if this is a unique index. If no value is supplied a non-unique index will be
		/// created.
		/// </param>
		/// <param name="name">
		/// The name to use for the index in the database. If no value is supplied a unique name will be
		/// generated.
		/// </param>
		/// <param name="clustered"> A value indicating whether or not this is a clustered index. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004539 RID: 17721 RVA: 0x00146644 File Offset: 0x00144844
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void CreateIndex(string table, string column, bool unique = false, string name = null, bool clustered = false, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(column, "column");
			this.CreateIndex(table, new string[] { column }, unique, name, clustered, anonymousArguments);
		}

		/// <summary>
		/// Adds an operation to create an index on multiple columns.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table to create the index on. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="columns"> The name of the columns to create the index on. </param>
		/// <param name="unique">
		/// A value indicating if this is a unique index. If no value is supplied a non-unique index will be
		/// created.
		/// </param>
		/// <param name="name">
		/// The name to use for the index in the database. If no value is supplied a unique name will be
		/// generated.
		/// </param>
		/// <param name="clustered"> A value indicating whether or not this is a clustered index. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600453A RID: 17722 RVA: 0x001466A0 File Offset: 0x001448A0
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void CreateIndex(string table, string[] columns, bool unique = false, string name = null, bool clustered = false, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotNull<string[]>(columns, "columns");
			if (!columns.Any<string>())
			{
				throw new ArgumentException(Strings.CollectionEmpty("columns", "CreateIndex"));
			}
			CreateIndexOperation createIndexOperation = new CreateIndexOperation(anonymousArguments)
			{
				Table = table,
				IsUnique = unique,
				Name = name,
				IsClustered = clustered
			};
			columns.Each<string>(delegate(string c)
			{
				createIndexOperation.Columns.Add(c);
			});
			this.AddOperation(createIndexOperation);
		}

		/// <summary>
		/// Adds an operation to drop an index based on its name.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table to drop the index from. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the index to be dropped. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600453B RID: 17723 RVA: 0x00146734 File Offset: 0x00144934
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropIndex(string table, string name, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			DropIndexOperation dropIndexOperation = new DropIndexOperation(anonymousArguments)
			{
				Table = table,
				Name = name
			};
			this.AddOperation(dropIndexOperation);
		}

		/// <summary>
		/// Adds an operation to drop an index based on the columns it targets.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table to drop the index from. Schema name is optional, if no schema is specified
		/// then dbo is assumed.
		/// </param>
		/// <param name="columns"> The name of the column(s) the index targets. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600453C RID: 17724 RVA: 0x00146794 File Offset: 0x00144994
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void DropIndex(string table, string[] columns, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotNull<string[]>(columns, "columns");
			if (!columns.Any<string>())
			{
				throw new ArgumentException(Strings.CollectionEmpty("columns", "DropIndex"));
			}
			DropIndexOperation dropIndexOperation = new DropIndexOperation(anonymousArguments)
			{
				Table = table
			};
			columns.Each<string>(delegate(string c)
			{
				dropIndexOperation.Columns.Add(c);
			});
			this.AddOperation(dropIndexOperation);
		}

		/// <summary>
		/// Adds an operation to rename an index.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="table">
		/// The name of the table that contains the index to be renamed. Schema name is optional, if no
		/// schema is specified then dbo is assumed.
		/// </param>
		/// <param name="name"> The name of the index to be renamed. </param>
		/// <param name="newName"> The new name for the index. </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600453D RID: 17725 RVA: 0x0014680F File Offset: 0x00144A0F
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void RenameIndex(string table, string name, string newName, object anonymousArguments = null)
		{
			Check.NotEmpty(table, "table");
			Check.NotEmpty(name, "name");
			Check.NotEmpty(newName, "newName");
			this.AddOperation(new RenameIndexOperation(table, name, newName, anonymousArguments));
		}

		/// <summary>
		/// Adds an operation to execute a SQL command or set of SQL commands.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="sql"> The SQL to be executed. </param>
		/// <param name="suppressTransaction">
		/// A value indicating if the SQL should be executed outside of the transaction being
		/// used for the migration process. If no value is supplied the SQL will be executed within the transaction.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600453E RID: 17726 RVA: 0x00146848 File Offset: 0x00144A48
		[SuppressMessage("Microsoft.Naming", "CA1719:ParameterNamesShouldNotMatchMemberNames", MessageId = "0#")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void Sql(string sql, bool suppressTransaction = false, object anonymousArguments = null)
		{
			Check.NotEmpty(sql, "sql");
			this.AddOperation(new SqlOperation(sql, anonymousArguments)
			{
				SuppressTransaction = suppressTransaction
			});
		}

		/// <summary>
		/// Adds an operation to execute a SQL file.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="sqlFile"> 
		/// The SQL file to be executed.  Relative paths are assumed to be relative to the current AppDomain's BaseDirectory.
		/// </param>
		/// <param name="suppressTransaction">
		/// A value indicating if the SQL should be executed outside of the transaction being
		/// used for the migration process. If no value is supplied the SQL will be executed within the transaction.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x0600453F RID: 17727 RVA: 0x00146878 File Offset: 0x00144A78
		[SuppressMessage("Microsoft.Naming", "CA1719:ParameterNamesShouldNotMatchMemberNames", MessageId = "0#")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void SqlFile(string sqlFile, bool suppressTransaction = false, object anonymousArguments = null)
		{
			Check.NotEmpty(sqlFile, "sqlFile");
			if (!Path.IsPathRooted(sqlFile))
			{
				sqlFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, sqlFile);
			}
			this.AddOperation(new SqlOperation(File.ReadAllText(sqlFile), anonymousArguments)
			{
				SuppressTransaction = suppressTransaction
			});
		}

		/// <summary>
		/// Adds an operation to execute a SQL resource file.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="sqlResource"> The manifest resource name of the SQL resource file to be executed. </param>
		/// <param name="resourceAssembly">
		/// The assembly containing the resource file. The calling assembly is assumed if not provided.
		/// </param>
		/// <param name="suppressTransaction">
		/// A value indicating if the SQL should be executed outside of the transaction being
		/// used for the migration process. If no value is supplied the SQL will be executed within the transaction.
		/// </param>
		/// <param name="anonymousArguments">
		/// Additional arguments that may be processed by providers. Use anonymous type syntax to
		/// specify arguments e.g. 'new { SampleArgument = "MyValue" }'.
		/// </param>
		// Token: 0x06004540 RID: 17728 RVA: 0x001468C8 File Offset: 0x00144AC8
		[SuppressMessage("Microsoft.Naming", "CA1719:ParameterNamesShouldNotMatchMemberNames", MessageId = "0#")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		protected internal void SqlResource(string sqlResource, Assembly resourceAssembly = null, bool suppressTransaction = false, object anonymousArguments = null)
		{
			Check.NotEmpty(sqlResource, "sqlResource");
			resourceAssembly = resourceAssembly ?? Assembly.GetCallingAssembly();
			if (!resourceAssembly.GetManifestResourceNames().Contains(sqlResource))
			{
				throw new ArgumentException(Strings.UnableToLoadEmbeddedResource(resourceAssembly.FullName, sqlResource));
			}
			using (StreamReader streamReader = new StreamReader(resourceAssembly.GetManifestResourceStream(sqlResource)))
			{
				this.AddOperation(new SqlOperation(streamReader.ReadToEnd(), anonymousArguments)
				{
					SuppressTransaction = suppressTransaction
				});
			}
		}

		/// <inheritdoc />
		// Token: 0x06004541 RID: 17729 RVA: 0x00146954 File Offset: 0x00144B54
		[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes")]
		void IDbMigration.AddOperation(MigrationOperation migrationOperation)
		{
			this.AddOperation(migrationOperation);
		}

		// Token: 0x06004542 RID: 17730 RVA: 0x0014695D File Offset: 0x00144B5D
		internal void AddOperation(MigrationOperation migrationOperation)
		{
			Check.NotNull<MigrationOperation>(migrationOperation, "migrationOperation");
			this._operations.Add(migrationOperation);
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06004543 RID: 17731 RVA: 0x00146977 File Offset: 0x00144B77
		internal IEnumerable<MigrationOperation> Operations
		{
			get
			{
				return this._operations;
			}
		}

		// Token: 0x06004544 RID: 17732 RVA: 0x0014697F File Offset: 0x00144B7F
		internal void Reset()
		{
			this._operations.Clear();
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x00146994 File Offset: 0x00144B94
		internal VersionedModel GetSourceModel()
		{
			return this.GetModel((IMigrationMetadata mm) => mm.Source);
		}

		// Token: 0x06004546 RID: 17734 RVA: 0x001469C1 File Offset: 0x00144BC1
		internal VersionedModel GetTargetModel()
		{
			return this.GetModel((IMigrationMetadata mm) => mm.Target);
		}

		// Token: 0x06004547 RID: 17735 RVA: 0x001469E8 File Offset: 0x00144BE8
		private VersionedModel GetModel(Func<IMigrationMetadata, string> modelAccessor)
		{
			IMigrationMetadata migrationMetadata = (IMigrationMetadata)this;
			string text = modelAccessor(migrationMetadata);
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			GeneratedCodeAttribute generatedCodeAttribute = this.GetType().GetCustomAttributes<GeneratedCodeAttribute>(false).SingleOrDefault<GeneratedCodeAttribute>();
			string text2 = ((generatedCodeAttribute != null && !string.IsNullOrWhiteSpace(generatedCodeAttribute.Version)) ? generatedCodeAttribute.Version : typeof(DbMigration).Assembly().GetInformationalVersion());
			return new VersionedModel(new ModelCompressor().Decompress(Convert.FromBase64String(text)), text2);
		}

		/// <inheritdoc />
		// Token: 0x06004548 RID: 17736 RVA: 0x00146A63 File Offset: 0x00144C63
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06004549 RID: 17737 RVA: 0x00146A6B File Offset: 0x00144C6B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x0600454A RID: 17738 RVA: 0x00146A74 File Offset: 0x00144C74
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x0600454B RID: 17739 RVA: 0x00146A7C File Offset: 0x00144C7C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		/// <inheritdoc />
		// Token: 0x0600454C RID: 17740 RVA: 0x00146A84 File Offset: 0x00144C84
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected new object MemberwiseClone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x04001967 RID: 6503
		private readonly List<MigrationOperation> _operations = new List<MigrationOperation>();
	}
}
