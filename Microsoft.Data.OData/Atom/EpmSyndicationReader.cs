using System;
using System.Data.Services.Common;
using System.Linq;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Reader for the EPM syndication-only. Read the EPM properties from ATOM metadata OM.
	/// </summary>
	// Token: 0x02000216 RID: 534
	internal sealed class EpmSyndicationReader : EpmReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry to which the EPM is applied.</param>
		/// <param name="inputContext">The input context currently in use.</param>
		// Token: 0x0600107C RID: 4220 RVA: 0x0003C8B8 File Offset: 0x0003AAB8
		private EpmSyndicationReader(IODataAtomReaderEntryState entryState, ODataAtomInputContext inputContext)
			: base(entryState, inputContext)
		{
		}

		/// <summary>
		/// Reads the syndication EPM for an entry.
		/// </summary>
		/// <param name="entryState">The reader entry state for the entry to which the EPM is applied.</param>
		/// <param name="inputContext">The input context currently in use.</param>
		// Token: 0x0600107D RID: 4221 RVA: 0x0003C8C4 File Offset: 0x0003AAC4
		internal static void ReadEntryEpm(IODataAtomReaderEntryState entryState, ODataAtomInputContext inputContext)
		{
			EpmSyndicationReader epmSyndicationReader = new EpmSyndicationReader(entryState, inputContext);
			epmSyndicationReader.ReadEntryEpm();
		}

		/// <summary>
		/// Reads an EPM for the entire entry.
		/// </summary>
		// Token: 0x0600107E RID: 4222 RVA: 0x0003C8E0 File Offset: 0x0003AAE0
		private void ReadEntryEpm()
		{
			AtomEntryMetadata atomEntryMetadata = base.EntryState.AtomEntryMetadata;
			EpmTargetPathSegment syndicationRoot = base.EntryState.CachedEpm.EpmTargetTree.SyndicationRoot;
			if (syndicationRoot.SubSegments.Count == 0)
			{
				return;
			}
			foreach (EpmTargetPathSegment epmTargetPathSegment in syndicationRoot.SubSegments)
			{
				if (epmTargetPathSegment.HasContent)
				{
					this.ReadPropertyValueSegment(epmTargetPathSegment, atomEntryMetadata);
				}
				else
				{
					this.ReadParentSegment(epmTargetPathSegment, atomEntryMetadata);
				}
			}
		}

		/// <summary>
		/// Reads a leaf segment which maps to a property value.
		/// </summary>
		/// <param name="targetSegment">The segment being read.</param>
		/// <param name="entryMetadata">The ATOM entry metadata to read from.</param>
		// Token: 0x0600107F RID: 4223 RVA: 0x0003C978 File Offset: 0x0003AB78
		private void ReadPropertyValueSegment(EpmTargetPathSegment targetSegment, AtomEntryMetadata entryMetadata)
		{
			EntityPropertyMappingInfo epmInfo = targetSegment.EpmInfo;
			switch (epmInfo.Attribute.TargetSyndicationItem)
			{
			case SyndicationItemProperty.Updated:
				if (base.MessageReaderSettings.ReaderBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient)
				{
					if (entryMetadata.UpdatedString != null)
					{
						base.SetEntryEpmValue(targetSegment.EpmInfo, entryMetadata.UpdatedString);
						return;
					}
				}
				else if (entryMetadata.Updated != null)
				{
					base.SetEntryEpmValue(targetSegment.EpmInfo, XmlConvert.ToString(entryMetadata.Updated.Value));
					return;
				}
				break;
			case SyndicationItemProperty.Published:
				if (base.MessageReaderSettings.ReaderBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient)
				{
					if (entryMetadata.PublishedString != null)
					{
						base.SetEntryEpmValue(targetSegment.EpmInfo, entryMetadata.PublishedString);
						return;
					}
				}
				else if (entryMetadata.Published != null)
				{
					base.SetEntryEpmValue(targetSegment.EpmInfo, XmlConvert.ToString(entryMetadata.Published.Value));
					return;
				}
				break;
			case SyndicationItemProperty.Rights:
				this.ReadTextConstructEpm(targetSegment, entryMetadata.Rights);
				return;
			case SyndicationItemProperty.Summary:
				this.ReadTextConstructEpm(targetSegment, entryMetadata.Summary);
				return;
			case SyndicationItemProperty.Title:
				this.ReadTextConstructEpm(targetSegment, entryMetadata.Title);
				return;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmSyndicationReader_ReadEntryEpm_ContentTarget));
			}
		}

		/// <summary>
		/// Reads a non-leaf segment which has sub segments.
		/// </summary>
		/// <param name="targetSegment">The segment being read.</param>
		/// <param name="entryMetadata">The ATOM entry metadata to read from.</param>
		// Token: 0x06001080 RID: 4224 RVA: 0x0003CABC File Offset: 0x0003ACBC
		private void ReadParentSegment(EpmTargetPathSegment targetSegment, AtomEntryMetadata entryMetadata)
		{
			string segmentName;
			if ((segmentName = targetSegment.SegmentName) != null)
			{
				if (!(segmentName == "author"))
				{
					if (!(segmentName == "contributor"))
					{
						goto IL_00B3;
					}
					AtomPersonMetadata atomPersonMetadata = entryMetadata.Contributors.FirstOrDefault<AtomPersonMetadata>();
					if (atomPersonMetadata != null)
					{
						this.ReadPersonEpm(base.EntryState.Entry.Properties.ToReadOnlyEnumerable<ODataProperty>("Properties"), base.EntryState.EntityType.ToTypeReference(), targetSegment, atomPersonMetadata);
						return;
					}
				}
				else
				{
					AtomPersonMetadata atomPersonMetadata2 = entryMetadata.Authors.FirstOrDefault<AtomPersonMetadata>();
					if (atomPersonMetadata2 != null)
					{
						this.ReadPersonEpm(base.EntryState.Entry.Properties.ToReadOnlyEnumerable<ODataProperty>("Properties"), base.EntryState.EntityType.ToTypeReference(), targetSegment, atomPersonMetadata2);
						return;
					}
				}
				return;
			}
			IL_00B3:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmSyndicationReader_ReadParentSegment_TargetSegmentName));
		}

		/// <summary>
		/// Reads EPM values from a person construct (author or contributor).
		/// </summary>
		/// <param name="targetList">The target list, this can be either a list of properties (on entry or complex value),
		/// or a list of items (for a collection of primitive types).</param>
		/// <param name="targetTypeReference">The type of the value on which to set the property (can be entity, complex or primitive).</param>
		/// <param name="targetSegment">The target segment which points to either author or contributor element.</param>
		/// <param name="personMetadata">The person ATOM metadata to read from.</param>
		// Token: 0x06001081 RID: 4225 RVA: 0x0003CB90 File Offset: 0x0003AD90
		private void ReadPersonEpm(ReadOnlyEnumerable<ODataProperty> targetList, IEdmTypeReference targetTypeReference, EpmTargetPathSegment targetSegment, AtomPersonMetadata personMetadata)
		{
			foreach (EpmTargetPathSegment epmTargetPathSegment in targetSegment.SubSegments)
			{
				switch (epmTargetPathSegment.EpmInfo.Attribute.TargetSyndicationItem)
				{
				case SyndicationItemProperty.AuthorEmail:
				case SyndicationItemProperty.ContributorEmail:
				{
					string email = personMetadata.Email;
					if (email != null)
					{
						base.SetEpmValue(targetList, targetTypeReference, epmTargetPathSegment.EpmInfo, email);
					}
					break;
				}
				case SyndicationItemProperty.AuthorName:
				case SyndicationItemProperty.ContributorName:
				{
					string name = personMetadata.Name;
					if (name != null)
					{
						base.SetEpmValue(targetList, targetTypeReference, epmTargetPathSegment.EpmInfo, name);
					}
					break;
				}
				case SyndicationItemProperty.AuthorUri:
				case SyndicationItemProperty.ContributorUri:
				{
					string uriFromEpm = personMetadata.UriFromEpm;
					if (uriFromEpm != null)
					{
						base.SetEpmValue(targetList, targetTypeReference, epmTargetPathSegment.EpmInfo, uriFromEpm);
					}
					break;
				}
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmSyndicationReader_ReadPersonEpm));
				}
			}
		}

		/// <summary>
		/// Reads the value of the ATOM text construct and sets it to the EPM.
		/// </summary>
		/// <param name="targetSegment">The EPM target segment for the value to read.</param>
		/// <param name="textConstruct">The text construct to read it from (can be null).</param>
		// Token: 0x06001082 RID: 4226 RVA: 0x0003CC80 File Offset: 0x0003AE80
		private void ReadTextConstructEpm(EpmTargetPathSegment targetSegment, AtomTextConstruct textConstruct)
		{
			if (textConstruct != null && textConstruct.Text != null)
			{
				base.SetEntryEpmValue(targetSegment.EpmInfo, textConstruct.Text);
			}
		}
	}
}
