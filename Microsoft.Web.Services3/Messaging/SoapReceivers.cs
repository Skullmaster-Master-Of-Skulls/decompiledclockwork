using System;
using System.Collections;
using System.Threading;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C0 RID: 192
	public sealed class SoapReceivers
	{
		// Token: 0x06000621 RID: 1569 RVA: 0x00019A54 File Offset: 0x00018A54
		private SoapReceivers()
		{
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00019A5C File Offset: 0x00018A5C
		public static object Receiver(EndpointReference endpoint)
		{
			return SoapReceivers._receivers[SoapReceivers._channels[endpoint]];
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00019A73 File Offset: 0x00018A73
		public static void Add(EndpointReference endpoint, object receiver)
		{
			SoapReceivers.AddReceiver(endpoint, receiver, false);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00019A7D File Offset: 0x00018A7D
		public static void Add(EndpointReference endpoint, object receiver, bool passive)
		{
			SoapReceivers.AddReceiver(endpoint, receiver, passive);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00019A87 File Offset: 0x00018A87
		public static void Add(EndpointReference endpoint, Type receiver)
		{
			SoapReceivers.AddReceiver(endpoint, receiver, false);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00019A91 File Offset: 0x00018A91
		public static void Add(EndpointReference endpoint, Type receiver, bool passive)
		{
			SoapReceivers.AddReceiver(endpoint, receiver, passive);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00019A9C File Offset: 0x00018A9C
		private static void AddReceiver(EndpointReference endpoint, object receiver, bool passive)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			if (receiver == null)
			{
				throw new ArgumentNullException("receiver");
			}
			lock (SoapReceivers._syncRoot)
			{
				if (SoapReceivers._channels.Contains(endpoint))
				{
					throw new ArgumentException(SR.GetString("WSE807"));
				}
				Type type = ((receiver is Type) ? ((Type)receiver) : receiver.GetType());
				if (!type.IsSubclassOf(typeof(SoapReceiver)))
				{
					if (receiver is Type)
					{
						receiver = new WebServiceReceiver((Type)receiver);
					}
					else
					{
						receiver = new WebServiceReceiver(receiver);
					}
				}
				ISoapInputChannel soapInputChannel;
				if (passive)
				{
					soapInputChannel = SoapTransport.StaticGetInputChannel(endpoint, SoapChannelCapabilities.None);
				}
				else
				{
					soapInputChannel = SoapTransport.StaticGetInputChannel(endpoint, SoapChannelCapabilities.ActivelyListening);
				}
				if (soapInputChannel == null)
				{
					throw new NotSupportedException(SR.GetString("WSE808", new object[] { endpoint.TransportAddress.Scheme }));
				}
				SoapReceivers._channels.Add(endpoint, soapInputChannel);
				SoapReceivers._receivers.Add(soapInputChannel, receiver);
				soapInputChannel.BeginReceive(new AsyncCallback(SoapReceivers.OnReceiveComplete), soapInputChannel);
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00019BC4 File Offset: 0x00018BC4
		public static void Clear()
		{
			lock (SoapReceivers._syncRoot)
			{
				foreach (object obj in SoapReceivers._channels.Values)
				{
					ISoapInputChannel soapInputChannel = (ISoapInputChannel)obj;
					soapInputChannel.Close();
				}
				SoapReceivers._channels.Clear();
				SoapReceivers._receivers.Clear();
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00019C58 File Offset: 0x00018C58
		public static bool Contains(EndpointReference endpoint)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			bool flag;
			lock (SoapReceivers._syncRoot)
			{
				flag = SoapReceivers._channels.Contains(endpoint);
			}
			return flag;
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00019CAC File Offset: 0x00018CAC
		public static int Count
		{
			get
			{
				return SoapReceivers._receivers.Values.Count;
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00019CBD File Offset: 0x00018CBD
		public static IEnumerator GetEnumerator()
		{
			return SoapReceivers._receivers.GetEnumerator();
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00019CCC File Offset: 0x00018CCC
		private static void OnReceiveComplete(IAsyncResult ar)
		{
			ISoapInputChannel soapInputChannel = ar.AsyncState as ISoapInputChannel;
			if (soapInputChannel != null && !soapInputChannel.IsClosed)
			{
				object obj = SoapReceivers._receivers[soapInputChannel];
				SoapReceiver soapReceiver = null;
				SoapEnvelope soapEnvelope;
				try
				{
					soapEnvelope = soapInputChannel.EndReceive(ar);
					soapInputChannel.BeginReceive(new AsyncCallback(SoapReceivers.OnReceiveComplete), soapInputChannel);
				}
				catch
				{
					throw;
				}
				if (obj != null)
				{
					if (obj is Type)
					{
						try
						{
							soapReceiver = Activator.CreateInstance((Type)obj) as SoapReceiver;
							goto IL_0124;
						}
						catch (Exception ex)
						{
							Uri uri = WSAddressing.AnonymousRole;
							if (soapEnvelope.Context.Addressing.To != null)
							{
								uri = soapEnvelope.Context.Addressing.To.Value;
							}
							SoapEnvelope soapEnvelope2 = new SoapEnvelope(new ApplicationException(SR.GetString("WSE842"), ex), uri, soapEnvelope.SoapVersion);
							soapEnvelope2.Context.Addressing.SetFaultResponseHeaders(soapEnvelope.Context.Addressing);
							soapEnvelope2.Context.Addressing.GetXml(soapEnvelope2);
							ISoapOutputChannel soapOutputChannel = SoapTransport.StaticGetOutputChannel(soapEnvelope2.Context.Addressing.Destination);
							soapOutputChannel.Send(soapEnvelope2);
							goto IL_0124;
						}
					}
					soapReceiver = obj as SoapReceiver;
					IL_0124:
					TimeSpan executionTimeout = WebServicesConfiguration.MessagingConfiguration.ExecutionTimeout;
					ThreadTimeoutEntry threadTimeoutEntry = null;
					SoapReceiver.MessageDispatch dispatchModel = soapReceiver.DispatchModel;
					try
					{
						if (dispatchModel == SoapReceiver.MessageDispatch.Serial)
						{
							Monitor.Enter(soapReceiver);
						}
						if (executionTimeout.TotalSeconds != -1.0)
						{
							threadTimeoutEntry = SoapReceivers._timeoutManager.Add(Thread.CurrentThread, executionTimeout);
						}
						soapReceiver.ProcessMessage(soapEnvelope);
					}
					finally
					{
						if (threadTimeoutEntry != null)
						{
							SoapReceivers._timeoutManager.Remove(threadTimeoutEntry);
						}
						if (dispatchModel == SoapReceiver.MessageDispatch.Serial)
						{
							Monitor.Exit(soapReceiver);
						}
					}
				}
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00019E94 File Offset: 0x00018E94
		public static void Remove(EndpointReference endpoint)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			lock (SoapReceivers._syncRoot)
			{
				if (SoapReceivers._channels.Contains(endpoint))
				{
					ISoapInputChannel soapInputChannel = SoapReceivers._channels[endpoint] as ISoapInputChannel;
					soapInputChannel.Close();
					SoapReceivers._channels.Remove(endpoint);
					SoapReceivers._receivers.Remove(soapInputChannel);
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00019F14 File Offset: 0x00018F14
		public static object SyncRoot
		{
			get
			{
				return SoapReceivers._syncRoot;
			}
		}

		// Token: 0x04000505 RID: 1285
		private static Hashtable _channels = new Hashtable();

		// Token: 0x04000506 RID: 1286
		private static Hashtable _receivers = new Hashtable();

		// Token: 0x04000507 RID: 1287
		private static object _syncRoot = new object();

		// Token: 0x04000508 RID: 1288
		private static ThreadTimeoutManager _timeoutManager = new ThreadTimeoutManager();
	}
}
