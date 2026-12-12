using System;
using System.ComponentModel;

namespace System.Data.Common
{
	/// <summary>Implements <see cref="T:System.Data.IDataRecord" /> and <see cref="T:System.ComponentModel.ICustomTypeDescriptor" />, and provides data binding support for <see cref="T:System.Data.Common.DbEnumerator" />.</summary>
	// Token: 0x020002F0 RID: 752
	public abstract class DbDataRecord : ICustomTypeDescriptor, IDataRecord
	{
		/// <summary>Indicates the number of fields within the current record. This property is read-only.</summary>
		/// <returns>The number of fields within the current record.</returns>
		/// <exception cref="T:System.NotSupportedException">Not connected to a data source to read from.</exception>
		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06002FFA RID: 12282
		public abstract int FieldCount { get; }

		/// <summary>Indicates the value at the specified column in its native format given the column ordinal. This property is read-only.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value at the specified column in its native format.</returns>
		// Token: 0x170007CD RID: 1997
		public abstract object this[int i] { get; }

		/// <summary>Indicates the value at the specified column in its native format given the column name. This property is read-only.</summary>
		/// <param name="name">The column name.</param>
		/// <returns>The value at the specified column in its native format.</returns>
		// Token: 0x170007CE RID: 1998
		public abstract object this[string name] { get; }

		/// <summary>Returns the value of the specified column as a Boolean.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>
		///   <see langword="true" /> if the Boolean is <see langword="true" />; otherwise <see langword="false" />.</returns>
		// Token: 0x06002FFD RID: 12285
		public abstract bool GetBoolean(int i);

		/// <summary>Returns the value of the specified column as a byte.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06002FFE RID: 12286
		public abstract byte GetByte(int i);

		/// <summary>Returns the value of the specified column as a byte array.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <param name="dataIndex">The index within the field from which to start the read operation.</param>
		/// <param name="buffer">The buffer into which to read the stream of bytes.</param>
		/// <param name="bufferIndex">The index for <paramref name="buffer" /> to start the read operation.</param>
		/// <param name="length">The number of bytes to read.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06002FFF RID: 12287
		public abstract long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length);

		/// <summary>Returns the value of the specified column as a character.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06003000 RID: 12288
		public abstract char GetChar(int i);

