using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002BF RID: 703
	[o_00__("2675")]
	[StandardModule]
	public sealed class UKey
	{
		// Token: 0x0600256F RID: 9583 RVA: 0x000FF8A4 File Offset: 0x000FDAA4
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

		// Token: 0x06002570 RID: 9584 RVA: 0x000FF920 File Offset: 0x000FDB20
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

		// Token: 0x06002571 RID: 9585 RVA: 0x000FF944 File Offset: 0x000FDB44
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

		// Token: 0x06002572 RID: 9586 RVA: 0x000FF968 File Offset: 0x000FDB68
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

		// Token: 0x06002573 RID: 9587 RVA: 0x000FF998 File Offset: 0x000FDB98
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

		// Token: 0x06002574 RID: 9588 RVA: 0x000FF9C8 File Offset: 0x000FDBC8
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

		// Token: 0x06002575 RID: 9589 RVA: 0x000FFA14 File Offset: 0x000FDC14
		[o_00__("2666")]
		public static bool WriteStr(short index, string InString, string password1, string password2)
		{
			int num = O_0Oo00Oo0o.lstrlenA(InString);
			return (int)index + num <= 400 && O_0Oo00Oo0o.o_.OO_o_O_.(InString, index, password1, password2, UKey.O.0_00.) == 0;
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06002576 RID: 9590 RVA: 0x000FFA4C File Offset: 0x000FDC4C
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

		// Token: 0x06002577 RID: 9591 RVA: 0x000FFA90 File Offset: 0x000FDC90
		[o_00__("2666")]
		public static int LenStrA(string val)
		{
			return O_0Oo00Oo0o.lstrlenA(val);
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x000FFA98 File Offset: 0x000FDC98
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

		// Token: 0x06002579 RID: 9593 RVA: 0x000FFB5C File Offset: 0x000FDD5C
		internal static bool <<EMPTY_NAME>>()
		{
			return O_0Oo00Oo0o.ooO.00oO_O.(UKey.O.0_00.) == 0 && O_0Oo00Oo0o.oo.0oo_o0___oo.("00000000", "00000000", "FFFFFFFF", "FFFFFFFF", UKey.O.0_00.) == 0 && O_0Oo00Oo0o.o__.o_oO0___o.("FFFFFFFF", "FFFFFFFF", "FFFFFFFF", "FFFFFFFF", UKey.O.0_00.) == 0;
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x000FFBC4 File Offset: 0x000FDDC4
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3)
		{
			return O_0Oo00Oo0o.oo.0oo_o0___oo.(A_0, A_1, A_2, A_3, UKey.O.0_00.) == 0;
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x000FFBD7 File Offset: 0x000FDDD7
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3)
		{
			return O_0Oo00Oo0o.o__.o_oO0___o.(A_0, A_1, A_2, A_3, UKey.O.0_00.) == 0;
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x000FFBEA File Offset: 0x000FDDEA
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3)
		{
			return O_0Oo00Oo0o.o0Ooo_.o0Oo.(A_0, A_1, A_2, A_3, UKey.O.0_00.) == 0;
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x000FFBFD File Offset: 0x000FDDFD
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			return O_0Oo00Oo0o.o000O.0Oo__.(A_0, UKey.O.0_00.) == 0;
		}

		// Token: 0x04000F6C RID: 3948
		private static string <<EMPTY_NAME>> = "";
	}
}
