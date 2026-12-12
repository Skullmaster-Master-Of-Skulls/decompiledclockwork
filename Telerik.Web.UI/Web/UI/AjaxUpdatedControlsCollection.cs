using System;
using System.Collections;
using System.ComponentModel;
using System.Text;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>A collection of the controls that are updated by the AjaxManager.</summary>
	// Token: 0x02000FCB RID: 4043
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public class AjaxUpdatedControlsCollection : CollectionBase
	{
		/// <summary>The default indexer of the collection.</summary>
		// Token: 0x170031B4 RID: 12724
		public AjaxUpdatedControl this[int index]
		{
			get
			{
				return base.List[index] as AjaxUpdatedControl;
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06009CF9 RID: 40185 RVA: 0x0022EFF0 File Offset: 0x0022D1F0
		internal string SerializeToJavascript(RadAjaxManager manager)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			int num = base.Count;
			foreach (object obj in this)
			{
				AjaxUpdatedControl ajaxUpdatedControl = (AjaxUpdatedControl)obj;
				stringBuilder.AppendFormat("{0}", ajaxUpdatedControl.SerializeToJavascript(manager));
				if (num > 1)
				{
					stringBuilder.Append(",");
				}
				num--;
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		/// <summary>Adds an item to the collection</summary>
		// Token: 0x06009CFA RID: 40186 RVA: 0x0022F094 File Offset: 0x0022D294
		public int Add(AjaxUpdatedControl newItem)
		{
			int num = this.IndexOf(newItem);
			if (num != -1)
			{
				base.RemoveAt(num);
			}
			return base.List.Add(newItem);
		}

		/// <summary>Removes the specified item from the collection</summary>
		// Token: 0x06009CFB RID: 40187 RVA: 0x0022F0C0 File Offset: 0x0022D2C0
		public void Remove(AjaxUpdatedControl updatedControl)
		{
			base.List.Remove(updatedControl);
		}

		/// <summary>Checks wether the collection contains the specified item.</summary>
		// Token: 0x06009CFC RID: 40188 RVA: 0x0022F0CE File Offset: 0x0022D2CE
		public bool Contains(AjaxUpdatedControl updatedControl)
		{
			return base.List.Contains(updatedControl);
		}

		/// <summary>Gets the index of the specified item in the collection.</summary>
		// Token: 0x06009CFD RID: 40189 RVA: 0x0022F0DC File Offset: 0x0022D2DC
		public int IndexOf(AjaxUpdatedControl updatedControl)
		{
			return base.List.IndexOf(updatedControl);
		}

		/// <summary>Inserts an item at the specified index in the collection.</summary>
		// Token: 0x06009CFE RID: 40190 RVA: 0x0022F0EA File Offset: 0x0022D2EA
		public void Insert(int index, AjaxUpdatedControl updatedControl)
		{
			base.List.Insert(index, updatedControl);
		}

		/// <summary>
		/// Adds a <see cref="T:Telerik.Web.UI.AjaxUpdatedControlsCollection" /> collection to the
		/// current collection
		/// </summary>
		/// <param name="controls">The <see cref="T:Telerik.Web.UI.AjaxUpdatedControlsCollection" /> collection.</param>
		// Token: 0x06009CFF RID: 40191 RVA: 0x0022F0FC File Offset: 0x0022D2FC
		public void AddRange(AjaxUpdatedControlsCollection controls)
		{
			foreach (object obj in controls)
			{
				AjaxUpdatedControl ajaxUpdatedControl = (AjaxUpdatedControl)obj;
				this.Add(ajaxUpdatedControl);
			}
		}
	}
}
