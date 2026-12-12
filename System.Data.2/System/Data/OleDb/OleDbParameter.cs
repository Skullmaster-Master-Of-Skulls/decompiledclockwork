using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace System.Data.OleDb
{
	/// <summary>Represents a parameter to an <see cref="T:System.Data.OleDb.OleDbCommand" /> and optionally its mapping to a <see cref="T:System.Data.DataSet" /> column. This class cannot be inherited.</summary>
	// Token: 0x02000259 RID: 601
	[TypeConverter(typeof(OleDbParameter.OleDbParameterConverter))]
	public sealed class OleDbParameter : DbParameter, ICloneable, IDbDataParameter, IDataParameter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbParameter" /> class.</summary>
		// Token: 0x060025CA RID: 9674 RVA: 0x00101FEC File Offset: 0x001013EC
		public OleDbParameter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbParameter" /> class that uses the parameter name and the value of the new <see cref="T:System.Data.OleDb.OleDbParameter" />.</summary>
		/// <param name="name">The name of the parameter to map.</param>
		/// <param name="value">The value of the new <see cref="T:System.Data.OleDb.OleDbParameter" /> object.</param>
		// Token: 0x060025CB RID: 9675 RVA: 0x00102000 File Offset: 0x00101400
		public OleDbParameter(string name, object value)
			: this()
		{
			this.ParameterName = name;
			this.Value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbParameter" /> class that uses the parameter name and data type.</summary>
		/// <param name="name">The name of the parameter to map.</param>
		/// <param name="dataType">One of the <see cref="T:System.Data.OleDb.OleDbType" /> values.</param>
		/// <exception cref="T:System.ArgumentException">The value supplied in the <paramref name="dataType" /> parameter is an invalid back-end data type.</exception>
		// Token: 0x060025CC RID: 9676 RVA: 0x00102024 File Offset: 0x00101424
		public OleDbParameter(string name, OleDbType dataType)
			: this()
		{
			this.ParameterName = name;
			this.OleDbType = dataType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbParameter" /> class that uses the parameter name, data type, and length.</summary>
		/// <param name="name">The name of the parameter to map.</param>
		/// <param name="dataType">One of the <see cref="T:System.Data.OleDb.OleDbType" /> values.</param>
		/// <param name="size">The length of the parameter.</param>
		/// <exception cref="T:System.ArgumentException">The value supplied in the <paramref name="dataType" /> parameter is an invalid back-end data type.</exception>
		// Token: 0x060025CD RID: 9677 RVA: 0x00102048 File Offset: 0x00101448
		public OleDbParameter(string name, OleDbType dataType, int size)
			: this()
		{
			this.ParameterName = name;
			this.OleDbType = dataType;
			this.Size = size;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbParameter" /> class that uses the parameter name, data type, length, and source column name.</summary>
		/// <param name="name">The name of the parameter to map.</param>
		/// <param name="dataType">One of the <see cref="T:System.Data.OleDb.OleDbType" /> values.</param>
		/// <param name="size">The length of the parameter.</param>
		/// <param name="srcColumn">The name of the source column.</param>
		/// <exception cref="T:System.ArgumentException">The value supplied in the <paramref name="dataType" /> parameter is an invalid back-end data type.</exception>
		// Token: 0x060025CE RID: 9678 RVA: 0x00102070 File Offset: 0x00101470
		public OleDbParameter(string name, OleDbType dataType, int size, string srcColumn)
			: this()
		{
			this.ParameterName = name;
			this.OleDbType = dataType;
			this.Size = size;
			this.SourceColumn = srcColumn;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbParameter" /> class that uses the parameter name, data type, length, source column name, parameter direction, numeric precision, and other properties.</summary>
		/// <param name="parameterName">The name of the parameter.</param>
		/// <param name="dbType">One of the <see cref="T:System.Data.OleDb.OleDbType" /> values.</param>
		/// <param name="size">The length of the parameter.</param>
		/// <param name="direction">One of the <see cref="T:System.Data.ParameterDirection" /> values.</param>
		/// <param name="isNullable">
		///   <see langword="true" /> if the value of the field can be null; otherwise <see langword="false" />.</param>
		/// <param name="precision">The total number of digits to the left and right of the decimal point to which <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> is resolved.</param>
		/// <param name="scale">The total number of decimal places to which <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> is resolved.</param>
		/// <param name="srcColumn">The name of the source column.</param>
		/// <param name="srcVersion">One of the <see cref="T:System.Data.DataRowVersion" /> values.</param>
		/// <param name="value">An <see cref="T:System.Object" /> that is the value of the <see cref="T:System.Data.OleDb.OleDbParameter" />.</param>
		/// <exception cref="T:System.ArgumentException">The value supplied in the <paramref name="dataType" /> parameter is an invalid back-end data type.</exception>
		// Token: 0x060025CF RID: 9679 RVA: 0x001020A0 File Offset: 0x001014A0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public OleDbParameter(string parameterName, OleDbType dbType, int size, ParameterDirection direction, bool isNullable, byte precision, byte scale, string srcColumn, DataRowVersion srcVersion, object value)
			: this()
		{
			this.ParameterName = parameterName;
			this.OleDbType = dbType;
			this.Size = size;
			this.Direction = direction;
			this.IsNullable = isNullable;
			this.PrecisionInternal = precision;
			this.ScaleInternal = scale;
			this.SourceColumn = srcColumn;
			this.SourceVersion = srcVersion;
			this.Value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.OleDb.OleDbParameter" /> class that uses the parameter name, data type, length, source column name, parameter direction, numeric precision, and other properties.</summary>
		/// <param name="parameterName">The name of the parameter.</param>
		/// <param name="dbType">One of the <see cref="T:System.Data.OleDb.OleDbType" /> values.</param>
		/// <param name="size">The length of the parameter.</param>
		/// <param name="direction">One of the <see cref="T:System.Data.ParameterDirection" /> values.</param>
		/// <param name="precision">The total number of digits to the left and right of the decimal point to which <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> is resolved.</param>
		/// <param name="scale">The total number of decimal places to which <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> is resolved.</param>
		/// <param name="sourceColumn">The name of the source column.</param>
		/// <param name="sourceVersion">One of the <see cref="T:System.Data.DataRowVersion" /> values.</param>
		/// <param name="sourceColumnNullMapping">
		///   <see langword="true" /> if the source column is nullable; <see langword="false" /> if it is not.</param>
		/// <param name="value">An <see cref="T:System.Object" /> that is the value of the <see cref="T:System.Data.OleDb.OleDbParameter" />.</param>
		/// <exception cref="T:System.ArgumentException">The value supplied in the <paramref name="dataType" /> parameter is an invalid back-end data type.</exception>
		// Token: 0x060025D0 RID: 9680 RVA: 0x00102100 File Offset: 0x00101500
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public OleDbParameter(string parameterName, OleDbType dbType, int size, ParameterDirection direction, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, bool sourceColumnNullMapping, object value)
			: this()
		{
			this.ParameterName = parameterName;
			this.OleDbType = dbType;
			this.Size = size;
			this.Direction = direction;
			this.PrecisionInternal = precision;
			this.ScaleInternal = scale;
			this.SourceColumn = sourceColumn;
			this.SourceVersion = sourceVersion;
			this.SourceColumnNullMapping = sourceColumnNullMapping;
			this.Value = value;
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060025D1 RID: 9681 RVA: 0x00102160 File Offset: 0x00101560
		internal int ChangeID
		{
			get
			{
				return this._changeID;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.DbType" /> of the parameter.</summary>
		/// <returns>One of the <see cref="T:System.Data.DbType" /> values. The default is <see cref="F:System.Data.DbType.String" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property was not set to a valid <see cref="T:System.Data.DbType" />.</exception>
		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x00102174 File Offset: 0x00101574
		// (set) Token: 0x060025D3 RID: 9683 RVA: 0x00102194 File Offset: 0x00101594
		public override DbType DbType
		{
			get
			{
				return this.GetBindType(this.Value).enumDbType;
			}
			set
			{
				NativeDBType metaType = this._metaType;
				if (metaType == null || metaType.enumDbType != value)
				{
					this.PropertyTypeChanging();
					this._metaType = NativeDBType.FromDbType(value);
				}
			}
		}

		/// <summary>Resets the type associated with this <see cref="T:System.Data.OleDb.OleDbParameter" />.</summary>
		// Token: 0x060025D4 RID: 9684 RVA: 0x001021C8 File Offset: 0x001015C8
		public override void ResetDbType()
		{
			this.ResetOleDbType();
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.OleDb.OleDbType" /> of the parameter.</summary>
		/// <returns>The <see cref="T:System.Data.OleDb.OleDbType" /> of the parameter. The default is <see cref="F:System.Data.OleDb.OleDbType.VarWChar" />.</returns>
		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060025D5 RID: 9685 RVA: 0x001021DC File Offset: 0x001015DC
		// (set) Token: 0x060025D6 RID: 9686 RVA: 0x001021FC File Offset: 0x001015FC
		[DbProviderSpecificTypeProperty(true)]
		[ResDescription("OleDbParameter_OleDbType")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		public OleDbType OleDbType
		{
			get
			{
				return this.GetBindType(this.Value).enumOleDbType;
			}
			set
			{
				NativeDBType metaType = this._metaType;
				if (metaType == null || metaType.enumOleDbType != value)
				{
					this.PropertyTypeChanging();
					this._metaType = NativeDBType.FromDataType(value);
				}
			}
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x00102230 File Offset: 0x00101630
		private bool ShouldSerializeOleDbType()
		{
			return this._metaType != null;
		}

		/// <summary>Resets the type associated with this <see cref="T:System.Data.OleDb.OleDbParameter" />.</summary>
		// Token: 0x060025D8 RID: 9688 RVA: 0x00102248 File Offset: 0x00101648
		public void ResetOleDbType()
		{
			if (this._metaType != null)
			{
				this.PropertyTypeChanging();
				this._metaType = null;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Data.OleDb.OleDbParameter" />.</summary>
		/// <returns>The name of the <see cref="T:System.Data.OleDb.OleDbParameter" />. The default is an empty string ("").</returns>
		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060025D9 RID: 9689 RVA: 0x0010226C File Offset: 0x0010166C
		// (set) Token: 0x060025DA RID: 9690 RVA: 0x0010228C File Offset: 0x0010168C
		[ResDescription("DbParameter_ParameterName")]
		[ResCategory("DataCategory_Data")]
		public override string ParameterName
		{
			get
			{
				string parameterName = this._parameterName;
				if (parameterName == null)
				{
					return ADP.StrEmpty;
				}
				return parameterName;
			}
			set
			{
				if (this._parameterName != value)
				{
					this.PropertyChanging();
					this._parameterName = value;
				}
			}
		}

		/// <summary>Gets or sets the maximum number of digits used to represent the <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> property.</summary>
		/// <returns>The maximum number of digits used to represent the <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> property. The default value is 0, which indicates that the data provider sets the precision for <see cref="P:System.Data.OleDb.OleDbParameter.Value" />.</returns>
		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x060025DB RID: 9691 RVA: 0x001022B4 File Offset: 0x001016B4
		// (set) Token: 0x060025DC RID: 9692 RVA: 0x001022C8 File Offset: 0x001016C8
		[ResCategory("DataCategory_Data")]
		[DefaultValue(0)]
		[ResDescription("DbDataParameter_Precision")]
		public new byte Precision
		{
			get
			{
				return this.PrecisionInternal;
			}
			set
			{
				this.PrecisionInternal = value;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x060025DD RID: 9693 RVA: 0x001022DC File Offset: 0x001016DC
		// (set) Token: 0x060025DE RID: 9694 RVA: 0x00102304 File Offset: 0x00101704
		internal byte PrecisionInternal
		{
			get
			{
				byte b = this._precision;
				if (b == 0)
				{
					b = this.ValuePrecision(this.Value);
				}
				return b;
			}
			set
			{
				if (this._precision != value)
				{
					this.PropertyChanging();
					this._precision = value;
				}
			}
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x00102328 File Offset: 0x00101728
		private bool ShouldSerializePrecision()
		{
			return this._precision > 0;
		}

		/// <summary>Gets or sets the number of decimal places to which <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> is resolved.</summary>
		/// <returns>The number of decimal places to which <see cref="P:System.Data.OleDb.OleDbParameter.Value" /> is resolved. The default is 0.</returns>
		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x060025E0 RID: 9696 RVA: 0x00102340 File Offset: 0x00101740
		// (set) Token: 0x060025E1 RID: 9697 RVA: 0x00102354 File Offset: 0x00101754
		[ResDescription("DbDataParameter_Scale")]
		[DefaultValue(0)]
		[ResCategory("DataCategory_Data")]
		public new byte Scale
		{
			get
			{
				return this.ScaleInternal;
			}
			set
			{
				this.ScaleInternal = value;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060025E2 RID: 9698 RVA: 0x00102368 File Offset: 0x00101768
		// (set) Token: 0x060025E3 RID: 9699 RVA: 0x00102394 File Offset: 0x00101794
		internal byte ScaleInternal
		{
			get
			{
				byte b = this._scale;
				if (!this.ShouldSerializeScale(b))
				{
					b = this.ValueScale(this.Value);
				}
				return b;
			}
			set
			{
				if (this._scale != value || !this._hasScale)
				{
					this.PropertyChanging();
					this._scale = value;
					this._hasScale = true;
				}
			}
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x001023C8 File Offset: 0x001017C8
		private bool ShouldSerializeScale()
		{
			return this.ShouldSerializeScale(this._scale);
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x001023E4 File Offset: 0x001017E4
		private bool ShouldSerializeScale(byte scale)
		{
			return this._hasScale && (scale != 0 || this.ShouldSerializePrecision());
		}

		/// <summary>For a description of this member, see <see cref="M:System.ICloneable.Clone" />.</summary>
		/// <returns>A new <see cref="T:System.Object" /> that is a copy of this instance.</returns>
		// Token: 0x060025E6 RID: 9702 RVA: 0x00102408 File Offset: 0x00101808
		object ICloneable.Clone()
		{
			return new OleDbParameter(this);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x0010241C File Offset: 0x0010181C
		private void CloneHelper(OleDbParameter destination)
		{
			this.CloneHelperCore(destination);
			destination._metaType = this._metaType;
			destination._parameterName = this._parameterName;
			destination._precision = this._precision;
			destination._scale = this._scale;
			destination._hasScale = this._hasScale;
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x0010246C File Offset: 0x0010186C
		private void PropertyChanging()
		{
			this._changeID++;
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x00102488 File Offset: 0x00101888
		private void PropertyTypeChanging()
		{
			this.PropertyChanging();
			this._coerceMetaType = null;
			this.CoercedValue = null;
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x001024AC File Offset: 0x001018AC
		internal bool BindParameter(int index, Bindings bindings)
		{
			int changeID = this._changeID;
			object obj = this.Value;
			NativeDBType bindType = this.GetBindType(obj);
			if (bindType.enumOleDbType == OleDbType.Empty)
			{
				throw ODB.UninitializedParameters(index, bindType.enumOleDbType);
			}
			this._coerceMetaType = bindType;
			obj = OleDbParameter.CoerceValue(obj, bindType);
			this.CoercedValue = obj;
			ParameterDirection direction = this.Direction;
			byte b;
			if (this.ShouldSerializePrecision())
			{
				b = this.PrecisionInternal;
			}
			else
			{
				b = this.ValuePrecision(obj);
			}
			if (b == 0)
			{
				b = bindType.maxpre;
			}
			byte b2;
			if (this.ShouldSerializeScale())
			{
				b2 = this.ScaleInternal;
			}
			else
			{
				b2 = this.ValueScale(obj);
			}
			int num = (int)bindType.wType;
			int num2;
			int num3;
			if (bindType.islong)
			{
				num2 = ADP.PtrSize;
				if (this.ShouldSerializeSize())
				{
					num3 = this.Size;
				}
				else if (129 == bindType.dbType)
				{
					num3 = int.MaxValue;
				}
				else if (130 == bindType.dbType)
				{
					num3 = 1073741823;
				}
				else
				{
					num3 = int.MaxValue;
				}
				num |= 16384;
			}
			else if (bindType.IsVariableLength)
			{
				if (!this.ShouldSerializeSize() && ADP.IsDirection(this, ParameterDirection.Output))
				{
					throw ADP.UninitializedParameterSize(index, this._coerceMetaType.dataType);
				}
				bool flag;
				if (this.ShouldSerializeSize())
				{
					num3 = this.Size;
					flag = false;
				}
				else
				{
					num3 = this.ValueSize(obj);
					flag = true;
				}
				if (0 < num3)
				{
					if (130 == bindType.wType)
					{
						num2 = Math.Min(num3, 1073741822) * 2 + 2;
					}
					else
					{
						num2 = num3;
					}
					if (flag && 129 == bindType.dbType)
					{
						num3 = Math.Min(num3, 1073741822) * 2;
					}
					if (8192 < num2)
					{
						num2 = ADP.PtrSize;
						num |= 16384;
					}
				}
				else if (num3 == 0)
				{
					if (130 == num)
					{
						num2 = 2;
					}
					else
					{
						num2 = 0;
					}
				}
				else
				{
					if (-1 != num3)
					{
						throw ADP.InvalidSizeValue(num3);
					}
					num2 = ADP.PtrSize;
					num |= 16384;
				}
			}
			else
			{
				num2 = bindType.fixlen;
				num3 = num2;
			}
			bindings.CurrentIndex = index;
			bindings.DataSourceType = bindType.dbString.DangerousGetHandle();
			bindings.Name = ADP.PtrZero;
			bindings.ParamSize = new IntPtr(num3);
			bindings.Flags = OleDbParameter.GetBindFlags(direction);
			bindings.Ordinal = (IntPtr)(index + 1);
			bindings.Part = bindType.dbPart;
			bindings.ParamIO = OleDbParameter.GetBindDirection(direction);
			bindings.Precision = b;
			bindings.Scale = b2;
			bindings.DbType = num;
			bindings.MaxLen = num2;
			if (Bid.AdvancedOn)
			{
				Bid.Trace("<oledb.struct.tagDBPARAMBINDINFO|INFO|ADV> index=%d, parameterName='%ls'\n", index, this.ParameterName);
				Bid.Trace("<oledb.struct.tagDBBINDING|INFO|ADV>\n");
			}
			return this.IsParameterComputed();
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x0010273C File Offset: 0x00101B3C
		private static object CoerceValue(object value, NativeDBType destinationType)
		{
			if (value != null && DBNull.Value != value && typeof(object) != destinationType.dataType)
			{
				Type type = value.GetType();
				if (type != destinationType.dataType)
				{
					try
					{
						if (!(typeof(string) == destinationType.dataType) || !(typeof(char[]) == type))
						{
							if (6 == destinationType.dbType && typeof(string) == type)
							{
								value = decimal.Parse((string)value, NumberStyles.Currency, null);
							}
							else
							{
								value = Convert.ChangeType(value, destinationType.dataType, null);
							}
						}
					}
					catch (Exception ex)
					{
						if (!ADP.IsCatchableExceptionType(ex))
						{
							throw;
						}
						throw ADP.ParameterConversionFailed(value, destinationType.dataType, ex);
					}
				}
			}
			return value;
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x00102834 File Offset: 0x00101C34
		private NativeDBType GetBindType(object value)
		{
			NativeDBType nativeDBType = this._metaType;
			if (nativeDBType == null)
			{
				if (ADP.IsNull(value))
				{
					nativeDBType = NativeDBType.Default;
				}
				else
				{
					nativeDBType = NativeDBType.FromSystemType(value);
				}
			}
			return nativeDBType;
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x00102864 File Offset: 0x00101C64
		internal object GetCoercedValue()
		{
			object obj = this.CoercedValue;
			if (obj == null)
			{
				obj = OleDbParameter.CoerceValue(this.Value, this._coerceMetaType);
				this.CoercedValue = obj;
			}
			return obj;
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x00102898 File Offset: 0x00101C98
		internal bool IsParameterComputed()
		{
			NativeDBType metaType = this._metaType;
			return metaType == null || (!this.ShouldSerializeSize() && metaType.IsVariableLength) || 14 == metaType.dbType || (131 == metaType.dbType && (!this.ShouldSerializeScale() || !this.ShouldSerializePrecision()));
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x001028F0 File Offset: 0x00101CF0
		internal void Prepare(OleDbCommand cmd)
		{
			if (this._metaType == null)
			{
				throw ADP.PrepareParameterType(cmd);
			}
			if (!this.ShouldSerializeSize() && this._metaType.IsVariableLength)
			{
				throw ADP.PrepareParameterSize(cmd);
			}
			if (!this.ShouldSerializePrecision() && !this.ShouldSerializeScale() && (14 == this._metaType.wType || 131 == this._metaType.wType))
			{
				throw ADP.PrepareParameterScale(cmd, this._metaType.wType.ToString("G", CultureInfo.InvariantCulture));
			}
		}

		/// <summary>Gets or sets the value of the parameter.</summary>
		/// <returns>An <see cref="T:System.Object" /> that is the value of the parameter. The default value is null.</returns>
		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x00102980 File Offset: 0x00101D80
		// (set) Token: 0x060025F1 RID: 9713 RVA: 0x00102994 File Offset: 0x00101D94
		[RefreshProperties(RefreshProperties.All)]
		[TypeConverter(typeof(StringConverter))]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbParameter_Value")]
		public override object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._coercedValue = null;
				this._value = value;
			}
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x001029B0 File Offset: 0x00101DB0
		private byte ValuePrecision(object value)
		{
			return this.ValuePrecisionCore(value);
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x001029C4 File Offset: 0x00101DC4
		private byte ValueScale(object value)
		{
			return this.ValueScaleCore(value);
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x001029D8 File Offset: 0x00101DD8
		private int ValueSize(object value)
		{
			return this.ValueSizeCore(value);
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x001029EC File Offset: 0x00101DEC
		private static int GetBindDirection(ParameterDirection direction)
		{
			return (int)(ParameterDirection.InputOutput & direction);
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x001029FC File Offset: 0x00101DFC
		private static int GetBindFlags(ParameterDirection direction)
		{
			return (int)(ParameterDirection.InputOutput & direction);
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x00102A0C File Offset: 0x00101E0C
		private OleDbParameter(OleDbParameter source)
			: this()
		{
			ADP.CheckArgumentNull(source, "source");
			source.CloneHelper(this);
			ICloneable cloneable = this._value as ICloneable;
			if (cloneable != null)
			{
				this._value = cloneable.Clone();
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x060025F8 RID: 9720 RVA: 0x00102A4C File Offset: 0x00101E4C
		// (set) Token: 0x060025F9 RID: 9721 RVA: 0x00102A60 File Offset: 0x00101E60
		private object CoercedValue
		{
			get
			{
				return this._coercedValue;
			}
			set
			{
				this._coercedValue = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the parameter is input-only, output-only, bidirectional, or a stored procedure return-value parameter.</summary>
		/// <returns>One of the <see cref="T:System.Data.ParameterDirection" /> values. The default is <see langword="Input" />.</returns>
		/// <exception cref="T:System.ArgumentException">The property was not set to one of the valid <see cref="T:System.Data.ParameterDirection" /> values.</exception>
		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x00102A74 File Offset: 0x00101E74
		// (set) Token: 0x060025FB RID: 9723 RVA: 0x00102A90 File Offset: 0x00101E90
		[ResDescription("DbParameter_Direction")]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		public override ParameterDirection Direction
		{
			get
			{
				ParameterDirection direction = this._direction;
				if (direction == (ParameterDirection)0)
				{
					return ParameterDirection.Input;
				}
				return direction;
			}
			set
			{
				if (this._direction == value)
				{
					return;
				}
				if (value - ParameterDirection.Input <= 2 || value == ParameterDirection.ReturnValue)
				{
					this.PropertyChanging();
					this._direction = value;
					return;
				}
				throw ADP.InvalidParameterDirection(value);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the parameter accepts null values.</summary>
		/// <returns>
		///   <see langword="true" /> if null values are accepted; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x060025FC RID: 9724 RVA: 0x00102AC8 File Offset: 0x00101EC8
		// (set) Token: 0x060025FD RID: 9725 RVA: 0x00102ADC File Offset: 0x00101EDC
		public override bool IsNullable
		{
			get
			{
				return this._isNullable;
			}
			set
			{
				this._isNullable = value;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x00102AF0 File Offset: 0x00101EF0
		internal int Offset
		{
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the maximum size, in bytes, of the data within the column.</summary>
		/// <returns>The maximum size, in bytes, of the data within the column. The default value is inferred from the parameter value.</returns>
		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x060025FF RID: 9727 RVA: 0x00102B00 File Offset: 0x00101F00
		// (set) Token: 0x06002600 RID: 9728 RVA: 0x00102B28 File Offset: 0x00101F28
		[ResDescription("DbParameter_Size")]
		[ResCategory("DataCategory_Data")]
		public override int Size
		{
			get
			{
				int num = this._size;
				if (num == 0)
				{
					num = this.ValueSize(this.Value);
				}
				return num;
			}
			set
			{
				if (this._size != value)
				{
					if (value < -1)
					{
						throw ADP.InvalidSizeValue(value);
					}
					this.PropertyChanging();
					this._size = value;
				}
			}
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x00102B58 File Offset: 0x00101F58
		private void ResetSize()
		{
			if (this._size != 0)
			{
				this.PropertyChanging();
				this._size = 0;
			}
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x00102B7C File Offset: 0x00101F7C
		private bool ShouldSerializeSize()
		{
			return this._size != 0;
		}

		/// <summary>Gets or sets the name of the source column mapped to the <see cref="T:System.Data.DataSet" /> and used for loading or returning the <see cref="P:System.Data.OleDb.OleDbParameter.Value" />.</summary>
		/// <returns>The name of the source column mapped to the <see cref="T:System.Data.DataSet" />. The default is an empty string.</returns>
		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x00102B94 File Offset: 0x00101F94
		// (set) Token: 0x06002604 RID: 9732 RVA: 0x00102BB4 File Offset: 0x00101FB4
		[ResDescription("DbParameter_SourceColumn")]
		[ResCategory("DataCategory_Update")]
		public override string SourceColumn
		{
			get
			{
				string sourceColumn = this._sourceColumn;
				if (sourceColumn == null)
				{
					return ADP.StrEmpty;
				}
				return sourceColumn;
			}
			set
			{
				this._sourceColumn = value;
			}
		}

		/// <summary>Sets or gets a value which indicates whether the source column is nullable. This allows <see cref="T:System.Data.Common.DbCommandBuilder" /> to correctly generate Update statements for nullable columns.</summary>
		/// <returns>
		///   <see langword="true" /> if the source column is nullable; <see langword="false" /> if it is not.</returns>
		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x00102BC8 File Offset: 0x00101FC8
		// (set) Token: 0x06002606 RID: 9734 RVA: 0x00102BDC File Offset: 0x00101FDC
		public override bool SourceColumnNullMapping
		{
			get
			{
				return this._sourceColumnNullMapping;
			}
			set
			{
				this._sourceColumnNullMapping = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.DataRowVersion" /> to use when you load <see cref="P:System.Data.OleDb.OleDbParameter.Value" />.</summary>
		/// <returns>One of the <see cref="T:System.Data.DataRowVersion" /> values. The default is <see langword="Current" />.</returns>
		/// <exception cref="T:System.ArgumentException">The property was not set to one of the <see cref="T:System.Data.DataRowVersion" /> values.</exception>
		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06002607 RID: 9735 RVA: 0x00102BF0 File Offset: 0x00101FF0
		// (set) Token: 0x06002608 RID: 9736 RVA: 0x00102C10 File Offset: 0x00102010
		[ResCategory("DataCategory_Update")]
		[ResDescription("DbParameter_SourceVersion")]
		public override DataRowVersion SourceVersion
		{
			get
			{
				DataRowVersion sourceVersion = this._sourceVersion;
				if (sourceVersion == (DataRowVersion)0)
				{
					return DataRowVersion.Current;
				}
				return sourceVersion;
			}
			set
			{
				if (value <= DataRowVersion.Current)
				{
					if (value != DataRowVersion.Original && value != DataRowVersion.Current)
					{
						goto IL_0032;
					}
				}
				else if (value != DataRowVersion.Proposed && value != DataRowVersion.Default)
				{
					goto IL_0032;
				}
				this._sourceVersion = value;
				return;
				IL_0032:
				throw ADP.InvalidDataRowVersion(value);
			}
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x00102C58 File Offset: 0x00102058
		private void CloneHelperCore(OleDbParameter destination)
		{
			destination._value = this._value;
			destination._direction = this._direction;
			destination._size = this._size;
			destination._sourceColumn = this._sourceColumn;
			destination._sourceVersion = this._sourceVersion;
			destination._sourceColumnNullMapping = this._sourceColumnNullMapping;
			destination._isNullable = this._isNullable;
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x00102CBC File Offset: 0x001020BC
		internal void CopyTo(DbParameter destination)
		{
			ADP.CheckArgumentNull(destination, "destination");
			this.CloneHelper((OleDbParameter)destination);
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x00102CE0 File Offset: 0x001020E0
		internal object CompareExchangeParent(object value, object comparand)
		{
			object parent = this._parent;
			if (comparand == parent)
			{
				this._parent = value;
			}
			return parent;
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x00102D00 File Offset: 0x00102100
		internal void ResetParent()
		{
			this._parent = null;
		}

		/// <summary>Gets a string that contains the <see cref="P:System.Data.OleDb.OleDbParameter.ParameterName" />.</summary>
		/// <returns>A string that contains the <see cref="P:System.Data.OleDb.OleDbParameter.ParameterName" />.</returns>
		// Token: 0x0600260D RID: 9741 RVA: 0x00102D14 File Offset: 0x00102114
		public override string ToString()
		{
			return this.ParameterName;
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x00102D28 File Offset: 0x00102128
		private byte ValuePrecisionCore(object value)
		{
			if (value is decimal)
			{
				return ((decimal)value).Precision;
			}
			return 0;
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x00102D54 File Offset: 0x00102154
		private byte ValueScaleCore(object value)
		{
			if (value is decimal)
			{
				return (byte)((decimal.GetBits((decimal)value)[3] & 16711680) >> 16);
			}
			return 0;
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x00102D84 File Offset: 0x00102184
		private int ValueSizeCore(object value)
		{
			if (!ADP.IsNull(value))
			{
				string text = value as string;
				if (text != null)
				{
					return text.Length;
				}
				byte[] array = value as byte[];
				if (array != null)
				{
					return array.Length;
				}
				char[] array2 = value as char[];
				if (array2 != null)
				{
					return array2.Length;
				}
				if (value is byte || value is char)
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x04001756 RID: 5974
		private NativeDBType _metaType;

		// Token: 0x04001757 RID: 5975
		private int _changeID;

		// Token: 0x04001758 RID: 5976
		private string _parameterName;

		// Token: 0x04001759 RID: 5977
		private byte _precision;

		// Token: 0x0400175A RID: 5978
		private byte _scale;

		// Token: 0x0400175B RID: 5979
		private bool _hasScale;

		// Token: 0x0400175C RID: 5980
		private NativeDBType _coerceMetaType;

		// Token: 0x0400175D RID: 5981
		private object _value;

		// Token: 0x0400175E RID: 5982
		private object _parent;

		// Token: 0x0400175F RID: 5983
		private ParameterDirection _direction;

		// Token: 0x04001760 RID: 5984
		private int _size;

		// Token: 0x04001761 RID: 5985
		private string _sourceColumn;

		// Token: 0x04001762 RID: 5986
		private DataRowVersion _sourceVersion;

		// Token: 0x04001763 RID: 5987
		private bool _sourceColumnNullMapping;

		// Token: 0x04001764 RID: 5988
		private bool _isNullable;

		// Token: 0x04001765 RID: 5989
		private object _coercedValue;

		// Token: 0x02000405 RID: 1029
		internal sealed class OleDbParameterConverter : ExpandableObjectConverter
		{
			// Token: 0x060035DB RID: 13787 RVA: 0x00147300 File Offset: 0x00146700
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x060035DC RID: 13788 RVA: 0x0014732C File Offset: 0x0014672C
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (null == destinationType)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType && value is OleDbParameter)
				{
					return this.ConvertToInstanceDescriptor(value as OleDbParameter);
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x060035DD RID: 13789 RVA: 0x00147384 File Offset: 0x00146784
			private InstanceDescriptor ConvertToInstanceDescriptor(OleDbParameter p)
			{
				int num = 0;
				if (p.ShouldSerializeOleDbType())
				{
					num |= 1;
				}
				if (p.ShouldSerializeSize())
				{
					num |= 2;
				}
				if (!ADP.IsEmpty(p.SourceColumn))
				{
					num |= 4;
				}
				if (p.Value != null)
				{
					num |= 8;
				}
				if (ParameterDirection.Input != p.Direction || p.IsNullable || p.ShouldSerializePrecision() || p.ShouldSerializeScale() || DataRowVersion.Current != p.SourceVersion)
				{
					num |= 16;
				}
				if (p.SourceColumnNullMapping)
				{
					num |= 32;
				}
				Type[] array;
				object[] array2;
				switch (num)
				{
				case 0:
				case 1:
					array = new Type[]
					{
						typeof(string),
						typeof(OleDbType)
					};
					array2 = new object[] { p.ParameterName, p.OleDbType };
					break;
				case 2:
				case 3:
					array = new Type[]
					{
						typeof(string),
						typeof(OleDbType),
						typeof(int)
					};
					array2 = new object[] { p.ParameterName, p.OleDbType, p.Size };
					break;
				case 4:
				case 5:
				case 6:
				case 7:
					array = new Type[]
					{
						typeof(string),
						typeof(OleDbType),
						typeof(int),
						typeof(string)
					};
					array2 = new object[] { p.ParameterName, p.OleDbType, p.Size, p.SourceColumn };
					break;
				case 8:
					array = new Type[]
					{
						typeof(string),
						typeof(object)
					};
					array2 = new object[] { p.ParameterName, p.Value };
					break;
				default:
					if ((32 & num) == 0)
					{
						array = new Type[]
						{
							typeof(string),
							typeof(OleDbType),
							typeof(int),
							typeof(ParameterDirection),
							typeof(bool),
							typeof(byte),
							typeof(byte),
							typeof(string),
							typeof(DataRowVersion),
							typeof(object)
						};
						array2 = new object[] { p.ParameterName, p.OleDbType, p.Size, p.Direction, p.IsNullable, p.PrecisionInternal, p.ScaleInternal, p.SourceColumn, p.SourceVersion, p.Value };
					}
					else
					{
						array = new Type[]
						{
							typeof(string),
							typeof(OleDbType),
							typeof(int),
							typeof(ParameterDirection),
							typeof(byte),
							typeof(byte),
							typeof(string),
							typeof(DataRowVersion),
							typeof(bool),
							typeof(object)
						};
						array2 = new object[] { p.ParameterName, p.OleDbType, p.Size, p.Direction, p.PrecisionInternal, p.ScaleInternal, p.SourceColumn, p.SourceVersion, p.SourceColumnNullMapping, p.Value };
					}
					break;
				}
				ConstructorInfo constructor = typeof(OleDbParameter).GetConstructor(array);
				return new InstanceDescriptor(constructor, array2);
			}
		}
	}
}
