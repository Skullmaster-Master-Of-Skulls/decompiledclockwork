using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Abstract filter class which is used when creating filters.
	/// Filters are used to manipulate the binary data of an image.
	/// </summary>
	// Token: 0x020016B1 RID: 5809
	public abstract class BinaryImageFilter
	{
		/// <summary>
		/// Process image data by applying the filter transformations
		/// </summary>
		/// <param name="input">data to be processed</param>
		/// <returns>processed data</returns>
		// Token: 0x0600E043 RID: 57411
		public abstract byte[] ProcessImage(byte[] input);

		/// <summary>
		/// Gets the filter's name
		/// </summary>
		// Token: 0x170044B8 RID: 17592
		// (get) Token: 0x0600E044 RID: 57412
		public abstract string Name { get; }
	}
}
