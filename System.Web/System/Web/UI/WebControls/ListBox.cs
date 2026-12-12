using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a list box control that allows single or multiple item selection.</summary>
	// Token: 0x02000452 RID: 1106
	[ValidationProperty("SelectedItem")]
	[SupportsEventValidation]
	public class ListBox : ListControl, IPostBackDataHandler
	{
		/// <summary>Gets or sets the border color of the control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> object that represents the border color of the control.</returns>
		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06003559 RID: 13657 RVA: 0x0009E49C File Offset: 0x0009C69C
		// (set) Token: 0x0600355A RID: 13658 RVA: 0x0009E4A4 File Offset: 0x0009C6A4
		[Browsable(false)]
		public override Color BorderColor
		{
			get
			{
				return base.BorderColor;
			}
			set
			{
				base.BorderColor = value;
			}
		}

		/// <summary>Gets or sets the border style of the control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.BorderStyle" /> values.</returns>
		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x0600355B RID: 13659 RVA: 0x0009E4AD File Offset: 0x0009C6AD
		// (set) Token: 0x0600355C RID: 13660 RVA: 0x0009E4B5 File Offset: 0x0009C6B5
		[Browsable(false)]
		public override BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		/// <summary>Gets or sets the border width for the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> object that represents the border width of the control.</returns>
		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x0600355D RID: 13661 RVA: 0x0009E4BE File Offset: 0x0009C6BE
		// (set) Token: 0x0600355E RID: 13662 RVA: 0x0009E4C6 File Offset: 0x0009C6C6
		[Browsable(false)]
		public override Unit BorderWidth
		{
			get
			{
				return base.BorderWidth;
			}
			set
			{
				base.BorderWidth = value;
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x0600355F RID: 13663 RVA: 0x000ACC18 File Offset: 0x000AAE18
		internal override bool IsMultiSelectInternal
		{
			get
			{
				return this.SelectionMode == ListSelectionMode.Multiple;
			}
		}

		/// <summary>Gets or sets the number of rows displayed in the <see cref="T:System.Web.UI.WebControls.ListBox" /> control.</summary>
		/// <returns>The number of rows displayed in the <see cref="T:System.Web.UI.WebControls.ListBox" /> control. The default value is <see langword="4" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified number of rows is less than one or greater than 2000. </exception>
		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06003560 RID: 13664 RVA: 0x000ACC24 File Offset: 0x000AAE24
		// (set) Token: 0x06003561 RID: 13665 RVA: 0x000ACC4D File Offset: 0x000AAE4D
		[WebCategory("Appearance")]
		[DefaultValue(4)]
		[WebSysDescription("ListBox_Rows")]
		public virtual int Rows
		{
			get
			{
				object obj = this.ViewState["Rows"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 4;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Rows"] = value;
			}
		}

		/// <summary>Gets or sets the selection mode of the <see cref="T:System.Web.UI.WebControls.ListBox" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ListSelectionMode" /> values. The default value is <see langword="Single" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified selection mode is not one of the <see cref="T:System.Web.UI.WebControls.ListSelectionMode" /> values. </exception>
		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06003562 RID: 13666 RVA: 0x000ACC74 File Offset: 0x000AAE74
		// (set) Token: 0x06003563 RID: 13667 RVA: 0x000ACC9D File Offset: 0x000AAE9D
		[WebCategory("Behavior")]
		[DefaultValue(ListSelectionMode.Single)]
		[WebSysDescription("ListBox_SelectionMode")]
		public virtual ListSelectionMode SelectionMode
		{
			get
			{
				object obj = this.ViewState["SelectionMode"];
				if (obj != null)
				{
					return (ListSelectionMode)obj;
				}
				return ListSelectionMode.Single;
			}
			set
			{
				if (value < ListSelectionMode.Single || value > ListSelectionMode.Multiple)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["SelectionMode"] = value;
			}
		}

		/// <summary>Adds <see langword="name" />, <see langword="size" />, <see langword="multiple" />, and <see langword="onchange" /> to the list of attributes to render.</summary>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		// Token: 0x06003564 RID: 13668 RVA: 0x000ACCC8 File Offset: 0x000AAEC8
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Size, this.Rows.ToString(NumberFormatInfo.InvariantInfo));
			string uniqueID = this.UniqueID;
			if (uniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			base.AddAttributesToRender(writer);
		}

		/// <summary>Gets the array of index values for currently selected items in the <see cref="T:System.Web.UI.WebControls.ListBox" /> control.</summary>
		/// <returns>An array of integers, each representing the index of a selected item in the list box.</returns>
		// Token: 0x06003565 RID: 13669 RVA: 0x000ACD0A File Offset: 0x000AAF0A
		public virtual int[] GetSelectedIndices()
		{
			return (int[])this.SelectedIndicesInternal.ToArray(typeof(int));
		}

		/// <summary>Configures the <see cref="T:System.Web.UI.WebControls.ListBox" /> control prior to rendering on the client.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x06003566 RID: 13670 RVA: 0x000ACD26 File Offset: 0x000AAF26
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && this.SelectionMode == ListSelectionMode.Multiple && this.Enabled)
			{
				this.Page.RegisterRequiresPostBack(this);
			}
		}

		/// <summary>Loads the posted content of the list control, if it is different from the last posting.</summary>
		/// <param name="postDataKey">The index within the posted collection that references the content to load. </param>
		/// <param name="postCollection">The collection posted to the server. </param>
		/// <returns>
		///     <see langword="true" /> if the posted content is different from the last posting; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003567 RID: 13671 RVA: 0x000ACD54 File Offset: 0x000AAF54
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Loads the posted content of the list control, if it is different from the last posting.</summary>
		/// <param name="postDataKey">The key identifier for the control, used to index the <paramref name="postCollection" />.</param>
		/// <param name="postCollection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains value information indexed by control identifiers. </param>
		/// <returns>
		///     <see langword="true" /> if the posted content is different from the last posting; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003568 RID: 13672 RVA: 0x000ACD60 File Offset: 0x000AAF60
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			if (!base.IsEnabled)
			{
				return false;
			}
			string[] values = postCollection.GetValues(postDataKey);
			bool flag = false;
			base.EnsureDataBoundInLoadPostData();
			if (values != null)
			{
				if (this.SelectionMode == ListSelectionMode.Single)
				{
					base.ValidateEvent(postDataKey, values[0]);
					int num = this.Items.FindByValueInternal(values[0], false);
					if (this.SelectedIndex != num)
					{
						base.SetPostDataSelection(num);
						flag = true;
					}
				}
				else
				{
					int num2 = values.Length;
					ArrayList selectedIndicesInternal = this.SelectedIndicesInternal;
					ArrayList arrayList = new ArrayList(num2);
					for (int i = 0; i < num2; i++)
					{
						base.ValidateEvent(postDataKey, values[i]);
						arrayList.Add(this.Items.FindByValueInternal(values[i], false));
					}
					int num3 = 0;
					if (selectedIndicesInternal != null)
					{
						num3 = selectedIndicesInternal.Count;
					}
					if (num3 == num2)
					{
						for (int j = 0; j < num2; j++)
						{
							if ((int)arrayList[j] != (int)selectedIndicesInternal[j])
							{
								flag = true;
								break;
							}
						}
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						base.SelectInternal(arrayList);
					}
				}
			}
			else if (this.SelectedIndex != -1)
			{
				base.SetPostDataSelection(-1);
				flag = true;
			}
			return flag;
		}

		/// <summary>Invokes the <see cref="M:System.Web.UI.WebControls.ListControl.OnSelectedIndexChanged(System.EventArgs)" /> method whenever posted data for the <see cref="T:System.Web.UI.WebControls.ListBox" /> control has changed.</summary>
		// Token: 0x06003569 RID: 13673 RVA: 0x000ACE80 File Offset: 0x000AB080
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Invokes the <see cref="M:System.Web.UI.WebControls.ListControl.OnSelectedIndexChanged(System.EventArgs)" /> method whenever posted data for the <see cref="T:System.Web.UI.WebControls.ListBox" /> control has changed.</summary>
		// Token: 0x0600356A RID: 13674 RVA: 0x000ACE88 File Offset: 0x000AB088
		protected virtual void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}
	}
}
