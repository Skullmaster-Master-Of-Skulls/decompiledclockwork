using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI.InputManager
{
	/// <summary>
	/// Collection containg <see cref="T:Telerik.Web.UI.TargetControl" /> items.
	/// </summary>
	// Token: 0x0200190D RID: 6413
	[PersistChildren(false)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(typeof(TargetInput))]
	public class TargetControlCollection : CollectionBase
	{
		/// <summary>
		/// Finds TargetInput setting by ID of input control
		/// </summary>
		/// <param name="id">ID of input control</param>
		/// <returns>TargetInput or null</returns>
		// Token: 0x0600F8D9 RID: 63705 RVA: 0x00383168 File Offset: 0x00381368
		public TargetInput FindTargetInputById(string id)
		{
			foreach (object obj in base.List)
			{
				TargetInput targetInput = (TargetInput)obj;
				if (targetInput.ControlID == id)
				{
					return targetInput;
				}
			}
			return null;
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600F8DA RID: 63706 RVA: 0x003831D0 File Offset: 0x003813D0
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x17004B36 RID: 19254
		public TargetInput this[int index]
		{
			get
			{
				return base.List[index] as TargetInput;
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds an item to the collection.</summary>
		/// <returns>The position into which the new element was inserted, or -1 to indicate
		/// that the item was not inserted into the collection,</returns>
		/// <param name="targetControl">The <see cref="T:Telerik.Web.UI.TargetInput" /> to add to the collection.
		/// </param>
		// Token: 0x0600F8DD RID: 63709 RVA: 0x003831F9 File Offset: 0x003813F9
		public int Add(TargetInput targetControl)
		{
			return base.List.Add(targetControl);
		}

		/// <summary>Removes the first occurrence of a specific <see cref="T:Telerik.Web.UI.TargetInput" /> from the collection.
		/// </summary>
		/// <param name="targetControl">The <see cref="T:Telerik.Web.UI.TargetInput" /> to remove from the collection.
		/// </param>
		// Token: 0x0600F8DE RID: 63710 RVA: 0x00383207 File Offset: 0x00381407
		public void Remove(TargetInput targetControl)
		{
			base.List.Remove(targetControl);
		}

		/// <summary>Determines whether the collection contains
		/// a specific value.</summary>
		/// <returns>true if the <see cref="T:Telerik.Web.UI.TargetInput" /> is found in the collection;
		/// otherwise, false.</returns>
		/// <param name="targetControl">The object to locate in the collection.
		/// </param>
		// Token: 0x0600F8DF RID: 63711 RVA: 0x00383215 File Offset: 0x00381415
		public bool Contains(TargetInput targetControl)
		{
			return base.List.Contains(targetControl);
		}

		/// <summary>Determines the index of a specific item in the collection.
		/// </summary>
		/// <returns>The index of <paramref name="targetControl" /> if found in the list; otherwise,
		/// -1.</returns>
		/// <param name="targetControl">The <see cref="T:Telerik.Web.UI.TargetInput" /> to locate in the collection.
		/// </param>
		// Token: 0x0600F8E0 RID: 63712 RVA: 0x00383223 File Offset: 0x00381423
		public int IndexOf(TargetInput targetControl)
		{
			return base.List.IndexOf(targetControl);
		}

		/// <summary>Inserts an item to the collection at the
		/// specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="targetControl" /> should
		/// be inserted. </param>
		/// <param name="targetControl">The <see cref="T:Telerik.Web.UI.TargetInput" /> to insert into the collection.
		/// </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// <paramref name="index" /> is not a valid index in the collection.
		/// </exception>
		/// <exception cref="T:System.NullReferenceException">
		/// <paramref name="targetControl" /> is null reference in the collection
		/// </exception>
		// Token: 0x0600F8E1 RID: 63713 RVA: 0x00383231 File Offset: 0x00381431
		public void Insert(int index, TargetInput targetControl)
		{
			base.List.Insert(index, targetControl);
		}
	}
}
