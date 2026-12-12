using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CB RID: 203
	internal class BooleanQueryExpression : QueryExpression
	{
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x0002F610 File Offset: 0x0002D810
		// (set) Token: 0x06000BC3 RID: 3011 RVA: 0x0002F618 File Offset: 0x0002D818
		public object Left { get; set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x0002F621 File Offset: 0x0002D821
		// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x0002F629 File Offset: 0x0002D829
		public object Right { get; set; }

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0002F634 File Offset: 0x0002D834
		private IEnumerable<JToken> GetResult(JToken root, JToken t, object o)
		{
			JToken jtoken = o as JToken;
			if (jtoken != null)
			{
				return new JToken[] { jtoken };
			}
			List<PathFilter> list = o as List<PathFilter>;
			if (list != null)
			{
				return JPath.Evaluate(list, root, t, false);
			}
			return CollectionUtils.ArrayEmpty<JToken>();
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0002F670 File Offset: 0x0002D870
		public override bool IsMatch(JToken root, JToken t)
		{
			if (base.Operator == QueryOperator.Exists)
			{
				return this.GetResult(root, t, this.Left).Any<JToken>();
			}
			using (IEnumerator<JToken> enumerator = this.GetResult(root, t, this.Left).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					IEnumerable<JToken> result = this.GetResult(root, t, this.Right);
					ICollection<JToken> collection = (result as ICollection<JToken>) ?? result.ToList<JToken>();
					do
					{
						JToken jtoken = enumerator.Current;
						foreach (JToken jtoken2 in collection)
						{
							if (this.MatchTokens(jtoken, jtoken2))
							{
								return true;
							}
						}
					}
					while (enumerator.MoveNext());
				}
			}
			return false;
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0002F74C File Offset: 0x0002D94C
		private bool MatchTokens(JToken leftResult, JToken rightResult)
		{
			JValue jvalue = leftResult as JValue;
			JValue jvalue2 = rightResult as JValue;
			if (jvalue != null && jvalue2 != null)
			{
				switch (base.Operator)
				{
				case QueryOperator.Equals:
					if (this.EqualsWithStringCoercion(jvalue, jvalue2))
					{
						return true;
					}
					break;
				case QueryOperator.NotEquals:
					if (!this.EqualsWithStringCoercion(jvalue, jvalue2))
					{
						return true;
					}
					break;
				case QueryOperator.Exists:
					return true;
				case QueryOperator.LessThan:
					if (jvalue.CompareTo(jvalue2) < 0)
					{
						return true;
					}
					break;
				case QueryOperator.LessThanOrEquals:
					if (jvalue.CompareTo(jvalue2) <= 0)
					{
						return true;
					}
					break;
				case QueryOperator.GreaterThan:
					if (jvalue.CompareTo(jvalue2) > 0)
					{
						return true;
					}
					break;
				case QueryOperator.GreaterThanOrEquals:
					if (jvalue.CompareTo(jvalue2) >= 0)
					{
						return true;
					}
					break;
				}
			}
			else
			{
				QueryOperator @operator = base.Operator;
				if (@operator - QueryOperator.NotEquals <= 1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0002F7F4 File Offset: 0x0002D9F4
		private bool EqualsWithStringCoercion(JValue value, JValue queryValue)
		{
			if (value.Equals(queryValue))
			{
				return true;
			}
			if (queryValue.Type != JTokenType.String)
			{
				return false;
			}
			string text = (string)queryValue.Value;
			string text2;
			switch (value.Type)
			{
			case JTokenType.Date:
			{
				using (StringWriter stringWriter = StringUtils.CreateStringWriter(64))
				{
					if (value.Value is DateTimeOffset)
					{
						DateTimeUtils.WriteDateTimeOffsetString(stringWriter, (DateTimeOffset)value.Value, DateFormatHandling.IsoDateFormat, null, CultureInfo.InvariantCulture);
					}
					else
					{
						DateTimeUtils.WriteDateTimeString(stringWriter, (DateTime)value.Value, DateFormatHandling.IsoDateFormat, null, CultureInfo.InvariantCulture);
					}
					text2 = stringWriter.ToString();
					goto IL_00DF;
				}
				break;
			}
			case JTokenType.Raw:
				return false;
			case JTokenType.Bytes:
				break;
			case JTokenType.Guid:
			case JTokenType.TimeSpan:
				text2 = value.Value.ToString();
				goto IL_00DF;
			case JTokenType.Uri:
				text2 = ((Uri)value.Value).OriginalString;
				goto IL_00DF;
			default:
				return false;
			}
			text2 = Convert.ToBase64String((byte[])value.Value);
			IL_00DF:
			return string.Equals(text2, text, StringComparison.Ordinal);
		}
	}
}
