using System;
using System.Collections;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Supports iteration over a <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
	// Token: 0x02000371 RID: 881
	public class BehaviorServiceAdornerCollectionEnumerator : IEnumerator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollectionEnumerator" /> class.</summary>
		/// <param name="mappings">The <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" /> for which to create the enumerator.</param>
		// Token: 0x0600240E RID: 9230 RVA: 0x000E061C File Offset: 0x000DE81C
		public BehaviorServiceAdornerCollectionEnumerator(BehaviorServiceAdornerCollection mappings)
		{
			this.temp = mappings;
			this.baseEnumerator = this.temp.GetEnumerator();
		}

		/// <summary>Gets the current element in the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
		/// <returns>The current element in the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</returns>
		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x000E063C File Offset: 0x000DE83C
		public Adorner Current
		{
			get
			{
				return (Adorner)this.baseEnumerator.Current;
			}
		}

		/// <summary>For a description of this member, see the <see cref="P:System.Collections.IEnumerator.Current" /> property.</summary>
		/// <returns>The current <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> in the collection.</returns>
		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x000E064E File Offset: 0x000DE84E
		object IEnumerator.Current
		{
			get
			{
				return this.baseEnumerator.Current;
			}
		}

		/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorServiceAdornerCollection" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator was past the end of the collection.</returns>
		// Token: 0x06002411 RID: 9233 RVA: 0x000E065B File Offset: 0x000DE85B
		public bool MoveNext()
		{
			return this.baseEnumerator.MoveNext();
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IEnumerator.MoveNext" /> method.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator was past the end of the collection.</returns>
		// Token: 0x06002412 RID: 9234 RVA: 0x000E065B File Offset: 0x000DE85B
		bool IEnumerator.MoveNext()
		{
			return this.baseEnumerator.MoveNext();
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
		// Token: 0x06002413 RID: 9235 RVA: 0x000E0668 File Offset: 0x000DE868
		public void Reset()
		{
			this.baseEnumerator.Reset();
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IEnumerator.Reset" /> method.</summary>
		// Token: 0x06002414 RID: 9236 RVA: 0x000E0668 File Offset: 0x000DE868
		void IEnumerator.Reset()
		{
			this.baseEnumerator.Reset();
		}

		// Token: 0x04001A4A RID: 6730
		private IEnumerator baseEnumerator;

		// Token: 0x04001A4B RID: 6731
		private IEnumerable temp;
	}
}
