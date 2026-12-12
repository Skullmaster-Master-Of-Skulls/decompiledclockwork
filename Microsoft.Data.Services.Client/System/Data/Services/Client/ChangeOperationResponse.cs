using System;

namespace System.Data.Services.Client
{
	/// <summary>Response from SaveChanges.</summary>
	// Token: 0x02000104 RID: 260
	public sealed class ChangeOperationResponse : OperationResponse
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.ChangeOperationResponse" /> class. </summary>
		/// <param name="headers">HTTP headers</param>
		/// <param name="descriptor">response object containing information about resources that got changed.</param>
		// Token: 0x06000880 RID: 2176 RVA: 0x00023712 File Offset: 0x00021912
		internal ChangeOperationResponse(HeaderCollection headers, Descriptor descriptor)
			: base(headers)
		{
			this.descriptor = descriptor;
		}

		/// <summary>Gets the <see cref="T:System.Data.Services.Client.EntityDescriptor" /> or <see cref="T:System.Data.Services.Client.LinkDescriptor" /> modified by a change operation.</summary>
		/// <returns>An <see cref="T:System.Data.Services.Client.EntityDescriptor" /> or <see cref="T:System.Data.Services.Client.LinkDescriptor" /> modified by a change operation. </returns>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00023722 File Offset: 0x00021922
		public Descriptor Descriptor
		{
			get
			{
				return this.descriptor;
			}
		}

		/// <summary>Descriptor containing the response object.</summary>
		// Token: 0x040004FC RID: 1276
		private Descriptor descriptor;
	}
}
