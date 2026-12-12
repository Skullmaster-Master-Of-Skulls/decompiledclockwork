using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.Design
{
	/// <summary>Provides a list of valid skin IDs for a control at design time, based on the currently applicable theme.</summary>
	// Token: 0x02000069 RID: 105
	public class SkinIDTypeConverter : TypeConverter
	{
		/// <summary>Returns a value indicating whether this converter can convert a <see cref="P:System.Web.UI.Control.SkinID" /> object to a string using the provided format context and type.</summary>
		/// <param name="context">An T:System.ComponentModel.ITypeDescriptorContext that provides a format context for the control being designed.</param>
		/// <param name="sourceType">A <see cref="T:System.Type" />.</param>
		/// <returns>
		///   <see langword="true" />, if the conversion can be made; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000312 RID: 786 RVA: 0x00010631 File Offset: 0x0000E831
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>Converts the given string to a <see cref="P:System.Web.UI.Control.SkinID" /> object using the specified context and culture information.</summary>
		/// <param name="context">An T:System.ComponentModel.ITypeDescriptorContext that provides a format context that represents the control being designed.</param>
		/// <param name="culture">A T:System.Globalization.CultureInfo. If <see langword="null" /> is passed, the current culture is assumed.</param>
		/// <param name="value">The string to convert.</param>
		/// <returns>An object that can be cast as a <see cref="P:System.Web.UI.DataSourceControl.SkinID" /> object, if the conversion can be made; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000313 RID: 787 RVA: 0x0001064F File Offset: 0x0000E84F
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return value;
			}
			return base.ConvertFrom(context, culture, value);
		}

		/// <summary>Returns a value indicating whether this converter can convert a <see cref="P:System.Web.UI.Control.SkinID" /> object to the specified type, using the specified context.</summary>
		/// <param name="context">An T:System.ComponentModel.ITypeDescriptorContext that provides a format context for the control being designed.</param>
		/// <param name="destType">A T:System.Type that represents the type to convert to.</param>
		/// <returns>
		///   <see langword="true" />, if a conversion can be made; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000314 RID: 788 RVA: 0x00010664 File Offset: 0x0000E864
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destType)
		{
			return destType == typeof(string) || base.CanConvertTo(context, destType);
		}

		/// <summary>Converts the given <see cref="P:System.Web.UI.Control.SkinID" /> object to a string using the specified context and culture information.</summary>
		/// <param name="context">An T:System.ComponentModel.ITypeDescriptorContext that provides a format context that represents the control being designed.</param>
		/// <param name="culture">A T:System.Globalization.CultureInfo. If <see langword="null" />, the current culture is assumed.</param>
		/// <param name="value">The <see cref="P:System.Web.UI.Control.SkinID" /> object to convert.</param>
		/// <param name="destinationType">The T:System.Type to convert <paramref name="value" /> to (must be a <see cref="T:System.String" />).</param>
		/// <returns>An object that represents the converted value.</returns>
		// Token: 0x06000315 RID: 789 RVA: 0x00010682 File Offset: 0x0000E882
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is string)
			{
				return value;
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		/// <summary>Returns a set of <see cref="P:System.Web.UI.Control.SkinID" /> objects that can be applied to the control that is represented by the given format context.</summary>
		/// <param name="context">An T:System.ComponentModel.ITypeDescriptorContext that provides a format context that represents the control being designed. <paramref name="context" /> or properties of <paramref name="context" /> can be <see langword="null" />.</param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> that holds a set of <see cref="P:System.Web.UI.Control.SkinID" /> objects; otherwise, <see langword="null" />, if the control does not support skins.</returns>
		// Token: 0x06000316 RID: 790 RVA: 0x0001069C File Offset: 0x0000E89C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (context == null)
			{
				return new TypeConverter.StandardValuesCollection(new ArrayList());
			}
			Control control = context.Instance as Control;
			ArrayList arrayList = new ArrayList();
			if (control != null && control.Site != null)
			{
				IThemeResolutionService themeResolutionService = (IThemeResolutionService)control.Site.GetService(typeof(IThemeResolutionService));
				ThemeProvider stylesheetThemeProvider = themeResolutionService.GetStylesheetThemeProvider();
				ThemeProvider themeProvider = themeResolutionService.GetThemeProvider();
				if (stylesheetThemeProvider != null)
				{
					arrayList.AddRange(stylesheetThemeProvider.GetSkinsForControl(control.GetType()));
					arrayList.Remove(string.Empty);
				}
				if (themeProvider != null)
				{
					ICollection skinsForControl = themeProvider.GetSkinsForControl(control.GetType());
					foreach (object obj in skinsForControl)
					{
						string text = (string)obj;
						if (!arrayList.Contains(text))
						{
							arrayList.Add(text);
						}
					}
					arrayList.Remove(string.Empty);
				}
				arrayList.Sort();
			}
			return new TypeConverter.StandardValuesCollection(arrayList);
		}

		/// <summary>Returns a value indicating whether the control that is represented by the given context supports a set of <see cref="P:System.Web.UI.Control.SkinID" /> objects that can be picked from a list.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> for the control being designed.</param>
		/// <returns>
		///   <see langword="true" />, if <see cref="Overload:System.Web.UI.Design.SkinIDTypeConverter.GetStandardValues" /> should be called to find a common set of values the object supports; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000317 RID: 791 RVA: 0x000107AC File Offset: 0x0000E9AC
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			ThemeProvider themeProvider = null;
			if (context != null)
			{
				Control control = context.Instance as Control;
				if (control != null && control.Site != null)
				{
					IThemeResolutionService themeResolutionService = (IThemeResolutionService)control.Site.GetService(typeof(IThemeResolutionService));
					if (themeResolutionService != null)
					{
						themeProvider = themeResolutionService.GetThemeProvider();
						if (themeProvider == null)
						{
							themeProvider = themeResolutionService.GetStylesheetThemeProvider();
						}
					}
				}
			}
			return themeProvider != null;
		}
	}
}
