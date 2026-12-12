using System;
using Renci.SshNet.Common;

namespace Renci.SshNet
{
	/// <summary>
	/// Base class for port forwarding functionality.
	/// </summary>
	// Token: 0x02000024 RID: 36
	public abstract class ForwardedPort : IForwardedPort
	{
		/// <summary>
		/// Gets or sets the session.
		/// </summary>
		/// <value>
		/// The session.
		/// </value>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00006F23 File Offset: 0x00005123
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00006F2B File Offset: 0x0000512B
		internal ISession Session { get; set; }

		/// <summary>
		/// The <see cref="E:Renci.SshNet.ForwardedPort.Closing" /> event occurs as the forwarded port is being stopped.
		/// </summary>
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060001CD RID: 461 RVA: 0x00006F34 File Offset: 0x00005134
		// (remove) Token: 0x060001CE RID: 462 RVA: 0x00006F6C File Offset: 0x0000516C
		internal event EventHandler Closing;

		/// <summary>
		/// The <see cref="E:Renci.SshNet.IForwardedPort.Closing" /> event occurs as the forwarded port is being stopped.
		/// </summary>
		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060001CF RID: 463 RVA: 0x00006FA1 File Offset: 0x000051A1
		// (remove) Token: 0x060001D0 RID: 464 RVA: 0x00006FAA File Offset: 0x000051AA
		event EventHandler IForwardedPort.Closing
		{
			add
			{
				this.Closing += value;
			}
			remove
			{
				this.Closing -= value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether port forwarding is started.
		/// </summary>
		/// <value>
		/// <c>true</c> if port forwarding is started; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001D1 RID: 465
		public abstract bool IsStarted { get; }

		/// <summary>
		/// Occurs when an exception is thrown.
		/// </summary>
		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060001D2 RID: 466 RVA: 0x00006FB4 File Offset: 0x000051B4
		// (remove) Token: 0x060001D3 RID: 467 RVA: 0x00006FEC File Offset: 0x000051EC
		public event EventHandler<ExceptionEventArgs> Exception;

		/// <summary>
		/// Occurs when a port forwarding request is received.
		/// </summary>
		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060001D4 RID: 468 RVA: 0x00007024 File Offset: 0x00005224
		// (remove) Token: 0x060001D5 RID: 469 RVA: 0x0000705C File Offset: 0x0000525C
		public event EventHandler<PortForwardEventArgs> RequestReceived;

		/// <summary>
		/// Starts port forwarding.
		/// </summary>
		// Token: 0x060001D6 RID: 470 RVA: 0x00007094 File Offset: 0x00005294
		public virtual void Start()
		{
			this.CheckDisposed();
			if (this.IsStarted)
			{
				throw new InvalidOperationException("Forwarded port is already started.");
			}
			if (this.Session == null)
			{
				throw new InvalidOperationException("Forwarded port is not added to a client.");
			}
			if (!this.Session.IsConnected)
			{
				throw new SshConnectionException("Client not connected.");
			}
			this.Session.ErrorOccured += this.Session_ErrorOccured;
			this.StartPort();
		}

		/// <summary>
		/// Stops port forwarding.
		/// </summary>
		// Token: 0x060001D7 RID: 471 RVA: 0x00007102 File Offset: 0x00005302
		public virtual void Stop()
		{
			this.CheckDisposed();
			if (this.IsStarted)
			{
				this.StopPort(this.Session.ConnectionInfo.Timeout);
			}
		}

		/// <summary>
		/// Starts port forwarding.
		/// </summary>
		// Token: 0x060001D8 RID: 472
		protected abstract void StartPort();

		/// <summary>
		/// Stops port forwarding, and waits for the specified timeout until all pending
		/// requests are processed.
		/// </summary>
		/// <param name="timeout">The maximum amount of time to wait for pending requests to finish processing.</param>
		// Token: 0x060001D9 RID: 473 RVA: 0x00007128 File Offset: 0x00005328
		protected virtual void StopPort(TimeSpan timeout)
		{
			this.RaiseClosing();
			ISession session = this.Session;
			if (session != null)
			{
				session.ErrorOccured -= this.Session_ErrorOccured;
			}
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x060001DA RID: 474 RVA: 0x00007158 File Offset: 0x00005358
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				ISession session = this.Session;
				if (session != null)
				{
					this.StopPort(session.ConnectionInfo.Timeout);
					this.Session = null;
				}
			}
		}

		/// <summary>
		/// Ensures the current instance is not disposed.
		/// </summary>
		/// <exception cref="T:System.ObjectDisposedException">The current instance is disposed.</exception>
		// Token: 0x060001DB RID: 475
		protected abstract void CheckDisposed();

		/// <summary>
		/// Raises <see cref="E:Renci.SshNet.ForwardedPort.Exception" /> event.
		/// </summary>
		/// <param name="exception">The exception.</param>
		// Token: 0x060001DC RID: 476 RVA: 0x0000718C File Offset: 0x0000538C
		protected void RaiseExceptionEvent(Exception exception)
		{
			EventHandler<ExceptionEventArgs> exception2 = this.Exception;
			if (exception2 != null)
			{
				exception2(this, new ExceptionEventArgs(exception));
			}
		}

		/// <summary>
		/// Raises <see cref="E:Renci.SshNet.ForwardedPort.RequestReceived" /> event.
		/// </summary>
		/// <param name="host">Request originator host.</param>
		/// <param name="port">Request originator port.</param>
		// Token: 0x060001DD RID: 477 RVA: 0x000071B0 File Offset: 0x000053B0
		protected void RaiseRequestReceived(string host, uint port)
		{
			EventHandler<PortForwardEventArgs> requestReceived = this.RequestReceived;
			if (requestReceived != null)
			{
				requestReceived(this, new PortForwardEventArgs(host, port));
			}
		}

		/// <summary>
		/// Raises the <see cref="E:Renci.SshNet.IForwardedPort.Closing" /> event.
		/// </summary>
		// Token: 0x060001DE RID: 478 RVA: 0x000071D8 File Offset: 0x000053D8
		private void RaiseClosing()
		{
			EventHandler closing = this.Closing;
			if (closing != null)
			{
				closing(this, EventArgs.Empty);
			}
		}

		/// <summary>
		/// Handles session ErrorOccured event.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:Renci.SshNet.Common.ExceptionEventArgs" /> instance containing the event data.</param>
		// Token: 0x060001DF RID: 479 RVA: 0x00004F48 File Offset: 0x00003148
		private void Session_ErrorOccured(object sender, ExceptionEventArgs e)
		{
			this.RaiseExceptionEvent(e.Exception);
		}
	}
}
