using System;
using Microsoft.Data.OData;
using Microsoft.Data.OData.Metadata;

namespace System.Data.Services.Common
{
	/// <summary>Attribute that specifies a custom mapping between properties of an entity type and elements of an entry in an Open Data Protocol (OData) feed returned by the data service. </summary>
	// Token: 0x020001EF RID: 495
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	public sealed class EntityPropertyMappingAttribute : Attribute
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" />.</summary>
		/// <param name="sourcePath">The name of the property, as string, of the entity type that is mapped to the specified property of the feed item.</param>
		/// <param name="targetSyndicationItem">A <see cref="T:System.Data.Services.Common.SyndicationItemProperty" /> value that represents the element in the feed to which to map the property. This value must be set to None if the <see cref="P:System.Data.Services.Common.EntityPropertyMappingAttribute.TargetPath" /> is not null.</param>
		/// <param name="targetTextContentKind">A <see cref="P:System.Data.Services.Common.EntityPropertyMappingAttribute.TargetTextContentKind" /> value that identifies the format of the content to display in the feed.</param>
		/// <param name="keepInContent">Boolean value that is true when the property being mapped must appear both in its mapped-to location and in the content section of the feed. </param>
		// Token: 0x06000F31 RID: 3889 RVA: 0x00036AA0 File Offset: 0x00034CA0
		public EntityPropertyMappingAttribute(string sourcePath, SyndicationItemProperty targetSyndicationItem, SyndicationTextContentKind targetTextContentKind, bool keepInContent)
		{
			if (string.IsNullOrEmpty(sourcePath))
			{
				throw new ArgumentException(Strings.EntityPropertyMapping_EpmAttribute("sourcePath"));
			}
			this.sourcePath = sourcePath;
			this.targetPath = targetSyndicationItem.ToTargetPath();
			this.targetSyndicationItem = targetSyndicationItem;
			this.targetTextContentKind = targetTextContentKind;
			this.targetNamespacePrefix = "atom";
			this.targetNamespaceUri = "http://www.w3.org/2005/Atom";
			this.keepInContent = keepInContent;
		}

		/// <summary>Creates an instance of the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> to map a property to a custom feed element.</summary>
		/// <param name="sourcePath">The name of the property of the entity type, as string, that is mapped to the specified property in the feed.</param>
		/// <param name="targetPath">The name of the target, as string, in the resulting feed to which the property is mapped.</param>
		/// <param name="targetNamespacePrefix">This parameter, together with <paramref name="targetNamespaceUri" />, specifies the namespace in which the <paramref name="targetPath " />element exists.</param>
		/// <param name="targetNamespaceUri">Specifies the namespace URI of the element, as string, specified by the <paramref name="targetNamespaceUri" /> property. </param>
		/// <param name="keepInContent">Boolean value that is true when the property being mapped must appear both in its mapped-to location and in the content section of the feed. </param>
		// Token: 0x06000F32 RID: 3890 RVA: 0x00036B0C File Offset: 0x00034D0C
		public EntityPropertyMappingAttribute(string sourcePath, string targetPath, string targetNamespacePrefix, string targetNamespaceUri, bool keepInContent)
		{
			if (string.IsNullOrEmpty(sourcePath))
			{
				throw new ArgumentException(Strings.EntityPropertyMapping_EpmAttribute("sourcePath"));
			}
			this.sourcePath = sourcePath;
			if (string.IsNullOrEmpty(targetPath))
			{
				throw new ArgumentException(Strings.EntityPropertyMapping_EpmAttribute("targetPath"));
			}
			if (targetPath[0] == '@')
			{
				throw new ArgumentException(Strings.EntityPropertyMapping_InvalidTargetPath(targetPath));
			}
			this.targetPath = targetPath;
			this.targetSyndicationItem = SyndicationItemProperty.CustomProperty;
			this.targetTextContentKind = SyndicationTextContentKind.Plaintext;
			this.targetNamespacePrefix = targetNamespacePrefix;
			if (string.IsNullOrEmpty(targetNamespaceUri))
			{
				throw new ArgumentException(Strings.EntityPropertyMapping_EpmAttribute("targetNamespaceUri"));
			}
			this.targetNamespaceUri = targetNamespaceUri;
			Uri uri;
			if (!Uri.TryCreate(targetNamespaceUri, UriKind.Absolute, out uri))
			{
				throw new ArgumentException(Strings.EntityPropertyMapping_TargetNamespaceUriNotValid(targetNamespaceUri));
			}
			this.keepInContent = keepInContent;
		}

