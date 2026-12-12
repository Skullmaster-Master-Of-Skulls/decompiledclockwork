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
	/// Configures the table and column mapping of a many:many relationship.
	/// This configuration functionality is available via the Code First Fluent API, see <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	// Token: 0x020007CF RID: 1999
	public sealed class ManyToManyAssociationMappingConfiguration : AssociationMappingConfiguration
	{
		// Token: 0x06005ABF RID: 23231 RVA: 0x00186FCB File Offset: 0x001851CB
		internal ManyToManyAssociationMappingConfiguration()
		{
		}

		// Token: 0x06005AC0 RID: 23232 RVA: 0x00186FF4 File Offset: 0x001851F4
		private ManyToManyAssociationMappingConfiguration(ManyToManyAssociationMappingConfiguration source)
		{
			this._leftKeyColumnNames.AddRange(source._leftKeyColumnNames);
			this._rightKeyColumnNames.AddRange(source._rightKeyColumnNames);
			this._tableName = source._tableName;
			foreach (KeyValuePair<string, object> keyValuePair in source._annotations)
			{
				this._annotations.Add(keyValuePair);
			}
		}

		// Token: 0x06005AC1 RID: 23233 RVA: 0x0018709C File Offset: 0x0018529C
		internal override AssociationMappingConfiguration Clone()
		{
			return new ManyToManyAssociationMappingConfiguration(this);
		}

		/// <summary>
		/// Configures the join table name for the relationship.
		/// </summary>
		/// <param name="tableName"> Name of the table. </param>
		/// <returns> The same ManyToManyAssociationMappingConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AC2 RID: 23234 RVA: 0x001870A4 File Offset: 0x001852A4
		public ManyToManyAssociationMappingConfiguration ToTable(string tableName)
		{
			Check.NotEmpty(tableName, "tableName");
			return this.ToTable(tableName, null);
		}

		/// <summary>
		/// Configures the join table name and schema for the relationship.
		/// </summary>
		/// <param name="tableName"> Name of the table. </param>
		/// <param name="schemaName"> Schema of the table. </param>
		/// <returns> The same ManyToManyAssociationMappingConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AC3 RID: 23235 RVA: 0x001870BA File Offset: 0x001852BA
		public ManyToManyAssociationMappingConfiguration ToTable(string tableName, string schemaName)
		{
			Check.NotEmpty(tableName, "tableName");
			this._tableName = new DatabaseName(tableName, schemaName);
			return this;
		}

		/// <summary>
		/// Sets an annotation in the model for the join table. The annotation value can later be used when
		/// processing the table such as when creating migrations.
		/// </summary>
		/// <remarks>
		/// It will likely be necessary to register a <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /> if the type of
		/// the annotation value is anything other than a string. Passing a null value clears any annotation with
		/// the given name on the column that had been previously set.
		/// </remarks>
		/// <param name="name">The annotation name, which must be a valid C#/EDM identifier.</param>
		/// <param name="value">The annotation value, which may be a string or some other type that
		/// can be serialized with an <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /></param>.
		/// <returns>The same configuration instance so that multiple calls can be chained.</returns>
		// Token: 0x06005AC4 RID: 23236 RVA: 0x001870D6 File Offset: 0x001852D6
		public ManyToManyAssociationMappingConfiguration HasTableAnnotation(string name, object value)
		{
			Check.NotEmpty(name, "name");
			if (!name.IsValidUndottedName())
			{
				throw new ArgumentException(Strings.BadAnnotationName(name));
			}
			this._annotations[name] = value;
			return this;
		}

		/// <summary>
		/// Configures the name of the column(s) for the left foreign key.
		/// The left foreign key points to the parent entity of the navigation property specified in the HasMany call.
		/// </summary>
		/// <param name="keyColumnNames"> The foreign key column names. When using multiple foreign key properties, the properties must be specified in the same order that the the primary key properties were configured for the target entity type. </param>
		/// <returns> The same ManyToManyAssociationMappingConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AC5 RID: 23237 RVA: 0x00187106 File Offset: 0x00185306
		public ManyToManyAssociationMappingConfiguration MapLeftKey(params string[] keyColumnNames)
		{
			Check.NotNull<string[]>(keyColumnNames, "keyColumnNames");
			this._leftKeyColumnNames.Clear();
			this._leftKeyColumnNames.AddRange(keyColumnNames);
			return this;
		}

		/// <summary>
		/// Configures the name of the column(s) for the right foreign key.
		/// The right foreign key points to the parent entity of the the navigation property specified in the WithMany call.
		/// </summary>
		/// <param name="keyColumnNames"> The foreign key column names. When using multiple foreign key properties, the properties must be specified in the same order that the the primary key properties were configured for the target entity type. </param>
		/// <returns> The same ManyToManyAssociationMappingConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AC6 RID: 23238 RVA: 0x0018712C File Offset: 0x0018532C
		public ManyToManyAssociationMappingConfiguration MapRightKey(params string[] keyColumnNames)
		{
			Check.NotNull<string[]>(keyColumnNames, "keyColumnNames");
			this._rightKeyColumnNames.Clear();
			this._rightKeyColumnNames.AddRange(keyColumnNames);
			return this;
		}

		// Token: 0x06005AC7 RID: 23239 RVA: 0x00187154 File Offset: 0x00185354
		internal override void Configure(AssociationSetMapping associationSetMapping, EdmModel database, PropertyInfo navigationProperty)
		{
			EntityType table = associationSetMapping.Table;
			if (this._tableName != null)
			{
				table.SetTableName(this._tableName);
				table.SetConfiguration(this);
			}
			bool flag = navigationProperty.IsSameAs(associationSetMapping.SourceEndMapping.AssociationEnd.GetClrPropertyInfo());
			ManyToManyAssociationMappingConfiguration.ConfigureColumnNames(flag ? this._leftKeyColumnNames : this._rightKeyColumnNames, associationSetMapping.SourceEndMapping.PropertyMappings.ToList<ScalarPropertyMapping>());
			ManyToManyAssociationMappingConfiguration.ConfigureColumnNames(flag ? this._rightKeyColumnNames : this._leftKeyColumnNames, associationSetMapping.TargetEndMapping.PropertyMappings.ToList<ScalarPropertyMapping>());
			foreach (KeyValuePair<string, object> keyValuePair in this._annotations)
			{
				table.AddAnnotation("http://schemas.microsoft.com/ado/2013/11/edm/customannotation:" + keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06005AC8 RID: 23240 RVA: 0x00187264 File Offset: 0x00185464
		private static void ConfigureColumnNames(ICollection<string> keyColumnNames, IList<ScalarPropertyMapping> propertyMappings)
		{
			if (keyColumnNames.Count > 0 && keyColumnNames.Count != propertyMappings.Count)
			{
				throw Error.IncorrectColumnCount(string.Join(", ", keyColumnNames));
			}
			keyColumnNames.Each<string>(delegate(string n, int i)
			{
				propertyMappings[i].Column.Name = n;
			});
		}

		/// <inheritdoc />
		// Token: 0x06005AC9 RID: 23241 RVA: 0x001872BD File Offset: 0x001854BD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <summary>Determines whether the specified object is equal to the current object.</summary>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		/// <param name="other">The object to compare with the current object.</param>
		// Token: 0x06005ACA RID: 23242 RVA: 0x001872D8 File Offset: 0x001854D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Equals(ManyToManyAssociationMappingConfiguration other)
		{
			if (object.ReferenceEquals(null, other))
			{
				return false;
			}
			if (object.ReferenceEquals(this, other))
			{
				return true;
			}
			if (!object.Equals(other._tableName, this._tableName))
			{
				return false;
			}
			if (object.Equals(other._tableName, this._tableName) && ((this._leftKeyColumnNames.SequenceEqual<string>(other._leftKeyColumnNames) && this._rightKeyColumnNames.SequenceEqual<string>(other._rightKeyColumnNames)) || (this._leftKeyColumnNames.SequenceEqual<string>(other._rightKeyColumnNames) && this._rightKeyColumnNames.SequenceEqual<string>(other._leftKeyColumnNames))))
			{
				return this._annotations.OrderBy<KeyValuePair<string, object>, string>((KeyValuePair<string, object> a) => a.Key).SequenceEqual<KeyValuePair<string, object>>(other._annotations.OrderBy<KeyValuePair<string, object>, string>((KeyValuePair<string, object> a) => a.Key));
			}
			return false;
		}

		/// <inheritdoc />
		// Token: 0x06005ACB RID: 23243 RVA: 0x001873C9 File Offset: 0x001855C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && (object.ReferenceEquals(this, obj) || (!(obj.GetType() != typeof(ManyToManyAssociationMappingConfiguration)) && this.Equals((ManyToManyAssociationMappingConfiguration)obj)));
		}

		/// <inheritdoc />
		// Token: 0x06005ACC RID: 23244 RVA: 0x00187448 File Offset: 0x00185648
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			int num = ((this._tableName != null) ? this._tableName.GetHashCode() : 0) * 397;
			num = this._leftKeyColumnNames.Aggregate(num, (int h, string v) => (h * 397) ^ v.GetHashCode());
			num = this._rightKeyColumnNames.Aggregate(num, (int h, string v) => (h * 397) ^ v.GetHashCode());
			return this._annotations.OrderBy<KeyValuePair<string, object>, string>((KeyValuePair<string, object> a) => a.Key).Aggregate(num, (int h, KeyValuePair<string, object> v) => (h * 397) ^ v.GetHashCode());
		}

		/// <inheritdoc />
		// Token: 0x06005ACD RID: 23245 RVA: 0x00187511 File Offset: 0x00185711
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400242B RID: 9259
		private readonly List<string> _leftKeyColumnNames = new List<string>();

		// Token: 0x0400242C RID: 9260
		private readonly List<string> _rightKeyColumnNames = new List<string>();

		// Token: 0x0400242D RID: 9261
		private DatabaseName _tableName;

		// Token: 0x0400242E RID: 9262
		private readonly IDictionary<string, object> _annotations = new Dictionary<string, object>();
	}
}
