using System;
using System.Data.Entity.ModelConfiguration.Configuration.Properties.Primitive;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.ModelConfiguration.Configuration
{
	/// <summary>
	/// Used to configure a property in a mapping fragment.
	/// This configuration functionality is available via the Code First Fluent API, see <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	// Token: 0x020001C8 RID: 456
	public class PropertyMappingConfiguration
	{
		// Token: 0x06000F37 RID: 3895 RVA: 0x0004113D File Offset: 0x0003F33D
		internal PropertyMappingConfiguration(PrimitivePropertyConfiguration configuration)
		{
			this._configuration = configuration;
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0004114C File Offset: 0x0003F34C
		internal PrimitivePropertyConfiguration Configuration
		{
			get
			{
				return this._configuration;
			}
		}

		/// <summary>
		/// Configures the name of the database column used to store the property, in a mapping fragment.
		/// </summary>
		/// <param name="columnName"> The name of the column. </param>
		/// <returns> The same PropertyMappingConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06000F39 RID: 3897 RVA: 0x00041154 File Offset: 0x0003F354
		public PropertyMappingConfiguration HasColumnName(string columnName)
		{
			this.Configuration.ColumnName = columnName;
			return this;
		}

		/// <summary>
		/// Sets an annotation in the model for the database column used to store the property. The annotation
		/// value can later be used when processing the column such as when creating migrations.
		/// </summary>
		/// <remarks>
		/// It will likely be necessary to register a <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /> if the type of
		/// the annotation value is anything other than a string. Passing a null value clears any annotation with
		/// the given name on the column that had been previously set.
		/// </remarks>
		/// <param name="name">The annotation name, which must be a valid C#/EDM identifier.</param>
		/// <param name="value">The annotation value, which may be a string or some other type that
		/// can be serialized with an <see cref="T:System.Data.Entity.Infrastructure.IMetadataAnnotationSerializer" /></param>.
		/// <returns>The same PropertyMappingConfiguration instance so that multiple calls can be chained.</returns>
		// Token: 0x06000F3A RID: 3898 RVA: 0x00041163 File Offset: 0x0003F363
		public PropertyMappingConfiguration HasColumnAnnotation(string name, object value)
		{
			Check.NotEmpty(name, "name");
			this.Configuration.SetAnnotation(name, value);
			return this;
		}

		// Token: 0x0400041F RID: 1055
		private readonly PrimitivePropertyConfiguration _configuration;
	}
}
