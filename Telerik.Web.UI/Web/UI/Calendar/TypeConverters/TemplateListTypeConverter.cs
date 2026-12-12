using System;
using System.Collections;
using System.ComponentModel;
using Telerik.Web.UI.Calendar.Collections;

namespace Telerik.Web.UI.Calendar.TypeConverters
{
	/// <summary>
	/// Custom Type convertor that gives enhanced selection abilities for the properties that
	/// refer to collections like CalendarDayCollection.
	/// </summary>
	// Token: 0x02001012 RID: 4114
	public class TemplateListTypeConverter : TypeConverter
	{
		/// <summary>
		/// Returns a collection of standard values for the data type this type
		/// converter is designed for when provided with a format context.
		/// </summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" />
		/// that provides a format context that can be used to extract additional information
		/// about the environment from which this converter is invoked. This parameter or
		/// properties of this parameter can be null.</param>
		/// <returns>
		/// A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" />
		/// that holds a standard set of valid values, or null if the data type does not
		/// support a standard set of values.
		/// </returns>
		// Token: 0x0600A1DD RID: 41437 RVA: 0x0023F858 File Offset: 0x0023DA58
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			ArrayList arrayList = new ArrayList();
			RadCalendarDay radCalendarDay = null;
			if (context != null && context.Instance != null && context.PropertyDescriptor != null)
			{
				if (context.Instance is RadCalendarDay)
				{
					radCalendarDay = (RadCalendarDay)context.Instance;
				}
				if (radCalendarDay.ParentCalendar != null)
				{
					CalendarDayTemplateCollection calendarDayTemplates = radCalendarDay.ParentCalendar.CalendarDayTemplates;
					arrayList.Add(string.Empty);
					for (int i = 0; i < calendarDayTemplates.Count; i++)
					{
						arrayList.Add(calendarDayTemplates[i].ID);
					}
					return new TypeConverter.StandardValuesCollection(arrayList);
				}
			}
			return null;
		}

		/// <summary>
		/// Returns whether the collection of standard values returned from <see cref="M:System.ComponentModel.TypeConverter.GetStandardValues" />
		/// is an exclusive list of possible values, using the specified context.
		/// </summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" />
		/// that provides a format context.</param>
		/// <returns>
		/// true if the <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" />
		/// returned from <see cref="M:System.ComponentModel.TypeConverter.GetStandardValues" />
		/// is an exhaustive list of possible values; false if other values are possible.
		/// </returns>
		// Token: 0x0600A1DE RID: 41438 RVA: 0x0023F8EC File Offset: 0x0023DAEC
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>
		/// Returns whether this object supports a standard set of values that can
		/// be picked from a list, using the specified context.
		/// </summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" />
		/// that provides a format context.</param>
		/// <returns>
		/// true if <see cref="M:System.ComponentModel.TypeConverter.GetStandardValues" />
		/// should be called to find a common set of values the object supports; otherwise,
		/// false.
		/// </returns>
		// Token: 0x0600A1DF RID: 41439 RVA: 0x0023F8EF File Offset: 0x0023DAEF
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
