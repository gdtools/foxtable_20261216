using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002CF RID: 719
	[StandardModule]
	[o_00__("2675")]
	public sealed class UKey
	{
		/// <summary>
		/// 启动UKey
		/// </summary>
		// Token: 0x06002793 RID: 10131 RVA: 0x0011F434 File Offset: 0x0011D634
		[o_00__("2659")]
		public static bool Start()
		{
			if (O_0Oo00Oo0o.O.0_0Oo_OO00_.(0, ref UKey.O.0_00.) == 0)
			{
				string uid = UKey.UID;
				string a_ = "";
				O_0Oo00Oo0o.o_.OO_o_O_.(ref a_, 401, 56, "ABCDEF09", "9876EFCD", UKey.O.0_00.);
				if (Operators.CompareString(o__Oo__OOO0_.oo00__O0_._oO.(a_, "ukey", "fox"), UKey.Encrypt1(uid).Substring(0, 16), true) == 0)
				{
					return true;
				}
			}
			UKey.O.0_00. = "";
			return false;
		}

		/// <summary>
		/// 加密整数，加密后的整数可以用DecInt函数解密还原
		/// </summary>
		/// <param name="val">要加密的整数</param>
		// Token: 0x06002794 RID: 10132 RVA: 0x0011F4B0 File Offset: 0x0011D6B0
		public static int EncInt(int val)
		{
			int num;
			int result;
			if (O_0Oo00Oo0o.o0O_oo_0O000._.(val, ref num, UKey.O.0_00.) != 0)
			{
				result = 0;
			}
			else
			{
				result = num;
			}
			return result;
		}

		/// <summary>
		/// 解密用EncInt函数加密后的整数
		/// </summary>
		/// <param name="val">要解密的整数</param>
		// Token: 0x06002795 RID: 10133 RVA: 0x0011F4D4 File Offset: 0x0011D6D4
		public static int DecInt(int val)
		{
			int num;
			int result;
			if (O_0Oo00Oo0o.O_.O0__O00.(val, ref num, UKey.O.0_00.) != 0)
			{
				result = 0;
			}
			else
			{
				result = num;
			}
			return result;
		}

		/// <summary>
		/// 固化加密函数，对字符串进行加密，加密后的内容无法解密还原
		/// </summary>
		/// <param name="InString">要加密的字符串</param>
		// Token: 0x06002796 RID: 10134 RVA: 0x0011F4F8 File Offset: 0x0011D6F8
		[o_00__("2660")]
		public static string Encrypt1(string InString)
		{
			string text = "";
			string result;
			if (O_0Oo00Oo0o.O.0_0Oo_OO00_.(InString, ref text, UKey.O.0_00.) == 0)
			{
				result = text;
			}
			else
			{
				result = "";
			}
			return result;
		}

		/// <summary>
		/// 用户加密函数，对字符串进行加密，加密后的内容无法解密还原
		/// </summary>
		/// <param name="InString">要加密的字符串</param>
		// Token: 0x06002797 RID: 10135 RVA: 0x0011F528 File Offset: 0x0011D728
		[o_00__("2661")]
		public static string Encrypt2(string InString)
		{
			string text = "";
			string result;
			if (O_0Oo00Oo0o.oo0ooo0_o_.Ooo.(InString, ref text, UKey.O.0_00.) != 0)
			{
				result = "";
			}
			else
			{
				result = text;
			}
			return result;
		}

		/// <summary>
		/// 从Ukey的存取器读取数据
		/// </summary>
		/// <param name="index">开始读取位置</param>
		/// <param name="length">读取长度</param>
		// Token: 0x06002798 RID: 10136 RVA: 0x0011F558 File Offset: 0x0011D758
		[o_00__("2666")]
		public static string ReadStr(short index, int length)
		{
			string text = "";
			string result;
			if ((int)index + length > 400)
			{
				result = "";
			}
			else if (O_0Oo00Oo0o.o_.OO_o_O_.(ref text, index, length, "ABCDEF09", "9876EFCD", UKey.O.0_00.) != 0)
			{
				result = "";
			}
			else
			{
				result = text;
			}
			return result;
		}

		/// <summary>
		/// 向UKey的存储器写入数据
		/// </summary>
		/// <param name="index">开始写入位置</param>
		/// <param name="InString">要写入的字符串</param>
		/// <param name="password1">第一组写入密码</param>
		/// <param name="password2">第二组写入密码</param>
		// Token: 0x06002799 RID: 10137 RVA: 0x0011F5A4 File Offset: 0x0011D7A4
		[o_00__("2666")]
		public static bool WriteStr(short index, string InString, string password1, string password2)
		{
			int num = O_0Oo00Oo0o.lstrlenA(InString);
			return (int)index + num <= 400 && O_0Oo00Oo0o.o_.OO_o_O_.(InString, index, password1, password2, UKey.O.0_00.) == 0;
		}

		/// <summary>
		/// 返回UKey的唯一ID
		/// </summary>
		/// <returns></returns>
		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x0600279A RID: 10138 RVA: 0x0011F5DC File Offset: 0x0011D7DC
		public static string UID
		{
			get
			{
				int num;
				int num2;
				string result;
				if (O_0Oo00Oo0o.O.0_0Oo_OO00_.(ref num, ref num2, UKey.O.0_00.) == 0)
				{
					result = num.ToString("X") + num2.ToString("X");
				}
				else
				{
					result = "";
				}
				return result;
			}
		}

		/// <summary>
		/// 用于计算字符串的字节长度
		/// </summary>
		/// <param name="val"></param>
		// Token: 0x0600279B RID: 10139 RVA: 0x0011F620 File Offset: 0x0011D820
		[o_00__("2666")]
		public static int LenStrA(string val)
		{
			return O_0Oo00Oo0o.lstrlenA(val);
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x0011F628 File Offset: 0x0011D828
		internal static string <<EMPTY_NAME>>(int A_0)
		{
			string text = "";
			string[] array = new string[]
			{
				"0",
				"1",
				"2",
				"3",
				"4",
				"5",
				"6",
				"7",
				"8",
				"9",
				"A",
				"B",
				"C",
				"D",
				"E",
				"F"
			};
			int num = A_0 - 1;
			for (int i = 0; i <= num; i++)
			{
				text += array[o00O_O.O_o_O0000.O0_o.(0, 16)];
			}
			return text;
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x0011F6EC File Offset: 0x0011D8EC
		internal static bool <<EMPTY_NAME>>()
		{
			return O_0Oo00Oo0o.ooO.00oO_O.(UKey.O.0_00.) == 0 && O_0Oo00Oo0o.oo.0oo_o0___oo.("00000000", "00000000", "FFFFFFFF", "FFFFFFFF", UKey.O.0_00.) == 0 && O_0Oo00Oo0o.o__.o_oO0___o.("FFFFFFFF", "FFFFFFFF", "FFFFFFFF", "FFFFFFFF", UKey.O.0_00.) == 0;
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x0011F754 File Offset: 0x0011D954
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3)
		{
			return O_0Oo00Oo0o.oo.0oo_o0___oo.(A_0, A_1, A_2, A_3, UKey.O.0_00.) == 0;
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x0011F767 File Offset: 0x0011D967
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3)
		{
			return O_0Oo00Oo0o.o__.o_oO0___o.(A_0, A_1, A_2, A_3, UKey.O.0_00.) == 0;
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x0011F77A File Offset: 0x0011D97A
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3)
		{
			return O_0Oo00Oo0o.o0Ooo_.o0Oo.(A_0, A_1, A_2, A_3, UKey.O.0_00.) == 0;
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x0011F78D File Offset: 0x0011D98D
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			return O_0Oo00Oo0o.o000O.0Oo__.(A_0, UKey.O.0_00.) == 0;
		}

		// Token: 0x04001051 RID: 4177
		private static string <<EMPTY_NAME>> = "";
	}
}
