using System;
using System.Collections;

namespace Telerik.Charting
{
	/// <summary>
	/// Strings collection
	/// </summary>
	// Token: 0x0200171A RID: 5914
	internal class ChartStringCollection : CollectionBase
	{
		/// <summary>
		/// Get string with specified index
		/// </summary>
		/// <param name="index">Index to get string</param>
		/// <returns>String with specified index</returns>
		// Token: 0x170045FA RID: 17914
		internal ChartString this[int index]
		{
			get
			{
				return (ChartString)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>
		/// Get the first string
		/// </summary>
		// Token: 0x170045FB RID: 17915
		// (get) Token: 0x0600E5C4 RID: 58820 RVA: 0x00330503 File Offset: 0x0032E703
		internal ChartString First
		{
			get
			{
				if (base.Count > 0)
				{
					return this[0];
				}
				return null;
			}
		}

		/// <summary>
		/// Get the last string
		/// </summary>
		// Token: 0x170045FC RID: 17916
		// (get) Token: 0x0600E5C5 RID: 58821 RVA: 0x00330517 File Offset: 0x0032E717
		internal ChartString Last
		{
			get
			{
				if (base.Count > 0)
				{
					return this[base.Count - 1];
				}
				return null;
			}
		}

		/// <summary>
		/// Parent element
		/// </summary>
		// Token: 0x170045FD RID: 17917
		// (get) Token: 0x0600E5C6 RID: 58822 RVA: 0x00330532 File Offset: 0x0032E732
		// (set) Token: 0x0600E5C7 RID: 58823 RVA: 0x0033053A File Offset: 0x0032E73A
		internal ChartText Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		/// <summary>
		/// Create new instance of ChartStringCollection class
		/// </summary>
		/// <param name="parent">Parent element</param>
		// Token: 0x0600E5C8 RID: 58824 RVA: 0x00330543 File Offset: 0x0032E743
		internal ChartStringCollection(ChartText parent)
		{
			this.parent = parent;
		}

		/// <summary>
		///  Add new string to collection
		/// </summary>
		/// <param name="str">String to add</param>
		/// <returns>Index of added string</returns>
		// Token: 0x0600E5C9 RID: 58825 RVA: 0x00330554 File Offset: 0x0032E754
		internal int Add(ChartString str)
		{
			if (base.Count == 0)
			{
				str.IsFirst = true;
			}
			else
			{
				this.Last.IsLast = false;
			}
			str.IsLast = true;
			str.Parent = this;
			base.List.Add(str);
			return base.Count - 1;
		}

		/// <summary>
		/// Get next string after specified one
		/// </summary>
		/// <param name="str">String for search</param>
		/// <returns>Next string after specified one</returns>
		// Token: 0x0600E5CA RID: 58826 RVA: 0x003305A4 File Offset: 0x0032E7A4
		internal ChartString GetNext(ChartString str)
		{
			int num = base.List.IndexOf(str);
			if (num >= 0)
			{
				if (str.IsLast)
				{
					this.Add(new ChartString(str.Height));
				}
				return this[num + 1];
			}
			return null;
		}

		/// <summary>
		/// Get previous string before specified one
		/// </summary>
		/// <param name="str">String for search</param>
		/// <returns>Previous string before specified one</returns>
		// Token: 0x0600E5CB RID: 58827 RVA: 0x003305E8 File Offset: 0x0032E7E8
		internal ChartString GetPrevious(ChartString str)
		{
			int num = base.List.IndexOf(str);
			if (num > 0)
			{
				return this[num - 1];
			}
			return null;
		}

		/// <summary>
		/// Clone of this object
		/// </summary>
		/// <returns>New instance with the same fields</returns>
		// Token: 0x0600E5CC RID: 58828 RVA: 0x00330614 File Offset: 0x0032E814
		internal ChartStringCollection Clone()
		{
			ChartStringCollection chartStringCollection = new ChartStringCollection(null);
			foreach (object obj in this)
			{
				ChartString chartString = (ChartString)obj;
				chartStringCollection.Add(chartString.Clone());
			}
			return chartStringCollection;
		}

		/// <summary>
		/// Parent element
		/// </summary>
		// Token: 0x04004218 RID: 16920
		private ChartText parent;
	}
}
