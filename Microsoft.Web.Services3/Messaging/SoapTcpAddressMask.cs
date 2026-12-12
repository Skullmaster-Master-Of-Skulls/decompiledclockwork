using System;
using System.Net;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C6 RID: 198
	internal sealed class SoapTcpAddressMask
	{
		// Token: 0x06000647 RID: 1607 RVA: 0x0001A780 File Offset: 0x00019780
		internal SoapTcpAddressMask(IPAddress address, int length)
		{
			byte[] addressBytes = address.GetAddressBytes();
			this._length = ((length == -1) ? (addressBytes.Length << 3) : length);
			this._maskBytes = this.BuildMask(addressBytes, this._length);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001A7C0 File Offset: 0x000197C0
		private byte[] BuildMask(byte[] bytes, int length)
		{
			byte[] array = new byte[bytes.Length];
			int i = 0;
			while (i < bytes.Length && length >= 8)
			{
				array[i] = bytes[i];
				length -= 8;
				i++;
			}
			if (length > 0)
			{
				array[i] = (byte)(bytes[i] >> 8 - length);
				array[i] = (byte)(array[i] << 8 - length);
				i++;
			}
			while (i < bytes.Length)
			{
				array[i] = 0;
				i++;
			}
			return array;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001A828 File Offset: 0x00019828
		internal bool Matches(IPAddress address)
		{
			byte[] array = address.GetAddressBytes();
			if (array.Length != this._maskBytes.Length)
			{
				return false;
			}
			array = this.BuildMask(array, this._length);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != this._maskBytes[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000512 RID: 1298
		private byte[] _maskBytes;

		// Token: 0x04000513 RID: 1299
		private int _length;
	}
}
