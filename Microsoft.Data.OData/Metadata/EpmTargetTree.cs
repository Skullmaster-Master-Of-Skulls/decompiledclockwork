using System;
using System.Collections.Generic;
using System.Data.Services.Common;
using System.Diagnostics;
using System.Linq;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Tree representing the targetName properties in all the EntityPropertyMappingAttributes for a type.
	/// </summary>
	// Token: 0x02000214 RID: 532
	internal sealed class EpmTargetTree
	{
		/// <summary>
		/// Initializes the sub-trees for syndication and non-syndication content.
		/// </summary>
		// Token: 0x06001068 RID: 4200 RVA: 0x0003C211 File Offset: 0x0003A411
		internal EpmTargetTree()
		{
			this.syndicationRoot = new EpmTargetPathSegment();
			this.nonSyndicationRoot = new EpmTargetPathSegment();
		}

		/// <summary>
		/// Root of the sub-tree for syndication content.
		/// </summary>
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0003C22F File Offset: 0x0003A42F
		internal EpmTargetPathSegment SyndicationRoot
		{
			get
			{
				return this.syndicationRoot;
			}
		}

		/// <summary>
		/// Root of the sub-tree for custom content.
		/// </summary>
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0003C237 File Offset: 0x0003A437
		internal EpmTargetPathSegment NonSyndicationRoot
		{
			get
			{
				return this.nonSyndicationRoot;
			}
		}

		/// <summary>
		/// Minimum protocol version required to serialize this target tree.
		/// </summary>
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0003C23F File Offset: 0x0003A43F
		internal ODataVersion MinimumODataProtocolVersion
		{
			get
			{
				if (this.countOfNonContentV2Mappings > 0)
				{
					return ODataVersion.V2;
				}
				return ODataVersion.V1;
			}
		}

		/// <summary>
		/// Adds a path to the tree which is obtained by looking at the EntityPropertyMappingAttribute in the <paramref name="epmInfo" />.
		/// </summary>
		/// <param name="epmInfo">EnitityPropertyMappingInfo holding the target path</param>
		// Token: 0x0600106C RID: 4204 RVA: 0x0003C2AC File Offset: 0x0003A4AC
		internal void Add(EntityPropertyMappingInfo epmInfo)
		{
			string targetPath = epmInfo.Attribute.TargetPath;
			string namespaceUri = epmInfo.Attribute.TargetNamespaceUri;
			string targetNamespacePrefix = epmInfo.Attribute.TargetNamespacePrefix;
			EpmTargetPathSegment epmTargetPathSegment = (epmInfo.IsSyndicationMapping ? this.SyndicationRoot : this.NonSyndicationRoot);
			IList<EpmTargetPathSegment> list = epmTargetPathSegment.SubSegments;
			string[] array = targetPath.Split(new char[] { '/' });
			for (int i = 0; i < array.Length; i++)
			{
				string targetSegment = array[i];
				if (targetSegment.Length == 0)
				{
					throw new ODataException(Strings.EpmTargetTree_InvalidTargetPath_EmptySegment(targetPath));
				}
				if (targetSegment[0] == '@' && i != array.Length - 1)
				{
					throw new ODataException(Strings.EpmTargetTree_AttributeInMiddle(targetSegment));
				}
				EpmTargetPathSegment epmTargetPathSegment2 = list.SingleOrDefault<EpmTargetPathSegment>((EpmTargetPathSegment segment) => segment.SegmentName == targetSegment && (epmInfo.IsSyndicationMapping || segment.SegmentNamespaceUri == namespaceUri));
				if (epmTargetPathSegment2 != null)
				{
					epmTargetPathSegment = epmTargetPathSegment2;
				}
				else
				{
					epmTargetPathSegment = new EpmTargetPathSegment(targetSegment, namespaceUri, targetNamespacePrefix, epmTargetPathSegment);
					if (targetSegment[0] == '@')
					{
						list.Insert(0, epmTargetPathSegment);
					}
					else
					{
						list.Add(epmTargetPathSegment);
					}
				}
				list = epmTargetPathSegment.SubSegments;
			}
			if (epmTargetPathSegment.EpmInfo != null)
			{
				throw new ODataException(Strings.EpmTargetTree_DuplicateEpmAttributesWithSameTargetName(epmTargetPathSegment.EpmInfo.DefiningType.ODataFullName(), EpmTargetTree.GetPropertyNameFromEpmInfo(epmTargetPathSegment.EpmInfo), epmTargetPathSegment.EpmInfo.Attribute.SourcePath, epmInfo.Attribute.SourcePath));
			}
			if (!epmInfo.Attribute.KeepInContent)
			{
				this.countOfNonContentV2Mappings++;
			}
			epmTargetPathSegment.EpmInfo = epmInfo;
			List<EntityPropertyMappingAttribute> list2 = new List<EntityPropertyMappingAttribute>(2);
			if (EpmTargetTree.HasMixedContent(this.NonSyndicationRoot, list2))
			{
				throw new ODataException(Strings.EpmTargetTree_InvalidTargetPath_MixedContent(list2[0].TargetPath, list2[1].TargetPath));
			}
		}

		/// <summary>
		/// Removes a path in the tree which is obtained by looking at the EntityPropertyMappingAttribute in the <paramref name="epmInfo" />.
		/// </summary>
		/// <param name="epmInfo">EnitityPropertyMappingInfo holding the target path</param>
		// Token: 0x0600106D RID: 4205 RVA: 0x0003C534 File Offset: 0x0003A734
		internal void Remove(EntityPropertyMappingInfo epmInfo)
		{
			string targetPath = epmInfo.Attribute.TargetPath;
			string namespaceUri = epmInfo.Attribute.TargetNamespaceUri;
			EpmTargetPathSegment epmTargetPathSegment = (epmInfo.IsSyndicationMapping ? this.SyndicationRoot : this.NonSyndicationRoot);
			List<EpmTargetPathSegment> list = epmTargetPathSegment.SubSegments;
			string[] array = targetPath.Split(new char[] { '/' });
			for (int i = 0; i < array.Length; i++)
			{
				string targetSegment = array[i];
				EpmTargetPathSegment epmTargetPathSegment2 = list.FirstOrDefault<EpmTargetPathSegment>((EpmTargetPathSegment segment) => segment.SegmentName == targetSegment && (epmInfo.IsSyndicationMapping || segment.SegmentNamespaceUri == namespaceUri));
				if (epmTargetPathSegment2 == null)
				{
					return;
				}
				epmTargetPathSegment = epmTargetPathSegment2;
				list = epmTargetPathSegment.SubSegments;
			}
			if (epmTargetPathSegment.EpmInfo != null)
			{
				if (!epmTargetPathSegment.EpmInfo.Attribute.KeepInContent)
				{
					this.countOfNonContentV2Mappings--;
				}
				do
				{
					EpmTargetPathSegment parentSegment = epmTargetPathSegment.ParentSegment;
					parentSegment.SubSegments.Remove(epmTargetPathSegment);
					epmTargetPathSegment = parentSegment;
				}
				while (epmTargetPathSegment.ParentSegment != null && !epmTargetPathSegment.HasContent && epmTargetPathSegment.SubSegments.Count == 0);
			}
		}

		/// <summary>
		/// Validates the target tree.
		/// </summary>
		/// <remarks>This also cleans up the tree if necessary.</remarks>
		// Token: 0x0600106E RID: 4206 RVA: 0x0003C669 File Offset: 0x0003A869
		[Conditional("DEBUG")]
		internal void Validate()
		{
		}

		/// <summary>
		/// Checks if mappings could potentially result in mixed content and dis-allows it.
		/// </summary>
		/// <param name="currentSegment">StartPath being processed.</param>
		/// <param name="ancestorsWithContent">A list of ancestor attributes that have content. 
		/// Can contain a maximum of one attribute when the method is called, must never contain more than two.</param>
		/// <returns>boolean indicating if the tree is valid or not.</returns>
		// Token: 0x0600106F RID: 4207 RVA: 0x0003C678 File Offset: 0x0003A878
		private static bool HasMixedContent(EpmTargetPathSegment currentSegment, List<EntityPropertyMappingAttribute> ancestorsWithContent)
		{
			foreach (EpmTargetPathSegment epmTargetPathSegment in currentSegment.SubSegments.Where<EpmTargetPathSegment>((EpmTargetPathSegment s) => !s.IsAttribute))
			{
				if (epmTargetPathSegment.HasContent && ancestorsWithContent.Count == 1)
				{
					ancestorsWithContent.Add(epmTargetPathSegment.EpmInfo.Attribute);
					return true;
				}
				if (epmTargetPathSegment.HasContent)
				{
					ancestorsWithContent.Add(epmTargetPathSegment.EpmInfo.Attribute);
				}
				if (EpmTargetTree.HasMixedContent(epmTargetPathSegment, ancestorsWithContent))
				{
					return true;
				}
				if (epmTargetPathSegment.HasContent)
				{
					ancestorsWithContent.Clear();
				}
			}
			return false;
		}

		/// <summary>
		/// Given an <see cref="T:Microsoft.Data.OData.Metadata.EntityPropertyMappingInfo" /> gives the correct target path for it
		/// </summary>
		/// <param name="epmInfo">Given <see cref="T:Microsoft.Data.OData.Metadata.EntityPropertyMappingInfo" /></param>
		/// <returns>string with the correct value for the target path</returns>
		// Token: 0x06001070 RID: 4208 RVA: 0x0003C740 File Offset: 0x0003A940
		private static string GetPropertyNameFromEpmInfo(EntityPropertyMappingInfo epmInfo)
		{
			if (epmInfo.Attribute.TargetSyndicationItem == SyndicationItemProperty.CustomProperty)
			{
				return epmInfo.Attribute.TargetPath;
			}
			return epmInfo.Attribute.TargetSyndicationItem.ToString();
		}

		/// <summary>
		/// Root of the sub-tree for syndication content.
		/// </summary>
		// Token: 0x04000603 RID: 1539
		private readonly EpmTargetPathSegment syndicationRoot;

		/// <summary>
		/// Root of the sub-tree for custom content.
		/// </summary>
		// Token: 0x04000604 RID: 1540
		private readonly EpmTargetPathSegment nonSyndicationRoot;

		/// <summary>
		/// Number of properties that have V2 mapping with KeepInContent false.
		/// </summary>
		// Token: 0x04000605 RID: 1541
		private int countOfNonContentV2Mappings;
	}
}
