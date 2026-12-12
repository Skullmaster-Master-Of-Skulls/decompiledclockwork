using System;
using System.Drawing;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// Specifies the necessary data and functionality for an image operation. Any image operation changes the graphics of an image.
	/// </summary>
	// Token: 0x0200051B RID: 1307
	public interface IImageOperation
	{
		/// <summary>
		/// If operations are stacked, this defines their order of execution.
		/// </summary>
		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06002EB1 RID: 11953
		// (set) Token: 0x06002EB2 RID: 11954
		int Index { get; set; }

		/// <summary>
		/// The name of the operation
		/// </summary>
		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06002EB3 RID: 11955
		string Name { get; }

		/// <summary>
		/// Applies the operation against the provided image.
		/// </summary>
		/// <param name="image">The provided image that defines the base for the operation</param>
		/// <returns>The resultant image of the applied graphics operation</returns>
		// Token: 0x06002EB4 RID: 11956
		Image Apply(Image image);
	}
}
