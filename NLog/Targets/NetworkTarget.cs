using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Threading;
using NLog.Common;
using NLog.Internal.NetworkSenders;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Sends log messages over the network.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/Network-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Network/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Network/Simple/Example.cs" />
	/// <p>
	/// To print the results, use any application that's able to receive messages over
	/// TCP or UDP. <a href="http://m.nu/program/util/netcat/netcat.html">NetCat</a> is
	/// a simple but very powerful command-line tool that can be used for that. This image
	/// demonstrates the NetCat tool receiving log messages from Network target.
	/// </p>
	/// <img src="examples/targets/Screenshots/Network/Output.gif" />
	/// <p>
	/// NOTE: If your receiver application is ever likely to be off-line, don't use TCP protocol
	/// or you'll get TCP timeouts and your application will be very slow. 
	/// Either switch to UDP transport or use <a href="target.AsyncWrapper.html">AsyncWrapper</a> target
	/// so that your application threads will not be blocked by the timing-out connection attempts.
	/// </p>
	/// <p>
	/// There are two specialized versions of the Network target: <a href="target.Chainsaw.html">Chainsaw</a>
	/// and <a href="target.NLogViewer.html">NLogViewer</a> which write to instances of Chainsaw log4j viewer
	/// or NLogViewer application respectively.
	/// </p>
	/// </example>
	// Token: 0x02000148 RID: 328
	[Target("Network")]
	public class NetworkTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.NetworkTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000B97 RID: 2967 RVA: 0x0001ACB8 File Offset: 0x00018EB8
		public NetworkTarget()
		{
			this.SenderFactory = NetworkSenderFactory.Default;
			this.Encoding = Encoding.UTF8;
			this.OnOverflow = NetworkTargetOverflowAction.Split;
			this.KeepConnection = true;
			this.MaxMessageSize = 65000;
			this.ConnectionCacheSize = 5;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.NetworkTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000B98 RID: 2968 RVA: 0x0001AD17 File Offset: 0x00018F17
		public NetworkTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Gets or sets the network address.
		/// </summary>
		/// <remarks>
		/// The network address can be:
		/// <ul>
		/// <li>tcp://host:port - TCP (auto select IPv4/IPv6) (not supported on Windows Phone 7.0)</li>
		/// <li>tcp4://host:port - force TCP/IPv4 (not supported on Windows Phone 7.0)</li>
		/// <li>tcp6://host:port - force TCP/IPv6 (not supported on Windows Phone 7.0)</li>
		/// <li>udp://host:port - UDP (auto select IPv4/IPv6, not supported on Silverlight and on Windows Phone 7.0)</li>
		/// <li>udp4://host:port - force UDP/IPv4 (not supported on Silverlight and on Windows Phone 7.0)</li>
		/// <li>udp6://host:port - force UDP/IPv6  (not supported on Silverlight and on Windows Phone 7.0)</li>
		/// <li>http://host:port/pageName - HTTP using POST verb</li>
		/// <li>https://host:port/pageName - HTTPS using POST verb</li>
		/// </ul>
		/// For SOAP-based webservice support over HTTP use WebService target.
		/// </remarks>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x0001AD26 File Offset: 0x00018F26
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x0001AD2E File Offset: 0x00018F2E
		public Layout Address { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to keep connection open whenever possible.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x0001AD37 File Offset: 0x00018F37
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x0001AD3F File Offset: 0x00018F3F
		[DefaultValue(true)]
		public bool KeepConnection { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to append newline at the end of log message.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x0001AD48 File Offset: 0x00018F48
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x0001AD50 File Offset: 0x00018F50
		[DefaultValue(false)]
		public bool NewLine { get; set; }

		/// <summary>
		/// Gets or sets the maximum message size in bytes.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x0001AD59 File Offset: 0x00018F59
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x0001AD61 File Offset: 0x00018F61
		[DefaultValue(65000)]
		public int MaxMessageSize { get; set; }

		/// <summary>
		/// Gets or sets the size of the connection cache (number of connections which are kept alive).
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x0001AD6A File Offset: 0x00018F6A
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x0001AD72 File Offset: 0x00018F72
		[DefaultValue(5)]
		public int ConnectionCacheSize { get; set; }

		/// <summary>
		/// Gets or sets the maximum current connections. 0 = no maximum.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0001AD7B File Offset: 0x00018F7B
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x0001AD83 File Offset: 0x00018F83
		[DefaultValue(0)]
		public int MaxConnections { get; set; }

		/// <summary>
		/// Gets or sets the action that should be taken if the will be more connections than <see cref="P:NLog.Targets.NetworkTarget.MaxConnections" />.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x0001AD8C File Offset: 0x00018F8C
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x0001AD94 File Offset: 0x00018F94
		public NetworkTargetConnectionsOverflowAction OnConnectionOverflow { get; set; }

		/// <summary>
		/// Gets or sets the maximum queue size.
		/// </summary>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0001AD9D File Offset: 0x00018F9D
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0001ADA5 File Offset: 0x00018FA5
		[DefaultValue(0)]
		public int MaxQueueSize { get; set; }

		/// <summary>
		/// Gets or sets the action that should be taken if the message is larger than
		/// maxMessageSize.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0001ADAE File Offset: 0x00018FAE
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x0001ADB6 File Offset: 0x00018FB6
		public NetworkTargetOverflowAction OnOverflow { get; set; }

		/// <summary>
		/// Gets or sets the encoding to be used.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0001ADBF File Offset: 0x00018FBF
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x0001ADC7 File Offset: 0x00018FC7
		[DefaultValue("utf-8")]
		public Encoding Encoding { get; set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x0001ADD0 File Offset: 0x00018FD0
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x0001ADD8 File Offset: 0x00018FD8
		internal INetworkSenderFactory SenderFactory { get; set; }

		/// <summary>
		/// Flush any pending log messages asynchronously (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x06000BAF RID: 2991 RVA: 0x0001AE04 File Offset: 0x00019004
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			int remainingCount = 0;
			AsyncContinuation asyncContinuation2 = delegate(Exception ex)
			{
				if (Interlocked.Decrement(ref remainingCount) == 0)
				{
					asyncContinuation(null);
				}
			};
			lock (this.openNetworkSenders)
			{
				remainingCount = this.openNetworkSenders.Count;
				if (remainingCount == 0)
				{
					asyncContinuation(null);
				}
				else
				{
					foreach (NetworkSender networkSender in this.openNetworkSenders)
					{
						networkSender.FlushAsync(asyncContinuation2);
					}
				}
			}
		}

		/// <summary>
		/// Closes the target.
		/// </summary>
		// Token: 0x06000BB0 RID: 2992 RVA: 0x0001AED0 File Offset: 0x000190D0
		protected override void CloseTarget()
		{
			base.CloseTarget();
			lock (this.openNetworkSenders)
			{
				foreach (NetworkSender networkSender in this.openNetworkSenders)
				{
					networkSender.Close(delegate(Exception ex)
					{
					});
				}
				this.openNetworkSenders.Clear();
			}
		}

		/// <summary>
		/// Sends the 
		/// rendered logging event over the network optionally concatenating it with a newline character.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000BB1 RID: 2993 RVA: 0x0001B0A8 File Offset: 0x000192A8
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			NetworkTarget.<>c__DisplayClassc CS$<>8__locals1 = new NetworkTarget.<>c__DisplayClassc();
			CS$<>8__locals1.logEvent = logEvent;
			CS$<>8__locals1.<>4__this = this;
			string text = this.Address.Render(CS$<>8__locals1.logEvent.LogEvent);
			byte[] bytesToWrite = this.GetBytesToWrite(CS$<>8__locals1.logEvent.LogEvent);
			if (this.KeepConnection)
			{
				LinkedListNode<NetworkSender> senderNode = this.GetCachedNetworkSender(text);
				this.ChunkedSend(senderNode.Value, bytesToWrite, delegate(Exception ex)
				{
					if (ex != null)
					{
						InternalLogger.Error(ex, "Error when sending.");
						CS$<>8__locals1.<>4__this.ReleaseCachedConnection(senderNode);
					}
					CS$<>8__locals1.logEvent.Continuation(ex);
				});
				return;
			}
			NetworkSender sender;
			LinkedListNode<NetworkSender> linkedListNode;
			lock (this.openNetworkSenders)
			{
				bool flag2 = this.openNetworkSenders.Count >= this.MaxConnections;
				if (flag2 && this.MaxConnections > 0)
				{
					switch (this.OnConnectionOverflow)
					{
					case NetworkTargetConnectionsOverflowAction.AllowNewConnnection:
						InternalLogger.Debug("Too may connections, but this is allowed");
						break;
					case NetworkTargetConnectionsOverflowAction.DiscardMessage:
						InternalLogger.Warn("Discarding message otherwise to many connections.");
						CS$<>8__locals1.logEvent.Continuation(null);
						return;
					case NetworkTargetConnectionsOverflowAction.Block:
						while (this.openNetworkSenders.Count >= this.MaxConnections)
						{
							InternalLogger.Debug("Blocking networktarget otherwhise too many connections.");
							Monitor.Wait(this.openNetworkSenders);
							InternalLogger.Trace("Entered critical section.");
						}
						InternalLogger.Trace("Limit ok.");
						break;
					}
				}
				sender = this.SenderFactory.Create(text, this.MaxQueueSize);
				sender.Initialize();
				linkedListNode = this.openNetworkSenders.AddLast(sender);
			}
			this.ChunkedSend(sender, bytesToWrite, delegate(Exception ex)
			{
				lock (CS$<>8__locals1.<>4__this.openNetworkSenders)
				{
					NetworkTarget.TryRemove<NetworkSender>(CS$<>8__locals1.<>4__this.openNetworkSenders, linkedListNode);
					if (CS$<>8__locals1.<>4__this.OnConnectionOverflow == NetworkTargetConnectionsOverflowAction.Block)
					{
						Monitor.PulseAll(CS$<>8__locals1.<>4__this.openNetworkSenders);
					}
				}
				if (ex != null)
				{
					InternalLogger.Error(ex, "Error when sending.");
				}
				sender.Close(delegate(Exception ex2)
				{
				});
				CS$<>8__locals1.logEvent.Continuation(ex);
			});
		}

		/// <summary>
		/// Try to remove. 
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="list"></param>
		/// <param name="node"></param>
		/// <returns>removed something?</returns>
		// Token: 0x06000BB2 RID: 2994 RVA: 0x0001B290 File Offset: 0x00019490
		private static bool TryRemove<T>(LinkedList<T> list, LinkedListNode<T> node)
		{
			if (node == null || list != node.List)
			{
				return false;
			}
			list.Remove(node);
			return true;
		}

		/// <summary>
		/// Gets the bytes to be written.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>Byte array.</returns>
		// Token: 0x06000BB3 RID: 2995 RVA: 0x0001B2A8 File Offset: 0x000194A8
		protected virtual byte[] GetBytesToWrite(LogEventInfo logEvent)
		{
			string text;
			if (this.NewLine)
			{
				text = this.Layout.Render(logEvent) + "\r\n";
			}
			else
			{
				text = this.Layout.Render(logEvent);
			}
			return this.Encoding.GetBytes(text);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0001B2F0 File Offset: 0x000194F0
		private LinkedListNode<NetworkSender> GetCachedNetworkSender(string address)
		{
			LinkedListNode<NetworkSender> linkedListNode2;
			lock (this.currentSenderCache)
			{
				LinkedListNode<NetworkSender> linkedListNode;
				if (this.currentSenderCache.TryGetValue(address, out linkedListNode))
				{
					linkedListNode.Value.CheckSocket();
					linkedListNode2 = linkedListNode;
				}
				else
				{
					if (this.currentSenderCache.Count >= this.ConnectionCacheSize)
					{
						int num = int.MaxValue;
						LinkedListNode<NetworkSender> linkedListNode3 = null;
						foreach (KeyValuePair<string, LinkedListNode<NetworkSender>> keyValuePair in this.currentSenderCache)
						{
							NetworkSender value = keyValuePair.Value.Value;
							if (value.LastSendTime < num)
							{
								num = value.LastSendTime;
								linkedListNode3 = keyValuePair.Value;
							}
						}
						if (linkedListNode3 != null)
						{
							this.ReleaseCachedConnection(linkedListNode3);
						}
					}
					NetworkSender networkSender = this.SenderFactory.Create(address, this.MaxQueueSize);
					networkSender.Initialize();
					lock (this.openNetworkSenders)
					{
						linkedListNode = this.openNetworkSenders.AddLast(networkSender);
					}
					this.currentSenderCache.Add(address, linkedListNode);
					linkedListNode2 = linkedListNode;
				}
			}
			return linkedListNode2;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0001B46C File Offset: 0x0001966C
		private void ReleaseCachedConnection(LinkedListNode<NetworkSender> senderNode)
		{
			lock (this.currentSenderCache)
			{
				NetworkSender value = senderNode.Value;
				lock (this.openNetworkSenders)
				{
					if (NetworkTarget.TryRemove<NetworkSender>(this.openNetworkSenders, senderNode))
					{
						value.Close(delegate(Exception ex)
						{
						});
					}
				}
				LinkedListNode<NetworkSender> linkedListNode;
				if (this.currentSenderCache.TryGetValue(value.Address, out linkedListNode) && object.ReferenceEquals(senderNode, linkedListNode))
				{
					this.currentSenderCache.Remove(value.Address);
				}
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0001B658 File Offset: 0x00019858
		private void ChunkedSend(NetworkSender sender, byte[] buffer, AsyncContinuation continuation)
		{
			int tosend = buffer.Length;
			int pos = 0;
			AsyncContinuation sendNextChunk = null;
			sendNextChunk = delegate(Exception ex)
			{
				if (ex != null)
				{
					continuation(ex);
					return;
				}
				if (tosend <= 0)
				{
					continuation(null);
					return;
				}
				int num = tosend;
				if (num > this.MaxMessageSize)
				{
					if (this.OnOverflow == NetworkTargetOverflowAction.Discard)
					{
						continuation(null);
						return;
					}
					if (this.OnOverflow == NetworkTargetOverflowAction.Error)
					{
						continuation(new OverflowException(string.Concat(new object[] { "Attempted to send a message larger than MaxMessageSize (", this.MaxMessageSize, "). Actual size was: ", buffer.Length, ". Adjust OnOverflow and MaxMessageSize parameters accordingly." })));
						return;
					}
					num = this.MaxMessageSize;
				}
				int pos2 = pos;
				tosend -= num;
				pos += num;
				sender.Send(buffer, pos2, num, sendNextChunk);
			};
			sendNextChunk(null);
		}

		// Token: 0x040002D1 RID: 721
		private Dictionary<string, LinkedListNode<NetworkSender>> currentSenderCache = new Dictionary<string, LinkedListNode<NetworkSender>>();

		// Token: 0x040002D2 RID: 722
		private LinkedList<NetworkSender> openNetworkSenders = new LinkedList<NetworkSender>();
	}
}
