using System;
using System.ComponentModel;

namespace System.Data.Common
{
	/// <summary>Represents a parameter to a <see cref="T:System.Data.Common.DbCommand" /> and optionally, its mapping to a <see cref="T:System.Data.DataSet" /> column. For more information on parameters, see Configuring Parameters and Parameter Data Types.</summary>
	// Token: 0x020002F4 RID: 756
	public abstract class DbParameter : MarshalByRefObject, IDbDataParameter, IDataParameter
	{
		/// <summary>Gets or sets the <see cref="T:System.Data.DbType" /> of the parameter.</summary>
		/// <returns>One of the <see cref="T:System.Data.DbType" /> values. The default is <see cref="F:System.Data.DbType.String" />.</returns>
		/// <exception cref="T:System.ArgumentException">The property is not set to a valid <see cref="T:System.Data.DbType" />.</exception>
		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06003030 RID: 12336
		// (set) Token: 0x06003031 RID: 12337
		[ResDescription("DbParameter_DbType")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		public abstract DbType DbType { get; set; }

		/// <summary>Resets the DbType property to its original settings.</summary>
		// Token: 0x06003032 RID: 12338
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public abstract void ResetDbType();

		/// <summary>Gets or sets a value that indicates whether the parameter is input-only, output-only, bidirectional, or a stored procedure return value parameter.</summary>
		/// <returns>One of the <see cref="T:System.Data.ParameterDirection" /> values. The default is <see langword="Input" />.</returns>
		/// <exception cref="T:System.ArgumentException">The property is not set to one of the valid <see cref="T:System.Data.ParameterDirection" /> values.</exception>
		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06003033 RID: 12339
		// (set) Token: 0x06003034 RID: 12340
		[ResCategory("DataCategory_Data")]
		[DefaultValue(ParameterDirection.Input)]
		[ResDescription("DbParameter_Direction")]
		[RefreshProperties(RefreshProperties.All)]
		public abstract ParameterDirection Direction { get; set; }

		/// <summary>Gets or sets a value that indicates whether the parameter accepts null values.</summary>
		/// <returns>
		///   <see langword="true" /> if null values are accepted; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06003035 RID: 12341
		// (set) Token: 0x06003036 RID: 12342
		[DesignOnly(true)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract bool IsNullable { get; set; }

		/// <summary>Gets or sets the name of the <see cref="T:System.Data.Common.DbParameter" />.</summary>
		/// <returns>The name of the <see cref="T:System.Data.Common.DbParameter" />. The default is an empty string ("").</returns>
		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06003037 RID: 12343
		// (set) Token: 0x06003038 RID: 12344
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbParameter_ParameterName")]
		[DefaultValue("")]
		public abstract string ParameterName { get; set; }

		/// <summary>Indicates the precision of numeric parameters.</summary>
		/// <returns>The maximum number of digits used to represent the <see langword="Value" /> property of a data provider <see langword="Parameter" /> object. The default value is 0, which indicates that a data provider sets the precision for <see langword="Value" />.</returns>
		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06003039 RID: 12345 RVA: 0x0012E274 File Offset: 0x0012D674
		// (set) Token: 0x0600303A RID: 12346 RVA: 0x0012E284 File Offset: 0x0012D684
		byte IDbDataParameter.Precision
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Data.IDbDataParameter.Scale" />.</summary>
		/// <returns>The number of decimal places to which <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> is resolved. The default is 0.</returns>
		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x0012E294 File Offset: 0x0012D694
		// (set) Token: 0x0600303C RID: 12348 RVA: 0x0012E2A4 File Offset: 0x0012D6A4
		byte IDbDataParameter.Scale
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		/// <summary>Gets or sets the maximum number of digits used to represent the <see cref="P:System.Data.Common.DbParameter.Value" /> property.</summary>
		/// <returns>The maximum number of digits used to represent the <see cref="P:System.Data.Common.DbParameter.Value" /> property.</returns>
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x0012E2B4 File Offset: 0x0012D6B4
		// (set) Token: 0x0600303E RID: 12350 RVA: 0x0012E2C8 File Offset: 0x0012D6C8
		public virtual byte Precision
		{
			get
			{
				return ((IDbDataParameter)this).Precision;
			}
			set
			{
				((IDbDataParameter)this).Precision = value;
			}
		}

		/// <summary>Gets or sets the number of decimal places to which <see cref="P:System.Data.Common.DbParameter.Value" /> is resolved.</summary>
		/// <returns>The number of decimal places to which <see cref="P:System.Data.Common.DbParameter.Value" /> is resolved.</returns>
		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x0012E2DC File Offset: 0x0012D6DC
		// (set) Token: 0x06003040 RID: 12352 RVA: 0x0012E2F0 File Offset: 0x0012D6F0
		public virtual byte Scale
		{
			get
			{
				return ((IDbDataParameter)this).Scale;
			}
			set
			{
				((IDbDataParameter)this).Scale = value;
			}
		}

		/// <summary>Gets or sets the maximum size, in bytes, of the data within the column.</summary>
		/// <returns>The maximum size, in bytes, of the data within the column. The default value is inferred from the parameter value.</returns>
		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06003041 RID: 12353
		// (set) Token: 0x06003042 RID: 12354
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbParameter_Size")]
		public abstract int Size { get; set; }

		/// <summary>Gets or sets the name of the source column mapped to the <see cref="T:System.Data.DataSet" /> and used for loading or returning the <see cref="P:System.Data.Common.DbParameter.Value" />.</summary>
		/// <returns>The name of the source column mapped to the <see cref="T:System.Data.DataSet" />. The default is an empty string.</returns>
		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06003043 RID: 12355
		// (set) Token: 0x06003044 RID: 12356
		[ResDescription("DbParameter_SourceColumn")]
		[DefaultValue("")]
		[ResCategory("DataCategory_Update")]
		public abstract string SourceColumn { get; set; }

		/// <summary>Sets or gets a value which indicates whether the source column is nullable. This allows <see cref="T:System.Data.Common.DbCommandBuilder" /> to correctly generate Update statements for nullable columns.</summary>
		/// <returns>
		///   <see langword="true" /> if the source column is nullable; <see langword="false" /> if it is not.</returns>
		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06003045 RID: 12357
		// (set) Token: 0x06003046 RID: 12358
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbParameter_SourceColumnNullMapping")]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[ResCategory("DataCategory_Update")]
		public abstract bool SourceColumnNullMapping { get; set; }

		/// <summary>Gets or sets the <see cref="T:System.Data.DataRowVersion" /> to use when you load <see cref="P:System.Data.Common.DbParameter.Value" />.</summary>
		/// <returns>One of the <see cref="T:System.Data.DataRowVersion" /> values. The default is <see langword="Current" />.</returns>
		/// <exception cref="T:System.ArgumentException">The property is not set to one of the <see cref="T:System.Data.DataRowVersion" /> values.</exception>
		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x0012E304 File Offset: 0x0012D704
		// (set) Token: 0x06003048 RID: 12360 RVA: 0x0012E318 File Offset: 0x0012D718
		[ResCategory("DataCategory_Update")]
		[ResDescription("DbParameter_SourceVersion")]
		[DefaultValue(DataRowVersion.Current)]
		public virtual DataRowVersion SourceVersion
		{
			get
			{
				return DataRowVersion.Default;
			}
			set
			{
			}
		}

		/// <summary>Gets or sets the value of the parameter.</summary>
		/// <returns>An <see cref="T:System.Object" /> that is the value of the parameter. The default value is null.</returns>
		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06003049 RID: 12361
		// (set) Token: 0x0600304A RID: 12362
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbParameter_Value")]
		[DefaultValue(null)]
		public abstract object Value { get; set; }
	}
}
