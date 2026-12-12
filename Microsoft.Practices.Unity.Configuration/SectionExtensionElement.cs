using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Xml;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using Microsoft.Practices.Unity.Configuration.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A configuration element used to specify which extensions to
	/// add to the configuration schema.
	/// </summary>
	// Token: 0x0200003A RID: 58
	public class SectionExtensionElement : DeserializableConfigurationElement
	{
		/// <summary>
		/// Type of the section extender object that will provide new elements to the schema.
		/// </summary>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00006557 File Offset: 0x00004757
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00006569 File Offset: 0x00004769
		[ConfigurationProperty("type", IsRequired = true, IsKey = true)]
		public string TypeName
		{
			get
			{
				return (string)base["type"];
			}
			set
			{
				base["type"] = value;
				this.extensionObject = null;
			}
		}

		/// <summary>
		/// Optional prefix that will be added to the element names added by this
		/// section extender. If left out, no prefix will be added.
		/// </summary>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000657E File Offset: 0x0000477E
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00006590 File Offset: 0x00004790
		[ConfigurationProperty("prefix", IsRequired = false)]
		public string Prefix
		{
			get
			{
				return (string)base["prefix"];
			}
			set
			{
				base["prefix"] = value;
			}
		}

		/// <summary>
		/// The extension object represented by this element.
		/// </summary>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000659E File Offset: 0x0000479E
		public SectionExtension ExtensionObject
		{
			get
			{
				if (this.extensionObject == null)
				{
					this.extensionObject = (SectionExtension)Activator.CreateInstance(this.GetExtensionObjectType());
				}
				return this.extensionObject;
			}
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
		// Token: 0x060001D5 RID: 469 RVA: 0x000065C4 File Offset: 0x000047C4
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			base.DeserializeElement(reader, serializeCollectionKey);
			this.GetExtensionObjectType();
		}

		/// <summary>
		/// Write the contents of this element to the given <see cref="T:System.Xml.XmlWriter" />.
		/// </summary>
		/// <remarks>The caller of this method has already written the start element tag before
		/// calling this method, so deriving classes only need to write the element content, not
		/// the start or end tags.</remarks>
		/// <param name="writer">Writer to send XML content to.</param>
		// Token: 0x060001D6 RID: 470 RVA: 0x000065D5 File Offset: 0x000047D5
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public override void SerializeContent(XmlWriter writer)
		{
			Guard.ArgumentNotNull(writer, "writer");
			writer.WriteAttributeString("type", this.TypeName);
			if (!string.IsNullOrEmpty(this.Prefix))
			{
				writer.WriteAttributeString("prefix", this.Prefix);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00006614 File Offset: 0x00004814
		private void GuardIsValidExtensionType(Type extensionType)
		{
			if (extensionType == null)
			{
				throw new ConfigurationErrorsException(string.Format(CultureInfo.CurrentCulture, Resources.ExtensionTypeNotFound, new object[] { this.TypeName }));
			}
			if (!typeof(SectionExtension).IsAssignableFrom(extensionType))
			{
				throw new ConfigurationErrorsException(string.Format(CultureInfo.CurrentCulture, Resources.ExtensionTypeNotValid, new object[] { this.TypeName }));
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00006688 File Offset: 0x00004888
		private Type GetExtensionObjectType()
		{
			Type type = TypeResolver.ResolveType(this.TypeName);
			this.GuardIsValidExtensionType(type);
			return type;
		}

		// Token: 0x04000067 RID: 103
		private const string TypeNamePropertyName = "type";

		// Token: 0x04000068 RID: 104
		private const string PrefixPropertyName = "prefix";

		// Token: 0x04000069 RID: 105
		private SectionExtension extensionObject;
	}
}
