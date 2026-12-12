using System;
using System.Collections;
using System.ComponentModel.Design;

namespace System.Web.UI
{
	/// <summary>Provides a class that encapsulates theme and style sheet information for controls in a designer environment. </summary>
	// Token: 0x020002FD RID: 765
	public sealed class ThemeProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ThemeProvider" /> class. </summary>
		/// <param name="host">An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that represents the current designer environment.</param>
		/// <param name="name">The name of the theme or style sheet theme that the <see cref="T:System.Web.UI.ThemeProvider" /> represents. This parameter can be <see langword="null" />.</param>
		/// <param name="themeDefinition">Theme information passed to the <see cref="M:System.Web.UI.DesignTimeTemplateParser.ParseTheme(System.ComponentModel.Design.IDesignerHost,System.String,System.String)" /> method. These are the raw, concatenated contents of the theme.</param>
		/// <param name="cssFiles">The names of the cascading style sheet (CSS) files that are included with the theme that the <see cref="T:System.Web.UI.ThemeProvider" /> represents.</param>
		/// <param name="themePath">The absolute path of the file that contains the theme and control skin information for the named theme.</param>
		// Token: 0x06002352 RID: 9042 RVA: 0x00073378 File Offset: 0x00071578
		public ThemeProvider(IDesignerHost host, string name, string themeDefinition, string[] cssFiles, string themePath)
		{
			this._themeName = name;
			this._themePath = themePath;
			this._cssFiles = cssFiles;
			this._host = host;
			ControlBuilder controlBuilder = DesignTimeTemplateParser.ParseTheme(host, themeDefinition, themePath);
			this._contentHashCode = themeDefinition.GetHashCode();
			ArrayList subBuilders = controlBuilder.SubBuilders;
			this._skinBuilders = new Hashtable();
			for (int i = 0; i < subBuilders.Count; i++)
			{
				ControlBuilder controlBuilder2 = subBuilders[i] as ControlBuilder;
				if (controlBuilder2 != null)
				{
					IDictionary dictionary = this._skinBuilders[controlBuilder2.ControlType] as IDictionary;
					if (dictionary == null)
					{
						dictionary = new SortedList(StringComparer.OrdinalIgnoreCase);
						this._skinBuilders[controlBuilder2.ControlType] = dictionary;
					}
					Control control = controlBuilder2.BuildObject() as Control;
					if (control != null)
					{
						dictionary[control.SkinID] = controlBuilder2;
					}
				}
			}
		}

		/// <summary>Gets the hash of the theme definition passed to the constructor.</summary>
		/// <returns>A hash code for the string passed as the theme definition to the class constructor.</returns>
		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002353 RID: 9043 RVA: 0x0007344D File Offset: 0x0007164D
		public int ContentHashCode
		{
			get
			{
				return this._contentHashCode;
			}
		}

		/// <summary>Gets a set of strings that represent the names of any cascading style sheet (CSS) files associated with the current theme, if the theme is a style sheet theme.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> of strings that identify the CSS files associated with the theme or style sheet theme. This property might return <see langword="null" />. </returns>
		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x00073455 File Offset: 0x00071655
		public ICollection CssFiles
		{
			get
			{
				return this._cssFiles;
			}
		}

		/// <summary>Gets an <see cref="T:System.ComponentModel.Design.IDesignerHost" /> object that represents the current designer environment.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that represents the current designer environment. </returns>
		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06002355 RID: 9045 RVA: 0x0007345D File Offset: 0x0007165D
		public IDesignerHost DesignerHost
		{
			get
			{
				return this._host;
			}
		}

		/// <summary>Gets the name of the theme or style sheet theme that the <see cref="T:System.Web.UI.ThemeProvider" /> instance represents.</summary>
		/// <returns>The name of the theme or style sheet theme that the <see cref="T:System.Web.UI.ThemeProvider" /> instance represents. </returns>
		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06002356 RID: 9046 RVA: 0x00073465 File Offset: 0x00071665
		public string ThemeName
		{
			get
			{
				return this._themeName;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> of skin identifiers that are associated with the specified <see cref="T:System.Type" />.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> for which to retrieve any associated skin names.</param>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> of skin identifiers, if control skins are defined for the specified <see cref="T:System.Type" />. If no control skins are associated with the type, an empty <see cref="T:System.Collections.ICollection" /> is returned. </returns>
		// Token: 0x06002357 RID: 9047 RVA: 0x00073470 File Offset: 0x00071670
		public ICollection GetSkinsForControl(Type type)
		{
			IDictionary dictionary = this._skinBuilders[type] as IDictionary;
			if (dictionary == null)
			{
				return new ArrayList();
			}
			return dictionary.Keys;
		}

		/// <summary>Retrieves a <see cref="T:System.Web.UI.SkinBuilder" /> instance for the specified control, which is used to apply a theme and control skin in a designer environment.</summary>
		/// <param name="control">The control to apply a theme and control skin to.</param>
		/// <returns>A <see cref="T:System.Web.UI.SkinBuilder" /> instance, if one is defined for the specified control type; otherwise, <see langword="null" />.</returns>
		// Token: 0x06002358 RID: 9048 RVA: 0x000734A0 File Offset: 0x000716A0
		public SkinBuilder GetSkinBuilder(Control control)
		{
			IDictionary dictionary = this._skinBuilders[control.GetType()] as IDictionary;
			if (dictionary == null)
			{
				return null;
			}
			ControlBuilder controlBuilder = dictionary[control.SkinID] as ControlBuilder;
			if (controlBuilder == null)
			{
				return null;
			}
			return new SkinBuilder(this, control, controlBuilder, this._themePath);
		}

		/// <summary>Gets an <see cref="T:System.Collections.IDictionary" /> object that contains a set of <see cref="T:System.Web.UI.SkinBuilder" /> objects for the specified <see cref="T:System.Type" />.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> for which to retrieve any associated <see cref="T:System.Web.UI.ControlBuilder" /> objects.</param>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> that contains a list of one or more <see cref="T:System.Web.UI.ControlBuilder" /> objects associated with the <see cref="T:System.Type" /> passed to the method. This list is populated with <see cref="T:System.Collections.DictionaryEntry" /> objects where the <see cref="P:System.Web.UI.Control.SkinID" /> is a <see cref="P:System.Collections.DictionaryEntry.Key" />, and its associated <see cref="T:System.Web.UI.SkinBuilder" /> is the <see cref="P:System.Collections.DictionaryEntry.Value" />. </returns>
		// Token: 0x06002359 RID: 9049 RVA: 0x000734F0 File Offset: 0x000716F0
		public IDictionary GetSkinControlBuildersForControlType(Type type)
		{
			return this._skinBuilders[type] as IDictionary;
		}

		// Token: 0x04001CB4 RID: 7348
		private IDictionary _skinBuilders;

		// Token: 0x04001CB5 RID: 7349
		private string[] _cssFiles;

		// Token: 0x04001CB6 RID: 7350
		private string _themeName;

		// Token: 0x04001CB7 RID: 7351
		private string _themePath;

		// Token: 0x04001CB8 RID: 7352
		private int _contentHashCode;

		// Token: 0x04001CB9 RID: 7353
		private IDesignerHost _host;
	}
}
