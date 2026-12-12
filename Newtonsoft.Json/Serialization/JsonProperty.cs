using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Maps a JSON property to a .NET member or constructor parameter.
	/// </summary>
	// Token: 0x02000088 RID: 136
	public class JsonProperty
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x0001CC1A File Offset: 0x0001AE1A
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x0001CC22 File Offset: 0x0001AE22
		internal JsonContract PropertyContract { get; set; }

		/// <summary>
		/// Gets or sets the name of the property.
		/// </summary>
		/// <value>The name of the property.</value>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0001CC2B File Offset: 0x0001AE2B
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0001CC33 File Offset: 0x0001AE33
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
			set
			{
				this._propertyName = value;
				this._skipPropertyNameEscape = !JavaScriptUtils.ShouldEscapeJavaScriptString(this._propertyName, JavaScriptUtils.HtmlCharEscapeFlags);
			}
		}

		/// <summary>
		/// Gets or sets the type that declared this property.
		/// </summary>
		/// <value>The type that declared this property.</value>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0001CC55 File Offset: 0x0001AE55
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0001CC5D File Offset: 0x0001AE5D
		public Type DeclaringType { get; set; }

		/// <summary>
		/// Gets or sets the order of serialization of a member.
		/// </summary>
		/// <value>The numeric order of serialization.</value>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0001CC66 File Offset: 0x0001AE66
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x0001CC6E File Offset: 0x0001AE6E
		public int? Order { get; set; }

		/// <summary>
		/// Gets or sets the name of the underlying member or parameter.
		/// </summary>
		/// <value>The name of the underlying member or parameter.</value>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0001CC77 File Offset: 0x0001AE77
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x0001CC7F File Offset: 0x0001AE7F
		public string UnderlyingName { get; set; }

		/// <summary>
		/// Gets the <see cref="T:Newtonsoft.Json.Serialization.IValueProvider" /> that will get and set the <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> during serialization.
		/// </summary>
		/// <value>The <see cref="T:Newtonsoft.Json.Serialization.IValueProvider" /> that will get and set the <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> during serialization.</value>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0001CC88 File Offset: 0x0001AE88
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x0001CC90 File Offset: 0x0001AE90
		public IValueProvider ValueProvider { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.Serialization.IAttributeProvider" /> for this property.
		/// </summary>
		/// <value>The <see cref="T:Newtonsoft.Json.Serialization.IAttributeProvider" /> for this property.</value>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0001CC99 File Offset: 0x0001AE99
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x0001CCA1 File Offset: 0x0001AEA1
		public IAttributeProvider AttributeProvider { get; set; }

		/// <summary>
		/// Gets or sets the type of the property.
		/// </summary>
		/// <value>The type of the property.</value>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0001CCAA File Offset: 0x0001AEAA
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x0001CCB2 File Offset: 0x0001AEB2
		public Type PropertyType
		{
			get
			{
				return this._propertyType;
			}
			set
			{
				if (this._propertyType != value)
				{
					this._propertyType = value;
					this._hasGeneratedDefaultValue = false;
				}
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.JsonConverter" /> for the property.
		/// If set this converter takes precedence over the contract converter for the property type.
		/// </summary>
		/// <value>The converter.</value>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0001CCD0 File Offset: 0x0001AED0
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0001CCD8 File Offset: 0x0001AED8
		public JsonConverter Converter { get; set; }

		/// <summary>
		/// Gets or sets the member converter.
		/// </summary>
		/// <value>The member converter.</value>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0001CCE1 File Offset: 0x0001AEE1
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0001CCE9 File Offset: 0x0001AEE9
		public JsonConverter MemberConverter { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> is ignored.
		/// </summary>
		/// <value><c>true</c> if ignored; otherwise, <c>false</c>.</value>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0001CCF2 File Offset: 0x0001AEF2
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0001CCFA File Offset: 0x0001AEFA
		public bool Ignored { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> is readable.
		/// </summary>
		/// <value><c>true</c> if readable; otherwise, <c>false</c>.</value>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0001CD03 File Offset: 0x0001AF03
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0001CD0B File Offset: 0x0001AF0B
		public bool Readable { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> is writable.
		/// </summary>
		/// <value><c>true</c> if writable; otherwise, <c>false</c>.</value>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0001CD14 File Offset: 0x0001AF14
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0001CD1C File Offset: 0x0001AF1C
		public bool Writable { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> has a member attribute.
		/// </summary>
		/// <value><c>true</c> if has a member attribute; otherwise, <c>false</c>.</value>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0001CD25 File Offset: 0x0001AF25
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0001CD2D File Offset: 0x0001AF2D
		public bool HasMemberAttribute { get; set; }

		/// <summary>
		/// Gets the default value.
		/// </summary>
		/// <value>The default value.</value>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0001CD36 File Offset: 0x0001AF36
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0001CD48 File Offset: 0x0001AF48
		public object DefaultValue
		{
			get
			{
				if (!this._hasExplicitDefaultValue)
				{
					return null;
				}
				return this._defaultValue;
			}
			set
			{
				this._hasExplicitDefaultValue = true;
				this._defaultValue = value;
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001CD58 File Offset: 0x0001AF58
		internal object GetResolvedDefaultValue()
		{
			if (this._propertyType == null)
			{
				return null;
			}
			if (!this._hasExplicitDefaultValue && !this._hasGeneratedDefaultValue)
			{
				this._defaultValue = ReflectionUtils.GetDefaultValue(this.PropertyType);
				this._hasGeneratedDefaultValue = true;
			}
			return this._defaultValue;
		}

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> is required.
		/// </summary>
		/// <value>A value indicating whether this <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> is required.</value>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x0001CD98 File Offset: 0x0001AF98
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x0001CDBE File Offset: 0x0001AFBE
		public Required Required
		{
			get
			{
				Required? required = this._required;
				if (required == null)
				{
					return Required.Default;
				}
				return required.GetValueOrDefault();
			}
			set
			{
				this._required = new Required?(value);
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this property preserves object references.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance is reference; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x0001CDCC File Offset: 0x0001AFCC
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		public bool? IsReference { get; set; }

		/// <summary>
		/// Gets or sets the property null value handling.
		/// </summary>
		/// <value>The null value handling.</value>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x0001CDDD File Offset: 0x0001AFDD
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x0001CDE5 File Offset: 0x0001AFE5
		public NullValueHandling? NullValueHandling { get; set; }

		/// <summary>
		/// Gets or sets the property default value handling.
		/// </summary>
		/// <value>The default value handling.</value>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0001CDEE File Offset: 0x0001AFEE
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x0001CDF6 File Offset: 0x0001AFF6
		public DefaultValueHandling? DefaultValueHandling { get; set; }

		/// <summary>
		/// Gets or sets the property reference loop handling.
		/// </summary>
		/// <value>The reference loop handling.</value>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x0001CDFF File Offset: 0x0001AFFF
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x0001CE07 File Offset: 0x0001B007
		public ReferenceLoopHandling? ReferenceLoopHandling { get; set; }

		/// <summary>
		/// Gets or sets the property object creation handling.
		/// </summary>
		/// <value>The object creation handling.</value>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x0001CE10 File Offset: 0x0001B010
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x0001CE18 File Offset: 0x0001B018
		public ObjectCreationHandling? ObjectCreationHandling { get; set; }

		/// <summary>
		/// Gets or sets or sets the type name handling.
		/// </summary>
		/// <value>The type name handling.</value>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x0001CE21 File Offset: 0x0001B021
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x0001CE29 File Offset: 0x0001B029
		public TypeNameHandling? TypeNameHandling { get; set; }

		/// <summary>
		/// Gets or sets a predicate used to determine whether the property should be serialized.
		/// </summary>
		/// <value>A predicate used to determine whether the property should be serialized.</value>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0001CE32 File Offset: 0x0001B032
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x0001CE3A File Offset: 0x0001B03A
		public Predicate<object> ShouldSerialize { get; set; }

		/// <summary>
		/// Gets or sets a predicate used to determine whether the property should be deserialized.
		/// </summary>
		/// <value>A predicate used to determine whether the property should be deserialized.</value>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x0001CE43 File Offset: 0x0001B043
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x0001CE4B File Offset: 0x0001B04B
		public Predicate<object> ShouldDeserialize { get; set; }

		/// <summary>
		/// Gets or sets a predicate used to determine whether the property should be serialized.
		/// </summary>
		/// <value>A predicate used to determine whether the property should be serialized.</value>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x0001CE54 File Offset: 0x0001B054
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x0001CE5C File Offset: 0x0001B05C
		public Predicate<object> GetIsSpecified { get; set; }

		/// <summary>
		/// Gets or sets an action used to set whether the property has been deserialized.
		/// </summary>
		/// <value>An action used to set whether the property has been deserialized.</value>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x0001CE65 File Offset: 0x0001B065
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x0001CE6D File Offset: 0x0001B06D
		public Action<object, object> SetIsSpecified { get; set; }

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents this instance.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents this instance.
		/// </returns>
		// Token: 0x06000715 RID: 1813 RVA: 0x0001CE76 File Offset: 0x0001B076
		public override string ToString()
		{
			return this.PropertyName;
		}

		/// <summary>
		/// Gets or sets the converter used when serializing the property's collection items.
		/// </summary>
		/// <value>The collection's items converter.</value>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x0001CE7E File Offset: 0x0001B07E
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x0001CE86 File Offset: 0x0001B086
		public JsonConverter ItemConverter { get; set; }

		/// <summary>
		/// Gets or sets whether this property's collection items are serialized as a reference.
		/// </summary>
		/// <value>Whether this property's collection items are serialized as a reference.</value>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x0001CE8F File Offset: 0x0001B08F
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x0001CE97 File Offset: 0x0001B097
		public bool? ItemIsReference { get; set; }

		/// <summary>
		/// Gets or sets the type name handling used when serializing the property's collection items.
		/// </summary>
		/// <value>The collection's items type name handling.</value>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x0001CEA0 File Offset: 0x0001B0A0
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x0001CEA8 File Offset: 0x0001B0A8
		public TypeNameHandling? ItemTypeNameHandling { get; set; }

		/// <summary>
		/// Gets or sets the reference loop handling used when serializing the property's collection items.
		/// </summary>
		/// <value>The collection's items reference loop handling.</value>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x0001CEB1 File Offset: 0x0001B0B1
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x0001CEB9 File Offset: 0x0001B0B9
		public ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

		// Token: 0x0600071E RID: 1822 RVA: 0x0001CEC2 File Offset: 0x0001B0C2
		internal void WritePropertyName(JsonWriter writer)
		{
			if (this._skipPropertyNameEscape)
			{
				writer.WritePropertyName(this.PropertyName, false);
				return;
			}
			writer.WritePropertyName(this.PropertyName);
		}

		// Token: 0x04000277 RID: 631
		internal Required? _required;

		// Token: 0x04000278 RID: 632
		internal bool _hasExplicitDefaultValue;

		// Token: 0x04000279 RID: 633
		private object _defaultValue;

		// Token: 0x0400027A RID: 634
		private bool _hasGeneratedDefaultValue;

		// Token: 0x0400027B RID: 635
		private string _propertyName;

		// Token: 0x0400027C RID: 636
		internal bool _skipPropertyNameEscape;

		// Token: 0x0400027D RID: 637
		private Type _propertyType;
	}
}
