using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Threading;

namespace System.Data
{
	// Token: 0x0200007D RID: 125
	[DefaultEvent("CollectionChanged")]
	[DefaultProperty("Table")]
	[Editor("Microsoft.VSDesigner.Data.Design.DataRelationCollectionEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class DataRelationCollection : InternalDataCollectionBase
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x001F23F8 File Offset: 0x001F17F8
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x170000D8 RID: 216
		public abstract DataRelation this[int index] { get; }

		// Token: 0x170000D9 RID: 217
		public abstract DataRelation this[string name] { get; }

		// Token: 0x0600071F RID: 1823 RVA: 0x001F2418 File Offset: 0x001F1818
		public void Add(DataRelation relation)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataRelationCollection.Add|API> %d#, relation=%d\n", this.ObjectID, (relation != null) ? relation.ObjectID : 0);
			try
			{
				if (this.inTransition != relation)
				{
					this.inTransition = relation;
					try
					{
						this.OnCollectionChanging(new CollectionChangeEventArgs(CollectionChangeAction.Add, relation));
						this.AddCore(relation);
						this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, relation));
					}
					finally
					{
						this.inTransition = null;
					}
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x001F24C8 File Offset: 0x001F18C8
		public virtual void AddRange(DataRelation[] relations)
		{
			if (relations != null)
			{
				foreach (DataRelation dataRelation in relations)
				{
					if (dataRelation != null)
					{
						this.Add(dataRelation);
					}
				}
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x001F24F8 File Offset: 0x001F18F8
		public virtual DataRelation Add(string name, DataColumn[] parentColumns, DataColumn[] childColumns)
		{
			DataRelation dataRelation = new DataRelation(name, parentColumns, childColumns);
			this.Add(dataRelation);
			return dataRelation;
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x001F2518 File Offset: 0x001F1918
		public virtual DataRelation Add(string name, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints)
		{
			DataRelation dataRelation = new DataRelation(name, parentColumns, childColumns, createConstraints);
			this.Add(dataRelation);
			return dataRelation;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x001F2538 File Offset: 0x001F1938
		public virtual DataRelation Add(DataColumn[] parentColumns, DataColumn[] childColumns)
		{
			DataRelation dataRelation = new DataRelation(null, parentColumns, childColumns);
			this.Add(dataRelation);
			return dataRelation;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x001F2558 File Offset: 0x001F1958
		public virtual DataRelation Add(string name, DataColumn parentColumn, DataColumn childColumn)
		{
			DataRelation dataRelation = new DataRelation(name, parentColumn, childColumn);
			this.Add(dataRelation);
			return dataRelation;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x001F2578 File Offset: 0x001F1978
		public virtual DataRelation Add(string name, DataColumn parentColumn, DataColumn childColumn, bool createConstraints)
		{
			DataRelation dataRelation = new DataRelation(name, parentColumn, childColumn, createConstraints);
			this.Add(dataRelation);
			return dataRelation;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x001F2598 File Offset: 0x001F1998
		public virtual DataRelation Add(DataColumn parentColumn, DataColumn childColumn)
		{
			DataRelation dataRelation = new DataRelation(null, parentColumn, childColumn);
			this.Add(dataRelation);
			return dataRelation;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x001F25B8 File Offset: 0x001F19B8
		protected virtual void AddCore(DataRelation relation)
		{
			Bid.Trace("<ds.DataRelationCollection.AddCore|INFO> %d#, relation=%d\n", this.ObjectID, (relation != null) ? relation.ObjectID : 0);
			if (relation == null)
			{
				throw ExceptionBuilder.ArgumentNull("relation");
			}
			relation.CheckState();
			DataSet dataSet = this.GetDataSet();
			if (relation.DataSet == dataSet)
			{
				throw ExceptionBuilder.RelationAlreadyInTheDataSet();
			}
			if (relation.DataSet != null)
			{
				throw ExceptionBuilder.RelationAlreadyInOtherDataSet();
			}
			if (relation.ChildTable.Locale.LCID != relation.ParentTable.Locale.LCID || relation.ChildTable.CaseSensitive != relation.ParentTable.CaseSensitive)
			{
				throw ExceptionBuilder.CaseLocaleMismatch();
			}
			if (relation.Nested)
			{
				relation.CheckNamespaceValidityForNestedRelations(relation.ParentTable.Namespace);
				relation.ValidateMultipleNestedRelations();
				relation.ParentTable.ElementColumnCount++;
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000728 RID: 1832 RVA: 0x001F2698 File Offset: 0x001F1A98
		// (remove) Token: 0x06000729 RID: 1833 RVA: 0x001F26D8 File Offset: 0x001F1AD8
		[ResDescription("collectionChangedEventDescr")]
		public event CollectionChangeEventHandler CollectionChanged
		{
			add
			{
				Bid.Trace("<ds.DataRelationCollection.add_CollectionChanged|API> %d#\n", this.ObjectID);
				this.onCollectionChangedDelegate = (CollectionChangeEventHandler)Delegate.Combine(this.onCollectionChangedDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataRelationCollection.remove_CollectionChanged|API> %d#\n", this.ObjectID);
				this.onCollectionChangedDelegate = (CollectionChangeEventHandler)Delegate.Remove(this.onCollectionChangedDelegate, value);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600072A RID: 1834 RVA: 0x001F2718 File Offset: 0x001F1B18
		// (remove) Token: 0x0600072B RID: 1835 RVA: 0x001F2758 File Offset: 0x001F1B58
		internal event CollectionChangeEventHandler CollectionChanging
		{
			add
			{
				Bid.Trace("<ds.DataRelationCollection.add_CollectionChanging|INFO> %d#\n", this.ObjectID);
				this.onCollectionChangingDelegate = (CollectionChangeEventHandler)Delegate.Combine(this.onCollectionChangingDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataRelationCollection.remove_CollectionChanging|INFO> %d#\n", this.ObjectID);
				this.onCollectionChangingDelegate = (CollectionChangeEventHandler)Delegate.Remove(this.onCollectionChangingDelegate, value);
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x001F2798 File Offset: 0x001F1B98
		internal string AssignName()
		{
			string text = this.MakeName(this.defaultNameIndex);
			this.defaultNameIndex++;
			return text;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x001F27C8 File Offset: 0x001F1BC8
		public virtual void Clear()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataRelationCollection.Clear|API> %d#\n", this.ObjectID);
			try
			{
				int count = this.Count;
				this.OnCollectionChanging(InternalDataCollectionBase.RefreshEventArgs);
				for (int i = count - 1; i >= 0; i--)
				{
					this.inTransition = this[i];
					this.RemoveCore(this.inTransition);
				}
				this.OnCollectionChanged(InternalDataCollectionBase.RefreshEventArgs);
				this.inTransition = null;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x001F2858 File Offset: 0x001F1C58
		public virtual bool Contains(string name)
		{
			return this.InternalIndexOf(name) >= 0;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x001F2878 File Offset: 0x001F1C78
		public void CopyTo(DataRelation[] array, int index)
		{
			if (array == null)
			{
				throw ExceptionBuilder.ArgumentNull("array");
			}
			if (index < 0)
			{
				throw ExceptionBuilder.ArgumentOutOfRange("index");
			}
			ArrayList list = this.List;
			if (array.Length - index < list.Count)
			{
				throw ExceptionBuilder.InvalidOffsetLength();
			}
			for (int i = 0; i < list.Count; i++)
			{
				array[index + i] = (DataRelation)list[i];
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x001F28E8 File Offset: 0x001F1CE8
		public virtual int IndexOf(DataRelation relation)
		{
			int count = this.List.Count;
			for (int i = 0; i < count; i++)
			{
				if (relation == (DataRelation)this.List[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x001F2928 File Offset: 0x001F1D28
		public virtual int IndexOf(string relationName)
		{
			int num = this.InternalIndexOf(relationName);
			if (num >= 0)
			{
				return num;
			}
			return -1;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x001F2948 File Offset: 0x001F1D48
		internal int InternalIndexOf(string name)
		{
			int num = -1;
			if (name != null && 0 < name.Length)
			{
				int count = this.List.Count;
				for (int i = 0; i < count; i++)
				{
					DataRelation dataRelation = (DataRelation)this.List[i];
					int num2 = base.NamesEqual(dataRelation.RelationName, name, false, this.GetDataSet().Locale);
					if (num2 == 1)
					{
						return i;
					}
					if (num2 == -1)
					{
						num = ((num == -1) ? i : (-2));
					}
				}
			}
			return num;
		}

		// Token: 0x06000733 RID: 1843
		protected abstract DataSet GetDataSet();

		// Token: 0x06000734 RID: 1844 RVA: 0x001F29C8 File Offset: 0x001F1DC8
		private string MakeName(int index)
		{
			if (1 == index)
			{
				return "Relation1";
			}
			return "Relation" + index.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x001F29F8 File Offset: 0x001F1DF8
		protected virtual void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
			if (this.onCollectionChangedDelegate != null)
			{
				Bid.Trace("<ds.DataRelationCollection.OnCollectionChanged|INFO> %d#\n", this.ObjectID);
				this.onCollectionChangedDelegate(this, ccevent);
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x001F2A38 File Offset: 0x001F1E38
		protected virtual void OnCollectionChanging(CollectionChangeEventArgs ccevent)
		{
			if (this.onCollectionChangingDelegate != null)
			{
				Bid.Trace("<ds.DataRelationCollection.OnCollectionChanging|INFO> %d#\n", this.ObjectID);
				this.onCollectionChangingDelegate(this, ccevent);
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x001F2A78 File Offset: 0x001F1E78
		internal void RegisterName(string name)
		{
			Bid.Trace("<ds.DataRelationCollection.RegisterName|INFO> %d#, name='%ls'\n", this.ObjectID, name);
			CultureInfo locale = this.GetDataSet().Locale;
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				if (base.NamesEqual(name, this[i].RelationName, true, locale) != 0)
				{
					throw ExceptionBuilder.DuplicateRelation(this[i].RelationName);
				}
			}
			if (base.NamesEqual(name, this.MakeName(this.defaultNameIndex), true, locale) != 0)
			{
				this.defaultNameIndex++;
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x001F2B08 File Offset: 0x001F1F08
		public virtual bool CanRemove(DataRelation relation)
		{
			return relation != null && relation.DataSet == this.GetDataSet();
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x001F2B38 File Offset: 0x001F1F38
		public void Remove(DataRelation relation)
		{
			Bid.Trace("<ds.DataRelationCollection.Remove|API> %d#, relation=%d\n", this.ObjectID, (relation != null) ? relation.ObjectID : 0);
			if (this.inTransition == relation)
			{
				return;
			}
			this.inTransition = relation;
			try
			{
				this.OnCollectionChanging(new CollectionChangeEventArgs(CollectionChangeAction.Remove, relation));
				this.RemoveCore(relation);
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, relation));
			}
			finally
			{
				this.inTransition = null;
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x001F2BC8 File Offset: 0x001F1FC8
		public void RemoveAt(int index)
		{
			DataRelation dataRelation = this[index];
			if (dataRelation == null)
			{
				throw ExceptionBuilder.RelationOutOfRange(index);
			}
			this.Remove(dataRelation);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x001F2BF8 File Offset: 0x001F1FF8
		public void Remove(string name)
		{
			DataRelation dataRelation = this[name];
			if (dataRelation == null)
			{
				throw ExceptionBuilder.RelationNotInTheDataSet(name);
			}
			this.Remove(dataRelation);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x001F2C28 File Offset: 0x001F2028
		protected virtual void RemoveCore(DataRelation relation)
		{
			Bid.Trace("<ds.DataRelationCollection.RemoveCore|INFO> %d#, relation=%d\n", this.ObjectID, (relation != null) ? relation.ObjectID : 0);
			if (relation == null)
			{
				throw ExceptionBuilder.ArgumentNull("relation");
			}
			DataSet dataSet = this.GetDataSet();
			if (relation.DataSet != dataSet)
			{
				throw ExceptionBuilder.RelationNotInTheDataSet(relation.RelationName);
			}
			if (relation.Nested)
			{
				relation.ParentTable.ElementColumnCount--;
				relation.ParentTable.Columns.UnregisterName(relation.ChildTable.TableName);
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x001F2CB8 File Offset: 0x001F20B8
		internal void UnregisterName(string name)
		{
			Bid.Trace("<ds.DataRelationCollection.UnregisterName|INFO> %d#, name='%ls'\n", this.ObjectID, name);
			if (base.NamesEqual(name, this.MakeName(this.defaultNameIndex - 1), true, this.GetDataSet().Locale) != 0)
			{
				do
				{
					this.defaultNameIndex--;
				}
				while (this.defaultNameIndex > 1 && !this.Contains(this.MakeName(this.defaultNameIndex - 1)));
			}
		}

		// Token: 0x04000736 RID: 1846
		private DataRelation inTransition;

		// Token: 0x04000737 RID: 1847
		private int defaultNameIndex = 1;

		// Token: 0x04000738 RID: 1848
		private CollectionChangeEventHandler onCollectionChangedDelegate;

		// Token: 0x04000739 RID: 1849
		private CollectionChangeEventHandler onCollectionChangingDelegate;

		// Token: 0x0400073A RID: 1850
		private static int _objectTypeCount;

		// Token: 0x0400073B RID: 1851
		private readonly int _objectID = Interlocked.Increment(ref DataRelationCollection._objectTypeCount);

		// Token: 0x0200007E RID: 126
		internal sealed class DataTableRelationCollection : DataRelationCollection
		{
			// Token: 0x0600073F RID: 1855 RVA: 0x001F2D58 File Offset: 0x001F2158
			internal DataTableRelationCollection(DataTable table, bool fParentCollection)
			{
				if (table == null)
				{
					throw ExceptionBuilder.RelationTableNull();
				}
				this.table = table;
				this.fParentCollection = fParentCollection;
				this.relations = new ArrayList();
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000740 RID: 1856 RVA: 0x001F2D98 File Offset: 0x001F2198
			protected override ArrayList List
			{
				get
				{
					return this.relations;
				}
			}

			// Token: 0x06000741 RID: 1857 RVA: 0x001F2DB8 File Offset: 0x001F21B8
			private void EnsureDataSet()
			{
				if (this.table.DataSet == null)
				{
					throw ExceptionBuilder.RelationTableWasRemoved();
				}
			}

			// Token: 0x06000742 RID: 1858 RVA: 0x001F2DD8 File Offset: 0x001F21D8
			protected override DataSet GetDataSet()
			{
				this.EnsureDataSet();
				return this.table.DataSet;
			}

			// Token: 0x170000DB RID: 219
			public override DataRelation this[int index]
			{
				get
				{
					if (index >= 0 && index < this.relations.Count)
					{
						return (DataRelation)this.relations[index];
					}
					throw ExceptionBuilder.RelationOutOfRange(index);
				}
			}

			// Token: 0x170000DC RID: 220
			public override DataRelation this[string name]
			{
				get
				{
					int num = base.InternalIndexOf(name);
					if (num == -2)
					{
						throw ExceptionBuilder.CaseInsensitiveNameConflict(name);
					}
					if (num >= 0)
					{
						return (DataRelation)this.List[num];
					}
					return null;
				}
			}

			// Token: 0x1400000A RID: 10
			// (add) Token: 0x06000745 RID: 1861 RVA: 0x001F2E78 File Offset: 0x001F2278
			// (remove) Token: 0x06000746 RID: 1862 RVA: 0x001F2EA8 File Offset: 0x001F22A8
			internal event CollectionChangeEventHandler RelationPropertyChanged
			{
				add
				{
					this.onRelationPropertyChangedDelegate = (CollectionChangeEventHandler)Delegate.Combine(this.onRelationPropertyChangedDelegate, value);
				}
				remove
				{
					this.onRelationPropertyChangedDelegate = (CollectionChangeEventHandler)Delegate.Remove(this.onRelationPropertyChangedDelegate, value);
				}
			}

			// Token: 0x06000747 RID: 1863 RVA: 0x001F2ED8 File Offset: 0x001F22D8
			internal void OnRelationPropertyChanged(CollectionChangeEventArgs ccevent)
			{
				if (!this.fParentCollection)
				{
					this.table.UpdatePropertyDescriptorCollectionCache();
				}
				if (this.onRelationPropertyChangedDelegate != null)
				{
					this.onRelationPropertyChangedDelegate(this, ccevent);
				}
			}

			// Token: 0x06000748 RID: 1864 RVA: 0x001F2F18 File Offset: 0x001F2318
			private void AddCache(DataRelation relation)
			{
				this.relations.Add(relation);
				if (!this.fParentCollection)
				{
					this.table.UpdatePropertyDescriptorCollectionCache();
				}
			}

			// Token: 0x06000749 RID: 1865 RVA: 0x001F2F48 File Offset: 0x001F2348
			protected override void AddCore(DataRelation relation)
			{
				if (this.fParentCollection)
				{
					if (relation.ChildTable != this.table)
					{
						throw ExceptionBuilder.ChildTableMismatch();
					}
				}
				else if (relation.ParentTable != this.table)
				{
					throw ExceptionBuilder.ParentTableMismatch();
				}
				this.GetDataSet().Relations.Add(relation);
				this.AddCache(relation);
			}

			// Token: 0x0600074A RID: 1866 RVA: 0x001F2FA8 File Offset: 0x001F23A8
			public override bool CanRemove(DataRelation relation)
			{
				if (!base.CanRemove(relation))
				{
					return false;
				}
				if (this.fParentCollection)
				{
					if (relation.ChildTable != this.table)
					{
						return false;
					}
				}
				else if (relation.ParentTable != this.table)
				{
					return false;
				}
				return true;
			}

			// Token: 0x0600074B RID: 1867 RVA: 0x001F2FF8 File Offset: 0x001F23F8
			private void RemoveCache(DataRelation relation)
			{
				for (int i = 0; i < this.relations.Count; i++)
				{
					if (relation == this.relations[i])
					{
						this.relations.RemoveAt(i);
						if (!this.fParentCollection)
						{
							this.table.UpdatePropertyDescriptorCollectionCache();
						}
						return;
					}
				}
				throw ExceptionBuilder.RelationDoesNotExist();
			}

			// Token: 0x0600074C RID: 1868 RVA: 0x001F3058 File Offset: 0x001F2458
			protected override void RemoveCore(DataRelation relation)
			{
				if (this.fParentCollection)
				{
					if (relation.ChildTable != this.table)
					{
						throw ExceptionBuilder.ChildTableMismatch();
					}
				}
				else if (relation.ParentTable != this.table)
				{
					throw ExceptionBuilder.ParentTableMismatch();
				}
				this.GetDataSet().Relations.Remove(relation);
				this.RemoveCache(relation);
			}

			// Token: 0x0400073C RID: 1852
			private readonly DataTable table;

			// Token: 0x0400073D RID: 1853
			private readonly ArrayList relations;

			// Token: 0x0400073E RID: 1854
			private readonly bool fParentCollection;

			// Token: 0x0400073F RID: 1855
			private CollectionChangeEventHandler onRelationPropertyChangedDelegate;
		}

		// Token: 0x0200007F RID: 127
		internal sealed class DataSetRelationCollection : DataRelationCollection
		{
			// Token: 0x0600074D RID: 1869 RVA: 0x001F30B8 File Offset: 0x001F24B8
			internal DataSetRelationCollection(DataSet dataSet)
			{
				if (dataSet == null)
				{
					throw ExceptionBuilder.RelationDataSetNull();
				}
				this.dataSet = dataSet;
				this.relations = new ArrayList();
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x0600074E RID: 1870 RVA: 0x001F30E8 File Offset: 0x001F24E8
			protected override ArrayList List
			{
				get
				{
					return this.relations;
				}
			}

			// Token: 0x0600074F RID: 1871 RVA: 0x001F3108 File Offset: 0x001F2508
			public override void AddRange(DataRelation[] relations)
			{
				if (this.dataSet.fInitInProgress)
				{
					this.delayLoadingRelations = relations;
					return;
				}
				if (relations != null)
				{
					foreach (DataRelation dataRelation in relations)
					{
						if (dataRelation != null)
						{
							base.Add(dataRelation);
						}
					}
				}
			}

			// Token: 0x06000750 RID: 1872 RVA: 0x001F3158 File Offset: 0x001F2558
			public override void Clear()
			{
				base.Clear();
				if (this.dataSet.fInitInProgress && this.delayLoadingRelations != null)
				{
					this.delayLoadingRelations = null;
				}
			}

			// Token: 0x06000751 RID: 1873 RVA: 0x001F3188 File Offset: 0x001F2588
			protected override DataSet GetDataSet()
			{
				return this.dataSet;
			}

			// Token: 0x170000DE RID: 222
			public override DataRelation this[int index]
			{
				get
				{
					if (index >= 0 && index < this.relations.Count)
					{
						return (DataRelation)this.relations[index];
					}
					throw ExceptionBuilder.RelationOutOfRange(index);
				}
			}

			// Token: 0x170000DF RID: 223
			public override DataRelation this[string name]
			{
				get
				{
					int num = base.InternalIndexOf(name);
					if (num == -2)
					{
						throw ExceptionBuilder.CaseInsensitiveNameConflict(name);
					}
					if (num >= 0)
					{
						return (DataRelation)this.List[num];
					}
					return null;
				}
			}

			// Token: 0x06000754 RID: 1876 RVA: 0x001F3228 File Offset: 0x001F2628
			protected override void AddCore(DataRelation relation)
			{
				base.AddCore(relation);
				if (relation.ChildTable.DataSet != this.dataSet || relation.ParentTable.DataSet != this.dataSet)
				{
					throw ExceptionBuilder.ForeignRelation();
				}
				relation.CheckState();
				if (relation.Nested)
				{
					relation.CheckNestedRelations();
				}
				if (relation.relationName.Length == 0)
				{
					relation.relationName = base.AssignName();
				}
				else
				{
					base.RegisterName(relation.relationName);
				}
				DataKey childKey = relation.ChildKey;
				for (int i = 0; i < this.relations.Count; i++)
				{
					if (childKey.ColumnsEqual(((DataRelation)this.relations[i]).ChildKey) && relation.ParentKey.ColumnsEqual(((DataRelation)this.relations[i]).ParentKey))
					{
						throw ExceptionBuilder.RelationAlreadyExists();
					}
				}
				this.relations.Add(relation);
				((DataRelationCollection.DataTableRelationCollection)relation.ParentTable.ChildRelations).Add(relation);
				((DataRelationCollection.DataTableRelationCollection)relation.ChildTable.ParentRelations).Add(relation);
				relation.SetDataSet(this.dataSet);
				relation.ChildKey.GetSortIndex().AddRef();
				if (relation.Nested)
				{
					relation.ChildTable.CacheNestedParent();
				}
				ForeignKeyConstraint foreignKeyConstraint = relation.ChildTable.Constraints.FindForeignKeyConstraint(relation.ParentColumnsReference, relation.ChildColumnsReference);
				if (relation.createConstraints && foreignKeyConstraint == null)
				{
					relation.ChildTable.Constraints.Add(foreignKeyConstraint = new ForeignKeyConstraint(relation.ParentColumnsReference, relation.ChildColumnsReference));
					try
					{
						foreignKeyConstraint.ConstraintName = relation.RelationName;
					}
					catch (Exception ex)
					{
						if (!ADP.IsCatchableExceptionType(ex))
						{
							throw;
						}
						ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
					}
				}
				UniqueConstraint uniqueConstraint = relation.ParentTable.Constraints.FindKeyConstraint(relation.ParentColumnsReference);
				relation.SetParentKeyConstraint(uniqueConstraint);
				relation.SetChildKeyConstraint(foreignKeyConstraint);
			}

			// Token: 0x06000755 RID: 1877 RVA: 0x001F3428 File Offset: 0x001F2828
			protected override void RemoveCore(DataRelation relation)
			{
				base.RemoveCore(relation);
				this.dataSet.OnRemoveRelationHack(relation);
				relation.SetDataSet(null);
				relation.ChildKey.GetSortIndex().RemoveRef();
				if (relation.Nested)
				{
					relation.ChildTable.CacheNestedParent();
				}
				for (int i = 0; i < this.relations.Count; i++)
				{
					if (relation == this.relations[i])
					{
						this.relations.RemoveAt(i);
						((DataRelationCollection.DataTableRelationCollection)relation.ParentTable.ChildRelations).Remove(relation);
						((DataRelationCollection.DataTableRelationCollection)relation.ChildTable.ParentRelations).Remove(relation);
						if (relation.Nested)
						{
							relation.ChildTable.CacheNestedParent();
						}
						base.UnregisterName(relation.RelationName);
						relation.SetParentKeyConstraint(null);
						relation.SetChildKeyConstraint(null);
						return;
					}
				}
				throw ExceptionBuilder.RelationDoesNotExist();
			}

			// Token: 0x06000756 RID: 1878 RVA: 0x001F3518 File Offset: 0x001F2918
			internal void FinishInitRelations()
			{
				if (this.delayLoadingRelations == null)
				{
					return;
				}
				for (int i = 0; i < this.delayLoadingRelations.Length; i++)
				{
					DataRelation dataRelation = this.delayLoadingRelations[i];
					if (dataRelation.parentColumnNames == null || dataRelation.childColumnNames == null)
					{
						base.Add(dataRelation);
					}
					else
					{
						int num = dataRelation.parentColumnNames.Length;
						DataColumn[] array = new DataColumn[num];
						DataColumn[] array2 = new DataColumn[num];
						for (int j = 0; j < num; j++)
						{
							if (dataRelation.parentTableNamespace == null)
							{
								array[j] = this.dataSet.Tables[dataRelation.parentTableName].Columns[dataRelation.parentColumnNames[j]];
							}
							else
							{
								array[j] = this.dataSet.Tables[dataRelation.parentTableName, dataRelation.parentTableNamespace].Columns[dataRelation.parentColumnNames[j]];
							}
							if (dataRelation.childTableNamespace == null)
							{
								array2[j] = this.dataSet.Tables[dataRelation.childTableName].Columns[dataRelation.childColumnNames[j]];
							}
							else
							{
								array2[j] = this.dataSet.Tables[dataRelation.childTableName, dataRelation.childTableNamespace].Columns[dataRelation.childColumnNames[j]];
							}
						}
						base.Add(new DataRelation(dataRelation.relationName, array, array2, false)
						{
							Nested = dataRelation.nested
						});
					}
				}
				this.delayLoadingRelations = null;
			}

			// Token: 0x04000740 RID: 1856
			private readonly DataSet dataSet;

			// Token: 0x04000741 RID: 1857
			private readonly ArrayList relations;

			// Token: 0x04000742 RID: 1858
			private DataRelation[] delayLoadingRelations;
		}
	}
}
