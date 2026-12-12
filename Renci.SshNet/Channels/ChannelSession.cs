using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Renci.SshNet.Abstractions;
using Renci.SshNet.Common;
using Renci.SshNet.Messages.Connection;

namespace Renci.SshNet.Channels
{
	/// <summary>
	/// Implements Session SSH channel.
	/// </summary>
	// Token: 0x02000110 RID: 272
	internal class ChannelSession : ClientChannel, IChannelSession, IChannel, IDisposable
	{
		/// <summary>
		/// Initializes a new <see cref="T:Renci.SshNet.Channels.ChannelSession" /> instance.
		/// </summary>
		/// <param name="session">The session.</param>
		/// <param name="localChannelNumber">The local channel number.</param>
		/// <param name="localWindowSize">Size of the window.</param>
		/// <param name="localPacketSize">Size of the packet.</param>
		// Token: 0x06000BD1 RID: 3025 RVA: 0x000269AD File Offset: 0x00024BAD
		public ChannelSession(ISession session, uint localChannelNumber, uint localWindowSize, uint localPacketSize)
			: base(session, localChannelNumber, localWindowSize, localPacketSize)
		{
		}

		/// <summary>
		/// Gets the type of the channel.
		/// </summary>
		/// <value>
		/// The type of the channel.
		/// </value>
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x0000CAD2 File Offset: 0x0000ACD2
		public override ChannelTypes ChannelType
		{
			get
			{
				return ChannelTypes.Session;
			}
		}

		/// <summary>
		/// Opens the channel.
		/// </summary>
		// Token: 0x06000BD3 RID: 3027 RVA: 0x000269D4 File Offset: 0x00024BD4
		public virtual void Open()
		{
			if (!base.IsOpen)
			{
				while (!base.IsOpen && this._failedOpenAttempts < base.ConnectionInfo.RetryAttempts)
				{
					this.SendChannelOpenMessage();
					try
					{
						base.WaitOnHandle(this._channelOpenResponseWaitHandle);
					}
					catch (Exception)
					{
						this.ReleaseSemaphore();
						throw;
					}
				}
				if (!base.IsOpen)
				{
					throw new SshException(string.Format(CultureInfo.CurrentCulture, "Failed to open a channel after {0} attempts.", new object[] { this._failedOpenAttempts }));
				}
			}
		}

		/// <summary>
		/// Called when channel is opened by the server.
		/// </summary>
		/// <param name="remoteChannelNumber">The remote channel number.</param>
		/// <param name="initialWindowSize">Initial size of the window.</param>
		/// <param name="maximumPacketSize">Maximum size of the packet.</param>
		// Token: 0x06000BD4 RID: 3028 RVA: 0x00026A64 File Offset: 0x00024C64
		protected override void OnOpenConfirmation(uint remoteChannelNumber, uint initialWindowSize, uint maximumPacketSize)
		{
			base.OnOpenConfirmation(remoteChannelNumber, initialWindowSize, maximumPacketSize);
			this._channelOpenResponseWaitHandle.Set();
		}

		/// <summary>
		/// Called when channel failed to open.
		/// </summary>
		/// <param name="reasonCode">The reason code.</param>
		/// <param name="description">The description.</param>
		/// <param name="language">The language.</param>
		// Token: 0x06000BD5 RID: 3029 RVA: 0x00026A7B File Offset: 0x00024C7B
		protected override void OnOpenFailure(uint reasonCode, string description, string language)
		{
			this._failedOpenAttempts++;
			this.ReleaseSemaphore();
			this._channelOpenResponseWaitHandle.Set();
		}

