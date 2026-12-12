using System;
using System.Collections;
using System.Collections.Specialized;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000A8 RID: 168
	public class SoapOutputChannelCollection
	{
		// Token: 0x17000129 RID: 297
		public ISoapOutputChannel this[EndpointReference endpoint]
		{
			get
			{
				if (endpoint == null)
				{
					throw new ArgumentNullException("endpoint");
				}
				if (this._count == 0)
				{
					return null;
				}
				ArrayList arrayList = this._channels[endpoint.Address.Value] as ArrayList;
				if (arrayList == null || arrayList.Count == 0)
				{
					return null;
				}
				foreach (object obj in arrayList)
				{
					ISoapOutputChannel soapOutputChannel = (ISoapOutputChannel)obj;
					if (soapOutputChannel.RemoteEndpoint.Equals(endpoint))
					{
						return soapOutputChannel;
					}
				}
				return null;
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00014DDC File Offset: 0x00013DDC
		public void Add(ISoapOutputChannel channel)
		{
			if (channel == null)
			{
				throw new ArgumentNullException("channel");
			}
			EndpointReference remoteEndpoint = channel.RemoteEndpoint;
			if (remoteEndpoint == null)
			{
				throw new ArgumentException(SR.GetString("WSE821"), "channel");
			}
			ArrayList arrayList = this._channels[remoteEndpoint.Address.Value] as ArrayList;
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				arrayList.Add(channel);
				this._channels.Add(remoteEndpoint.Address.Value, arrayList);
			}
			else if (arrayList.Count != 0)
			{
				int num = 0;
				for (int i = 0; i < arrayList.Count; i++)
				{
					ISoapOutputChannel soapOutputChannel = arrayList[i] as ISoapOutputChannel;
					if (soapOutputChannel.RemoteEndpoint.Equals(remoteEndpoint))
					{
						throw new ArgumentException(SR.GetString("WSE822"), "channel");
					}
					if (channel.RemoteEndpoint.CompareTo(soapOutputChannel.RemoteEndpoint) >= 0)
					{
						num = i;
						break;
					}
				}
				arrayList.Insert(num, channel);
			}
			else
			{
				arrayList.Add(channel);
			}
			this._count++;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00014EE8 File Offset: 0x00013EE8
		public void Clear()
		{
			this._channels.Clear();
			this._count = 0;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00014EFC File Offset: 0x00013EFC
		public bool Contains(ISoapOutputChannel channel)
		{
			if (channel == null)
			{
				throw new ArgumentNullException("channel");
			}
			EndpointReference remoteEndpoint = channel.RemoteEndpoint;
			if (remoteEndpoint == null)
			{
				throw new ArgumentException(SR.GetString("WSE821"), "channel");
			}
			if (this._count == 0)
			{
				return false;
			}
			ArrayList arrayList = this._channels[remoteEndpoint.Address.Value] as ArrayList;
			if (arrayList != null && arrayList.Count != 0)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					if (((ISoapOutputChannel)arrayList[i]).RemoteEndpoint.Equals(remoteEndpoint))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00014F9A File Offset: 0x00013F9A
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00014FA4 File Offset: 0x00013FA4
		public IEnumerator GetEnumerator(Uri address)
		{
			ArrayList arrayList = this._channels[address] as ArrayList;
			if (arrayList == null)
			{
				return new ArrayList().GetEnumerator();
			}
			return arrayList.GetEnumerator();
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00014FD8 File Offset: 0x00013FD8
		public void Remove(ISoapOutputChannel channel)
		{
			if (channel == null)
			{
				throw new ArgumentNullException("channel");
			}
			EndpointReference remoteEndpoint = channel.RemoteEndpoint;
			if (remoteEndpoint == null)
			{
				throw new ArgumentException(SR.GetString("WSE821"), "channel");
			}
			if (this._count != 0)
			{
				ArrayList arrayList = this._channels[remoteEndpoint.Address.Value] as ArrayList;
				if (arrayList != null && arrayList.Count != 0)
				{
					int num = -1;
					for (int i = 0; i < arrayList.Count; i++)
					{
						if (((ISoapOutputChannel)arrayList[i]).RemoteEndpoint.Equals(remoteEndpoint))
						{
							num = i;
							break;
						}
					}
					if (num != -1)
					{
						arrayList.RemoveAt(num);
						this._count--;
					}
				}
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00015090 File Offset: 0x00014090
		public object SyncRoot
		{
			get
			{
				return this._channels.SyncRoot;
			}
		}

		// Token: 0x040004B7 RID: 1207
		private HybridDictionary _channels = new HybridDictionary();

		// Token: 0x040004B8 RID: 1208
		private int _count;
	}
}
