using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using Microsoft.Practices.Unity.Configuration.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A configuration section describing configuration for an <see cref="T:Microsoft.Practices.Unity.IUnityContainer" />.
	/// </summary>
	// Token: 0x0200003E RID: 62
	public class UnityConfigurationSection : ConfigurationSection
	{
		/// <summary>
		/// The current <see cref="T:Microsoft.Practices.Unity.Configuration.UnityConfigurationSection" /> that is being deserialized
		/// or being configured from.
		/// </summary>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00006F0A File Offset: 0x0000510A
		public static UnityConfigurationSection CurrentSection
		{
			get
			{
				return UnityConfigurationSection.currentSection;
			}
		}

		/// <summary>
		/// Storage for XML namespace. The namespace isn't used or validated by config, but
		/// it is useful for Visual Studio XML IntelliSense to kick in.
		/// </summary>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00006F11 File Offset: 0x00005111
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00006F23 File Offset: 0x00005123
		[ConfigurationProperty("xmlns", IsRequired = false, DefaultValue = "http://schemas.microsoft.com/practices/2010/unity")]
		public string Xmlns
		{
			get
			{
				return (string)base["xmlns"];
			}
			set
			{
				base["xmlns"] = value;
			}
		}

		/// <summary>
		/// The set of containers defined in this configuration section.
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00006F34 File Offset: 0x00005134
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public ContainerElementCollection Containers
		{
			get
			{
				ContainerElementCollection containerElementCollection = (ContainerElementCollection)base[""];
				containerElementCollection.ContainingSection = this;
				return containerElementCollection;
			}
		}

		/// <summary>
		/// The set of type aliases defined in this configuration file.
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00006F5A File Offset: 0x0000515A
		[ConfigurationProperty("aliases")]
		public AliasElementCollection TypeAliases
		{
			get
			{
				return (AliasElementCollection)base["aliases"];
			}
		}

		/// <summary>
		/// Any schema extensions that are added.
		/// </summary>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00006F6C File Offset: 0x0000516C
		[ConfigurationProperty("extensions")]
		public SectionExtensionElementCollection SectionExtensions
		{
			get
			{
				return (SectionExtensionElementCollection)base["extensions"];
			}
		}

		/// <summary>
		/// Any namespaces added to the type search list.
		/// </summary>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00006F7E File Offset: 0x0000517E
		[ConfigurationProperty("namespaces")]
		public NamespaceElementCollection Namespaces
		{
			get
			{
				return (NamespaceElementCollection)base["namespaces"];
			}
		}

		/// <summary>
		/// Any assemblies added to the type search list.
		/// </summary>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00006F90 File Offset: 0x00005190
		[ConfigurationProperty("assemblies")]
		public AssemblyElementCollection Assemblies
		{
			get
			{
				return (AssemblyElementCollection)base["assemblies"];
			}
		}

		/// <summary>
		/// Apply the configuration in the default container element to the given container.
		/// </summary>
		/// <param name="container">Container to configure.</param>
		/// <returns>The passed in <paramref name="container" />.</returns>
		// Token: 0x060001FB RID: 507 RVA: 0x00006FA2 File Offset: 0x000051A2
		public IUnityContainer Configure(IUnityContainer container)
		{
			return this.Configure(container, string.Empty);
		}

		/// <summary>
		/// Apply the configuration in the default container element to the given container.
		/// </summary>
		/// <param name="container">Container to configure.</param>
		/// <param name="configuredContainerName">Name of the container element to use to configure the container.</param>
		/// <returns>The passed in <paramref name="container" />.</returns>
		// Token: 0x060001FC RID: 508 RVA: 0x00006FB0 File Offset: 0x000051B0
		public IUnityContainer Configure(IUnityContainer container, string configuredContainerName)
		{
			UnityConfigurationSection.currentSection = this;
			TypeResolver.SetAliases(this);
			ContainerElement containerElement = UnityConfigurationSection.GuardContainerExists(configuredContainerName, this.Containers[configuredContainerName]);
			containerElement.ConfigureContainer(container);
			return container;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00006FE4 File Offset: 0x000051E4
		private static ContainerElement GuardContainerExists(string configuredContainerName, ContainerElement containerElement)
		{
			if (containerElement == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.NoSuchContainer, new object[] { configuredContainerName }), "configuredContainerName");
			}
			return containerElement;
		}

		/// <summary>
		/// Reads XML from the configuration file.
		/// </summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> object, which reads from the configuration file. </param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException"><paramref name="reader" /> found no elements in the configuration file.</exception>
		// Token: 0x060001FE RID: 510 RVA: 0x0000701B File Offset: 0x0000521B
		protected override void DeserializeSection(XmlReader reader)
		{
			ExtensionElementMap.Clear();
			UnityConfigurationSection.currentSection = this;
			base.DeserializeSection(reader);
		}

		/// <summary>
		/// Gets a value indicating whether an unknown element is encountered during deserialization.
		/// </summary>
		/// <returns>
		/// true when an unknown element is encountered while deserializing; otherwise, false.
		/// </returns>
		/// <param name="elementName">The name of the unknown subelement.</param>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> being used for deserialization.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///                     The element identified by <paramref name="elementName" /> is locked.
		///                     - or -
		///                     One or more of the element's attributes is locked.
		///                     - or -
		///                 <paramref name="elementName" /> is unrecognized, or the element has an unrecognized attribute.
		///                     - or -
		///                     The element has a Boolean attribute with an invalid value.
		///                     - or -
		///                     An attempt was made to deserialize a property more than once.
		///                     - or -
		///                     An attempt was made to deserialize a property that is not a valid member of the element.
		///                     - or -
		///                     The element cannot contain a CDATA or text element.
		/// </exception>
		// Token: 0x060001FF RID: 511 RVA: 0x0000702F File Offset: 0x0000522F
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			return UnityConfigurationSection.UnknownElementHandlerMap.ProcessElement(this, elementName, reader) || base.OnDeserializeUnrecognizedElement(elementName, reader);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000704C File Offset: 0x0000524C
		private void DeserializeSectionExtension(XmlReader reader)
		{
			TypeResolver.SetAliases(this);
			SectionExtensionElement sectionExtensionElement = this.ReadUnwrappedElement<SectionExtensionElement>(reader, this.SectionExtensions);
			sectionExtensionElement.ExtensionObject.AddExtensions(new UnityConfigurationSection.ExtensionContext(this, sectionExtensionElement.Prefix));
		}

		/// <summary>
		/// Creates an XML string containing an unmerged view of the <see cref="T:System.Configuration.ConfigurationSection" /> object as a single section to write to a file.
		/// </summary>
		/// <returns>
		/// An XML string containing an unmerged view of the <see cref="T:System.Configuration.ConfigurationSection" /> object.
		/// </returns>
		/// <param name="parentElement">The <see cref="T:System.Configuration.ConfigurationElement" /> instance to use as the parent when performing the un-merge.</param>
		/// <param name="name">The name of the section to create.</param>
		/// <param name="saveMode">The <see cref="T:System.Configuration.ConfigurationSaveMode" /> instance to use when writing to a string.</param>
		// Token: 0x06000201 RID: 513 RVA: 0x00007084 File Offset: 0x00005284
		protected override string SerializeSection(ConfigurationElement parentElement, string name, ConfigurationSaveMode saveMode)
		{
			ExtensionElementMap.Clear();
			UnityConfigurationSection.currentSection = this;
			TypeResolver.SetAliases(this);
			this.InitializeSectionExtensions();
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = UnityConfigurationSection.MakeXmlWriter(stringBuilder))
			{
				xmlWriter.WriteStartElement(name, "http://schemas.microsoft.com/practices/2010/unity");
				xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/practices/2010/unity");
				this.TypeAliases.SerializeElementContents(xmlWriter, "alias");
				this.Namespaces.SerializeElementContents(xmlWriter, "namespace");
				this.Assemblies.SerializeElementContents(xmlWriter, "assembly");
				this.SectionExtensions.SerializeElementContents(xmlWriter, "sectionExtension");
				this.Containers.SerializeElementContents(xmlWriter, "container");
				xmlWriter.WriteEndElement();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00007150 File Offset: 0x00005350
		private static XmlWriter MakeXmlWriter(StringBuilder sb)
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings
			{
				Indent = true,
				OmitXmlDeclaration = true,
				ConformanceLevel = ConformanceLevel.Fragment
			};
			return XmlWriter.Create(sb, xmlWriterSettings);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00007184 File Offset: 0x00005384
		private void InitializeSectionExtensions()
		{
			foreach (SectionExtensionElement sectionExtensionElement in this.SectionExtensions)
			{
				SectionExtension extensionObject = sectionExtensionElement.ExtensionObject;
				extensionObject.AddExtensions(new UnityConfigurationSection.ExtensionContext(this, sectionExtensionElement.Prefix, false));
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000723C File Offset: 0x0000543C
		// Note: this type is marked as 'beforefieldinit'.
		static UnityConfigurationSection()
		{
			UnknownElementHandlerMap<UnityConfigurationSection> unknownElementHandlerMap = new UnknownElementHandlerMap<UnityConfigurationSection>();
			unknownElementHandlerMap.Add("typeAliases", delegate(UnityConfigurationSection s, XmlReader xr)
			{
				s.TypeAliases.Deserialize(xr);
			});
			unknownElementHandlerMap.Add("containers", delegate(UnityConfigurationSection s, XmlReader xr)
			{
				s.Containers.Deserialize(xr);
			});
			unknownElementHandlerMap.Add("alias", delegate(UnityConfigurationSection s, XmlReader xr)
			{
				s.ReadUnwrappedElement<AliasElement>(xr, s.TypeAliases);
			});
			unknownElementHandlerMap.Add("sectionExtension", delegate(UnityConfigurationSection s, XmlReader xr)
			{
				s.DeserializeSectionExtension(xr);
			});
			unknownElementHandlerMap.Add("namespace", delegate(UnityConfigurationSection s, XmlReader xr)
			{
				s.ReadUnwrappedElement<NamespaceElement>(xr, s.Namespaces);
			});
			unknownElementHandlerMap.Add("assembly", delegate(UnityConfigurationSection s, XmlReader xr)
			{
				s.ReadUnwrappedElement<AssemblyElement>(xr, s.Assemblies);
			});
			UnityConfigurationSection.UnknownElementHandlerMap = unknownElementHandlerMap;
		}

		/// <summary>
		/// The name of the section where unity configuration is expected to be found.
		/// </summary>
		// Token: 0x04000072 RID: 114
		public const string SectionName = "unity";

		/// <summary>
		/// XML Namespace string used for IntelliSense in this section.
		/// </summary>
		// Token: 0x04000073 RID: 115
		public const string XmlNamespace = "http://schemas.microsoft.com/practices/2010/unity";

		// Token: 0x04000074 RID: 116
		private const string ContainersPropertyName = "";

		// Token: 0x04000075 RID: 117
		private const string TypeAliasesPropertyName = "aliases";

		// Token: 0x04000076 RID: 118
		private const string SectionExtensionsPropertyName = "extensions";

		// Token: 0x04000077 RID: 119
		private const string NamespacesPropertyName = "namespaces";

		// Token: 0x04000078 RID: 120
		private const string AssembliesPropertyName = "assemblies";

		// Token: 0x04000079 RID: 121
		private const string XmlnsPropertyName = "xmlns";

		// Token: 0x0400007A RID: 122
		private static readonly UnknownElementHandlerMap<UnityConfigurationSection> UnknownElementHandlerMap;

		// Token: 0x0400007B RID: 123
		[ThreadStatic]
		private static UnityConfigurationSection currentSection;

		// Token: 0x0200003F RID: 63
		private class ExtensionContext : SectionExtensionContext
		{
			// Token: 0x0600020C RID: 524 RVA: 0x0000734D File Offset: 0x0000554D
			public ExtensionContext(UnityConfigurationSection section, string prefix)
				: this(section, prefix, true)
			{
			}

			// Token: 0x0600020D RID: 525 RVA: 0x00007358 File Offset: 0x00005558
			public ExtensionContext(UnityConfigurationSection section, string prefix, bool saveAliases)
			{
				this.section = section;
				this.prefix = prefix;
				this.saveAliases = saveAliases;
			}

			/// <summary>
			/// Add a new alias to the configuration section. This is useful
			/// for those extensions that add commonly used types to configuration
			/// so users don't have to alias them repeatedly.
			/// </summary>
			/// <param name="newAlias">The alias to use.</param>
			/// <param name="aliasedType">Type the alias maps to.</param>
			// Token: 0x0600020E RID: 526 RVA: 0x00007378 File Offset: 0x00005578
			public override void AddAlias(string newAlias, Type aliasedType)
			{
				if (!this.saveAliases)
				{
					return;
				}
				string text = newAlias;
				if (!string.IsNullOrEmpty(this.prefix))
				{
					text = this.prefix + "." + text;
				}
				this.section.TypeAliases.Add(new AliasElement(text, aliasedType));
			}

			/// <summary>
			/// Add a new element to the configuration section schema.
			/// </summary>
			/// <param name="tag">Tag name in the XML.</param>
			/// <param name="elementType">Type the tag maps to.</param>
			// Token: 0x0600020F RID: 527 RVA: 0x000073C8 File Offset: 0x000055C8
			[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
			public override void AddElement(string tag, Type elementType)
			{
				Guard.ArgumentNotNull(elementType, "elementType");
				if (typeof(ContainerConfiguringElement).IsAssignableFrom(elementType))
				{
					ExtensionElementMap.AddContainerConfiguringElement(this.prefix, tag, elementType);
					return;
				}
				if (typeof(InjectionMemberElement).IsAssignableFrom(elementType))
				{
					ExtensionElementMap.AddInjectionMemberElement(this.prefix, tag, elementType);
					return;
				}
				if (typeof(ParameterValueElement).IsAssignableFrom(elementType))
				{
					ExtensionElementMap.AddParameterValueElement(this.prefix, tag, elementType);
					return;
				}
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.InvalidExtensionElementType, new object[] { elementType.Name }));
			}

			// Token: 0x04000082 RID: 130
			private readonly UnityConfigurationSection section;

			// Token: 0x04000083 RID: 131
			private readonly string prefix;

			// Token: 0x04000084 RID: 132
			private readonly bool saveAliases;
		}
	}
}
