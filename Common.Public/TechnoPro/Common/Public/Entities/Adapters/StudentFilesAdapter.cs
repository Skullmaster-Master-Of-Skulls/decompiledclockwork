using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using TechnoPro.Common.Public.Entities.StudentFiles;

namespace TechnoPro.Common.Public.Entities.Adapters
{
	// Token: 0x020005CD RID: 1485
	public static class StudentFilesAdapter
	{
		// Token: 0x06002FCD RID: 12237 RVA: 0x0003A2E8 File Offset: 0x000384E8
		public static string ConvertStudentFileCategoriesToXml(this StudentFileCategory[] studentFileCategories)
		{
			bool flag = studentFileCategories == null;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				XDeclaration xdeclaration = new XDeclaration("1.0", "utf-8", "yes");
				object[] array = new object[1];
				array[0] = new XElement("filecats", studentFileCategories.Select<StudentFileCategory, object>(delegate(StudentFileCategory fileCat)
				{
					XName xname = "filecat";
					object[] array2 = new object[3];
					array2[0] = new XAttribute("title", fileCat.Title ?? "");
					array2[1] = new XAttribute("isdisabled", fileCat.IsDisabled.ToString());
					array2[2] = new XElement("fields", (fileCat.Fields ?? new StudentFileCategoryField[0]).Select<StudentFileCategoryField, object>(delegate(StudentFileCategoryField g)
					{
						XName xname2 = "field";
						object[] array3 = new object[5];
						array3[0] = new XAttribute("cid", g.ControlId.ToString());
						array3[1] = new XAttribute("formtype", ((int)g.FormType).ToString());
						array3[2] = new XAttribute("fieldtype", ((int)g.FieldType).ToString());
						array3[3] = new XAttribute("filenamefilter", (g.FilenameFilter ?? "").Trim());
						array3[4] = new XAttribute("notecols", string.Join(",", (g.NoteColumns ?? new int[0]).Select<int, string>((int gg) => gg.ToString()).ToArray<string>()));
						return new XElement(xname2, array3);
					}).ToArray<object>());
					return new XElement(xname, array2);
				}).ToArray<object>());
				XDocument xdocument = new XDocument(xdeclaration, array);
				text = xdocument.Declaration.ToString() + xdocument.ToString();
			}
			return text;
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x0003A37C File Offset: 0x0003857C
		public static StudentFileCategory[] ConvertXmlToStudentFileCategories(this string xml)
		{
			bool flag = string.IsNullOrEmpty(xml);
			StudentFileCategory[] array;
			if (flag)
			{
				array = null;
			}
			else
			{
				try
				{
					IEnumerable<XElement> enumerable = XDocument.Parse(xml).Descendants("filecat");
					StudentFileCategory[] array2;
					if (enumerable == null)
					{
						array2 = null;
					}
					else
					{
						array2 = enumerable.Select<XElement, StudentFileCategory>(delegate(XElement el)
						{
							StudentFileCategory studentFileCategory = new StudentFileCategory();
							XAttribute xattribute = el.Attribute("title");
							studentFileCategory.Title = ((xattribute != null) ? xattribute.GetStringFromAttribute() : null);
							XAttribute xattribute2 = el.Attribute("isdisabled");
							studentFileCategory.IsDisabled = xattribute2 != null && xattribute2.GetBoolFromAttribute(false);
							XElement xelement = el.Element("fields");
							StudentFileCategoryField[] array3;
							if (xelement == null)
							{
								array3 = null;
							}
							else
							{
								IEnumerable<XElement> enumerable2 = xelement.Elements("field");
								if (enumerable2 == null)
								{
									array3 = null;
								}
								else
								{
									array3 = enumerable2.Select<XElement, StudentFileCategoryField>(delegate(XElement fel)
									{
										StudentFileCategoryField studentFileCategoryField = new StudentFileCategoryField();
										StudentFileCategoryField studentFileCategoryField2 = studentFileCategoryField;
										XAttribute xattribute3 = fel.Attribute("cid");
										studentFileCategoryField2.ControlId = ((xattribute3 != null) ? xattribute3.GetIntFromAttribute(0) : 0);
										StudentFileCategoryField studentFileCategoryField3 = studentFileCategoryField;
										XAttribute xattribute4 = fel.Attribute("fieldtype");
										studentFileCategoryField3.FieldType = ((xattribute4 != null) ? xattribute4.GetEnumFromAttributeInt(eStudentFileCategoryFieldType.Unknown) : eStudentFileCategoryFieldType.Unknown);
										StudentFileCategoryField studentFileCategoryField4 = studentFileCategoryField;
										XAttribute xattribute5 = fel.Attribute("formtype");
										studentFileCategoryField4.FormType = ((xattribute5 != null) ? xattribute5.GetEnumFromAttributeInt(eStudentFileCategoryFormType.Unknown) : eStudentFileCategoryFormType.Unknown);
										StudentFileCategoryField studentFileCategoryField5 = studentFileCategoryField;
										XAttribute xattribute6 = fel.Attribute("filenamefilter");
										string text;
										if (xattribute6 == null)
										{
											text = null;
										}
										else
										{
											string stringFromAttribute = xattribute6.GetStringFromAttribute();
											text = ((stringFromAttribute != null) ? stringFromAttribute.Trim() : null);
										}
										studentFileCategoryField5.FilenameFilter = text ?? "";
										StudentFileCategoryField studentFileCategoryField6 = studentFileCategoryField;
										XAttribute xattribute7 = fel.Attribute("notecols");
										int[] array4;
										if (xattribute7 == null)
										{
											array4 = null;
										}
										else
										{
											string stringFromAttribute2 = xattribute7.GetStringFromAttribute();
											if (stringFromAttribute2 == null)
											{
												array4 = null;
											}
											else
											{
												array4 = (from n in (from g in stringFromAttribute2.Split(new char[] { ',' })
														select g.Trim() into h
														where h.Length > 0
														select h).Select<string, int>(delegate(string m)
													{
														int num;
														return int.TryParse(m, out num) ? num : (-1);
													})
													where n >= 0
													select n).ToArray<int>();
											}
										}
										studentFileCategoryField6.NoteColumns = array4;
										return studentFileCategoryField;
									}).ToArray<StudentFileCategoryField>();
								}
							}
							studentFileCategory.Fields = array3;
							return studentFileCategory;
						}).ToArray<StudentFileCategory>();
					}
					return array2;
				}
				catch
				{
				}
				array = null;
			}
			return array;
		}
	}
}