		/// <summary>Gets the name of the property of the syndication item that will be mapped to the specified element of the feed.</summary>
		/// <returns>String value that contains property name.</returns>
		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000F33 RID: 3891 RVA: 0x00036BCB File Offset: 0x00034DCB
		public string SourcePath
		{
			get
			{
				return this.sourcePath;
			}
		}

		/// <summary>Gets the name of the custom target in the feed to which the property is mapped.</summary>
		/// <returns>String value with target XML element or attribute.</returns>
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x00036BD3 File Offset: 0x00034DD3
		public string TargetPath
		{
			get
			{
				return this.targetPath;
			}
		}

		/// <summary>Gets the syndication item in the entry targeted by the mapping.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Common.SyndicationItemProperty" /> value that is the target of the mapping.</returns>
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x00036BDB File Offset: 0x00034DDB
		public SyndicationItemProperty TargetSyndicationItem
		{
			get
			{
				return this.targetSyndicationItem;
			}
		}

		/// <summary>Gets a string value that, together with <see cref="P:System.Data.Services.Common.EntityPropertyMappingAttribute.TargetNamespaceUri" />, specifies the namespace in which the <see cref="P:System.Data.Services.Common.EntityPropertyMappingAttribute.TargetPath" />element exists.</summary>
		/// <returns>String value that contains the target namespace prefix.</returns>
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x00036BE3 File Offset: 0x00034DE3
		public string TargetNamespacePrefix
		{
			get
			{
				return this.targetNamespacePrefix;
			}
		}

		/// <summary>Gets a string value that specifies the namespace URI of the element specified by the <see cref="P:System.Data.Services.Common.EntityPropertyMappingAttribute.TargetPath" /> property.</summary>
		/// <returns>String that contains the namespace URI.</returns>
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00036BEB File Offset: 0x00034DEB
		public string TargetNamespaceUri
		{
			get
			{
				return this.targetNamespaceUri;
			}
		}

		/// <summary>Gets the type of content of the property mapped by <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" />.</summary>
		/// <returns>A string that identifies the type of content in the feed element.</returns>
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00036BF3 File Offset: 0x00034DF3
		public SyndicationTextContentKind TargetTextContentKind
		{
			get
			{
				return this.targetTextContentKind;
			}
		}

		/// <summary>Gets a Boolean value that indicates whether a property value should be repeated both in the content section of the feed and in the mapped location.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that is true when the property is mapped into both locations in the feed; otherwise, false.</returns>
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x00036BFB File Offset: 0x00034DFB
		public bool KeepInContent
		{
			get
			{
				return this.keepInContent;
			}
		}

		/// <summary>
		/// Source property path.
		/// </summary>
		// Token: 0x0400054A RID: 1354
		private readonly string sourcePath;

		/// <summary>
		/// Target Xml element/attribute.
		/// </summary>
		// Token: 0x0400054B RID: 1355
		private readonly string targetPath;

		/// <summary>
		/// If mapping to syndication element, the name of syndication item.
		/// </summary>
		// Token: 0x0400054C RID: 1356
		private readonly SyndicationItemProperty targetSyndicationItem;

		/// <summary>
		/// If mapping to syndication content, the content type of syndication item.
		/// </summary>
		// Token: 0x0400054D RID: 1357
		private readonly SyndicationTextContentKind targetTextContentKind;

		/// <summary>
		/// If mapping to non-syndication element/attribute, the namespace prefix for the 
		/// target element/attribute.
		/// </summary>
		// Token: 0x0400054E RID: 1358
		private readonly string targetNamespacePrefix;

		/// <summary>
		/// If mapping to non-syndication element/attribute, the namespace for the 
		/// target element/attribute.
		/// </summary>
		// Token: 0x0400054F RID: 1359
		private readonly string targetNamespaceUri;

		/// <summary>
		/// The content can optionally be kept in the original location along with the 
		/// newly mapping location by setting this option to true, false by default.
		/// </summary>
		// Token: 0x04000550 RID: 1360
		private readonly bool keepInContent;
	}
}
