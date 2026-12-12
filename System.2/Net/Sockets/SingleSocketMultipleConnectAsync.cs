using System;

namespace System.Net.Sockets
{
	// Token: 0x0200039A RID: 922
	internal class SingleSocketMultipleConnectAsync : MultipleConnectAsync
	{
		// Token: 0x06002262 RID: 8802 RVA: 0x000A40FD File Offset: 0x000A22FD
		public SingleSocketMultipleConnectAsync(Socket socket, bool userSocket)
		{
			this.socket = socket;
			this.userSocket = userSocket;
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x000A4114 File Offset: 0x000A2314
		protected override IPAddress GetNextAddress(out Socket attemptSocket)
		{
			attemptSocket = this.socket;
			while (this.nextAddress < this.addressList.Length)
			{
				IPAddress ipaddress = this.addressList[this.nextAddress];
				this.nextAddress++;
				if (this.socket.CanTryAddressFamily(ipaddress.AddressFamily))
				{
					return ipaddress;
				}
			}
			return null;
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x000A416D File Offset: 0x000A236D
		protected override void OnFail(bool abortive)
		{
			if (abortive || !this.userSocket)
			{
				this.socket.Close();
			}
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x000A4185 File Offset: 0x000A2385
		protected override void OnSucceed()
		{
		}

		// Token: 0x04001F66 RID: 8038
		private Socket socket;

		// Token: 0x04001F67 RID: 8039
		private bool userSocket;
	}
}
