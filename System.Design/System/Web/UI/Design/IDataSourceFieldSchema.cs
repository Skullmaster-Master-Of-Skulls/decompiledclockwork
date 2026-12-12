using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides basic functionality for describing the structure of a data field at design time.</summary>
	// Token: 0x0200004C RID: 76
	public interface IDataSourceFieldSchema
	{
		/// <summary>Gets the type of data stored in the field.</summary>
		/// <returns>A <see cref="T:System.Type" /> object.</returns>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600028F RID: 655
		Type DataType { get; }

		/// <summary>Gets a value indicating whether the value of the field automatically increments for each new row.</summary>
		/// <returns>
		///   <see langword="true" /> if the field's <see cref="P:System.Web.UI.Design.IDataSourceFieldSchema.DataType" /> is numeric and the underlying field increments automatically as new rows are added; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000290 RID: 656
		bool Identity { get; }

		/// <summary>Gets a value indicating whether the field is editable.</summary>
		/// <returns>
		///   <see langword="true" /> if the field is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000291 RID: 657
		bool IsReadOnly { get; }

		/// <summary>Gets a value indicating whether values in the field are required to be unique.</summary>
		/// <returns>
		///   <see langword="true" /> if data in the field must be unique; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000292 RID: 658
		bool IsUnique { get; }

		/// <summary>Gets a value indicting the size of data that can be stored in the field.</summary>
		/// <returns>The number of bytes the field can store.</returns>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000293 RID: 659
		int Length { get; }

		/// <summary>Gets the name of the field.</summary>
		/// <returns>The name of the field.</returns>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000294 RID: 660
		string Name { get; }

		/// <summary>Gets a value indicating whether the field can accept <see langword="null" /> values.</summary>
		/// <returns>
		///   <see langword="true" /> if the field can accept <see langword="null" /> values; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000295 RID: 661
		bool Nullable { get; }

		/// <summary>Gets the maximum number of digits used to represent a numerical value in the field.</summary>
		/// <returns>The maximum number of digits used to represent the values of the field if the <see cref="P:System.Web.UI.Design.IDataSourceFieldSchema.DataType" /> property of the field represents a numeric type. If this property is not implemented, it should return -1.</returns>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000296 RID: 662
		int Precision { get; }

		/// <summary>Gets a value indicating whether the field is in the primary key.</summary>
		/// <returns>
		///   <see langword="true" /> if the field is in the primary key; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000297 RID: 663
		bool PrimaryKey { get; }

		/// <summary>Gets the number of decimal places to which numerical values in the field are resolved.</summary>
		/// <returns>If the <see cref="P:System.Web.UI.Design.IDataSourceFieldSchema.DataType" /> property of the field represents a numeric type, returns the number of decimal places to which values are resolved, otherwise <see langword="-1" />.</returns>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000298 RID: 664
		int Scale { get; }
	}
}
