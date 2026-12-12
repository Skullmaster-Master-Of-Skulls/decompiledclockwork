using System;
using System.Data.Entity.ModelConfiguration.Configuration.Properties.Primitive;

namespace System.Data.Entity.ModelConfiguration.Configuration
{
	/// <summary>
	/// Used to configure a property with length facets for an entity type or complex type.
	/// This configuration functionality is available via the Code First Fluent API, see <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	// Token: 0x020007D2 RID: 2002
	public abstract class LengthPropertyConfiguration : PrimitivePropertyConfiguration
	{
		// Token: 0x06005AEC RID: 23276 RVA: 0x0018775A File Offset: 0x0018595A
		internal LengthPropertyConfiguration(LengthPropertyConfiguration configuration)
			: base(configuration)
		{
		}

		/// <summary>
		/// Configures the property to allow the maximum length supported by the database provider.
		/// </summary>
		/// <returns> The same LengthPropertyConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AED RID: 23277 RVA: 0x00187764 File Offset: 0x00185964
		public LengthPropertyConfiguration IsMaxLength()
		{
			this.Configuration.IsMaxLength = new bool?(true);
			this.Configuration.MaxLength = null;
			return this;
		}

		/// <summary>
		/// Configures the property to have the specified maximum length.
		/// </summary>
		/// <param name="value"> The maximum length for the property. Setting 'null' will remove any maximum length restriction from the property and a default length will be used for the database column. </param>
		/// <returns> The same LengthPropertyConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AEE RID: 23278 RVA: 0x00187798 File Offset: 0x00185998
		public LengthPropertyConfiguration HasMaxLength(int? value)
		{
			this.Configuration.MaxLength = value;
			this.Configuration.IsMaxLength = null;
			this.Configuration.IsFixedLength = new bool?(this.Configuration.IsFixedLength ?? false);
			return this;
		}

		/// <summary>
		/// Configures the property to be fixed length.
		/// Use HasMaxLength to set the length that the property is fixed to.
		/// </summary>
		/// <returns> The same LengthPropertyConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AEF RID: 23279 RVA: 0x001877F5 File Offset: 0x001859F5
		public LengthPropertyConfiguration IsFixedLength()
		{
			this.Configuration.IsFixedLength = new bool?(true);
			return this;
		}

		/// <summary>
		/// Configures the property to be variable length.
		/// Properties are variable length by default.
		/// </summary>
		/// <returns> The same LengthPropertyConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x06005AF0 RID: 23280 RVA: 0x00187809 File Offset: 0x00185A09
		public LengthPropertyConfiguration IsVariableLength()
		{
			this.Configuration.IsFixedLength = new bool?(false);
			return this;
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06005AF1 RID: 23281 RVA: 0x0018781D File Offset: 0x00185A1D
		internal new LengthPropertyConfiguration Configuration
		{
			get
			{
				return (LengthPropertyConfiguration)base.Configuration;
			}
		}
	}
}
