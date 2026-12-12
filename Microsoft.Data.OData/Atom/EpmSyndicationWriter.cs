using System;
using System.Collections.Generic;
using System.Data.Services.Common;
using System.Globalization;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Writer for the EPM syndication-only. Writes the EPM properties into ATOM metadata OM.
	/// </summary>
	// Token: 0x0200026A RID: 618
	internal sealed class EpmSyndicationWriter : EpmWriter
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="epmTargetTree">The EPM target tree to use.</param>
		/// <param name="atomOutputContext">The output context currently in use.</param>
		// Token: 0x06001467 RID: 5223 RVA: 0x0004C34B File Offset: 0x0004A54B
		private EpmSyndicationWriter(EpmTargetTree epmTargetTree, ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
			this.epmTargetTree = epmTargetTree;
			this.entryMetadata = new AtomEntryMetadata();
		}

		/// <summary>
		/// Writes the syndication part of EPM for an entry into ATOM metadata OM.
		/// </summary>
		/// <param name="epmTargetTree">The EPM target tree to use.</param>
		/// <param name="epmValueCache">The entry properties value cache to use to access the properties.</param>
		/// <param name="type">The type of the entry.</param>
		/// <param name="atomOutputContext">The output context currently in use.</param>
		/// <returns>The ATOM metadata OM with the EPM values populated.</returns>
		// Token: 0x06001468 RID: 5224 RVA: 0x0004C368 File Offset: 0x0004A568
		internal static AtomEntryMetadata WriteEntryEpm(EpmTargetTree epmTargetTree, EntryPropertiesValueCache epmValueCache, IEdmEntityTypeReference type, ODataAtomOutputContext atomOutputContext)
		{
			EpmSyndicationWriter epmSyndicationWriter = new EpmSyndicationWriter(epmTargetTree, atomOutputContext);
			return epmSyndicationWriter.WriteEntryEpm(epmValueCache, type);
		}

		/// <summary>
		/// Creates a text ATOM value.
		/// </summary>
		/// <param name="textValue">The text value to use.</param>
		/// <param name="contentKind">The content kind of the value.</param>
		/// <returns>The Atom text value.</returns>
		// Token: 0x06001469 RID: 5225 RVA: 0x0004C388 File Offset: 0x0004A588
		private static AtomTextConstruct CreateAtomTextConstruct(string textValue, SyndicationTextContentKind contentKind)
		{
			AtomTextConstructKind atomTextConstructKind;
			switch (contentKind)
			{
			case SyndicationTextContentKind.Plaintext:
				atomTextConstructKind = AtomTextConstructKind.Text;
				break;
			case SyndicationTextContentKind.Html:
				atomTextConstructKind = AtomTextConstructKind.Html;
				break;
			case SyndicationTextContentKind.Xhtml:
				atomTextConstructKind = AtomTextConstructKind.Xhtml;
				break;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmSyndicationWriter_CreateAtomTextConstruct));
			}
			return new AtomTextConstruct
			{
				Kind = atomTextConstructKind,
				Text = textValue
			};
		}

		/// <summary>
		/// Given an object returns the corresponding DateTimeOffset value through conversions.
		/// </summary>
		/// <param name="propertyValue">Object containing property value.</param>
		/// <param name="targetProperty">The target syndication property for the mapping (used for exception messages).</param>
		/// <param name="writerBehavior">The current settings to control the behavior of the writer.</param>
		/// <returns>DateTimeOffset after conversion.</returns>
		// Token: 0x0600146A RID: 5226 RVA: 0x0004C3E0 File Offset: 0x0004A5E0
		private static DateTimeOffset CreateDateTimeValue(object propertyValue, SyndicationItemProperty targetProperty, ODataWriterBehavior writerBehavior)
		{
			if (propertyValue == null)
			{
				return DateTimeOffset.Now;
			}
			if (propertyValue is DateTimeOffset)
			{
				return (DateTimeOffset)propertyValue;
			}
			if (propertyValue is DateTime)
			{
				return new DateTimeOffset((DateTime)propertyValue);
			}
			string text = propertyValue as string;
			if (text == null)
			{
				DateTimeOffset dateTimeOffset;
				try
				{
					dateTimeOffset = new DateTimeOffset(Convert.ToDateTime(propertyValue, CultureInfo.InvariantCulture));
				}
				catch (Exception ex)
				{
					if (!ExceptionUtils.IsCatchableExceptionType(ex))
					{
						throw;
					}
					throw new ODataException(Strings.EpmSyndicationWriter_DateTimePropertyCanNotBeConverted(targetProperty.ToString()));
				}
				return dateTimeOffset;
			}
			DateTimeOffset dateTimeOffset2;
			if (DateTimeOffset.TryParse(text, out dateTimeOffset2))
			{
				return dateTimeOffset2;
			}
			DateTime dateTime;
			if (!DateTime.TryParse(text, out dateTime))
			{
				throw new ODataException(Strings.EpmSyndicationWriter_DateTimePropertyCanNotBeConverted(targetProperty.ToString()));
			}
			return new DateTimeOffset(dateTime);
		}

		/// <summary>
		/// Given an object returns the corresponding string representation of the value.
		/// </summary>
		/// <param name="propertyValue">Object containing property value.</param>
		/// <param name="writerBehavior">The current settings to control the behavior of the writer.</param>
		/// <returns>String representation of the property value.</returns>
		// Token: 0x0600146B RID: 5227 RVA: 0x0004C4A0 File Offset: 0x0004A6A0
		private static string CreateDateTimeStringValue(object propertyValue, ODataWriterBehavior writerBehavior)
		{
			if (propertyValue == null)
			{
				propertyValue = DateTimeOffset.Now;
			}
			if (propertyValue is DateTime)
			{
				propertyValue = new DateTimeOffset((DateTime)propertyValue);
			}
			if (propertyValue is DateTimeOffset)
			{
				return ODataAtomConvert.ToAtomString((DateTimeOffset)propertyValue);
			}
			return EpmWriterUtils.GetPropertyValueAsText(propertyValue);
		}

		/// <summary>
		/// Writes the syndication part of EPM for an entry into ATOM metadata OM.
		/// </summary>
		/// <param name="epmValueCache">The entry properties value cache to use to access the properties.</param>
		/// <param name="entityType">The type of the entry.</param>
		/// <returns>The ATOM metadata OM with the EPM values populated.</returns>
		// Token: 0x0600146C RID: 5228 RVA: 0x0004C4F0 File Offset: 0x0004A6F0
		private AtomEntryMetadata WriteEntryEpm(EntryPropertiesValueCache epmValueCache, IEdmEntityTypeReference entityType)
		{
			EpmTargetPathSegment syndicationRoot = this.epmTargetTree.SyndicationRoot;
			if (syndicationRoot.SubSegments.Count == 0)
			{
				return null;
			}
			foreach (EpmTargetPathSegment epmTargetPathSegment in syndicationRoot.SubSegments)
			{
				if (epmTargetPathSegment.HasContent)
				{
					EntityPropertyMappingInfo epmInfo = epmTargetPathSegment.EpmInfo;
					object obj = base.ReadEntryPropertyValue(epmInfo, epmValueCache, entityType);
					string propertyValueAsText = EpmWriterUtils.GetPropertyValueAsText(obj);
					switch (epmInfo.Attribute.TargetSyndicationItem)
					{
					case SyndicationItemProperty.Updated:
						if (base.WriterBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient)
						{
							this.entryMetadata.UpdatedString = EpmSyndicationWriter.CreateDateTimeStringValue(obj, base.WriterBehavior);
						}
						else
						{
							this.entryMetadata.Updated = new DateTimeOffset?(EpmSyndicationWriter.CreateDateTimeValue(obj, SyndicationItemProperty.Updated, base.WriterBehavior));
						}
						break;
					case SyndicationItemProperty.Published:
						if (base.WriterBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient)
						{
							this.entryMetadata.PublishedString = EpmSyndicationWriter.CreateDateTimeStringValue(obj, base.WriterBehavior);
						}
						else
						{
							this.entryMetadata.Published = new DateTimeOffset?(EpmSyndicationWriter.CreateDateTimeValue(obj, SyndicationItemProperty.Published, base.WriterBehavior));
						}
						break;
					case SyndicationItemProperty.Rights:
						this.entryMetadata.Rights = EpmSyndicationWriter.CreateAtomTextConstruct(propertyValueAsText, epmInfo.Attribute.TargetTextContentKind);
						break;
					case SyndicationItemProperty.Summary:
						this.entryMetadata.Summary = EpmSyndicationWriter.CreateAtomTextConstruct(propertyValueAsText, epmInfo.Attribute.TargetTextContentKind);
						break;
					case SyndicationItemProperty.Title:
						this.entryMetadata.Title = EpmSyndicationWriter.CreateAtomTextConstruct(propertyValueAsText, epmInfo.Attribute.TargetTextContentKind);
						break;
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmSyndicationWriter_WriteEntryEpm_ContentTarget));
					}
				}
				else
				{
					this.WriteParentSegment(epmTargetPathSegment, epmValueCache, entityType);
				}
			}
			return this.entryMetadata;
		}

		/// <summary>
		/// Writes a non-leaf segment which has sub segments.
		/// </summary>
		/// <param name="targetSegment">The segment being written</param>
		/// <param name="epmValueCache">EPM value cache to use to get property values, or a primitive value</param>
		/// <param name="typeReference">The type of the entry or collection item.</param>
		// Token: 0x0600146D RID: 5229 RVA: 0x0004C6D0 File Offset: 0x0004A8D0
		private void WriteParentSegment(EpmTargetPathSegment targetSegment, object epmValueCache, IEdmTypeReference typeReference)
		{
			if (targetSegment.SegmentName == "author")
			{
				AtomPersonMetadata atomPersonMetadata = this.WritePersonEpm(targetSegment, epmValueCache, typeReference);
				if (atomPersonMetadata != null)
				{
					List<AtomPersonMetadata> list = (List<AtomPersonMetadata>)this.entryMetadata.Authors;
					if (list == null)
					{
						list = new List<AtomPersonMetadata>();
						this.entryMetadata.Authors = list;
					}
					list.Add(atomPersonMetadata);
					return;
				}
			}
			else
			{
				if (!(targetSegment.SegmentName == "contributor"))
				{
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmSyndicationWriter_WriteParentSegment_TargetSegmentName));
				}
				AtomPersonMetadata atomPersonMetadata2 = this.WritePersonEpm(targetSegment, epmValueCache, typeReference);
				if (atomPersonMetadata2 != null)
				{
					List<AtomPersonMetadata> list2 = (List<AtomPersonMetadata>)this.entryMetadata.Contributors;
					if (list2 == null)
					{
						list2 = new List<AtomPersonMetadata>();
						this.entryMetadata.Contributors = list2;
					}
					list2.Add(atomPersonMetadata2);
					return;
				}
			}
		}

		/// <summary>
		/// Writes EPM value to a person construct (author or contributor).
		/// </summary>
		/// <param name="targetSegment">The target segment which points to either author or contributor element.</param>
		/// <param name="epmValueCache">EPM value cache to use to get property values, or a primitive value</param>
		/// <param name="typeReference">The type of the entry or collection item.</param>
		/// <returns>The person metadata or null if no person metadata should be written for this mapping.</returns>
		// Token: 0x0600146E RID: 5230 RVA: 0x0004C78C File Offset: 0x0004A98C
		private AtomPersonMetadata WritePersonEpm(EpmTargetPathSegment targetSegment, object epmValueCache, IEdmTypeReference typeReference)
		{
			AtomPersonMetadata atomPersonMetadata = null;
			foreach (EpmTargetPathSegment epmTargetPathSegment in targetSegment.SubSegments)
			{
				string propertyValueAsText = this.GetPropertyValueAsText(epmTargetPathSegment, epmValueCache, typeReference);
				if (propertyValueAsText != null)
				{
					switch (epmTargetPathSegment.EpmInfo.Attribute.TargetSyndicationItem)
					{
					case SyndicationItemProperty.AuthorEmail:
					case SyndicationItemProperty.ContributorEmail:
						if (propertyValueAsText != null && propertyValueAsText.Length > 0)
						{
							if (atomPersonMetadata == null)
							{
								atomPersonMetadata = new AtomPersonMetadata();
							}
							atomPersonMetadata.Email = propertyValueAsText;
						}
						break;
					case SyndicationItemProperty.AuthorName:
					case SyndicationItemProperty.ContributorName:
						if (propertyValueAsText != null)
						{
							if (atomPersonMetadata == null)
							{
								atomPersonMetadata = new AtomPersonMetadata();
							}
							atomPersonMetadata.Name = propertyValueAsText;
						}
						break;
					case SyndicationItemProperty.AuthorUri:
					case SyndicationItemProperty.ContributorUri:
						if (propertyValueAsText != null && propertyValueAsText.Length > 0)
						{
							if (atomPersonMetadata == null)
							{
								atomPersonMetadata = new AtomPersonMetadata();
							}
							atomPersonMetadata.UriFromEpm = propertyValueAsText;
						}
						break;
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmSyndicationWriter_WritePersonEpm));
					}
				}
			}
			return atomPersonMetadata;
		}

		/// <summary>
		/// Given a target segment the method returns the text value of the property mapped to that segment to be used in EPM.
		/// </summary>
		/// <param name="targetSegment">The target segment to read the value for.</param>
		/// <param name="epmValueCache">EPM value cache to use to get property values, or a primitive value</param>
		/// <param name="typeReference">The type of the entry or collection item.</param>
		/// <returns>The test representation of the value, or the method throws if the text representation was not possible to obtain.</returns>
		// Token: 0x0600146F RID: 5231 RVA: 0x0004C88C File Offset: 0x0004AA8C
		private string GetPropertyValueAsText(EpmTargetPathSegment targetSegment, object epmValueCache, IEdmTypeReference typeReference)
		{
			EntryPropertiesValueCache entryPropertiesValueCache = epmValueCache as EntryPropertiesValueCache;
			object obj;
			if (entryPropertiesValueCache != null)
			{
				obj = base.ReadEntryPropertyValue(targetSegment.EpmInfo, entryPropertiesValueCache, typeReference.AsEntity());
			}
			else
			{
				obj = epmValueCache;
				ValidationUtils.ValidateIsExpectedPrimitiveType(obj, typeReference);
			}
			return EpmWriterUtils.GetPropertyValueAsText(obj);
		}

		/// <summary>The EPM target tree to use.</summary>
		// Token: 0x04000735 RID: 1845
		private readonly EpmTargetTree epmTargetTree;

		/// <summary>Atom entry metadata to write to.</summary>
		// Token: 0x04000736 RID: 1846
		private readonly AtomEntryMetadata entryMetadata;
	}
}
