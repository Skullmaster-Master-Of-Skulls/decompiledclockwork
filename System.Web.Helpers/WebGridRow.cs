using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Web.Helpers.Resources;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Helpers
{
	/// <summary>Represents a row in a <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
	// Token: 0x02000022 RID: 34
	public class WebGridRow : DynamicObject, IEnumerable<object>, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Helpers.WebGridRow" /> class using the specified <see cref="T:System.Web.Helpers.WebGrid" /> instance, row value, and index.</summary>
		/// <param name="webGrid">The <see cref="T:System.Web.Helpers.WebGrid" /> instance that contains the row.</param>
		/// <param name="value">An object that contains a property member for each value in the row.</param>
		/// <param name="rowIndex">The index of the row.</param>
		// Token: 0x060001A0 RID: 416 RVA: 0x00008638 File Offset: 0x00006838
		public WebGridRow(WebGrid webGrid, object value, int rowIndex)
		{
			this._grid = webGrid;
			this._value = value;
			this._rowIndex = rowIndex;
			this._dynamic = value as IDynamicMetaObjectProvider;
		}

		/// <summary>Gets an object that contains a property member for each value in the row.</summary>
		/// <returns>An object that contains each value in the row as a property.</returns>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00008661 File Offset: 0x00006861
		[Dynamic]
		public dynamic Value
		{
			[return: Dynamic]
			get
			{
				return this._value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Helpers.WebGrid" /> instance that the row belongs to.</summary>
		/// <returns>The <see cref="T:System.Web.Helpers.WebGrid" /> instance that contains the row.</returns>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00008669 File Offset: 0x00006869
		public WebGrid WebGrid
		{
			get
			{
				return this._grid;
			}
		}

		/// <summary>Returns the value that has the specified name in the <see cref="T:System.Web.Helpers.WebGridRow" /> instance.</summary>
		/// <returns>The specified value.</returns>
		/// <param name="name">The name of the value in the row to return.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is Nothing or empty.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="name" /> specifies a value that does not exist.</exception>
		// Token: 0x17000073 RID: 115
		public object this[string name]
		{
			get
			{
				if (string.IsNullOrEmpty(name))
				{
					throw new ArgumentException(CommonResources.Argument_Cannot_Be_Null_Or_Empty, "name");
				}
				object obj = null;
				if (!this.TryGetMember(name, out obj))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, HelpersResources.WebGrid_ColumnNotFound, new object[] { name }));
				}
				return obj;
			}
		}

		/// <summary>Returns the value at the specified index in the <see cref="T:System.Web.Helpers.WebGridRow" /> instance.</summary>
		/// <returns>The value at the specified index.</returns>
		/// <param name="index">The zero-based index of the value in the row to return.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0 or greater than or equal to the number of values in the row.</exception>
		// Token: 0x17000074 RID: 116
		public object this[int index]
		{
			get
			{
				if (index < 0 || index >= this._grid.ColumnNames.Count<string>())
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.Skip<object>(index).First<object>();
			}
		}

		/// <summary>Returns an enumerator that can be used to iterate through a collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x060001A5 RID: 421 RVA: 0x000086F8 File Offset: 0x000068F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>Returns an enumerator that can be used to iterate through the values of the <see cref="T:System.Web.Helpers.WebGridRow" /> instance.</summary>
		/// <returns>An enumerator that can be used to iterate through the values of the row.</returns>
		// Token: 0x060001A6 RID: 422 RVA: 0x0000870C File Offset: 0x0000690C
		public IEnumerator<object> GetEnumerator()
		{
			if (this._values == null)
			{
				this._values = this._grid.ColumnNames.Select<string, object>((string c) => WebGrid.GetMember(this, c));
			}
			return this._values.GetEnumerator();
		}

		/// <summary>Returns an HTML element (a link) that users can use to select the row.</summary>
		/// <returns>The link that users can click to select the row.</returns>
		/// <param name="text">The inner text of the link element. If <paramref name="text" /> is empty or null, "Select" is used.</param>
		// Token: 0x060001A7 RID: 423 RVA: 0x00008755 File Offset: 0x00006955
		public IHtmlString GetSelectLink(string text = null)
		{
			if (string.IsNullOrEmpty(text))
			{
				text = HelpersResources.WebGrid_SelectLinkText;
			}
			return WebGridRenderer.GridLink(this._grid, this.GetSelectUrl(), text);
		}

		/// <summary>Returns the URL that can be used to select the row.</summary>
		/// <returns>The URL that is used to select a row.</returns>
		// Token: 0x060001A8 RID: 424 RVA: 0x00008778 File Offset: 0x00006978
		public string GetSelectUrl()
		{
			NameValueCollection nameValueCollection = new NameValueCollection(1);
			nameValueCollection[this.WebGrid.SelectionFieldName] = ((long)this._rowIndex + 1L).ToString(CultureInfo.CurrentCulture);
			return this.WebGrid.GetPath(nameValueCollection, new string[0]);
		}

		/// <summary>Returns the value of a <see cref="T:System.Web.Helpers.WebGridRow" /> member that is described by the specified binder.</summary>
		/// <returns>true if the value of the item was successfully retrieved; otherwise, false.</returns>
		/// <param name="binder">The getter of the bound property member.</param>
		/// <param name="result">When this method returns, contains an object that holds the value of the item described by <paramref name="binder" />. This parameter is passed uninitialized.</param>
		// Token: 0x060001A9 RID: 425 RVA: 0x000087C8 File Offset: 0x000069C8
		public override bool TryGetMember(GetMemberBinder binder, out object result)
		{
			result = null;
			return this.TryGetRowIndex(binder.Name, out result) || (this._dynamic != null && DynamicHelper.TryGetMemberValue(this._dynamic, binder, out result)) || WebGridRow.TryGetComplexMember(this._value, binder.Name, out result);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00008814 File Offset: 0x00006A14
		internal bool TryGetMember(string memberName, out object result)
		{
			result = null;
			return this.TryGetRowIndex(memberName, out result) || (this._dynamic != null && DynamicHelper.TryGetMemberValue(this._dynamic, memberName, out result)) || WebGridRow.TryGetComplexMember(this._value, memberName, out result);
		}

		/// <summary>Returns a string that represents all of the values of the <see cref="T:System.Web.Helpers.WebGridRow" /> instance.</summary>
		/// <returns>A string that represents the row's values.</returns>
		// Token: 0x060001AB RID: 427 RVA: 0x0000884B File Offset: 0x00006A4B
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00008858 File Offset: 0x00006A58
		private bool TryGetRowIndex(string memberName, out object result)
		{
			result = null;
			if (string.IsNullOrEmpty(memberName))
			{
				return false;
			}
			if (memberName == "ROW")
			{
				result = this._rowIndex;
				return true;
			}
			return false;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00008884 File Offset: 0x00006A84
		private static bool TryGetComplexMember(object obj, string name, out object result)
		{
			result = null;
			string[] array = name.Split(new char[] { '.' });
			for (int i = 0; i < array.Length; i++)
			{
				if (obj == null || !WebGridRow.TryGetMember(obj, array[i], out result))
				{
					result = null;
					return false;
				}
				obj = result;
			}
			return true;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000088D0 File Offset: 0x00006AD0
		private static bool TryGetMember(object obj, string name, out object result)
		{
			PropertyInfo property = obj.GetType().GetProperty(name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			if (property != null && property.GetIndexParameters().Length == 0)
			{
				result = property.GetValue(obj, null);
				return true;
			}
			result = null;
			return false;
		}

		// Token: 0x04000087 RID: 135
		private const string RowIndexMemberName = "ROW";

		// Token: 0x04000088 RID: 136
		private const BindingFlags BindFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

		// Token: 0x04000089 RID: 137
		private WebGrid _grid;

		// Token: 0x0400008A RID: 138
		private IDynamicMetaObjectProvider _dynamic;

		// Token: 0x0400008B RID: 139
		private int _rowIndex;

		// Token: 0x0400008C RID: 140
		private object _value;

		// Token: 0x0400008D RID: 141
		[Dynamic(new bool[] { false, true })]
		private IEnumerable<dynamic> _values;
	}
}
