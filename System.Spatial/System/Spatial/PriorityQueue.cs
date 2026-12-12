using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Spatial
{
	/// <summary>
	/// Queue where things are seen in highest priority (highest compare) order 
	/// </summary>
	/// <typeparam name="TValue">The type of the values stored in priority order</typeparam>
	// Token: 0x02000041 RID: 65
	internal class PriorityQueue<TValue>
	{
		/// <summary>
		/// Gets the number of items in the queue
		/// </summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000503C File Offset: 0x0000323C
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		/// <summary>
		/// Returns the top queue value without removing it.
		/// </summary>
		/// <returns>The top value of the queue</returns>
		// Token: 0x060001A9 RID: 425 RVA: 0x0000504C File Offset: 0x0000324C
		public TValue Peek()
		{
			if (this.data.Count == 0)
			{
				throw new InvalidOperationException(Strings.PriorityQueueOperationNotValidOnEmptyQueue);
			}
			return (TValue)((object)this.data[0].Value);
		}

		/// <summary>
		/// Adds a new value to the queue by priority.
		/// </summary>
		/// <param name="priority">The priority of the new item to add.</param>
		/// <param name="value">The new item being added.</param>
		// Token: 0x060001AA RID: 426 RVA: 0x000050B0 File Offset: 0x000032B0
		public void Enqueue(double priority, TValue value)
		{
			this.data.Add(new KeyValuePair<double, object>(priority, value));
			this.data.Sort((KeyValuePair<double, object> lhs, KeyValuePair<double, object> rhs) => -lhs.Key.CompareTo(rhs.Key));
		}

		/// <summary>
		/// Returns a value indicating whether there is already an item with the given priority in the queue
		/// </summary>
		/// <param name="priority">The priority to check</param>
		/// <returns>Whether or not an item with the given priority is in the queue</returns>
		// Token: 0x060001AB RID: 427 RVA: 0x00005118 File Offset: 0x00003318
		public bool Contains(double priority)
		{
			return this.data.Any<KeyValuePair<double, object>>((KeyValuePair<double, object> v) => v.Key == priority);
		}

		/// <summary>
		/// Removes the item with the priority specified from the queue
		/// </summary>
		/// <param name="priority">The priority of the item to be removed from the queue</param>
		/// <returns>The value of the removed item.</returns>
		// Token: 0x060001AC RID: 428 RVA: 0x0000514C File Offset: 0x0000334C
		public TValue DequeueByPriority(double priority)
		{
			foreach (KeyValuePair<double, object> keyValuePair in this.data)
			{
				if (keyValuePair.Key == priority)
				{
					this.data.Remove(keyValuePair);
					return (TValue)((object)keyValuePair.Value);
				}
			}
			throw new InvalidOperationException(Strings.PriorityQueueDoesNotContainItem(priority));
		}

		/// <summary>
		/// The list of queued items.
		/// This is non-generic to avoid issues with the NetCF's reflection stack.
		/// </summary>
		// Token: 0x0400003E RID: 62
		private readonly List<KeyValuePair<double, object>> data = new List<KeyValuePair<double, object>>();
	}
}
