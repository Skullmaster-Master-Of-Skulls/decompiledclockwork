using System;
using System.Collections;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// Implementation of Stack for the <see cref="T:log4net.ThreadContext" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Implementation of Stack for the <see cref="T:log4net.ThreadContext" />
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000119 RID: 281
	public sealed class ThreadContextStack : IFixingRequired
	{
		/// <summary>
		/// Internal constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.ThreadContextStack" /> class. 
		/// </para>
		/// </remarks>
		// Token: 0x06000846 RID: 2118 RVA: 0x000199FE File Offset: 0x00017BFE
		internal ThreadContextStack()
		{
		}

		/// <summary>
		/// The number of messages in the stack
		/// </summary>
		/// <value>
		/// The current number of messages in the stack
		/// </value>
		/// <remarks>
		/// <para>
		/// The current number of messages in the stack. That is
		/// the number of times <see cref="M:log4net.Util.ThreadContextStack.Push(System.String)" /> has been called
		/// minus the number of times <see cref="M:log4net.Util.ThreadContextStack.Pop" /> has been called.
		/// </para>
		/// </remarks>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x00019A11 File Offset: 0x00017C11
		public int Count
		{
			get
			{
				return this.m_stack.Count;
			}
		}

		/// <summary>
		/// Clears all the contextual information held in this stack.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Clears all the contextual information held in this stack.
		/// Only call this if you think that this tread is being reused after
		/// a previous call execution which may not have completed correctly.
		/// You do not need to use this method if you always guarantee to call
		/// the <see cref="M:System.IDisposable.Dispose" /> method of the <see cref="T:System.IDisposable" />
		/// returned from <see cref="M:log4net.Util.ThreadContextStack.Push(System.String)" /> even in exceptional circumstances,
		/// for example by using the <c>using(log4net.ThreadContext.Stacks["NDC"].Push("Stack_Message"))</c> 
		/// syntax.
		/// </para>
		/// </remarks>
		// Token: 0x06000848 RID: 2120 RVA: 0x00019A1E File Offset: 0x00017C1E
		public void Clear()
		{
			this.m_stack.Clear();
		}

		/// <summary>
		/// Removes the top context from this stack.
		/// </summary>
		/// <returns>The message in the context that was removed from the top of this stack.</returns>
		/// <remarks>
		/// <para>
		/// Remove the top context from this stack, and return
		/// it to the caller. If this stack is empty then an
		/// empty string (not <see langword="null" />) is returned.
		/// </para>
		/// </remarks>
		// Token: 0x06000849 RID: 2121 RVA: 0x00019A2C File Offset: 0x00017C2C
		public string Pop()
		{
			Stack stack = this.m_stack;
			if (stack.Count > 0)
			{
				return ((ThreadContextStack.StackFrame)stack.Pop()).Message;
			}
			return "";
		}

		/// <summary>
		/// Pushes a new context message into this stack.
		/// </summary>
		/// <param name="message">The new context message.</param>
		/// <returns>
		/// An <see cref="T:System.IDisposable" /> that can be used to clean up the context stack.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Pushes a new context onto this stack. An <see cref="T:System.IDisposable" />
		/// is returned that can be used to clean up this stack. This
		/// can be easily combined with the <c>using</c> keyword to scope the
		/// context.
		/// </para>
		/// </remarks>
		/// <example>Simple example of using the <c>Push</c> method with the <c>using</c> keyword.
		/// <code lang="C#">
		/// using(log4net.ThreadContext.Stacks["NDC"].Push("Stack_Message"))
		/// {
		/// 	log.Warn("This should have an ThreadContext Stack message");
		/// }
		/// </code>
		/// </example>
		// Token: 0x0600084A RID: 2122 RVA: 0x00019A60 File Offset: 0x00017C60
		public IDisposable Push(string message)
		{
			Stack stack = this.m_stack;
			stack.Push(new ThreadContextStack.StackFrame(message, (stack.Count > 0) ? ((ThreadContextStack.StackFrame)stack.Peek()) : null));
			return new ThreadContextStack.AutoPopStackFrame(stack, stack.Count - 1);
		}

		/// <summary>
		/// Gets the current context information for this stack.
		/// </summary>
		/// <returns>The current context information.</returns>
		// Token: 0x0600084B RID: 2123 RVA: 0x00019AAC File Offset: 0x00017CAC
		internal string GetFullMessage()
		{
			Stack stack = this.m_stack;
			if (stack.Count > 0)
			{
				return ((ThreadContextStack.StackFrame)stack.Peek()).FullMessage;
			}
			return null;
		}

		/// <summary>
		/// Gets and sets the internal stack used by this <see cref="T:log4net.Util.ThreadContextStack" />
		/// </summary>
		/// <value>The internal storage stack</value>
		/// <remarks>
		/// <para>
		/// This property is provided only to support backward compatability 
		/// of the <see cref="T:log4net.NDC" />. Tytpically the internal stack should not
		/// be modified.
		/// </para>
		/// </remarks>
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00019ADB File Offset: 0x00017CDB
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x00019AE3 File Offset: 0x00017CE3
		internal Stack InternalStack
		{
			get
			{
				return this.m_stack;
			}
			set
			{
				this.m_stack = value;
			}
		}

		/// <summary>
		/// Gets the current context information for this stack.
		/// </summary>
		/// <returns>Gets the current context information</returns>
		/// <remarks>
		/// <para>
		/// Gets the current context information for this stack.
		/// </para>
		/// </remarks>
		// Token: 0x0600084E RID: 2126 RVA: 0x00019AEC File Offset: 0x00017CEC
		public override string ToString()
		{
			return this.GetFullMessage();
		}

		/// <summary>
		/// Get a portable version of this object
		/// </summary>
		/// <returns>the portable instance of this object</returns>
		/// <remarks>
		/// <para>
		/// Get a cross thread portable version of this object
		/// </para>
		/// </remarks>
		// Token: 0x0600084F RID: 2127 RVA: 0x00019AF4 File Offset: 0x00017CF4
		object IFixingRequired.GetFixedObject()
		{
			return this.GetFullMessage();
		}

		/// <summary>
		/// The stack store.
		/// </summary>
		// Token: 0x040002FF RID: 767
		private Stack m_stack = new Stack();

		/// <summary>
		/// Inner class used to represent a single context frame in the stack.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Inner class used to represent a single context frame in the stack.
		/// </para>
		/// </remarks>
		// Token: 0x0200011A RID: 282
		private sealed class StackFrame
		{
			/// <summary>
			/// Constructor
			/// </summary>
			/// <param name="message">The message for this context.</param>
			/// <param name="parent">The parent context in the chain.</param>
			/// <remarks>
			/// <para>
			/// Initializes a new instance of the <see cref="T:log4net.Util.ThreadContextStack.StackFrame" /> class
			/// with the specified message and parent context.
			/// </para>
			/// </remarks>
			// Token: 0x06000850 RID: 2128 RVA: 0x00019AFC File Offset: 0x00017CFC
			internal StackFrame(string message, ThreadContextStack.StackFrame parent)
			{
				this.m_message = message;
				this.m_parent = parent;
				if (parent == null)
				{
					this.m_fullMessage = message;
				}
			}

			/// <summary>
			/// Get the message.
			/// </summary>
			/// <value>The message.</value>
			/// <remarks>
			/// <para>
			/// Get the message.
			/// </para>
			/// </remarks>
			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x06000851 RID: 2129 RVA: 0x00019B1C File Offset: 0x00017D1C
			internal string Message
			{
				get
				{
					return this.m_message;
				}
			}

			/// <summary>
			/// Gets the full text of the context down to the root level.
			/// </summary>
			/// <value>
			/// The full text of the context down to the root level.
			/// </value>
			/// <remarks>
			/// <para>
			/// Gets the full text of the context down to the root level.
			/// </para>
			/// </remarks>
			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x06000852 RID: 2130 RVA: 0x00019B24 File Offset: 0x00017D24
			internal string FullMessage
			{
				get
				{
					if (this.m_fullMessage == null && this.m_parent != null)
					{
						this.m_fullMessage = this.m_parent.FullMessage + " " + this.m_message;
					}
					return this.m_fullMessage;
				}
			}

			// Token: 0x04000300 RID: 768
			private readonly string m_message;

			// Token: 0x04000301 RID: 769
			private readonly ThreadContextStack.StackFrame m_parent;

			// Token: 0x04000302 RID: 770
			private string m_fullMessage;
		}

		/// <summary>
		/// Struct returned from the <see cref="M:log4net.Util.ThreadContextStack.Push(System.String)" /> method.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This struct implements the <see cref="T:System.IDisposable" /> and is designed to be used
		/// with the <see langword="using" /> pattern to remove the stack frame at the end of the scope.
		/// </para>
		/// </remarks>
		// Token: 0x0200011B RID: 283
		private struct AutoPopStackFrame : IDisposable
		{
			/// <summary>
			/// Constructor
			/// </summary>
			/// <param name="frameStack">The internal stack used by the ThreadContextStack.</param>
			/// <param name="frameDepth">The depth to return the stack to when this object is disposed.</param>
			/// <remarks>
			/// <para>
			/// Initializes a new instance of the <see cref="T:log4net.Util.ThreadContextStack.AutoPopStackFrame" /> class with
			/// the specified stack and return depth.
			/// </para>
			/// </remarks>
			// Token: 0x06000853 RID: 2131 RVA: 0x00019B5D File Offset: 0x00017D5D
			internal AutoPopStackFrame(Stack frameStack, int frameDepth)
			{
				this.m_frameStack = frameStack;
				this.m_frameDepth = frameDepth;
			}

			/// <summary>
			/// Returns the stack to the correct depth.
			/// </summary>
			/// <remarks>
			/// <para>
			/// Returns the stack to the correct depth.
			/// </para>
			/// </remarks>
			// Token: 0x06000854 RID: 2132 RVA: 0x00019B6D File Offset: 0x00017D6D
			public void Dispose()
			{
				if (this.m_frameDepth >= 0 && this.m_frameStack != null)
				{
					while (this.m_frameStack.Count > this.m_frameDepth)
					{
						this.m_frameStack.Pop();
					}
				}
			}

			/// <summary>
			/// The ThreadContextStack internal stack
			/// </summary>
			// Token: 0x04000303 RID: 771
			private Stack m_frameStack;

			/// <summary>
			/// The depth to trim the stack to when this instance is disposed
			/// </summary>
			// Token: 0x04000304 RID: 772
			private int m_frameDepth;
		}
	}
}
