using System;
using System.Runtime.InteropServices;

namespace System.Collections.Generic
{
	/// <summary>Represents a node in a <see cref="T:System.Collections.Generic.LinkedList`1" />. This class cannot be inherited.</summary>
	/// <typeparam name="T">Specifies the element type of the linked list.</typeparam>
	// Token: 0x020003C2 RID: 962
	[ComVisible(false)]
	[global::__DynamicallyInvokable]
	public sealed class LinkedListNode<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.LinkedListNode`1" /> class, containing the specified value.</summary>
		/// <param name="value">The value to contain in the <see cref="T:System.Collections.Generic.LinkedListNode`1" />.</param>
		// Token: 0x06002431 RID: 9265 RVA: 0x000A9899 File Offset: 0x000A7A99
		[global::__DynamicallyInvokable]
		public LinkedListNode(T value)
		{
			this.item = value;
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000A98A8 File Offset: 0x000A7AA8
		internal LinkedListNode(LinkedList<T> list, T value)
		{
			this.list = list;
			this.item = value;
		}

		/// <summary>Gets the <see cref="T:System.Collections.Generic.LinkedList`1" /> that the <see cref="T:System.Collections.Generic.LinkedListNode`1" /> belongs to.</summary>
		/// <returns>A reference to the <see cref="T:System.Collections.Generic.LinkedList`1" /> that the <see cref="T:System.Collections.Generic.LinkedListNode`1" /> belongs to, or <see langword="null" /> if the <see cref="T:System.Collections.Generic.LinkedListNode`1" /> is not linked.</returns>
		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06002433 RID: 9267 RVA: 0x000A98BE File Offset: 0x000A7ABE
		[global::__DynamicallyInvokable]
		public LinkedList<T> List
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.list;
			}
		}

		/// <summary>Gets the next node in the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <returns>A reference to the next node in the <see cref="T:System.Collections.Generic.LinkedList`1" />, or <see langword="null" /> if the current node is the last element (<see cref="P:System.Collections.Generic.LinkedList`1.Last" />) of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x000A98C6 File Offset: 0x000A7AC6
		[global::__DynamicallyInvokable]
		public LinkedListNode<T> Next
		{
			[global::__DynamicallyInvokable]
			get
			{
				if (this.next != null && this.next != this.list.head)
				{
					return this.next;
				}
				return null;
			}
		}

		/// <summary>Gets the previous node in the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <returns>A reference to the previous node in the <see cref="T:System.Collections.Generic.LinkedList`1" />, or <see langword="null" /> if the current node is the first element (<see cref="P:System.Collections.Generic.LinkedList`1.First" />) of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06002435 RID: 9269 RVA: 0x000A98EB File Offset: 0x000A7AEB
		[global::__DynamicallyInvokable]
		public LinkedListNode<T> Previous
		{
			[global::__DynamicallyInvokable]
			get
			{
				if (this.prev != null && this != this.list.head)
				{
					return this.prev;
				}
				return null;
			}
		}

		/// <summary>Gets the value contained in the node.</summary>
		/// <returns>The value contained in the node.</returns>
		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06002436 RID: 9270 RVA: 0x000A990B File Offset: 0x000A7B0B
		// (set) Token: 0x06002437 RID: 9271 RVA: 0x000A9913 File Offset: 0x000A7B13
		[global::__DynamicallyInvokable]
		public T Value
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.item;
			}
			[global::__DynamicallyInvokable]
			set
			{
				this.item = value;
			}
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000A991C File Offset: 0x000A7B1C
		internal void Invalidate()
		{
			this.list = null;
			this.next = null;
			this.prev = null;
		}

		// Token: 0x04001FF1 RID: 8177
		internal LinkedList<T> list;

		// Token: 0x04001FF2 RID: 8178
		internal LinkedListNode<T> next;

		// Token: 0x04001FF3 RID: 8179
		internal LinkedListNode<T> prev;

		// Token: 0x04001FF4 RID: 8180
		internal T item;
	}
}
