using System;
using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Web.Http.ModelBinding;
using System.Web.Http.Validation;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.Controllers
{
	/// <summary>Defines extension methods for <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" />.</summary>
	// Token: 0x02000031 RID: 49
	public static class ParameterBindingExtensions
	{
		/// <summary>Binds parameter that results as an error. </summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		/// <param name="message">The error message that describes the reason for fail bind.</param>
		// Token: 0x06000128 RID: 296 RVA: 0x00006E00 File Offset: 0x00005000
		public static HttpParameterBinding BindAsError(this HttpParameterDescriptor parameter, string message)
		{
			return new ErrorParameterBinding(parameter, message);
		}

		/// <summary>Bind the parameter as if it had the given attribute on the declaration.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter to provide binding for.</param>
		/// <param name="attribute">The attribute that describes the binding.</param>
		// Token: 0x06000129 RID: 297 RVA: 0x00006E09 File Offset: 0x00005009
		public static HttpParameterBinding BindWithAttribute(this HttpParameterDescriptor parameter, ParameterBindingAttribute attribute)
		{
			return attribute.GetBinding(parameter);
		}

		/// <summary>Binds parameter by parsing the query string.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		// Token: 0x0600012A RID: 298 RVA: 0x00006E12 File Offset: 0x00005012
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter)
		{
			return parameter.BindWithAttribute(new ModelBinderAttribute());
		}

		/// <summary>Binds parameter by parsing the query string.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		/// <param name="binder">The model binder used to assemble the parameter into an object.</param>
		// Token: 0x0600012B RID: 299 RVA: 0x00006E20 File Offset: 0x00005020
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IModelBinder binder)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IEnumerable<ValueProviderFactory> valueProviderFactories = new ModelBinderAttribute().GetValueProviderFactories(configuration);
			return parameter.BindWithModelBinding(binder, valueProviderFactories);
		}

		/// <summary>Binds parameter by parsing the query string.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		/// <param name="valueProviderFactories">The value provider factories which provide query string parameter data.</param>
		// Token: 0x0600012C RID: 300 RVA: 0x00006E48 File Offset: 0x00005048
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, params ValueProviderFactory[] valueProviderFactories)
		{
			return parameter.BindWithModelBinding((IEnumerable<ValueProviderFactory>)valueProviderFactories);
		}

		/// <summary>Binds parameter by parsing the query string.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		/// <param name="valueProviderFactories">The value provider factories which provide query string parameter data.</param>
		// Token: 0x0600012D RID: 301 RVA: 0x00006E58 File Offset: 0x00005058
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IEnumerable<ValueProviderFactory> valueProviderFactories)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IModelBinder modelBinder = new ModelBinderAttribute().GetModelBinder(configuration, parameter.ParameterType);
			return new ModelBinderParameterBinding(parameter, modelBinder, valueProviderFactories);
		}

		/// <summary>Binds parameter by parsing the query string.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		/// <param name="binder">The model binder used to assemble the parameter into an object.</param>
		/// <param name="valueProviderFactories">The value provider factories which provide query string parameter data.</param>
		// Token: 0x0600012E RID: 302 RVA: 0x00006E86 File Offset: 0x00005086
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IModelBinder binder, IEnumerable<ValueProviderFactory> valueProviderFactories)
		{
			return new ModelBinderParameterBinding(parameter, binder, valueProviderFactories);
		}

		/// <summary>Binds parameter by parsing the HTTP body content.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		// Token: 0x0600012F RID: 303 RVA: 0x00006E90 File Offset: 0x00005090
		public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IEnumerable<MediaTypeFormatter> formatters = configuration.Formatters;
			IBodyModelValidator bodyModelValidator = configuration.Services.GetBodyModelValidator();
			return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
		}

		/// <summary>Binds parameter by parsing the HTTP body content.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		/// <param name="formatters">The list of formatters which provides selection of an appropriate formatter for serializing the parameter into object.</param>
		// Token: 0x06000130 RID: 304 RVA: 0x00006EBF File Offset: 0x000050BF
		public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, params MediaTypeFormatter[] formatters)
		{
			return parameter.BindWithFormatter((IEnumerable<MediaTypeFormatter>)formatters);
		}

		/// <summary>Binds parameter by parsing the HTTP body content.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		/// <param name="formatters">The list of formatters which provides selection of an appropriate formatter for serializing the parameter into object.</param>
		// Token: 0x06000131 RID: 305 RVA: 0x00006ED0 File Offset: 0x000050D0
		public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, IEnumerable<MediaTypeFormatter> formatters)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IBodyModelValidator bodyModelValidator = configuration.Services.GetBodyModelValidator();
			return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
		}

		/// <summary>Binds parameter by parsing the HTTP body content.</summary>
		/// <returns>The HTTP parameter binding object.</returns>
		/// <param name="parameter">The parameter descriptor that describes the parameter to bind.</param>
		/// <param name="formatters">The list of formatters which provides selection of an appropriate formatter for serializing the parameter into object.</param>
		/// <param name="bodyModelValidator">The body model validator used to validate the parameter.</param>
		// Token: 0x06000132 RID: 306 RVA: 0x00006EF8 File Offset: 0x000050F8
		public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, IEnumerable<MediaTypeFormatter> formatters, IBodyModelValidator bodyModelValidator)
		{
			return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
		}
	}
}
