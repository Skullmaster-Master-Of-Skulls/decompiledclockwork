using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x02000248 RID: 584
	internal class KerberosInputBuffer : KerberosBuffer
	{
		// Token: 0x0600117C RID: 4476 RVA: 0x0004D064 File Offset: 0x0004C064
		public unsafe KerberosInputBuffer(byte[] inToken)
			: base(Marshal.SizeOf(typeof(SecBufferDesc)) + Marshal.SizeOf(typeof(SecBuffer)) + inToken.Length)
		{
			if (inToken == null || inToken.Length == 0)
			{
				throw new ArgumentNullException("inToken");
			}
			this._token = inToken;
			SecBufferDesc* ptr = (SecBufferDesc*)(void*)base.Buffer;
			IntPtr intPtr = (IntPtr)((void*)(ptr + 1));
			ptr->ulVersion = 0U;
			ptr->cBuffers = 1U;
			ptr->pBuffers = intPtr;
			SecBuffer* ptr2 = (SecBuffer*)(void*)intPtr;
			IntPtr intPtr2 = (IntPtr)((void*)(ptr2 + 1));
			ptr2->cbBuffer = (uint)inToken.Length;
			ptr2->BufferType = 2U;
			ptr2->pvBuffer = intPtr2;
			Marshal.Copy(inToken, 0, intPtr2, inToken.Length);
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x0004D11A File Offset: 0x0004C11A
		public byte[] Token
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x040009D9 RID: 2521
		private byte[] _token;
	}
}
