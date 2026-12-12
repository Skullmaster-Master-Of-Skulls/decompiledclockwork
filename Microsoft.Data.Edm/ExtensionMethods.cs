using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Evaluation;
using Microsoft.Data.Edm.Expressions;
using Microsoft.Data.Edm.Internal;
using Microsoft.Data.Edm.Validation;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Contains extension methods for <see cref="T:Microsoft.Data.Edm.IEdmModel" /> interfaces.
	/// </summary>
	// Token: 0x020001B3 RID: 435
	public static class ExtensionMethods
	{
		/// <summary>
		/// Gets the value for the EDM version of the <paramref name="model" />.
		/// </summary>
		/// <param name="model">Model the version has been set for.</param>
		/// <returns>The version.</returns>
		// Token: 0x06000A33 RID: 2611 RVA: 0x0001D3C3 File Offset: 0x0001B5C3
		public static Version GetEdmVersion(this IEdmModel model)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			return model.GetAnnotationValue<Version>(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "EdmVersion");
		}

		/// <summary>
		/// Sets a value of EDM version attribute of the <paramref name="model" />.
		/// </summary>
		/// <param name="model">The model the version should be set for.</param>
		/// <param name="version">The version.</param>
		// Token: 0x06000A34 RID: 2612 RVA: 0x0001D3E2 File Offset: 0x0001B5E2
		public static void SetEdmVersion(this IEdmModel model, Version version)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			model.SetAnnotationValue(model, "http://schemas.microsoft.com/ado/2011/04/edm/internal", "EdmVersion", version);
		}

		/// <summary>
		/// Searches for a type with the given name in this model and all referenced models and returns null if no such type exists.
		/// </summary>
		/// <param name="model">The model to search.</param>
		/// <param name="qualifiedName">The qualified name of the type being found.</param>
		/// <returns>The requested type, or null if no such type exists.</returns>
		// Token: 0x06000A35 RID: 2613 RVA: 0x0001D402 File Offset: 0x0001B602
		public static IEdmSchemaType FindType(this IEdmModel model, string qualifiedName)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<string>(qualifiedName, "qualifiedName");
			return model.FindAcrossModels<IEdmSchemaType>(qualifiedName, ExtensionMethods.findType, new Func<IEdmSchemaType, IEdmSchemaType, IEdmSchemaType>(RegistrationHelper.CreateAmbiguousTypeBinding));
		}

		/// <summary>
		/// Searches for a value term with the given name in this model and all referenced models and returns null if no such value term exists.
		/// </summary>
		/// <param name="model">The model to search.</param>
		/// <param name="qualifiedName">The qualified name of the value term being found.</param>
		/// <returns>The requested value term, or null if no such value term exists.</returns>
		// Token: 0x06000A36 RID: 2614 RVA: 0x0001D434 File Offset: 0x0001B634
		public static IEdmValueTerm FindValueTerm(this IEdmModel model, string qualifiedName)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<string>(qualifiedName, "qualifiedName");
			return model.FindAcrossModels<IEdmValueTerm>(qualifiedName, ExtensionMethods.findValueTerm, new Func<IEdmValueTerm, IEdmValueTerm, IEdmValueTerm>(RegistrationHelper.CreateAmbiguousValueTermBinding));
		}

		/// <summary>
		/// Searches for functions with the given name in this model and all referenced models and returns an empty enumerable if no such functions exist.
		/// </summary>
		/// <param name="model">The model to search.</param>
		/// <param name="qualifiedName">The qualified name of the functions being found.</param>
		/// <returns>The requested functions.</returns>
		// Token: 0x06000A37 RID: 2615 RVA: 0x0001D466 File Offset: 0x0001B666
		public static IEnumerable<IEdmFunction> FindFunctions(this IEdmModel model, string qualifiedName)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<string>(qualifiedName, "qualifiedName");
			return model.FindAcrossModels<IEnumerable<IEdmFunction>>(qualifiedName, ExtensionMethods.findFunctions, ExtensionMethods.mergeFunctions);
		}

		/// <summary>
		/// Searches for an entity container with the given name in this model and all referenced models and returns null if no such entity container exists.
		/// </summary>
		/// <param name="model">The model to search.</param>
		/// <param name="qualifiedName">The qualified name of the entity container being found.</param>
		/// <returns>The requested entity container, or null if no such entity container exists.</returns>
		// Token: 0x06000A38 RID: 2616 RVA: 0x0001D491 File Offset: 0x0001B691
		public static IEdmEntityContainer FindEntityContainer(this IEdmModel model, string qualifiedName)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<string>(qualifiedName, "qualifiedName");
			return model.FindAcrossModels<IEdmEntityContainer>(qualifiedName, ExtensionMethods.findEntityContainer, new Func<IEdmEntityContainer, IEdmEntityContainer, IEdmEntityContainer>(RegistrationHelper.CreateAmbiguousEntityContainerBinding));
		}

		/// <summary>
		/// Gets the entity containers belonging to this model.
		/// </summary>
		/// <param name="model">Model to search for entity containers.</param>
		/// <returns>Entity containers belonging to this model.</returns>
		// Token: 0x06000A39 RID: 2617 RVA: 0x0001D4C3 File Offset: 0x0001B6C3
		public static IEnumerable<IEdmEntityContainer> EntityContainers(this IEdmModel model)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			return model.SchemaElements.OfType<IEdmEntityContainer>();
		}

		/// <summary>
		/// Gets an annotatable element's vocabulary annotations defined in a specific model and models referenced by that model.
		/// </summary>
		/// <param name="model">The model to search.</param>
		/// <param name="element">Element to check for annotations.</param>
		/// <returns>Annotations attached to the element (or, if the element is a type, to its base types) by this model or by models referenced by this model.</returns>
		// Token: 0x06000A3A RID: 2618 RVA: 0x0001D4DC File Offset: 0x0001B6DC
		public static IEnumerable<IEdmVocabularyAnnotation> FindVocabularyAnnotationsIncludingInheritedAnnotations(this IEdmModel model, IEdmVocabularyAnnotatable element)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			IEnumerable<IEdmVocabularyAnnotation> enumerable = model.FindDeclaredVocabularyAnnotations(element);
			IEdmStructuredType edmStructuredType = element as IEdmStructuredType;
			if (edmStructuredType != null)
			{
				for (edmStructuredType = edmStructuredType.BaseType; edmStructuredType != null; edmStructuredType = edmStructuredType.BaseType)
				{
					IEdmVocabularyAnnotatable edmVocabularyAnnotatable = edmStructuredType as IEdmVocabularyAnnotatable;
					if (edmVocabularyAnnotatable != null)
					{
						enumerable = enumerable.Concat<IEdmVocabularyAnnotation>(model.FindDeclaredVocabularyAnnotations(edmVocabularyAnnotatable));
					}
				}
			}
			return enumerable;
		}

		/// <summary>
		/// Gets an annotatable element's vocabulary annotations defined in a specific model and models referenced by that model.
		/// </summary>
		/// <param name="model">The model to search.</param>
		/// <param name="element">Element to check for annotations.</param>
		/// <returns>Annotations attached to the element by this model or by models referenced by this model.</returns>
		// Token: 0x06000A3B RID: 2619 RVA: 0x0001D540 File Offset: 0x0001B740
		public static IEnumerable<IEdmVocabularyAnnotation> FindVocabularyAnnotations(this IEdmModel model, IEdmVocabularyAnnotatable element)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			IEnumerable<IEdmVocabularyAnnotation> enumerable = model.FindVocabularyAnnotationsIncludingInheritedAnnotations(element);
			foreach (IEdmModel edmModel in model.ReferencedModels)
			{
				enumerable = enumerable.Concat<IEdmVocabularyAnnotation>(edmModel.FindVocabularyAnnotationsIncludingInheritedAnnotations(element));
			}
			return enumerable;
		}

		/// <summary>
		/// Gets an annotatable element's vocabulary annotations that bind a particular term.
		/// </summary>
		/// <typeparam name="T">Type of the annotation being returned.</typeparam>
		/// <param name="model">Model to search.</param>
		/// <param name="element">Element to check for annotations.</param>
		/// <param name="term">Term to search for.</param>
		/// <returns>Annotations attached to the element by this model or by models referenced by this model that bind the term.</returns>
		// Token: 0x06000A3C RID: 2620 RVA: 0x0001D5B8 File Offset: 0x0001B7B8
		public static IEnumerable<T> FindVocabularyAnnotations<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term) where T : IEdmVocabularyAnnotation
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<IEdmTerm>(term, "term");
			return model.FindVocabularyAnnotations<T>(element, term, null);
		}

		/// <summary>
		/// Gets an annotatable element's vocabulary annotations that bind a particular term.
		/// </summary>
		/// <typeparam name="T">Type of the annotation being returned.</typeparam>
		/// <param name="model">Model to search.</param>
		/// <param name="element">Element to check for annotations.</param>
		/// <param name="term">Term to search for.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <returns>Annotations attached to the element by this model or by models referenced by this model that bind the term with the given qualifier.</returns>
		// Token: 0x06000A3D RID: 2621 RVA: 0x0001D5E8 File Offset: 0x0001B7E8
		public static IEnumerable<T> FindVocabularyAnnotations<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmTerm term, string qualifier) where T : IEdmVocabularyAnnotation
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<IEdmTerm>(term, "term");
			List<T> list = null;
			foreach (T t in model.FindVocabularyAnnotations(element).OfType<T>())
			{
				if (t.Term == term && (qualifier == null || qualifier == t.Qualifier))
				{
					if (list == null)
					{
						list = new List<T>();
					}
					list.Add(t);
				}
			}
			return list ?? Enumerable.Empty<T>();
		}

		/// <summary>
		/// Gets an annotatable element's vocabulary annotations that bind a particular term.
		/// </summary>
		/// <typeparam name="T">Type of the annotation being returned.</typeparam>
		/// <param name="model">Model to search.</param>
		/// <param name="element">Element to check for annotations.</param>
		/// <param name="termName">Name of the term to search for.</param>
		/// <returns>Annotations attached to the element by this model or by models referenced by this model that bind the term.</returns>
		// Token: 0x06000A3E RID: 2622 RVA: 0x0001D69C File Offset: 0x0001B89C
		public static IEnumerable<T> FindVocabularyAnnotations<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName) where T : IEdmVocabularyAnnotation
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			return model.FindVocabularyAnnotations<T>(element, termName, null);
		}

		/// <summary>
		/// Gets an annotatable element's vocabulary annotations that bind a particular term.
		/// </summary>
		/// <typeparam name="T">Type of the annotation being returned.</typeparam>
		/// <param name="model">Model to search.</param>
		/// <param name="element">Element to check for annotations.</param>
		/// <param name="termName">Name of the term to search for.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <returns>Annotations attached to the element by this model or by models referenced by this model that bind the term with the given qualifier.</returns>
		// Token: 0x06000A3F RID: 2623 RVA: 0x0001D968 File Offset: 0x0001BB68
		public static IEnumerable<T> FindVocabularyAnnotations<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, string qualifier) where T : IEdmVocabularyAnnotation
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			string namespaceName;
			string name;
			if (EdmUtil.TryGetNamespaceNameFromQualifiedName(termName, out namespaceName, out name))
			{
				foreach (T annotation in model.FindVocabularyAnnotations(element).OfType<T>())
				{
					T t = annotation;
					IEdmTerm annotationTerm = t.Term;
					if (annotationTerm.Namespace == namespaceName && annotationTerm.Name == name)
					{
						if (qualifier != null)
						{
							T t2 = annotation;
							if (!(qualifier == t2.Qualifier))
							{
								continue;
							}
						}
						yield return annotation;
					}
				}
			}
			yield break;
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a property of a term type that has been applied to the type of a value.
		/// </summary>
		/// <param name="model">Model to search for type annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="property">Property to evaluate.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the property evaluated against the supplied value, or null if no relevant type annotation exists.</returns>
		// Token: 0x06000A40 RID: 2624 RVA: 0x0001D99C File Offset: 0x0001BB9C
		public static IEdmValue GetPropertyValue(this IEdmModel model, IEdmStructuredValue context, IEdmProperty property, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<IEdmProperty>(property, "property");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "expressionEvaluator");
			return model.GetPropertyValue<IEdmValue>(context, context.Type.AsEntity().EntityDefinition(), property, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a property of a term type that has been applied to the type of a value.
		/// </summary>
		/// <param name="model">Model to search for type annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="property">Property to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the property evaluated against the supplied value, or null if no relevant type annotation exists.</returns>
		// Token: 0x06000A41 RID: 2625 RVA: 0x0001DA00 File Offset: 0x0001BC00
		public static IEdmValue GetPropertyValue(this IEdmModel model, IEdmStructuredValue context, IEdmProperty property, string qualifier, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<IEdmProperty>(property, "property");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "expressionEvaluator");
			return model.GetPropertyValue<IEdmValue>(context, context.Type.AsEntity().EntityDefinition(), property, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the CLR value of a property of a term type that has been applied to the type of a value.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for type annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="property">Property to evaluate.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the property evaluated against the supplied value, or default(<typeparamref name="T" />) if no relevant type annotation exists.</returns>
		// Token: 0x06000A42 RID: 2626 RVA: 0x0001DA64 File Offset: 0x0001BC64
		public static T GetPropertyValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmProperty property, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<IEdmProperty>(property, "property");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetPropertyValue<T>(context, context.Type.AsEntity().EntityDefinition(), property, null, new Func<IEdmExpression, IEdmStructuredValue, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the CLR value of a property of a term type that has been applied to the type of a value.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for type annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="property">Property to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the property evaluated against the supplied value, or default(<typeparamref name="T" />) if no relevant type annotation exists.</returns>
		// Token: 0x06000A43 RID: 2627 RVA: 0x0001DAC8 File Offset: 0x0001BCC8
		public static T GetPropertyValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmProperty property, string qualifier, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<IEdmProperty>(property, "property");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetPropertyValue<T>(context, context.Type.AsEntity().EntityDefinition(), property, qualifier, new Func<IEdmExpression, IEdmStructuredValue, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a vocabulary term that has been applied to the type of a value.
		/// </summary>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="termName">Name of the term to evaluate.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A44 RID: 2628 RVA: 0x0001DB2C File Offset: 0x0001BD2C
		public static IEdmValue GetTermValue(this IEdmModel model, IEdmStructuredValue context, string termName, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "expressionEvaluator");
			return model.GetTermValue<IEdmValue>(context, context.Type.AsEntity().EntityDefinition(), termName, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a vocabulary term that has been applied to the type of a value.
		/// </summary>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="termName">Name of the term to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A45 RID: 2629 RVA: 0x0001DB90 File Offset: 0x0001BD90
		public static IEdmValue GetTermValue(this IEdmModel model, IEdmStructuredValue context, string termName, string qualifier, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "expressionEvaluator");
			return model.GetTermValue<IEdmValue>(context, context.Type.AsEntity().EntityDefinition(), termName, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a vocabulary term that has been applied to the type of a value.
		/// </summary>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="term">Term to evaluate.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A46 RID: 2630 RVA: 0x0001DBF4 File Offset: 0x0001BDF4
		public static IEdmValue GetTermValue(this IEdmModel model, IEdmStructuredValue context, IEdmValueTerm term, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<IEdmValueTerm>(term, "term");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "expressionEvaluator");
			return model.GetTermValue<IEdmValue>(context, context.Type.AsEntity().EntityDefinition(), term, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a vocabulary term that has been applied to the type of a value.
		/// </summary>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="term">Term to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A47 RID: 2631 RVA: 0x0001DC58 File Offset: 0x0001BE58
		public static IEdmValue GetTermValue(this IEdmModel model, IEdmStructuredValue context, IEdmValueTerm term, string qualifier, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<IEdmValueTerm>(term, "term");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "expressionEvaluator");
			return model.GetTermValue<IEdmValue>(context, context.Type.AsEntity().EntityDefinition(), term, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the CLR value of a vocabulary term that has been applied to the type of a value.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="termName">Name of the term to evaluate.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A48 RID: 2632 RVA: 0x0001DCBC File Offset: 0x0001BEBC
		public static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, string termName, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetTermValue<T>(context, context.Type.AsEntity().EntityDefinition(), termName, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the CLR value of a vocabulary term that has been applied to the type of a value.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="termName">Name of the term to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A49 RID: 2633 RVA: 0x0001DD20 File Offset: 0x0001BF20
		public static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, string termName, string qualifier, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetTermValue<T>(context, context.Type.AsEntity().EntityDefinition(), termName, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the CLR value of a vocabulary term that has been applied to the type of a value.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="term">Term to evaluate.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A4A RID: 2634 RVA: 0x0001DD84 File Offset: 0x0001BF84
		public static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmValueTerm term, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<IEdmValueTerm>(term, "term");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetTermValue<T>(context, context.Type.AsEntity().EntityDefinition(), term, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the CLR value of a vocabulary term that has been applied to the type of a value.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="context">Value to use as context in evaluation.</param>
		/// <param name="term">Term to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A4B RID: 2635 RVA: 0x0001DDE8 File Offset: 0x0001BFE8
		public static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmValueTerm term, string qualifier, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmStructuredValue>(context, "context");
			EdmUtil.CheckArgumentNull<IEdmValueTerm>(term, "term");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetTermValue<T>(context, context.Type.AsEntity().EntityDefinition(), term, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a vocabulary term that has been applied to an element.
		/// </summary>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="element">Annotated element.</param>
		/// <param name="termName">Name of the term to evaluate.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A4C RID: 2636 RVA: 0x0001DE4C File Offset: 0x0001C04C
		public static IEdmValue GetTermValue(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "evaluator");
			return model.GetTermValue<IEdmValue>(element, termName, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a vocabulary term that has been applied to an element.
		/// </summary>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="element">Annotated element.</param>
		/// <param name="termName">Name of the term to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A4D RID: 2637 RVA: 0x0001DEA0 File Offset: 0x0001C0A0
		public static IEdmValue GetTermValue(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, string qualifier, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "evaluator");
			return model.GetTermValue<IEdmValue>(element, termName, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a vocabulary term that has been applied to an element.
		/// </summary>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="element">Annotated element.</param>
		/// <param name="term">Term to evaluate.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A4E RID: 2638 RVA: 0x0001DEF4 File Offset: 0x0001C0F4
		public static IEdmValue GetTermValue(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmValueTerm term, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<IEdmValueTerm>(term, "term");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "evaluator");
			return model.GetTermValue<IEdmValue>(element, term, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> of a vocabulary term that has been applied to an element.
		/// </summary>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="element">Annotated element.</param>
		/// <param name="term">Term to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="expressionEvaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A4F RID: 2639 RVA: 0x0001DF48 File Offset: 0x0001C148
		public static IEdmValue GetTermValue(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmValueTerm term, string qualifier, EdmExpressionEvaluator expressionEvaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<IEdmValueTerm>(term, "term");
			EdmUtil.CheckArgumentNull<EdmExpressionEvaluator>(expressionEvaluator, "evaluator");
			return model.GetTermValue<IEdmValue>(element, term, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, IEdmValue>(expressionEvaluator.Evaluate));
		}

		/// <summary>
		/// Gets the CLR value of a vocabulary term that has been applied to an element.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="element">Annotated element.</param>
		/// <param name="termName">Name of the term to evaluate.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A50 RID: 2640 RVA: 0x0001DF9C File Offset: 0x0001C19C
		public static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetTermValue<T>(element, termName, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the CLR value of a vocabulary term that has been applied to an element.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="element">Annotated element.</param>
		/// <param name="termName">Name of the term to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A51 RID: 2641 RVA: 0x0001DFF0 File Offset: 0x0001C1F0
		public static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, string qualifier, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<string>(termName, "termName");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetTermValue<T>(element, termName, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the CLR value of a vocabulary term that has been applied to an element.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="element">Annotated element.</param>
		/// <param name="term">Term to evaluate.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A52 RID: 2642 RVA: 0x0001E044 File Offset: 0x0001C244
		public static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmValueTerm term, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<IEdmValueTerm>(term, "term");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetTermValue<T>(element, term, null, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets the CLR value of a vocabulary term that has been applied to an element.
		/// </summary>
		/// <typeparam name="T">The CLR type of the value to be returned.</typeparam>
		/// <param name="model">Model to search for term annotations.</param>
		/// <param name="element">Annotated element.</param>
		/// <param name="term">Term to evaluate.</param>
		/// <param name="qualifier">Qualifier to apply.</param>
		/// <param name="evaluator">Evaluator to use to perform expression evaluation.</param>
		/// <returns>Value of the term evaluated against the supplied value.</returns>
		// Token: 0x06000A53 RID: 2643 RVA: 0x0001E098 File Offset: 0x0001C298
		public static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmValueTerm term, string qualifier, EdmToClrEvaluator evaluator)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<IEdmValueTerm>(term, "term");
			EdmUtil.CheckArgumentNull<EdmToClrEvaluator>(evaluator, "evaluator");
			return model.GetTermValue<T>(element, term, qualifier, new Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T>(evaluator.EvaluateToClrValue<T>));
		}

		/// <summary>
		/// Gets documentation for a specified element.
		/// </summary>
		/// <param name="model">The model containing the documentation.</param>
		/// <param name="element">The element.</param>
		/// <returns>Documentation that exists on the element. Otherwise, null.</returns>
		// Token: 0x06000A54 RID: 2644 RVA: 0x0001E0EC File Offset: 0x0001C2EC
		public static IEdmDocumentation GetDocumentation(this IEdmModel model, IEdmElement element)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			return (IEdmDocumentation)model.GetAnnotationValue(element, "http://schemas.microsoft.com/ado/2011/04/edm/documentation", "Documentation");
		}

		/// <summary>
		/// Sets documentation for a specified element.
		/// </summary>
		/// <param name="model">The model containing the documentation.</param>
		/// <param name="element">The element.</param>
		/// <param name="documentation">Documentation to set.</param>
		// Token: 0x06000A55 RID: 2645 RVA: 0x0001E11C File Offset: 0x0001C31C
		public static void SetDocumentation(this IEdmModel model, IEdmElement element, IEdmDocumentation documentation)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			model.SetAnnotationValue(element, "http://schemas.microsoft.com/ado/2011/04/edm/documentation", "Documentation", documentation);
		}

		/// <summary>
		/// Gets an annotation value corresponding to the given namespace and name provided.
		/// </summary>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="element">The annotated element.</param>
		/// <param name="namespaceName">Namespace of the annotation.</param>
		/// <param name="localName">Name of the annotation inside the namespace.</param>
		/// <returns>The requested annotation value, if it exists. Otherwise, null.</returns>
		// Token: 0x06000A56 RID: 2646 RVA: 0x0001E148 File Offset: 0x0001C348
		public static object GetAnnotationValue(this IEdmModel model, IEdmElement element, string namespaceName, string localName)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			return model.DirectValueAnnotationsManager.GetAnnotationValue(element, namespaceName, localName);
		}

		/// <summary>
		/// Gets an annotation value corresponding to the given namespace and name provided.
		/// </summary>
		/// <typeparam name="T">Type of the annotation being returned.</typeparam>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="element">The annotated element.</param>
		/// <param name="namespaceName">Namespace of the annotation.</param>
		/// <param name="localName">Name of the annotation inside the namespace.</param>
		/// <returns>The requested annotation value, if it exists. Otherwise, null.</returns>
		// Token: 0x06000A57 RID: 2647 RVA: 0x0001E170 File Offset: 0x0001C370
		public static T GetAnnotationValue<T>(this IEdmModel model, IEdmElement element, string namespaceName, string localName) where T : class
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			return ExtensionMethods.AnnotationValue<T>(model.GetAnnotationValue(element, namespaceName, localName));
		}

		/// <summary>
		/// Gets an annotation value from an annotatable element.
		/// </summary>
		/// <typeparam name="T">Type of the annotation being returned.</typeparam>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="element">The annotated element.</param>
		/// <returns>The requested annotation, if it exists. Otherwise, null.</returns>
		/// <remarks>
		/// Strongly-typed wrappers for unnamed annotations keyed by CLR type.
		/// </remarks>
		// Token: 0x06000A58 RID: 2648 RVA: 0x0001E198 File Offset: 0x0001C398
		public static T GetAnnotationValue<T>(this IEdmModel model, IEdmElement element) where T : class
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			return model.GetAnnotationValue<T>(element, "http://schemas.microsoft.com/ado/2011/04/edm/internal", ExtensionMethods.TypeName<T>.LocalName);
		}

		/// <summary>
		/// Sets an annotation value for an EDM element. If the value is null, no annotation is added and an existing annotation with the same name is removed.
		/// </summary>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="element">The annotated element.</param>
		/// <param name="namespaceName">Namespace that the annotation belongs to.</param>
		/// <param name="localName">Name of the annotation within the namespace.</param>
		/// <param name="value">Value of the new annotation.</param>
		// Token: 0x06000A59 RID: 2649 RVA: 0x0001E1C3 File Offset: 0x0001C3C3
		public static void SetAnnotationValue(this IEdmModel model, IEdmElement element, string namespaceName, string localName, object value)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			model.DirectValueAnnotationsManager.SetAnnotationValue(element, namespaceName, localName, value);
		}

		/// <summary>
		/// Gets all schema elements from the model, and models referenced by it.
		/// </summary>
		/// <param name="model">Model to search for elements</param>
		/// <returns>Schema elements from the model, and models referenced by it.</returns>
		// Token: 0x06000A5A RID: 2650 RVA: 0x0001E1F0 File Offset: 0x0001C3F0
		public static IEnumerable<IEdmSchemaElement> SchemaElementsAcrossModels(this IEdmModel model)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			IEnumerable<IEdmSchemaElement> enumerable = new IEdmSchemaElement[0];
			foreach (IEdmModel edmModel in model.ReferencedModels)
			{
				enumerable = enumerable.Concat<IEdmSchemaElement>(edmModel.SchemaElements);
			}
			enumerable = enumerable.Concat<IEdmSchemaElement>(model.SchemaElements);
			return enumerable;
		}

		/// <summary>
		/// Finds a list of types that derive from the supplied type directly or indirectly, and across models.
		/// </summary>
		/// <param name="model">The model types are being found on.</param>
		/// <param name="baseType">The base type that derived types are being searched for.</param>
		/// <returns>A list of types that derive from the type.</returns>
		// Token: 0x06000A5B RID: 2651 RVA: 0x0001E264 File Offset: 0x0001C464
		public static IEnumerable<IEdmStructuredType> FindAllDerivedTypes(this IEdmModel model, IEdmStructuredType baseType)
		{
			List<IEdmStructuredType> list = new List<IEdmStructuredType>();
			if (baseType is IEdmSchemaElement)
			{
				model.DerivedFrom(baseType, new HashSetInternal<IEdmStructuredType>(), list);
			}
			return list;
		}

		/// <summary>
		/// Sets an annotation value on an annotatable element.
		/// </summary>
		/// <typeparam name="T">Type of the annotation being set.</typeparam>
		///  <param name="model">The model containing the annotation.</param>
		/// <param name="element">The annotated element.</param>
		/// <param name="value">Value of the new annotation.</param>
		// Token: 0x06000A5C RID: 2652 RVA: 0x0001E28D File Offset: 0x0001C48D
		public static void SetAnnotationValue<T>(this IEdmModel model, IEdmElement element, T value) where T : class
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			model.SetAnnotationValue(element, "http://schemas.microsoft.com/ado/2011/04/edm/internal", ExtensionMethods.TypeName<T>.LocalName, value);
		}

		/// <summary>
		/// Retrieves a set of annotation values. For each requested value, returns null if no annotation with the given name exists for the given element.
		/// </summary>
		/// <param name="model">The model in which to find the annotations.</param>
		/// <param name="annotations">The set of requested annotations.</param>
		/// <returns>Returns values that correspond to the provided annotations. A value is null if no annotation with the given name exists for the given element.</returns>
		// Token: 0x06000A5D RID: 2653 RVA: 0x0001E2BE File Offset: 0x0001C4BE
		public static object[] GetAnnotationValues(this IEdmModel model, IEnumerable<IEdmDirectValueAnnotationBinding> annotations)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEnumerable<IEdmDirectValueAnnotationBinding>>(annotations, "annotations");
			return model.DirectValueAnnotationsManager.GetAnnotationValues(annotations);
		}

		/// <summary>
		/// Sets a set of annotation values. If a supplied value is null, no annotation is added and an existing annotation with the same name is removed.
		/// </summary>
		/// <param name="model">The model in which to set the annotations.</param>
		/// <param name="annotations">The annotations to set.</param>
		// Token: 0x06000A5E RID: 2654 RVA: 0x0001E2E4 File Offset: 0x0001C4E4
		public static void SetAnnotationValues(this IEdmModel model, IEnumerable<IEdmDirectValueAnnotationBinding> annotations)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEnumerable<IEdmDirectValueAnnotationBinding>>(annotations, "annotations");
			model.DirectValueAnnotationsManager.SetAnnotationValues(annotations);
		}

		/// <summary>
		/// Gets the direct value annotations for an element.
		/// </summary>
		/// <param name="model">The model containing the annotations.</param>
		/// <param name="element">The annotated element.</param>
		/// <returns>The immediate value annotations of the element.</returns>
		// Token: 0x06000A5F RID: 2655 RVA: 0x0001E30A File Offset: 0x0001C50A
		public static IEnumerable<IEdmDirectValueAnnotation> DirectValueAnnotations(this IEdmModel model, IEdmElement element)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<IEdmElement>(element, "element");
			return model.DirectValueAnnotationsManager.GetDirectValueAnnotations(element);
		}

		/// <summary>
		/// Gets the location of this element.
		/// </summary>
		/// <param name="item">Reference to the calling object.</param>
		/// <returns>The location of the element.</returns>
		// Token: 0x06000A60 RID: 2656 RVA: 0x0001E330 File Offset: 0x0001C530
		public static EdmLocation Location(this IEdmElement item)
		{
			EdmUtil.CheckArgumentNull<IEdmElement>(item, "item");
			IEdmLocatable edmLocatable = item as IEdmLocatable;
			if (edmLocatable == null || edmLocatable.Location == null)
			{
				return new ObjectLocation(item);
			}
			return edmLocatable.Location;
		}

		/// <summary>
		/// Gets an annotatable element's vocabulary annotations as seen from a particular model.
		/// </summary>
		/// <param name="element">Reference to the calling object.</param>
		/// <param name="model">Model to check for annotations.</param>
		/// <returns>Annotations attached to the element by the model or by models referenced by the model.</returns>
		// Token: 0x06000A61 RID: 2657 RVA: 0x0001E368 File Offset: 0x0001C568
		public static IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations(this IEdmVocabularyAnnotatable element, IEdmModel model)
		{
			EdmUtil.CheckArgumentNull<IEdmVocabularyAnnotatable>(element, "element");
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			return model.FindVocabularyAnnotations(element);
		}

		/// <summary>
		/// Gets the full name of the element.
		/// </summary>
		/// <param name="element">Reference to the calling object.</param>
		/// <returns>The full name of the element.</returns>
		// Token: 0x06000A62 RID: 2658 RVA: 0x0001E389 File Offset: 0x0001C589
		public static string FullName(this IEdmSchemaElement element)
		{
			EdmUtil.CheckArgumentNull<IEdmSchemaElement>(element, "element");
			return (element.Namespace ?? string.Empty) + "." + (element.Name ?? string.Empty);
		}

		/// <summary>
		/// Returns entity sets belonging to an IEdmEntityContainer.
		/// </summary>
		/// <param name="container">Reference to the calling object.</param>
		/// <returns>Entity sets belonging to an IEdmEntityContainer.</returns>
		// Token: 0x06000A63 RID: 2659 RVA: 0x0001E3BF File Offset: 0x0001C5BF
		public static IEnumerable<IEdmEntitySet> EntitySets(this IEdmEntityContainer container)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityContainer>(container, "container");
			return container.Elements.OfType<IEdmEntitySet>();
		}

		/// <summary>
		/// Returns function imports belonging to an IEdmEntityContainer.
		/// </summary>
		/// <param name="container">Reference to the calling object.</param>
		/// <returns>Function imports belonging to an IEdmEntityContainer.</returns>
		// Token: 0x06000A64 RID: 2660 RVA: 0x0001E3D8 File Offset: 0x0001C5D8
		public static IEnumerable<IEdmFunctionImport> FunctionImports(this IEdmEntityContainer container)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityContainer>(container, "container");
			return container.Elements.OfType<IEdmFunctionImport>();
		}

		/// <summary>
		/// Gets the type kind of the type references definition.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The type kind of the reference.</returns>
		// Token: 0x06000A65 RID: 2661 RVA: 0x0001E3F4 File Offset: 0x0001C5F4
		public static EdmTypeKind TypeKind(this IEdmTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmTypeReference>(type, "type");
			IEdmType definition = type.Definition;
			if (definition == null)
			{
				return EdmTypeKind.None;
			}
			return definition.TypeKind;
		}

		/// <summary>
		/// Gets the full name of the definition referred to by the type reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The full name of this references definition.</returns>
		// Token: 0x06000A66 RID: 2662 RVA: 0x0001E420 File Offset: 0x0001C620
		public static string FullName(this IEdmTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmTypeReference>(type, "type");
			IEdmSchemaElement edmSchemaElement = type.Definition as IEdmSchemaElement;
			if (edmSchemaElement == null)
			{
				return null;
			}
			return edmSchemaElement.FullName();
		}

		/// <summary>
		/// Gets the definition of this primitive type reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>Definition of this primitive type reference.</returns>
		// Token: 0x06000A67 RID: 2663 RVA: 0x0001E450 File Offset: 0x0001C650
		public static IEdmPrimitiveType PrimitiveDefinition(this IEdmPrimitiveTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmPrimitiveTypeReference>(type, "type");
			return (IEdmPrimitiveType)type.Definition;
		}

		/// <summary>
		/// Gets the primitive kind of the definition referred to by this type reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>Primitive kind of the definition of this reference.</returns>
		// Token: 0x06000A68 RID: 2664 RVA: 0x0001E46C File Offset: 0x0001C66C
		public static EdmPrimitiveTypeKind PrimitiveKind(this IEdmPrimitiveTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmPrimitiveTypeReference>(type, "type");
			IEdmPrimitiveType edmPrimitiveType = type.PrimitiveDefinition();
			if (edmPrimitiveType == null)
			{
				return EdmPrimitiveTypeKind.None;
			}
			return edmPrimitiveType.PrimitiveKind;
		}

		/// <summary>
		/// Gets all properties of the structured type definition and its base types.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>Properties of this type.</returns>
		// Token: 0x06000A69 RID: 2665 RVA: 0x0001E71C File Offset: 0x0001C91C
		public static IEnumerable<IEdmProperty> Properties(this IEdmStructuredType type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredType>(type, "type");
			if (type.BaseType != null)
			{
				foreach (IEdmProperty baseProperty in type.BaseType.Properties())
				{
					yield return baseProperty;
				}
			}
			if (type.DeclaredProperties != null)
			{
				foreach (IEdmProperty declaredProperty in type.DeclaredProperties)
				{
					yield return declaredProperty;
				}
			}
			yield break;
		}

		/// <summary>
		/// Gets all structural properties declared in the IEdmStructuredTypeDefinition.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>All structural properties declared in the IEdmStructuredTypeDefinition.</returns>
		// Token: 0x06000A6A RID: 2666 RVA: 0x0001E739 File Offset: 0x0001C939
		public static IEnumerable<IEdmStructuralProperty> DeclaredStructuralProperties(this IEdmStructuredType type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredType>(type, "type");
			return type.DeclaredProperties.OfType<IEdmStructuralProperty>();
		}

		/// <summary>
		/// Gets the structural properties declared in this type definition and all base types.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The structural properties declared in this type definition and all base types.</returns>
		// Token: 0x06000A6B RID: 2667 RVA: 0x0001E752 File Offset: 0x0001C952
		public static IEnumerable<IEdmStructuralProperty> StructuralProperties(this IEdmStructuredType type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredType>(type, "type");
			return type.Properties().OfType<IEdmStructuralProperty>();
		}

		/// <summary>
		/// Gets the definition of this structured type reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The definition of this structured type reference.</returns>
		// Token: 0x06000A6C RID: 2668 RVA: 0x0001E76B File Offset: 0x0001C96B
		public static IEdmStructuredType StructuredDefinition(this IEdmStructuredTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredTypeReference>(type, "type");
			return (IEdmStructuredType)type.Definition;
		}

		/// <summary>
		/// Returns true if the definition of this reference is abstract.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>If the definition of this reference is abstract.</returns>
		// Token: 0x06000A6D RID: 2669 RVA: 0x0001E784 File Offset: 0x0001C984
		public static bool IsAbstract(this IEdmStructuredTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredTypeReference>(type, "type");
			return type.StructuredDefinition().IsAbstract;
		}

		/// <summary>
		/// Returns true if the definition of this reference is open.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>If the definition of this reference is open.</returns>
		// Token: 0x06000A6E RID: 2670 RVA: 0x0001E79D File Offset: 0x0001C99D
		public static bool IsOpen(this IEdmStructuredTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredTypeReference>(type, "type");
			return type.StructuredDefinition().IsOpen;
		}

		/// <summary>
		/// Returns the base type of the definition of this reference. 
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The base type of the definition of this reference. </returns>
		// Token: 0x06000A6F RID: 2671 RVA: 0x0001E7B6 File Offset: 0x0001C9B6
		public static IEdmStructuredType BaseType(this IEdmStructuredTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredTypeReference>(type, "type");
			return type.StructuredDefinition().BaseType;
		}

		/// <summary>
		/// Gets all structural properties declared in the definition of this reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>All structural properties declared in the definition of this reference.</returns>
		// Token: 0x06000A70 RID: 2672 RVA: 0x0001E7CF File Offset: 0x0001C9CF
		public static IEnumerable<IEdmStructuralProperty> DeclaredStructuralProperties(this IEdmStructuredTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredTypeReference>(type, "type");
			return type.StructuredDefinition().DeclaredStructuralProperties();
		}

		/// <summary>
		/// Gets all structural properties declared in the definition of this reference and all its base types.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>All structural properties declared in the definition of this reference and all its base types.</returns>
		// Token: 0x06000A71 RID: 2673 RVA: 0x0001E7E8 File Offset: 0x0001C9E8
		public static IEnumerable<IEdmStructuralProperty> StructuralProperties(this IEdmStructuredTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredTypeReference>(type, "type");
			return type.StructuredDefinition().StructuralProperties();
		}

		/// <summary>
		/// Finds a property from the definition of this reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <param name="name">Name of the property to find.</param>
		/// <returns>The requested property if it exists. Otherwise, null.</returns>
		// Token: 0x06000A72 RID: 2674 RVA: 0x0001E801 File Offset: 0x0001CA01
		public static IEdmProperty FindProperty(this IEdmStructuredTypeReference type, string name)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredTypeReference>(type, "type");
			EdmUtil.CheckArgumentNull<string>(name, "name");
			return type.StructuredDefinition().FindProperty(name);
		}

		/// <summary>
		/// Gets the base type of this entity type definition.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The base type of this entity type definition.</returns>
		// Token: 0x06000A73 RID: 2675 RVA: 0x0001E827 File Offset: 0x0001CA27
		public static IEdmEntityType BaseEntityType(this IEdmEntityType type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityType>(type, "type");
			return type.BaseType as IEdmEntityType;
		}

		/// <summary>
		/// Gets the navigation properties declared in this entity definition.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The navigation properties declared in this entity definition.</returns>
		// Token: 0x06000A74 RID: 2676 RVA: 0x0001E840 File Offset: 0x0001CA40
		public static IEnumerable<IEdmNavigationProperty> DeclaredNavigationProperties(this IEdmEntityType type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityType>(type, "type");
			return type.DeclaredProperties.OfType<IEdmNavigationProperty>();
		}

		/// <summary>
		/// Get the navigation properties declared in this entity type and all base types.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The navigation properties declared in this entity type and all base types.</returns>
		// Token: 0x06000A75 RID: 2677 RVA: 0x0001E859 File Offset: 0x0001CA59
		public static IEnumerable<IEdmNavigationProperty> NavigationProperties(this IEdmEntityType type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityType>(type, "type");
			return type.Properties().OfType<IEdmNavigationProperty>();
		}

		/// <summary>
		/// Gets the declared key of the most defined entity with a declared key present.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>Key of this type.</returns>
		// Token: 0x06000A76 RID: 2678 RVA: 0x0001E874 File Offset: 0x0001CA74
		public static IEnumerable<IEdmStructuralProperty> Key(this IEdmEntityType type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityType>(type, "type");
			for (IEdmEntityType edmEntityType = type; edmEntityType != null; edmEntityType = edmEntityType.BaseEntityType())
			{
				if (edmEntityType.DeclaredKey != null)
				{
					return edmEntityType.DeclaredKey;
				}
			}
			return Enumerable.Empty<IEdmStructuralProperty>();
		}

		/// <summary>
		/// Checks whether the given entity type has the <paramref name="property" /> as one of the key properties.
		/// </summary>
		/// <param name="entityType">Given entity type.</param>
		/// <param name="property">Property to be searched for.</param>
		/// <returns><c>true</c> if the type or base types has given property declared as key. <c>false</c> otherwise.</returns>
		// Token: 0x06000A77 RID: 2679 RVA: 0x0001E8C4 File Offset: 0x0001CAC4
		public static bool HasDeclaredKeyProperty(this IEdmEntityType entityType, IEdmProperty property)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityType>(entityType, "entityType");
			EdmUtil.CheckArgumentNull<IEdmProperty>(property, "property");
			while (entityType != null)
			{
				if (entityType.DeclaredKey != null)
				{
					if (entityType.DeclaredKey.Any<IEdmStructuralProperty>((IEdmStructuralProperty k) => k == property))
					{
						return true;
					}
				}
				entityType = entityType.BaseEntityType();
			}
			return false;
		}

		/// <summary>
		/// Gets the definition of this entity reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The definition of this entity reference.</returns>
		// Token: 0x06000A78 RID: 2680 RVA: 0x0001E933 File Offset: 0x0001CB33
		public static IEdmEntityType EntityDefinition(this IEdmEntityTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityTypeReference>(type, "type");
			return (IEdmEntityType)type.Definition;
		}

		/// <summary>
		/// Gets the base type of the definition of this reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The base type of the definition of this reference.</returns>
		// Token: 0x06000A79 RID: 2681 RVA: 0x0001E94C File Offset: 0x0001CB4C
		public static IEdmEntityType BaseEntityType(this IEdmEntityTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityTypeReference>(type, "type");
			return type.EntityDefinition().BaseEntityType();
		}

		/// <summary>
		/// Gets the entity key of the definition of this reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The entity key of the definition of this reference.</returns>
		// Token: 0x06000A7A RID: 2682 RVA: 0x0001E965 File Offset: 0x0001CB65
		public static IEnumerable<IEdmStructuralProperty> Key(this IEdmEntityTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityTypeReference>(type, "type");
			return type.EntityDefinition().Key();
		}

		/// <summary>
		/// Gets the navigation properties declared in the definition of this reference and its base types.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The navigation properties declared in the definition of this reference and its base types.</returns>
		// Token: 0x06000A7B RID: 2683 RVA: 0x0001E97E File Offset: 0x0001CB7E
		public static IEnumerable<IEdmNavigationProperty> NavigationProperties(this IEdmEntityTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityTypeReference>(type, "type");
			return type.EntityDefinition().NavigationProperties();
		}

		/// <summary>
		/// Gets the navigation properties declared in the definition of this reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The navigation properties declared in the definition of this reference.</returns>
		// Token: 0x06000A7C RID: 2684 RVA: 0x0001E997 File Offset: 0x0001CB97
		public static IEnumerable<IEdmNavigationProperty> DeclaredNavigationProperties(this IEdmEntityTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityTypeReference>(type, "type");
			return type.EntityDefinition().DeclaredNavigationProperties();
		}

		/// <summary>
		/// Finds a navigation property declared in the definition of this reference by name.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <param name="name">Name of the navigation property to find.</param>
		/// <returns>The requested navigation property if it exists. Otherwise, null.</returns>
		// Token: 0x06000A7D RID: 2685 RVA: 0x0001E9B0 File Offset: 0x0001CBB0
		public static IEdmNavigationProperty FindNavigationProperty(this IEdmEntityTypeReference type, string name)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityTypeReference>(type, "type");
			EdmUtil.CheckArgumentNull<string>(name, "name");
			return type.EntityDefinition().FindProperty(name) as IEdmNavigationProperty;
		}

		/// <summary>
		/// Gets the base type of this references definition.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The base type of this references definition.</returns>
		// Token: 0x06000A7E RID: 2686 RVA: 0x0001E9DB File Offset: 0x0001CBDB
		public static IEdmComplexType BaseComplexType(this IEdmComplexType type)
		{
			EdmUtil.CheckArgumentNull<IEdmComplexType>(type, "type");
			return type.BaseType as IEdmComplexType;
		}

		/// <summary>
		/// Gets the definition of this reference typed as an IEdmComplexTypeDefinition.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The definition of this reference typed as an IEdmComplexTypeDefinition.</returns>
		// Token: 0x06000A7F RID: 2687 RVA: 0x0001E9F4 File Offset: 0x0001CBF4
		public static IEdmComplexType ComplexDefinition(this IEdmComplexTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmComplexTypeReference>(type, "type");
			return (IEdmComplexType)type.Definition;
		}

		/// <summary>
		/// Gets the base type of this reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The base type of this reference.</returns>
		// Token: 0x06000A80 RID: 2688 RVA: 0x0001EA0D File Offset: 0x0001CC0D
		public static IEdmComplexType BaseComplexType(this IEdmComplexTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmComplexTypeReference>(type, "type");
			return type.ComplexDefinition().BaseComplexType();
		}

		/// <summary>
		/// Gets the definition of this entity reference type reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The definition of this entity reference type reference.</returns>
		// Token: 0x06000A81 RID: 2689 RVA: 0x0001EA26 File Offset: 0x0001CC26
		public static IEdmEntityReferenceType EntityReferenceDefinition(this IEdmEntityReferenceTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityReferenceTypeReference>(type, "type");
			return (IEdmEntityReferenceType)type.Definition;
		}

		/// <summary>
		/// Gets the entity type referred to by the definition of this entity reference type reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The entity type referred to by the definition of this entity reference type reference.</returns>
		// Token: 0x06000A82 RID: 2690 RVA: 0x0001EA3F File Offset: 0x0001CC3F
		public static IEdmEntityType EntityType(this IEdmEntityReferenceTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmEntityReferenceTypeReference>(type, "type");
			return type.EntityReferenceDefinition().EntityType;
		}

		/// <summary>
		/// Gets the definition of this collection reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The definition of this collection reference.</returns>
		// Token: 0x06000A83 RID: 2691 RVA: 0x0001EA58 File Offset: 0x0001CC58
		public static IEdmCollectionType CollectionDefinition(this IEdmCollectionTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmCollectionTypeReference>(type, "type");
			return (IEdmCollectionType)type.Definition;
		}

		/// <summary>
		/// Gets the element type of the definition of this collection reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The element type of the definition of this collection reference.</returns>
		// Token: 0x06000A84 RID: 2692 RVA: 0x0001EA71 File Offset: 0x0001CC71
		public static IEdmTypeReference ElementType(this IEdmCollectionTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmCollectionTypeReference>(type, "type");
			return type.CollectionDefinition().ElementType;
		}

		/// <summary>
		/// Gets the definition of this enumeration reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The definition of this enumeration reference.</returns>
		// Token: 0x06000A85 RID: 2693 RVA: 0x0001EA8A File Offset: 0x0001CC8A
		public static IEdmEnumType EnumDefinition(this IEdmEnumTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmEnumTypeReference>(type, "type");
			return (IEdmEnumType)type.Definition;
		}

		/// <summary>
		/// Gets the multiplicity of this end of a bidirectional relationship between this navigation property and its partner.
		/// </summary>
		/// <param name="property">Reference to the calling object.</param>
		/// <returns>The multiplicity of this end of the relationship.</returns>
		// Token: 0x06000A86 RID: 2694 RVA: 0x0001EAA4 File Offset: 0x0001CCA4
		public static EdmMultiplicity Multiplicity(this IEdmNavigationProperty property)
		{
			EdmUtil.CheckArgumentNull<IEdmNavigationProperty>(property, "property");
			IEdmNavigationProperty partner = property.Partner;
			if (partner == null)
			{
				return EdmMultiplicity.One;
			}
			IEdmTypeReference type = partner.Type;
			if (type.IsCollection())
			{
				return EdmMultiplicity.Many;
			}
			if (!type.IsNullable)
			{
				return EdmMultiplicity.One;
			}
			return EdmMultiplicity.ZeroOrOne;
		}

		/// <summary>
		/// Gets the entity type targeted by this navigation property.
		/// </summary>
		/// <param name="property">Reference to the calling object.</param>
		/// <returns>The entity type targeted by this navigation property.</returns>
		// Token: 0x06000A87 RID: 2695 RVA: 0x0001EAE8 File Offset: 0x0001CCE8
		public static IEdmEntityType ToEntityType(this IEdmNavigationProperty property)
		{
			IEdmType edmType = property.Type.Definition;
			if (edmType.TypeKind == EdmTypeKind.Collection)
			{
				edmType = ((IEdmCollectionType)edmType).ElementType.Definition;
			}
			if (edmType.TypeKind == EdmTypeKind.EntityReference)
			{
				edmType = ((IEdmEntityReferenceType)edmType).EntityType;
			}
			return edmType as IEdmEntityType;
		}

		/// <summary>
		/// Gets the entity type declaring this navigation property.
		/// </summary>
		/// <param name="property">Reference to the calling object.</param>
		/// <returns>The entity type that declares this navigation property.</returns>
		// Token: 0x06000A88 RID: 2696 RVA: 0x0001EB36 File Offset: 0x0001CD36
		public static IEdmEntityType DeclaringEntityType(this IEdmNavigationProperty property)
		{
			return (IEdmEntityType)property.DeclaringType;
		}

		/// <summary>
		/// Gets the definition of this row type reference.
		/// </summary>
		/// <param name="type">Reference to the calling object.</param>
		/// <returns>The definition of this row type reference.</returns>
		// Token: 0x06000A89 RID: 2697 RVA: 0x0001EB43 File Offset: 0x0001CD43
		public static IEdmRowType RowDefinition(this IEdmRowTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmRowTypeReference>(type, "type");
			return (IEdmRowType)type.Definition;
		}

		/// <summary>
		/// Gets the binding of a property of the type term of a type annotation.
		/// </summary>
		/// <param name="annotation">Annotation to search.</param>
		/// <param name="property">Property to search for.</param>
		/// <returns>The binding of the property in the type annotation, or null if no binding exists.</returns>
		// Token: 0x06000A8A RID: 2698 RVA: 0x0001EB5C File Offset: 0x0001CD5C
		public static IEdmPropertyValueBinding FindPropertyBinding(this IEdmTypeAnnotation annotation, IEdmProperty property)
		{
			EdmUtil.CheckArgumentNull<IEdmTypeAnnotation>(annotation, "annotation");
			EdmUtil.CheckArgumentNull<IEdmProperty>(property, "property");
			foreach (IEdmPropertyValueBinding edmPropertyValueBinding in annotation.PropertyValueBindings)
			{
				if (edmPropertyValueBinding.BoundProperty == property)
				{
					return edmPropertyValueBinding;
				}
			}
			return null;
		}

		/// <summary>
		/// Gets the binding of a property of the type term of a type annotation.
		/// </summary>
		/// <param name="annotation">Annotation to search.</param>
		/// <param name="propertyName">Name of the property to search for.</param>
		/// <returns>The binding of the property in the type annotation, or null if no binding exists.</returns>
		// Token: 0x06000A8B RID: 2699 RVA: 0x0001EBCC File Offset: 0x0001CDCC
		public static IEdmPropertyValueBinding FindPropertyBinding(this IEdmTypeAnnotation annotation, string propertyName)
		{
			EdmUtil.CheckArgumentNull<IEdmTypeAnnotation>(annotation, "annotation");
			EdmUtil.CheckArgumentNull<string>(propertyName, "propertyName");
			foreach (IEdmPropertyValueBinding edmPropertyValueBinding in annotation.PropertyValueBindings)
			{
				if (edmPropertyValueBinding.BoundProperty.Name.EqualsOrdinal(propertyName))
				{
					return edmPropertyValueBinding;
				}
			}
			return null;
		}

		/// <summary>
		/// Gets the value term of this value annotation.
		/// </summary>
		/// <param name="annotation">Reference to the calling object.</param>
		/// <returns>The value term of this value annotation.</returns>
		// Token: 0x06000A8C RID: 2700 RVA: 0x0001EC44 File Offset: 0x0001CE44
		public static IEdmValueTerm ValueTerm(this IEdmValueAnnotation annotation)
		{
			EdmUtil.CheckArgumentNull<IEdmValueAnnotation>(annotation, "annotation");
			return (IEdmValueTerm)annotation.Term;
		}

		/// <summary>
		/// Analyzes <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" />.EntitySet expression and returns a static <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> reference if available.
		/// </summary>
		/// <param name="functionImport">The function import containing the entity set expression.</param>
		/// <param name="entitySet">The static entity set of the function import.</param>
		/// <returns>True if the entity set expression of the <paramref name="functionImport" /> contains a static reference to an <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" />, otherwise false.</returns>
		// Token: 0x06000A8D RID: 2701 RVA: 0x0001EC60 File Offset: 0x0001CE60
		public static bool TryGetStaticEntitySet(this IEdmFunctionImport functionImport, out IEdmEntitySet entitySet)
		{
			IEdmEntitySetReferenceExpression edmEntitySetReferenceExpression = functionImport.EntitySet as IEdmEntitySetReferenceExpression;
			entitySet = ((edmEntitySetReferenceExpression != null) ? edmEntitySetReferenceExpression.ReferencedEntitySet : null);
			return entitySet != null;
		}

		/// <summary>
		/// Analyzes <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" />.EntitySet expression and returns a relative path to an <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> if available.
		/// The path starts with the <paramref name="parameter" /> and may have optional sequence of <see cref="T:Microsoft.Data.Edm.IEdmNavigationProperty" /> and type casts segments.
		/// </summary>
		/// <param name="functionImport">The function import containing the entity set expression.</param>
		/// <param name="model">The model containing the function import.</param>
		/// <param name="parameter">The function import parameter from which the relative entity set path starts.</param>
		/// <param name="path">The optional sequence of navigation properties.</param>
		/// <returns>True if the entity set expression of the <paramref name="functionImport" /> contains a relative path an <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" />, otherwise false.</returns>
		// Token: 0x06000A8E RID: 2702 RVA: 0x0001EC90 File Offset: 0x0001CE90
		public static bool TryGetRelativeEntitySetPath(this IEdmFunctionImport functionImport, IEdmModel model, out IEdmFunctionParameter parameter, out IEnumerable<IEdmNavigationProperty> path)
		{
			parameter = null;
			path = null;
			IEdmPathExpression edmPathExpression = functionImport.EntitySet as IEdmPathExpression;
			if (edmPathExpression == null)
			{
				return false;
			}
			List<string> list = edmPathExpression.Path.ToList<string>();
			if (list.Count == 0)
			{
				return false;
			}
			parameter = functionImport.FindParameter(list[0]);
			if (parameter == null)
			{
				return false;
			}
			if (list.Count == 1)
			{
				path = Enumerable.Empty<IEdmNavigationProperty>();
				return true;
			}
			IEdmEntityType edmEntityType = ExtensionMethods.GetPathSegmentEntityType(parameter.Type);
			List<IEdmNavigationProperty> list2 = new List<IEdmNavigationProperty>();
			for (int i = 1; i < list.Count; i++)
			{
				string text = list[i];
				if (EdmUtil.IsQualifiedName(text))
				{
					if (i == list.Count - 1)
					{
						return false;
					}
					IEdmEntityType edmEntityType2 = model.FindDeclaredType(text) as IEdmEntityType;
					if (edmEntityType2 == null || !edmEntityType2.IsOrInheritsFrom(edmEntityType))
					{
						return false;
					}
					edmEntityType = edmEntityType2;
				}
				else
				{
					IEdmNavigationProperty edmNavigationProperty = edmEntityType.FindProperty(text) as IEdmNavigationProperty;
					if (edmNavigationProperty == null)
					{
						return false;
					}
					list2.Add(edmNavigationProperty);
					edmEntityType = ExtensionMethods.GetPathSegmentEntityType(edmNavigationProperty.Type);
				}
			}
			path = list2;
			return true;
		}

		/// <summary>
		/// Finds a property of a record expression.
		/// </summary>
		/// <param name="expression">The record expression.</param>
		/// <param name="name">Name of the property to find.</param>
		/// <returns>The property, if found, otherwise null.</returns>
		// Token: 0x06000A8F RID: 2703 RVA: 0x0001ED8C File Offset: 0x0001CF8C
		public static IEdmPropertyConstructor FindProperty(this IEdmRecordExpression expression, string name)
		{
			foreach (IEdmPropertyConstructor edmPropertyConstructor in expression.Properties)
			{
				if (edmPropertyConstructor.Name == name)
				{
					return edmPropertyConstructor;
				}
			}
			return null;
		}

		/// <summary>
		/// This method is only used for the function import entity set path parsing.
		/// </summary>
		/// <param name="segmentType">The type of the segment.</param>
		/// <returns>Non-null entity type that may be bad.</returns>
		// Token: 0x06000A90 RID: 2704 RVA: 0x0001EDE8 File Offset: 0x0001CFE8
		internal static IEdmEntityType GetPathSegmentEntityType(IEdmTypeReference segmentType)
		{
			return (segmentType.IsCollection() ? segmentType.AsCollection().ElementType() : segmentType).AsEntity().EntityDefinition();
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0001EE0C File Offset: 0x0001D00C
		private static T FindAcrossModels<T>(this IEdmModel model, string qualifiedName, Func<IEdmModel, string, T> finder, Func<T, T, T> ambiguousCreator)
		{
			T t = finder(model, qualifiedName);
			foreach (IEdmModel edmModel in model.ReferencedModels)
			{
				T t2 = finder(edmModel, qualifiedName);
				if (t2 != null)
				{
					t = ((t == null) ? t2 : ambiguousCreator(t, t2));
				}
			}
			return t;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0001EE84 File Offset: 0x0001D084
		private static T GetPropertyValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmEntityType contextType, IEdmProperty property, string qualifier, Func<IEdmExpression, IEdmStructuredValue, T> evaluator)
		{
			IEdmEntityType edmEntityType = (IEdmEntityType)property.DeclaringType;
			IEnumerable<IEdmTypeAnnotation> enumerable = model.FindVocabularyAnnotations<IEdmTypeAnnotation>(contextType, edmEntityType, qualifier);
			if (enumerable.Count<IEdmTypeAnnotation>() != 1)
			{
				throw new InvalidOperationException(Strings.Edm_Evaluator_NoTermTypeAnnotationOnType(contextType.ToTraceString(), edmEntityType.ToTraceString()));
			}
			IEdmPropertyValueBinding edmPropertyValueBinding = enumerable.Single<IEdmTypeAnnotation>().FindPropertyBinding(property);
			if (edmPropertyValueBinding == null)
			{
				return default(T);
			}
			return evaluator(edmPropertyValueBinding.Value, context);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0001EEF0 File Offset: 0x0001D0F0
		private static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmEntityType contextType, IEdmValueTerm term, string qualifier, Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T> evaluator)
		{
			IEnumerable<IEdmValueAnnotation> enumerable = model.FindVocabularyAnnotations<IEdmValueAnnotation>(contextType, term, qualifier);
			if (enumerable.Count<IEdmValueAnnotation>() != 1)
			{
				throw new InvalidOperationException(Strings.Edm_Evaluator_NoValueAnnotationOnType(contextType.ToTraceString(), term.ToTraceString()));
			}
			return evaluator(enumerable.Single<IEdmValueAnnotation>().Value, context, term.Type);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0001EF44 File Offset: 0x0001D144
		private static T GetTermValue<T>(this IEdmModel model, IEdmStructuredValue context, IEdmEntityType contextType, string termName, string qualifier, Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T> evaluator)
		{
			IEnumerable<IEdmValueAnnotation> enumerable = model.FindVocabularyAnnotations<IEdmValueAnnotation>(contextType, termName, qualifier);
			if (enumerable.Count<IEdmValueAnnotation>() != 1)
			{
				throw new InvalidOperationException(Strings.Edm_Evaluator_NoValueAnnotationOnType(contextType.ToTraceString(), termName));
			}
			IEdmValueAnnotation edmValueAnnotation = enumerable.Single<IEdmValueAnnotation>();
			return evaluator(edmValueAnnotation.Value, context, edmValueAnnotation.ValueTerm().Type);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0001EF98 File Offset: 0x0001D198
		private static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, IEdmValueTerm term, string qualifier, Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T> evaluator)
		{
			IEnumerable<IEdmValueAnnotation> enumerable = model.FindVocabularyAnnotations<IEdmValueAnnotation>(element, term, qualifier);
			if (enumerable.Count<IEdmValueAnnotation>() != 1)
			{
				throw new InvalidOperationException(Strings.Edm_Evaluator_NoValueAnnotationOnElement(term.ToTraceString()));
			}
			return evaluator(enumerable.Single<IEdmValueAnnotation>().Value, null, term.Type);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0001EFE4 File Offset: 0x0001D1E4
		private static T GetTermValue<T>(this IEdmModel model, IEdmVocabularyAnnotatable element, string termName, string qualifier, Func<IEdmExpression, IEdmStructuredValue, IEdmTypeReference, T> evaluator)
		{
			IEnumerable<IEdmValueAnnotation> enumerable = model.FindVocabularyAnnotations<IEdmValueAnnotation>(element, termName, qualifier);
			if (enumerable.Count<IEdmValueAnnotation>() != 1)
			{
				throw new InvalidOperationException(Strings.Edm_Evaluator_NoValueAnnotationOnElement(termName));
			}
			IEdmValueAnnotation edmValueAnnotation = enumerable.Single<IEdmValueAnnotation>();
			return evaluator(edmValueAnnotation.Value, null, edmValueAnnotation.ValueTerm().Type);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0001F030 File Offset: 0x0001D230
		private static T AnnotationValue<T>(object annotation) where T : class
		{
			if (annotation == null)
			{
				return default(T);
			}
			T t = annotation as T;
			if (t != null)
			{
				return t;
			}
			IEdmValue edmValue = annotation as IEdmValue;
			throw new InvalidOperationException(Strings.Annotations_TypeMismatch(annotation.GetType().Name, typeof(T).Name));
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0001F090 File Offset: 0x0001D290
		private static void DerivedFrom(this IEdmModel model, IEdmStructuredType baseType, HashSetInternal<IEdmStructuredType> visited, List<IEdmStructuredType> derivedTypes)
		{
			if (visited.Add(baseType))
			{
				IEnumerable<IEdmStructuredType> enumerable = model.FindDirectlyDerivedTypes(baseType);
				if (enumerable != null && enumerable.Any<IEdmStructuredType>())
				{
					foreach (IEdmStructuredType edmStructuredType in enumerable)
					{
						derivedTypes.Add(edmStructuredType);
						model.DerivedFrom(edmStructuredType, visited, derivedTypes);
					}
				}
				foreach (IEdmModel edmModel in model.ReferencedModels)
				{
					enumerable = edmModel.FindDirectlyDerivedTypes(baseType);
					if (enumerable != null && enumerable.Any<IEdmStructuredType>())
					{
						foreach (IEdmStructuredType edmStructuredType2 in enumerable)
						{
							derivedTypes.Add(edmStructuredType2);
							model.DerivedFrom(edmStructuredType2, visited, derivedTypes);
						}
					}
				}
			}
		}

		// Token: 0x040004B5 RID: 1205
		private static readonly Func<IEdmModel, string, IEdmSchemaType> findType = (IEdmModel model, string qualifiedName) => model.FindDeclaredType(qualifiedName);

		// Token: 0x040004B6 RID: 1206
		private static readonly Func<IEdmModel, string, IEdmValueTerm> findValueTerm = (IEdmModel model, string qualifiedName) => model.FindDeclaredValueTerm(qualifiedName);

		// Token: 0x040004B7 RID: 1207
		private static readonly Func<IEdmModel, string, IEnumerable<IEdmFunction>> findFunctions = (IEdmModel model, string qualifiedName) => model.FindDeclaredFunctions(qualifiedName);

		// Token: 0x040004B8 RID: 1208
		private static readonly Func<IEdmModel, string, IEdmEntityContainer> findEntityContainer = (IEdmModel model, string qualifiedName) => model.FindDeclaredEntityContainer(qualifiedName);

		// Token: 0x040004B9 RID: 1209
		private static readonly Func<IEnumerable<IEdmFunction>, IEnumerable<IEdmFunction>, IEnumerable<IEdmFunction>> mergeFunctions = (IEnumerable<IEdmFunction> f1, IEnumerable<IEdmFunction> f2) => f1.Concat<IEdmFunction>(f2);

		// Token: 0x020001B4 RID: 436
		internal static class TypeName<T>
		{
			// Token: 0x040004BF RID: 1215
			public static readonly string LocalName = typeof(T).ToString().Replace("_", "_____").Replace('.', '_')
				.Replace("[", "")
				.Replace("]", "")
				.Replace(",", "__")
				.Replace("`", "___")
				.Replace("+", "____");
		}
	}
}