		/// <summary>
		/// Called when channel is closed by the server.
		/// </summary>
		// Token: 0x06000BD6 RID: 3030 RVA: 0x00026A9D File Offset: 0x00024C9D
		protected override void OnClose()
		{
			base.OnClose();
			ThreadAbstraction.Sleep(100);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00026AAC File Offset: 0x00024CAC
		protected override void Close(bool wait)
		{
			base.Close(wait);
			this.ReleaseSemaphore();
		}

		/// <summary>
		/// Sends the pseudo terminal request.
		/// </summary>
		/// <param name="environmentVariable">The environment variable.</param>
		/// <param name="columns">The columns.</param>
		/// <param name="rows">The rows.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="terminalModeValues">The terminal mode values.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BD8 RID: 3032 RVA: 0x00026ABB File Offset: 0x00024CBB
		public bool SendPseudoTerminalRequest(string environmentVariable, uint columns, uint rows, uint width, uint height, IDictionary<TerminalModes, uint> terminalModeValues)
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new PseudoTerminalRequestInfo(environmentVariable, columns, rows, width, height, terminalModeValues)));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Sends the X11 forwarding request.
		/// </summary>
		/// <param name="isSingleConnection">if set to <c>true</c> the it is single connection.</param>
		/// <param name="protocol">The protocol.</param>
		/// <param name="cookie">The cookie.</param>
		/// <param name="screenNumber">The screen number.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BD9 RID: 3033 RVA: 0x00026AFA File Offset: 0x00024CFA
		public bool SendX11ForwardingRequest(bool isSingleConnection, string protocol, byte[] cookie, uint screenNumber)
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new X11ForwardingRequestInfo(isSingleConnection, protocol, cookie, screenNumber)));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Sends the environment variable request.
		/// </summary>
		/// <param name="variableName">Name of the variable.</param>
		/// <param name="variableValue">The variable value.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BDA RID: 3034 RVA: 0x00026B35 File Offset: 0x00024D35
		public bool SendEnvironmentVariableRequest(string variableName, string variableValue)
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new EnvironmentVariableRequestInfo(variableName, variableValue)));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Sends the shell request.
		/// </summary>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BDB RID: 3035 RVA: 0x00026B6D File Offset: 0x00024D6D
		public bool SendShellRequest()
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new ShellRequestInfo()));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Sends the exec request.
		/// </summary>
		/// <param name="command">The command.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BDC RID: 3036 RVA: 0x00026BA4 File Offset: 0x00024DA4
		public bool SendExecRequest(string command)
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new ExecRequestInfo(command, base.ConnectionInfo.Encoding)));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Sends the exec request.
		/// </summary>
		/// <param name="breakLength">Length of the break.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BDD RID: 3037 RVA: 0x00026BF1 File Offset: 0x00024DF1
		public bool SendBreakRequest(uint breakLength)
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new BreakRequestInfo(breakLength)));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Sends the subsystem request.
		/// </summary>
		/// <param name="subsystem">The subsystem.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BDE RID: 3038 RVA: 0x00026C28 File Offset: 0x00024E28
		public bool SendSubsystemRequest(string subsystem)
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new SubsystemRequestInfo(subsystem)));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Sends the window change request.
		/// </summary>
		/// <param name="columns">The columns.</param>
		/// <param name="rows">The rows.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BDF RID: 3039 RVA: 0x00026C5F File Offset: 0x00024E5F
		public bool SendWindowChangeRequest(uint columns, uint rows, uint width, uint height)
		{
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new WindowChangeRequestInfo(columns, rows, width, height)));
			return true;
		}

		/// <summary>
		/// Sends the local flow request.
		/// </summary>
		/// <param name="clientCanDo">if set to <c>true</c> [client can do].</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BE0 RID: 3040 RVA: 0x00026C7D File Offset: 0x00024E7D
		public bool SendLocalFlowRequest(bool clientCanDo)
		{
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new XonXoffRequestInfo(clientCanDo)));
			return true;
		}

		/// <summary>
		/// Sends the signal request.
		/// </summary>
		/// <param name="signalName">Name of the signal.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BE1 RID: 3041 RVA: 0x00026C97 File Offset: 0x00024E97
		public bool SendSignalRequest(string signalName)
		{
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new SignalRequestInfo(signalName)));
			return true;
		}

		/// <summary>
		/// Sends the exit status request.
		/// </summary>
		/// <param name="exitStatus">The exit status.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BE2 RID: 3042 RVA: 0x00026CB1 File Offset: 0x00024EB1
		public bool SendExitStatusRequest(uint exitStatus)
		{
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new ExitStatusRequestInfo(exitStatus)));
			return true;
		}

		/// <summary>
		/// Sends the exit signal request.
		/// </summary>
		/// <param name="signalName">Name of the signal.</param>
		/// <param name="coreDumped">if set to <c>true</c> [core dumped].</param>
		/// <param name="errorMessage">The error message.</param>
		/// <param name="language">The language.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BE3 RID: 3043 RVA: 0x00026CCB File Offset: 0x00024ECB
		public bool SendExitSignalRequest(string signalName, bool coreDumped, string errorMessage, string language)
		{
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new ExitSignalRequestInfo(signalName, coreDumped, errorMessage, language)));
			return true;
		}

		/// <summary>
		/// Sends eow@openssh.com request.
		/// </summary>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BE4 RID: 3044 RVA: 0x00026CE9 File Offset: 0x00024EE9
		public bool SendEndOfWriteRequest()
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new EndOfWriteRequestInfo()));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Sends keepalive@openssh.com request.
		/// </summary>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000BE5 RID: 3045 RVA: 0x00026D1F File Offset: 0x00024F1F
		public bool SendKeepAliveRequest()
		{
			this._channelRequestResponse.Reset();
			base.SendMessage(new ChannelRequestMessage(base.RemoteChannelNumber, new KeepAliveRequestInfo()));
			base.WaitOnHandle(this._channelRequestResponse);
			return this._channelRequestSucces;
		}

		/// <summary>
		/// Called when channel request was successful
		/// </summary>
		// Token: 0x06000BE6 RID: 3046 RVA: 0x00026D58 File Offset: 0x00024F58
		protected override void OnSuccess()
		{
			base.OnSuccess();
			this._channelRequestSucces = true;
			EventWaitHandle channelRequestResponse = this._channelRequestResponse;
			if (channelRequestResponse != null)
			{
				channelRequestResponse.Set();
			}
		}

		/// <summary>
		/// Called when channel request failed.
		/// </summary>
		// Token: 0x06000BE7 RID: 3047 RVA: 0x00026D84 File Offset: 0x00024F84
		protected override void OnFailure()
		{
			base.OnFailure();
			this._channelRequestSucces = false;
			EventWaitHandle channelRequestResponse = this._channelRequestResponse;
			if (channelRequestResponse != null)
			{
				channelRequestResponse.Set();
			}
		}

		/// <summary>
		/// Sends the channel open message.
		/// </summary>
		// Token: 0x06000BE8 RID: 3048 RVA: 0x00026DAF File Offset: 0x00024FAF
		protected void SendChannelOpenMessage()
		{
			if (Interlocked.CompareExchange(ref this._sessionSemaphoreObtained, 1, 0) == 0)
			{
				base.SessionSemaphore.Wait();
				base.SendMessage(new ChannelOpenMessage(base.LocalChannelNumber, base.LocalWindowSize, base.LocalPacketSize, new SessionChannelOpenInfo()));
			}
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x06000BE9 RID: 3049 RVA: 0x00026DED File Offset: 0x00024FED
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				if (this._channelOpenResponseWaitHandle != null)
				{
					this._channelOpenResponseWaitHandle.Dispose();
					this._channelOpenResponseWaitHandle = null;
				}
				if (this._channelRequestResponse != null)
				{
					this._channelRequestResponse.Dispose();
					this._channelRequestResponse = null;
				}
			}
		}

		/// <summary>
		/// Releases the session semaphore.
		/// </summary>
		/// <remarks>
		/// When the session semaphore has already been released, or was never obtained by
		/// this instance, then this method does nothing.
		/// </remarks>
		// Token: 0x06000BEA RID: 3050 RVA: 0x00026E2D File Offset: 0x0002502D
		private void ReleaseSemaphore()
		{
			if (Interlocked.CompareExchange(ref this._sessionSemaphoreObtained, 0, 1) == 1)
			{
				base.SessionSemaphore.Release();
			}
		}

		/// <summary>
		/// Counts failed channel open attempts
		/// </summary>
		// Token: 0x04000472 RID: 1138
		private int _failedOpenAttempts;

		/// <summary>
		/// Holds a value indicating whether the session semaphore has been obtained by the current
		/// channel.
		/// </summary>
		/// <value>
		/// <c>0</c> when the session semaphore has not been obtained or has already been released,
		/// and <c>1</c> when the session has been obtained and still needs to be released.
		/// </value>
		// Token: 0x04000473 RID: 1139
		private int _sessionSemaphoreObtained;

		/// <summary>
		/// Wait handle to signal when response was received to open the channel
		/// </summary>
		// Token: 0x04000474 RID: 1140
		private EventWaitHandle _channelOpenResponseWaitHandle = new AutoResetEvent(false);

		// Token: 0x04000475 RID: 1141
		private EventWaitHandle _channelRequestResponse = new ManualResetEvent(false);

		// Token: 0x04000476 RID: 1142
		private bool _channelRequestSucces;
	}
}
