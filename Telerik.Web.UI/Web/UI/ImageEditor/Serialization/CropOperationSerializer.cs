using System;

namespace Telerik.Web.UI.ImageEditor.Serialization
{
	/// <summary>
	/// The serializer for the Crop operation
	/// </summary>
	/// <see cref="T:Telerik.Web.UI.ImageEditor.CropOperation" />
	// Token: 0x02000E93 RID: 3731
	public class CropOperationSerializer : SwapImageOperationSerializer
	{
		/// <summary>
		/// Name of the current serializer.
		/// </summary>
		// Token: 0x17002D22 RID: 11554
		// (get) Token: 0x06008E81 RID: 36481 RVA: 0x002021D1 File Offset: 0x002003D1
		public override string Name
		{
			get
			{
				return "Crop";
			}
		}
	}
}
