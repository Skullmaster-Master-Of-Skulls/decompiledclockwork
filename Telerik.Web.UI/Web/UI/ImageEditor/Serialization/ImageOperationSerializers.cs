using System;
using System.Collections.ObjectModel;

namespace Telerik.Web.UI.ImageEditor.Serialization
{
	/// <summary>
	/// A key/value pair collection of image operations' serializers following the conversion of key being the operation to serialize and value - the respective serializer
	/// </summary>
	// Token: 0x02000E9C RID: 3740
	public class ImageOperationSerializers : KeyedCollection<string, IImageOperationSerializer>
	{
		/// <summary>
		/// Distinguishes between operations using their names.
		/// </summary>
		/// <param name="item">The input image operation serializer</param>
		/// <returns>The unique key for the serializer. Usually based on the value of the Name property.</returns>
		// Token: 0x06008EA7 RID: 36519 RVA: 0x00202865 File Offset: 0x00200A65
		protected override string GetKeyForItem(IImageOperationSerializer item)
		{
			return item.Name;
		}
	}
}
