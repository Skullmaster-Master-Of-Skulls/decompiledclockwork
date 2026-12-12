using System;
using System.Collections.Specialized;
using System.Drawing;
using System.Net.Mail;
using System.Security.Principal;
using System.Web.Security;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000464 RID: 1124
	internal static class LoginUtil
	{
		// Token: 0x0600369E RID: 13982 RVA: 0x000B0A58 File Offset: 0x000AEC58
		internal static void ApplyStyleToLiteral(Literal literal, string text, Style style, bool setTableCellVisible)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(text))
			{
				literal.Text = text;
				if (style != null)
				{
					LoginUtil.SetTableCellStyle(literal, style);
				}
				flag = true;
			}
			if (setTableCellVisible)
			{
				LoginUtil.SetTableCellVisible(literal, flag);
				return;
			}
			literal.Visible = flag;
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x000B0A94 File Offset: 0x000AEC94
		internal static void CopyBorderStyles(WebControl control, Style style)
		{
			if (style == null || style.IsEmpty)
			{
				return;
			}
			control.BorderStyle = style.BorderStyle;
			control.BorderColor = style.BorderColor;
			control.BorderWidth = style.BorderWidth;
			control.BackColor = style.BackColor;
			control.CssClass = style.CssClass;
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x000B0AE9 File Offset: 0x000AECE9
		internal static void CopyStyleToInnerControl(WebControl control, Style style)
		{
			if (style == null || style.IsEmpty)
			{
				return;
			}
			control.ForeColor = style.ForeColor;
			control.Font.CopyFrom(style.Font);
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x000B0B14 File Offset: 0x000AED14
		internal static Table CreateChildTable(bool convertingToTemplate)
		{
			if (convertingToTemplate)
			{
				return new Table();
			}
			return new ChildTable(2);
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x000B0B28 File Offset: 0x000AED28
		private static MailMessage CreateMailMessage(string email, string userName, string password, MailDefinition mailDefinition, string defaultBody, Control owner)
		{
			ListDictionary listDictionary = new ListDictionary();
			if (mailDefinition.IsBodyHtml)
			{
				userName = HttpUtility.HtmlEncode(userName);
				password = HttpUtility.HtmlEncode(password);
			}
			listDictionary.Add("<%\\s*UserName\\s*%>", userName);
			listDictionary.Add("<%\\s*Password\\s*%>", password);
			if (string.IsNullOrEmpty(mailDefinition.BodyFileName) && defaultBody != null)
			{
				return mailDefinition.CreateMailMessage(email, listDictionary, defaultBody, owner);
			}
			return mailDefinition.CreateMailMessage(email, listDictionary, owner);
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x000B0B94 File Offset: 0x000AED94
		internal static MembershipProvider GetProvider(string providerName)
		{
			MembershipProvider membershipProvider;
			if (string.IsNullOrEmpty(providerName))
			{
				membershipProvider = Membership.Provider;
			}
			else
			{
				membershipProvider = Membership.Providers[providerName];
				if (membershipProvider == null)
				{
					throw new HttpException(SR.GetString("WebControl_CantFindProvider"));
				}
			}
			return membershipProvider;
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x000B0BD4 File Offset: 0x000AEDD4
		internal static IPrincipal GetUser(Control c)
		{
			IPrincipal principal = null;
			Page page = c.Page;
			if (page != null)
			{
				principal = page.User;
			}
			else
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					principal = httpContext.User;
				}
			}
			return principal;
		}

		// Token: 0x060036A5 RID: 13989 RVA: 0x000B0C08 File Offset: 0x000AEE08
		internal static string GetUserName(Control c)
		{
			string text = null;
			IPrincipal user = LoginUtil.GetUser(c);
			if (user != null)
			{
				IIdentity identity = user.Identity;
				if (identity != null)
				{
					text = identity.Name;
				}
			}
			return text;
		}

		// Token: 0x060036A6 RID: 13990 RVA: 0x000B0C34 File Offset: 0x000AEE34
		internal static void SendPasswordMail(string email, string userName, string password, MailDefinition mailDefinition, string defaultSubject, string defaultBody, LoginUtil.OnSendingMailDelegate onSendingMailDelegate, LoginUtil.OnSendMailErrorDelegate onSendMailErrorDelegate, Control owner)
		{
			try
			{
				new MailAddress(email);
			}
			catch (Exception ex)
			{
				onSendMailErrorDelegate(new SendMailErrorEventArgs(ex)
				{
					Handled = true
				});
				return;
			}
			try
			{
				using (MailMessage mailMessage = LoginUtil.CreateMailMessage(email, userName, password, mailDefinition, defaultBody, owner))
				{
					if (mailDefinition.SubjectInternal == null && defaultSubject != null)
					{
						mailMessage.Subject = defaultSubject;
					}
					MailMessageEventArgs e = new MailMessageEventArgs(mailMessage);
					onSendingMailDelegate(e);
					if (!e.Cancel)
					{
						SmtpClient smtpClient = new SmtpClient();
						smtpClient.Send(mailMessage);
					}
				}
			}
			catch (Exception ex2)
			{
				SendMailErrorEventArgs e2 = new SendMailErrorEventArgs(ex2);
				onSendMailErrorDelegate(e2);
				if (!e2.Handled)
				{
					throw;
				}
			}
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x000B0D08 File Offset: 0x000AEF08
		internal static void SetTableCellStyle(Control control, Style style)
		{
			Control parent = control.Parent;
			if (parent != null)
			{
				((TableCell)parent).ApplyStyle(style);
			}
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x000B0D2C File Offset: 0x000AEF2C
		internal static void SetTableCellVisible(Control control, bool visible)
		{
			Control parent = control.Parent;
			if (parent != null)
			{
				parent.Visible = visible;
			}
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x000B0D4C File Offset: 0x000AEF4C
		internal static string ModifiedOuterTableBasicStylePropertyName(WebControl control)
		{
			if (control.BackColor != Color.Empty)
			{
				return "BackColor";
			}
			if (control.BorderColor != Color.Empty)
			{
				return "BorderColor";
			}
			if (control.BorderWidth != Unit.Empty)
			{
				return "BorderWidth";
			}
			if (control.BorderStyle != BorderStyle.NotSet)
			{
				return "BorderStyle";
			}
			if (!string.IsNullOrEmpty(control.CssClass))
			{
				return "CssClass";
			}
			if (control.ForeColor != Color.Empty)
			{
				return "ForeColor";
			}
			if (control.Height != Unit.Empty)
			{
				return "Height";
			}
			if (control.Width != Unit.Empty)
			{
				return "Width";
			}
			return string.Empty;
		}

		// Token: 0x04002211 RID: 8721
		private const string _userNameReplacementKey = "<%\\s*UserName\\s*%>";

		// Token: 0x04002212 RID: 8722
		private const string _passwordReplacementKey = "<%\\s*Password\\s*%>";

		// Token: 0x04002213 RID: 8723
		private const string _templateDesignerRegion = "0";

		// Token: 0x020009A4 RID: 2468
		// (Invoke) Token: 0x06006B87 RID: 27527
		internal delegate void OnSendingMailDelegate(MailMessageEventArgs e);

		// Token: 0x020009A5 RID: 2469
		// (Invoke) Token: 0x06006B8B RID: 27531
		internal delegate void OnSendMailErrorDelegate(SendMailErrorEventArgs e);

		// Token: 0x020009A6 RID: 2470
		internal sealed class DisappearingTableRow : TableRow
		{
			// Token: 0x06006B8E RID: 27534 RVA: 0x0017F65C File Offset: 0x0017D85C
			protected internal override void Render(HtmlTextWriter writer)
			{
				bool flag = false;
				foreach (object obj in this.Cells)
				{
					TableCell tableCell = (TableCell)obj;
					if (tableCell.Visible)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					base.Render(writer);
				}
			}
		}

		// Token: 0x020009A7 RID: 2471
		internal abstract class GenericContainer<ControlType> : WebControl where ControlType : WebControl, IBorderPaddingControl, IRenderOuterTableControl
		{
			// Token: 0x06006B90 RID: 27536 RVA: 0x0017F6C8 File Offset: 0x0017D8C8
			public GenericContainer(ControlType owner)
			{
				this._owner = owner;
			}

			// Token: 0x17001DAE RID: 7598
			// (get) Token: 0x06006B91 RID: 27537 RVA: 0x0017F6D7 File Offset: 0x0017D8D7
			internal int BorderPadding
			{
				get
				{
					return this._owner.BorderPadding;
				}
			}

			// Token: 0x17001DAF RID: 7599
			// (get) Token: 0x06006B92 RID: 27538 RVA: 0x0017F6E9 File Offset: 0x0017D8E9
			// (set) Token: 0x06006B93 RID: 27539 RVA: 0x0017F6F1 File Offset: 0x0017D8F1
			internal Table BorderTable
			{
				get
				{
					return this._borderTable;
				}
				set
				{
					this._borderTable = value;
				}
			}

			// Token: 0x17001DB0 RID: 7600
			// (get) Token: 0x06006B94 RID: 27540
			protected abstract bool ConvertingToTemplate { get; }

			// Token: 0x17001DB1 RID: 7601
			// (get) Token: 0x06006B95 RID: 27541 RVA: 0x0017F6FA File Offset: 0x0017D8FA
			// (set) Token: 0x06006B96 RID: 27542 RVA: 0x0017F702 File Offset: 0x0017D902
			internal Table LayoutTable
			{
				get
				{
					return this._layoutTable;
				}
				set
				{
					this._layoutTable = value;
				}
			}

			// Token: 0x17001DB2 RID: 7602
			// (get) Token: 0x06006B97 RID: 27543 RVA: 0x0017F70B File Offset: 0x0017D90B
			internal ControlType Owner
			{
				get
				{
					return this._owner;
				}
			}

			// Token: 0x17001DB3 RID: 7603
			// (get) Token: 0x06006B98 RID: 27544 RVA: 0x0017F713 File Offset: 0x0017D913
			// (set) Token: 0x06006B99 RID: 27545 RVA: 0x0017F725 File Offset: 0x0017D925
			internal bool RenderDesignerRegion
			{
				get
				{
					return base.DesignMode && this._renderDesignerRegion;
				}
				set
				{
					this._renderDesignerRegion = value;
				}
			}

			// Token: 0x17001DB4 RID: 7604
			// (get) Token: 0x06006B9A RID: 27546 RVA: 0x0017F72E File Offset: 0x0017D92E
			private bool RenderOuterTable
			{
				get
				{
					return this._owner.RenderOuterTable;
				}
			}

			// Token: 0x17001DB5 RID: 7605
			// (get) Token: 0x06006B9B RID: 27547 RVA: 0x0017F740 File Offset: 0x0017D940
			private bool UsingDefaultTemplate
			{
				get
				{
					return this.BorderTable != null;
				}
			}

			// Token: 0x06006B9C RID: 27548 RVA: 0x00060E49 File Offset: 0x0005F049
			public sealed override void Focus()
			{
				throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[] { base.GetType().Name }));
			}

			// Token: 0x06006B9D RID: 27549 RVA: 0x0017F74C File Offset: 0x0017D94C
			private Control FindControl<RequiredType>(string id, bool required, string errorResourceKey)
			{
				Control control = this.FindControl(id);
				if (control is RequiredType)
				{
					return control;
				}
				if (required && !this.Owner.DesignMode)
				{
					throw new HttpException(SR.GetString(errorResourceKey, new object[]
					{
						this.Owner.ID,
						id
					}));
				}
				return null;
			}

			// Token: 0x06006B9E RID: 27550 RVA: 0x0017F7AA File Offset: 0x0017D9AA
			protected Control FindOptionalControl<RequiredType>(string id)
			{
				return this.FindControl<RequiredType>(id, false, null);
			}

			// Token: 0x06006B9F RID: 27551 RVA: 0x0017F7B5 File Offset: 0x0017D9B5
			protected Control FindRequiredControl<RequiredType>(string id, string errorResourceKey)
			{
				return this.FindControl<RequiredType>(id, true, errorResourceKey);
			}

			// Token: 0x06006BA0 RID: 27552 RVA: 0x0017F7C0 File Offset: 0x0017D9C0
			protected internal virtual string ModifiedOuterTableStylePropertyName()
			{
				if (this.BorderPadding != 1)
				{
					return "BorderPadding";
				}
				return LoginUtil.ModifiedOuterTableBasicStylePropertyName(this.Owner);
			}

			// Token: 0x06006BA1 RID: 27553 RVA: 0x0017F7E4 File Offset: 0x0017D9E4
			protected internal sealed override void Render(HtmlTextWriter writer)
			{
				if (!this.RenderOuterTable)
				{
					string text = this.ModifiedOuterTableStylePropertyName();
					if (!string.IsNullOrEmpty(text))
					{
						throw new InvalidOperationException(SR.GetString("IRenderOuterTableControl_CannotSetStyleWhenDisableRenderOuterTable", new object[]
						{
							text,
							this._owner.GetType().Name,
							this._owner.ID
						}));
					}
				}
				if (!this.UsingDefaultTemplate)
				{
					this.RenderContentsInUnitTable(writer);
					return;
				}
				if (!this.ConvertingToTemplate)
				{
					this.BorderTable.CopyBaseAttributes(this);
					if (base.ControlStyleCreated)
					{
						LoginUtil.CopyBorderStyles(this.BorderTable, base.ControlStyle);
						LoginUtil.CopyStyleToInnerControl(this.LayoutTable, base.ControlStyle);
					}
				}
				this.LayoutTable.Height = this.Height;
				this.LayoutTable.Width = this.Width;
				if (this.RenderOuterTable)
				{
					this.RenderContents(writer);
					return;
				}
				ControlCollection controls = this.BorderTable.Rows[0].Cells[0].Controls;
				LoginUtil.GenericContainer<ControlType>.RenderControls(writer, controls);
			}

			// Token: 0x06006BA2 RID: 27554 RVA: 0x0017F8FC File Offset: 0x0017DAFC
			private void RenderContentsInUnitTable(HtmlTextWriter writer)
			{
				if (!this.RenderOuterTable && !this.RenderDesignerRegion)
				{
					LoginUtil.GenericContainer<ControlType>.RenderControls(writer, this.Controls);
					return;
				}
				LayoutTable layoutTable = new LayoutTable(1, 1, this.Page);
				if (this.RenderDesignerRegion)
				{
					layoutTable[0, 0].Attributes["_designerRegion"] = "0";
				}
				else
				{
					foreach (object obj in this.Controls)
					{
						Control control = (Control)obj;
						layoutTable[0, 0].Controls.Add(control);
					}
				}
				if (this.RenderOuterTable)
				{
					string id = this.Parent.ID;
					if (id != null && id.Length != 0)
					{
						layoutTable.ID = this.Parent.ClientID;
					}
					layoutTable.CopyBaseAttributes(this);
					layoutTable.ApplyStyle(base.ControlStyle);
					layoutTable.CellPadding = 0;
					layoutTable.CellSpacing = 0;
				}
				layoutTable.RenderControl(writer);
			}

			// Token: 0x06006BA3 RID: 27555 RVA: 0x0017FA10 File Offset: 0x0017DC10
			private static void RenderControls(HtmlTextWriter writer, ControlCollection controls)
			{
				foreach (object obj in controls)
				{
					Control control = (Control)obj;
					control.RenderControl(writer);
				}
			}

			// Token: 0x06006BA4 RID: 27556 RVA: 0x0017FA64 File Offset: 0x0017DC64
			protected void VerifyControlNotPresent<RequiredType>(string id, string errorResourceKey)
			{
				Control control = this.FindOptionalControl<RequiredType>(id);
				if (control != null && !this.Owner.DesignMode)
				{
					throw new HttpException(SR.GetString(errorResourceKey, new object[]
					{
						this.Owner.ID,
						id
					}));
				}
			}

			// Token: 0x04003945 RID: 14661
			private bool _renderDesignerRegion;

			// Token: 0x04003946 RID: 14662
			private ControlType _owner;

			// Token: 0x04003947 RID: 14663
			private Table _layoutTable;

			// Token: 0x04003948 RID: 14664
			private Table _borderTable;
		}
	}
}
