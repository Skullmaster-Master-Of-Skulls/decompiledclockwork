using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the set of captures made by a single capturing group.</summary>
	// Token: 0x0200068B RID: 1675
	[global::__DynamicallyInvokable]
	[Serializable]
	public class CaptureCollection : ICollection, IEnumerable
	{
		// Token: 0x06003DD9 RID: 15833 RVA: 0x000FD2F1 File Offset: 0x000FB4F1
		internal CaptureCollection(Group group)
		{
			this._group = group;
			this._capcount = this._group._capcount;
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06003DDA RID: 15834 RVA: 0x000FD311 File Offset: 0x000FB511
		public object SyncRoot
		{
			get
			{
				return this._group;
			}
		}

		/// <summary>Gets a value that indicates whether access to the collection is synchronized (thread-safe).</summary>
		/// <returns>
		///   <see langword="false" /> in all cases.</returns>
		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06003DDB RID: 15835 RVA: 0x000FD319 File Offset: 0x000FB519
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the collection is read only.</summary>
		/// <returns>
		///   <see langword="true" /> in all cases.</returns>
		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x000FD31C File Offset: 0x000FB51C
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the number of substrings captured by the group.</summary>
		/// <returns>The number of items in the <see cref="T:System.Text.RegularExpressions.CaptureCollection" />.</returns>
		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06003DDD RID: 15837 RVA: 0x000FD31F File Offset: 0x000FB51F
		[global::__DynamicallyInvokable]
		public int Count
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this._capcount;
			}
		}

		/// <summary>Gets an individual member of the collection.</summary>
		/// <param name="i">Index into the capture collection.</param>
		/// <returns>The captured substring at position <paramref name="i" /> in the collection.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="i" /> is less than 0 or greater than <see cref="P:System.Text.RegularExpressions.CaptureCollection.Count" />.</exception>
		// Token: 0x17000EAB RID: 3755
		[global::__DynamicallyInvokable]
		public Capture this[int i]
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetCapture(i);
			}
		}

		/// <summary>Copies all the elements of the collection to the given array beginning at the given index.</summary>
		/// <param name="array">The array the collection is to be copied into.</param>
		/// <param name="arrayIndex">The position in the destination array where copying is to begin.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is outside the bounds of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="arrayIndex" /> plus <see cref="P:System.Text.RegularExpressions.CaptureCollection.Count" /> is outside the bounds of <paramref name="array" />.</exception>
		// Token: 0x06003DDF RID: 15839 RVA: 0x000FD330 File Offset: 0x000FB530
		public void CopyTo(Array array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = arrayIndex;
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], num);
				num++;
			}
		}

		/// <summary>Provides an enumerator that iterates through the collection.</summary>
		/// <returns>An object that contains all <see cref="T:System.Text.RegularExpressions.Capture" /> objects within the <see cref="T:System.Text.RegularExpressions.CaptureCollection" />.</returns>
		// Token: 0x06003DE0 RID: 15840 RVA: 0x000FD370 File Offset: 0x000FB570
		[global::__DynamicallyInvokable]
		public IEnumerator GetEnumerator()
		{
			return new CaptureEnumerator(this);
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x000FD378 File Offset: 0x000FB578
		internal Capture GetCapture(int i)
		{
			if (i == this._capcount - 1 && i >= 0)
			{
				return this._group;
			}
			if (i >= this._capcount || i < 0)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			if (this._captures == null)
			{
				this._captures = new Capture[this._capcount];
				for (int j = 0; j < this._capcount - 1; j++)
				{
					this._captures[j] = new Capture(this._group._text, this._group._caps[j * 2], this._group._caps[j * 2 + 1]);
				}
			}
			return this._captures[i];
		}

		// Token: 0x04002CE2 RID: 11490
		internal Group _group;

		// Token: 0x04002CE3 RID: 11491
		internal int _capcount;

		// Token: 0x04002CE4 RID: 11492
		internal Capture[] _captures;
	}
}
