using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Telerik.Web.UI.ImageEditor.Serialization
{
	/// <summary>
	/// The base for all the image operation serializers.
	/// </summary>
	// Token: 0x02000BAE RID: 2990
	public abstract class ImageOperationSerializerBase
	{
		/// <summary>
		/// The default constructor for any image operation serializer.
		/// </summary>
		// Token: 0x06007186 RID: 29062 RVA: 0x001A95A0 File Offset: 0x001A77A0
		public ImageOperationSerializerBase()
		{
			this._serializer = new JavaScriptSerializer();
		}

		/// <summary>
		/// Serializes the image operation
		/// </summary>
		/// <param name="operation">The operation that should be serialized</param>
		/// <returns>The string representation of the serialized image operation</returns>
		// Token: 0x06007187 RID: 29063 RVA: 0x001A95B3 File Offset: 0x001A77B3
		public string Serialize(IImageOperation operation)
		{
			return this._serializer.Serialize(this.ToData(operation));
		}

		/// <summary>
		/// Constructs an image operation from the serialized input
		/// </summary>
		/// <param name="value">The serialized input</param>
		/// <returns>The image operation represented by the serialized input</returns>
		// Token: 0x06007188 RID: 29064 RVA: 0x001A95C7 File Offset: 0x001A77C7
		public IImageOperation Deserialize(string value)
		{
			return this.FromData(this._serializer.DeserializeObject(value) as Dictionary<string, object>);
		}

		/// <summary>
		/// Name of the current serializer. Every serializer should specify a name.
		/// </summary>
		// Token: 0x1700250A RID: 9482
		// (get) Token: 0x06007189 RID: 29065
		public abstract string Name { get; }

		/// <summary>
		/// Constructs a key/value pair collection from the image operation.
		/// </summary>
		/// <param name="operation">The image operation, from which the data is contructed</param>
		/// <returns>The constructed data from the image operation</returns>
		// Token: 0x0600718A RID: 29066
		public abstract Dictionary<string, object> ToData(IImageOperation operation);

		/// <summary>
		/// Checks if the provided data is relevant to the current serializer
		/// </summary>
		/// <param name="data">The provided data</param>
		/// <returns>True if the provided data is relevant to the current image operation. False otherwise.</returns>
		// Token: 0x0600718B RID: 29067 RVA: 0x001A95E0 File Offset: 0x001A77E0
		protected bool NameInDataIsCorrect(Dictionary<string, object> data)
		{
			return data.ContainsKey("name") && data["name"].ToString() == this.Name;
		}

		/// <summary>
		/// Constructs an image operation from the provided data input
		/// </summary>
		/// <param name="data">The data content representing an image operation</param>
		/// <returns>An image operation represented by the provided data</returns>
		// Token: 0x0600718C RID: 29068
		public abstract IImageOperation FromData(Dictionary<string, object> data);

		// Token: 0x04001EA2 RID: 7842
		private readonly JavaScriptSerializer _serializer;
	}
}
