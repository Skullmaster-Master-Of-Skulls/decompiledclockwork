using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents a lifetime container.
	/// </summary>
	/// <remarks>
	/// A lifetime container tracks the lifetime of an object, and implements
	/// IDisposable. When the container is disposed, any objects in the
	/// container which implement IDisposable are also disposed.
	/// </remarks>
	// Token: 0x0200003E RID: 62
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "See ILifetimeContainer")]
	public class LifetimeContainer : ILifetimeContainer, IEnumerable<object>, IEnumerable, IDisposable
	{
		/// <summary>
		/// Gets the number of references in the lifetime container
		/// </summary>
		/// <value>
		/// The number of references in the lifetime container
		/// </value>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00003BF4 File Offset: 0x00001DF4
		public int Count
		{
			get
			{
				int count;
				lock (this.items)
				{
					count = this.items.Count;
				}
				return count;
			}
		}

		/// <summary>
		/// Adds an object to the lifetime container.
		/// </summary>
		/// <param name="item">The item to be added to the lifetime container.</param>
		// Token: 0x060000FD RID: 253 RVA: 0x00003C3C File Offset: 0x00001E3C
		public void Add(object item)
		{
			lock (this.items)
			{
				this.items.Add(item);
			}
		}

		/// <summary>
		/// Determine if a given object is in the lifetime container.
		/// </summary>
		/// <param name="item">
		/// The item to locate in the lifetime container.
		/// </param>
		/// <returns>
		/// Returns true if the object is contained in the lifetime
		/// container; returns false otherwise.
		/// </returns>
		// Token: 0x060000FE RID: 254 RVA: 0x00003C84 File Offset: 0x00001E84
		public bool Contains(object item)
		{
			bool flag2;
			lock (this.items)
			{
				flag2 = this.items.Contains(item);
			}
			return flag2;
		}

		/// <summary>
		/// Releases the resources used by the <see cref="T:Microsoft.Practices.ObjectBuilder2.LifetimeContainer" />. 
		/// </summary>
		// Token: 0x060000FF RID: 255 RVA: 0x00003CCC File Offset: 0x00001ECC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Releases the resources used by the <see cref="T:Microsoft.Practices.ObjectBuilder2.LifetimeContainer" />. 
		/// </summary>
		/// <param name="disposing">
		/// true to release managed and unmanaged resources; false to release only unmanaged resources.
		/// </param>
		// Token: 0x06000100 RID: 256 RVA: 0x00003CDC File Offset: 0x00001EDC
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				lock (this.items)
				{
					List<object> list2 = new List<object>(this.items);
					list2.Reverse();
					foreach (object obj in list2)
					{
						IDisposable disposable = obj as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
					this.items.Clear();
				}
			}
		}

		/// <summary>
		/// Returns an enumerator that iterates through the lifetime container.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the life time container. 
		/// </returns>
		// Token: 0x06000101 RID: 257 RVA: 0x00003D80 File Offset: 0x00001F80
		public IEnumerator<object> GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through the lifetime container.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the life time container. 
		/// </returns>
		// Token: 0x06000102 RID: 258 RVA: 0x00003D92 File Offset: 0x00001F92
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Removes an item from the lifetime container. The item is
		/// not disposed.
		/// </summary>
		/// <param name="item">The item to be removed.</param>
		// Token: 0x06000103 RID: 259 RVA: 0x00003D9C File Offset: 0x00001F9C
		public void Remove(object item)
		{
			lock (this.items)
			{
				if (this.items.Contains(item))
				{
					this.items.Remove(item);
				}
			}
		}

		// Token: 0x04000033 RID: 51
		private readonly List<object> items = new List<object>();
	}
}
