using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// Configuration element representing an extension to add to a container.
	/// </summary>
	// Token: 0x0200001F RID: 31
	public class ContainerExtensionElement : ContainerConfiguringElement
	{
		/// <summary>
		/// Type of the extension to add.
		/// </summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00004E50 File Offset: 0x00003050
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00004E62 File Offset: 0x00003062
		[ConfigurationProperty("type", IsRequired = true)]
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
		/// Add the extension specified in this element to the container.
		/// </summary>
		/// <param name="container">Container to configure.</param>
		// Token: 0x060000FD RID: 253 RVA: 0x00004E70 File Offset: 0x00003070
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		protected override void ConfigureContainer(IUnityContainer container)
		{
			Guard.ArgumentNotNull(container, "container");
			Type extensionType = this.GetExtensionType();
			UnityContainerExtension unityContainerExtension = (UnityContainerExtension)container.Resolve(extensionType, new ResolverOverride[0]);
			container.AddExtension(unityContainerExtension);
		}

		/// <summary>
		/// Write the contents of this element to the given <see cref="T:System.Xml.XmlWriter" />.
		/// </summary>
		/// <remarks>The caller of this method has already written the start element tag before
		/// calling this method, so deriving classes only need to write the element content, not
		/// the start or end tags.</remarks>
		/// <param name="writer">Writer to send XML content to.</param>
		// Token: 0x060000FE RID: 254 RVA: 0x00004EAA File Offset: 0x000030AA
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public override void SerializeContent(XmlWriter writer)
		{
			Guard.ArgumentNotNull(writer, "writer");
			writer.WriteAttributeString("type", this.TypeName);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004EC8 File Offset: 0x000030C8
		private Type GetExtensionType()
		{
			return TypeResolver.ResolveType(this.TypeName, true);
		}

		// Token: 0x0400003D RID: 61
		private const string TypeNamePropertyName = "type";
	}
}
