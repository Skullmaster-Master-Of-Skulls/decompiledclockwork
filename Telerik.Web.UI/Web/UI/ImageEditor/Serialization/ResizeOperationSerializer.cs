using System;
using System.Collections.Generic;
using System.Drawing;

namespace Telerik.Web.UI.ImageEditor.Serialization
{
	/// <summary>
	/// The serializer for the <c>ResizeOperation</c>
	/// </summary>
	/// <see cref="T:Telerik.Web.UI.ImageEditor.ResizeOperation" />
	// Token: 0x02000E97 RID: 3735
	public class ResizeOperationSerializer : ImageOperationSerializerBase, IImageOperationSerializer
	{
		/// <summary>
		/// Name of the current serializer.
		/// </summary>
		// Token: 0x17002D26 RID: 11558
		// (get) Token: 0x06008E8F RID: 36495 RVA: 0x002023EE File Offset: 0x002005EE
		public override string Name
		{
			get
			{
				return "Resize";
			}
		}

		/// <summary>
		/// Constructs a key/value pair collection from the image operation.
		/// </summary>
		/// <param name="operation">The image operation, from which the data is contructed</param>
		/// <returns>The constructed data from the image operation</returns>
		// Token: 0x06008E90 RID: 36496 RVA: 0x002023F8 File Offset: 0x002005F8
		public override Dictionary<string, object> ToData(IImageOperation operation)
		{
			ResizeOperation resizeOperation = operation as ResizeOperation;
			return new Dictionary<string, object>
			{
				{ "name", resizeOperation.Name },
				{
					"width",
					resizeOperation.Size.Width
				},
				{
					"height",
					resizeOperation.Size.Height
				}
			};
		}

		/// <summary>
		/// Constructs an image operation from the provided data.
		/// </summary>
		/// <param name="data">The input key/value collection of the operation</param>
		/// <returns>A newly constructed operation based on the input data</returns>
		/// <see cref="T:Telerik.Web.UI.ImageEditor.ResizeOperation" />
		// Token: 0x06008E91 RID: 36497 RVA: 0x00202460 File Offset: 0x00200660
		public override IImageOperation FromData(Dictionary<string, object> data)
		{
			if (!base.NameInDataIsCorrect(data))
			{
				return null;
			}
			int num = -1;
			if (data.ContainsKey("index"))
			{
				num = (int)data["index"];
			}
			return new ResizeOperation(new Size((int)data["width"], (int)data["height"]), num);
		}
	}
}
