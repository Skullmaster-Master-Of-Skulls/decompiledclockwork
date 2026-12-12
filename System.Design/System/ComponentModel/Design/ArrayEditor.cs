using System;

namespace System.ComponentModel.Design
{
	/// <summary>Provides a user interface for editing arrays at design time.</summary>
	// Token: 0x02000194 RID: 404
	public class ArrayEditor : CollectionEditor
	{
		/// <summary>Initializes a new instance of <see cref="T:System.ComponentModel.Design.ArrayEditor" /> using the specified data type for the array.</summary>
		/// <param name="type">The data type of the items in the array.</param>
		// Token: 0x06000EA2 RID: 3746 RVA: 0x00023ABB File Offset: 0x00021CBB
		public ArrayEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Gets the data type that this collection is designed to contain.</summary>
		/// <returns>A <see cref="T:System.Type" /> that indicates the data type that the collection is designed to contain.</returns>
		// Token: 0x06000EA3 RID: 3747 RVA: 0x0001F144 File Offset: 0x0001D344
		protected override Type CreateCollectionItemType()
		{
			return base.CollectionType.GetElementType();
		}

		/// <summary>Gets the items in the array.</summary>
		/// <param name="editValue">The array from which to retrieve the items.</param>
		/// <returns>An array consisting of the items within the specified array. If the object specified in the <paramref name="editValue" /> parameter is not an array, a new empty object is returned.</returns>
		// Token: 0x06000EA4 RID: 3748 RVA: 0x000547A0 File Offset: 0x000529A0
		protected override object[] GetItems(object editValue)
		{
			if (editValue is Array)
			{
				Array array = (Array)editValue;
				object[] array2 = new object[array.GetLength(0)];
				Array.Copy(array, array2, array2.Length);
				return array2;
			}
			return new object[0];
		}

		/// <summary>Sets the items in the array.</summary>
		/// <param name="editValue">The array to set the items to.</param>
		/// <param name="value">The array of objects to set as the items of the array.</param>
		/// <returns>An instance of the new array. If the object specified by the <paramref name="editValue" /> parameter is not an array, the object specified by the <paramref name="editValue" /> parameter is returned.</returns>
		// Token: 0x06000EA5 RID: 3749 RVA: 0x000547DC File Offset: 0x000529DC
		protected override object SetItems(object editValue, object[] value)
		{
			if (editValue is Array || editValue == null)
			{
				Array array = Array.CreateInstance(base.CollectionItemType, value.Length);
				Array.Copy(value, array, value.Length);
				return array;
			}
			return editValue;
		}
	}
}
