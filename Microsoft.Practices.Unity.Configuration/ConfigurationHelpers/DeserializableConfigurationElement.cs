using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace Microsoft.Practices.Unity.Configuration.ConfigurationHelpers
{
	/// <summary>
	/// Base class for configuration elements with a default implementation of
	/// public deserialization.
	/// </summary>
	// Token: 0x02000002 RID: 2
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Deserializable", Justification = "It is spelled correctly")]
	public abstract class DeserializableConfigurationElement : ConfigurationElement
	{
		/// <summary>
		/// Load this element from the given <see cref="T:System.Xml.XmlReader" />.
		/// </summary>
		/// <param name="reader">Contains the XML to initialize from.</param>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public virtual void Deserialize(XmlReader reader)
		{
			this.DeserializeElement(reader, false);
		}

		/// <summary>
		/// Write the contents of this element to the given <see cref="T:System.Xml.XmlWriter" />.
		/// </summary>
		/// <remarks>The caller of this method has already written the start element tag before
		/// calling this method, so deriving classes only need to write the element content, not
		/// the start or end tags.</remarks>
		/// <param name="writer">Writer to send XML content to.</param>
		// Token: 0x06000002 RID: 2 RVA: 0x000020DA File Offset: 0x000002DA
		public virtual void SerializeContent(XmlWriter writer)
		{
		}
	}
}
