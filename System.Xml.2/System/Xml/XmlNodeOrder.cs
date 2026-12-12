using System;

namespace System.Xml
{
	/// <summary>Describes the document order of a node compared to a second node.</summary>
	// Token: 0x02000092 RID: 146
	public enum XmlNodeOrder
	{
		/// <summary>The current node of this navigator is before the current node of the supplied navigator.</summary>
		// Token: 0x0400020F RID: 527
		Before,
		/// <summary>The current node of this navigator is after the current node of the supplied navigator.</summary>
		// Token: 0x04000210 RID: 528
		After,
		/// <summary>The two navigators are positioned on the same node.</summary>
		// Token: 0x04000211 RID: 529
		Same,
		/// <summary>The node positions cannot be determined in document order, relative to each other. This could occur if the two nodes reside in different trees.</summary>
		// Token: 0x04000212 RID: 530
		Unknown
	}
}
