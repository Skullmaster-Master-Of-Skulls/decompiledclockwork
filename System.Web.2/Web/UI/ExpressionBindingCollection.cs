using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x020003F2 RID: 1010
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ExpressionBindingCollection : ICollection, IEnumerable
	{
		// Token: 0x060031EE RID: 12782 RVA: 0x000DBCDE File Offset: 0x000DACDE
		public ExpressionBindingCollection()
		{
			this.bindings = new Hashtable(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060031EF RID: 12783 RVA: 0x000DBCF6 File Offset: 0x000DACF6
		public int Count
		{
			get
			{
				return this.bindings.Count;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060031F0 RID: 12784 RVA: 0x000DBD03 File Offset: 0x000DAD03
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060031F1 RID: 12785 RVA: 0x000DBD06 File Offset: 0x000DAD06
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060031F2 RID: 12786 RVA: 0x000DBD0C File Offset: 0x000DAD0C
		public ICollection RemovedBindings
		{
			get
			{
				if (this.removedBindings != null)
				{
					ICollection keys = this.removedBindings.Keys;
					int count = keys.Count;
					string[] array = new string[count];
					int num = 0;
					foreach (object obj in keys)
					{
						string text = (string)obj;
						array[num++] = text;
					}
					this.removedBindings.Clear();
					return array;
				}
				return new string[0];
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060031F3 RID: 12787 RVA: 0x000DBDA8 File Offset: 0x000DADA8
		private Hashtable RemovedBindingsTable
		{
			get
			{
				if (this.removedBindings == null)
				{
					this.removedBindings = new Hashtable(StringComparer.OrdinalIgnoreCase);
				}
				return this.removedBindings;
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x000DBDC8 File Offset: 0x000DADC8
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000AFE RID: 2814
		public ExpressionBinding this[string propertyName]
		{
			get
			{
				object obj = this.bindings[propertyName];
				if (obj != null)
				{
					return (ExpressionBinding)obj;
				}
				return null;
			}
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060031F6 RID: 12790 RVA: 0x000DBDF1 File Offset: 0x000DADF1
		// (remove) Token: 0x060031F7 RID: 12791 RVA: 0x000DBE0A File Offset: 0x000DAE0A
		public event EventHandler Changed
		{
			add
			{
				this.changedEvent = (EventHandler)Delegate.Combine(this.changedEvent, value);
			}
			remove
			{
				this.changedEvent = (EventHandler)Delegate.Remove(this.changedEvent, value);
			}
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x000DBE23 File Offset: 0x000DAE23
		public void Add(ExpressionBinding binding)
		{
			this.bindings[binding.PropertyName] = binding;
			this.RemovedBindingsTable.Remove(binding.PropertyName);
			this.OnChanged();
		}

		// Token: 0x060031F9 RID: 12793 RVA: 0x000DBE4E File Offset: 0x000DAE4E
		public bool Contains(string propName)
		{
			return this.bindings.Contains(propName);
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x000DBE5C File Offset: 0x000DAE5C
		public void Clear()
		{
			ICollection keys = this.bindings.Keys;
			if (keys.Count != 0 && this.removedBindings == null)
			{
				Hashtable removedBindingsTable = this.RemovedBindingsTable;
			}
			foreach (object obj in keys)
			{
				string text = (string)obj;
				this.removedBindings[text] = string.Empty;
			}
			this.bindings.Clear();
			this.OnChanged();
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x000DBEF0 File Offset: 0x000DAEF0
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x000DBF20 File Offset: 0x000DAF20
		public void CopyTo(ExpressionBinding[] array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x000DBF50 File Offset: 0x000DAF50
		public IEnumerator GetEnumerator()
		{
			return this.bindings.Values.GetEnumerator();
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x000DBF62 File Offset: 0x000DAF62
		private void OnChanged()
		{
			if (this.changedEvent != null)
			{
				this.changedEvent(this, EventArgs.Empty);
			}
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x000DBF7D File Offset: 0x000DAF7D
		public void Remove(string propertyName)
		{
			this.Remove(propertyName, true);
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x000DBF87 File Offset: 0x000DAF87
		public void Remove(ExpressionBinding binding)
		{
			this.Remove(binding.PropertyName, true);
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x000DBF96 File Offset: 0x000DAF96
		public void Remove(string propertyName, bool addToRemovedList)
		{
			if (this.Contains(propertyName))
			{
				if (addToRemovedList && this.bindings.Contains(propertyName))
				{
					this.RemovedBindingsTable[propertyName] = string.Empty;
				}
				this.bindings.Remove(propertyName);
				this.OnChanged();
			}
		}

		// Token: 0x040022EA RID: 8938
		private EventHandler changedEvent;

		// Token: 0x040022EB RID: 8939
		private Hashtable bindings;

		// Token: 0x040022EC RID: 8940
		private Hashtable removedBindings;
	}
}
