using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Provides parsing at design time.</summary>
	// Token: 0x02000282 RID: 642
	public static class DesignTimeTemplateParser
	{
		/// <summary>Parses and builds one control at design time.</summary>
		/// <param name="data">Information used in creating the parser.</param>
		/// <returns>The built <see cref="T:System.Web.UI.Control" /> object.</returns>
		// Token: 0x06001E5C RID: 7772 RVA: 0x00061754 File Offset: 0x0005F954
		public static Control ParseControl(DesignTimeParseData data)
		{
			Control[] array = DesignTimeTemplateParser.ParseControlsInternal(data, true);
			if (array.Length != 0)
			{
				return array[0];
			}
			return null;
		}

		/// <summary>Parses and builds one or more controls at design time.</summary>
		/// <param name="data">Information used in creating the parser.</param>
		/// <returns>An array of built <see cref="T:System.Web.UI.Control" /> objects.</returns>
		// Token: 0x06001E5D RID: 7773 RVA: 0x00061772 File Offset: 0x0005F972
		public static Control[] ParseControls(DesignTimeParseData data)
		{
			return DesignTimeTemplateParser.ParseControlsInternal(data, false);
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x0006177C File Offset: 0x0005F97C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		internal static Control[] ParseControlsInternal(DesignTimeParseData data, bool returnFirst)
		{
			Control[] array;
			try
			{
				if (data.DesignerHost != null)
				{
					TargetFrameworkUtil.DesignerHost = data.DesignerHost;
				}
				array = DesignTimeTemplateParser.ParseControlsInternalHelper(data, returnFirst);
			}
			finally
			{
				TargetFrameworkUtil.DesignerHost = null;
			}
			return array;
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x000617C0 File Offset: 0x0005F9C0
		private static Control[] ParseControlsInternalHelper(DesignTimeParseData data, bool returnFirst)
		{
			TemplateParser templateParser = new PageParser();
			templateParser.FInDesigner = true;
			templateParser.DesignerHost = data.DesignerHost;
			templateParser.DesignTimeDataBindHandler = data.DataBindingHandler;
			templateParser.Text = data.ParseText;
			templateParser.Parse();
			ArrayList arrayList = new ArrayList();
			ArrayList subBuilders = templateParser.RootBuilder.SubBuilders;
			if (subBuilders != null)
			{
				IEnumerator enumerator = subBuilders.GetEnumerator();
				int num = 0;
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					if (obj is ControlBuilder && !(obj is CodeBlockBuilder))
					{
						ControlBuilder controlBuilder = (ControlBuilder)obj;
						IServiceProvider serviceProvider;
						if (data.DesignerHost != null)
						{
							serviceProvider = data.DesignerHost;
						}
						else
						{
							ServiceContainer serviceContainer = new ServiceContainer();
							serviceContainer.AddService(typeof(IFilterResolutionService), new DesignTimeTemplateParser.SimpleDesignTimeFilterResolutionService(data.Filter));
							serviceProvider = serviceContainer;
						}
						controlBuilder.SetServiceProvider(serviceProvider);
						try
						{
							Control control = (Control)controlBuilder.BuildObject(data.ShouldApplyTheme);
							arrayList.Add(control);
						}
						finally
						{
							controlBuilder.SetServiceProvider(null);
						}
						if (returnFirst)
						{
							break;
						}
					}
					else if (!returnFirst && obj is string)
					{
						LiteralControl literalControl = new LiteralControl(obj.ToString());
						arrayList.Add(literalControl);
					}
					num++;
				}
			}
			data.SetUserControlRegisterEntries(templateParser.UserControlRegisterEntries, templateParser.TagRegisterEntries);
			return (Control[])arrayList.ToArray(typeof(Control));
		}

		/// <summary>Parses a template at design time.</summary>
		/// <param name="data">Information used in creating the parser.</param>
		/// <returns>The <see cref="T:System.Web.UI.RootBuilder" /> from the parser that parsed the template.</returns>
		// Token: 0x06001E60 RID: 7776 RVA: 0x00061930 File Offset: 0x0005FB30
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static ITemplate ParseTemplate(DesignTimeParseData data)
		{
			TemplateParser templateParser = new PageParser();
			templateParser.FInDesigner = true;
			templateParser.DesignerHost = data.DesignerHost;
			templateParser.DesignTimeDataBindHandler = data.DataBindingHandler;
			templateParser.Text = data.ParseText;
			templateParser.Parse();
			templateParser.RootBuilder.Text = data.ParseText;
			templateParser.RootBuilder.SetDesignerHost(data.DesignerHost);
			return templateParser.RootBuilder;
		}

		/// <summary>Parses a theme at design time.</summary>
		/// <param name="host">Manages designer components.</param>
		/// <param name="theme">The content to parse.</param>
		/// <param name="themePath">The path to the theme, which is used in creating the parser.</param>
		/// <returns>The <see cref="T:System.Web.UI.RootBuilder" /> from the parser that parsed the theme.</returns>
		/// <exception cref="T:System.Exception">An error occurred while parsing the theme.</exception>
		// Token: 0x06001E61 RID: 7777 RVA: 0x0006199C File Offset: 0x0005FB9C
		public static ControlBuilder ParseTheme(IDesignerHost host, string theme, string themePath)
		{
			ControlBuilder rootBuilder;
			try
			{
				TemplateParser templateParser = new DesignTimePageThemeParser(themePath);
				templateParser.FInDesigner = true;
				templateParser.DesignerHost = host;
				templateParser.ThrowOnFirstParseError = true;
				templateParser.Text = theme;
				templateParser.Parse();
				rootBuilder = templateParser.RootBuilder;
			}
			catch (Exception ex)
			{
				throw new Exception(SR.GetString("DesignTimeTemplateParser_ErrorParsingTheme") + " " + ex.Message);
			}
			return rootBuilder;
		}

		// Token: 0x02000964 RID: 2404
		private class SimpleDesignTimeFilterResolutionService : IFilterResolutionService
		{
			// Token: 0x060069E6 RID: 27110 RVA: 0x001786D5 File Offset: 0x001768D5
			public SimpleDesignTimeFilterResolutionService(string filter)
			{
				this._currentFilter = filter;
			}

			// Token: 0x060069E7 RID: 27111 RVA: 0x001786E4 File Offset: 0x001768E4
			bool IFilterResolutionService.EvaluateFilter(string filterName)
			{
				return string.IsNullOrEmpty(filterName) || StringUtil.EqualsIgnoreCase((this._currentFilter == null) ? string.Empty : this._currentFilter, filterName);
			}

			// Token: 0x060069E8 RID: 27112 RVA: 0x00178710 File Offset: 0x00176910
			int IFilterResolutionService.CompareFilters(string filter1, string filter2)
			{
				if (string.IsNullOrEmpty(filter1))
				{
					if (!string.IsNullOrEmpty(filter2))
					{
						return 1;
					}
					return 0;
				}
				else
				{
					if (string.IsNullOrEmpty(filter2))
					{
						return -1;
					}
					return 0;
				}
			}

			// Token: 0x0400383B RID: 14395
			private string _currentFilter;
		}
	}
}
