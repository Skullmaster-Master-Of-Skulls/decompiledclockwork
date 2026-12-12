using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Security.Permissions;
using System.Windows.Forms;

namespace System.Web.UI.Design
{
	/// <summary>Starts a URL editor that allows a user to select or create a URL. This class cannot be inherited.</summary>
	// Token: 0x0200007C RID: 124
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class UrlBuilder
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x0000362F File Offset: 0x0000182F
		private UrlBuilder()
		{
		}

		/// <summary>Creates a UI to create or pick a URL.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> whose site is to be used to access design-time services.</param>
		/// <param name="owner">The <see cref="T:System.Windows.Forms.Control" /> used as the parent for the picker window.</param>
		/// <param name="initialUrl">The initial URL to be shown in the picker window.</param>
		/// <param name="caption">The caption of the picker window.</param>
		/// <param name="filter">The filter string to use to optionally filter the files displayed in the picker window.</param>
		/// <returns>The URL returned from the UI.</returns>
		// Token: 0x060003D3 RID: 979 RVA: 0x00012842 File Offset: 0x00010A42
		public static string BuildUrl(IComponent component, Control owner, string initialUrl, string caption, string filter)
		{
			return UrlBuilder.BuildUrl(component, owner, initialUrl, caption, filter, UrlBuilderOptions.None);
		}

		/// <summary>Creates a UI to create or pick a URL, using the specified <see cref="T:System.Web.UI.Design.UrlBuilderOptions" /> object.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> whose site is to be used to access design-time services.</param>
		/// <param name="owner">The <see cref="T:System.Windows.Forms.Control" /> used as the parent for the picker window.</param>
		/// <param name="initialUrl">The initial URL to be shown in the picker window.</param>
		/// <param name="caption">The caption of the picker window.</param>
		/// <param name="filter">The filter string to use to optionally filter the files displayed in the picker window.</param>
		/// <param name="options">A <see cref="T:System.Web.UI.Design.UrlBuilderOptions" /> indicating the options for URL selection.</param>
		/// <returns>The URL returned from the UI.</returns>
		// Token: 0x060003D4 RID: 980 RVA: 0x00012850 File Offset: 0x00010A50
		public static string BuildUrl(IComponent component, Control owner, string initialUrl, string caption, string filter, UrlBuilderOptions options)
		{
			ISite site = component.Site;
			if (site == null)
			{
				return null;
			}
			return UrlBuilder.BuildUrl(site, owner, initialUrl, caption, filter, options);
		}

		/// <summary>Creates a UI to create or pick a URL, using the specified <see cref="T:System.Web.UI.Design.UrlBuilderOptions" /> object.</summary>
		/// <param name="serviceProvider">The <see cref="T:System.IServiceProvider" /> to be used to access design-time services.</param>
		/// <param name="owner">The <see cref="T:System.Windows.Forms.Control" /> used as the parent for the picker window.</param>
		/// <param name="initialUrl">The initial URL to be shown in the picker window.</param>
		/// <param name="caption">The caption of the picker window.</param>
		/// <param name="filter">The filter string to use to optionally filter the files displayed in the picker window.</param>
		/// <param name="options">A <see cref="T:System.Web.UI.Design.UrlBuilderOptions" /> indicating the options for URL selection.</param>
		/// <returns>The URL returned from the UI.</returns>
		// Token: 0x060003D5 RID: 981 RVA: 0x00012878 File Offset: 0x00010A78
		public static string BuildUrl(IServiceProvider serviceProvider, Control owner, string initialUrl, string caption, string filter, UrlBuilderOptions options)
		{
			string text = string.Empty;
			string text2 = null;
			IDesignerHost designerHost = (IDesignerHost)serviceProvider.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				WebFormsRootDesigner webFormsRootDesigner = designerHost.GetDesigner(designerHost.RootComponent) as WebFormsRootDesigner;
				if (webFormsRootDesigner != null)
				{
					text = webFormsRootDesigner.DocumentUrl;
				}
			}
			if (text.Length == 0)
			{
				IWebFormsDocumentService webFormsDocumentService = (IWebFormsDocumentService)serviceProvider.GetService(typeof(IWebFormsDocumentService));
				if (webFormsDocumentService != null)
				{
					text = webFormsDocumentService.DocumentUrl;
				}
			}
			IWebFormsBuilderUIService webFormsBuilderUIService = (IWebFormsBuilderUIService)serviceProvider.GetService(typeof(IWebFormsBuilderUIService));
			if (webFormsBuilderUIService != null)
			{
				text2 = webFormsBuilderUIService.BuildUrl(owner, initialUrl, text, caption, filter, options);
			}
			return text2;
		}
	}
}
