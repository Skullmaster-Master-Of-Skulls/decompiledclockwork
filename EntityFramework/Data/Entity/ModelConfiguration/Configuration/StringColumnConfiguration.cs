using System;
using System.ComponentModel;
using System.Data.Entity.ModelConfiguration.Configuration.Properties.Primitive;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.ModelConfiguration.Configuration
{
	/// <summary>
	/// Configures a database column used to store a string values.
	/// This configuration functionality is available via the Code First Fluent API, see <see cref="T:System.Data.Entity.DbModelBuilder" />.
	/// </summary>
	// Token: 0x020007BF RID: 1983
	public class StringColumnConfiguration : LengthColumnConfiguration
	{
		// Token: 0x060059B5 RID: 22965 RVA: 0x00183246 File Offset: 0x00181446
		internal StringColumnConfiguration(StringPropertyConfiguration configuration)
			: base(configuration)
		{
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x060059B6 RID: 22966 RVA: 0x0018324F File Offset: 0x0018144F
		internal new StringPropertyConfiguration Configuration
		{
			get
			{
				return (StringPropertyConfiguration)base.Configuration;
			}
		}

		/// <summary>
		/// Configures the column to allow the maximum length supported by the database provider.
		/// </summary>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059B7 RID: 22967 RVA: 0x0018325C File Offset: 0x0018145C
		public new StringColumnConfiguration IsMaxLength()
		{
			base.IsMaxLength();
			return this;
		}

		/// <summary>
		/// Configures the property to have the specified maximum length.
		/// </summary>
		/// <param name="value">
		/// The maximum length for the property. Setting 'null' will result in a default length being used for the column.
		/// </param>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059B8 RID: 22968 RVA: 0x00183266 File Offset: 0x00181466
		public new StringColumnConfiguration HasMaxLength(int? value)
		{
			base.HasMaxLength(value);
			return this;
		}

		/// <summary>
		/// Configures the column to be fixed length.
		/// Use HasMaxLength to set the length that the property is fixed to.
		/// </summary>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059B9 RID: 22969 RVA: 0x00183271 File Offset: 0x00181471
		public new StringColumnConfiguration IsFixedLength()
		{
			base.IsFixedLength();
			return this;
		}

		/// <summary>
		/// Configures the column to be variable length.
		/// Columns are variable length by default.
		/// </summary>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059BA RID: 22970 RVA: 0x0018327B File Offset: 0x0018147B
		public new StringColumnConfiguration IsVariableLength()
		{
			base.IsVariableLength();
			return this;
		}

		/// <summary>
		/// Configures the column to be optional.
		/// </summary>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059BB RID: 22971 RVA: 0x00183285 File Offset: 0x00181485
		public new StringColumnConfiguration IsOptional()
		{
			base.IsOptional();
			return this;
		}

		/// <summary>
		/// Configures the column to be required.
		/// </summary>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059BC RID: 22972 RVA: 0x0018328F File Offset: 0x0018148F
		public new StringColumnConfiguration IsRequired()
		{
			base.IsRequired();
			return this;
		}

		/// <summary>
		/// Configures the data type of the database column.
		/// </summary>
		/// <param name="columnType"> Name of the database provider specific data type. </param>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059BD RID: 22973 RVA: 0x00183299 File Offset: 0x00181499
		public new StringColumnConfiguration HasColumnType(string columnType)
		{
			base.HasColumnType(columnType);
			return this;
		}

		/// <summary>
		/// Configures the order of the database column.
		/// </summary>
		/// <param name="columnOrder"> The order that this column should appear in the database table. </param>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059BE RID: 22974 RVA: 0x001832A4 File Offset: 0x001814A4
		public new StringColumnConfiguration HasColumnOrder(int? columnOrder)
		{
			base.HasColumnOrder(columnOrder);
			return this;
		}

		/// <summary>
		/// Configures the column to support Unicode string content.
		/// </summary>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059BF RID: 22975 RVA: 0x001832AF File Offset: 0x001814AF
		public StringColumnConfiguration IsUnicode()
		{
			this.IsUnicode(new bool?(true));
			return this;
		}

		/// <summary>
		/// Configures whether or not the column supports Unicode string content.
		/// </summary>
		/// <param name="unicode"> Value indicating if the column supports Unicode string content or not. Specifying 'null' will remove the Unicode facet from the column. Specifying 'null' will cause the same runtime behavior as specifying 'false'. </param>
		/// <returns> The same StringColumnConfiguration instance so that multiple calls can be chained. </returns>
		// Token: 0x060059C0 RID: 22976 RVA: 0x001832BF File Offset: 0x001814BF
		public StringColumnConfiguration IsUnicode(bool? unicode)
		{
			this.Configuration.IsUnicode = unicode;
			return this;
		}

		/// <inheritdoc />
		// Token: 0x060059C1 RID: 22977 RVA: 0x001832CE File Offset: 0x001814CE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x060059C2 RID: 22978 RVA: 0x001832D6 File Offset: 0x001814D6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x060059C3 RID: 22979 RVA: 0x001832DF File Offset: 0x001814DF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x060059C4 RID: 22980 RVA: 0x001832E7 File Offset: 0x001814E7
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}
	}
}
