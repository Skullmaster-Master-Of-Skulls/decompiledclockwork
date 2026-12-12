using System;
using System.Collections.Generic;
using Renci.SshNet.Common;

namespace Renci.SshNet.Channels
{
	/// <summary>
	/// Session SSH channel.
	/// </summary>
	// Token: 0x0200010C RID: 268
	internal interface IChannelSession : IChannel, IDisposable
	{
		/// <summary>
		/// Opens the channel.
		/// </summary>
		// Token: 0x06000B60 RID: 2912
		void Open();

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
		// Token: 0x06000B61 RID: 2913
		bool SendPseudoTerminalRequest(string environmentVariable, uint columns, uint rows, uint width, uint height, IDictionary<TerminalModes, uint> terminalModeValues);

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
		// Token: 0x06000B62 RID: 2914
		bool SendX11ForwardingRequest(bool isSingleConnection, string protocol, byte[] cookie, uint screenNumber);

		/// <summary>
		/// Sends the environment variable request.
		/// </summary>
		/// <param name="variableName">Name of the variable.</param>
		/// <param name="variableValue">The variable value.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B63 RID: 2915
		bool SendEnvironmentVariableRequest(string variableName, string variableValue);

		/// <summary>
		/// Sends the shell request.
		/// </summary>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B64 RID: 2916
		bool SendShellRequest();

		/// <summary>
		/// Sends the exec request.
		/// </summary>
		/// <param name="command">The command.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B65 RID: 2917
		bool SendExecRequest(string command);

		/// <summary>
		/// Sends the exec request.
		/// </summary>
		/// <param name="breakLength">Length of the break.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B66 RID: 2918
		bool SendBreakRequest(uint breakLength);

		/// <summary>
		/// Sends the subsystem request.
		/// </summary>
		/// <param name="subsystem">The subsystem.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B67 RID: 2919
		bool SendSubsystemRequest(string subsystem);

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
		// Token: 0x06000B68 RID: 2920
		bool SendWindowChangeRequest(uint columns, uint rows, uint width, uint height);

		/// <summary>
		/// Sends the local flow request.
		/// </summary>
		/// <param name="clientCanDo">if set to <c>true</c> [client can do].</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B69 RID: 2921
		bool SendLocalFlowRequest(bool clientCanDo);

		/// <summary>
		/// Sends the signal request.
		/// </summary>
		/// <param name="signalName">Name of the signal.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B6A RID: 2922
		bool SendSignalRequest(string signalName);

		/// <summary>
		/// Sends the exit status request.
		/// </summary>
		/// <param name="exitStatus">The exit status.</param>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B6B RID: 2923
		bool SendExitStatusRequest(uint exitStatus);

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
		// Token: 0x06000B6C RID: 2924
		bool SendExitSignalRequest(string signalName, bool coreDumped, string errorMessage, string language);

		/// <summary>
		/// Sends eow@openssh.com request.
		/// </summary>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B6D RID: 2925
		bool SendEndOfWriteRequest();

		/// <summary>
		/// Sends keepalive@openssh.com request.
		/// </summary>
		/// <returns>
		/// <c>true</c> if request was successful; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x06000B6E RID: 2926
		bool SendKeepAliveRequest();
	}
}
