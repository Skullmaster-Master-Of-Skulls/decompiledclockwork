using System;
using System.Collections.Generic;

namespace Telerik.Web.UI.ImageEditor.Serialization
{
	/// <summary>
	/// The empty serializer. This is the default serializer. It will serialize to the <c>EmptyOperation</c>.
	/// </summary>
	/// <see cref="T:Telerik.Web.UI.ImageEditor.EmptyOperation" />
	// Token: 0x02000E94 RID: 3732
	public class EmptyOperationSerializer : ImageOperationSerializerBase, IImageOperationSerializer
	{
		/// <summary>
		/// Serializes the content to an empty operation content with name being Empty. The input operation is not taken into account.
		/// </summary>
		/// <param name="operation">The input operation. It is not taken into account for this method.</param>
		/// <returns></returns>
		// Token: 0x06008E83 RID: 36483 RVA: 0x002021E0 File Offset: 0x002003E0
		public override Dictionary<string, object> ToData(IImageOperation operation)
		{
			return new Dictionary<string, object> { { "name", "Empty" } };
		}

		/// <summary>
		/// Returns plain-old <c>EmptyOperation</c>.
		/// </summary>
		/// <param name="data">Data is not taken into account for this case.</param>
		/// <returns></returns>
		// Token: 0x06008E84 RID: 36484 RVA: 0x00202204 File Offset: 0x00200404
		public override IImageOperation FromData(Dictionary<string, object> data)
		{
			return new EmptyOperation();
		}

		/// <summary>
		/// Name of the current serializer.
		/// </summary>
		// Token: 0x17002D23 RID: 11555
		// (get) Token: 0x06008E85 RID: 36485 RVA: 0x0020220B File Offset: 0x0020040B
		public override string Name
		{
			get
			{
				return "Empty";
			}
		}
	}
}
