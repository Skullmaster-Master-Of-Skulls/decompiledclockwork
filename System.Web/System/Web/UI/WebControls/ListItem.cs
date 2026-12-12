using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a data item in a data-bound list control. This class cannot be inherited.</summary>
	// Token: 0x02000455 RID: 1109
	[ControlBuilder(typeof(ListItemControlBuilder))]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true, "Text")]
	public sealed class ListItem : IStateManager, IParserAccessor, IAttributeAccessor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ListItem" /> class.</summary>
		// Token: 0x060035A3 RID: 13731 RVA: 0x000ADD08 File Offset: 0x000ABF08
		public ListItem()
			: this(null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ListItem" /> class with the specified text data.</summary>
		/// <param name="text">The text to display in the list control for the item represented by the <see cref="T:System.Web.UI.WebControls.ListItem" />. </param>
		// Token: 0x060035A4 RID: 13732 RVA: 0x000ADD12 File Offset: 0x000ABF12
		public ListItem(string text)
			: this(text, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ListItem" /> class with the specified text and value data.</summary>
		/// <param name="text">The text to display in the list control for the item represented by the <see cref="T:System.Web.UI.WebControls.ListItem" />. </param>
		/// <param name="value">The value associated with the <see cref="T:System.Web.UI.WebControls.ListItem" />. </param>
		// Token: 0x060035A5 RID: 13733 RVA: 0x000ADD1C File Offset: 0x000ABF1C
		public ListItem(string text, string value)
			: this(text, value, true)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ListItem" /> class with the specified text, value, and enabled data.</summary>
		/// <param name="text">The text to display in the list control for the item represented by the <see cref="T:System.Web.UI.WebControls.ListItem" />.</param>
		/// <param name="value">The value associated with the <see cref="T:System.Web.UI.WebControls.ListItem" />.</param>
		/// <param name="enabled">Indicates whether the <see cref="T:System.Web.UI.WebControls.ListItem" /> is enabled.</param>
		// Token: 0x060035A6 RID: 13734 RVA: 0x000ADD27 File Offset: 0x000ABF27
		public ListItem(string text, string value, bool enabled)
		{
			this.text = text;
			this.value = value;
			this.enabled = enabled;
		}

		/// <summary>Gets a collection of attribute name and value pairs for the <see cref="T:System.Web.UI.WebControls.ListItem" /> that are not directly supported by the class.</summary>
		/// <returns>A <see cref="T:System.Web.UI.AttributeCollection" /> that contains a collection of name and value pairs.</returns>
		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x060035A7 RID: 13735 RVA: 0x000ADD44 File Offset: 0x000ABF44
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public AttributeCollection Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new AttributeCollection(new StateBag(true));
				}
				return this._attributes;
			}
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x060035A8 RID: 13736 RVA: 0x000ADD65 File Offset: 0x000ABF65
		// (set) Token: 0x060035A9 RID: 13737 RVA: 0x000ADD7F File Offset: 0x000ABF7F
		internal bool Dirty
		{
			get
			{
				return this.textisdirty || this.valueisdirty || this.enabledisdirty;
			}
			set
			{
				this.textisdirty = value;
				this.valueisdirty = value;
				this.enabledisdirty = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the list item is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the list item is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x060035AA RID: 13738 RVA: 0x000ADD96 File Offset: 0x000ABF96
		// (set) Token: 0x060035AB RID: 13739 RVA: 0x000ADD9E File Offset: 0x000ABF9E
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					this.enabledisdirty = true;
				}
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x060035AC RID: 13740 RVA: 0x000ADDB6 File Offset: 0x000ABFB6
		internal bool HasAttributes
		{
			get
			{
				return this._attributes != null && this._attributes.Count > 0;
			}
		}

		/// <summary>Gets or sets a value indicating whether the item is selected.</summary>
		/// <returns>
		///     <see langword="true" /> if the item is selected; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x060035AD RID: 13741 RVA: 0x000ADDD0 File Offset: 0x000ABFD0
		// (set) Token: 0x060035AE RID: 13742 RVA: 0x000ADDD8 File Offset: 0x000ABFD8
		[DefaultValue(false)]
		[TypeConverter(typeof(MinimizableAttributeTypeConverter))]
		public bool Selected
		{
			get
			{
				return this.selected;
			}
			set
			{
				this.selected = value;
			}
		}

		/// <summary>Gets or sets the text displayed in a list control for the item represented by the <see cref="T:System.Web.UI.WebControls.ListItem" />.</summary>
		/// <returns>The text displayed in a list control for the item represented by the <see cref="T:System.Web.UI.WebControls.ListItem" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x060035AF RID: 13743 RVA: 0x000ADDE1 File Offset: 0x000ABFE1
		// (set) Token: 0x060035B0 RID: 13744 RVA: 0x000ADE06 File Offset: 0x000AC006
		[Localizable(true)]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.EncodedInnerDefaultProperty)]
		public string Text
		{
			get
			{
				if (this.text != null)
				{
					return this.text;
				}
				if (this.value != null)
				{
					return this.value;
				}
				return string.Empty;
			}
			set
			{
				this.text = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					this.textisdirty = true;
				}
			}
		}

		/// <summary>Gets or sets the value associated with the <see cref="T:System.Web.UI.WebControls.ListItem" />.</summary>
		/// <returns>The value associated with the <see cref="T:System.Web.UI.WebControls.ListItem" />. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x060035B1 RID: 13745 RVA: 0x000ADE1E File Offset: 0x000AC01E
		// (set) Token: 0x060035B2 RID: 13746 RVA: 0x000ADE43 File Offset: 0x000AC043
		[Localizable(true)]
		[DefaultValue("")]
		public string Value
		{
			get
			{
				if (this.value != null)
				{
					return this.value;
				}
				if (this.text != null)
				{
					return this.text;
				}
				return string.Empty;
			}
			set
			{
				this.value = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					this.valueisdirty = true;
				}
			}
		}

		/// <summary>Serves as a hash function for a particular type, and is suitable for use in hashing algorithms and data structures like a hash table.</summary>
		// Token: 0x060035B3 RID: 13747 RVA: 0x000ADE5B File Offset: 0x000AC05B
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.Value.GetHashCode(), this.Text.GetHashCode());
		}

		/// <summary>Determines whether the specified object has the same value and text as the current list item.</summary>
		/// <param name="o">The object to compare with the current list item.</param>
		/// <returns>
		///     <see langword="true" /> if the specified object is equivalent to the current list item; otherwise, <see langword="false" />.</returns>
		// Token: 0x060035B4 RID: 13748 RVA: 0x000ADE78 File Offset: 0x000AC078
		public override bool Equals(object o)
		{
			ListItem listItem = o as ListItem;
			return listItem != null && this.Value.Equals(listItem.Value) && this.Text.Equals(listItem.Text);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.ListItem" /> from the specified text.</summary>
		/// <param name="s">The text to display in the list control for the item represented by the <see cref="T:System.Web.UI.WebControls.ListItem" />. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ListItem" /> that represents the text specified by the <paramref name="s" /> parameter.</returns>
		// Token: 0x060035B5 RID: 13749 RVA: 0x000ADEB7 File Offset: 0x000AC0B7
		public static ListItem FromString(string s)
		{
			return new ListItem(s);
		}

		/// <summary>Returns a string that represents the current object.</summary>
		/// <returns>A string that represents the current object.</returns>
		// Token: 0x060035B6 RID: 13750 RVA: 0x000ADEBF File Offset: 0x000AC0BF
		public override string ToString()
		{
			return this.Text;
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IStateManager.IsTrackingViewState" />.</summary>
		/// <returns>
		///     <see langword="true" /> if view state is being tracked; otherwise <see langword="false" />.  The default is <see langword="true" />.</returns>
		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x000ADEC7 File Offset: 0x000AC0C7
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.LoadViewState(System.Object)" />.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> that contains the saved view state values for the control. </param>
		// Token: 0x060035B8 RID: 13752 RVA: 0x000ADECF File Offset: 0x000AC0CF
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x000ADED8 File Offset: 0x000AC0D8
		internal void LoadViewState(object state)
		{
			if (state != null)
			{
				if (state is Triplet)
				{
					Triplet triplet = (Triplet)state;
					if (triplet.First != null)
					{
						this.Text = (string)triplet.First;
					}
					if (triplet.Second != null)
					{
						this.Value = (string)triplet.Second;
					}
					if (triplet.Third == null)
					{
						return;
					}
					try
					{
						this.Enabled = (bool)triplet.Third;
						return;
					}
					catch
					{
						return;
					}
				}
				if (state is Pair)
				{
					Pair pair = (Pair)state;
					if (pair.First != null)
					{
						this.Text = (string)pair.First;
					}
					this.Value = (string)pair.Second;
					return;
				}
				this.Text = (string)state;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.TrackViewState" />.</summary>
		// Token: 0x060035BA RID: 13754 RVA: 0x000ADFA0 File Offset: 0x000AC1A0
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x000ADFA8 File Offset: 0x000AC1A8
		internal void TrackViewState()
		{
			this.marked = true;
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x000ADFB1 File Offset: 0x000AC1B1
		internal void RenderAttributes(HtmlTextWriter writer)
		{
			if (this._attributes != null)
			{
				this._attributes.AddAttributes(writer);
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IStateManager.SaveViewState" />.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the view state changes.</returns>
		// Token: 0x060035BD RID: 13757 RVA: 0x000ADFC7 File Offset: 0x000AC1C7
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x000ADFD0 File Offset: 0x000AC1D0
		internal object SaveViewState()
		{
			string text = null;
			string text2 = null;
			if (this.textisdirty)
			{
				text = this.Text;
			}
			if (this.valueisdirty)
			{
				text2 = this.Value;
			}
			if (this.enabledisdirty)
			{
				return new Triplet(text, text2, this.Enabled);
			}
			if (this.valueisdirty)
			{
				return new Pair(text, text2);
			}
			if (this.textisdirty)
			{
				return text;
			}
			return null;
		}

		/// <summary>Returns the attribute value of the list item control having the specified attribute name.</summary>
		/// <param name="name">The name component of an attribute's name/value pair. </param>
		/// <returns>The value of the specified attribute.</returns>
		// Token: 0x060035BF RID: 13759 RVA: 0x000AE035 File Offset: 0x000AC235
		string IAttributeAccessor.GetAttribute(string name)
		{
			return this.Attributes[name];
		}

		/// <summary>Sets an attribute of the list item control with the specified name and value.</summary>
		/// <param name="name">The name component of the attribute's name/value pair. </param>
		/// <param name="value">The value component of the attribute's name/value pair. </param>
		// Token: 0x060035C0 RID: 13760 RVA: 0x000AE043 File Offset: 0x000AC243
		void IAttributeAccessor.SetAttribute(string name, string value)
		{
			this.Attributes[name] = value;
		}

		/// <summary>Allows the <see cref="P:System.Web.UI.WebControls.ListItem.Text" /> property to be persisted as inner content.</summary>
		/// <param name="obj">The specified object that is parsed. </param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="obj" /> is a <see cref="T:System.Web.UI.DataBoundLiteralControl" />.- or -
		///         <paramref name="obj" /> is not a <see cref="T:System.Web.UI.LiteralControl" />. </exception>
		// Token: 0x060035C1 RID: 13761 RVA: 0x000AE054 File Offset: 0x000AC254
		void IParserAccessor.AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl)
			{
				this.Text = ((LiteralControl)obj).Text;
				return;
			}
			if (obj is DataBoundLiteralControl)
			{
				throw new HttpException(SR.GetString("Control_Cannot_Databind", new object[] { "ListItem" }));
			}
			throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
			{
				"ListItem",
				obj.GetType().Name.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x060035C2 RID: 13762 RVA: 0x000AE0D6 File Offset: 0x000AC2D6
		private void ResetText()
		{
			this.Text = null;
		}

		// Token: 0x060035C3 RID: 13763 RVA: 0x000AE0DF File Offset: 0x000AC2DF
		private void ResetValue()
		{
			this.Value = null;
		}

		// Token: 0x060035C4 RID: 13764 RVA: 0x000AE0E8 File Offset: 0x000AC2E8
		private bool ShouldSerializeText()
		{
			return this.text != null && this.text.Length != 0;
		}

		// Token: 0x060035C5 RID: 13765 RVA: 0x000AE102 File Offset: 0x000AC302
		private bool ShouldSerializeValue()
		{
			return this.value != null && this.value.Length != 0;
		}

		// Token: 0x040021C4 RID: 8644
		private bool selected;

		// Token: 0x040021C5 RID: 8645
		private bool marked;

		// Token: 0x040021C6 RID: 8646
		private bool textisdirty;

		// Token: 0x040021C7 RID: 8647
		private bool valueisdirty;

		// Token: 0x040021C8 RID: 8648
		private bool enabled;

		// Token: 0x040021C9 RID: 8649
		private bool enabledisdirty;

		// Token: 0x040021CA RID: 8650
		private string text;

		// Token: 0x040021CB RID: 8651
		private string value;

		// Token: 0x040021CC RID: 8652
		private AttributeCollection _attributes;
	}
}
