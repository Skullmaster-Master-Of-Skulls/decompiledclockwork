using System;
using System.ComponentModel;
using System.Reflection;

namespace System.Configuration
{
	/// <summary>Represents an attribute or a child of a configuration element. This class cannot be inherited.</summary>
	// Token: 0x02000032 RID: 50
	public sealed class ConfigurationProperty
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationProperty" /> class.</summary>
		/// <param name="name">The name of the configuration entity.</param>
		/// <param name="type">The type of the configuration entity.</param>
		// Token: 0x0600024E RID: 590 RVA: 0x00010B68 File Offset: 0x0000ED68
		public ConfigurationProperty(string name, Type type)
		{
			object obj = null;
			this.ConstructorInit(name, type, ConfigurationPropertyOptions.None, null, null);
			if (type == typeof(string))
			{
				obj = string.Empty;
			}
			else if (type.IsValueType)
			{
				obj = TypeUtil.CreateInstanceWithReflectionPermission(type);
			}
			this.SetDefaultValue(obj);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationProperty" /> class.</summary>
		/// <param name="name">The name of the configuration entity.</param>
		/// <param name="type">The type of the configuration entity.</param>
		/// <param name="defaultValue">The default value of the configuration entity.</param>
		// Token: 0x0600024F RID: 591 RVA: 0x00010BB8 File Offset: 0x0000EDB8
		public ConfigurationProperty(string name, Type type, object defaultValue)
			: this(name, type, defaultValue, ConfigurationPropertyOptions.None)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationProperty" /> class.</summary>
		/// <param name="name">The name of the configuration entity.</param>
		/// <param name="type">The type of the configuration entity.</param>
		/// <param name="defaultValue">The default value of the configuration entity.</param>
		/// <param name="options">One of the <see cref="T:System.Configuration.ConfigurationPropertyOptions" /> enumeration values.</param>
		// Token: 0x06000250 RID: 592 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		public ConfigurationProperty(string name, Type type, object defaultValue, ConfigurationPropertyOptions options)
			: this(name, type, defaultValue, null, null, options)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationProperty" /> class.</summary>
		/// <param name="name">The name of the configuration entity.</param>
		/// <param name="type">The type of the configuration entity.</param>
		/// <param name="defaultValue">The default value of the configuration entity.</param>
		/// <param name="typeConverter">The type of the converter to apply.</param>
		/// <param name="validator">The validator to use.</param>
		/// <param name="options">One of the <see cref="T:System.Configuration.ConfigurationPropertyOptions" /> enumeration values.</param>
		// Token: 0x06000251 RID: 593 RVA: 0x00010BD3 File Offset: 0x0000EDD3
		public ConfigurationProperty(string name, Type type, object defaultValue, TypeConverter typeConverter, ConfigurationValidatorBase validator, ConfigurationPropertyOptions options)
			: this(name, type, defaultValue, typeConverter, validator, options, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationProperty" /> class.</summary>
		/// <param name="name">The name of the configuration entity.</param>
		/// <param name="type">The type of the configuration entity.</param>
		/// <param name="defaultValue">The default value of the configuration entity.</param>
		/// <param name="typeConverter">The type of the converter to apply.</param>
		/// <param name="validator">The validator to use.</param>
		/// <param name="options">One of the <see cref="T:System.Configuration.ConfigurationPropertyOptions" /> enumeration values.</param>
		/// <param name="description">The description of the configuration entity.</param>
		// Token: 0x06000252 RID: 594 RVA: 0x00010BE5 File Offset: 0x0000EDE5
		public ConfigurationProperty(string name, Type type, object defaultValue, TypeConverter typeConverter, ConfigurationValidatorBase validator, ConfigurationPropertyOptions options, string description)
		{
			this.ConstructorInit(name, type, options, validator, typeConverter);
			this.SetDefaultValue(defaultValue);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00010C04 File Offset: 0x0000EE04
		internal ConfigurationProperty(PropertyInfo info)
		{
			ConfigurationPropertyAttribute configurationPropertyAttribute = null;
			DescriptionAttribute descriptionAttribute = null;
			DefaultValueAttribute defaultValueAttribute = null;
			TypeConverter typeConverter = null;
			ConfigurationValidatorBase configurationValidatorBase = null;
			foreach (Attribute attribute in Attribute.GetCustomAttributes(info))
			{
				if (attribute is TypeConverterAttribute)
				{
					TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)attribute;
					typeConverter = TypeUtil.CreateInstanceRestricted<TypeConverter>(info.DeclaringType, typeConverterAttribute.ConverterTypeName);
				}
				else if (attribute is ConfigurationPropertyAttribute)
				{
					configurationPropertyAttribute = (ConfigurationPropertyAttribute)attribute;
				}
				else if (attribute is ConfigurationValidatorAttribute)
				{
					if (configurationValidatorBase != null)
					{
						throw new ConfigurationErrorsException(SR.GetString("Validator_multiple_validator_attributes", new object[] { info.Name }));
					}
					ConfigurationValidatorAttribute configurationValidatorAttribute = (ConfigurationValidatorAttribute)attribute;
					configurationValidatorAttribute.SetDeclaringType(info.DeclaringType);
					configurationValidatorBase = configurationValidatorAttribute.ValidatorInstance;
				}
				else if (attribute is DescriptionAttribute)
				{
					descriptionAttribute = (DescriptionAttribute)attribute;
				}
				else if (attribute is DefaultValueAttribute)
				{
					defaultValueAttribute = (DefaultValueAttribute)attribute;
				}
			}
			Type propertyType = info.PropertyType;
			if (typeof(ConfigurationElementCollection).IsAssignableFrom(propertyType))
			{
				ConfigurationCollectionAttribute configurationCollectionAttribute = Attribute.GetCustomAttribute(info, typeof(ConfigurationCollectionAttribute)) as ConfigurationCollectionAttribute;
				if (configurationCollectionAttribute == null)
				{
					configurationCollectionAttribute = Attribute.GetCustomAttribute(propertyType, typeof(ConfigurationCollectionAttribute)) as ConfigurationCollectionAttribute;
				}
				if (configurationCollectionAttribute != null)
				{
					if (configurationCollectionAttribute.AddItemName.IndexOf(',') == -1)
					{
						this._addElementName = configurationCollectionAttribute.AddItemName;
					}
					this._removeElementName = configurationCollectionAttribute.RemoveItemName;
					this._clearElementName = configurationCollectionAttribute.ClearItemsName;
				}
			}
			this.ConstructorInit(configurationPropertyAttribute.Name, info.PropertyType, configurationPropertyAttribute.Options, configurationValidatorBase, typeConverter);
			this.InitDefaultValueFromTypeInfo(configurationPropertyAttribute, defaultValueAttribute);
			if (descriptionAttribute != null && !string.IsNullOrEmpty(descriptionAttribute.Description))
			{
				this._description = descriptionAttribute.Description;
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00010DC8 File Offset: 0x0000EFC8
		private void ConstructorInit(string name, Type type, ConfigurationPropertyOptions options, ConfigurationValidatorBase validator, TypeConverter converter)
		{
			if (typeof(ConfigurationSection).IsAssignableFrom(type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_properties_may_not_be_derived_from_configuration_section", new object[] { name }));
			}
			this._providedName = name;
			if ((options & ConfigurationPropertyOptions.IsDefaultCollection) != ConfigurationPropertyOptions.None && string.IsNullOrEmpty(name))
			{
				name = ConfigurationProperty.DefaultCollectionPropertyName;
			}
			else
			{
				this.ValidatePropertyName(name);
			}
			this._name = name;
			this._type = type;
			this._options = options;
			this._validator = validator;
			this._converter = converter;
			if (this._validator == null)
			{
				this._validator = ConfigurationProperty.DefaultValidatorInstance;
				return;
			}
			if (!this._validator.CanValidate(this._type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Validator_does_not_support_prop_type", new object[] { this._name }));
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00010E90 File Offset: 0x0000F090
		private void ValidatePropertyName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(SR.GetString("String_null_or_empty"), "name");
			}
			if (BaseConfigurationRecord.IsReservedAttributeName(name))
			{
				throw new ArgumentException(SR.GetString("Property_name_reserved", new object[] { name }));
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00010EDC File Offset: 0x0000F0DC
		private void SetDefaultValue(object value)
		{
			if (value != null && value != ConfigurationElement.s_nullPropertyValue)
			{
				bool flag = this._type.IsAssignableFrom(value.GetType());
				if (!flag && this.Converter.CanConvertFrom(value.GetType()))
				{
					value = this.Converter.ConvertFrom(value);
				}
				else if (!flag)
				{
					throw new ConfigurationErrorsException(SR.GetString("Default_value_wrong_type", new object[] { this._name }));
				}
				this.Validate(value);
				this._defaultValue = value;
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00010F5C File Offset: 0x0000F15C
		private void InitDefaultValueFromTypeInfo(ConfigurationPropertyAttribute attribProperty, DefaultValueAttribute attribStdDefault)
		{
			object obj = attribProperty.DefaultValue;
			if ((obj == null || obj == ConfigurationElement.s_nullPropertyValue) && attribStdDefault != null)
			{
				obj = attribStdDefault.Value;
			}
			if (obj != null && obj is string && this._type != typeof(string))
			{
				try
				{
					obj = this.Converter.ConvertFromInvariantString((string)obj);
				}
				catch (Exception ex)
				{
					throw new ConfigurationErrorsException(SR.GetString("Default_value_conversion_error_from_string", new object[] { this._name, ex.Message }));
				}
			}
			if (obj == null || obj == ConfigurationElement.s_nullPropertyValue)
			{
				if (this._type == typeof(string))
				{
					obj = string.Empty;
				}
				else if (this._type.IsValueType)
				{
					obj = TypeUtil.CreateInstanceWithReflectionPermission(this._type);
				}
			}
			this.SetDefaultValue(obj);
		}

		/// <summary>Gets the name of this <see cref="T:System.Configuration.ConfigurationProperty" />.</summary>
		/// <returns>The name of the <see cref="T:System.Configuration.ConfigurationProperty" />.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00011040 File Offset: 0x0000F240
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets the description associated with the <see cref="T:System.Configuration.ConfigurationProperty" />.</summary>
		/// <returns>A <see langword="string" /> value that describes the property.</returns>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00011048 File Offset: 0x0000F248
		public string Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00011050 File Offset: 0x0000F250
		internal string ProvidedName
		{
			get
			{
				return this._providedName;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00011058 File Offset: 0x0000F258
		internal bool IsConfigurationElementType
		{
			get
			{
				if (!this._isTypeInited)
				{
					this._isConfigurationElementType = typeof(ConfigurationElement).IsAssignableFrom(this._type);
					this._isTypeInited = true;
				}
				return this._isConfigurationElementType;
			}
		}

		/// <summary>Gets the type of this <see cref="T:System.Configuration.ConfigurationProperty" /> object.</summary>
		/// <returns>A <see cref="T:System.Type" /> representing the type of this <see cref="T:System.Configuration.ConfigurationProperty" /> object.</returns>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00011092 File Offset: 0x0000F292
		public Type Type
		{
			get
			{
				return this._type;
			}
		}

		/// <summary>Gets the default value for this <see cref="T:System.Configuration.ConfigurationProperty" /> property.</summary>
		/// <returns>An <see cref="T:System.Object" /> that can be cast to the type specified by the <see cref="P:System.Configuration.ConfigurationProperty.Type" /> property.</returns>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0001109A File Offset: 0x0000F29A
		public object DefaultValue
		{
			get
			{
				return this._defaultValue;
			}
		}

		/// <summary>Gets a value indicating whether this <see cref="T:System.Configuration.ConfigurationProperty" /> is required.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.ConfigurationProperty" /> is required; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600025E RID: 606 RVA: 0x000110A2 File Offset: 0x0000F2A2
		public bool IsRequired
		{
			get
			{
				return (this._options & ConfigurationPropertyOptions.IsRequired) > ConfigurationPropertyOptions.None;
			}
		}

		/// <summary>Gets a value indicating whether this <see cref="T:System.Configuration.ConfigurationProperty" /> is the key for the containing <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
		/// <returns>
		///   <see langword="true" /> if this <see cref="T:System.Configuration.ConfigurationProperty" /> object is the key for the containing element; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600025F RID: 607 RVA: 0x000110AF File Offset: 0x0000F2AF
		public bool IsKey
		{
			get
			{
				return (this._options & ConfigurationPropertyOptions.IsKey) > ConfigurationPropertyOptions.None;
			}
		}

		/// <summary>Gets a value that indicates whether the property is the default collection of an element.</summary>
		/// <returns>
		///   <see langword="true" /> if the property is the default collection of an element; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000260 RID: 608 RVA: 0x000110BC File Offset: 0x0000F2BC
		public bool IsDefaultCollection
		{
			get
			{
				return (this._options & ConfigurationPropertyOptions.IsDefaultCollection) > ConfigurationPropertyOptions.None;
			}
		}

		/// <summary>Indicates whether the type name for the configuration property requires transformation when it is serialized for an earlier version of the .NET Framework.</summary>
		/// <returns>
		///   <see langword="true" /> if the property requires type-name transformation; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000261 RID: 609 RVA: 0x000110C9 File Offset: 0x0000F2C9
		public bool IsTypeStringTransformationRequired
		{
			get
			{
				return (this._options & ConfigurationPropertyOptions.IsTypeStringTransformationRequired) > ConfigurationPropertyOptions.None;
			}
		}

		/// <summary>Indicates whether the assembly name for the configuration property requires transformation when it is serialized for an earlier version of the .NET Framework.</summary>
		/// <returns>
		///   <see langword="true" /> if the property requires assembly name transformation; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000262 RID: 610 RVA: 0x000110D6 File Offset: 0x0000F2D6
		public bool IsAssemblyStringTransformationRequired
		{
			get
			{
				return (this._options & ConfigurationPropertyOptions.IsAssemblyStringTransformationRequired) > ConfigurationPropertyOptions.None;
			}
		}

		/// <summary>Indicates whether the configuration property's parent configuration section is queried at serialization time to determine whether the configuration property should be serialized into XML.</summary>
		/// <returns>
		///   <see langword="true" /> if the parent configuration section should be queried; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000263 RID: 611 RVA: 0x000110E4 File Offset: 0x0000F2E4
		public bool IsVersionCheckRequired
		{
			get
			{
				return (this._options & ConfigurationPropertyOptions.IsVersionCheckRequired) > ConfigurationPropertyOptions.None;
			}
		}

		/// <summary>Gets the <see cref="T:System.ComponentModel.TypeConverter" /> used to convert this <see cref="T:System.Configuration.ConfigurationProperty" /> into an XML representation for writing to the configuration file.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> used to convert this <see cref="T:System.Configuration.ConfigurationProperty" /> into an XML representation for writing to the configuration file.</returns>
		/// <exception cref="T:System.Exception">This <see cref="T:System.Configuration.ConfigurationProperty" /> cannot be converted.</exception>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000264 RID: 612 RVA: 0x000110F2 File Offset: 0x0000F2F2
		public TypeConverter Converter
		{
			get
			{
				this.CreateConverter();
				return this._converter;
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationValidatorAttribute" />, which is used to validate this <see cref="T:System.Configuration.ConfigurationProperty" /> object.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationValidatorBase" /> validator, which is used to validate this <see cref="T:System.Configuration.ConfigurationProperty" />.</returns>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00011100 File Offset: 0x0000F300
		public ConfigurationValidatorBase Validator
		{
			get
			{
				return this._validator;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00011108 File Offset: 0x0000F308
		internal string AddElementName
		{
			get
			{
				return this._addElementName;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00011110 File Offset: 0x0000F310
		internal string RemoveElementName
		{
			get
			{
				return this._removeElementName;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00011118 File Offset: 0x0000F318
		internal string ClearElementName
		{
			get
			{
				return this._clearElementName;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00011120 File Offset: 0x0000F320
		internal object ConvertFromString(string value)
		{
			object obj = null;
			try
			{
				obj = this.Converter.ConvertFromInvariantString(value);
			}
			catch (Exception ex)
			{
				throw new ConfigurationErrorsException(SR.GetString("Top_level_conversion_error_from_string", new object[] { this._name, ex.Message }));
			}
			return obj;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00011178 File Offset: 0x0000F378
		internal string ConvertToString(object value)
		{
			string text = null;
			try
			{
				if (this._type == typeof(bool))
				{
					text = (((bool)value) ? "true" : "false");
				}
				else
				{
					text = this.Converter.ConvertToInvariantString(value);
				}
			}
			catch (Exception ex)
			{
				throw new ConfigurationErrorsException(SR.GetString("Top_level_conversion_error_to_string", new object[] { this._name, ex.Message }));
			}
			return text;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00011200 File Offset: 0x0000F400
		internal void Validate(object value)
		{
			try
			{
				this._validator.Validate(value);
			}
			catch (Exception ex)
			{
				throw new ConfigurationErrorsException(SR.GetString("Top_level_validation_error", new object[] { this._name, ex.Message }), ex);
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00011258 File Offset: 0x0000F458
		private void CreateConverter()
		{
			if (this._converter == null)
			{
				if (this._type.IsEnum)
				{
					this._converter = new GenericEnumConverter(this._type);
					return;
				}
				if (!this._type.IsSubclassOf(typeof(ConfigurationElement)))
				{
					this._converter = TypeDescriptor.GetConverter(this._type);
					if (this._converter == null || !this._converter.CanConvertFrom(typeof(string)) || !this._converter.CanConvertTo(typeof(string)))
					{
						throw new ConfigurationErrorsException(SR.GetString("No_converter", new object[]
						{
							this._name,
							this._type.Name
						}));
					}
				}
			}
		}

		// Token: 0x040001E1 RID: 481
		internal static readonly ConfigurationValidatorBase NonEmptyStringValidator = new StringValidator(1);

		// Token: 0x040001E2 RID: 482
		private static readonly ConfigurationValidatorBase DefaultValidatorInstance = new DefaultValidator();

		// Token: 0x040001E3 RID: 483
		internal static readonly string DefaultCollectionPropertyName = "";

		// Token: 0x040001E4 RID: 484
		private string _name;

		// Token: 0x040001E5 RID: 485
		private string _providedName;

		// Token: 0x040001E6 RID: 486
		private string _description;

		// Token: 0x040001E7 RID: 487
		private Type _type;

		// Token: 0x040001E8 RID: 488
		private object _defaultValue;

		// Token: 0x040001E9 RID: 489
		private TypeConverter _converter;

		// Token: 0x040001EA RID: 490
		private ConfigurationPropertyOptions _options;

		// Token: 0x040001EB RID: 491
		private ConfigurationValidatorBase _validator;

		// Token: 0x040001EC RID: 492
		private string _addElementName;

		// Token: 0x040001ED RID: 493
		private string _removeElementName;

		// Token: 0x040001EE RID: 494
		private string _clearElementName;

		// Token: 0x040001EF RID: 495
		private volatile bool _isTypeInited;

		// Token: 0x040001F0 RID: 496
		private volatile bool _isConfigurationElementType;
	}
}
