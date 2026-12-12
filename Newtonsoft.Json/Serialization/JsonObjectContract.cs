using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Contract details for a <see cref="T:System.Type" /> used by the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x02000086 RID: 134
	public class JsonObjectContract : JsonContainerContract
	{
		/// <summary>
		/// Gets or sets the object member serialization.
		/// </summary>
		/// <value>The member object serialization.</value>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0001C8B5 File Offset: 0x0001AAB5
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x0001C8BD File Offset: 0x0001AABD
		public MemberSerialization MemberSerialization { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether the object's properties are required.
		/// </summary>
		/// <value>
		/// 	A value indicating whether the object's properties are required.
		/// </value>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0001C8C6 File Offset: 0x0001AAC6
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0001C8CE File Offset: 0x0001AACE
		public Required? ItemRequired { get; set; }

		/// <summary>
		/// Gets the object's properties.
		/// </summary>
		/// <value>The object's properties.</value>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0001C8D7 File Offset: 0x0001AAD7
		public JsonPropertyCollection Properties { get; }

		/// <summary>
		/// Gets a collection of <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> instances that define the parameters used with <see cref="P:Newtonsoft.Json.Serialization.JsonObjectContract.OverrideCreator" />.
		/// </summary>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0001C8DF File Offset: 0x0001AADF
		public JsonPropertyCollection CreatorParameters
		{
			get
			{
				if (this._creatorParameters == null)
				{
					this._creatorParameters = new JsonPropertyCollection(base.UnderlyingType);
				}
				return this._creatorParameters;
			}
		}

		/// <summary>
		/// Gets or sets the function used to create the object. When set this function will override <see cref="P:Newtonsoft.Json.Serialization.JsonContract.DefaultCreator" />.
		/// This function is called with a collection of arguments which are defined by the <see cref="P:Newtonsoft.Json.Serialization.JsonObjectContract.CreatorParameters" /> collection.
		/// </summary>
		/// <value>The function used to create the object.</value>
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x0001C900 File Offset: 0x0001AB00
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x0001C908 File Offset: 0x0001AB08
		public ObjectConstructor<object> OverrideCreator
		{
			get
			{
				return this._overrideCreator;
			}
			set
			{
				this._overrideCreator = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0001C911 File Offset: 0x0001AB11
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x0001C919 File Offset: 0x0001AB19
		internal ObjectConstructor<object> ParameterizedCreator
		{
			get
			{
				return this._parameterizedCreator;
			}
			set
			{
				this._parameterizedCreator = value;
			}
		}

		/// <summary>
		/// Gets or sets the extension data setter.
		/// </summary>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0001C922 File Offset: 0x0001AB22
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x0001C92A File Offset: 0x0001AB2A
		public ExtensionDataSetter ExtensionDataSetter { get; set; }

		/// <summary>
		/// Gets or sets the extension data getter.
		/// </summary>
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0001C933 File Offset: 0x0001AB33
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x0001C93B File Offset: 0x0001AB3B
		public ExtensionDataGetter ExtensionDataGetter { get; set; }

		/// <summary>
		/// Gets or sets the extension data value type.
		/// </summary>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0001C944 File Offset: 0x0001AB44
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x0001C94C File Offset: 0x0001AB4C
		public Type ExtensionDataValueType
		{
			get
			{
				return this._extensionDataValueType;
			}
			set
			{
				this._extensionDataValueType = value;
				this.ExtensionDataIsJToken = value != null && typeof(JToken).IsAssignableFrom(value);
			}
		}

		/// <summary>
		/// Gets or sets the extension data name resolver.
		/// </summary>
		/// <value>The extension data name resolver.</value>
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0001C977 File Offset: 0x0001AB77
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x0001C97F File Offset: 0x0001AB7F
		public Func<string, string> ExtensionDataNameResolver { get; set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x0001C988 File Offset: 0x0001AB88
		internal bool HasRequiredOrDefaultValueProperties
		{
			get
			{
				if (this._hasRequiredOrDefaultValueProperties == null)
				{
					this._hasRequiredOrDefaultValueProperties = new bool?(false);
					if (this.ItemRequired.GetValueOrDefault(Required.Default) != Required.Default)
					{
						this._hasRequiredOrDefaultValueProperties = new bool?(true);
					}
					else
					{
						foreach (JsonProperty jsonProperty in this.Properties)
						{
							if (jsonProperty.Required != Required.Default || (jsonProperty.DefaultValueHandling & DefaultValueHandling.Populate) == DefaultValueHandling.Populate)
							{
								this._hasRequiredOrDefaultValueProperties = new bool?(true);
								break;
							}
						}
					}
				}
				return this._hasRequiredOrDefaultValueProperties.GetValueOrDefault();
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.JsonObjectContract" /> class.
		/// </summary>
		/// <param name="underlyingType">The underlying type for the contract.</param>
		// Token: 0x060006DA RID: 1754 RVA: 0x0001CA74 File Offset: 0x0001AC74
		public JsonObjectContract(Type underlyingType)
			: base(underlyingType)
		{
			this.ContractType = JsonContractType.Object;
			this.Properties = new JsonPropertyCollection(base.UnderlyingType);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001CA95 File Offset: 0x0001AC95
		[SecuritySafeCritical]
		internal object GetUninitializedObject()
		{
			if (!JsonTypeReflector.FullyTrusted)
			{
				throw new JsonException("Insufficient permissions. Creating an uninitialized '{0}' type requires full trust.".FormatWith(CultureInfo.InvariantCulture, this.NonNullableUnderlyingType));
			}
			return FormatterServices.GetUninitializedObject(this.NonNullableUnderlyingType);
		}

		// Token: 0x0400026F RID: 623
		internal bool ExtensionDataIsJToken;

		// Token: 0x04000270 RID: 624
		private bool? _hasRequiredOrDefaultValueProperties;

		// Token: 0x04000271 RID: 625
		private ObjectConstructor<object> _overrideCreator;

		// Token: 0x04000272 RID: 626
		private ObjectConstructor<object> _parameterizedCreator;

		// Token: 0x04000273 RID: 627
		private JsonPropertyCollection _creatorParameters;

		// Token: 0x04000274 RID: 628
		private Type _extensionDataValueType;
	}
}
