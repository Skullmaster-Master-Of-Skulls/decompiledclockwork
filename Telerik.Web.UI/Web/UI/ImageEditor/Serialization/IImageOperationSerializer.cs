using System;
using System.Collections.Generic;

namespace Telerik.Web.UI.ImageEditor.Serialization
{
	/// <summary>
	/// Provides a mechanism to serialize and deserialize image operations.
	/// </summary>
	// Token: 0x02000BAF RID: 2991
	public interface IImageOperationSerializer
	{
		/// <summary>
		/// The name of the currently serializable operation
		/// </summary>
		// Token: 0x1700250B RID: 9483
		// (get) Token: 0x0600718D RID: 29069
		string Name { get; }

		/// <summary>
		/// Serializes the image operation
		/// </summary>
		/// <param name="operation">The operation that should be serialized</param>
		/// <returns>The string representation of the serialized image operation</returns>
		// Token: 0x0600718E RID: 29070
		string Serialize(IImageOperation operation);

		/// <summary>
		/// Constructs an image operation from the serialized input
		/// </summary>
		/// <param name="value">The serialized input</param>
		/// <returns>The image operation represented by the serialized input</returns>
		// Token: 0x0600718F RID: 29071
		IImageOperation Deserialize(string value);

		/// <summary>
		/// Constructs an image operation from the provided data input
		/// </summary>
		/// <param name="data">The data content representing an image operation</param>
		/// <returns>An image operation represented by the provided data</returns>
		// Token: 0x06007190 RID: 29072
		IImageOperation FromData(Dictionary<string, object> data);
	}
}
