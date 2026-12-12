using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Xml;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using Microsoft.Practices.Unity.Configuration.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// Configuration element representing a parameter passed to a constructor
	/// or a method.
	/// </summary>
	// Token: 0x02000030 RID: 48
	public class ParameterElement : DeserializableConfigurationElement, IValueProvidingElement
	{
		/// <summary>
		/// Construct a new instance of <see cref="T:Microsoft.Practices.Unity.Configuration.ParameterElement" />.
		/// </summary>
		// Token: 0x0600016B RID: 363 RVA: 0x00005B64 File Offset: 0x00003D64
		public ParameterElement()
		{
			this.valueElementHelper = new ValueElementHelper(this);
		}

		/// <summary>
		/// Name of this parameter.
		/// </summary>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00005B78 File Offset: 0x00003D78
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00005B8A File Offset: 0x00003D8A
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base["name"];
			}
			set
			{
				base["name"] = value;
			}
		}

		/// <summary>
		/// Type of this parameter.
		/// </summary>
		/// <remarks>This is only needed in order to disambiguate method overloads. Normally
		/// the parameter name is sufficient.</remarks>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00005B98 File Offset: 0x00003D98
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00005BAA File Offset: 0x00003DAA
		[ConfigurationProperty("type", IsRequired = false)]
		public string TypeName
		{
			get
			{
				return (string)base["type"];
			}
			set
			{
				base["type"] = value;
			}
		}

		/// <summary>
		/// Element that describes the value for this property.
		/// </summary>
		/// <remarks>
		/// This is NOT marked as a ConfigurationProperty because this
		/// child element is polymorphic, and the element tag determines
		/// the type. Standard configuration properties only let you do
		/// this if it's a collection, but we only want one value. Thus
		/// the separate property. The element is deserialized in 
		/// <see cref="M:Microsoft.Practices.Unity.Configuration.ParameterElement.OnDeserializeUnrecognizedElement(System.String,System.Xml.XmlReader)" />.</remarks>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00005BB8 File Offset: 0x00003DB8
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00005BC5 File Offset: 0x00003DC5
		public ParameterValueElement Value
		{
			get
			{
				return ValueElementHelper.GetValue(this.valueElement);
			}
			set
			{
				this.valueElement = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00005BCE File Offset: 0x00003DCE
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00005BD6 File Offset: 0x00003DD6
		ParameterValueElement IValueProvidingElement.Value
		{
			get
			{
				return this.valueElement;
			}
			set
			{
				this.Value = value;
			}
		}

		/// <summary>
		/// A string describing where the value this element contains
		/// is being used. For example, if setting a property Prop1,
		/// this should return "property Prop1" (in english).
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00005BE0 File Offset: 0x00003DE0
		public string DestinationName
		{
			get
			{
				return string.Format(CultureInfo.CurrentCulture, Resources.DestinationNameFormat, new object[]
				{
					Resources.Parameter,
					this.Name
				});
			}
		}

		/// <summary>
		/// Returns the required <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> needed
		/// to configure the container so that the correct value is injected.
		/// </summary>
		/// <param name="container">Container being configured.</param>
		/// <param name="parameterType">Type of the parameter.</param>
		/// <returns>The value to use to configure the container.</returns>
		// Token: 0x06000175 RID: 373 RVA: 0x00005C18 File Offset: 0x00003E18
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public InjectionParameterValue GetParameterValue(IUnityContainer container, Type parameterType)
		{
			Guard.ArgumentNotNull(parameterType, "parameterType");
			Type type = parameterType;
			if (!string.IsNullOrEmpty(this.TypeName))
			{
				type = TypeResolver.ResolveType(this.TypeName);
			}
			return this.Value.GetInjectionParameterValue(container, type);
		}

		/// <summary>
		/// Does the information in this <see cref="T:Microsoft.Practices.Unity.Configuration.ParameterElement" /> match
		/// up with the given <paramref name="parameterInfo" />?
		/// </summary>
		/// <param name="parameterInfo">Information about the parameter.</param>
		/// <returns>True if this is a match, false if not.</returns>
		// Token: 0x06000176 RID: 374 RVA: 0x00005C58 File Offset: 0x00003E58
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public bool Matches(ParameterInfo parameterInfo)
		{
			Guard.ArgumentNotNull(parameterInfo, "parameterInfo");
			if (this.Name != parameterInfo.Name)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(this.TypeName))
			{
				Type type = TypeResolver.ResolveType(this.TypeName);
				return type == parameterInfo.ParameterType;
			}
			return true;
		}

		/// <summary>
		/// Reads XML from the configuration file.
		/// </summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> that reads from the configuration file.</param>
		/// <param name="serializeCollectionKey">true to serialize only the collection key properties; otherwise, false.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element to read is locked.
		/// - or -
		/// An attribute of the current node is not recognized.
		/// - or -
		/// The lock status of the current node cannot be determined.  
		/// </exception>
		// Token: 0x06000177 RID: 375 RVA: 0x00005CAC File Offset: 0x00003EAC
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			base.DeserializeElement(reader, serializeCollectionKey);
			this.valueElementHelper.CompleteValueElement(reader);
		}

		/// <summary>
		/// Gets a value indicating whether an unknown attribute is encountered during deserialization.
		/// </summary>
		/// <returns>
		/// true when an unknown attribute is encountered while deserializing; otherwise, false.
		/// </returns>
		/// <param name="name">The name of the unrecognized attribute.</param>
		/// <param name="value">The value of the unrecognized attribute.</param>
		// Token: 0x06000178 RID: 376 RVA: 0x00005CC2 File Offset: 0x00003EC2
		protected override bool OnDeserializeUnrecognizedAttribute(string name, string value)
		{
			return name == "genericParameterName" || this.valueElementHelper.DeserializeUnrecognizedAttribute(name, value);
		}

		/// <summary>
		/// Gets a value indicating whether an unknown element is encountered during deserialization.
		/// </summary>
		/// <returns>
		/// true when an unknown element is encountered while deserializing; otherwise, false.
		/// </returns>
		/// <param name="elementName">The name of the unknown subelement.</param>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> being used for deserialization.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element identified by <paramref name="elementName" /> is locked.
		/// - or -
		/// One or more of the element's attributes is locked.
		/// - or -
		/// <paramref name="elementName" /> is unrecognized, or the element has an unrecognized attribute.
		/// - or -
		/// The element has a Boolean attribute with an invalid value.
		/// - or -
		/// An attempt was made to deserialize a property more than once.
		/// - or -
		/// An attempt was made to deserialize a property that is not a valid member of the element.
		/// - or -
		/// The element cannot contain a CDATA or text element.
		/// </exception>
		// Token: 0x06000179 RID: 377 RVA: 0x00005CE0 File Offset: 0x00003EE0
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			return this.valueElementHelper.DeserializeUnknownElement(elementName, reader) || base.OnDeserializeUnrecognizedElement(elementName, reader);
		}

		/// <summary>
		/// Write the contents of this element to the given <see cref="T:System.Xml.XmlWriter" />.
		/// </summary>
		/// <remarks>The caller of this method has already written the start element tag before
		/// calling this method, so deriving classes only need to write the element content, not
		/// the start or end tags.</remarks>
		/// <param name="writer">Writer to send XML content to.</param>
		// Token: 0x0600017A RID: 378 RVA: 0x00005CFB File Offset: 0x00003EFB
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public override void SerializeContent(XmlWriter writer)
		{
			Guard.ArgumentNotNull(writer, "writer");
			writer.WriteAttributeString("name", this.Name);
			writer.WriteAttributeIfNotEmpty("type", this.TypeName);
			ValueElementHelper.SerializeParameterValueElement(writer, this.Value, false);
		}

		// Token: 0x04000056 RID: 86
		private const string NamePropertyName = "name";

		// Token: 0x04000057 RID: 87
		private const string TypeNamePropertyName = "type";

		// Token: 0x04000058 RID: 88
		private readonly ValueElementHelper valueElementHelper;

		// Token: 0x04000059 RID: 89
		private ParameterValueElement valueElement;
	}
}
