using System;
using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000ED RID: 237
	internal class MatchMember
	{
		// Token: 0x060007E5 RID: 2021 RVA: 0x0003A75C File Offset: 0x0003895C
		internal void Match(object target, string text)
		{
			if (this.memberInfo is FieldInfo)
			{
				((FieldInfo)this.memberInfo).SetValue(target, (this.matchType == null) ? this.MatchString(text) : this.MatchClass(text));
				return;
			}
			if (this.memberInfo is PropertyInfo)
			{
				((PropertyInfo)this.memberInfo).SetValue(target, (this.matchType == null) ? this.MatchString(text) : this.MatchClass(text), new object[0]);
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0003A7DC File Offset: 0x000389DC
		private object MatchString(string text)
		{
			Match match = this.regex.Match(text);
			Type type = ((this.memberInfo is FieldInfo) ? ((FieldInfo)this.memberInfo).FieldType : ((PropertyInfo)this.memberInfo).PropertyType);
			if (type.IsArray)
			{
				ArrayList arrayList = new ArrayList();
				int num = 0;
				while (match.Success && num < this.maxRepeats)
				{
					if (match.Groups.Count <= this.group)
					{
						throw MatchMember.BadGroupIndexException(this.group, this.memberInfo.Name, match.Groups.Count - 1);
					}
					Group group = match.Groups[this.group];
					foreach (object obj in group.Captures)
					{
						Capture capture = (Capture)obj;
						arrayList.Add(text.Substring(capture.Index, capture.Length));
					}
					match = match.NextMatch();
					num++;
				}
				return arrayList.ToArray(typeof(string));
			}
			if (match.Success)
			{
				if (match.Groups.Count <= this.group)
				{
					throw MatchMember.BadGroupIndexException(this.group, this.memberInfo.Name, match.Groups.Count - 1);
				}
				Group group2 = match.Groups[this.group];
				if (group2.Captures.Count > 0)
				{
					if (group2.Captures.Count <= this.capture)
					{
						throw MatchMember.BadCaptureIndexException(this.capture, this.memberInfo.Name, group2.Captures.Count - 1);
					}
					Capture capture2 = group2.Captures[this.capture];
					return text.Substring(capture2.Index, capture2.Length);
				}
			}
			return null;
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0003A9E8 File Offset: 0x00038BE8
		private object MatchClass(string text)
		{
			Match match = this.regex.Match(text);
			Type type = ((this.memberInfo is FieldInfo) ? ((FieldInfo)this.memberInfo).FieldType : ((PropertyInfo)this.memberInfo).PropertyType);
			if (type.IsArray)
			{
				ArrayList arrayList = new ArrayList();
				int num = 0;
				while (match.Success && num < this.maxRepeats)
				{
					if (match.Groups.Count <= this.group)
					{
						throw MatchMember.BadGroupIndexException(this.group, this.memberInfo.Name, match.Groups.Count - 1);
					}
					Group group = match.Groups[this.group];
					foreach (object obj in group.Captures)
					{
						Capture capture = (Capture)obj;
						arrayList.Add(this.matchType.Match(text.Substring(capture.Index, capture.Length)));
					}
					match = match.NextMatch();
					num++;
				}
				return arrayList.ToArray(this.matchType.Type);
			}
			if (match.Success)
			{
				if (match.Groups.Count <= this.group)
				{
					throw MatchMember.BadGroupIndexException(this.group, this.memberInfo.Name, match.Groups.Count - 1);
				}
				Group group2 = match.Groups[this.group];
				if (group2.Captures.Count > 0)
				{
					if (group2.Captures.Count <= this.capture)
					{
						throw MatchMember.BadCaptureIndexException(this.capture, this.memberInfo.Name, group2.Captures.Count - 1);
					}
					Capture capture2 = group2.Captures[this.capture];
					return this.matchType.Match(text.Substring(capture2.Index, capture2.Length));
				}
			}
			return null;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0003AC0C File Offset: 0x00038E0C
		private static Exception BadCaptureIndexException(int index, string matchName, int highestIndex)
		{
			return new Exception(Res.GetString("WebTextMatchBadCaptureIndex", new object[] { index, matchName, highestIndex }));
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0003AC39 File Offset: 0x00038E39
		private static Exception BadGroupIndexException(int index, string matchName, int highestIndex)
		{
			return new Exception(Res.GetString("WebTextMatchBadGroupIndex", new object[] { index, matchName, highestIndex }));
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0003AC68 File Offset: 0x00038E68
		internal static MatchMember Reflect(MemberInfo memberInfo)
		{
			Type type = null;
			if (memberInfo is PropertyInfo)
			{
				PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
				if (!propertyInfo.CanRead)
				{
					return null;
				}
				if (!propertyInfo.CanWrite)
				{
					return null;
				}
				MethodInfo getMethod = propertyInfo.GetGetMethod();
				if (getMethod.IsStatic)
				{
					return null;
				}
				ParameterInfo[] parameters = getMethod.GetParameters();
				if (parameters.Length != 0)
				{
					return null;
				}
				type = propertyInfo.PropertyType;
			}
			if (memberInfo is FieldInfo)
			{
				FieldInfo fieldInfo = (FieldInfo)memberInfo;
				if (!fieldInfo.IsPublic)
				{
					return null;
				}
				if (fieldInfo.IsStatic)
				{
					return null;
				}
				if (fieldInfo.IsSpecialName)
				{
					return null;
				}
				type = fieldInfo.FieldType;
			}
			object[] customAttributes = memberInfo.GetCustomAttributes(typeof(MatchAttribute), false);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			MatchAttribute matchAttribute = (MatchAttribute)customAttributes[0];
			MatchMember matchMember = new MatchMember();
			matchMember.regex = new Regex(matchAttribute.Pattern, RegexOptions.Singleline | (matchAttribute.IgnoreCase ? (RegexOptions.IgnoreCase | RegexOptions.CultureInvariant) : RegexOptions.None));
			matchMember.group = matchAttribute.Group;
			matchMember.capture = matchAttribute.Capture;
			matchMember.maxRepeats = matchAttribute.MaxRepeats;
			matchMember.memberInfo = memberInfo;
			if (matchMember.maxRepeats < 0)
			{
				matchMember.maxRepeats = (type.IsArray ? int.MaxValue : 1);
			}
			if (type.IsArray)
			{
				type = type.GetElementType();
			}
			if (type != typeof(string))
			{
				matchMember.matchType = MatchType.Reflect(type);
			}
			return matchMember;
		}

		// Token: 0x0400051B RID: 1307
		private MemberInfo memberInfo;

		// Token: 0x0400051C RID: 1308
		private Regex regex;

		// Token: 0x0400051D RID: 1309
		private int group;

		// Token: 0x0400051E RID: 1310
		private int capture;

		// Token: 0x0400051F RID: 1311
		private int maxRepeats;

		// Token: 0x04000520 RID: 1312
		private MatchType matchType;
	}
}
