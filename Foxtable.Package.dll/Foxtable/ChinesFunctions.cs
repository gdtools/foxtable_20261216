using System;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001D5 RID: 469
	[StandardModule]
	public sealed class ChinesFunctions
	{
		// Token: 0x060016B7 RID: 5815 RVA: 0x000923DE File Offset: 0x000905DE
		[o_00__("3240")]
		public static string GetPY(string hzString, bool Initial = false)
		{
			return ChinesFunctions.o.OO.(hzString, Initial);
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x000923E8 File Offset: 0x000905E8
		private static string <<EMPTY_NAME>>(string A_0, bool A_1 = false)
		{
			string text = "";
			string result;
			if (A_1)
			{
				result = ChinesFunctions.GetPY2(A_0);
			}
			else
			{
				foreach (char c in A_0)
				{
					if (char.IsLetter(c) && Strings.Asc(c) < 0)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += " ";
						}
						string text2 = chs2py.convert(Conversions.ToString(c));
						if (Operators.CompareString(text2, "", true) > 0)
						{
							text += text2;
						}
						else
						{
							text += Conversions.ToString(c);
						}
					}
					else
					{
						text += Conversions.ToString(c);
					}
				}
				result = text;
			}
			return result;
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x000924A6 File Offset: 0x000906A6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string GetPY2(string strWords)
		{
			return ChinesFunctions.o.OOo_OOo.(strWords);
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x000924B0 File Offset: 0x000906B0
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			int num = A_0.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				string a_ = A_0.Substring(i, 1);
				text += ChinesFunctions.OO0_O0OOo0Oo.O.(a_);
			}
			return text;
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x000924F8 File Offset: 0x000906F8
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0.CompareTo("吖") < 0)
			{
				result = A_0;
			}
			else if (A_0.CompareTo("八") < 0)
			{
				result = "A";
			}
			else if (A_0.CompareTo("嚓") < 0)
			{
				result = "B";
			}
			else if (A_0.CompareTo("咑") < 0)
			{
				result = "C";
			}
			else if (A_0.CompareTo("妸") < 0)
			{
				result = "D";
			}
			else if (A_0.CompareTo("发") < 0)
			{
				result = "E";
			}
			else if (A_0.CompareTo("旮") < 0)
			{
				result = "F";
			}
			else if (A_0.CompareTo("铪") < 0)
			{
				result = "G";
			}
			else if (A_0.CompareTo("讥") < 0)
			{
				result = "H";
			}
			else if (A_0.CompareTo("咔") < 0)
			{
				result = "J";
			}
			else if (A_0.CompareTo("垃") < 0)
			{
				result = "K";
			}
			else if (A_0.CompareTo("嘸") < 0)
			{
				result = "L";
			}
			else if (A_0.CompareTo("拏") < 0)
			{
				result = "M";
			}
			else if (A_0.CompareTo("噢") < 0)
			{
				result = "N";
			}
			else if (A_0.CompareTo("妑") < 0)
			{
				result = "O";
			}
			else if (A_0.CompareTo("七") < 0)
			{
				result = "P";
			}
			else if (A_0.CompareTo("亽") < 0)
			{
				result = "Q";
			}
			else if (A_0.CompareTo("仨") < 0)
			{
				result = "R";
			}
			else if (A_0.CompareTo("他") < 0)
			{
				result = "S";
			}
			else if (A_0.CompareTo("哇") < 0)
			{
				result = "T";
			}
			else if (A_0.CompareTo("夕") < 0)
			{
				result = "W";
			}
			else if (A_0.CompareTo("丫") < 0)
			{
				result = "X";
			}
			else if (A_0.CompareTo("帀") < 0)
			{
				result = "Y";
			}
			else if (A_0.CompareTo("咗") < 0)
			{
				result = "Z";
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x0009274A File Offset: 0x0009094A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string Fract(double V, double Precision = 0.001)
		{
			return ChinesFunctions.OoO.oOo_.(V, Precision);
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x00092754 File Offset: 0x00090954
		private static string <<EMPTY_NAME>>(double A_0, double A_1 = 0.001)
		{
			long num = 30L;
			double num2 = 1E-06;
			double num3 = A_0;
			long num4 = 1L;
			long num5 = 0L;
			long num6 = 0L;
			long num7 = 1L;
			long num8 = num;
			long num11;
			long num12;
			for (long num9 = 0L; num9 <= num8; num9 += 1L)
			{
				long num10 = (long)Math.Floor(num3);
				num3 -= (double)num10;
				num11 = num4 * num10 + num6;
				num12 = num5 * num10 + num7;
				num6 = num4;
				num7 = num5;
				num4 = num11;
				num5 = num12;
				if (num3 < num2 || Math.Abs(A_0 - (double)num11 / (double)num12) < A_1)
				{
					break;
				}
				num3 = 1.0 / num3;
			}
			return Conversions.ToString(num11) + "/" + Conversions.ToString(num12);
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x000927F9 File Offset: 0x000909F9
		[o_00__("0320")]
		public static DateTime ReadBirthDay(string PIN)
		{
			return ChinesFunctions.o.OO.(PIN);
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x00092804 File Offset: 0x00090A04
		private static DateTime <<EMPTY_NAME>>(string A_0)
		{
			DateTime dateTime;
			if (Strings.Len(A_0) == 15)
			{
				if (Information.IsDate(string.Concat(new string[]
				{
					Strings.Mid(A_0, 7, 2),
					"-",
					Strings.Mid(A_0, 9, 2),
					"-",
					Strings.Mid(A_0, 11, 2)
				})))
				{
					dateTime = DateTime.Parse(string.Concat(new string[]
					{
						Strings.Mid(A_0, 7, 2),
						"-",
						Strings.Mid(A_0, 9, 2),
						"-",
						Strings.Mid(A_0, 11, 2)
					}));
				}
			}
			else if (Strings.Len(A_0) == 18 && Information.IsDate(string.Concat(new string[]
			{
				Strings.Mid(A_0, 7, 4),
				"-",
				Strings.Mid(A_0, 11, 2),
				"-",
				Strings.Mid(A_0, 13, 2)
			})))
			{
				dateTime = DateTime.Parse(string.Concat(new string[]
				{
					Strings.Mid(A_0, 7, 4),
					"-",
					Strings.Mid(A_0, 11, 2),
					"-",
					Strings.Mid(A_0, 13, 2)
				}));
			}
			if (DateTime.Compare(dateTime, DateTime.Today) > 0)
			{
				dateTime = dateTime.AddYears(-100);
			}
			return dateTime;
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x0009295E File Offset: 0x00090B5E
		[o_00__("2624")]
		public static bool ValidPIN(string PIN)
		{
			return ChinesFunctions.o.OO.(PIN);
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x00092968 File Offset: 0x00090B68
		private static bool <<EMPTY_NAME>>(string A_0)
		{
			bool result;
			if (A_0.Length != 18)
			{
				result = false;
			}
			else
			{
				int[] array = new int[]
				{
					7,
					9,
					10,
					5,
					8,
					4,
					2,
					1,
					6,
					3,
					7,
					9,
					10,
					5,
					8,
					4,
					2
				};
				string text = "10X98765432";
				int num = 0;
				int num2;
				do
				{
					string value = Conversions.ToString(A_0[num]);
					num2 += Conversions.ToInteger(value) * array[num];
					num++;
				}
				while (num <= 16);
				num2 %= 11;
				result = (text[num2] == A_0[17]);
			}
			return result;
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x000929E1 File Offset: 0x00090BE1
		[o_00__("0321")]
		public static string ReadSex(string PIN)
		{
			return ChinesFunctions.o000_oo._0___0.(PIN);
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x000929EC File Offset: 0x00090BEC
		private static string <<EMPTY_NAME>>(string A_0)
		{
			if (Strings.Len(A_0) == 15)
			{
				if (Information.IsDate(string.Concat(new string[]
				{
					Strings.Mid(A_0, 7, 2),
					"-",
					Strings.Mid(A_0, 9, 2),
					"-",
					Strings.Mid(A_0, 11, 2)
				})))
				{
					return Interaction.IIf(int.Parse(Strings.Right(A_0, 1)) % 2 == 0, "女", "男").ToString();
				}
			}
			else if (Strings.Len(A_0) == 18 && Information.IsDate(string.Concat(new string[]
			{
				Strings.Mid(A_0, 7, 4),
				"-",
				Strings.Mid(A_0, 11, 2),
				"-",
				Strings.Mid(A_0, 13, 2)
			})))
			{
				return Interaction.IIf(int.Parse(Strings.Mid(A_0, 17, 1)) % 2 == 0, "女", "男").ToString();
			}
			return "";
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x00092AF3 File Offset: 0x00090CF3
		[o_00__("0317")]
		public static string CUDate(DateTime Value)
		{
			return ChinesFunctions.o.OO.(Value, "零壹贰叁肆伍陆柒捌玖拾");
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x00092B00 File Offset: 0x00090D00
		[o_00__("1578")]
		public static string CLDate(DateTime value)
		{
			return ChinesFunctions.o.OO.(value, "○一二三四五六七八九十");
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x00092B0D File Offset: 0x00090D0D
		[o_00__("1581")]
		public static string CCDate(DateTime value)
		{
			return ChinesFunctions.OoO.oOo_.(value);
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x00092B18 File Offset: 0x00090D18
		private static string <<EMPTY_NAME>>(DateTime A_0)
		{
			string text = "零壹贰叁肆伍陆柒捌玖拾";
			int year = A_0.Year;
			int month = A_0.Month;
			int day = A_0.Day;
			string text2 = year.ToString();
			string text3 = "";
			int num = text2.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				text3 += Conversions.ToString(text[int.Parse(Conversions.ToString(text2[i]))]);
			}
			string text4;
			if (month < 10)
			{
				text4 = "零" + Conversions.ToString(text[month]);
			}
			else if (month == 10)
			{
				text4 = "壹拾";
			}
			else
			{
				text4 = "壹拾" + Conversions.ToString(text[month % 10]);
			}
			string text5;
			if (day < 10)
			{
				text5 = "零" + Conversions.ToString(text[day]);
			}
			else if (day < 10)
			{
				text5 = "零" + Conversions.ToString(text[10]);
			}
			else
			{
				text5 = Strings.Mid(text, day / 10 + 1, 1) + "拾";
				if (day % 10 > 0)
				{
					text5 += Strings.Mid(text, day % 10 + 1, 1);
				}
			}
			return string.Concat(new string[]
			{
				text3,
				"年",
				text4,
				"月",
				text5,
				"日"
			});
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x00092C94 File Offset: 0x00090E94
		private static string <<EMPTY_NAME>>(DateTime A_0, string A_1)
		{
			int year = A_0.Year;
			int month = A_0.Month;
			int day = A_0.Day;
			string text = year.ToString();
			string text2 = "";
			int num = text.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				text2 += Conversions.ToString(A_1[int.Parse(Conversions.ToString(text[i]))]);
			}
			string text3;
			if (month < 10)
			{
				text3 = Conversions.ToString(A_1[month]);
			}
			else if (month == 10)
			{
				text3 = Conversions.ToString(A_1[10]);
			}
			else
			{
				text3 = Conversions.ToString(A_1[10]) + Conversions.ToString(A_1[month % 10]);
			}
			string text4;
			if (day < 10)
			{
				text4 = Conversions.ToString(A_1[day]);
			}
			else
			{
				if (day / 10 == 1)
				{
					text4 = Conversions.ToString(A_1[10]);
				}
				else
				{
					text4 = Conversions.ToString(A_1[day / 10]) + Conversions.ToString(A_1[10]);
				}
				if (day % 10 > 0)
				{
					text4 += Conversions.ToString(A_1[day % 10]);
				}
			}
			return string.Concat(new string[]
			{
				text2,
				"年",
				text3,
				"月",
				text4,
				"日"
			});
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x00092E06 File Offset: 0x00091006
		[o_00__("0319")]
		public static char GetDigit(string Value, int Position, char Symbol = '￥')
		{
			return ChinesFunctions.OoO.oOo_.(Value, Position, Symbol);
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x00092E10 File Offset: 0x00091010
		private static char <<EMPTY_NAME>>(string A_0, int A_1, char A_2 = '￥')
		{
			char result;
			if (Operators.CompareString(A_0, "", true) == 0)
			{
				result = '\0';
			}
			else
			{
				string[] array = A_0.Split(new char[]
				{
					(new char[]
					{
						'.'
					})[0]
				});
				if (array[0].Length > 0 & A_1 >= 0)
				{
					array[0] = O__OO0__O.O.__.(array[0]);
					if (array[0].Length > A_1)
					{
						result = array[0][A_1];
					}
					else if (array[0].Length == A_1)
					{
						result = A_2;
					}
					else
					{
						result = '\0';
					}
				}
				else if (array.Length > 1 & A_1 < 0)
				{
					if (array[1].Length >= Math.Abs(A_1))
					{
						result = array[1][Math.Abs(A_1) - 1];
					}
					else
					{
						result = '0';
					}
				}
				else if (A_1 < 0)
				{
					result = '0';
				}
				else
				{
					result = '\0';
				}
			}
			return result;
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x00092EDE File Offset: 0x000910DE
		[o_00__("1582")]
		public static string CCNumber(string Value)
		{
			return ChinesFunctions.oo__0o_O0.ooO.(Value);
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x00092EE8 File Offset: 0x000910E8
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string text;
			if (Versioned.IsNumeric(A_0))
			{
				long num = Conversions.ToLong(A_0);
				text = ChinesFunctions.CUNumber(A_0);
				if (num > 0L & num < 10L)
				{
					text = "零" + text;
				}
			}
			else
			{
				text = A_0;
			}
			return text;
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x00092F2A File Offset: 0x0009112A
		[o_00__("0316")]
		public static string CUMoney(string Value)
		{
			return ChinesFunctions.o_oOo.O.(Value);
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x00092F34 File Offset: 0x00091134
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0 == null)
			{
				result = null;
			}
			else
			{
				string[] array = A_0.Split(new char[]
				{
					(new char[]
					{
						'.'
					})[0]
				});
				if (array.Length == 1 || Conversion.Val(array[1]) == 0.0)
				{
					result = ChinesFunctions.CUNumber(array[0]) + "元整";
				}
				else
				{
					result = ChinesFunctions.CUNumber(array[0]) + "元" + ChinesFunctions.O.00__ooO0_o.(array[1]);
				}
			}
			return result;
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x00092FB8 File Offset: 0x000911B8
		[o_00__("0318")]
		public static string CUNumber(string value)
		{
			return ChinesFunctions.oO.OO.(value);
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x00092FC0 File Offset: 0x000911C0
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "万亿兆";
			A_0 = A_0.TrimEnd(new char[]
			{
				'.'
			});
			string result;
			if (!Versioned.IsNumeric(A_0))
			{
				result = "";
			}
			else if (Conversion.Val(A_0) == 0.0)
			{
				result = "零";
			}
			else
			{
				long num = (long)Math.Floor(Conversion.Val(A_0));
				if (A_0.IndexOf(".") >= 0)
				{
					text = A_0.Substring(A_0.IndexOf('.') + 1);
				}
				if (num > 0L)
				{
					if (num == 0L)
					{
						return "零";
					}
					A_0 = num.ToString();
					int num2 = 1;
					do
					{
						string text6 = Strings.Right(A_0, 4);
						num = long.Parse(text6);
						text6 = num.ToString();
						if (num2 == 1)
						{
							text4 = ChinesFunctions.oo.O0ooo.(text6);
						}
						else
						{
							if (num > 0L)
							{
								text3 = ChinesFunctions.oo.O0ooo.(text6) + Conversions.ToString(text5[num2 - 2]);
							}
							if (Operators.CompareString(text4, "", true) > 0)
							{
								if (num == 0L || text2.Length < 4 || text6.EndsWith("0"))
								{
									text4 = text3 + "零" + text4;
								}
								else
								{
									text4 = text3 + text4;
								}
							}
							else
							{
								text4 = text3;
							}
						}
						text2 = text6;
						if (A_0.Length <= 4)
						{
							break;
						}
						A_0 = A_0.Substring(0, A_0.Length - 4);
						num2++;
					}
					while (num2 <= 4);
					text4 = text4.Replace("零零", "零");
					text4 = text4.Replace("零零", "零");
				}
				if (Operators.CompareString(text, "", true) > 0)
				{
					if (Operators.CompareString(text4, "", true) == 0)
					{
						text4 = "零点";
					}
					else
					{
						text4 += "点";
					}
					int num3 = text.Length - text.TrimStart(new char[]
					{
						'0'
					}).Length;
					if (num3 > 0)
					{
						text4 += "零".PadLeft(num3, '零');
					}
					text4 += ChinesFunctions.CUNUM(Conversions.ToInteger(text));
				}
				result = text4;
			}
			return result;
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x000931F6 File Offset: 0x000913F6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string CUDigit(char x)
		{
			return ChinesFunctions.OoO.oOo_.(x);
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x00093200 File Offset: 0x00091400
		private static string <<EMPTY_NAME>>(char A_0)
		{
			string result;
			if (!Versioned.IsNumeric(A_0))
			{
				result = null;
			}
			else
			{
				string text = "";
				switch (A_0)
				{
				case '0':
					text = "零";
					break;
				case '1':
					text = "壹";
					break;
				case '2':
					text = "贰";
					break;
				case '3':
					text = "叁";
					break;
				case '4':
					text = "肆";
					break;
				case '5':
					text = "伍";
					break;
				case '6':
					text = "陆";
					break;
				case '7':
					text = "柒";
					break;
				case '8':
					text = "捌";
					break;
				case '9':
					text = "玖";
					break;
				}
				result = text;
			}
			return result;
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x000932B0 File Offset: 0x000914B0
		private static string <<EMPTY_NAME>>(string A_0)
		{
			A_0 = O__OO0__O.O.__.(A_0);
			int length = A_0.Length;
			string text = "";
			int num = length - 1;
			for (int i = 0; i <= num; i++)
			{
				char expression = A_0[i];
				switch (i)
				{
				case 0:
					if (Conversion.Val(expression) > 0)
					{
						text = ChinesFunctions.CUDigit(A_0[i]);
					}
					break;
				case 1:
					if (Conversion.Val(expression) > 0)
					{
						text = ChinesFunctions.CUDigit(A_0[i]) + "拾" + text;
					}
					else if (Operators.CompareString(text, "", true) > 0)
					{
						text = "零" + text;
					}
					break;
				case 2:
					if (Conversion.Val(expression) > 0)
					{
						text = ChinesFunctions.CUDigit(A_0[i]) + "佰" + text;
					}
					else if (Operators.CompareString(text, "", true) > 0)
					{
						text = "零" + text;
					}
					break;
				case 3:
					text = ChinesFunctions.CUDigit(A_0[i]) + "仟" + text;
					break;
				}
				text = text.Replace("零零", "零");
			}
			return text;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x000933D4 File Offset: 0x000915D4
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0.Length == 1)
			{
				result = ChinesFunctions.CUDigit(A_0[0]) + "角整";
			}
			else
			{
				result = (ChinesFunctions.CUDigit(A_0[0]) + "角" + ChinesFunctions.CUDigit(A_0[1]) + "分").Replace("零分", "").Replace("零角", "零");
			}
			return result;
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0009344F File Offset: 0x0009164F
		[o_00__("0322")]
		public static string EUNumber(string Value)
		{
			return ChinesFunctions.oOo0_0_.OO0O_o.(Value);
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x00093458 File Offset: 0x00091658
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			string[] array = new string[10];
			array[2] = " Thousand ";
			array[3] = " Million ";
			array[4] = " Billion ";
			array[5] = " Trillion ";
			string result;
			if (A_0.Length > 16)
			{
				MessageBox.Show("EUNumber不能转换超过16个有效数字的整数！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = "";
			}
			else
			{
				string s = A_0.Trim();
				long num = 0L;
				if (long.TryParse(s, out num))
				{
					num = long.Parse(A_0.Trim());
					A_0 = num.ToString();
					int num2 = 1;
					while (Operators.CompareString(A_0, "", true) != 0)
					{
						string text2 = ChinesFunctions.o.o_0_O0oO_o0o.(Strings.Right(A_0, 3));
						if (Operators.CompareString(text2, "", true) != 0)
						{
							text = text2 + array[num2] + text;
						}
						if (Strings.Len(A_0) > 3)
						{
							A_0 = Strings.Left(A_0, Strings.Len(A_0) - 3);
						}
						else
						{
							A_0 = "";
						}
						num2++;
					}
					result = text;
				}
				else
				{
					result = "";
				}
			}
			return result;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x00093555 File Offset: 0x00091755
		[o_00__("0323")]
		public static string EUMoney(string Value)
		{
			return ChinesFunctions.o_oOoO_000.oo_.(Value);
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x00093560 File Offset: 0x00091760
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			A_0 = Strings.Trim(A_0);
			int num = Strings.InStr(A_0, ".", CompareMethod.Text);
			if (num > 0)
			{
				text = ChinesFunctions.o_O.__.(Strings.Left(Strings.Mid(A_0, num + 1) + "00", 2));
				A_0 = Strings.Trim(Strings.Left(A_0, num - 1));
			}
			string text2 = ChinesFunctions.EUNumber(A_0);
			string left = text2;
			if (Operators.CompareString(left, "", true) == 0)
			{
				text2 = "";
			}
			else if (Operators.CompareString(left, "One", true) == 0)
			{
				text2 = "One Dollar";
			}
			else
			{
				text2 += " Dollars";
			}
			string left2 = text;
			if (Operators.CompareString(left2, "", true) == 0)
			{
				text = "";
			}
			else if (Operators.CompareString(left2, "One", true) == 0)
			{
				text = "One Cent";
			}
			else
			{
				text += " Cents";
			}
			string result;
			if (Operators.CompareString(text2, "", true) > 0 & Operators.CompareString(text, "", true) > 0)
			{
				result = text2 + " And " + text;
			}
			else
			{
				result = text2 + text;
			}
			return result;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x00093678 File Offset: 0x00091878
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			string result;
			if (Conversion.Val(A_0) == 0.0)
			{
				result = "";
			}
			else
			{
				A_0 = Strings.Right("000" + A_0, 3);
				if (Operators.CompareString(Strings.Left(A_0, 1), "0", true) != 0)
				{
					text = ChinesFunctions.o.OO.(Strings.Left(A_0, 1)) + " Hundred ";
					if (Operators.CompareString(Strings.Mid(A_0, 2), "00", true) != 0)
					{
						text += "And ";
					}
				}
				if (Operators.CompareString(Strings.Mid(A_0, 2, 1), "0", true) != 0)
				{
					text += ChinesFunctions.o_O.__.(Strings.Mid(A_0, 2));
				}
				else
				{
					text += ChinesFunctions.o.OO.(Strings.Mid(A_0, 3));
				}
				result = Strings.Trim(text);
			}
			return result;
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0009374C File Offset: 0x0009194C
		private static string <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			if (Conversion.Val(Strings.Left(A_0, 1)) == 1.0)
			{
				double num = Conversion.Val(A_0);
				if (num == 10.0)
				{
					text = "Ten";
				}
				else if (num == 11.0)
				{
					text = "Eleven";
				}
				else if (num == 12.0)
				{
					text = "Twelve";
				}
				else if (num == 13.0)
				{
					text = "Thirteen";
				}
				else if (num == 14.0)
				{
					text = "Fourteen";
				}
				else if (num == 15.0)
				{
					text = "Fifteen";
				}
				else if (num == 16.0)
				{
					text = "Sixteen";
				}
				else if (num == 17.0)
				{
					text = "Seventeen";
				}
				else if (num == 18.0)
				{
					text = "Eighteen";
				}
				else if (num == 19.0)
				{
					text = "Nineteen";
				}
			}
			else
			{
				double num2 = Conversion.Val(Strings.Left(A_0, 1));
				if (num2 == 2.0)
				{
					text = "Twenty ";
				}
				else if (num2 == 3.0)
				{
					text = "Thirty ";
				}
				else if (num2 == 4.0)
				{
					text = "Forty ";
				}
				else if (num2 == 5.0)
				{
					text = "Fifty ";
				}
				else if (num2 == 6.0)
				{
					text = "Sixty ";
				}
				else if (num2 == 7.0)
				{
					text = "Seventy ";
				}
				else if (num2 == 8.0)
				{
					text = "Eighty ";
				}
				else if (num2 == 9.0)
				{
					text = "Ninety ";
				}
				text += ChinesFunctions.o.OO.(Strings.Right(A_0, 1));
			}
			return text;
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0009392C File Offset: 0x00091B2C
		private static string <<EMPTY_NAME>>(string A_0)
		{
			double num = Conversion.Val(A_0);
			string result;
			if (num == 1.0)
			{
				result = "One";
			}
			else if (num == 2.0)
			{
				result = "Two";
			}
			else if (num == 3.0)
			{
				result = "Three";
			}
			else if (num == 4.0)
			{
				result = "Four";
			}
			else if (num == 5.0)
			{
				result = "Five";
			}
			else if (num == 6.0)
			{
				result = "Six";
			}
			else if (num == 7.0)
			{
				result = "Seven";
			}
			else if (num == 8.0)
			{
				result = "Eight";
			}
			else if (num == 9.0)
			{
				result = "Nine";
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x00093A01 File Offset: 0x00091C01
		[o_00__("1620")]
		public static string StrToWide(string str)
		{
			return Strings.StrConv(str, VbStrConv.Wide, 0);
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x00093A0B File Offset: 0x00091C0B
		[o_00__("1621")]
		public static string StrToNarrow(string str)
		{
			return Strings.StrConv(str, VbStrConv.Narrow, 0);
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x00093A15 File Offset: 0x00091C15
		[o_00__("1832")]
		public static string StrToSimplified(string str)
		{
			return Strings.StrConv(str, VbStrConv.SimplifiedChinese, 0);
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x00093A23 File Offset: 0x00091C23
		[o_00__("1831")]
		public static string StrToTraditional(string str)
		{
			return Strings.StrConv(str, VbStrConv.TraditionalChinese, 0);
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x00093A31 File Offset: 0x00091C31
		[o_00__("2364")]
		public static string StrToTitleCase(string str)
		{
			return Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(str);
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x00093A48 File Offset: 0x00091C48
		[o_00__("1622")]
		public static string DecToBin(long Dec)
		{
			string text = "";
			while (Dec > 0L)
			{
				text = Conversions.ToString(Dec % 2L) + text;
				Dec /= 2L;
			}
			return text;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x00093A79 File Offset: 0x00091C79
		[o_00__("1622")]
		public static string DecToHex(long Dec)
		{
			return Conversion.Hex(Dec);
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x00093A81 File Offset: 0x00091C81
		[o_00__("1622")]
		public static string DecToOct(long Dec)
		{
			return Conversion.Oct(Dec);
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x00093A89 File Offset: 0x00091C89
		[o_00__("1622")]
		public static long HexToDec(string value)
		{
			return Convert.ToInt64(value, 16);
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x00093A93 File Offset: 0x00091C93
		[o_00__("1622")]
		public static long OctToDec(string value)
		{
			return Convert.ToInt64(value, 8);
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x00093A9C File Offset: 0x00091C9C
		[o_00__("1622")]
		public static long BinToDec(string value)
		{
			return Convert.ToInt64(value, 2);
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00093AA8 File Offset: 0x00091CA8
		[o_00__("2515")]
		public static string CUNUM(int value)
		{
			string text = value.ToString();
			string text2 = "";
			string text3 = "零壹贰叁肆伍陆柒捌玖拾";
			string text4 = text;
			checked
			{
				for (int i = 0; i < text4.Length; i++)
				{
					int index = int.Parse(Conversions.ToString(text4[i]));
					text2 += Conversions.ToString(text3[index]);
				}
				return text2;
			}
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x00093B04 File Offset: 0x00091D04
		[o_00__("2616")]
		public static string CLNUM(int value)
		{
			string text = value.ToString();
			string text2 = "";
			string text3 = "零一二三四五六七八九十";
			string text4 = text;
			checked
			{
				for (int i = 0; i < text4.Length; i++)
				{
					int index = int.Parse(Conversions.ToString(text4[i]));
					text2 += Conversions.ToString(text3[index]);
				}
				return text2;
			}
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x00093B60 File Offset: 0x00091D60
		[o_00__("2648")]
		public static void DateYMD(DateTime dt1, DateTime dt2, ref int y, ref int m, ref int d)
		{
			DateTime dateTime;
			if (DateTime.Compare(dt1, dt2) > 0)
			{
				dateTime = dt1;
				dt1 = dt2;
				dt2 = dateTime;
			}
			y = dt2.Year - dt1.Year;
			m = dt2.Month - dt1.Month;
			if (DateTime.Compare(dt1.AddMonths(y * 12), dt2) > 0)
			{
				y--;
				m += 12;
			}
			if (DateTime.Compare(dt1.AddMonths(y * 12 + m), dt2) > 0)
			{
				m--;
			}
			dateTime = dt1.AddMonths(y * 12 + m);
			d = (int)Math.Round((dt2 - dateTime).TotalDays);
		}
	}
}
