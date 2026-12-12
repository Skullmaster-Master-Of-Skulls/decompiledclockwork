using System;
using System.Collections;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// Implementation of Stack for the <see cref="T:log4net.LogicalThreadContext" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Implementation of Stack for the <see cref="T:log4net.LogicalThreadContext" />
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000FF RID: 255
	public sealed class LogicalThreadContextStack : IFixingRequired
	{
		/// <summary>
		/// Internal constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.LogicalThreadContextStack" /> class. 
		/// </para>
		/// </remarks>
		// Token: 0x06000757 RID: 1879 RVA: 0x00017327 File Offset: 0x00015527
		internal LogicalThreadContextStack(string propertyKey, TwoArgAction<string, LogicalThreadContextStack> registerNew)
		{
			this.m_propertyKey = propertyKey;
			this.m_registerNew = registerNew;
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
		/// the number of times <see cref="M:log4net.Util.LogicalThreadContextStack.Push(System.String)" /> has been called
		/// minus the number of times <see cref="M:log4net.Util.LogicalThreadContextStack.Pop" /> has been called.
		/// </para>
		/// </remarks>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00017348 File Offset: 0x00015548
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
		/// Only call this if you think that this thread is being reused after
		/// a previous call execution which may not have completed correctly.
		/// You do not need to use this method if you always guarantee to call
		/// the <see cref="M:System.IDisposable.Dispose" /> method of the <see cref="T:System.IDisposable" />
		/// returned from <see cref="M:log4net.Util.LogicalThreadContextStack.Push(System.String)" /> even in exceptional circumstances,
		/// for example by using the <c>using(log4net.LogicalThreadContext.Stacks["NDC"].Push("Stack_Message"))</c> 
		/// syntax.
		/// </para>
		/// </remarks>
		// Token: 0x06000759 RID: 1881 RVA: 0x00017355 File Offset: 0x00015555
		public void Clear()
		{
			this.m_registerNew(this.m_propertyKey, new LogicalThreadContextStack(this.m_propertyKey, this.m_registerNew));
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
		// Token: 0x0600075A RID: 1882 RVA: 0x0001737C File Offset: 0x0001557C
		public string Pop()
		{
			Stack stack = new Stack(new Stack(this.m_stack));
			string text = "";
			if (stack.Count > 0)
			{
				text = ((LogicalThreadContextStack.StackFrame)stack.Pop()).Message;
			}
			LogicalThreadContextStack logicalThreadContextStack = new LogicalThreadContextStack(this.m_propertyKey, this.m_registerNew);
			logicalThreadContextStack.m_stack = stack;
			this.m_registerNew(this.m_propertyKey, logicalThreadContextStack);
			return text;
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
		/// using(log4net.LogicalThreadContext.Stacks["NDC"].Push("Stack_Message"))
		/// {
		/// 	log.Warn("This should have an ThreadContext Stack message");
		/// }
		/// </code>
		/// </example>
		// Token: 0x0600075B RID: 1883 RVA: 0x000173E8 File Offset: 0x000155E8
		public IDisposable Push(string message)
		{
			Stack stack = new Stack(new Stack(this.m_stack));
			stack.Push(new LogicalThreadContextStack.StackFrame(message, (stack.Count > 0) ? ((LogicalThreadContextStack.StackFrame)stack.Peek()) : null));
			LogicalThreadContextStack logicalThreadContextStack = new LogicalThreadContextStack(this.m_propertyKey, this.m_registerNew);
			logicalThreadContextStack.m_stack = stack;
			this.m_registerNew(this.m_propertyKey, logicalThreadContextStack);
			return new LogicalThreadContextStack.AutoPopStackFrame(logicalThreadContextStack, stack.Count - 1);
		}

		/// <summary>
		/// Gets the current context information for this stack.
		/// </summary>
		/// <returns>The current context information.</returns>
		// Token: 0x0600075C RID: 1884 RVA: 0x00017468 File Offset: 0x00015668
		internal string GetFullMessage()
		{
			Stack stack = this.m_stack;
			if (stack.Count > 0)
			{
				return ((LogicalThreadContextStack.StackFrame)stack.Peek()).FullMessage;
			}
			return null;
		}

		/// <summary>
		/// Gets and sets the internal stack used by this <see cref="T:log4net.Util.LogicalThreadContextStack" />
		/// </summary>
		/// <value>The internal storage stack</value>
		/// <remarks>
		/// <para>
		/// This property is provided only to support backward compatability 
		/// of the <see cref="T:log4net.NDC" />. Tytpically the internal stack should not
		/// be modified.
		/// </para>
		/// </remarks>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x00017497 File Offset: 0x00015697
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x0001749F File Offset: 0x0001569F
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
		// Token: 0x0600075F RID: 1887 RVA: 0x000174A8 File Offset: 0x000156A8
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
		// Token: 0x06000760 RID: 1888 RVA: 0x000174B0 File Offset: 0x000156B0
		object IFixingRequired.GetFixedObject()
		{
			return this.GetFullMessage();
		}

		/// <summary>
		/// The stack store.
		/// </summary>
		// Token: 0x040002B8 RID: 696
		private Stack m_stack = new Stack();

		/// <summary>
		/// The name of this <see cref="T:log4net.Util.LogicalThreadContextStack" /> within the
		/// <see cref="T:log4net.Util.LogicalThreadContextProperties" />.
		/// </summary>
		// Token: 0x040002B9 RID: 697
		private string m_propertyKey;

		/// <summary>
		/// The callback used to let the <see cref="T:log4net.Util.LogicalThreadContextStacks" /> register a
		/// new instance of a <see cref="T:log4net.Util.LogicalThreadContextStack" />.
		/// </summary>
		// Token: 0x040002BA RID: 698
		private TwoArgAction<string, LogicalThreadContextStack> m_registerNew;

		/// <summary>
		/// Inner class used to represent a single context frame in the stack.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Inner class used to represent a single context frame in the stack.
		/// </para>
		/// </remarks>
		// Token: 0x02000100 RID: 256
		private sealed class StackFrame
		{
			/// <summary>
			/// Constructor
			/// </summary>
			/// <param name="message">The message for this context.</param>
			/// <param name="parent">The parent context in the chain.</param>
			/// <remarks>
			/// <para>
			/// Initializes a new instance of the <see cref="T:log4net.Util.LogicalThreadContextStack.StackFrame" /> class
			/// with the specified message and parent context.
			/// </para>
			/// </remarks>
			// Token: 0x06000761 RID: 1889 RVA: 0x000174B8 File Offset: 0x000156B8
			internal StackFrame(string message, LogicalThreadContextStack.StackFrame parent)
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
			// Token: 0x17000181 RID: 385
			// (get) Token: 0x06000762 RID: 1890 RVA: 0x000174D8 File Offset: 0x000156D8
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
			// Token: 0x17000182 RID: 386
			// (get) Token: 0x06000763 RID: 1891 RVA: 0x000174E0 File Offset: 0x000156E0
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

			// Token: 0x040002BB RID: 699
			private readonly string m_message;

			// Token: 0x040002BC RID: 700
			private readonly LogicalThreadContextStack.StackFrame m_parent;

			// Token: 0x040002BD RID: 701
			private string m_fullMessage;
		}

		/// <summary>
		/// Struct returned from the <see cref="M:log4net.Util.LogicalThreadContextStack.Push(System.String)" /> method.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This struct implements the <see cref="T:System.IDisposable" /> and is designed to be used
		/// with the <see langword="using" /> pattern to remove the stack frame at the end of the scope.
		/// </para>
		/// </remarks>
		// Token: 0x02000101 RID: 257
		private struct AutoPopStackFrame : IDisposable
		{
			/// <summary>
			/// Constructor
			/// </summary>
			/// <param name="logicalThreadContextStack">The internal stack used by the ThreadContextStack.</param>
			/// <param name="frameDepth">The depth to return the stack to when this object is disposed.</param>
			/// <remarks>
			/// <para>
			/// Initializes a new instance of the <see cref="T:log4net.Util.LogicalThreadContextStack.AutoPopStackFrame" /> class with
			/// the specified stack and return depth.
			/// </para>
			/// </remarks>
			// Token: 0x06000764 RID: 1892 RVA: 0x00017519 File Offset: 0x00015719
			internal AutoPopStackFrame(LogicalThreadContextStack logicalThreadContextStack, int frameDepth)
			{
				this.m_frameDepth = frameDepth;
				this.m_logicalThreadContextStack = logicalThreadContextStack;
			}

			/// <summary>
			/// Returns the stack to the correct depth.
			/// </summary>
			/// <remarks>
			/// <para>
			/// Returns the stack to the correct depth.
			/// </para>
			/// </remarks>
			// Token: 0x06000765 RID: 1893 RVA: 0x0001752C File Offset: 0x0001572C
			public void Dispose()
			{
				if (this.m_frameDepth >= 0 && this.m_logicalThreadContextStack.m_stack != null)
				{
					Stack stack = new Stack(new Stack(this.m_logicalThreadContextStack.m_stack));
					while (stack.Count > this.m_frameDepth)
					{
						stack.Pop();
					}
					LogicalThreadContextStack logicalThreadContextStack = new LogicalThreadContextStack(this.m_logicalThreadContextStack.m_propertyKey, this.m_logicalThreadContextStack.m_registerNew);
					logicalThreadContextStack.m_stack = stack;
					this.m_logicalThreadContextStack.m_registerNew(this.m_logicalThreadContextStack.m_propertyKey, logicalThreadContextStack);
				}
			}

			/// <summary>
			/// The depth to trim the stack to when this instance is disposed
			/// </summary>
			// Token: 0x040002BE RID: 702
			private int m_frameDepth;

			/// <summary>
			/// The outer LogicalThreadContextStack.
			/// </summary>
			// Token: 0x040002BF RID: 703
			private LogicalThreadContextStack m_logicalThreadContextStack;
		}
	}
}
