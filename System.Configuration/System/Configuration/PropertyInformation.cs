using System;
using System.ComponentModel;

namespace System.Configuration
{
	/// <summary>Contains meta-information on an individual property within the configuration. This type cannot be inherited.</summary>
	// Token: 0x02000077 RID: 119
	public sealed class PropertyInformation
	{
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00018FB6 File Offset: 0x000171B6
		private ConfigurationProperty Prop
		{
			get
			{
				if (this._Prop == null)
				{
					this._Prop = this.ThisElement.Properties[this.PropertyName];
				}
				return this._Prop;
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00018FE2 File Offset: 0x000171E2
		internal PropertyInformation(ConfigurationElement thisElement, string propertyName)
		{
			this.PropertyName = propertyName;
			this.ThisElement = thisElement;
		}

		/// <summary>Gets the name of the object that corresponds to a configuration attribute.</summary>
		/// <returns>The name of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00018FF8 File Offset: 0x000171F8
		public string Name
		{
			get
			{
				return this.PropertyName;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00019000 File Offset: 0x00017200
		internal string ProvidedName
		{
			get
			{
				return this.Prop.ProvidedName;
			}
		}

		/// <summary>Gets or sets an object containing the value related to a configuration attribute.</summary>
		/// <returns>An object containing the value for the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0001900D File Offset: 0x0001720D
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00019020 File Offset: 0x00017220
		public object Value
		{
			get
			{
				return this.ThisElement[this.PropertyName];
			}
			set
			{
				this.ThisElement[this.PropertyName] = value;
			}
		}

		/// <summary>Gets an object containing the default value related to a configuration attribute.</summary>
		/// <returns>An object containing the default value of the configuration attribute.</returns>
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00019034 File Offset: 0x00017234
		public object DefaultValue
		{
			get
			{
				return this.Prop.DefaultValue;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.PropertyValueOrigin" /> object related to the configuration attribute.</summary>
		/// <returns>A <see cref="T:System.Configuration.PropertyValueOrigin" /> object.</returns>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00019041 File Offset: 0x00017241
		public PropertyValueOrigin ValueOrigin
		{
			get
			{
				if (this.ThisElement.Values[this.PropertyName] == null)
				{
					return PropertyValueOrigin.Default;
				}
				if (this.ThisElement.Values.IsInherited(this.PropertyName))
				{
					return PropertyValueOrigin.Inherited;
				}
				return PropertyValueOrigin.SetHere;
			}
		}

		/// <summary>Gets a value specifying whether the configuration attribute has been modified.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.PropertyInformation" /> object has been modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00019078 File Offset: 0x00017278
		public bool IsModified
		{
			get
			{
				return this.ThisElement.Values[this.PropertyName] != null && this.ThisElement.Values.IsModified(this.PropertyName);
			}
		}

		/// <summary>Gets a value specifying whether the configuration attribute is a key.</summary>
		/// <returns>
		///   <see langword="true" /> if the configuration attribute is a key; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x000190AF File Offset: 0x000172AF
		public bool IsKey
		{
			get
			{
				return this.Prop.IsKey;
			}
		}

		/// <summary>Gets a value specifying whether the configuration attribute is required.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.PropertyInformation" /> object is required; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x000190BC File Offset: 0x000172BC
		public bool IsRequired
		{
			get
			{
				return this.Prop.IsRequired;
			}
		}

		/// <summary>Gets a value specifying whether the configuration attribute is locked.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.PropertyInformation" /> object is locked; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x000190CC File Offset: 0x000172CC
		public bool IsLocked
		{
			get
			{
				return (this.ThisElement.LockedAllExceptAttributesList != null && !this.ThisElement.LockedAllExceptAttributesList.DefinedInParent(this.PropertyName)) || (this.ThisElement.LockedAttributesList != null && (this.ThisElement.LockedAttributesList.DefinedInParent(this.PropertyName) || this.ThisElement.LockedAttributesList.DefinedInParent("*"))) || ((this.ThisElement.ItemLocked & ConfigurationValueFlags.Locked) != ConfigurationValueFlags.Default && (this.ThisElement.ItemLocked & ConfigurationValueFlags.Inherited) > ConfigurationValueFlags.Default);
			}
		}

		/// <summary>Gets the source file that corresponds to a configuration attribute.</summary>
		/// <returns>The source file of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00019160 File Offset: 0x00017360
		public string Source
		{
			get
			{
				PropertySourceInfo propertySourceInfo = this.ThisElement.Values.GetSourceInfo(this.PropertyName);
				if (propertySourceInfo == null)
				{
					propertySourceInfo = this.ThisElement.Values.GetSourceInfo(string.Empty);
				}
				if (propertySourceInfo == null)
				{
					return string.Empty;
				}
				return propertySourceInfo.FileName;
			}
		}

		/// <summary>Gets the line number in the configuration file related to the configuration attribute.</summary>
		/// <returns>A line number of the configuration file.</returns>
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x000191AC File Offset: 0x000173AC
		public int LineNumber
		{
			get
			{
				PropertySourceInfo propertySourceInfo = this.ThisElement.Values.GetSourceInfo(this.PropertyName);
				if (propertySourceInfo == null)
				{
					propertySourceInfo = this.ThisElement.Values.GetSourceInfo(string.Empty);
				}
				if (propertySourceInfo == null)
				{
					return 0;
				}
				return propertySourceInfo.LineNumber;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the object that corresponds to a configuration attribute.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x000191F4 File Offset: 0x000173F4
		public Type Type
		{
			get
			{
				return this.Prop.Type;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ConfigurationValidatorBase" /> object related to the configuration attribute.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationValidatorBase" /> object.</returns>
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00019201 File Offset: 0x00017401
		public ConfigurationValidatorBase Validator
		{
			get
			{
				return this.Prop.Validator;
			}
		}

		/// <summary>Gets the <see cref="T:System.ComponentModel.TypeConverter" /> object related to the configuration attribute.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> object.</returns>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0001920E File Offset: 0x0001740E
		public TypeConverter Converter
		{
			get
			{
				return this.Prop.Converter;
			}
		}

		/// <summary>Gets the description of the object that corresponds to a configuration attribute.</summary>
		/// <returns>The description of the configuration attribute.</returns>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0001921B File Offset: 0x0001741B
		public string Description
		{
			get
			{
				return this.Prop.Description;
			}
		}

		// Token: 0x040002C0 RID: 704
		private ConfigurationElement ThisElement;

		// Token: 0x040002C1 RID: 705
		private string PropertyName;

		// Token: 0x040002C2 RID: 706
		private ConfigurationProperty _Prop;

		// Token: 0x040002C3 RID: 707
		private const string LockAll = "*";
	}
}
