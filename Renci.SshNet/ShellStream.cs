using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Renci.SshNet.Abstractions;
using Renci.SshNet.Channels;
using Renci.SshNet.Common;

namespace Renci.SshNet
{
	/// <summary>
	/// Contains operation for working with SSH Shell.
	/// </summary>
	// Token: 0x0200002C RID: 44
	public class ShellStream : Stream
	{
		/// <summary>
		/// Occurs when data was received.
		/// </summary>
		// Token: 0x14000044 RID: 68
		// (add) Token: 0x0600033A RID: 826 RVA: 0x0000C8BC File Offset: 0x0000AABC
		// (remove) Token: 0x0600033B RID: 827 RVA: 0x0000C8F4 File Offset: 0x0000AAF4
		public event EventHandler<ShellDataEventArgs> DataReceived;

		/// <summary>
		/// Occurs when an error occurred.
		/// </summary>
		// Token: 0x14000045 RID: 69
		// (add) Token: 0x0600033C RID: 828 RVA: 0x0000C92C File Offset: 0x0000AB2C
		// (remove) Token: 0x0600033D RID: 829 RVA: 0x0000C964 File Offset: 0x0000AB64
		public event EventHandler<ExceptionEventArgs> ErrorOccurred;

		/// <summary>
		/// Gets a value that indicates whether data is available on the <see cref="T:Renci.SshNet.ShellStream" /> to be read.
		/// </summary>
		/// <value>
		/// <c>true</c> if data is available to be read; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000C99C File Offset: 0x0000AB9C
		public bool DataAvailable
		{
			get
			{
				Queue<byte> incoming = this._incoming;
				bool flag2;
				lock (incoming)
				{
					flag2 = this._incoming.Count > 0;
				}
				return flag2;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000C9E8 File Offset: 0x0000ABE8
		internal ShellStream(ISession session, string terminalName, uint columns, uint rows, uint width, uint height, IDictionary<TerminalModes, uint> terminalModeValues)
		{
			this._encoding = session.ConnectionInfo.Encoding;
			this._session = session;
			this._incoming = new Queue<byte>();
			this._outgoing = new Queue<byte>();
			this._channel = this._session.CreateChannelSession();
			this._channel.DataReceived += this.Channel_DataReceived;
			this._channel.Closed += this.Channel_Closed;
			this._session.Disconnected += this.Session_Disconnected;
			this._session.ErrorOccured += this.Session_ErrorOccured;
			this._channel.Open();
			this._channel.SendPseudoTerminalRequest(terminalName, columns, rows, width, height, terminalModeValues);
			this._channel.SendShellRequest();
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports reading.
		/// </summary>
		/// <returns>
		/// <c>true</c> if the stream supports reading; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000CACF File Offset: 0x0000ACCF
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports seeking.
		/// </summary>
		/// <returns>
		/// <c>true</c> if the stream supports seeking; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000CAD2 File Offset: 0x0000ACD2
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports writing.
		/// </summary>
		/// <returns>
		/// <c>true</c> if the stream supports writing; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000CACF File Offset: 0x0000ACCF
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Clears all buffers for this stream and causes any buffered data to be written to the underlying device.
		/// </summary>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06000343 RID: 835 RVA: 0x0000CAD5 File Offset: 0x0000ACD5
		public override void Flush()
		{
			if (this._channel == null)
			{
				throw new ObjectDisposedException("ShellStream");
			}
			this._channel.SendData(this._outgoing.ToArray());
			this._outgoing.Clear();
		}

		/// <summary>
		/// Gets the length in bytes of the stream.
		/// </summary>
		/// <returns>A long value representing the length of the stream in bytes.</returns>
		/// <exception cref="T:System.NotSupportedException">A class derived from Stream does not support seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0000CB0C File Offset: 0x0000AD0C
		public override long Length
		{
			get
			{
				Queue<byte> incoming = this._incoming;
				long num;
				lock (incoming)
				{
					num = (long)this._incoming.Count;
				}
				return num;
			}
		}

		/// <summary>
		/// Gets or sets the position within the current stream.
		/// </summary>
		/// <returns>
		/// The current position within the stream.
		/// </returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000CB54 File Offset: 0x0000AD54
		// (set) Token: 0x06000346 RID: 838 RVA: 0x0000CB58 File Offset: 0x0000AD58
		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read.
		/// </summary>
		/// <param name="buffer">An array of bytes. When this method returns, the buffer contains the specified byte array with the values between <paramref name="offset" /> and (<paramref name="offset" /> + <paramref name="count" /> - 1) replaced by the bytes read from the current source.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin storing the data read from the current stream.</param>
		/// <param name="count">The maximum number of bytes to be read from the current stream.</param>
		/// <returns>
		/// The total number of bytes read into the buffer. This can be less than the number of bytes requested if that many bytes are not currently available, or zero (0) if the end of the stream has been reached.
		/// </returns>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length. </exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>   
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>   
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x06000347 RID: 839 RVA: 0x0000CB60 File Offset: 0x0000AD60
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			Queue<byte> incoming = this._incoming;
			lock (incoming)
			{
				while (num < count && this._incoming.Count > 0)
				{
					buffer[offset + num] = this._incoming.Dequeue();
					num++;
				}
			}
			return num;
		}

		/// <summary>
		/// This method is not supported.
		/// </summary>
		/// <param name="offset">A byte offset relative to the <paramref name="origin" /> parameter.</param>
		/// <param name="origin">A value of type <see cref="T:System.IO.SeekOrigin" /> indicating the reference point used to obtain the new position.</param>
		/// <returns>
		/// The new position within the current stream.
		/// </returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking, such as if the stream is constructed from a pipe or console output.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x06000348 RID: 840 RVA: 0x0000CB58 File Offset: 0x0000AD58
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// This method is not supported.
		/// </summary>
		/// <param name="value">The desired length of the current stream in bytes.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support both writing and seeking, such as if the stream is constructed from a pipe or console output.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x06000349 RID: 841 RVA: 0x0000CB58 File Offset: 0x0000AD58
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written.
		/// </summary>
		/// <param name="buffer">An array of bytes. This method copies <paramref name="count" /> bytes from <paramref name="buffer" /> to the current stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The number of bytes to be written to the current stream.</param>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is greater than the buffer length.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x0600034A RID: 842 RVA: 0x0000CBC8 File Offset: 0x0000ADC8
		public override void Write(byte[] buffer, int offset, int count)
		{
			foreach (byte b in buffer.Take(offset, count))
			{
				if (this._outgoing.Count < 1024)
				{
					this._outgoing.Enqueue(b);
				}
				else
				{
					this.Flush();
				}
			}
		}

		/// <summary>
		/// Expects the specified expression and performs action when one is found.
		/// </summary>
		/// <param name="expectActions">The expected expressions and actions to perform.</param>
		// Token: 0x0600034B RID: 843 RVA: 0x0000CC16 File Offset: 0x0000AE16
		public void Expect(params ExpectAction[] expectActions)
		{
			this.Expect(TimeSpan.Zero, expectActions);
		}

		/// <summary>
		/// Expects the specified expression and performs action when one is found.
		/// </summary>
		/// <param name="timeout">Time to wait for input.</param>
		/// <param name="expectActions">The expected expressions and actions to perform, if the specified time elapsed and expected condition have not met, that method will exit without executing any action.</param>
		// Token: 0x0600034C RID: 844 RVA: 0x0000CC24 File Offset: 0x0000AE24
		public void Expect(TimeSpan timeout, params ExpectAction[] expectActions)
		{
			bool flag = false;
			string text = string.Empty;
			for (;;)
			{
				Queue<byte> incoming = this._incoming;
				lock (incoming)
				{
					if (this._incoming.Count > 0)
					{
						text = this._encoding.GetString(this._incoming.ToArray(), 0, this._incoming.Count);
					}
					if (text.Length > 0)
					{
						foreach (ExpectAction expectAction in expectActions)
						{
							Match match = expectAction.Expect.Match(text);
							if (match.Success)
							{
								string text2 = text.Substring(0, match.Index + match.Length);
								int num = 0;
								while (num < match.Index + match.Length && this._incoming.Count > 0)
								{
									this._incoming.Dequeue();
									num++;
								}
								expectAction.Action(text2);
								flag = true;
							}
						}
					}
				}
				if (!flag)
				{
					if (timeout.Ticks > 0L)
					{
						if (!this._dataReceived.WaitOne(timeout))
						{
							break;
						}
					}
					else
					{
						this._dataReceived.WaitOne();
					}
				}
				if (flag)
				{
					return;
				}
			}
		}

		/// <summary>
		/// Begins the expect.
		/// </summary>
		/// <param name="expectActions">The expect actions.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		// Token: 0x0600034D RID: 845 RVA: 0x0000CD70 File Offset: 0x0000AF70
		public IAsyncResult BeginExpect(params ExpectAction[] expectActions)
		{
			return this.BeginExpect(TimeSpan.Zero, null, null, expectActions);
		}

		/// <summary>
		/// Begins the expect.
		/// </summary>
		/// <param name="callback">The callback.</param>
		/// <param name="expectActions">The expect actions.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		// Token: 0x0600034E RID: 846 RVA: 0x0000CD80 File Offset: 0x0000AF80
		public IAsyncResult BeginExpect(AsyncCallback callback, params ExpectAction[] expectActions)
		{
			return this.BeginExpect(TimeSpan.Zero, callback, null, expectActions);
		}

		/// <summary>
		/// Begins the expect.
		/// </summary>
		/// <param name="callback">The callback.</param>
		/// <param name="state">The state.</param>
		/// <param name="expectActions">The expect actions.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		// Token: 0x0600034F RID: 847 RVA: 0x0000CD90 File Offset: 0x0000AF90
		public IAsyncResult BeginExpect(AsyncCallback callback, object state, params ExpectAction[] expectActions)
		{
			return this.BeginExpect(TimeSpan.Zero, callback, state, expectActions);
		}

		/// <summary>
		/// Begins the expect.
		/// </summary>
		/// <param name="timeout">The timeout.</param>
		/// <param name="callback">The callback.</param>
		/// <param name="state">The state.</param>
		/// <param name="expectActions">The expect actions.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		// Token: 0x06000350 RID: 848 RVA: 0x0000CDA0 File Offset: 0x0000AFA0
		public IAsyncResult BeginExpect(TimeSpan timeout, AsyncCallback callback, object state, params ExpectAction[] expectActions)
		{
			string text = string.Empty;
			ExpectAsyncResult asyncResult = new ExpectAsyncResult(callback, state);
			ThreadAbstraction.ExecuteThread(delegate
			{
				string text3 = null;
				try
				{
					for (;;)
					{
						Queue<byte> incoming = this._incoming;
						lock (incoming)
						{
							if (this._incoming.Count > 0)
							{
								text = this._encoding.GetString(this._incoming.ToArray(), 0, this._incoming.Count);
							}
							if (text.Length > 0)
							{
								foreach (ExpectAction expectAction in expectActions)
								{
									Match match = expectAction.Expect.Match(text);
									if (match.Success)
									{
										string text2 = text.Substring(0, match.Index + match.Length);
										int num = 0;
										while (num < match.Index + match.Length && this._incoming.Count > 0)
										{
											this._incoming.Dequeue();
											num++;
										}
										expectAction.Action(text2);
										if (callback != null)
										{
											callback(asyncResult);
										}
										text3 = text2;
									}
								}
							}
						}
						if (text3 != null)
						{
							goto IL_01AB;
						}
						if (timeout.Ticks > 0L)
						{
							if (!this._dataReceived.WaitOne(timeout))
							{
								break;
							}
						}
						else
						{
							this._dataReceived.WaitOne();
						}
					}
					if (callback != null)
					{
						callback(asyncResult);
					}
					IL_01AB:
					asyncResult.SetAsCompleted(text3, true);
				}
				catch (Exception ex)
				{
					asyncResult.SetAsCompleted(ex, true);
				}
			});
			return asyncResult;
		}

		/// <summary>
		/// Ends the execute.
		/// </summary>
		/// <param name="asyncResult">The async result.</param>
		/// <exception cref="T:System.ArgumentException">Either the IAsyncResult object did not come from the corresponding async method on this type, or EndExecute was called multiple times with the same IAsyncResult.</exception>
		// Token: 0x06000351 RID: 849 RVA: 0x0000CE04 File Offset: 0x0000B004
		public string EndExpect(IAsyncResult asyncResult)
		{
			ExpectAsyncResult expectAsyncResult = asyncResult as ExpectAsyncResult;
			if (expectAsyncResult == null || expectAsyncResult.EndInvokeCalled)
			{
				throw new ArgumentException("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndExecute was called multiple times with the same IAsyncResult.");
			}
			return expectAsyncResult.EndInvoke();
		}

		/// <summary>
		/// Expects the expression specified by text.
		/// </summary>
		/// <param name="text">The text to expect.</param>
		/// <returns>
		/// Text available in the shell that ends with expected text.
		/// </returns>
		// Token: 0x06000352 RID: 850 RVA: 0x0000CE34 File Offset: 0x0000B034
		public string Expect(string text)
		{
			return this.Expect(new Regex(Regex.Escape(text)), Session.InfiniteTimeSpan);
		}

		/// <summary>
		/// Expects the expression specified by text.
		/// </summary>
		/// <param name="text">The text to expect.</param>
		/// <param name="timeout">Time to wait for input.</param>
		/// <returns>
		/// The text available in the shell that ends with expected text, or <c>null</c> if the specified time has elapsed.
		/// </returns>
		// Token: 0x06000353 RID: 851 RVA: 0x0000CE4C File Offset: 0x0000B04C
		public string Expect(string text, TimeSpan timeout)
		{
			return this.Expect(new Regex(Regex.Escape(text)), timeout);
		}

		/// <summary>
		/// Expects the expression specified by regular expression.
		/// </summary>
		/// <param name="regex">The regular expression to expect.</param>
		/// <returns>
		/// The text available in the shell that contains all the text that ends with expected expression.
		/// </returns>
		// Token: 0x06000354 RID: 852 RVA: 0x0000CE60 File Offset: 0x0000B060
		public string Expect(Regex regex)
		{
			return this.Expect(regex, TimeSpan.Zero);
		}

		/// <summary>
		/// Expects the expression specified by regular expression.
		/// </summary>
		/// <param name="regex">The regular expression to expect.</param>
		/// <param name="timeout">Time to wait for input.</param>
		/// <returns>
		/// The text available in the shell that contains all the text that ends with expected expression,
		/// or <c>null</c> if the specified time has elapsed.
		/// </returns>
		// Token: 0x06000355 RID: 853 RVA: 0x0000CE70 File Offset: 0x0000B070
		public string Expect(Regex regex, TimeSpan timeout)
		{
			string text = string.Empty;
			for (;;)
			{
				Queue<byte> incoming = this._incoming;
				lock (incoming)
				{
					if (this._incoming.Count > 0)
					{
						text = this._encoding.GetString(this._incoming.ToArray(), 0, this._incoming.Count);
					}
					Match match = regex.Match(text);
					if (match.Success)
					{
						int num = 0;
						while (num < match.Index + match.Length && this._incoming.Count > 0)
						{
							this._incoming.Dequeue();
							num++;
						}
						return text;
					}
				}
				if (timeout.Ticks > 0L)
				{
					if (!this._dataReceived.WaitOne(timeout))
					{
						break;
					}
				}
				else
				{
					this._dataReceived.WaitOne();
				}
			}
			return null;
		}

		/// <summary>
		/// Reads the line from the shell. If line is not available it will block the execution and will wait for new line.
		/// </summary>
		/// <returns>
		/// The line read from the shell.
		/// </returns>
		// Token: 0x06000356 RID: 854 RVA: 0x0000CF5C File Offset: 0x0000B15C
		public string ReadLine()
		{
			return this.ReadLine(TimeSpan.Zero);
		}

		/// <summary>
		/// Reads a line from the shell. If line is not available it will block the execution and will wait for new line.
		/// </summary>
		/// <param name="timeout">Time to wait for input.</param>
		/// <returns>
		/// The line read from the shell, or <c>null</c> when no input is received for the specified timeout.
		/// </returns>
		// Token: 0x06000357 RID: 855 RVA: 0x0000CF6C File Offset: 0x0000B16C
		public string ReadLine(TimeSpan timeout)
		{
			string text = string.Empty;
			for (;;)
			{
				Queue<byte> incoming = this._incoming;
				lock (incoming)
				{
					if (this._incoming.Count > 0)
					{
						text = this._encoding.GetString(this._incoming.ToArray(), 0, this._incoming.Count);
					}
					int num = text.IndexOf("\r\n", StringComparison.Ordinal);
					if (num >= 0)
					{
						text = text.Substring(0, num);
						int byteCount = this._encoding.GetByteCount(text + "\r\n");
						for (int i = 0; i < byteCount; i++)
						{
							this._incoming.Dequeue();
						}
						return text;
					}
				}
				if (timeout.Ticks > 0L)
				{
					if (!this._dataReceived.WaitOne(timeout))
					{
						break;
					}
				}
				else
				{
					this._dataReceived.WaitOne();
				}
			}
			return null;
		}

		/// <summary>
		/// Reads text available in the shell.
		/// </summary>
		/// <returns>
		/// The text available in the shell.
		/// </returns>
		// Token: 0x06000358 RID: 856 RVA: 0x0000D060 File Offset: 0x0000B260
		public string Read()
		{
			Queue<byte> incoming = this._incoming;
			string @string;
			lock (incoming)
			{
				@string = this._encoding.GetString(this._incoming.ToArray(), 0, this._incoming.Count);
				this._incoming.Clear();
			}
			return @string;
		}

		/// <summary>
		/// Writes the specified text to the shell.
		/// </summary>
		/// <param name="text">The text to be written to the shell.</param>
		/// <remarks>
		/// If <paramref name="text" /> is <c>null</c>, nothing is written.
		/// </remarks>
		// Token: 0x06000359 RID: 857 RVA: 0x0000D0CC File Offset: 0x0000B2CC
		public void Write(string text)
		{
			if (text == null)
			{
				return;
			}
			if (this._channel == null)
			{
				throw new ObjectDisposedException("ShellStream");
			}
			byte[] bytes = this._encoding.GetBytes(text);
			this._channel.SendData(bytes);
		}

		/// <summary>
		/// Writes the line to the shell.
		/// </summary>
		/// <param name="line">The line to be written to the shell.</param>
		/// <remarks>
		/// If <paramref name="line" /> is <c>null</c>, only the line terminator is written.
		/// </remarks>
		// Token: 0x0600035A RID: 858 RVA: 0x0000D10C File Offset: 0x0000B30C
		public void WriteLine(string line)
		{
			string text = string.Format("{0}{1}", line, "\r");
			this.Write(text);
		}

		/// <summary>
		/// Releases the unmanaged resources used by the <see cref="T:System.IO.Stream" /> and optionally releases the managed resources.
		/// </summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x0600035B RID: 859 RVA: 0x0000D134 File Offset: 0x0000B334
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (this._isDisposed)
			{
				return;
			}
			if (disposing)
			{
				this.UnsubscribeFromSessionEvents(this._session);
				if (this._channel != null)
				{
					this._channel.DataReceived -= this.Channel_DataReceived;
					this._channel.Closed -= this.Channel_Closed;
					this._channel.Dispose();
					this._channel = null;
				}
				if (this._dataReceived != null)
				{
					this._dataReceived.Dispose();
					this._dataReceived = null;
				}
				this._isDisposed = true;
				return;
			}
			this.UnsubscribeFromSessionEvents(this._session);
		}

		/// <summary>
		/// Unsubscribes the current <see cref="T:Renci.SshNet.ShellStream" /> from session events.
		/// </summary>
		/// <param name="session">The session.</param>
		/// <remarks>
		/// Does nothing when <paramref name="session" /> is <c>null</c>.
		/// </remarks>
		// Token: 0x0600035C RID: 860 RVA: 0x0000D1D6 File Offset: 0x0000B3D6
		private void UnsubscribeFromSessionEvents(ISession session)
		{
			if (session == null)
			{
				return;
			}
			session.Disconnected -= this.Session_Disconnected;
			session.ErrorOccured -= this.Session_ErrorOccured;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000D200 File Offset: 0x0000B400
		private void Session_ErrorOccured(object sender, ExceptionEventArgs e)
		{
			this.OnRaiseError(e);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000D209 File Offset: 0x0000B409
		private void Session_Disconnected(object sender, EventArgs e)
		{
			if (this._channel != null)
			{
				this._channel.Close();
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000D21E File Offset: 0x0000B41E
		private void Channel_Closed(object sender, ChannelEventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000D228 File Offset: 0x0000B428
		private void Channel_DataReceived(object sender, ChannelDataEventArgs e)
		{
			Queue<byte> incoming = this._incoming;
			lock (incoming)
			{
				foreach (byte b in e.Data)
				{
					this._incoming.Enqueue(b);
				}
			}
			if (this._dataReceived != null)
			{
				this._dataReceived.Set();
			}
			this.OnDataReceived(e.Data);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000D2AC File Offset: 0x0000B4AC
		private void OnRaiseError(ExceptionEventArgs e)
		{
			EventHandler<ExceptionEventArgs> errorOccurred = this.ErrorOccurred;
			if (errorOccurred != null)
			{
				errorOccurred(this, e);
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000D2CC File Offset: 0x0000B4CC
		private void OnDataReceived(byte[] data)
		{
			EventHandler<ShellDataEventArgs> dataReceived = this.DataReceived;
			if (dataReceived != null)
			{
				dataReceived(this, new ShellDataEventArgs(data));
			}
		}

		// Token: 0x040000F5 RID: 245
		private const string CrLf = "\r\n";

		// Token: 0x040000F6 RID: 246
		private const int BufferSize = 1024;

		// Token: 0x040000F7 RID: 247
		private readonly ISession _session;

		// Token: 0x040000F8 RID: 248
		private readonly Encoding _encoding;

		// Token: 0x040000F9 RID: 249
		private readonly Queue<byte> _incoming;

		// Token: 0x040000FA RID: 250
		private readonly Queue<byte> _outgoing;

		// Token: 0x040000FB RID: 251
		private IChannelSession _channel;

		// Token: 0x040000FC RID: 252
		private AutoResetEvent _dataReceived = new AutoResetEvent(false);

		// Token: 0x040000FD RID: 253
		private bool _isDisposed;
	}
}
