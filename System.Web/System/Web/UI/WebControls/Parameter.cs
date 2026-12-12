using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides a mechanism that data source controls use to bind to application variables, user identities and choices, and other data. Serves as the base class for all ASP.NET parameter types. </summary>
	// Token: 0x0200049B RID: 1179
	[DefaultProperty("DefaultValue")]
	public class Parameter : ICloneable, IStateManager
	{
		/// <summary>Initializes a new default instance of the <see cref="T:System.Web.UI.WebControls.Parameter" /> class.</summary>
		// Token: 0x06003A9C RID: 15004 RVA: 0x000030B5 File Offset: 0x000012B5
		public Parameter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Parameter" /> class, using the specified name.</summary>
		/// <param name="name">The name of the parameter. </param>
		// Token: 0x06003A9D RID: 15005 RVA: 0x000BE2B0 File Offset: 0x000BC4B0
		public Parameter(string name)
		{
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Parameter" /> class, using the specified name and database type.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="dbType">The database type of the parameter. </param>
		// Token: 0x06003A9E RID: 15006 RVA: 0x000BE2BF File Offset: 0x000BC4BF
		public Parameter(string name, DbType dbType)
		{
			this.Name = name;
			this.DbType = dbType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Parameter" /> class, using the specified name, the specified database type, and the specified value for its <see cref="P:System.Web.UI.WebControls.Parameter.DefaultValue" /> property.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.UI.WebControls.Parameter" /> instance. </param>
		/// <param name="dbType">The database type of the <see cref="T:System.Web.UI.WebControls.Parameter" /> instance. </param>
		/// <param name="defaultValue">The default value for the <see cref="T:System.Web.UI.WebControls.Parameter" /> instance, if the <see cref="T:System.Web.UI.WebControls.Parameter" /> is bound to a value that is not yet initialized when <see cref="M:System.Web.UI.WebControls.Parameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> is called. </param>
		// Token: 0x06003A9F RID: 15007 RVA: 0x000BE2D5 File Offset: 0x000BC4D5
		public Parameter(string name, DbType dbType, string defaultValue)
		{
			this.Name = name;
			this.DbType = dbType;
			this.DefaultValue = defaultValue;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Parameter" /> class, using the specified name and type.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="type">A <see cref="T:System.TypeCode" /> that describes the type of the parameter. </param>
		// Token: 0x06003AA0 RID: 15008 RVA: 0x000BE2F2 File Offset: 0x000BC4F2
		public Parameter(string name, TypeCode type)
		{
			this.Name = name;
			this.Type = type;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Parameter" /> class, using the specified name, the specified type, and the specified string for its <see cref="P:System.Web.UI.WebControls.Parameter.DefaultValue" /> property.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="type">A <see cref="T:System.TypeCode" /> that describes the type of the parameter. </param>
		/// <param name="defaultValue">A string that serves as a default value for the parameter, if the <see cref="T:System.Web.UI.WebControls.Parameter" /> is bound to a value that is not yet initialized when <see cref="M:System.Web.UI.WebControls.Parameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> is called. </param>
		// Token: 0x06003AA1 RID: 15009 RVA: 0x000BE308 File Offset: 0x000BC508
		public Parameter(string name, TypeCode type, string defaultValue)
		{
			this.Name = name;
			this.Type = type;
			this.DefaultValue = defaultValue;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Parameter" /> class with the values of the original, specified instance.</summary>
		/// <param name="original">A <see cref="T:System.Web.UI.WebControls.Parameter" /> instance from which the current instance is initialized. </param>
		// Token: 0x06003AA2 RID: 15010 RVA: 0x000BE328 File Offset: 0x000BC528
		protected Parameter(Parameter original)
		{
			this.DefaultValue = original.DefaultValue;
			this.Direction = original.Direction;
			this.Name = original.Name;
			this.ConvertEmptyStringToNull = original.ConvertEmptyStringToNull;
			this.Size = original.Size;
			this.Type = original.Type;
			this.DbType = original.DbType;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.Parameter" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the data source view is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06003AA3 RID: 15011 RVA: 0x000BE38F File Offset: 0x000BC58F
		protected bool IsTrackingViewState
		{
			get
			{
				return this._tracking;
			}
		}

		/// <summary>Gets or sets the database type of the parameter.</summary>
		/// <returns>The database type of the <see cref="T:System.Web.UI.WebControls.Parameter" /> instance. The default value is <see cref="F:System.Data.DbType.Object" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">An attempt was made to set this property to a value that is not in the <see cref="T:System.Data.DbType" /> enumeration.</exception>
		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06003AA4 RID: 15012 RVA: 0x000BE398 File Offset: 0x000BC598
		// (set) Token: 0x06003AA5 RID: 15013 RVA: 0x000BE3C2 File Offset: 0x000BC5C2
		[DefaultValue(DbType.Object)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_DbType")]
		public DbType DbType
		{
			get
			{
				object obj = this.ViewState["DbType"];
				if (obj == null)
				{
					return DbType.Object;
				}
				return (DbType)obj;
			}
			set
			{
				if (value < DbType.AnsiString || value > DbType.DateTimeOffset)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.DbType != value)
				{
					this.ViewState["DbType"] = value;
					this.OnParameterChanged();
				}
			}
		}

		/// <summary>Specifies a default value for the parameter, should the value that the parameter is bound to be uninitialized when the <see cref="M:System.Web.UI.WebControls.Parameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> method is called.</summary>
		/// <returns>A string that serves as a default value for the <see cref="T:System.Web.UI.WebControls.Parameter" /> when the value it is bound to cannot be resolved or is uninitialized.</returns>
		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06003AA6 RID: 15014 RVA: 0x000BE400 File Offset: 0x000BC600
		// (set) Token: 0x06003AA7 RID: 15015 RVA: 0x000BE424 File Offset: 0x000BC624
		[DefaultValue(null)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_DefaultValue")]
		public string DefaultValue
		{
			get
			{
				object obj = this.ViewState["DefaultValue"];
				return obj as string;
			}
			set
			{
				if (this.DefaultValue != value)
				{
					this.ViewState["DefaultValue"] = value;
					this.OnParameterChanged();
				}
			}
		}

		/// <summary>Indicates whether the <see cref="T:System.Web.UI.WebControls.Parameter" /> object is used to bind a value to a control, or the control can be used to change the value.</summary>
		/// <returns>One of the <see cref="T:System.Data.ParameterDirection" /> values. <see cref="P:System.Web.UI.WebControls.Parameter.Direction" /> is set to <see cref="F:System.Data.ParameterDirection.Input" /> by default.</returns>
		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06003AA8 RID: 15016 RVA: 0x000BE44C File Offset: 0x000BC64C
		// (set) Token: 0x06003AA9 RID: 15017 RVA: 0x000BE475 File Offset: 0x000BC675
		[DefaultValue(ParameterDirection.Input)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_Direction")]
		public ParameterDirection Direction
		{
			get
			{
				object obj = this.ViewState["Direction"];
				if (obj == null)
				{
					return ParameterDirection.Input;
				}
				return (ParameterDirection)obj;
			}
			set
			{
				if (this.Direction != value)
				{
					this.ViewState["Direction"] = value;
					this.OnParameterChanged();
				}
			}
		}

		/// <summary>Gets or sets the name of the parameter.</summary>
		/// <returns>The name of the parameter. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06003AAA RID: 15018 RVA: 0x000BE49C File Offset: 0x000BC69C
		// (set) Token: 0x06003AAB RID: 15019 RVA: 0x000BE4C9 File Offset: 0x000BC6C9
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_Name")]
		public string Name
		{
			get
			{
				object obj = this.ViewState["Name"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.Name != value)
				{
					this.ViewState["Name"] = value;
					this.OnParameterChanged();
				}
			}
		}

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x06003AAC RID: 15020 RVA: 0x000BE4F0 File Offset: 0x000BC6F0
		[Browsable(false)]
		internal object ParameterValue
		{
			get
			{
				return this.GetValue(this.ViewState["ParameterValue"], false);
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DbType" /> value that is equivalent to the CLR type of the current <see cref="T:System.Web.UI.WebControls.Parameter" /> instance.</summary>
		/// <returns>The <see cref="T:System.Data.DbType" /> value that is equivalent to the CLR type of the current <see cref="T:System.Web.UI.WebControls.Parameter" /> instance.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.Parameter.DbType" /> property is already set to a value other than <see cref="F:System.Data.DbType.Object" />.</exception>
		// Token: 0x06003AAD RID: 15021 RVA: 0x000BE50C File Offset: 0x000BC70C
		public DbType GetDatabaseType()
		{
			DbType dbType = this.DbType;
			if (dbType == DbType.Object)
			{
				return Parameter.ConvertTypeCodeToDbType(this.Type);
			}
			if (this.Type != TypeCode.Empty)
			{
				throw new InvalidOperationException(SR.GetString("Parameter_TypeNotSupported", new object[] { this.Name }));
			}
			return dbType;
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x000BE55C File Offset: 0x000BC75C
		internal object GetValue(object value, bool ignoreNullableTypeChanges)
		{
			DbType dbType = this.DbType;
			if (dbType == DbType.Object)
			{
				return Parameter.GetValue(value, this.DefaultValue, this.Type, this.ConvertEmptyStringToNull, ignoreNullableTypeChanges);
			}
			if (this.Type != TypeCode.Empty)
			{
				throw new InvalidOperationException(SR.GetString("Parameter_TypeNotSupported", new object[] { this.Name }));
			}
			return Parameter.GetValue(value, this.DefaultValue, dbType, this.ConvertEmptyStringToNull, ignoreNullableTypeChanges);
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x000BE5CC File Offset: 0x000BC7CC
		internal static object GetValue(object value, string defaultValue, DbType dbType, bool convertEmptyStringToNull, bool ignoreNullableTypeChanges)
		{
			if (dbType != DbType.DateTimeOffset && dbType != DbType.Time && dbType != DbType.Guid)
			{
				TypeCode typeCode = Parameter.ConvertDbTypeToTypeCode(dbType);
				return Parameter.GetValue(value, defaultValue, typeCode, convertEmptyStringToNull, ignoreNullableTypeChanges);
			}
			value = Parameter.HandleNullValue(value, defaultValue, convertEmptyStringToNull);
			if (value == null)
			{
				return null;
			}
			if (ignoreNullableTypeChanges && Parameter.IsNullableType(value.GetType()))
			{
				return value;
			}
			if (dbType == DbType.DateTimeOffset)
			{
				if (value is DateTimeOffset)
				{
					return value;
				}
				return DateTimeOffset.Parse(value.ToString(), CultureInfo.CurrentCulture);
			}
			else if (dbType == DbType.Time)
			{
				if (value is TimeSpan)
				{
					return value;
				}
				return TimeSpan.Parse(value.ToString(), CultureInfo.CurrentCulture);
			}
			else
			{
				if (dbType != DbType.Guid)
				{
					return null;
				}
				if (value is Guid)
				{
					return value;
				}
				return new Guid(value.ToString());
			}
		}

		// Token: 0x06003AB0 RID: 15024 RVA: 0x000BE688 File Offset: 0x000BC888
		internal static object GetValue(object value, string defaultValue, TypeCode type, bool convertEmptyStringToNull, bool ignoreNullableTypeChanges)
		{
			if (type == TypeCode.DBNull)
			{
				return DBNull.Value;
			}
			value = Parameter.HandleNullValue(value, defaultValue, convertEmptyStringToNull);
			if (value == null)
			{
				return null;
			}
			if (type == TypeCode.Object || type == TypeCode.Empty)
			{
				return value;
			}
			if (ignoreNullableTypeChanges && Parameter.IsNullableType(value.GetType()))
			{
				return value;
			}
			return value = Convert.ChangeType(value, type, CultureInfo.CurrentCulture);
		}

		// Token: 0x06003AB1 RID: 15025 RVA: 0x000BE6DC File Offset: 0x000BC8DC
		private static object HandleNullValue(object value, string defaultValue, bool convertEmptyStringToNull)
		{
			if (convertEmptyStringToNull)
			{
				string text = value as string;
				if (text != null && text.Length == 0)
				{
					value = null;
				}
			}
			if (value == null)
			{
				if (convertEmptyStringToNull && string.IsNullOrEmpty(defaultValue))
				{
					defaultValue = null;
				}
				if (defaultValue == null)
				{
					return null;
				}
				value = defaultValue;
			}
			return value;
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x000BE71B File Offset: 0x000BC91B
		private static bool IsNullableType(Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		/// <summary>Gets or sets the size of the parameter.</summary>
		/// <returns>The size of the parameter expressed as an integer.</returns>
		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x06003AB3 RID: 15027 RVA: 0x000BE73C File Offset: 0x000BC93C
		// (set) Token: 0x06003AB4 RID: 15028 RVA: 0x000BE765 File Offset: 0x000BC965
		[DefaultValue(0)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_Size")]
		public int Size
		{
			get
			{
				object obj = this.ViewState["Size"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				if (this.Size != value)
				{
					this.ViewState["Size"] = value;
					this.OnParameterChanged();
				}
			}
		}

		/// <summary>Gets or sets the type of the parameter.</summary>
		/// <returns>The type of the <see cref="T:System.Web.UI.WebControls.Parameter" />. The default value is <see cref="F:System.TypeCode.Object" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The parameter type is not one of the <see cref="T:System.TypeCode" /> values.</exception>
		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06003AB5 RID: 15029 RVA: 0x000BE78C File Offset: 0x000BC98C
		// (set) Token: 0x06003AB6 RID: 15030 RVA: 0x000BE7B5 File Offset: 0x000BC9B5
		[DefaultValue(TypeCode.Empty)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_Type")]
		public TypeCode Type
		{
			get
			{
				object obj = this.ViewState["Type"];
				if (obj == null)
				{
					return TypeCode.Empty;
				}
				return (TypeCode)obj;
			}
			set
			{
				if (value < TypeCode.Empty || value > TypeCode.String)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.Type != value)
				{
					this.ViewState["Type"] = value;
					this.OnParameterChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the value that the <see cref="T:System.Web.UI.WebControls.Parameter" /> object is bound to should be converted to <see langword="null" /> if it is <see cref="F:System.String.Empty" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the value that the <see cref="T:System.Web.UI.WebControls.Parameter" /> is bound to should be converted to <see langword="null" /> when it is <see cref="F:System.String.Empty" />; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06003AB7 RID: 15031 RVA: 0x000BE7F0 File Offset: 0x000BC9F0
		// (set) Token: 0x06003AB8 RID: 15032 RVA: 0x000BE819 File Offset: 0x000BCA19
		[DefaultValue(true)]
		[WebCategory("Parameter")]
		[WebSysDescription("Parameter_ConvertEmptyStringToNull")]
		public bool ConvertEmptyStringToNull
		{
			get
			{
				object obj = this.ViewState["ConvertEmptyStringToNull"];
				return obj == null || (bool)obj;
			}
			set
			{
				if (this.ConvertEmptyStringToNull != value)
				{
					this.ViewState["ConvertEmptyStringToNull"] = value;
					this.OnParameterChanged();
				}
			}
		}

		/// <summary>Gets a dictionary of state information that allows you to save and restore the view state of a <see cref="T:System.Web.UI.WebControls.Parameter" /> object across multiple requests for the same page.</summary>
		/// <returns>An instance of <see cref="T:System.Web.UI.StateBag" /> that contains the <see cref="T:System.Web.UI.WebControls.Parameter" /> object's view-state information.</returns>
		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06003AB9 RID: 15033 RVA: 0x000BE840 File Offset: 0x000BCA40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._tracking)
					{
						this._viewState.TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.Parameter" /> instance.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Parameter" /> that is an exact duplicate of the current one.</returns>
		// Token: 0x06003ABA RID: 15034 RVA: 0x000BE86E File Offset: 0x000BCA6E
		protected virtual Parameter Clone()
		{
			return new Parameter(this);
		}

		/// <summary>Converts a <see cref="T:System.Data.DbType" /> value to an equivalent <see cref="T:System.TypeCode" /> value.</summary>
		/// <param name="dbType">A <see cref="T:System.Data.DbType" /> value to convert to an equivalent <see cref="T:System.TypeCode" /> value.</param>
		/// <returns>A <see cref="T:System.TypeCode" /> value that is equivalent to the specified <see cref="T:System.Data.DbType" /> value.</returns>
		// Token: 0x06003ABB RID: 15035 RVA: 0x000BE878 File Offset: 0x000BCA78
		public static TypeCode ConvertDbTypeToTypeCode(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
			case DbType.String:
			case DbType.AnsiStringFixedLength:
			case DbType.StringFixedLength:
				return TypeCode.String;
			case DbType.Byte:
				return TypeCode.Byte;
			case DbType.Boolean:
				return TypeCode.Boolean;
			case DbType.Currency:
			case DbType.Decimal:
			case DbType.VarNumeric:
				return TypeCode.Decimal;
			case DbType.Date:
			case DbType.DateTime:
			case DbType.Time:
			case DbType.DateTime2:
				return TypeCode.DateTime;
			case DbType.Double:
				return TypeCode.Double;
			case DbType.Int16:
				return TypeCode.Int16;
			case DbType.Int32:
				return TypeCode.Int32;
			case DbType.Int64:
				return TypeCode.Int64;
			case DbType.SByte:
				return TypeCode.SByte;
			case DbType.Single:
				return TypeCode.Single;
			case DbType.UInt16:
				return TypeCode.UInt16;
			case DbType.UInt32:
				return TypeCode.UInt32;
			case DbType.UInt64:
				return TypeCode.UInt64;
			}
			return TypeCode.Object;
		}

		/// <summary>Converts a <see cref="T:System.TypeCode" /> value to an equivalent <see cref="T:System.Data.DbType" /> value.</summary>
		/// <param name="typeCode">The <see cref="T:System.TypeCode" /> value to convert to an equivalent <see cref="T:System.Data.DbType" /> value.</param>
		/// <returns>A <see cref="T:System.Data.DbType" /> value that is equivalent to the specified <see cref="T:System.TypeCode" /> value.</returns>
		// Token: 0x06003ABC RID: 15036 RVA: 0x000BE924 File Offset: 0x000BCB24
		public static DbType ConvertTypeCodeToDbType(TypeCode typeCode)
		{
			switch (typeCode)
			{
			case TypeCode.Boolean:
				return DbType.Boolean;
			case TypeCode.Char:
				return DbType.StringFixedLength;
			case TypeCode.SByte:
				return DbType.SByte;
			case TypeCode.Byte:
				return DbType.Byte;
			case TypeCode.Int16:
				return DbType.Int16;
			case TypeCode.UInt16:
				return DbType.UInt16;
			case TypeCode.Int32:
				return DbType.Int32;
			case TypeCode.UInt32:
				return DbType.UInt32;
			case TypeCode.Int64:
				return DbType.Int64;
			case TypeCode.UInt64:
				return DbType.UInt64;
			case TypeCode.Single:
				return DbType.Single;
			case TypeCode.Double:
				return DbType.Double;
			case TypeCode.Decimal:
				return DbType.Decimal;
			case TypeCode.DateTime:
				return DbType.DateTime;
			case TypeCode.String:
				return DbType.String;
			}
			return DbType.Object;
		}

		/// <summary>Updates and returns the value of the <see cref="T:System.Web.UI.WebControls.Parameter" /> object.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> of the request.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> the parameter is bound to. If the parameter is not bound to a control, the <paramref name="control" /> parameter is ignored. </param>
		/// <returns>An <see langword="object" /> that represents the updated and current value of the parameter.</returns>
		// Token: 0x06003ABD RID: 15037 RVA: 0x0000298D File Offset: 0x00000B8D
		protected internal virtual object Evaluate(HttpContext context, Control control)
		{
			return null;
		}

		/// <summary>Restores the data source view's previously saved view state.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the <see cref="T:System.Web.UI.WebControls.Parameter" /> state to restore. </param>
		// Token: 0x06003ABE RID: 15038 RVA: 0x000BE9AF File Offset: 0x000BCBAF
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this.ViewState.LoadViewState(savedState);
			}
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.ParameterCollection.OnParametersChanged(System.EventArgs)" /> method of the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> collection that contains the <see cref="T:System.Web.UI.WebControls.Parameter" /> object.</summary>
		// Token: 0x06003ABF RID: 15039 RVA: 0x000BE9C0 File Offset: 0x000BCBC0
		protected void OnParameterChanged()
		{
			if (this._owner != null)
			{
				this._owner.CallOnParametersChanged();
			}
		}

		/// <summary>Saves the changes to the <see cref="T:System.Web.UI.WebControls.Parameter" /> object's view state since the time the page was posted back to the server.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the changes to the <see cref="T:System.Web.UI.WebControls.Parameter" /> view state. If there is no view state associated with the object, this method returns <see langword="null" />.</returns>
		// Token: 0x06003AC0 RID: 15040 RVA: 0x000BE9D5 File Offset: 0x000BCBD5
		protected virtual object SaveViewState()
		{
			if (this._viewState == null)
			{
				return null;
			}
			return this._viewState.SaveViewState();
		}

		/// <summary>Marks the <see cref="T:System.Web.UI.WebControls.Parameter" /> object so its state will be recorded in view state.</summary>
		// Token: 0x06003AC1 RID: 15041 RVA: 0x000BE9EC File Offset: 0x000BCBEC
		protected internal virtual void SetDirty()
		{
			this.ViewState.SetDirty(true);
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x000BE9FA File Offset: 0x000BCBFA
		internal void SetOwner(ParameterCollection owner)
		{
			this._owner = owner;
		}

		/// <summary>Converts the value of this instance to its equivalent string representation.</summary>
		/// <returns>A string representation of the value of this instance.</returns>
		// Token: 0x06003AC3 RID: 15043 RVA: 0x000BEA03 File Offset: 0x000BCC03
		public override string ToString()
		{
			return this.Name;
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.WebControls.Parameter" /> object to track changes to its view state so they can be stored in the control's <see cref="P:System.Web.UI.Control.ViewState" /> object and persisted across requests for the same page.</summary>
		// Token: 0x06003AC4 RID: 15044 RVA: 0x000BEA0B File Offset: 0x000BCC0B
		protected virtual void TrackViewState()
		{
			this._tracking = true;
			if (this._viewState != null)
			{
				this._viewState.TrackViewState();
			}
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x000BEA28 File Offset: 0x000BCC28
		internal void UpdateValue(HttpContext context, Control control)
		{
			object obj = this.ViewState["ParameterValue"];
			object obj2 = this.Evaluate(context, control);
			this.ViewState["ParameterValue"] = obj2;
			if ((obj2 == null && obj != null) || (obj2 != null && !obj2.Equals(obj)))
			{
				this.OnParameterChanged();
			}
		}

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.Parameter" /> instance.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Parameter" /> that is a copy of the current object.</returns>
		// Token: 0x06003AC6 RID: 15046 RVA: 0x000BEA78 File Offset: 0x000BCC78
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.Parameter" /> object is saving changes to its view state.</summary>
		/// <returns>
		///     <see langword="true" /> if the data source view is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06003AC7 RID: 15047 RVA: 0x000BEA80 File Offset: 0x000BCC80
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Restores the data source view's previously saved view state.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the <see cref="T:System.Web.UI.WebControls.Parameter" /> state to restore. </param>
		// Token: 0x06003AC8 RID: 15048 RVA: 0x000BEA88 File Offset: 0x000BCC88
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		/// <summary>Saves the changes to the <see cref="T:System.Web.UI.WebControls.Parameter" /> object's view state since the time the page was posted back to the server.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the changes to the <see cref="T:System.Web.UI.WebControls.Parameter" /> object's view state. If there is no view state associated with the object, this method returns <see langword="null" />.</returns>
		// Token: 0x06003AC9 RID: 15049 RVA: 0x000BEA91 File Offset: 0x000BCC91
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>Causes the <see cref="T:System.Web.UI.WebControls.Parameter" /> object to track changes to its view state so they can be stored in the control's <see cref="P:System.Web.UI.Control.ViewState" /> object and persisted across requests for the same page.</summary>
		// Token: 0x06003ACA RID: 15050 RVA: 0x000BEA99 File Offset: 0x000BCC99
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x04002309 RID: 8969
		private ParameterCollection _owner;

		// Token: 0x0400230A RID: 8970
		private bool _tracking;

		// Token: 0x0400230B RID: 8971
		private StateBag _viewState;
	}
}
