using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	/// <summary>Represents a collection of <see cref="T:System.ComponentModel.Design.DesignerActionList" /> objects.</summary>
	// Token: 0x0200019E RID: 414
	[ComVisible(true)]
	[SecurityCritical]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignerActionListCollection : CollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> class with default settings.</summary>
		// Token: 0x06000F3A RID: 3898 RVA: 0x00057954 File Offset: 0x00055B54
		public DesignerActionListCollection()
		{
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0005795C File Offset: 0x00055B5C
		internal DesignerActionListCollection(DesignerActionList actionList)
		{
			this.Add(actionList);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> class with the specified panel items.</summary>
		/// <param name="value">The array of <see cref="T:System.ComponentModel.Design.DesignerActionList" /> objects to populate the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000F3C RID: 3900 RVA: 0x0005796C File Offset: 0x00055B6C
		public DesignerActionListCollection(DesignerActionList[] value)
		{
			this.AddRange(value);
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element.</param>
		/// <returns>The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> at the specified index.</returns>
		// Token: 0x1700039B RID: 923
		public DesignerActionList this[int index]
		{
			get
			{
				return (DesignerActionList)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the supplied <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to the current collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to add.</param>
		/// <returns>The position into which the new element is inserted into the collection's internal list.</returns>
		// Token: 0x06000F3F RID: 3903 RVA: 0x0005799D File Offset: 0x00055B9D
		public int Add(DesignerActionList value)
		{
			return base.List.Add(value);
		}

		/// <summary>Adds the elements of the supplied <see cref="T:System.ComponentModel.Design.DesignerActionList" /> array to the end of the current collection.</summary>
		/// <param name="value">The array of <see cref="T:System.ComponentModel.Design.DesignerActionList" /> objects to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000F40 RID: 3904 RVA: 0x000579AC File Offset: 0x00055BAC
		public void AddRange(DesignerActionList[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Adds the elements of the supplied <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> to the end of the current collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000F41 RID: 3905 RVA: 0x000579E0 File Offset: 0x00055BE0
		public void AddRange(DesignerActionListCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Inserts the supplied <see cref="T:System.ComponentModel.Design.DesignerActionList" /> into the collection at the specified position.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to insert into the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0 or greater than the count of elements in the current collection.</exception>
		// Token: 0x06000F42 RID: 3906 RVA: 0x00057A1C File Offset: 0x00055C1C
		public void Insert(int index, DesignerActionList value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>Determines the index of a specific item in the collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to locate in the collection.</param>
		/// <returns>The index of <paramref name="value" /> if found in the internal list; otherwise, -1.</returns>
		// Token: 0x06000F43 RID: 3907 RVA: 0x00057A2B File Offset: 0x00055C2B
		public int IndexOf(DesignerActionList value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Indicates whether the collection contains a specific value.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to search for.</param>
		/// <returns>
		///   <see langword="true" /> if the collection contains the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000F44 RID: 3908 RVA: 0x00057A39 File Offset: 0x00055C39
		public bool Contains(DesignerActionList value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Removes the first occurrence of a specific <see cref="T:System.ComponentModel.Design.DesignerActionList" /> from the collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to remove from the current collection.</param>
		// Token: 0x06000F45 RID: 3909 RVA: 0x00057A47 File Offset: 0x00055C47
		public void Remove(DesignerActionList value)
		{
			base.List.Remove(value);
		}

		/// <summary>Copies the elements of the current collection into the supplied array, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional array of type <see cref="T:System.ComponentModel.Design.DesignerActionList" /> that is the destination of the elements copied from the current collection. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the current collection is greater than the available space from <paramref name="index" /> to the end of the destination array.</exception>
		/// <exception cref="T:System.InvalidCastException">A problem occurred casting the elements of the current collection to the type of the destination array, perhaps as the result of a failed downcast.</exception>
		// Token: 0x06000F46 RID: 3910 RVA: 0x00057A55 File Offset: 0x00055C55
		public void CopyTo(DesignerActionList[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Performs additional custom processes before setting a value in the <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> instance.</summary>
		/// <param name="index">The zero-based index at which <paramref name="oldValue" /> can be found.</param>
		/// <param name="oldValue">The value to replace with <paramref name="newValue" />.</param>
		/// <param name="newValue">The new value of the element at <paramref name="index" />.</param>
		// Token: 0x06000F47 RID: 3911 RVA: 0x00003937 File Offset: 0x00001B37
		protected override void OnSet(int index, object oldValue, object newValue)
		{
		}

		/// <summary>Performs additional custom processes before inserting a new element into the <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> instance.</summary>
		/// <param name="index">The zero-based index at which to insert <paramref name="value" />.</param>
		/// <param name="value">The new value of the element at <paramref name="index" />.</param>
		// Token: 0x06000F48 RID: 3912 RVA: 0x00003937 File Offset: 0x00001B37
		protected override void OnInsert(int index, object value)
		{
		}

		/// <summary>Performs additional custom processes when clearing the contents of the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		// Token: 0x06000F49 RID: 3913 RVA: 0x00003937 File Offset: 0x00001B37
		protected override void OnClear()
		{
		}

		/// <summary>Performs additional custom processes when removing an element from the <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> instance.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> can be found.</param>
		/// <param name="value">The value of the element to remove from <paramref name="index" />.</param>
		// Token: 0x06000F4A RID: 3914 RVA: 0x00003937 File Offset: 0x00001B37
		protected override void OnRemove(int index, object value)
		{
		}

		/// <summary>Performs additional custom processes when validating a value.</summary>
		/// <param name="value">The object to validate.</param>
		// Token: 0x06000F4B RID: 3915 RVA: 0x00003937 File Offset: 0x00001B37
		protected override void OnValidate(object value)
		{
		}
	}
}
