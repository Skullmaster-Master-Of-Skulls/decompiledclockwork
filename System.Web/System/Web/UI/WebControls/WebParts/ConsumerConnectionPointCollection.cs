using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents a collection of connection points for a control in a Web Parts zone acting as a consumer. This class cannot be inherited.</summary>
	// Token: 0x02000535 RID: 1333
	public sealed class ConsumerConnectionPointCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPointCollection" /> class. </summary>
		// Token: 0x060043EC RID: 17388 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public ConsumerConnectionPointCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPointCollection" /> class using the specified collection of connection points. </summary>
		/// <param name="connectionPoints">A collection of consumer connection points.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="connectionPoints" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The collection contains an invalid connection point.- or -The collection contains an item with a duplicate ID.</exception>
		// Token: 0x060043ED RID: 17389 RVA: 0x000E168C File Offset: 0x000DF88C
		public ConsumerConnectionPointCollection(ICollection connectionPoints)
		{
			if (connectionPoints == null)
			{
				throw new ArgumentNullException("connectionPoints");
			}
			this._ids = new HybridDictionary(connectionPoints.Count, true);
			foreach (object obj in connectionPoints)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "connectionPoints");
				}
				ConsumerConnectionPoint consumerConnectionPoint = obj as ConsumerConnectionPoint;
				if (consumerConnectionPoint == null)
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "ConsumerConnectionPoint" }), "connectionPoints");
				}
				string id = consumerConnectionPoint.ID;
				if (this._ids.Contains(id))
				{
					throw new ArgumentException(SR.GetString("WebPart_Collection_DuplicateID", new object[] { "ConsumerConnectionPoint", id }), "connectionPoints");
				}
				base.InnerList.Add(consumerConnectionPoint);
				this._ids.Add(id, consumerConnectionPoint);
			}
		}

		/// <summary>Gets the default consumer connection point.</summary>
		/// <returns>The default <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" />.</returns>
		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x060043EE RID: 17390 RVA: 0x000E17A0 File Offset: 0x000DF9A0
		public ConsumerConnectionPoint Default
		{
			get
			{
				return this[ConnectionPoint.DefaultID];
			}
		}

		/// <summary>Gets the item in the collection at the location specified by the integer value. </summary>
		/// <param name="index">The index of a particular <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> item in the collection.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> at the specified index in the collection.</returns>
		// Token: 0x170013EE RID: 5102
		public ConsumerConnectionPoint this[int index]
		{
			get
			{
				return (ConsumerConnectionPoint)base.InnerList[index];
			}
		}

		/// <summary>Gets the connection point with the specified <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionPoint.ID" /> property. </summary>
		/// <param name="id">A string value representing the connection point ID of the connection point to be retrieved.</param>
		/// <returns>The first <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> in the collection whose ID matches the value of <paramref name="id" />.</returns>
		// Token: 0x170013EF RID: 5103
		public ConsumerConnectionPoint this[string id]
		{
			get
			{
				if (this._ids == null)
				{
					return null;
				}
				return (ConsumerConnectionPoint)this._ids[id];
			}
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> object is in the collection.</summary>
		/// <param name="connectionPoint">The connection point to search for.</param>
		/// <returns>
		///     <see langword="true" /> if the consumer connection point is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060043F1 RID: 17393 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(ConsumerConnectionPoint connectionPoint)
		{
			return base.InnerList.Contains(connectionPoint);
		}

		/// <summary>Determines the index of the specified <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> object in the collection.</summary>
		/// <param name="connectionPoint">The <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> to locate.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="connectionPoint" /> within the current <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPointCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x060043F2 RID: 17394 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(ConsumerConnectionPoint connectionPoint)
		{
			return base.InnerList.IndexOf(connectionPoint);
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPointCollection" /> collection to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="array">A zero-based array of <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> objects that receives the copied items from the current <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPointCollection" />.</param>
		/// <param name="index">The position in the target array at which to start receiving the copied content.</param>
		// Token: 0x060043F3 RID: 17395 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(ConsumerConnectionPoint[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x04002618 RID: 9752
		private HybridDictionary _ids;
	}
}
