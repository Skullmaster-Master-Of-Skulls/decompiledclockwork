using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Core.Mapping;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.ModelConfiguration.Edm;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace System.Data.Entity.ModelConfiguration.Configuration
{
	/// <summary>
	/// Configures the table and column mapping of a relationship that does not expose foreign key properties in the object model.
	/// This configuration functionality is available via the Code First Fluent API, see <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	// Token: 0x020007CE RID: 1998
	public sealed class ForeignKeyAssociationMappingConfiguration : AssociationMappingConfiguration
	{
		// Token: 0x06005AA8 RID: 23208 RVA: 0x001867F8 File Offset: 0x001849F8
		internal ForeignKeyAssociationMappingConfiguration()
		{
		}

		// Token: 0x06005AA9 RID: 23209 RVA: 0x00186818 File Offset: 0x00184A18
		private ForeignKeyAssociationMappingConfiguration(ForeignKeyAssociationMappingConfiguration source)
		{
			this._keyColumnNames.AddRange(source._keyColumnNames);
			this._tableName = source._tableName;
			foreach (KeyValuePair<Tuple<string, string>, object> keyValuePair in source._annotations)
			{
				this._annotations.Add(keyValuePair);
			}
		}

		// Token: 0x06005AAA RID: 23210 RVA: 0x001868A4 File Offset: 0x00184AA4
		internal override AssociationMappingConfiguration Clone()
		{
			return new ForeignKeyAssociationMappingConfiguration(this);
		}

		/// <summary>
		/// Configures the name of the column(s) for the foreign key.
		/// </summary>
		/// <param name="keyColumnNames"> The foreign key column names. When using multiple foreign key properties, the properties must be specified in the same order that the the primary key properties were configured for the target entity type. </param>
		/// <returns> The same ForeignKeyAssociationMappingConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AAB RID: 23211 RVA: 0x001868AC File Offset: 0x00184AAC
		public ForeignKeyAssociationMappingConfiguration MapKey(params string[] keyColumnNames)
		{
			Check.NotNull<string[]>(keyColumnNames, "keyColumnNames");
			this._keyColumnNames.Clear();
			this._keyColumnNames.AddRange(keyColumnNames);
			return this;
		}

		/// <summary>
		/// Sets an annotation in the model for a database column that has been configured with <see cref="M:System.Data.Entity.ModelConfiguration.Configuration.ForeignKeyAssociationMappingConfiguration.MapKey(System.String[])" />.
		/// The annotation value can later be used when processing the column such as when creating migrations.
		/// </summary>
		/// <remarks>
		/// It will likely be necessary to register a <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /> if the type of
		/// the annotation value is anything other than a string. Passing a null value clears any annotation with
		/// the given name on the column that had been previously set.
		/// </remarks>
		/// <param name="keyColumnName">The name of the column that was configured with the HasKey method.</param>
		/// <param name="annotationName">The annotation name, which must be a valid C#/EDM identifier.</param>
		/// <param name="value">The annotation value, which may be a string or some other type that
		/// can be serialized with an <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /></param>.
		/// <returns>The same ForeignKeyAssociationMappingConfiguration instance so that multiple calls can be chained.</returns>
		// Token: 0x06005AAC RID: 23212 RVA: 0x001868D2 File Offset: 0x00184AD2
		public ForeignKeyAssociationMappingConfiguration HasColumnAnnotation(string keyColumnName, string annotationName, object value)
		{
			Check.NotEmpty(keyColumnName, "keyColumnName");
			Check.NotEmpty(annotationName, "annotationName");
			this._annotations[Tuple.Create<string, string>(keyColumnName, annotationName)] = value;
			return this;
		}

		/// <summary>
		/// Configures the table name that the foreign key column(s) reside in.
		/// The table that is specified must already be mapped for the entity type.
		/// If you want the foreign key(s) to reside in their own table then use the Map method
		/// on <see cref="T:System.Data.Entity.ModelConfiguration.EntityTypeConfiguration" /> to perform
		/// entity splitting to create the table with just the primary key property. Foreign keys can
		/// then be added to the table via this method.
		/// </summary>
		/// <param name="tableName"> Name of the table. </param>
		/// <returns> The same ForeignKeyAssociationMappingConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AAD RID: 23213 RVA: 0x00186900 File Offset: 0x00184B00
		public ForeignKeyAssociationMappingConfiguration ToTable(string tableName)
		{
			Check.NotEmpty(tableName, "tableName");
			return this.ToTable(tableName, null);
		}

		/// <summary>
		/// Configures the table name and schema that the foreign key column(s) reside in.
		/// The table that is specified must already be mapped for the entity type.
		/// If you want the foreign key(s) to reside in their own table then use the Map method
		/// on <see cref="T:System.Data.Entity.ModelConfiguration.EntityTypeConfiguration" /> to perform
		/// entity splitting to create the table with just the primary key property. Foreign keys can
		/// then be added to the table via this method.
		/// </summary>
		/// <param name="tableName"> Name of the table. </param>
		/// <param name="schemaName"> Schema of the table. </param>
		/// <returns> The same ForeignKeyAssociationMappingConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AAE RID: 23214 RVA: 0x00186916 File Offset: 0x00184B16
		public ForeignKeyAssociationMappingConfiguration ToTable(string tableName, string schemaName)
		{
			Check.NotEmpty(tableName, "tableName");
			this._tableName = new DatabaseName(tableName, schemaName);
			return this;
		}

		// Token: 0x06005AAF RID: 23215 RVA: 0x00186B40 File Offset: 0x00184D40
		[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
		[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		internal override void Configure(AssociationSetMapping associationSetMapping, EdmModel database, PropertyInfo navigationProperty)
		{
			ForeignKeyAssociationMappingConfiguration.<>c__DisplayClass10 CS$<>8__locals1 = new ForeignKeyAssociationMappingConfiguration.<>c__DisplayClass10();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.propertyMappings = associationSetMapping.SourceEndMapping.PropertyMappings.ToList<ScalarPropertyMapping>();
			if (this._tableName != null)
			{
				ForeignKeyAssociationMappingConfiguration.<>c__DisplayClass13 CS$<>8__locals2 = new ForeignKeyAssociationMappingConfiguration.<>c__DisplayClass13();
				CS$<>8__locals2.CS$<>8__locals11 = CS$<>8__locals1;
				ForeignKeyAssociationMappingConfiguration.<>c__DisplayClass13 CS$<>8__locals3 = CS$<>8__locals2;
				EntityType entityType;
				if ((entityType = (from t in database.EntityTypes
					let n = t.GetTableName()
					where n != null && n.Equals(this._tableName)
					select t).SingleOrDefault<EntityType>()) == null)
				{
					entityType = (from es in database.GetEntitySets()
						where string.Equals(es.Table, this._tableName.Name, StringComparison.Ordinal)
						select es.ElementType).SingleOrDefault<EntityType>();
				}
				CS$<>8__locals3.targetTable = entityType;
				if (CS$<>8__locals2.targetTable == null)
				{
					throw Error.TableNotFound(this._tableName);
				}
				CS$<>8__locals2.sourceTable = associationSetMapping.Table;
				if (CS$<>8__locals2.sourceTable != CS$<>8__locals2.targetTable)
				{
					ForeignKeyBuilder foreignKeyBuilder = CS$<>8__locals2.sourceTable.ForeignKeyBuilders.Single<ForeignKeyBuilder>((ForeignKeyBuilder fk) => fk.DependentColumns.SequenceEqual<EdmProperty>(CS$<>8__locals1.propertyMappings.Select<ScalarPropertyMapping, EdmProperty>((ScalarPropertyMapping pm) => pm.Column)));
					CS$<>8__locals2.sourceTable.RemoveForeignKey(foreignKeyBuilder);
					CS$<>8__locals2.targetTable.AddForeignKey(foreignKeyBuilder);
					foreignKeyBuilder.DependentColumns.Each<EdmProperty>(delegate(EdmProperty c)
					{
						bool isPrimaryKeyColumn = c.IsPrimaryKeyColumn;
						CS$<>8__locals2.sourceTable.RemoveMember(c);
						CS$<>8__locals2.targetTable.AddMember(c);
						if (isPrimaryKeyColumn)
						{
							CS$<>8__locals2.targetTable.AddKeyMember(c);
						}
					});
					associationSetMapping.StoreEntitySet = database.GetEntitySet(CS$<>8__locals2.targetTable);
				}
			}
			if (this._keyColumnNames.Count > 0 && this._keyColumnNames.Count != CS$<>8__locals1.propertyMappings.Count<ScalarPropertyMapping>())
			{
				throw Error.IncorrectColumnCount(string.Join(", ", this._keyColumnNames));
			}
			this._keyColumnNames.Each<string>(delegate(string n, int i)
			{
				CS$<>8__locals1.propertyMappings[i].Column.Name = n;
			});
			foreach (KeyValuePair<Tuple<string, string>, object> keyValuePair in this._annotations)
			{
				int num = this._keyColumnNames.IndexOf(keyValuePair.Key.Item1);
				if (num == -1)
				{
					throw new InvalidOperationException(Strings.BadKeyNameForAnnotation(keyValuePair.Key.Item1, keyValuePair.Key.Item2));
				}
				CS$<>8__locals1.propertyMappings[num].Column.AddAnnotation("http://schemas.microsoft.com/ado/2013/11/edm/customannotation:" + keyValuePair.Key.Item2, keyValuePair.Value);
			}
		}

		/// <inheritdoc />
		// Token: 0x06005AB0 RID: 23216 RVA: 0x00186DF8 File Offset: 0x00184FF8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06005AB1 RID: 23217 RVA: 0x00186E14 File Offset: 0x00185014
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Equals(ForeignKeyAssociationMappingConfiguration other)
		{
			if (object.ReferenceEquals(null, other))
			{
				return false;
			}
			if (object.ReferenceEquals(this, other))
			{
				return true;
			}
			if (object.Equals(other._tableName, this._tableName) && other._keyColumnNames.SequenceEqual<string>(this._keyColumnNames))
			{
				return other._annotations.OrderBy<KeyValuePair<Tuple<string, string>, object>, Tuple<string, string>>((KeyValuePair<Tuple<string, string>, object> a) => a.Key).SequenceEqual<KeyValuePair<Tuple<string, string>, object>>(this._annotations.OrderBy<KeyValuePair<Tuple<string, string>, object>, Tuple<string, string>>((KeyValuePair<Tuple<string, string>, object> a) => a.Key));
			}
			return false;
		}

		/// <inheritdoc />
		// Token: 0x06005AB2 RID: 23218 RVA: 0x00186EB4 File Offset: 0x001850B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && (object.ReferenceEquals(this, obj) || (!(obj.GetType() != typeof(ForeignKeyAssociationMappingConfiguration)) && this.Equals((ForeignKeyAssociationMappingConfiguration)obj)));
		}

		/// <inheritdoc />
		// Token: 0x06005AB3 RID: 23219 RVA: 0x00186F24 File Offset: 0x00185124
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			int num = ((this._tableName != null) ? this._tableName.GetHashCode() : 0) * 397;
			num = this._keyColumnNames.Aggregate(num, (int h, string v) => (h * 397) ^ v.GetHashCode());
			return this._annotations.OrderBy<KeyValuePair<Tuple<string, string>, object>, Tuple<string, string>>((KeyValuePair<Tuple<string, string>, object> a) => a.Key).Aggregate(num, (int h, KeyValuePair<Tuple<string, string>, object> v) => (h * 397) ^ v.GetHashCode());
		}

		/// <inheritdoc />
		// Token: 0x06005AB4 RID: 23220 RVA: 0x00186FC3 File Offset: 0x001851C3
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04002420 RID: 9248
		private readonly List<string> _keyColumnNames = new List<string>();

		// Token: 0x04002421 RID: 9249
		private readonly IDictionary<Tuple<string, string>, object> _annotations = new Dictionary<Tuple<string, string>, object>();

		// Token: 0x04002422 RID: 9250
		private DatabaseName _tableName;
	}
}
