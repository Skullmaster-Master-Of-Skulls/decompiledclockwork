using System;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Encapsulates the information used to render a list control that repeats a list of items. This class cannot be inherited.</summary>
	// Token: 0x020004B8 RID: 1208
	public sealed class RepeatInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RepeatInfo" /> class.</summary>
		// Token: 0x06003C59 RID: 15449 RVA: 0x000C3624 File Offset: 0x000C1824
		public RepeatInfo()
		{
			this.repeatDirection = RepeatDirection.Vertical;
			this.repeatLayout = RepeatLayout.Table;
			this.repeatColumns = 0;
			this.outerTableImplied = false;
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.UI.WebControls.Table.Caption" /> property if the control is rendered as a <see cref="T:System.Web.UI.WebControls.Table" />.</summary>
		/// <returns>A string that specifies the <see cref="T:System.Web.UI.WebControls.Table" /> caption.</returns>
		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06003C5A RID: 15450 RVA: 0x000C3648 File Offset: 0x000C1848
		// (set) Token: 0x06003C5B RID: 15451 RVA: 0x000C365E File Offset: 0x000C185E
		public string Caption
		{
			get
			{
				if (this.caption != null)
				{
					return this.caption;
				}
				return string.Empty;
			}
			set
			{
				this.caption = value;
			}
		}

		/// <summary>Gets or sets the alignment of the caption, if the <see cref="T:System.Web.UI.WebControls.RepeatInfo" /> is rendered as a <see cref="T:System.Web.UI.WebControls.Table" />.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> value for the rendered table. The default value is <see cref="F:System.Web.UI.WebControls.TableCaptionAlign.NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is not one of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> values.</exception>
		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06003C5C RID: 15452 RVA: 0x000C3667 File Offset: 0x000C1867
		// (set) Token: 0x06003C5D RID: 15453 RVA: 0x000C366F File Offset: 0x000C186F
		public TableCaptionAlign CaptionAlign
		{
			get
			{
				return this.captionAlign;
			}
			set
			{
				if (value < TableCaptionAlign.NotSet || value > TableCaptionAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.captionAlign = value;
			}
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06003C5E RID: 15454 RVA: 0x000C368B File Offset: 0x000C188B
		// (set) Token: 0x06003C5F RID: 15455 RVA: 0x000C3693 File Offset: 0x000C1893
		internal bool EnableLegacyRendering
		{
			get
			{
				return this.enableLegacyRendering;
			}
			set
			{
				this.enableLegacyRendering = value;
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06003C60 RID: 15456 RVA: 0x000C369C File Offset: 0x000C189C
		private bool IsListLayout
		{
			get
			{
				return this.RepeatLayout == RepeatLayout.UnorderedList || this.RepeatLayout == RepeatLayout.OrderedList;
			}
		}

		/// <summary>Gets or sets a value indicating whether items should be rendered as if they are contained in a table.</summary>
		/// <returns>
		///     <see langword="true" /> if the items should be rendered as if they are contained in a table; otherwise, <see langword="false" />.</returns>
		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06003C61 RID: 15457 RVA: 0x000C36B2 File Offset: 0x000C18B2
		// (set) Token: 0x06003C62 RID: 15458 RVA: 0x000C36BA File Offset: 0x000C18BA
		public bool OuterTableImplied
		{
			get
			{
				return this.outerTableImplied;
			}
			set
			{
				this.outerTableImplied = value;
			}
		}

		/// <summary>Gets or sets the number of columns to render.</summary>
		/// <returns>The number of columns to render.</returns>
		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06003C63 RID: 15459 RVA: 0x000C36C3 File Offset: 0x000C18C3
		// (set) Token: 0x06003C64 RID: 15460 RVA: 0x000C36CB File Offset: 0x000C18CB
		public int RepeatColumns
		{
			get
			{
				return this.repeatColumns;
			}
			set
			{
				this.repeatColumns = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the items are displayed vertically or horizontally.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.RepeatDirection" /> enumeration values.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified direction is not one of the <see cref="T:System.Web.UI.WebControls.RepeatDirection" /> enumeration values. </exception>
		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06003C65 RID: 15461 RVA: 0x000C36D4 File Offset: 0x000C18D4
		// (set) Token: 0x06003C66 RID: 15462 RVA: 0x000C36DC File Offset: 0x000C18DC
		public RepeatDirection RepeatDirection
		{
			get
			{
				return this.repeatDirection;
			}
			set
			{
				if (value < RepeatDirection.Horizontal || value > RepeatDirection.Vertical)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.repeatDirection = value;
			}
		}

		/// <summary>Gets or sets a value specifying whether items are displayed in a table.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.RepeatLayout" /> enumeration values.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified layout is not one of the <see cref="T:System.Web.UI.WebControls.RepeatLayout" /> enumeration values. </exception>
		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06003C67 RID: 15463 RVA: 0x000C36F8 File Offset: 0x000C18F8
		// (set) Token: 0x06003C68 RID: 15464 RVA: 0x000C3700 File Offset: 0x000C1900
		public RepeatLayout RepeatLayout
		{
			get
			{
				return this.repeatLayout;
			}
			set
			{
				EnumerationRangeValidationUtil.ValidateRepeatLayout(value);
				this.repeatLayout = value;
			}
		}

		/// <summary>Gets or sets a value to indicate whether to add a <see cref="P:System.Web.UI.WebControls.TableHeaderCell.Scope" /> attribute when the control is rendered as a <see cref="T:System.Web.UI.WebControls.Table" />.</summary>
		/// <returns>
		///     <see langword="true" /> if a "scope" attribute is to be added, otherwise, <see langword="false" />.</returns>
		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x06003C69 RID: 15465 RVA: 0x000C370F File Offset: 0x000C190F
		// (set) Token: 0x06003C6A RID: 15466 RVA: 0x000C3717 File Offset: 0x000C1917
		public bool UseAccessibleHeader
		{
			get
			{
				return this.useAccessibleHeader;
			}
			set
			{
				this.useAccessibleHeader = value;
			}
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x000C3720 File Offset: 0x000C1920
		private void RenderHorizontalRepeater(HtmlTextWriter writer, IRepeatInfoUser user, Style controlStyle, WebControl baseControl)
		{
			int repeatedItemCount = user.RepeatedItemCount;
			int num = this.repeatColumns;
			int num2 = 0;
			if (num == 0)
			{
				num = repeatedItemCount;
			}
			WebControl webControl = null;
			bool flag = false;
			RepeatLayout repeatLayout = this.repeatLayout;
			if (repeatLayout != RepeatLayout.Table)
			{
				if (repeatLayout == RepeatLayout.Flow)
				{
					webControl = new WebControl(HtmlTextWriterTag.Span);
				}
			}
			else
			{
				webControl = new Table();
				if (this.Caption.Length != 0)
				{
					((Table)webControl).Caption = this.Caption;
					((Table)webControl).CaptionAlign = this.CaptionAlign;
				}
				flag = true;
			}
			bool hasSeparators = user.HasSeparators;
			webControl.ID = baseControl.ClientID;
			webControl.CopyBaseAttributes(baseControl);
			webControl.ApplyStyle(controlStyle);
			webControl.RenderBeginTag(writer);
			if (user.HasHeader)
			{
				if (flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					if (num != 1 || hasSeparators)
					{
						int num3 = num;
						if (hasSeparators)
						{
							num3 += num;
						}
						writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num3.ToString(NumberFormatInfo.InvariantInfo));
					}
					if (this.useAccessibleHeader)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
					}
					Style itemStyle = user.GetItemStyle(ListItemType.Header, -1);
					if (itemStyle != null)
					{
						itemStyle.AddAttributesToRender(writer);
					}
					if (this.useAccessibleHeader)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Th);
					}
					else
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
					}
				}
				user.RenderItem(ListItemType.Header, -1, this, writer);
				if (flag)
				{
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				else if (num < repeatedItemCount)
				{
					if (this.EnableLegacyRendering)
					{
						writer.WriteObsoleteBreak();
					}
					else
					{
						writer.WriteBreak();
					}
				}
			}
			for (int i = 0; i < repeatedItemCount; i++)
			{
				if (flag && num2 == 0)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				}
				if (flag)
				{
					Style itemStyle2 = user.GetItemStyle(ListItemType.Item, i);
					if (itemStyle2 != null)
					{
						itemStyle2.AddAttributesToRender(writer);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
				}
				user.RenderItem(ListItemType.Item, i, this, writer);
				if (flag)
				{
					writer.RenderEndTag();
				}
				if (hasSeparators && i != repeatedItemCount - 1)
				{
					if (flag)
					{
						Style itemStyle3 = user.GetItemStyle(ListItemType.Separator, i);
						if (itemStyle3 != null)
						{
							itemStyle3.AddAttributesToRender(writer);
						}
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
					}
					user.RenderItem(ListItemType.Separator, i, this, writer);
					if (flag)
					{
						writer.RenderEndTag();
					}
				}
				num2++;
				if (flag && i == repeatedItemCount - 1)
				{
					int num4 = num - num2;
					if (hasSeparators)
					{
						int num5 = num4 * 2 + 1;
						if (num5 > num4)
						{
							num4 = num5;
						}
					}
					for (int j = 0; j < num4; j++)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.RenderEndTag();
					}
				}
				if (num2 == num || i == repeatedItemCount - 1)
				{
					if (flag)
					{
						writer.RenderEndTag();
					}
					else if (num < repeatedItemCount)
					{
						if (this.EnableLegacyRendering)
						{
							writer.WriteObsoleteBreak();
						}
						else
						{
							writer.WriteBreak();
						}
					}
					num2 = 0;
				}
			}
			if (user.HasFooter)
			{
				if (flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					if (num != 1 || hasSeparators)
					{
						int num6 = num;
						if (hasSeparators)
						{
							num6 += num;
						}
						writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num6.ToString(NumberFormatInfo.InvariantInfo));
					}
					Style itemStyle4 = user.GetItemStyle(ListItemType.Footer, -1);
					if (itemStyle4 != null)
					{
						itemStyle4.AddAttributesToRender(writer);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
				}
				user.RenderItem(ListItemType.Footer, -1, this, writer);
				if (flag)
				{
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
			}
			webControl.RenderEndTag(writer);
		}

		/// <summary>Renders a list control that repeats a list of items, using the specified information.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream used to render HTML content on the client.</param>
		/// <param name="user">An <see cref="T:System.Web.UI.WebControls.IRepeatInfoUser" /> implemented object that represents the control to render.</param>
		/// <param name="controlStyle">A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style in which to display the items.</param>
		/// <param name="baseControl">The control from which to copy base attributes.</param>
		// Token: 0x06003C6C RID: 15468 RVA: 0x000C3A24 File Offset: 0x000C1C24
		public void RenderRepeater(HtmlTextWriter writer, IRepeatInfoUser user, Style controlStyle, WebControl baseControl)
		{
			if (this.IsListLayout)
			{
				if (user.HasFooter || user.HasHeader || user.HasSeparators)
				{
					throw new InvalidOperationException(SR.GetString("RepeatInfo_ListLayoutDoesNotSupportHeaderFooterSeparator"));
				}
				if (this.RepeatDirection != RepeatDirection.Vertical)
				{
					throw new InvalidOperationException(SR.GetString("RepeatInfo_ListLayoutOnlySupportsVerticalLayout"));
				}
				if (this.RepeatColumns != 0 && this.RepeatColumns != 1)
				{
					throw new InvalidOperationException(SR.GetString("RepeatInfo_ListLayoutDoesNotSupportMultipleColumn"));
				}
				if (this.OuterTableImplied)
				{
					throw new InvalidOperationException(SR.GetString("RepeatInfo_ListLayoutDoesNotSupportImpliedOuterTable"));
				}
			}
			if (this.repeatDirection == RepeatDirection.Vertical)
			{
				this.RenderVerticalRepeater(writer, user, controlStyle, baseControl);
				return;
			}
			this.RenderHorizontalRepeater(writer, user, controlStyle, baseControl);
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x000C3AD4 File Offset: 0x000C1CD4
		private void RenderVerticalRepeater(HtmlTextWriter writer, IRepeatInfoUser user, Style controlStyle, WebControl baseControl)
		{
			int repeatedItemCount = user.RepeatedItemCount;
			int num;
			int num2;
			int num3;
			if (this.repeatColumns == 0 || this.repeatColumns == 1)
			{
				num = 1;
				num2 = 1;
				num3 = repeatedItemCount;
			}
			else
			{
				num = this.repeatColumns;
				num3 = (repeatedItemCount + this.repeatColumns - 1) / this.repeatColumns;
				if (num3 == 0 && repeatedItemCount != 0)
				{
					num3 = 1;
				}
				num2 = repeatedItemCount % num;
				if (num2 == 0)
				{
					num2 = num;
				}
			}
			WebControl webControl = null;
			bool flag = false;
			if (!this.outerTableImplied)
			{
				switch (this.repeatLayout)
				{
				case RepeatLayout.Table:
					webControl = new Table();
					if (this.Caption.Length != 0)
					{
						((Table)webControl).Caption = this.Caption;
						((Table)webControl).CaptionAlign = this.CaptionAlign;
					}
					flag = true;
					break;
				case RepeatLayout.Flow:
					webControl = new WebControl(HtmlTextWriterTag.Span);
					break;
				case RepeatLayout.UnorderedList:
					webControl = new WebControl(HtmlTextWriterTag.Ul);
					break;
				case RepeatLayout.OrderedList:
					webControl = new WebControl(HtmlTextWriterTag.Ol);
					break;
				}
			}
			bool hasSeparators = user.HasSeparators;
			if (webControl != null)
			{
				webControl.ID = baseControl.ClientID;
				webControl.CopyBaseAttributes(baseControl);
				webControl.ApplyStyle(controlStyle);
				webControl.RenderBeginTag(writer);
			}
			if (user.HasHeader)
			{
				if (flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					if (num != 1)
					{
						int num4 = num;
						if (hasSeparators)
						{
							num4 += num;
						}
						writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num4.ToString(NumberFormatInfo.InvariantInfo));
					}
					if (this.useAccessibleHeader)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
					}
					Style itemStyle = user.GetItemStyle(ListItemType.Header, -1);
					if (itemStyle != null)
					{
						itemStyle.AddAttributesToRender(writer);
					}
					if (this.useAccessibleHeader)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Th);
					}
					else
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
					}
				}
				user.RenderItem(ListItemType.Header, -1, this, writer);
				if (flag)
				{
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				else if (!this.outerTableImplied)
				{
					if (this.EnableLegacyRendering)
					{
						writer.WriteObsoleteBreak();
					}
					else
					{
						writer.WriteBreak();
					}
				}
			}
			int num5 = 0;
			for (int i = 0; i < num3; i++)
			{
				if (flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				}
				int num6 = i;
				int num7 = 0;
				while (num7 < num && num5 < repeatedItemCount)
				{
					if (num7 != 0)
					{
						num6 += num3;
						if (num7 - 1 >= num2)
						{
							num6--;
						}
					}
					if (num6 < repeatedItemCount)
					{
						num5++;
						if (flag)
						{
							Style itemStyle2 = user.GetItemStyle(ListItemType.Item, num6);
							if (itemStyle2 != null)
							{
								itemStyle2.AddAttributesToRender(writer);
							}
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
						}
						if (this.IsListLayout)
						{
							writer.RenderBeginTag(HtmlTextWriterTag.Li);
						}
						user.RenderItem(ListItemType.Item, num6, this, writer);
						if (this.IsListLayout)
						{
							writer.RenderEndTag();
							writer.WriteLine();
						}
						if (flag)
						{
							writer.RenderEndTag();
						}
						if (hasSeparators)
						{
							if (num6 != repeatedItemCount - 1)
							{
								if (num == 1)
								{
									if (flag)
									{
										writer.RenderEndTag();
										writer.RenderBeginTag(HtmlTextWriterTag.Tr);
									}
									else if (!this.outerTableImplied)
									{
										if (this.EnableLegacyRendering)
										{
											writer.WriteObsoleteBreak();
										}
										else
										{
											writer.WriteBreak();
										}
									}
								}
								if (flag)
								{
									Style itemStyle3 = user.GetItemStyle(ListItemType.Separator, num6);
									if (itemStyle3 != null)
									{
										itemStyle3.AddAttributesToRender(writer);
									}
									writer.RenderBeginTag(HtmlTextWriterTag.Td);
								}
								if (num6 < repeatedItemCount)
								{
									user.RenderItem(ListItemType.Separator, num6, this, writer);
								}
								if (flag)
								{
									writer.RenderEndTag();
								}
							}
							else if (flag && num > 1)
							{
								writer.RenderBeginTag(HtmlTextWriterTag.Td);
								writer.RenderEndTag();
							}
						}
					}
					num7++;
				}
				if (flag)
				{
					if (i == num3 - 1)
					{
						int num8 = num - num2;
						if (hasSeparators)
						{
							int num9 = num8 * 2;
							if (num9 >= num8)
							{
								num8 = num9;
							}
						}
						if (num8 != 0)
						{
							for (int j = 0; j < num8; j++)
							{
								writer.RenderBeginTag(HtmlTextWriterTag.Td);
								writer.RenderEndTag();
							}
						}
					}
					writer.RenderEndTag();
				}
				else if ((i != num3 - 1 || user.HasFooter) && !this.outerTableImplied && !this.IsListLayout)
				{
					if (this.EnableLegacyRendering)
					{
						writer.WriteObsoleteBreak();
					}
					else
					{
						writer.WriteBreak();
					}
				}
			}
			if (user.HasFooter)
			{
				if (flag)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					if (num != 1)
					{
						int num10 = num;
						if (hasSeparators)
						{
							num10 += num;
						}
						writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num10.ToString(NumberFormatInfo.InvariantInfo));
					}
					Style itemStyle4 = user.GetItemStyle(ListItemType.Footer, -1);
					if (itemStyle4 != null)
					{
						itemStyle4.AddAttributesToRender(writer);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
				}
				user.RenderItem(ListItemType.Footer, -1, this, writer);
				if (flag)
				{
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
			}
			if (webControl != null)
			{
				webControl.RenderEndTag(writer);
			}
		}

		// Token: 0x04002375 RID: 9077
		private RepeatDirection repeatDirection;

		// Token: 0x04002376 RID: 9078
		private RepeatLayout repeatLayout;

		// Token: 0x04002377 RID: 9079
		private int repeatColumns;

		// Token: 0x04002378 RID: 9080
		private string caption;

		// Token: 0x04002379 RID: 9081
		private TableCaptionAlign captionAlign;

		// Token: 0x0400237A RID: 9082
		private bool useAccessibleHeader;

		// Token: 0x0400237B RID: 9083
		private bool outerTableImplied;

		// Token: 0x0400237C RID: 9084
		private bool enableLegacyRendering;
	}
}
