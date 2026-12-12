using System;
using System.Collections;
using System.Collections.Specialized;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000A7 RID: 167
	public sealed class SoapInputChannelCollection
	{
		// Token: 0x17000126 RID: 294
		public ISoapInputChannel this[EndpointReference endpoint]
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
					ISoapInputChannel soapInputChannel = (ISoapInputChannel)obj;
					if (soapInputChannel.LocalEndpoint.Equals(endpoint))
					{
						return soapInputChannel;
					}
				}
				return null;
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00014A54 File Offset: 0x00013A54
		public void Add(ISoapInputChannel channel)
		{
			if (channel == null)
			{
				throw new ArgumentNullException("channel");
			}
			EndpointReference localEndpoint = channel.LocalEndpoint;
			if (localEndpoint == null)
			{
				throw new ArgumentException(SR.GetString("WSE821"), "channel");
			}
			ArrayList arrayList = this._channels[localEndpoint.Address.Value] as ArrayList;
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				arrayList.Add(channel);
				this._channels.Add(localEndpoint.Address.Value, arrayList);
			}
			else if (arrayList.Count != 0)
			{
				int num = arrayList.Count;
				for (int i = 0; i < arrayList.Count; i++)
				{
					ISoapInputChannel soapInputChannel = arrayList[i] as ISoapInputChannel;
					if (soapInputChannel.LocalEndpoint.Equals(localEndpoint))
					{
						throw new ArgumentException(SR.GetString("WSE822"), "channel");
					}
					if (channel.LocalEndpoint.CompareTo(soapInputChannel.LocalEndpoint) >= 0)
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

		// Token: 0x06000521 RID: 1313 RVA: 0x00014B65 File Offset: 0x00013B65
		public void Clear()
		{
			this._channels.Clear();
			this._count = 0;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00014B7C File Offset: 0x00013B7C
		public bool Contains(ISoapInputChannel channel)
		{
			if (channel == null)
			{
				throw new ArgumentNullException("channel");
			}
			EndpointReference localEndpoint = channel.LocalEndpoint;
			if (localEndpoint == null)
			{
				throw new ArgumentException(SR.GetString("WSE821"), "channel");
			}
			if (this._count == 0)
			{
				return false;
			}
			ArrayList arrayList = this._channels[localEndpoint.Address.Value] as ArrayList;
			if (arrayList != null && arrayList.Count != 0)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					if (((ISoapInputChannel)arrayList[i]).LocalEndpoint.Equals(localEndpoint))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00014C1A File Offset: 0x00013C1A
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00014C24 File Offset: 0x00013C24
		public IEnumerator GetEnumerator(Uri address)
		{
			ArrayList arrayList = this._channels[address] as ArrayList;
			if (arrayList == null)
			{
				return new ArrayList().GetEnumerator();
			}
			return arrayList.GetEnumerator();
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00014C58 File Offset: 0x00013C58
		public void Remove(ISoapInputChannel channel)
		{
			if (channel == null)
			{
				throw new ArgumentNullException("channel");
			}
			EndpointReference localEndpoint = channel.LocalEndpoint;
			if (localEndpoint == null)
			{
				throw new ArgumentException(SR.GetString("WSE821"), "channel");
			}
			if (this._count != 0)
			{
				ArrayList arrayList = this._channels[localEndpoint.Address.Value] as ArrayList;
				if (arrayList != null && arrayList.Count != 0)
				{
					int num = -1;
					for (int i = 0; i < arrayList.Count; i++)
					{
						if (((ISoapInputChannel)arrayList[i]).LocalEndpoint.Equals(localEndpoint))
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

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00014D10 File Offset: 0x00013D10
		public object SyncRoot
		{
			get
			{
				return this._channels.SyncRoot;
			}
		}

		// Token: 0x040004B5 RID: 1205
		private HybridDictionary _channels = new HybridDictionary();

		// Token: 0x040004B6 RID: 1206
		private int _count;
	}
}
