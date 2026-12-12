using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000807 RID: 2055
	internal class CrossContextChannel : InternalSink, IMessageSink
	{
		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06005896 RID: 22678 RVA: 0x00137B59 File Offset: 0x00135D59
		// (set) Token: 0x06005897 RID: 22679 RVA: 0x00137B6F File Offset: 0x00135D6F
		private static CrossContextChannel messageSink
		{
			get
			{
				return Thread.GetDomain().RemotingData.ChannelServicesData.xctxmessageSink;
			}
			set
			{
				Thread.GetDomain().RemotingData.ChannelServicesData.xctxmessageSink = value;
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06005898 RID: 22680 RVA: 0x00137B88 File Offset: 0x00135D88
		internal static IMessageSink MessageSink
		{
			get
			{
				if (CrossContextChannel.messageSink == null)
				{
					CrossContextChannel crossContextChannel = new CrossContextChannel();
					object obj = CrossContextChannel.staticSyncObject;
					lock (obj)
					{
						if (CrossContextChannel.messageSink == null)
						{
							CrossContextChannel.messageSink = crossContextChannel;
						}
					}
				}
				return CrossContextChannel.messageSink;
			}
		}

		// Token: 0x06005899 RID: 22681 RVA: 0x00137BE0 File Offset: 0x00135DE0
		[SecurityCritical]
		internal static object SyncProcessMessageCallback(object[] args)
		{
			IMessage message = args[0] as IMessage;
			Context context = args[1] as Context;
			if (RemotingServices.CORProfilerTrackRemoting())
			{
				Guid guid = Guid.Empty;
				if (RemotingServices.CORProfilerTrackRemotingCookie())
				{
					object obj = message.Properties["CORProfilerCookie"];
					if (obj != null)
					{
						guid = (Guid)obj;
					}
				}
				RemotingServices.CORProfilerRemotingServerReceivingMessage(guid, false);
			}
			context.NotifyDynamicSinks(message, false, true, false, true);
			IMessage message2 = context.GetServerContextChain().SyncProcessMessage(message);
			context.NotifyDynamicSinks(message2, false, false, false, true);
			if (RemotingServices.CORProfilerTrackRemoting())
			{
				Guid guid2;
				RemotingServices.CORProfilerRemotingServerSendingReply(out guid2, false);
				if (RemotingServices.CORProfilerTrackRemotingCookie())
				{
					message2.Properties["CORProfilerCookie"] = guid2;
				}
			}
			return message2;
		}

		// Token: 0x0600589A RID: 22682 RVA: 0x00137C90 File Offset: 0x00135E90
		[SecurityCritical]
		public virtual IMessage SyncProcessMessage(IMessage reqMsg)
		{
			object[] array = new object[2];
			IMessage message = null;
			try
			{
				IMessage message2 = InternalSink.ValidateMessage(reqMsg);
				if (message2 != null)
				{
					return message2;
				}
				ServerIdentity serverIdentity = InternalSink.GetServerIdentity(reqMsg);
				array[0] = reqMsg;
				array[1] = serverIdentity.ServerContext;
				message = (IMessage)Thread.CurrentThread.InternalCrossContextCallback(serverIdentity.ServerContext, CrossContextChannel.s_xctxDel, array);
			}
			catch (Exception ex)
			{
				message = new ReturnMessage(ex, (IMethodCallMessage)reqMsg);
				if (reqMsg != null)
				{
					((ReturnMessage)message).SetLogicalCallContext((LogicalCallContext)reqMsg.Properties[Message.CallContextKey]);
				}
			}
			return message;
		}

		// Token: 0x0600589B RID: 22683 RVA: 0x00137D34 File Offset: 0x00135F34
		[SecurityCritical]
		internal static object AsyncProcessMessageCallback(object[] args)
		{
			AsyncWorkItem asyncWorkItem = null;
			IMessage message = (IMessage)args[0];
			IMessageSink messageSink = (IMessageSink)args[1];
			Context context = (Context)args[2];
			Context context2 = (Context)args[3];
			if (messageSink != null)
			{
				asyncWorkItem = new AsyncWorkItem(messageSink, context);
			}
			context2.NotifyDynamicSinks(message, false, true, true, true);
			return context2.GetServerContextChain().AsyncProcessMessage(message, asyncWorkItem);
		}

		// Token: 0x0600589C RID: 22684 RVA: 0x00137D98 File Offset: 0x00135F98
		[SecurityCritical]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink)
		{
			IMessage message = InternalSink.ValidateMessage(reqMsg);
			object[] array = new object[4];
			IMessageCtrl messageCtrl = null;
			if (message != null)
			{
				if (replySink != null)
				{
					replySink.SyncProcessMessage(message);
				}
			}
			else
			{
				ServerIdentity serverIdentity = InternalSink.GetServerIdentity(reqMsg);
				if (RemotingServices.CORProfilerTrackRemotingAsync())
				{
					Guid guid = Guid.Empty;
					if (RemotingServices.CORProfilerTrackRemotingCookie())
					{
						object obj = reqMsg.Properties["CORProfilerCookie"];
						if (obj != null)
						{
							guid = (Guid)obj;
						}
					}
					RemotingServices.CORProfilerRemotingServerReceivingMessage(guid, true);
					if (replySink != null)
					{
						IMessageSink messageSink = new ServerAsyncReplyTerminatorSink(replySink);
						replySink = messageSink;
					}
				}
				Context serverContext = serverIdentity.ServerContext;
				if (serverContext.IsThreadPoolAware)
				{
					array[0] = reqMsg;
					array[1] = replySink;
					array[2] = Thread.CurrentContext;
					array[3] = serverContext;
					InternalCrossContextDelegate internalCrossContextDelegate = new InternalCrossContextDelegate(CrossContextChannel.AsyncProcessMessageCallback);
					messageCtrl = (IMessageCtrl)Thread.CurrentThread.InternalCrossContextCallback(serverContext, internalCrossContextDelegate, array);
				}
				else
				{
					AsyncWorkItem asyncWorkItem = new AsyncWorkItem(reqMsg, replySink, Thread.CurrentContext, serverIdentity);
					WaitCallback waitCallback = new WaitCallback(asyncWorkItem.FinishAsyncWork);
					ThreadPool.QueueUserWorkItem(waitCallback);
				}
			}
			return messageCtrl;
		}

		// Token: 0x0600589D RID: 22685 RVA: 0x00137E94 File Offset: 0x00136094
		[SecurityCritical]
		internal static object DoAsyncDispatchCallback(object[] args)
		{
			AsyncWorkItem asyncWorkItem = null;
			IMessage message = (IMessage)args[0];
			IMessageSink messageSink = (IMessageSink)args[1];
			Context context = (Context)args[2];
			Context context2 = (Context)args[3];
			if (messageSink != null)
			{
				asyncWorkItem = new AsyncWorkItem(messageSink, context);
			}
			return context2.GetServerContextChain().AsyncProcessMessage(message, asyncWorkItem);
		}

		// Token: 0x0600589E RID: 22686 RVA: 0x00137EE8 File Offset: 0x001360E8
		[SecurityCritical]
		internal static IMessageCtrl DoAsyncDispatch(IMessage reqMsg, IMessageSink replySink)
		{
			object[] array = new object[4];
			ServerIdentity serverIdentity = InternalSink.GetServerIdentity(reqMsg);
			if (RemotingServices.CORProfilerTrackRemotingAsync())
			{
				Guid guid = Guid.Empty;
				if (RemotingServices.CORProfilerTrackRemotingCookie())
				{
					object obj = reqMsg.Properties["CORProfilerCookie"];
					if (obj != null)
					{
						guid = (Guid)obj;
					}
				}
				RemotingServices.CORProfilerRemotingServerReceivingMessage(guid, true);
				if (replySink != null)
				{
					IMessageSink messageSink = new ServerAsyncReplyTerminatorSink(replySink);
					replySink = messageSink;
				}
			}
			Context serverContext = serverIdentity.ServerContext;
			array[0] = reqMsg;
			array[1] = replySink;
			array[2] = Thread.CurrentContext;
			array[3] = serverContext;
			InternalCrossContextDelegate internalCrossContextDelegate = new InternalCrossContextDelegate(CrossContextChannel.DoAsyncDispatchCallback);
			return (IMessageCtrl)Thread.CurrentThread.InternalCrossContextCallback(serverContext, internalCrossContextDelegate, array);
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x0600589F RID: 22687 RVA: 0x00137F8E File Offset: 0x0013618E
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x04002820 RID: 10272
		private const string _channelName = "XCTX";

		// Token: 0x04002821 RID: 10273
		private const int _channelCapability = 0;

		// Token: 0x04002822 RID: 10274
		private const string _channelURI = "XCTX_URI";

		// Token: 0x04002823 RID: 10275
		private static object staticSyncObject = new object();

		// Token: 0x04002824 RID: 10276
		private static InternalCrossContextDelegate s_xctxDel = new InternalCrossContextDelegate(CrossContextChannel.SyncProcessMessageCallback);
	}
}
