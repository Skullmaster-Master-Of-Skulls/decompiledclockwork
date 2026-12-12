using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	/// <summary>Contains a collection of design surfaces. This class cannot be inherited.</summary>
	// Token: 0x020001C6 RID: 454
	public sealed class DesignSurfaceCollection : ICollection, IEnumerable
	{
		// Token: 0x060010E8 RID: 4328 RVA: 0x0005E610 File Offset: 0x0005C810
		internal DesignSurfaceCollection(DesignerCollection designers)
		{
			this._designers = designers;
			if (this._designers == null)
			{
				this._designers = new DesignerCollection(null);
			}
		}

		/// <summary>Gets the total number of design surfaces in the <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" />.</summary>
		/// <returns>The total number of elements in the <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" />.</returns>
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0005E633 File Offset: 0x0005C833
		public int Count
		{
			get
			{
				return this._designers.Count;
			}
		}

		/// <summary>Gets the design surface at the specified index.</summary>
		/// <param name="index">The index of the design surface to return.</param>
		/// <returns>The design surface at the specified index.</returns>
		/// <exception cref="T:System.NotSupportedException">The design surface specified by <paramref name="index" /> is not supported.</exception>
		// Token: 0x170003E2 RID: 994
		public DesignSurface this[int index]
		{
			get
			{
				IDesignerHost designerHost = this._designers[index];
				DesignSurface designSurface = designerHost.GetService(typeof(DesignSurface)) as DesignSurface;
				if (designSurface == null)
				{
					throw new NotSupportedException();
				}
				return designSurface;
			}
		}

		/// <summary>Returns an enumerator that can iterate through the <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" /> instance.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" /> instance.</returns>
		// Token: 0x060010EB RID: 4331 RVA: 0x0005E67A File Offset: 0x0005C87A
		public IEnumerator GetEnumerator()
		{
			return new DesignSurfaceCollection.DesignSurfaceEnumerator(this._designers.GetEnumerator());
		}

		/// <summary>For a description of this member, see the <see cref="P:System.Collections.ICollection.Count" /> property.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" />.</returns>
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0005E68C File Offset: 0x0005C88C
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		/// <summary>For a description of this member, see the <see cref="P:System.Collections.ICollection.IsSynchronized" /> property.</summary>
		/// <returns>
		///   <see langword="true" /> if access to the <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" /> is synchronized (thread safe); otherwise, <see langword="false" />.</returns>
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0000445B File Offset: 0x0000265B
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>For a description of this member, see the <see cref="P:System.Collections.ICollection.SyncRoot" /> property.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" />.</returns>
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x00003598 File Offset: 0x00001798
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" /> method.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" />.</param>
		/// <param name="index">The index in <paramref name="array" /> where copying begins.</param>
		// Token: 0x060010EF RID: 4335 RVA: 0x0005E694 File Offset: 0x0005C894
		void ICollection.CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				DesignSurface designSurface = (DesignSurface)obj;
				array.SetValue(designSurface, index++);
			}
		}

		/// <summary>Copies the collection members to the specified <see cref="T:System.ComponentModel.Design.DesignSurface" /> array beginning at the specified destination index.</summary>
		/// <param name="array">The array to copy collection members to.</param>
		/// <param name="index">The destination index to begin copying to.</param>
		// Token: 0x060010F0 RID: 4336 RVA: 0x0005E6F0 File Offset: 0x0005C8F0
		public void CopyTo(DesignSurface[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IEnumerable.GetEnumerator" /> method.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.ComponentModel.Design.DesignSurfaceCollection" /> instance.</returns>
		// Token: 0x060010F1 RID: 4337 RVA: 0x0005E6FA File Offset: 0x0005C8FA
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040009A2 RID: 2466
		private DesignerCollection _designers;

		// Token: 0x0200049B RID: 1179
		private class DesignSurfaceEnumerator : IEnumerator
		{
			// Token: 0x06002B71 RID: 11121 RVA: 0x00103A4C File Offset: 0x00101C4C
			internal DesignSurfaceEnumerator(IEnumerator designerEnumerator)
			{
				this._designerEnumerator = designerEnumerator;
			}

			// Token: 0x17000929 RID: 2345
			// (get) Token: 0x06002B72 RID: 11122 RVA: 0x00103A5C File Offset: 0x00101C5C
			public object Current
			{
				get
				{
					IDesignerHost designerHost = (IDesignerHost)this._designerEnumerator.Current;
					DesignSurface designSurface = designerHost.GetService(typeof(DesignSurface)) as DesignSurface;
					if (designSurface == null)
					{
						throw new NotSupportedException();
					}
					return designSurface;
				}
			}

			// Token: 0x06002B73 RID: 11123 RVA: 0x00103A9A File Offset: 0x00101C9A
			public bool MoveNext()
			{
				return this._designerEnumerator.MoveNext();
			}

			// Token: 0x06002B74 RID: 11124 RVA: 0x00103AA7 File Offset: 0x00101CA7
			public void Reset()
			{
				this._designerEnumerator.Reset();
			}

			// Token: 0x04001E26 RID: 7718
			private IEnumerator _designerEnumerator;
		}
	}
}
