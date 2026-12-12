using System;
using System.Collections;

namespace System.Web.Management
{
	/// <summary>Contains a collection of <see cref="T:System.Web.Management.WebBaseEvent" /> objects. This class cannot be inherited. </summary>
	// Token: 0x020001A0 RID: 416
	public sealed class WebBaseEventCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebBaseEventCollection" /> class. </summary>
		/// <param name="events">The collection of <see cref="T:System.Web.Management.WebBaseEvent" /> objects.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="events" /> is <see langword="null" />.</exception>
		// Token: 0x060015F2 RID: 5618 RVA: 0x000439E4 File Offset: 0x00041BE4
		public WebBaseEventCollection(ICollection events)
		{
			if (events == null)
			{
				throw new ArgumentNullException("events");
			}
			foreach (object obj in events)
			{
				WebBaseEvent webBaseEvent = (WebBaseEvent)obj;
				base.InnerList.Add(webBaseEvent);
			}
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00043A54 File Offset: 0x00041C54
		internal WebBaseEventCollection(WebBaseEvent eventRaised)
		{
			if (eventRaised == null)
			{
				throw new ArgumentNullException("eventRaised");
			}
			base.InnerList.Add(eventRaised);
		}

		/// <summary>Gets the <see cref="T:System.Web.Management.WebBaseEvent" /> object at the specified index.</summary>
		/// <param name="index">The collection index of the <see cref="T:System.Web.Management.WebBaseEvent" /> object you want to retrieve.</param>
		/// <returns>The <see cref="T:System.Web.Management.WebBaseEvent" /> object at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is outside the range of the collection.</exception>
		// Token: 0x1700067F RID: 1663
		public WebBaseEvent this[int index]
		{
			get
			{
				return (WebBaseEvent)base.InnerList[index];
			}
		}

		/// <summary>Gets the index of the specified <see cref="T:System.Web.Management.WebBaseEvent" /> object.</summary>
		/// <param name="value">The <see cref="T:System.Web.Management.WebBaseEvent" /> object for which to obtain the index.</param>
		/// <returns>The index of the specified <see cref="T:System.Web.Management.WebBaseEvent" /> object within the collection.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The object is not in the collection.</exception>
		// Token: 0x060015F5 RID: 5621 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(WebBaseEvent value)
		{
			return base.InnerList.IndexOf(value);
		}

		/// <summary>Indicates whether the collection contains the specified <see cref="T:System.Web.Management.WebBaseEvent" /> object.</summary>
		/// <param name="value">The <see cref="T:System.Web.Management.WebBaseEvent" /> object to search for.</param>
		/// <returns>
		///     <see langword="true" /> if the collection contains the specified element; otherwise, <see langword="false" />. </returns>
		// Token: 0x060015F6 RID: 5622 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(WebBaseEvent value)
		{
			return base.InnerList.Contains(value);
		}
	}
}
