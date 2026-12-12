using System;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// Data container that defines information text intertable in images
	/// </summary>
	// Token: 0x02000EAB RID: 3755
	public class ImageText
	{
		/// <summary>
		/// The content of the image text
		/// </summary>
		// Token: 0x17002D43 RID: 11587
		// (get) Token: 0x06008F2B RID: 36651 RVA: 0x00203A98 File Offset: 0x00201C98
		// (set) Token: 0x06008F2C RID: 36652 RVA: 0x00203AA0 File Offset: 0x00201CA0
		public string Value { get; set; }

		/// <summary>
		/// The font family related to the image text
		/// </summary>
		// Token: 0x17002D44 RID: 11588
		// (get) Token: 0x06008F2D RID: 36653 RVA: 0x00203AA9 File Offset: 0x00201CA9
		// (set) Token: 0x06008F2E RID: 36654 RVA: 0x00203AB1 File Offset: 0x00201CB1
		public string FontFamily { get; set; }

		/// <summary>
		/// The font size of the image text
		/// </summary>
		// Token: 0x17002D45 RID: 11589
		// (get) Token: 0x06008F2F RID: 36655 RVA: 0x00203ABA File Offset: 0x00201CBA
		// (set) Token: 0x06008F30 RID: 36656 RVA: 0x00203AC2 File Offset: 0x00201CC2
		public float Size { get; set; }

		/// <summary>
		/// The color of the image text
		/// </summary>
		// Token: 0x17002D46 RID: 11590
		// (get) Token: 0x06008F31 RID: 36657 RVA: 0x00203ACB File Offset: 0x00201CCB
		// (set) Token: 0x06008F32 RID: 36658 RVA: 0x00203AD3 File Offset: 0x00201CD3
		public string Color { get; set; }
	}
}
