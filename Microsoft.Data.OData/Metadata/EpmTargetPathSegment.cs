using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Representation of each node in the EpmTargetTree.
	/// </summary>
	// Token: 0x02000213 RID: 531
	[DebuggerDisplay("EpmTargetPathSegment {SegmentName} HasContent={HasContent}")]
	internal sealed class EpmTargetPathSegment
	{
		/// <summary>
		/// Constructor initializes the list of sub-nodes to be empty, used for creating root nodes
		/// in the EpmTargetTree.
		/// </summary>
		// Token: 0x0600105C RID: 4188 RVA: 0x0003C14F File Offset: 0x0003A34F
		internal EpmTargetPathSegment()
		{
			this.subSegments = new List<EpmTargetPathSegment>();
		}

		/// <summary>
		/// Used for creating non-root nodes in the syndication/custom trees.
		/// </summary>
		/// <param name="segmentName">Name of xml element/attribute</param>
		/// <param name="segmentNamespaceUri">URI of the namespace for <paramref name="segmentName" /></param>
		/// <param name="segmentNamespacePrefix">Namespace prefix to be used for <paramref name="segmentNamespaceUri" /></param>
		/// <param name="parentSegment">Reference to the parent node if this is a sub-node, useful for traversals in visitors</param>
		// Token: 0x0600105D RID: 4189 RVA: 0x0003C164 File Offset: 0x0003A364
		internal EpmTargetPathSegment(string segmentName, string segmentNamespaceUri, string segmentNamespacePrefix, EpmTargetPathSegment parentSegment)
			: this()
		{
			this.segmentName = segmentName;
			this.segmentNamespaceUri = segmentNamespaceUri;
			this.segmentNamespacePrefix = segmentNamespacePrefix;
			this.parentSegment = parentSegment;
			if (!string.IsNullOrEmpty(segmentName) && segmentName[0] == '@')
			{
				this.segmentAttributeName = segmentName.Substring(1);
			}
		}

		/// <summary>
		/// Name of the xml element/attribute.
		/// </summary>
		/// <remarks>This property is used to differentiate between special nodes as well.
		/// - null - this is the root of the target tree.
		/// - anything else (doesn't start with @) - this node represents an element with the specified name.
		/// - anything else (starts with @) - this node represents an attribute with the specified name.
		/// The value of the property should not be compared directly to differentiate between these cases, instead
		/// properties IsAttribute and IsElementContentSegment should be used. The root node should not be accessed directly
		/// from anywhere so far.</remarks>
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x0003C1B4 File Offset: 0x0003A3B4
		internal string SegmentName
		{
			get
			{
				return this.segmentName;
			}
		}

		/// <summary>
		/// Retruns name of the attribute the property is mapped to. Must not be called if a property is mapped to an element.
		/// </summary>
		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x0003C1BC File Offset: 0x0003A3BC
		internal string AttributeName
		{
			get
			{
				return this.segmentAttributeName;
			}
		}

		/// <summary>
		/// URI of the namespace to which the <see cref="F:Microsoft.Data.OData.Metadata.EpmTargetPathSegment.segmentName" /> belongs.
		/// </summary>
		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x0003C1C4 File Offset: 0x0003A3C4
		internal string SegmentNamespaceUri
		{
			get
			{
				return this.segmentNamespaceUri;
			}
		}

		/// <summary>
		/// Prefix to be used in xml document for <see cref="F:Microsoft.Data.OData.Metadata.EpmTargetPathSegment.segmentNamespaceUri" />.
		/// </summary>
		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x0003C1CC File Offset: 0x0003A3CC
		internal string SegmentNamespacePrefix
		{
			get
			{
				return this.segmentNamespacePrefix;
			}
		}

		/// <summary>
		/// EntityPropertyMappingInfo corresponding to current segement.
		/// </summary>
		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x0003C1D4 File Offset: 0x0003A3D4
		// (set) Token: 0x06001063 RID: 4195 RVA: 0x0003C1DC File Offset: 0x0003A3DC
		internal EntityPropertyMappingInfo EpmInfo
		{
			get
			{
				return this.epmInfo;
			}
			set
			{
				this.epmInfo = value;
			}
		}

		/// <summary>
		/// Whether this node corresponds to ResourceType or ClientType property values.
		/// </summary>
		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x0003C1E5 File Offset: 0x0003A3E5
		internal bool HasContent
		{
			get
			{
				return this.EpmInfo != null;
			}
		}

		/// <summary>
		/// Does this node correspond to xml attribute.
		/// </summary>
		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0003C1F3 File Offset: 0x0003A3F3
		internal bool IsAttribute
		{
			get
			{
				return this.segmentAttributeName != null;
			}
		}

		/// <summary>
		/// Parent node in the tree (always an element if present).
		/// </summary>
		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x0003C201 File Offset: 0x0003A401
		internal EpmTargetPathSegment ParentSegment
		{
			get
			{
				return this.parentSegment;
			}
		}

		/// <summary>
		/// Sub-nodes of this node. Only exist if current node is an element node.
		/// </summary>
		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0003C209 File Offset: 0x0003A409
		internal List<EpmTargetPathSegment> SubSegments
		{
			get
			{
				return this.subSegments;
			}
		}

		/// <summary>
		/// Name of the xml element/attribute.
		/// </summary>
		/// <remarks>This field is used to differentiate between special nodes as well.
		/// - null - this is the root of the target tree.
		/// - anything else (doesn't start with @) - this node represents an element with the specified name.
		/// - anything else (starts with @) - this node represents an attribute with the specified name.</remarks>
		// Token: 0x040005FC RID: 1532
		private readonly string segmentName;

		/// <summary>
		/// Cached attribute name if the segment represents an attribute.
		/// </summary>
		// Token: 0x040005FD RID: 1533
		private readonly string segmentAttributeName;

		/// <summary>
		/// URI of the namespace to which the <see cref="F:Microsoft.Data.OData.Metadata.EpmTargetPathSegment.segmentName" /> belongs.
		/// </summary>
		// Token: 0x040005FE RID: 1534
		private readonly string segmentNamespaceUri;

		/// <summary>
		/// Prefix to be used in xml document for <see cref="F:Microsoft.Data.OData.Metadata.EpmTargetPathSegment.segmentNamespaceUri" />.
		/// </summary>
		// Token: 0x040005FF RID: 1535
		private readonly string segmentNamespacePrefix;

		/// <summary>
		/// If this is a non-leaf element, the child elements/attributes collection.
		/// </summary>
		// Token: 0x04000600 RID: 1536
		private readonly List<EpmTargetPathSegment> subSegments;

		/// <summary>
		/// Parent element of this element/attribute.
		/// </summary>
		// Token: 0x04000601 RID: 1537
		private readonly EpmTargetPathSegment parentSegment;

		/// <summary>
		/// The EPM info object for this target segment, if there's any.
		/// </summary>
		// Token: 0x04000602 RID: 1538
		private EntityPropertyMappingInfo epmInfo;
	}
}
