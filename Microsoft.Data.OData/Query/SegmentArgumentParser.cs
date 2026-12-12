using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Query
{
	/// <summary>Provides a class used to represent a key for a resource.</summary>
	/// <remarks>
	/// Internally, every key instance has a collection of values. These values
	/// can be named or positional, depending on how they were specified
	/// if parsed from a URI.
	/// </remarks>
	// Token: 0x02000033 RID: 51
	internal sealed class SegmentArgumentParser
	{
		/// <summary>Initializes a new empty <see cref="T:Microsoft.Data.OData.Query.SegmentArgumentParser" /> instance.</summary>
		// Token: 0x06000150 RID: 336 RVA: 0x000061A0 File Offset: 0x000043A0
		private SegmentArgumentParser()
		{
		}

		/// <summary>Initializes a new <see cref="T:Microsoft.Data.OData.Query.SegmentArgumentParser" /> instance.</summary>
		/// <param name="namedValues">Named values.</param>
		/// <param name="positionalValues">Positional values for this instance.</param>
		/// <param name="keysAsSegments">Whether or not the key was formatted as a segment.</param>
		/// <remarks>
		/// One of namedValues or positionalValues should be non-null, but not both.
		/// </remarks>
		// Token: 0x06000151 RID: 337 RVA: 0x000061A8 File Offset: 0x000043A8
		private SegmentArgumentParser(Dictionary<string, string> namedValues, List<string> positionalValues, bool keysAsSegments)
		{
			this.namedValues = namedValues;
			this.positionalValues = positionalValues;
			this.keysAsSegments = keysAsSegments;
		}

		/// <summary>Whether the values have a name.</summary>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000152 RID: 338 RVA: 0x000061C5 File Offset: 0x000043C5
		internal bool AreValuesNamed
		{
			get
			{
				return this.namedValues != null;
			}
		}

		/// <summary>Checks whether this key has any values.</summary>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000061D3 File Offset: 0x000043D3
		internal bool IsEmpty
		{
			get
			{
				return this == SegmentArgumentParser.Empty;
			}
		}

		/// <summary>Returns a dictionary of named values when they AreValuesNamed is true.</summary>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000154 RID: 340 RVA: 0x000061DD File Offset: 0x000043DD
		internal IDictionary<string, string> NamedValues
		{
			get
			{
				return this.namedValues;
			}
		}

		/// <summary>Returns a list of values when they AreValuesNamed is false.</summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000061E5 File Offset: 0x000043E5
		internal IList<string> PositionalValues
		{
			get
			{
				return this.positionalValues;
			}
		}

		/// <summary>Number of values in the key.</summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000156 RID: 342 RVA: 0x000061ED File Offset: 0x000043ED
		internal int ValueCount
		{
			get
			{
				if (this == SegmentArgumentParser.Empty)
				{
					return 0;
				}
				if (this.namedValues != null)
				{
					return this.namedValues.Count;
				}
				return this.positionalValues.Count;
			}
		}

		/// <summary>Attempts to parse key values from the specified text.</summary>
		/// <param name="text">Text to parse (not null).</param>
		/// <param name="instance">After invocation, the parsed key instance.</param>
		/// <returns>
		/// true if the key instance was parsed; false if there was a 
		/// syntactic error.
		/// </returns>
		/// <remarks>
		/// The returned instance contains only string values. To get typed values, a call to
		/// TryConvertValues is necessary.
		/// </remarks>
		// Token: 0x06000157 RID: 343 RVA: 0x00006218 File Offset: 0x00004418
		internal static bool TryParseKeysFromUri(string text, out SegmentArgumentParser instance)
		{
			return SegmentArgumentParser.TryParseFromUri(text, true, false, out instance);
		}

		/// <summary>
		/// Creates a key instance from the given raw segment text with a single positional value.
		/// </summary>
		/// <param name="segmentText">The segment text.</param>
		/// <returns>A key instance with the given segment text as its only value.</returns>
		// Token: 0x06000158 RID: 344 RVA: 0x00006224 File Offset: 0x00004424
		internal static SegmentArgumentParser FromSegment(string segmentText)
		{
			return new SegmentArgumentParser(null, new List<string> { segmentText }, true);
		}

		/// <summary>Attempts to parse nullable values (only positional values, no name-value pairs) from the specified text.</summary>
		/// <param name="text">Text to parse (not null).</param>
		/// <param name="instance">After invocation, the parsed key instance.</param>
		/// <returns>
		/// true if the given values were parsed; false if there was a 
		/// syntactic error.
		/// </returns>
		/// <remarks>
		/// The returned instance contains only string values. To get typed values, a call to
		/// TryConvertValues is necessary.
		/// </remarks>
		// Token: 0x06000159 RID: 345 RVA: 0x00006246 File Offset: 0x00004446
		internal static bool TryParseNullableTokens(string text, out SegmentArgumentParser instance)
		{
			return SegmentArgumentParser.TryParseFromUri(text, false, true, out instance);
		}

		/// <summary>Tries to convert values to the keys of the specified type.</summary>
		/// <param name="keyProperties">The key properties to use for the conversion.</param>
		/// <param name="keyPairs">The converted key-value pairs.</param>
		/// <returns>true if all values were converted; false otherwise.</returns>
		// Token: 0x0600015A RID: 346 RVA: 0x00006254 File Offset: 0x00004454
		internal bool TryConvertValues(IList<IEdmStructuralProperty> keyProperties, out IEnumerable<KeyValuePair<string, object>> keyPairs)
		{
			if (this.NamedValues != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
				keyPairs = dictionary;
				using (IEnumerator<IEdmStructuralProperty> enumerator = keyProperties.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IEdmStructuralProperty edmStructuralProperty = enumerator.Current;
						string text;
						if (!this.NamedValues.TryGetValue(edmStructuralProperty.Name, out text))
						{
							return false;
						}
						object obj;
						if (!this.TryConvertValue(edmStructuralProperty.Type.AsPrimitive(), text, out obj))
						{
							return false;
						}
						dictionary[edmStructuralProperty.Name] = obj;
					}
					return true;
				}
			}
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>(this.positionalValues.Count);
			keyPairs = list;
			for (int i = 0; i < keyProperties.Count; i++)
			{
				string text2 = this.positionalValues[i];
				IEdmProperty edmProperty = keyProperties[i];
				object obj2;
				if (!this.TryConvertValue(edmProperty.Type.AsPrimitive(), text2, out obj2))
				{
					return false;
				}
				list.Add(new KeyValuePair<string, object>(edmProperty.Name, obj2));
			}
			return true;
		}

		/// <summary>
		/// Try to convert a value into an EDM primitive type
		/// </summary>
		/// <param name="primitiveType">the type to convert to</param>
		/// <param name="valueText">the value to convert</param>
		/// <param name="convertedValue">The converted value, if conversion succeeded.</param>
		/// <returns>true if the conversion was successful.</returns>
		// Token: 0x0600015B RID: 347 RVA: 0x00006380 File Offset: 0x00004580
		private bool TryConvertValue(IEdmPrimitiveTypeReference primitiveType, string valueText, out object convertedValue)
		{
			Type primitiveClrType = EdmLibraryExtensions.GetPrimitiveClrType((IEdmPrimitiveType)primitiveType.Definition, primitiveType.IsNullable);
			LiteralParser literalParser = LiteralParser.ForKeys(this.keysAsSegments);
			return literalParser.TryParseLiteral(primitiveClrType, valueText, out convertedValue);
		}

		/// <summary>Attempts to parse key values from the specified text.</summary>
		/// <param name="text">Text to parse (not null).</param>
		/// <param name="allowNamedValues">Set to true if the parser should accept named values
		///     so syntax like Name='value'. If this is false, the parsing will fail on such constructs.</param>
		/// <param name="allowNull">Set to true if the parser should accept null values.
		///     If set to false, the parser will fail on null values.</param>
		/// <param name="instance">After invocation, the parsed key instance.</param>
		/// <returns>
		/// true if the key instance was parsed; false if there was a 
		/// syntactic error.
		/// </returns>
		/// <remarks>
		/// The returned instance contains only string values. To get typed values, a call to
		/// TryConvertValues is necessary.
		/// </remarks>
		// Token: 0x0600015C RID: 348 RVA: 0x000063BC File Offset: 0x000045BC
		private static bool TryParseFromUri(string text, bool allowNamedValues, bool allowNull, out SegmentArgumentParser instance)
		{
			Dictionary<string, string> dictionary = null;
			List<string> list = null;
			ExpressionLexer expressionLexer = new ExpressionLexer(text, true, false);
			ExpressionToken expressionToken = expressionLexer.CurrentToken;
			if (expressionToken.Kind == ExpressionTokenKind.End)
			{
				instance = SegmentArgumentParser.Empty;
				return true;
			}
			instance = null;
			for (;;)
			{
				if (expressionToken.Kind == ExpressionTokenKind.Identifier && allowNamedValues)
				{
					if (list != null)
					{
						break;
					}
					string identifier = expressionLexer.CurrentToken.GetIdentifier();
					expressionLexer.NextToken();
					if (expressionLexer.CurrentToken.Kind != ExpressionTokenKind.Equal)
					{
						return false;
					}
					expressionLexer.NextToken();
					if (!expressionLexer.CurrentToken.IsKeyValueToken)
					{
						return false;
					}
					string text2 = expressionLexer.CurrentToken.Text;
					SegmentArgumentParser.CreateIfNull<Dictionary<string, string>>(ref dictionary);
					if (dictionary.ContainsKey(identifier))
					{
						return false;
					}
					dictionary.Add(identifier, text2);
				}
				else
				{
					if (!expressionToken.IsKeyValueToken && (!allowNull || expressionToken.Kind != ExpressionTokenKind.NullLiteral))
					{
						return false;
					}
					if (dictionary != null)
					{
						return false;
					}
					SegmentArgumentParser.CreateIfNull<List<string>>(ref list);
					list.Add(expressionLexer.CurrentToken.Text);
				}
				expressionLexer.NextToken();
				expressionToken = expressionLexer.CurrentToken;
				if (expressionToken.Kind == ExpressionTokenKind.Comma)
				{
					expressionLexer.NextToken();
					expressionToken = expressionLexer.CurrentToken;
					if (expressionToken.Kind == ExpressionTokenKind.End)
					{
						return false;
					}
				}
				if (expressionToken.Kind == ExpressionTokenKind.End)
				{
					goto Block_13;
				}
			}
			return false;
			Block_13:
			instance = new SegmentArgumentParser(dictionary, list, false);
			return true;
		}

		/// <summary>Creates a new instance if the specified value is null.</summary>
		/// <typeparam name="T">Type of variable.</typeparam>
		/// <param name="value">Current value.</param>
		// Token: 0x0600015D RID: 349 RVA: 0x000064F8 File Offset: 0x000046F8
		private static void CreateIfNull<T>(ref T value) where T : new()
		{
			if (value == null)
			{
				value = ((default(T) == null) ? new T() : default(T));
			}
		}

		/// <summary>Empty key singleton.</summary>
		// Token: 0x04000064 RID: 100
		private static readonly SegmentArgumentParser Empty = new SegmentArgumentParser();

		/// <summary>Named values.</summary>
		// Token: 0x04000065 RID: 101
		private readonly Dictionary<string, string> namedValues;

		/// <summary>Positional values.</summary>
		// Token: 0x04000066 RID: 102
		private readonly List<string> positionalValues;

		/// <summary>Whether or not the key was formatted as a segment.</summary>
		// Token: 0x04000067 RID: 103
		private readonly bool keysAsSegments;
	}
}
