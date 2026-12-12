using System;
using System.Collections;
using System.Drawing;

namespace System.Web.UI.Design
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> objects within a control designer. This class cannot be inherited.</summary>
	// Token: 0x0200002F RID: 47
	public sealed class DesignerAutoFormatCollection : IList, ICollection, IEnumerable
	{
		/// <summary>Gets the number of <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> objects in the collection.</summary>
		/// <returns>The number of <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> objects in the collection.</returns>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000C99A File Offset: 0x0000AB9A
		public int Count
		{
			get
			{
				return this._autoFormats.Count;
			}
		}

		/// <summary>Gets the maximum outer dimensions of the control as it will appear at run time.</summary>
		/// <returns>A <see cref="T:System.Drawing.Size" /> structure that contains the height and width of the control on the design surface.</returns>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		public Size PreviewSize
		{
			get
			{
				int num = 200;
				int num2 = 200;
				foreach (object obj in this._autoFormats)
				{
					DesignerAutoFormat designerAutoFormat = (DesignerAutoFormat)obj;
					int num3 = (int)designerAutoFormat.Style.Height.Value;
					if (num3 > num)
					{
						num = num3;
					}
					int num4 = (int)designerAutoFormat.Style.Width.Value;
					if (num4 > num2)
					{
						num2 = num4;
					}
				}
				return new Size(num2, num);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" />.</returns>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000CA50 File Offset: 0x0000AC50
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> to get or set in the collection.</param>
		/// <returns>The <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> at the specified index in the collection.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-
		///  <paramref name="index" /> is greater than the <see cref="P:System.Web.UI.Design.DesignerAutoFormatCollection.Count" /> property.</exception>
		// Token: 0x17000044 RID: 68
		public DesignerAutoFormat this[int index]
		{
			get
			{
				return (DesignerAutoFormat)this._autoFormats[index];
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object to the end of the collection.</summary>
		/// <param name="format">An instance of <see cref="T:System.Web.UI.Design.DesignerAutoFormat" />.</param>
		/// <returns>The index at which the format was added to the collection.</returns>
		// Token: 0x06000182 RID: 386 RVA: 0x0000CA66 File Offset: 0x0000AC66
		public int Add(DesignerAutoFormat format)
		{
			return this._autoFormats.Add(format);
		}

		/// <summary>Removes all formats from the collection.</summary>
		// Token: 0x06000183 RID: 387 RVA: 0x0000CA74 File Offset: 0x0000AC74
		public void Clear()
		{
			this._autoFormats.Clear();
		}

		/// <summary>Determines whether the specified format is contained within the collection.</summary>
		/// <param name="format">An instance of <see cref="T:System.Web.UI.Design.DesignerAutoFormat" />.</param>
		/// <returns>
		///   <see langword="true" />, if the specified format is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000184 RID: 388 RVA: 0x0000CA81 File Offset: 0x0000AC81
		public bool Contains(DesignerAutoFormat format)
		{
			return this._autoFormats.Contains(format);
		}

		/// <summary>Returns the index of the specified <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object within the collection.</summary>
		/// <param name="format">The <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> to locate within the collection.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="format" /> within the collection; otherwise, -1, if the format is not in the collection.</returns>
		// Token: 0x06000185 RID: 389 RVA: 0x0000CA8F File Offset: 0x0000AC8F
		public int IndexOf(DesignerAutoFormat format)
		{
			return this._autoFormats.IndexOf(format);
		}

		/// <summary>Inserts a <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index within the collection at which to insert <paramref name="format" />.</param>
		/// <param name="format">The <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> to insert into the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-
		///  <paramref name="index" /> is greater than the <see cref="P:System.Web.UI.Design.DesignerAutoFormatCollection.Count" /> property.</exception>
		// Token: 0x06000186 RID: 390 RVA: 0x0000CA9D File Offset: 0x0000AC9D
		public void Insert(int index, DesignerAutoFormat format)
		{
			this._autoFormats.Insert(index, format);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object from the collection.</summary>
		/// <param name="format">The <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> to remove from the collection.</param>
		// Token: 0x06000187 RID: 391 RVA: 0x0000CAAC File Offset: 0x0000ACAC
		public void Remove(DesignerAutoFormat format)
		{
			this._autoFormats.Remove(format);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object at the specified index within the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> to remove from the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-
		///  <paramref name="index" /> is greater than the <see cref="P:System.Web.UI.Design.DesignerAutoFormatCollection.Count" /> property.</exception>
		// Token: 0x06000188 RID: 392 RVA: 0x0000CABA File Offset: 0x0000ACBA
		public void RemoveAt(int index)
		{
			this._autoFormats.RemoveAt(index);
		}

		/// <summary>Gets the number of elements that are contained in the collection when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.ICollection" /> interface.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		/// <summary>Gets a value that indicates whether the collection has a fixed size when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IList" /> interface.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000445B File Offset: 0x0000265B
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>For a description of this method, see <see cref="P:System.Collections.IList.IsReadOnly" />.</summary>
		/// <returns>Always <see langword="true" />, which indicates that the collection cannot be replaced or deleted.</returns>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000445B File Offset: 0x0000265B
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether access to the collection is synchronized (thread safe) when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.ICollection" /> interface.</summary>
		/// <returns>
		///   <see langword="true" />, if the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> is synchronized; otherwise <see langword="false" />.</returns>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000445B File Offset: 0x0000265B
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the element at the specified index when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IList" /> interface.</summary>
		/// <param name="index">The index.</param>
		/// <returns>The element at the specified index.</returns>
		// Token: 0x17000049 RID: 73
		object IList.this[int index]
		{
			get
			{
				return this._autoFormats[index];
			}
			set
			{
				if (value is DesignerAutoFormat)
				{
					this._autoFormats[index] = value;
				}
			}
		}

		/// <summary>Adds an item to the collection when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IList" /> interface.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> to add to the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" />.</param>
		/// <returns>The index of the added item.</returns>
		// Token: 0x0600018F RID: 399 RVA: 0x0000CAF5 File Offset: 0x0000ACF5
		int IList.Add(object value)
		{
			if (value is DesignerAutoFormat)
			{
				return this.Add((DesignerAutoFormat)value);
			}
			return -1;
		}

		/// <summary>Determines whether the collection contains a specific value when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IList" /> interface.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.Design.DesignerAutoFormat" />.</param>
		/// <returns>
		///   <see langword="true" />, if the object is in the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000190 RID: 400 RVA: 0x0000CB0D File Offset: 0x0000AD0D
		bool IList.Contains(object value)
		{
			return value is DesignerAutoFormat && this.Contains((DesignerAutoFormat)value);
		}

		/// <summary>Copies the elements of the collection to an <see cref="T:System.Array" /> object, starting at a particular <see cref="T:System.Array" /> index when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.ICollection" /> interface.</summary>
		/// <param name="array">The <see cref="T:System.Array" /> to receive the designated items.</param>
		/// <param name="index">The starting index for the items to copy.</param>
		// Token: 0x06000191 RID: 401 RVA: 0x0000CB25 File Offset: 0x0000AD25
		void ICollection.CopyTo(Array array, int index)
		{
			this._autoFormats.CopyTo(array, index);
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> interface that iterates through the collection when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IEnumerable" /> interface.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" />.</returns>
		// Token: 0x06000192 RID: 402 RVA: 0x0000CB34 File Offset: 0x0000AD34
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._autoFormats.GetEnumerator();
		}

		/// <summary>Determines the index of a specific item in the collection when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IList" /> interface.</summary>
		/// <param name="value">The value.</param>
		/// <returns>The index of a item in the collection.</returns>
		// Token: 0x06000193 RID: 403 RVA: 0x0000CB41 File Offset: 0x0000AD41
		int IList.IndexOf(object value)
		{
			return this.IndexOf((DesignerAutoFormat)value);
		}

		/// <summary>Inserts an item into the collection at the specified index when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IList" /> interface.</summary>
		/// <param name="index">The index at which to insert <paramref name="value" />.</param>
		/// <param name="value">A <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> to insert.</param>
		// Token: 0x06000194 RID: 404 RVA: 0x0000CB4F File Offset: 0x0000AD4F
		void IList.Insert(int index, object value)
		{
			if (value is DesignerAutoFormat)
			{
				this.Insert(index, (DesignerAutoFormat)value);
			}
		}

		/// <summary>Removes the item at the specified index when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IList" /> interface.</summary>
		/// <param name="index">The index of the item to remove.</param>
		// Token: 0x06000195 RID: 405 RVA: 0x0000CB66 File Offset: 0x0000AD66
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		/// <summary>Removes the first occurrence of a specific object from the collection when the <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object is cast to an <see cref="T:System.Collections.IList" /> interface.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> to remove.</param>
		// Token: 0x06000196 RID: 406 RVA: 0x0000CB6F File Offset: 0x0000AD6F
		void IList.Remove(object value)
		{
			if (value is DesignerAutoFormat)
			{
				this.Remove((DesignerAutoFormat)value);
			}
		}

		// Token: 0x0400011A RID: 282
		private ArrayList _autoFormats = new ArrayList();
	}
}
