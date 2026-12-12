using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Provides a <see cref="T:System.Web.UI.ControlBuilder" /> object used at design time to apply control skins to controls. </summary>
	// Token: 0x020002FC RID: 764
	public sealed class SkinBuilder : ControlBuilder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.SkinBuilder" /> class, setting the control with which the builder is associated, the general <see cref="T:System.Web.UI.ControlBuilder" /> object provided by the <see cref="T:System.Web.UI.ThemeProvider" /> object for the control, and a path to the theme file.</summary>
		/// <param name="provider">A <see cref="T:System.Web.UI.ThemeProvider" /> that encapsulates theme information for controls in a designer environment.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> with which the <see cref="T:System.Web.UI.SkinBuilder" /> is associated. The <see cref="M:System.Web.UI.SkinBuilder.ApplyTheme" /> method applies a control skin to this control and returns it.</param>
		/// <param name="skinBuilder">A <see cref="T:System.Web.UI.ControlBuilder" /> provided by the <see cref="T:System.Web.UI.ThemeProvider" /> for the control's type. </param>
		/// <param name="themePath">The absolute path to the theme file. </param>
		// Token: 0x0600234A RID: 9034 RVA: 0x00072E98 File Offset: 0x00071098
		public SkinBuilder(ThemeProvider provider, Control control, ControlBuilder skinBuilder, string themePath)
		{
			this._provider = provider;
			this._control = control;
			this._skinBuilder = skinBuilder;
			this._themePath = themePath;
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x00072EC0 File Offset: 0x000710C0
		private void ApplyTemplateProperties(Control control)
		{
			object[] array = new object[1];
			ICollection filteredPropertyEntrySet = base.GetFilteredPropertyEntrySet(this._skinBuilder.TemplatePropertyEntries);
			foreach (object obj in filteredPropertyEntrySet)
			{
				TemplatePropertyEntry templatePropertyEntry = (TemplatePropertyEntry)obj;
				try
				{
					if (FastPropertyAccessor.GetProperty(control, templatePropertyEntry.Name, base.InDesigner) == null)
					{
						ControlBuilder builder = templatePropertyEntry.Builder;
						builder.SetServiceProvider(base.ServiceProvider);
						try
						{
							object obj2 = builder.BuildObject(true);
							array[0] = obj2;
						}
						finally
						{
							builder.SetServiceProvider(null);
						}
						MethodInfo setMethod = templatePropertyEntry.PropertyInfo.GetSetMethod();
						Util.InvokeMethod(setMethod, control, array);
					}
				}
				catch (Exception ex)
				{
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x00072FB4 File Offset: 0x000711B4
		private void ApplyComplexProperties(Control control)
		{
			ICollection filteredPropertyEntrySet = base.GetFilteredPropertyEntrySet(this._skinBuilder.ComplexPropertyEntries);
			foreach (object obj in filteredPropertyEntrySet)
			{
				ComplexPropertyEntry complexPropertyEntry = (ComplexPropertyEntry)obj;
				ControlBuilder builder = complexPropertyEntry.Builder;
				if (builder != null)
				{
					string name = complexPropertyEntry.Name;
					if (complexPropertyEntry.ReadOnly)
					{
						object property = FastPropertyAccessor.GetProperty(control, name, base.InDesigner);
						if (property == null)
						{
							continue;
						}
						complexPropertyEntry.Builder.SetServiceProvider(base.ServiceProvider);
						try
						{
							complexPropertyEntry.Builder.InitObject(property);
							continue;
						}
						finally
						{
							complexPropertyEntry.Builder.SetServiceProvider(null);
						}
					}
					object obj2 = complexPropertyEntry.Builder.BuildObject(true);
					object obj3;
					string text;
					PropertyDescriptor mappedPropertyDescriptor = PropertyMapper.GetMappedPropertyDescriptor(control, PropertyMapper.MapNameToPropertyName(name), out obj3, out text, base.InDesigner);
					if (mappedPropertyDescriptor != null)
					{
						string text2 = obj2 as string;
						if (obj2 != null && mappedPropertyDescriptor.Attributes[typeof(UrlPropertyAttribute)] != null && UrlPath.IsRelativeUrl(text2))
						{
							obj2 = this._themePath + text2;
						}
					}
					FastPropertyAccessor.SetProperty(obj3, name, obj2, base.InDesigner);
				}
			}
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x00073108 File Offset: 0x00071308
		private void ApplySimpleProperties(Control control)
		{
			ICollection filteredPropertyEntrySet = base.GetFilteredPropertyEntrySet(this._skinBuilder.SimplePropertyEntries);
			foreach (object obj in filteredPropertyEntrySet)
			{
				SimplePropertyEntry simplePropertyEntry = (SimplePropertyEntry)obj;
				try
				{
					if (simplePropertyEntry.UseSetAttribute)
					{
						base.SetSimpleProperty(simplePropertyEntry, control);
					}
					else
					{
						string text = PropertyMapper.MapNameToPropertyName(simplePropertyEntry.Name);
						object obj2;
						string text2;
						PropertyDescriptor mappedPropertyDescriptor = PropertyMapper.GetMappedPropertyDescriptor(control, text, out obj2, out text2, base.InDesigner);
						if (mappedPropertyDescriptor != null)
						{
							DefaultValueAttribute defaultValueAttribute = (DefaultValueAttribute)mappedPropertyDescriptor.Attributes[typeof(DefaultValueAttribute)];
							object value = mappedPropertyDescriptor.GetValue(obj2);
							if (defaultValueAttribute == null || object.Equals(defaultValueAttribute.Value, value))
							{
								object obj3 = simplePropertyEntry.Value;
								string text3 = obj3 as string;
								if (obj3 != null && mappedPropertyDescriptor.Attributes[typeof(UrlPropertyAttribute)] != null && UrlPath.IsRelativeUrl(text3))
								{
									obj3 = this._themePath + text3;
								}
								base.SetSimpleProperty(simplePropertyEntry, control);
							}
						}
					}
				}
				catch (Exception ex)
				{
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x00073258 File Offset: 0x00071458
		private void ApplyBoundProperties(Control control)
		{
			DataBindingCollection dataBindingCollection = null;
			IAttributeAccessor attributeAccessor = null;
			ICollection filteredPropertyEntrySet = base.GetFilteredPropertyEntrySet(this._skinBuilder.BoundPropertyEntries);
			foreach (object obj in filteredPropertyEntrySet)
			{
				BoundPropertyEntry boundPropertyEntry = (BoundPropertyEntry)obj;
				this.InitBoundProperty(control, boundPropertyEntry, ref dataBindingCollection, ref attributeAccessor);
			}
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x000732CC File Offset: 0x000714CC
		private void InitBoundProperty(Control control, BoundPropertyEntry entry, ref DataBindingCollection dataBindings, ref IAttributeAccessor attributeAccessor)
		{
			string expressionPrefix = entry.ExpressionPrefix;
			if (expressionPrefix.Length == 0)
			{
				if (dataBindings == null && control != null)
				{
					dataBindings = ((IDataBindingsAccessor)control).DataBindings;
				}
				dataBindings.Add(new DataBinding(entry.Name, entry.Type, entry.Expression.Trim()));
				return;
			}
			throw new InvalidOperationException(SR.GetString("ControlBuilder_ExpressionsNotAllowedInThemes"));
		}

		/// <summary>Applies a theme and a control skin to the current control at design time, if a <see cref="T:System.Web.UI.SkinBuilder" /> object is associated with the control. </summary>
		/// <returns>The control instance to which the theme or style sheet theme and any control skin was applied. This is the same instance passed to the builder's <see cref="M:System.Web.UI.SkinBuilder.#ctor(System.Web.UI.ThemeProvider,System.Web.UI.Control,System.Web.UI.ControlBuilder,System.String)" /> constructor. This method will return <see langword="null" /> if no control was passed to the constructor.</returns>
		// Token: 0x06002350 RID: 9040 RVA: 0x0007332A File Offset: 0x0007152A
		public Control ApplyTheme()
		{
			if (this._skinBuilder != null)
			{
				this.ApplySimpleProperties(this._control);
				this.ApplyComplexProperties(this._control);
				this.ApplyBoundProperties(this._control);
				this.ApplyTemplateProperties(this._control);
			}
			return this._control;
		}

		// Token: 0x04001CAF RID: 7343
		private ThemeProvider _provider;

		// Token: 0x04001CB0 RID: 7344
		private Control _control;

		// Token: 0x04001CB1 RID: 7345
		private ControlBuilder _skinBuilder;

		// Token: 0x04001CB2 RID: 7346
		private string _themePath;

		// Token: 0x04001CB3 RID: 7347
		internal static readonly object[] EmptyParams = new object[0];
	}
}
