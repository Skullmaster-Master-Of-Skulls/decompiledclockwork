using System;
using System.Globalization;
using System.IO;
using System.Runtime.Versioning;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Represents a section within a configuration file.</summary>
	// Token: 0x02000038 RID: 56
	public abstract class ConfigurationSection : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationSection" /> class.</summary>
		// Token: 0x06000294 RID: 660 RVA: 0x000116BB File Offset: 0x0000F8BB
		protected ConfigurationSection()
		{
			this._section = new SectionInformation(this);
		}

		/// <summary>Gets a <see cref="T:System.Configuration.SectionInformation" /> object that contains the non-customizable information and functionality of the <see cref="T:System.Configuration.ConfigurationSection" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.SectionInformation" /> that contains the non-customizable information and functionality of the <see cref="T:System.Configuration.ConfigurationSection" />.</returns>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000295 RID: 661 RVA: 0x000116CF File Offset: 0x0000F8CF
		public SectionInformation SectionInformation
		{
			get
			{
				return this._section;
			}
		}

		/// <summary>Returns a custom object when overridden in a derived class.</summary>
		/// <returns>The object representing the section.</returns>
		// Token: 0x06000296 RID: 662 RVA: 0x00010184 File Offset: 0x0000E384
		protected internal virtual object GetRuntimeObject()
		{
			return this;
		}

		/// <summary>Indicates whether this configuration element has been modified since it was last saved or loaded when implemented in a derived class.</summary>
		/// <returns>
		///   <see langword="true" /> if the element has been modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000297 RID: 663 RVA: 0x000116D7 File Offset: 0x0000F8D7
		protected internal override bool IsModified()
		{
			return this.SectionInformation.IsModifiedFlags() || base.IsModified();
		}

		/// <summary>Resets the value of the <see cref="M:System.Configuration.ConfigurationElement.IsModified" /> method to <see langword="false" /> when implemented in a derived class.</summary>
		// Token: 0x06000298 RID: 664 RVA: 0x000116EE File Offset: 0x0000F8EE
		protected internal override void ResetModified()
		{
			this.SectionInformation.ResetModifiedFlags();
			base.ResetModified();
		}

		/// <summary>Reads XML from the configuration file.</summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> object, which reads from the configuration file.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///   <paramref name="reader" /> found no elements in the configuration file.</exception>
		// Token: 0x06000299 RID: 665 RVA: 0x00011701 File Offset: 0x0000F901
		protected internal virtual void DeserializeSection(XmlReader reader)
		{
			if (!reader.Read() || reader.NodeType != XmlNodeType.Element)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_expected_to_find_element"), reader);
			}
			this.DeserializeElement(reader, false);
		}

		/// <summary>Creates an XML string containing an unmerged view of the <see cref="T:System.Configuration.ConfigurationSection" /> object as a single section to write to a file.</summary>
		/// <param name="parentElement">The <see cref="T:System.Configuration.ConfigurationElement" /> instance to use as the parent when performing the un-merge.</param>
		/// <param name="name">The name of the section to create.</param>
		/// <param name="saveMode">The <see cref="T:System.Configuration.ConfigurationSaveMode" /> instance to use when writing to a string.</param>
		/// <returns>An XML string containing an unmerged view of the <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
		// Token: 0x0600029A RID: 666 RVA: 0x00011730 File Offset: 0x0000F930
		protected internal virtual string SerializeSection(ConfigurationElement parentElement, string name, ConfigurationSaveMode saveMode)
		{
			if (base.CurrentConfiguration != null && base.CurrentConfiguration.TargetFramework != null && !this.ShouldSerializeSectionInTargetVersion(base.CurrentConfiguration.TargetFramework))
			{
				return string.Empty;
			}
			ConfigurationElement.ValidateElement(this, null, true);
			ConfigurationElement configurationElement = base.CreateElement(base.GetType());
			configurationElement.Unmerge(this, parentElement, saveMode);
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlTextWriter.Indentation = 4;
			xmlTextWriter.IndentChar = ' ';
			configurationElement.DataToWriteInternal = saveMode != ConfigurationSaveMode.Minimal;
			if (base.CurrentConfiguration != null && base.CurrentConfiguration.TargetFramework != null)
			{
				this._configRecord.SectionsStack.Push(this);
			}
			configurationElement.SerializeToXmlElement(xmlTextWriter, name);
			if (base.CurrentConfiguration != null && base.CurrentConfiguration.TargetFramework != null)
			{
				this._configRecord.SectionsStack.Pop();
			}
			xmlTextWriter.Flush();
			return stringWriter.ToString();
		}

		/// <summary>Indicates whether the specified property should be serialized when the configuration object hierarchy is serialized for the specified target version of the .NET Framework.</summary>
		/// <param name="property">The <see cref="T:System.Configuration.ConfigurationProperty" /> object that is a candidate for serialization.</param>
		/// <param name="propertyName">The name of the <see cref="T:System.Configuration.ConfigurationProperty" /> object as it occurs in XML.</param>
		/// <param name="targetFramework">The target version of the .NET Framework.</param>
		/// <param name="parentConfigurationElement">The parent element of the property.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="property" /> should be serialized; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600029B RID: 667 RVA: 0x0000871A File Offset: 0x0000691A
		protected internal virtual bool ShouldSerializePropertyInTargetVersion(ConfigurationProperty property, string propertyName, FrameworkName targetFramework, ConfigurationElement parentConfigurationElement)
		{
			return true;
		}

		/// <summary>Indicates whether the specified element should be serialized when the configuration object hierarchy is serialized for the specified target version of the .NET Framework.</summary>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> object that is a candidate for serialization.</param>
		/// <param name="elementName">The name of the <see cref="T:System.Configuration.ConfigurationElement" /> object as it occurs in XML.</param>
		/// <param name="targetFramework">The target version of the .NET Framework.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="element" /> should be serialized; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600029C RID: 668 RVA: 0x0000871A File Offset: 0x0000691A
		protected internal virtual bool ShouldSerializeElementInTargetVersion(ConfigurationElement element, string elementName, FrameworkName targetFramework)
		{
			return true;
		}

		/// <summary>Indicates whether the current <see cref="T:System.Configuration.ConfigurationSection" /> instance should be serialized when the configuration object hierarchy is serialized for the specified target version of the .NET Framework.</summary>
		/// <param name="targetFramework">The target version of the .NET Framework.</param>
		/// <returns>
		///   <see langword="true" /> if the current section should be serialized; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600029D RID: 669 RVA: 0x0000871A File Offset: 0x0000691A
		protected internal virtual bool ShouldSerializeSectionInTargetVersion(FrameworkName targetFramework)
		{
			return true;
		}

		// Token: 0x04000205 RID: 517
		private SectionInformation _section;
	}
}
