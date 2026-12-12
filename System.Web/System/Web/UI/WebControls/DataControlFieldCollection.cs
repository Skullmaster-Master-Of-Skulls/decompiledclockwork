using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.DataControlField" /> objects that are used by data-bound controls such as <see cref="T:System.Web.UI.WebControls.GridView" /> and <see cref="T:System.Web.UI.WebControls.DetailsView" />.</summary>
	// Token: 0x020003B4 RID: 948
	public sealed class DataControlFieldCollection : StateManagedCollection
	{
		/// <summary>Occurs when the fields in the collection change, usually as the result of a <see cref="M:System.Web.UI.StateManagedCollection.Clear" />, <see cref="M:System.Web.UI.WebControls.DataControlFieldCollection.Insert(System.Int32,System.Web.UI.WebControls.DataControlField)" />, <see cref="M:System.Web.UI.WebControls.DataControlFieldCollection.Remove(System.Web.UI.WebControls.DataControlField)" /> or <see cref="M:System.Web.UI.WebControls.DataControlFieldCollection.Add(System.Web.UI.WebControls.DataControlField)" /> method call. This event is also raised anytime a <see cref="T:System.Web.UI.WebControls.DataControlField" /> in the collection raises its <see langword="FieldChanged" /> event.</summary>
		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06002DCB RID: 11723 RVA: 0x000959AC File Offset: 0x00093BAC
		// (remove) Token: 0x06002DCC RID: 11724 RVA: 0x000959E4 File Offset: 0x00093BE4
		public event EventHandler FieldsChanged;

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.UI.WebControls.DataControlField" /> to retrieve from the collection. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.DataControlField" /> at the specified index in the collection.</returns>
		// Token: 0x17000D14 RID: 3348
		[Browsable(false)]
		public DataControlField this[int index]
		{
			get
			{
				return ((IList)this)[index] as DataControlField;
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object to the end of the collection.</summary>
		/// <param name="field">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to append to the collection. </param>
		// Token: 0x06002DCE RID: 11726 RVA: 0x00095A27 File Offset: 0x00093C27
		public void Add(DataControlField field)
		{
			((IList)this).Add(field);
		}

		/// <summary>Creates a copy of the current collection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> that contains a copy of each data control field in the current collection.</returns>
		// Token: 0x06002DCF RID: 11727 RVA: 0x00095A34 File Offset: 0x00093C34
		public DataControlFieldCollection CloneFields()
		{
			DataControlFieldCollection dataControlFieldCollection = new DataControlFieldCollection();
			foreach (object obj in this)
			{
				DataControlField dataControlField = (DataControlField)obj;
				dataControlFieldCollection.Add(dataControlField.CloneField());
			}
			return dataControlFieldCollection;
		}

		/// <summary>Determines whether the <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> collection contains a specific <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <param name="field">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to locate in the <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" />. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> contains the specified field; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002DD0 RID: 11728 RVA: 0x00095A94 File Offset: 0x00093C94
		public bool Contains(DataControlField field)
		{
			return ((IList)this).Contains(field);
		}

		/// <summary>Copies the entire <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> collection to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is multidimensional.-or-The number of fields in the source <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> collection is greater than the available space from <paramref name="index" /> to the end of the destination array.</exception>
		// Token: 0x06002DD1 RID: 11729 RVA: 0x00095A9D File Offset: 0x00093C9D
		public void CopyTo(DataControlField[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x00095AA8 File Offset: 0x00093CA8
		protected override object CreateKnownType(int index)
		{
			switch (index)
			{
			case 0:
				return new BoundField();
			case 1:
				return new ButtonField();
			case 2:
				return new CheckBoxField();
			case 3:
				return new CommandField();
			case 4:
				return new HyperLinkField();
			case 5:
				return new ImageField();
			case 6:
				return new TemplateField();
			default:
				throw new ArgumentOutOfRangeException(SR.GetString("DataControlFieldCollection_InvalidTypeIndex"));
			}
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x00095B12 File Offset: 0x00093D12
		protected override Type[] GetKnownTypes()
		{
			return DataControlFieldCollection.knownTypes;
		}

		/// <summary>Determines the index of a specific <see cref="T:System.Web.UI.WebControls.DataControlField" /> object in the collection.</summary>
		/// <param name="field">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to locate in the collection.</param>
		/// <returns>The index of the <paramref name="field" /> parameter, if it is found in the collection; otherwise, -1.</returns>
		// Token: 0x06002DD4 RID: 11732 RVA: 0x00095B19 File Offset: 0x00093D19
		public int IndexOf(DataControlField field)
		{
			return ((IList)this).IndexOf(field);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object into the <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which the <see cref="T:System.Web.UI.WebControls.DataControlField" /> is inserted. </param>
		/// <param name="field">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to insert. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than 0.- or -
		///         <paramref name="index" /> is greater than <see cref="P:System.Web.UI.StateManagedCollection.Count" />. </exception>
		// Token: 0x06002DD5 RID: 11733 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, DataControlField field)
		{
			((IList)this).Insert(index, field);
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x00095B2C File Offset: 0x00093D2C
		protected override void OnClearComplete()
		{
			this.OnFieldsChanged();
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x00095B2C File Offset: 0x00093D2C
		private void OnFieldChanged(object sender, EventArgs e)
		{
			this.OnFieldsChanged();
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x00095B34 File Offset: 0x00093D34
		private void OnFieldsChanged()
		{
			if (this.FieldsChanged != null)
			{
				this.FieldsChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x00095B50 File Offset: 0x00093D50
		protected override void OnInsertComplete(int index, object value)
		{
			DataControlField dataControlField = value as DataControlField;
			if (dataControlField != null)
			{
				dataControlField.FieldChanged += this.OnFieldChanged;
			}
			this.OnFieldsChanged();
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x00095B80 File Offset: 0x00093D80
		protected override void OnRemoveComplete(int index, object value)
		{
			DataControlField dataControlField = value as DataControlField;
			if (dataControlField != null)
			{
				dataControlField.FieldChanged -= this.OnFieldChanged;
			}
			this.OnFieldsChanged();
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x00095BAF File Offset: 0x00093DAF
		protected override void OnValidate(object o)
		{
			base.OnValidate(o);
			if (!(o is DataControlField))
			{
				throw new ArgumentException(SR.GetString("DataControlFieldCollection_InvalidType"));
			}
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object at the specified index from the <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.DataControlField" /> to remove. </param>
		// Token: 0x06002DDC RID: 11740 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object from the <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> collection.</summary>
		/// <param name="field">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to remove from the <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" />. </param>
		// Token: 0x06002DDD RID: 11741 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(DataControlField field)
		{
			((IList)this).Remove(field);
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x00095BE2 File Offset: 0x00093DE2
		protected override void SetDirtyObject(object o)
		{
			((DataControlField)o).SetDirty();
		}

		// Token: 0x04001FAE RID: 8110
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(BoundField),
			typeof(ButtonField),
			typeof(CheckBoxField),
			typeof(CommandField),
			typeof(HyperLinkField),
			typeof(ImageField),
			typeof(TemplateField)
		};
	}
}
