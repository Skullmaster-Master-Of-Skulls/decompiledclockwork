using System;
using System.Configuration;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Represents a configuration handler for protocols.</summary>
	// Token: 0x0200073A RID: 1850
	public sealed class ProtocolsConfigurationHandler : IConfigurationSectionHandler
	{
		/// <summary>Creates a new protocols configuration object.</summary>
		/// <param name="parent">The parent configuration section.</param>
		/// <param name="configContextObj">The configuration context object.</param>
		/// <param name="section">The configuration section to create.</param>
		/// <returns>The new protocols configuration object.</returns>
		// Token: 0x06005935 RID: 22837 RVA: 0x00137234 File Offset: 0x00135434
		public object Create(object parent, object configContextObj, XmlNode section)
		{
			return new ProtocolsConfiguration(section);
		}
	}
}
