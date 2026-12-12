using System;

namespace System.Xml
{
	/// <summary>Specifies the type of node change.</summary>
	// Token: 0x0200010E RID: 270
	public enum XmlNodeChangedAction
	{
		/// <summary>A node is being inserted in the tree.</summary>
		// Token: 0x04000546 RID: 1350
		Insert,
		/// <summary>A node is being removed from the tree.</summary>
		// Token: 0x04000547 RID: 1351
		Remove,
		/// <summary>A node value is being changed.</summary>
		// Token: 0x04000548 RID: 1352
		Change
	}
}
