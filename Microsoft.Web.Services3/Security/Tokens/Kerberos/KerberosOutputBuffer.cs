using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x02000249 RID: 585
	internal class KerberosOutputBuffer : KerberosBuffer
	{
		// Token: 0x0600117E RID: 4478 RVA: 0x0004D124 File Offset: 0x0004C124
		public unsafe KerberosOutputBuffer()
			: base(Marshal.SizeOf(typeof(SecBufferDesc)) + Marshal.SizeOf(typeof(SecBuffer)))
		{
			SecBufferDesc* ptr = (SecBufferDesc*)(void*)base.Buffer;
			IntPtr intPtr = (IntPtr)((void*)(ptr + 1));
			ptr->ulVersion = 0U;
			ptr->cBuffers = 1U;
			ptr->pBuffers = intPtr;
			SecBuffer* ptr2 = (SecBuffer*)(void*)intPtr;
			ptr2->cbBuffer = 0U;
			ptr2->BufferType = 2U;
			ptr2->pvBuffer = IntPtr.Zero;
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0004D1A8 File Offset: 0x0004C1A8
		public unsafe byte[] Token
		{
			get
			{
				if (this._token == null)
				{
					SecBufferDesc* ptr = (SecBufferDesc*)(void*)base.Buffer;
					SecBuffer* ptr2 = (SecBuffer*)(ptr + 1);
					if (ptr2->cbBuffer > 0U)
					{
						this._token = Utility.BufferToByteArray(ptr2->pvBuffer, ptr2->cbBuffer);
					}
				}
				return this._token;
			}
		}

		// Token: 0x040009DA RID: 2522
		private byte[] _token;
	}
}
