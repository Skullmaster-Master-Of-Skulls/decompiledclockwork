using System;

namespace Telerik.Web.UI.ImageEditor.Serialization
{
	/// <summary>
	/// The serializer for the <c>InsertImageOperation</c>
	/// </summary>
	/// <see cref="T:Telerik.Web.UI.ImageEditor.InsertImageOperation" />
	// Token: 0x02000BB1 RID: 2993
	public class InsertImageOperationSerializer : SwapImageOperationSerializer
	{
		/// <summary>
		/// Name of the current serializer.
		/// </summary>
		// Token: 0x1700250D RID: 9485
		// (get) Token: 0x06007195 RID: 29077 RVA: 0x001A96AA File Offset: 0x001A78AA
		public override string Name
		{
			get
			{
				return "InsertImage";
			}
		}
	}
}
