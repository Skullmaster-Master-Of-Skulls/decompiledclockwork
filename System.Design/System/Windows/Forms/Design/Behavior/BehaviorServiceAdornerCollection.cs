using System;
using System.Collections;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Stores <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> objects in a strongly typed collection.</summary>
	// Token: 0x02000370 RID: 880
	public sealed class BehaviorServiceAdornerCollection : CollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> class with the given <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> reference.</summary>
		/// <param name="behaviorService">A <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> reference.</param>
		// Token: 0x06002400 RID: 9216 RVA: 0x000E0566 File Offset: 0x000DE766
		public BehaviorServiceAdornerCollection(BehaviorService behaviorService)
		{
			this.behaviorService = behaviorService;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> class from an existing <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
		/// <param name="value">A <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> from which to populate the collection.</param>
		// Token: 0x06002401 RID: 9217 RVA: 0x000E0575 File Offset: 0x000DE775
		public BehaviorServiceAdornerCollection(BehaviorServiceAdornerCollection value)
		{
			this.AddRange(value);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> class with the given array.</summary>
		/// <param name="value">An array of type <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> to populate the collection.</param>
		// Token: 0x06002402 RID: 9218 RVA: 0x000E0584 File Offset: 0x000DE784
		public BehaviorServiceAdornerCollection(Adorner[] value)
		{
			this.AddRange(value);
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element.</param>
		/// <returns>The <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> element specified by <paramref name="index" />.</returns>
		// Token: 0x170007A1 RID: 1953
		public Adorner this[int index]
		{
			get
			{
				return (Adorner)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds an <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> with the specified value to the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
		/// <param name="value">An <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> to add to the end of the collection.</param>
		/// <returns>The index at which the new element was inserted.</returns>
		// Token: 0x06002405 RID: 9221 RVA: 0x000E05A6 File Offset: 0x000DE7A6
		public int Add(Adorner value)
		{
			value.BehaviorService = this.behaviorService;
			return base.List.Add(value);
		}

		/// <summary>Copies the elements of an array to the end of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
		/// <param name="value">An array of type <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> to copy to the end of the collection</param>
		// Token: 0x06002406 RID: 9222 RVA: 0x000E05C0 File Offset: 0x000DE7C0
		public void AddRange(Adorner[] value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Adds the contents of another <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> to the end of the collection.</summary>
		/// <param name="value">A <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> to add to the end of the collection.</param>
		// Token: 0x06002407 RID: 9223 RVA: 0x000E05E8 File Offset: 0x000DE7E8
		public void AddRange(BehaviorServiceAdornerCollection value)
		{
			for (int i = 0; i < value.Count; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> contains the specified <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" />.</summary>
		/// <param name="value">The <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> is contained in the collection; otherwise, <see langword="false" /></returns>
		// Token: 0x06002408 RID: 9224 RVA: 0x00057A39 File Offset: 0x00055C39
		public bool Contains(Adorner value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> values to a one-dimensional <see cref="T:System.Array" /> at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</param>
		/// <param name="index">The index in <paramref name="array" /> where copying begins.</param>
		// Token: 0x06002409 RID: 9225 RVA: 0x00057A55 File Offset: 0x00055C55
		public void CopyTo(Adorner[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Returns the index of an <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> in the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> to locate.</param>
		/// <returns>The index of the <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> of <paramref name="value" /> in the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x0600240A RID: 9226 RVA: 0x00057A2B File Offset: 0x00055C2B
		public int IndexOf(Adorner value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts an <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> into the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> at the specified index.</summary>
		/// <param name="index">The zero-based index where <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> to insert.</param>
		// Token: 0x0600240B RID: 9227 RVA: 0x00057A1C File Offset: 0x00055C1C
		public void Insert(int index, Adorner value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>Returns an enumerator that can iterate through the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> instance.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> instance.</returns>
		// Token: 0x0600240C RID: 9228 RVA: 0x000E0614 File Offset: 0x000DE814
		public new BehaviorServiceAdornerCollectionEnumerator GetEnumerator()
		{
			return new BehaviorServiceAdornerCollectionEnumerator(this);
		}

		/// <summary>Removes a specific <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> from the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> to remove from the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</param>
		// Token: 0x0600240D RID: 9229 RVA: 0x00057A47 File Offset: 0x00055C47
		public void Remove(Adorner value)
		{
			base.List.Remove(value);
		}

		// Token: 0x04001A49 RID: 6729
		private BehaviorService behaviorService;
	}
}