		/// <summary>Returns the value of the specified column as a character array.</summary>
		/// <param name="i">Column ordinal.</param>
		/// <param name="dataIndex">Buffer to copy data into.</param>
		/// <param name="buffer">Maximum length to copy into the buffer.</param>
		/// <param name="bufferIndex">Point to start from within the buffer.</param>
		/// <param name="length">Point to start from within the source data.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06003001 RID: 12289
		public abstract long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length);

		/// <summary>Not currently supported.</summary>
		/// <param name="i">Not currently supported.</param>
		/// <returns>Not currently supported.</returns>
		// Token: 0x06003002 RID: 12290 RVA: 0x0012DEC4 File Offset: 0x0012D2C4
		public IDataReader GetData(int i)
		{
			return this.GetDbDataReader(i);
		}

		/// <summary>Returns a <see cref="T:System.Data.Common.DbDataReader" /> object for the requested column ordinal that can be overridden with a provider-specific implementation.</summary>
		/// <param name="i">The zero-based column ordinal.</param>
		/// <returns>A <see cref="T:System.Data.Common.DbDataReader" /> object.</returns>
		// Token: 0x06003003 RID: 12291 RVA: 0x0012DED8 File Offset: 0x0012D2D8
		protected virtual DbDataReader GetDbDataReader(int i)
		{
			throw ADP.NotSupported();
		}

		/// <summary>Returns the name of the back-end data type.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The name of the back-end data type.</returns>
		// Token: 0x06003004 RID: 12292
		public abstract string GetDataTypeName(int i);

		/// <summary>Returns the value of the specified column as a <see cref="T:System.DateTime" /> object.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06003005 RID: 12293
		public abstract DateTime GetDateTime(int i);

		/// <summary>Returns the value of the specified column as a <see cref="T:System.Decimal" /> object.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06003006 RID: 12294
		public abstract decimal GetDecimal(int i);

		/// <summary>Returns the value of the specified column as a double-precision floating-point number.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06003007 RID: 12295
		public abstract double GetDouble(int i);

		/// <summary>Returns the <see cref="T:System.Type" /> that is the data type of the object.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The <see cref="T:System.Type" /> that is the data type of the object.</returns>
		// Token: 0x06003008 RID: 12296
		public abstract Type GetFieldType(int i);

		/// <summary>Returns the value of the specified column as a single-precision floating-point number.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06003009 RID: 12297
		public abstract float GetFloat(int i);

		/// <summary>Returns the GUID value of the specified field.</summary>
		/// <param name="i">The index of the field to return.</param>
		/// <returns>The GUID value of the specified field.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index passed was outside the range of 0 through <see cref="P:System.Data.IDataRecord.FieldCount" />.</exception>
		// Token: 0x0600300A RID: 12298
		public abstract Guid GetGuid(int i);

		/// <summary>Returns the value of the specified column as a 16-bit signed integer.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x0600300B RID: 12299
		public abstract short GetInt16(int i);

		/// <summary>Returns the value of the specified column as a 32-bit signed integer.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x0600300C RID: 12300
		public abstract int GetInt32(int i);

		/// <summary>Returns the value of the specified column as a 64-bit signed integer.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x0600300D RID: 12301
		public abstract long GetInt64(int i);

		/// <summary>Returns the name of the specified column.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The name of the specified column.</returns>
		// Token: 0x0600300E RID: 12302
		public abstract string GetName(int i);

		/// <summary>Returns the column ordinal, given the name of the column.</summary>
		/// <param name="name">The name of the column.</param>
		/// <returns>The column ordinal.</returns>
		// Token: 0x0600300F RID: 12303
		public abstract int GetOrdinal(string name);

		/// <summary>Returns the value of the specified column as a string.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value of the specified column.</returns>
		// Token: 0x06003010 RID: 12304
		public abstract string GetString(int i);

		/// <summary>Returns the value at the specified column in its native format.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>The value to return.</returns>
		// Token: 0x06003011 RID: 12305
		public abstract object GetValue(int i);

		/// <summary>Populates an array of objects with the column values of the current record.</summary>
		/// <param name="values">An array of <see cref="T:System.Object" /> to copy the attribute fields into.</param>
		/// <returns>The number of instances of <see cref="T:System.Object" /> in the array.</returns>
		// Token: 0x06003012 RID: 12306
		public abstract int GetValues(object[] values);

		/// <summary>Used to indicate nonexistent values.</summary>
		/// <param name="i">The column ordinal.</param>
		/// <returns>
		///   <see langword="true" /> if the specified column is equivalent to <see cref="T:System.DBNull" />; otherwise <see langword="false" />.</returns>
		// Token: 0x06003013 RID: 12307
		public abstract bool IsDBNull(int i);

		/// <summary>Returns a collection of custom attributes for this instance of a component.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> that contains the attributes for this object.</returns>
		// Token: 0x06003014 RID: 12308 RVA: 0x0012DEEC File Offset: 0x0012D2EC
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return new AttributeCollection(null);
		}

		/// <summary>Returns the class name of this instance of a component.</summary>
		/// <returns>The class name of the object, or <see langword="null" /> if the class does not have a name.</returns>
		// Token: 0x06003015 RID: 12309 RVA: 0x0012DF00 File Offset: 0x0012D300
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		/// <summary>Returns the name of this instance of a component.</summary>
		/// <returns>The name of the object, or <see langword="null" /> if the object does not have a name.</returns>
		// Token: 0x06003016 RID: 12310 RVA: 0x0012DF10 File Offset: 0x0012D310
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		/// <summary>Returns a type converter for this instance of a component.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> that is the converter for this object, or <see langword="null" /> if there is no <see cref="T:System.ComponentModel.TypeConverter" /> for this object.</returns>
		// Token: 0x06003017 RID: 12311 RVA: 0x0012DF20 File Offset: 0x0012D320
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		/// <summary>Returns the default event for this instance of a component.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptor" /> that represents the default event for this object, or <see langword="null" /> if this object does not have events.</returns>
		// Token: 0x06003018 RID: 12312 RVA: 0x0012DF30 File Offset: 0x0012D330
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		/// <summary>Returns the default property for this instance of a component.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the default property for this object, or <see langword="null" /> if this object does not have properties.</returns>
		// Token: 0x06003019 RID: 12313 RVA: 0x0012DF40 File Offset: 0x0012D340
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		/// <summary>Returns an editor of the specified type for this instance of a component.</summary>
		/// <param name="editorBaseType">A <see cref="T:System.Type" /> that represents the editor for this object.</param>
		/// <returns>An <see cref="T:System.Object" /> of the specified type that is the editor for this object, or <see langword="null" /> if the editor cannot be found.</returns>
		// Token: 0x0600301A RID: 12314 RVA: 0x0012DF50 File Offset: 0x0012D350
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		/// <summary>Returns the events for this instance of a component.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptorCollection" /> that represents the events for this component instance.</returns>
		// Token: 0x0600301B RID: 12315 RVA: 0x0012DF60 File Offset: 0x0012D360
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return new EventDescriptorCollection(null);
		}

		/// <summary>Returns the events for this instance of a component using the specified attribute array as a filter.</summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that is used as a filter.</param>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptorCollection" /> that represents the filtered events for this component instance.</returns>
		// Token: 0x0600301C RID: 12316 RVA: 0x0012DF74 File Offset: 0x0012D374
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		/// <summary>Returns the properties for this instance of a component.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the properties for this component instance.</returns>
		// Token: 0x0600301D RID: 12317 RVA: 0x0012DF88 File Offset: 0x0012D388
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		/// <summary>Returns the properties for this instance of a component using the attribute array as a filter.</summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that is used as a filter.</param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the filtered properties for this component instance.</returns>
		// Token: 0x0600301E RID: 12318 RVA: 0x0012DF9C File Offset: 0x0012D39C
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			return new PropertyDescriptorCollection(null);
		}

		/// <summary>Returns an object that contains the property described by the specified property descriptor.</summary>
		/// <param name="pd">A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the property whose owner is to be found.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the owner of the specified property.</returns>
		// Token: 0x0600301F RID: 12319 RVA: 0x0012DFB0 File Offset: 0x0012D3B0
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}
	}
}
