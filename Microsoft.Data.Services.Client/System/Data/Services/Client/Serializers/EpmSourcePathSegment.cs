using System;
using System.Collections.Generic;

namespace System.Data.Services.Client.Serializers
{
	/// <summary>
	/// Representation of each node in the <see cref="T:System.Data.Services.Client.Serializers.EpmSourceTree" />
	/// </summary>
	// Token: 0x02000018 RID: 24
	internal class EpmSourcePathSegment
	{
		/// <summary>
		/// Constructor creates a root source path segment
		/// </summary>
		// Token: 0x0600007C RID: 124 RVA: 0x00003BFE File Offset: 0x00001DFE
		internal EpmSourcePathSegment()
		{
			this.propertyName = null;
			this.subProperties = new List<EpmSourcePathSegment>();
		}

		/// <summary>
		/// Constructor creates a source path segment with the name set to <paramref name="propertyName" />
		/// </summary>
		/// <param name="propertyName">Segment property name</param>
		// Token: 0x0600007D RID: 125 RVA: 0x00003C18 File Offset: 0x00001E18
		internal EpmSourcePathSegment(string propertyName)
		{
			this.propertyName = propertyName;
			this.subProperties = new List<EpmSourcePathSegment>();
		}

		/// <summary>Name of the property under the parent resource type</summary>
		/// <remarks>This property is used to diferentiate between some special node types as well.
		/// - null - this is the root node of the source tree.
		/// - "" (empty string) - this is a node representing a value of a primitive item in a collection property.
		/// - anything else - this is a node representing a property with the name of this property.
		/// These values should not be compared directly, instead use the IsCollectionItemValue property to differentiate between the last two.
		/// The root node itself should never be accessed directly so far.</remarks>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003C32 File Offset: 0x00001E32
		internal string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		/// <summary>List of sub-properties if this segment corresponds to a complex type</summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003C3A File Offset: 0x00001E3A
		internal List<EpmSourcePathSegment> SubProperties
		{
			get
			{
				return this.subProperties;
			}
		}

		/// <summary>Corresponding EntityPropertyMappingInfo</summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00003C42 File Offset: 0x00001E42
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00003C4A File Offset: 0x00001E4A
		internal EntityPropertyMappingInfo EpmInfo { get; set; }

		/// <summary>Name of the property under the parent resource type</summary>
		/// <remarks>This fields is used to diferentiate between some special node types as well.
		/// - null - this is the root node of the source tree.
		/// - "" (empty string) - this is a node representing a value of a primitive item in a collection property.
		/// - anything else - this is a node representing a property with the name of this field.</remarks>
		// Token: 0x0400016B RID: 363
		private readonly string propertyName;

		/// <summary>List of sub-properties if this segment corresponds to a complex type</summary>
		// Token: 0x0400016C RID: 364
		private readonly List<EpmSourcePathSegment> subProperties;
	}
}
