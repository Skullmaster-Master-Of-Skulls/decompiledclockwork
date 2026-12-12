using System;

namespace Renci.SshNet
{
	/// <summary>
	/// Provides data for message events.
	/// </summary>
	/// <typeparam name="T">Message type</typeparam>
	// Token: 0x02000026 RID: 38
	public class MessageEventArgs<T> : EventArgs
	{
		/// <summary>
		/// Gets the message.
		/// </summary>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00007780 File Offset: 0x00005980
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00007788 File Offset: 0x00005988
		public T Message { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.MessageEventArgs`1" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="message" /> is <c>null</c>.</exception>
		// Token: 0x060001FC RID: 508 RVA: 0x00007791 File Offset: 0x00005991
		public MessageEventArgs(T message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			this.Message = message;
		}
	}
}
