using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002C6 RID: 710
	[StandardModule]
	internal sealed class Oo0OO_oo
	{
		// Token: 0x060026F7 RID: 9975
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		internal static extern void <<EMPTY_NAME>>(byte[] A_0, ref int A_1, int A_2);

		// Token: 0x060026F8 RID: 9976
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		internal static extern void <<EMPTY_NAME>>(ref int A_0, byte[] A_1, int A_2);

		// Token: 0x060026F9 RID: 9977
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(byte[] A_0, byte[] A_1, int A_2);

		// Token: 0x060026FA RID: 9978
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(byte[] A_0, string A_1, int A_2);

		// Token: 0x060026FB RID: 9979
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(StringBuilder A_0, byte[] A_1, int A_2);

		// Token: 0x060026FC RID: 9980
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetAttributes(int A_0, ref Oo0OO_oo.O0O0 A_1);

		// Token: 0x060026FD RID: 9981
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern int HidD_GetHidGuid(ref Oo0OO_oo.OO0_oo__0OOO_ A_0);

		// Token: 0x060026FE RID: 9982
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetPreparsedData(int A_0, ref int A_1);

		// Token: 0x060026FF RID: 9983
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern int HidP_GetCaps(int A_0, ref Oo0OO_oo.oO0o A_1);

		// Token: 0x06002700 RID: 9984
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_FreePreparsedData(int A_0);

		// Token: 0x06002701 RID: 9985
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_SetFeature(int A_0, byte[] A_1, int A_2);

		// Token: 0x06002702 RID: 9986
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetFeature(int A_0, byte[] A_1, int A_2);

		// Token: 0x06002703 RID: 9987
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern int SetupDiGetClassDevsA(ref Oo0OO_oo.OO0_oo__0OOO_ A_0, int A_1, int A_2, int A_3);

		// Token: 0x06002704 RID: 9988
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiDestroyDeviceInfoList(int A_0);

		// Token: 0x06002705 RID: 9989
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi, EntryPoint = "SetupDiGetDeviceInterfaceDetailA")]
		private static extern bool <<EMPTY_NAME>>(int A_0, ref Oo0OO_oo.o0o0 A_1, ref Oo0OO_oo.oOo_o_0o_0OO_ A_2, int A_3, ref int A_4, int A_5);

		// Token: 0x06002706 RID: 9990
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi, EntryPoint = "SetupDiEnumDeviceInterfaces")]
		private static extern bool <<EMPTY_NAME>>(int A_0, int A_1, ref Oo0OO_oo.OO0_oo__0OOO_ A_2, int A_3, ref Oo0OO_oo.o0o0 A_4);

		// Token: 0x06002707 RID: 9991
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiGetDeviceInterfaceDetailA(int A_0, ref Oo0OO_oo.oo00_O A_1, ref Oo0OO_oo.oOo_o_0o_0OO_ A_2, int A_3, ref int A_4, int A_5);

		// Token: 0x06002708 RID: 9992
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiEnumDeviceInterfaces(int A_0, int A_1, ref Oo0OO_oo.OO0_oo__0OOO_ A_2, int A_3, ref Oo0OO_oo.oo00_O A_4);

		// Token: 0x06002709 RID: 9993
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "CreateFileA")]
		private static extern int <<EMPTY_NAME>>(string A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x0600270A RID: 9994
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int CloseHandle(int A_0);

		// Token: 0x0600270B RID: 9995
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int GetLastError();

		// Token: 0x0600270C RID: 9996
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "lstrcpyA")]
		private static extern int <<EMPTY_NAME>>(string A_0, ref byte A_1);

		// Token: 0x0600270D RID: 9997
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "CreateSemaphoreA")]
		private static extern int <<EMPTY_NAME>>(int A_0, int A_1, int A_2, string A_3);

		// Token: 0x0600270E RID: 9998
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int WaitForSingleObject(int A_0, int A_1);

		// Token: 0x0600270F RID: 9999
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int ReleaseSemaphore(int A_0, int A_1, ref int A_2);

		// Token: 0x06002710 RID: 10000
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		internal static extern int lstrlenA(string A_0);

		// Token: 0x06002711 RID: 10001 RVA: 0x0011B904 File Offset: 0x00119B04
		private static int <<EMPTY_NAME>>(string A_0)
		{
			A_0 = Strings.UCase(A_0);
			string str = "0123456789ABCDEF";
			int num = 1;
			int num2 = 0;
			for (int i = A_0.Length; i >= 1; i += -1)
			{
				string left = Strings.Mid(A_0, i, 1);
				int num3 = 0;
				int num4 = 1;
				do
				{
					if (Operators.CompareString(left, Strings.Mid(str, num4, 1), true) == 0)
					{
						num3 = num4 - 1;
					}
					num4++;
				}
				while (num4 <= 16);
				num2 += num3 * num;
				num *= 16;
			}
			return num2;
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x0011B980 File Offset: 0x00119B80
		private static long <<EMPTY_NAME>>(long A_0, long A_1)
		{
			long num = A_0 & -2147483648L;
			long num2 = A_1 & -2147483648L;
			long num3 = A_0 & 1073741824L;
			long num4 = A_1 & 1073741824L;
			long num5 = (A_0 & 1073741823L) + (A_1 & 1073741823L);
			if ((num3 & num4) != 0L)
			{
				num5 = (num5 ^ -2147483648L ^ num ^ num2);
			}
			else if ((num3 | num4) != 0L)
			{
				if ((num5 & 1073741824L) != 0L)
				{
					num5 = (num5 ^ -1073741824L ^ num ^ num2);
				}
				else
				{
					num5 = (num5 ^ 1073741824L ^ num ^ num2);
				}
			}
			else
			{
				num5 = (num5 ^ num ^ num2);
			}
			return num5;
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x0011BA2C File Offset: 0x00119C2C
		private static long <<EMPTY_NAME>>(long A_0, long A_1)
		{
			long num = A_0 & -2147483648L;
			long num2 = A_1 & -2147483648L;
			double num3 = (double)(A_0 & 2147483647L);
			double num4 = (double)(A_1 & 2147483647L);
			double num5;
			if (num != 0L)
			{
				if (num2 != 0L)
				{
					num5 = num3 - num4;
				}
				else
				{
					num3 += 2147483648.0;
					num5 = num3 - num4;
				}
			}
			else if (num2 != 0L)
			{
				num4 = (double)A_1;
				num5 = num3 - num4;
			}
			else
			{
				num5 = num3 - num4;
			}
			long result;
			if (num5 < 0.0)
			{
				result = (((long)Math.Round(2147483648.0 + num5) | -2147483648L) & -1L);
			}
			else if (num5 > 2147483647.0)
			{
				result = (((long)Math.Round(num5 - 2147483648.0) | -2147483648L) & -1L);
			}
			else
			{
				result = ((long)Math.Round(num5) & -1L);
			}
			return result;
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x0011BB08 File Offset: 0x00119D08
		private static long <<EMPTY_NAME>>(long A_0, int A_1)
		{
			A_1 %= 32;
			long num = A_0;
			long result;
			if (A_1 == 0)
			{
				result = num;
			}
			else
			{
				int num2 = A_1;
				for (int i = 1; i <= num2; i++)
				{
					long num3 = num & 1073741824L;
					num = (num & 1073741823L) * 2L;
					if ((num3 & 1073741824L) != 0L)
					{
						num |= -2147483648L;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x0011BB60 File Offset: 0x00119D60
		private static long <<EMPTY_NAME>>(long A_0, int A_1)
		{
			long num = A_0;
			A_1 %= 32;
			long result;
			if (A_1 == 0)
			{
				result = num;
			}
			else
			{
				int num2 = A_1;
				for (int i = 1; i <= num2; i++)
				{
					long num3 = num & -2147483648L;
					num = (num & 2147483647L) / 2L;
					if (num3 != 0L)
					{
						num |= 1073741824L;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x0011BBB0 File Offset: 0x00119DB0
		private static byte <<EMPTY_NAME>>(byte A_0)
		{
			byte b = (byte)(Oo0OO_oo.o0OO.oOO_00_. & 1L);
			byte b2 = (A_0 & 128) / 128;
			byte result = (A_0 & 127) * 2 | b;
			Oo0OO_oo.o0OO.oOO_00_. = (long)((ulong)b2);
			return result;
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x0011BBEC File Offset: 0x00119DEC
		private static byte <<EMPTY_NAME>>(byte A_0)
		{
			byte b = (byte)(Oo0OO_oo.o0OO.oOO_00_. & 128L);
			byte b2 = (A_0 & 1) * 128;
			byte result = A_0 / 2 | b;
			Oo0OO_oo.o0OO.oOO_00_. = (long)((ulong)b2);
			return result;
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x0011BC24 File Offset: 0x00119E24
		internal static int <<EMPTY_NAME>>(int A_0, int A_1)
		{
			int result = A_0;
			byte[] array = new byte[4];
			Oo0OO_oo.o_oO0O_.0o__o_.(array, ref result, 4);
			for (int i = 1; i <= A_1; i++)
			{
				Oo0OO_oo.o0OO.oOO_00_. = 0L;
				Oo0OO_oo.O0oOo0o._O_O.(array[3]);
				int num = 0;
				do
				{
					array[num] = Oo0OO_oo.O0oOo0o._O_O.(array[num]);
					num++;
				}
				while (num <= 3);
			}
			Oo0OO_oo.o_oO0O_.0o__o_.(ref result, array, 4);
			return result;
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x0011BC8C File Offset: 0x00119E8C
		internal static int <<EMPTY_NAME>>(int A_0, int A_1)
		{
			int result = A_0;
			byte[] array = new byte[4];
			Oo0OO_oo.o_oO0O_.0o__o_.(array, ref result, 4);
			for (int i = 1; i <= A_1; i++)
			{
				Oo0OO_oo.o0OO.oOO_00_. = 0L;
				Oo0OO_oo.o0oo_.oOoO.(array[0]);
				int num = 3;
				do
				{
					array[num] = Oo0OO_oo.o0oo_.oOoO.(array[num]);
					num += -1;
				}
				while (num >= 0);
			}
			Oo0OO_oo.o_oO0O_.0o__o_.(ref result, array, 4);
			return result;
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x0011BCF4 File Offset: 0x00119EF4
		private static void <<EMPTY_NAME>>(long[] A_0, long[] A_1)
		{
			new long[2];
			long num = A_0[0];
			long num2 = A_0[1];
			long a_ = A_1[0];
			long a_2 = A_1[1];
			long a_3 = A_1[2];
			long a_4 = A_1[3];
			int num3 = 32;
			for (int i = 1; i <= num3; i++)
			{
				long num4 = Oo0OO_oo.oO.oO0Oo00.(num4, -1640531527L);
				long num5 = Oo0OO_oo.oO.oO0Oo00.(Oo0OO_oo.o__o.o.(num2, 4), a_);
				long num6 = Oo0OO_oo.oO.oO0Oo00.(num2, num4);
				long num7 = Oo0OO_oo.o0oo_.oOoO.(num2, 5);
				num7 = Oo0OO_oo.oO.oO0Oo00.(num7, a_2);
				long num8 = num5 ^ num6;
				num8 ^= num7;
				num = Oo0OO_oo.oO.oO0Oo00.(num, num8);
				long num9 = Oo0OO_oo.oO.oO0Oo00.(Oo0OO_oo.o__o.o.(num, 4), a_3);
				num6 = Oo0OO_oo.oO.oO0Oo00.(num, num4);
				num7 = Oo0OO_oo.o0oo_.oOoO.(num, 5);
				num7 = Oo0OO_oo.oO.oO0Oo00.(num7, a_4);
				num8 = (num9 ^ num6 ^ num7);
				num2 = Oo0OO_oo.oO.oO0Oo00.(num2, num8);
			}
			A_0[0] = num;
			A_0[1] = num2;
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x0011BDD0 File Offset: 0x00119FD0
		private static void <<EMPTY_NAME>>(long[] A_0, long[] A_1)
		{
			new long[2];
			long num = A_0[0];
			long num2 = A_0[1];
			long a_ = A_1[0];
			long a_2 = A_1[1];
			long a_3 = A_1[2];
			long a_4 = A_1[3];
			int num3 = 32;
			long num4 = Oo0OO_oo.o__o.o.(-1640531527L, 5);
			int num5 = num3;
			for (int i = 1; i <= num5; i++)
			{
				long num6 = Oo0OO_oo.oO.oO0Oo00.(Oo0OO_oo.o__o.o.(num, 4), a_3);
				long num7 = Oo0OO_oo.oO.oO0Oo00.(num, num4);
				long num8 = Oo0OO_oo.o0oo_.oOoO.(num, 5);
				num8 = Oo0OO_oo.oO.oO0Oo00.(num8, a_4);
				long a_5 = num6 ^ num7 ^ num8;
				num2 = Oo0OO_oo.Oo.00OO_o_0oOO.(num2, a_5);
				long num9 = Oo0OO_oo.oO.oO0Oo00.(Oo0OO_oo.o__o.o.(num2, 4), a_);
				num7 = Oo0OO_oo.oO.oO0Oo00.(num2, num4);
				num8 = Oo0OO_oo.o0oo_.oOoO.(num2, 5);
				num8 = Oo0OO_oo.oO.oO0Oo00.(num8, a_2);
				a_5 = (num9 ^ num7 ^ num8);
				num = Oo0OO_oo.Oo.00OO_o_0oOO.(num, a_5);
				num4 = Oo0OO_oo.Oo.00OO_o_0oOO.(num4, -1640531527L);
			}
			A_0[0] = num;
			A_0[1] = num2;
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x0011BEB8 File Offset: 0x0011A0B8
		private static void <<EMPTY_NAME>>(long[] A_0, byte[] A_1)
		{
			A_0[0] = 0L;
			A_0[1] = 0L;
			int num = 0;
			do
			{
				A_0[0] = ((long)Oo0OO_oo.o0.O0oO0o.((int)A_1[num], num * 8) | A_0[0]);
				A_0[1] = ((long)Oo0OO_oo.o0.O0oO0o.((int)A_1[num + 4], num * 8) | A_0[1]);
				num++;
			}
			while (num <= 3);
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x0011BF04 File Offset: 0x0011A104
		private static void <<EMPTY_NAME>>(long[] A_0, byte[] A_1)
		{
			int num = 0;
			do
			{
				A_1[num] = (byte)(Oo0OO_oo.oO00OOo_O_.0.((int)A_0[0], num * 8) & 255);
				A_1[num + 4] = (byte)(Oo0OO_oo.oO00OOo_O_.0.((int)A_0[1], num * 8) & 255);
				num++;
			}
			while (num <= 3);
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x0011BF4C File Offset: 0x0011A14C
		private static void <<EMPTY_NAME>>(string A_0, long[] A_1)
		{
			long[] array = new long[17];
			int num = Strings.Len(A_0);
			int num2 = 0;
			int num3 = num;
			int i;
			for (i = 1; i <= num3; i += 2)
			{
				string a_ = Strings.Mid(A_0, i, 2);
				array[num2] = (long)Oo0OO_oo.O0o0.o0OoO_0.(a_);
				num2++;
			}
			i = 0;
			do
			{
				A_1[i] = 0L;
				i++;
			}
			while (i <= 3);
			i = 0;
			do
			{
				A_1[0] = ((long)Oo0OO_oo.o0.O0oO0o.((int)array[i], i * 8) | A_1[0]);
				A_1[1] = ((long)Oo0OO_oo.o0.O0oO0o.((int)array[i + 4], i * 8) | A_1[1]);
				A_1[2] = ((long)Oo0OO_oo.o0.O0oO0o.((int)array[i + 4 + 4], i * 8) | A_1[2]);
				A_1[3] = ((long)Oo0OO_oo.o0.O0oO0o.((int)array[i + 4 + 4 + 4], i * 8) | A_1[3]);
				i++;
			}
			while (i <= 3);
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x0011C004 File Offset: 0x0011A204
		internal static void <<EMPTY_NAME>>(byte[] A_0, byte[] A_1, string A_2)
		{
			new byte[17];
			long[] a_ = new long[3];
			long[] a_2 = new long[5];
			Oo0OO_oo.O_00oOoo_O.o.(A_2, a_2);
			Oo0OO_oo.oO.oO0Oo00.(a_, A_0);
			Oo0OO_oo.o_Oo00.o_0_O_0.(a_, a_2);
			Oo0OO_oo.O_._o0.(a_, A_1);
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x0011C044 File Offset: 0x0011A244
		internal static void <<EMPTY_NAME>>(byte[] A_0, byte[] A_1, string A_2)
		{
			new byte[17];
			long[] a_ = new long[3];
			long[] a_2 = new long[5];
			Oo0OO_oo.O_00oOoo_O.o.(A_2, a_2);
			Oo0OO_oo.oO.oO0Oo00.(a_, A_0);
			Oo0OO_oo.Oo.00OO_o_0oOO.(a_, a_2);
			Oo0OO_oo.O_._o0.(a_, A_1);
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x0011C084 File Offset: 0x0011A284
		internal static string <<EMPTY_NAME>>(string A_0, string A_1)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			int num = Oo0OO_oo.lstrlenA(A_0) + 1;
			int num2;
			if (num < 8)
			{
				num2 = 8;
			}
			else
			{
				num2 = num;
			}
			byte[] array3 = new byte[num2 + 1];
			byte[] array4 = new byte[num2 + 1];
			Oo0OO_oo.o_oO0O_.0o__o_.(array3, A_0, num);
			array3.CopyTo(array4, 0);
			int num3 = num2 - 8;
			for (int i = 0; i <= num3; i += 8)
			{
				int num4 = 0;
				do
				{
					array[num4] = array3[num4 + i];
					num4++;
				}
				while (num4 <= 7);
				Oo0OO_oo.ooo._O00o00.(array, array2, A_1);
				num4 = 0;
				do
				{
					array4[num4 + i] = array2[num4];
					num4++;
				}
				while (num4 <= 7);
			}
			string text = "";
			int num5 = num2 - 1;
			for (int i = 0; i <= num5; i++)
			{
				text += array4[i].ToString("X2");
			}
			return text;
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x0011C170 File Offset: 0x0011A370
		internal static string <<EMPTY_NAME>>(string A_0, string A_1)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			int length = A_0.Length;
			if (length < 16)
			{
			}
			int num = (int)Math.Round((double)length / 2.0);
			byte[] array3 = new byte[num + 1];
			byte[] array4 = new byte[num + 1];
			int num2 = 0;
			int num3 = length;
			for (int i = 1; i <= num3; i += 2)
			{
				string a_ = A_0.Substring(i - 1, 2);
				array3[num2] = (byte)Oo0OO_oo.O0o0.o0OoO_0.(a_);
				num2++;
			}
			array3.CopyTo(array4, 0);
			int num4 = num - 8;
			for (int i = 0; i <= num4; i += 8)
			{
				num2 = 0;
				do
				{
					array[num2] = array3[num2 + i];
					num2++;
				}
				while (num2 <= 7);
				Oo0OO_oo.Oo0_o_.0_o.(array, array2, A_1);
				num2 = 0;
				do
				{
					array4[num2 + i] = array2[num2];
					num2++;
				}
				while (num2 <= 7);
			}
			StringBuilder stringBuilder = new StringBuilder("", num);
			Oo0OO_oo.o_oO0O_.0o__o_.(stringBuilder, array4, num);
			return stringBuilder.ToString();
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x0011C26C File Offset: 0x0011A46C
		private static long <<EMPTY_NAME>>(string A_0, ref byte[] A_1)
		{
			int num = Strings.Len(A_0);
			if (num < 16)
			{
			}
			long num2 = (long)Math.Round((double)num / 2.0);
			A_1 = new byte[(int)num2 + 1];
			int num3 = 0;
			int num4 = num;
			for (int i = 1; i <= num4; i += 2)
			{
				string a_ = Strings.Mid(A_0, i, 2);
				A_1[num3] = (byte)Oo0OO_oo.O0o0.o0OoO_0.(a_);
				num3++;
			}
			return num2;
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x0011C2D0 File Offset: 0x0011A4D0
		private static bool <<EMPTY_NAME>>(int A_0, ref byte[] A_1, short A_2)
		{
			byte[] array = new byte[513];
			int a_;
			bool result;
			if (Oo0OO_oo.HidD_GetPreparsedData(A_0, ref a_))
			{
				Oo0OO_oo.oO0o oO0o;
				if (Oo0OO_oo.HidP_GetCaps(a_, ref oO0o) == 0)
				{
					Oo0OO_oo.HidD_FreePreparsedData(a_);
				}
				else
				{
					bool flag = true;
					array[0] = 1;
					bool flag2 = Oo0OO_oo.HidD_GetFeature(A_0, array, (int)oO0o.O0o.O_O_O.);
					if (flag2)
					{
						short num = A_2 - 1;
						for (short num2 = 0; num2 <= num; num2 += 1)
						{
							A_1[(int)num2] = array[(int)num2];
						}
					}
					flag = (flag && flag2);
					Oo0OO_oo.HidD_FreePreparsedData(a_);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x0011C350 File Offset: 0x0011A550
		private static bool <<EMPTY_NAME>>(int A_0, ref byte[] A_1, short A_2)
		{
			byte[] array = new byte[513];
			int a_;
			bool result;
			if (Oo0OO_oo.HidD_GetPreparsedData(A_0, ref a_))
			{
				Oo0OO_oo.oO0o oO0o;
				if (Oo0OO_oo.HidP_GetCaps(a_, ref oO0o) == 0)
				{
					Oo0OO_oo.HidD_FreePreparsedData(a_);
				}
				else
				{
					bool flag = true;
					array[0] = 2;
					short num = A_2 - 1;
					for (short num2 = 0; num2 <= num; num2 += 1)
					{
						array[(int)(num2 + 1)] = A_1[(int)(num2 + 1)];
					}
					bool flag2 = Oo0OO_oo.HidD_SetFeature(A_0, array, (int)oO0o.O0o.O_O_O.);
					flag = (flag && flag2);
					Oo0OO_oo.HidD_FreePreparsedData(a_);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x0011C3D0 File Offset: 0x0011A5D0
		private static bool <<EMPTY_NAME>>(short A_0, ref short A_1, ref StringBuilder A_2)
		{
			bool result;
			if (IntPtr.Size == 4)
			{
				result = Oo0OO_oo.o__o.o.(A_0, ref A_1, ref A_2);
			}
			else
			{
				result = Oo0OO_oo.O_00oOoo_O.o.(A_0, ref A_1, ref A_2);
			}
			return result;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x0011C3FC File Offset: 0x0011A5FC
		private static bool <<EMPTY_NAME>>(short A_0, ref short A_1, ref StringBuilder A_2)
		{
			Oo0OO_oo.OO0_oo__0OOO_ oo0_oo__0OOO_;
			Oo0OO_oo.HidD_GetHidGuid(ref oo0_oo__0OOO_);
			int num = Oo0OO_oo.SetupDiGetClassDevsA(ref oo0_oo__0OOO_, 0, 0, 18);
			bool result;
			if (num != -1)
			{
				Oo0OO_oo.oo00_O oo00_O;
				oo00_O.o.o_oo00_O00_0. = Strings.Len(oo00_O);
				int num2;
				while (Oo0OO_oo.SetupDiEnumDeviceInterfaces(num, 0, ref oo0_oo__0OOO_, num2, ref oo00_O) && Oo0OO_oo.GetLastError() != 259)
				{
					Oo0OO_oo.oOo_o_0o_0OO_ oOo_o_0o_0OO_;
					oOo_o_0o_0OO_.o.o_oo00_O00_0. = 5;
					int num3;
					if (!Oo0OO_oo.SetupDiGetDeviceInterfaceDetailA(num, ref oo00_O, ref oOo_o_0o_0OO_, 300, ref num3, 0))
					{
						Oo0OO_oo.SetupDiDestroyDeviceInfoList(num);
						return result;
					}
					A_2 = new StringBuilder(new string(oOo_o_0o_0OO_.o.o_oo00_O00_0.), 260);
					int num4 = Oo0OO_oo.Oo0_o_.0_o.(A_2.ToString(), 0, 3, 0, 3, 0, 0);
					if (-1 != num4)
					{
						Oo0OO_oo.O0O0 o0O;
						if (Oo0OO_oo.HidD_GetAttributes(num4, ref o0O) && (o0O.OoO._OO_O0__. == 13961 & o0O.oOOOO__o0.00. == 13961))
						{
							if (A_0 == A_1)
							{
								Oo0OO_oo.SetupDiDestroyDeviceInfoList(num);
								Oo0OO_oo.CloseHandle(num4);
								return true;
							}
							A_1 += 1;
						}
						Oo0OO_oo.CloseHandle(num4);
					}
					num2++;
				}
				Oo0OO_oo.SetupDiDestroyDeviceInfoList(num);
			}
			return result;
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x0011C514 File Offset: 0x0011A714
		private static bool <<EMPTY_NAME>>(short A_0, ref short A_1, ref StringBuilder A_2)
		{
			Oo0OO_oo.OO0_oo__0OOO_ oo0_oo__0OOO_;
			Oo0OO_oo.HidD_GetHidGuid(ref oo0_oo__0OOO_);
			int num = Oo0OO_oo.SetupDiGetClassDevsA(ref oo0_oo__0OOO_, 0, 0, 18);
			bool result;
			if (num != -1)
			{
				Oo0OO_oo.o0o0 o0o;
				o0o.oo__O0OOo0._oO. = (long)Strings.Len(o0o);
				int num2;
				while (Oo0OO_oo.Oo.00OO_o_0oOO.(num, 0, ref oo0_oo__0OOO_, num2, ref o0o) && Oo0OO_oo.GetLastError() != 259)
				{
					Oo0OO_oo.oOo_o_0o_0OO_ oOo_o_0o_0OO_;
					oOo_o_0o_0OO_.o.o_oo00_O00_0. = 8;
					int num3;
					if (!Oo0OO_oo.Oo.00OO_o_0oOO.(num, ref o0o, ref oOo_o_0o_0OO_, 300, ref num3, 0))
					{
						Oo0OO_oo.SetupDiDestroyDeviceInfoList(num);
						return result;
					}
					A_2 = new StringBuilder(new string(oOo_o_0o_0OO_.o.o_oo00_O00_0.), 260);
					int num4 = Oo0OO_oo.Oo0_o_.0_o.(A_2.ToString(), 0, 3, 0, 3, 0, 0);
					if (-1 != num4)
					{
						Oo0OO_oo.O0O0 o0O;
						if (Oo0OO_oo.HidD_GetAttributes(num4, ref o0O) && (o0O.OoO._OO_O0__. == 13961 & o0O.oOOOO__o0.00. == 13961))
						{
							if (A_0 == A_1)
							{
								Oo0OO_oo.SetupDiDestroyDeviceInfoList(num);
								Oo0OO_oo.CloseHandle(num4);
								return true;
							}
							A_1 += 1;
						}
						Oo0OO_oo.CloseHandle(num4);
					}
					num2++;
				}
				Oo0OO_oo.SetupDiDestroyDeviceInfoList(num);
			}
			return result;
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x0011C62C File Offset: 0x0011A82C
		private static int <<EMPTY_NAME>>(short A_0, ref string A_1)
		{
			StringBuilder stringBuilder = new StringBuilder("", 260);
			short num;
			int result;
			if (!Oo0OO_oo.O0o0.o0OoO_0.(A_0, ref num, ref stringBuilder))
			{
				result = -92;
			}
			else
			{
				A_1 = stringBuilder.ToString();
				result = 0;
			}
			return result;
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x0011C668 File Offset: 0x0011A868
		private static int <<EMPTY_NAME>>(short A_0, int A_1, int A_2, ref string A_3)
		{
			StringBuilder stringBuilder = new StringBuilder("", 260);
			short num = A_0;
			while (num <= 256)
			{
				short num2;
				int result;
				if (!Oo0OO_oo.O0o0.o0OoO_0.(num, ref num2, ref stringBuilder))
				{
					result = -92;
				}
				else
				{
					short num3 = (short)Oo0OO_oo.O0o.___0Ooooo0.(A_1, A_3);
					if (num3 != 0)
					{
						result = (int)num3;
					}
					else
					{
						int num4;
						num3 = (short)Oo0OO_oo.O0oOo0o._O_O.(ref num4, A_3);
						if (num3 != 0)
						{
							result = (int)num3;
						}
						else
						{
							if (num4 != A_2)
							{
								num += 1;
								continue;
							}
							A_3 = stringBuilder.ToString();
							result = 0;
						}
					}
				}
				return result;
			}
			return -92;
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x0011C6E8 File Offset: 0x0011A8E8
		private static int <<EMPTY_NAME>>(short A_0, int A_1, int A_2, ref string A_3)
		{
			StringBuilder stringBuilder = new StringBuilder("", 260);
			short num = A_0;
			while (num <= 256)
			{
				short num2;
				int result;
				if (!Oo0OO_oo.O0o0.o0OoO_0.(num, ref num2, ref stringBuilder))
				{
					result = -92;
				}
				else
				{
					short num3 = (short)Oo0OO_oo.O_O.ooo0_Oo.(A_1, A_3);
					if (num3 != 0)
					{
						result = (int)num3;
					}
					else
					{
						int num4;
						num3 = (short)Oo0OO_oo.O0oOo0o._O_O.(ref num4, A_3);
						if (num3 != 0)
						{
							result = (int)num3;
						}
						else
						{
							if (num4 != A_2)
							{
								num += 1;
								continue;
							}
							A_3 = stringBuilder.ToString();
							result = 0;
						}
					}
				}
				return result;
			}
			return -92;
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x0011C768 File Offset: 0x0011A968
		private static int <<EMPTY_NAME>>(ref int A_0, string A_1)
		{
			if (Strings.Len(A_1) < 1)
			{
				StringBuilder stringBuilder = new StringBuilder("", 260);
				short num;
				if (!Oo0OO_oo.O0o0.o0OoO_0.(0, ref num, ref stringBuilder))
				{
					return -92;
				}
				A_0 = Oo0OO_oo.Oo0_o_.0_o.(stringBuilder.ToString(), -1073741824, 3, 0, 3, 128, 0);
				if (A_0 == -1)
				{
					return -92;
				}
			}
			else
			{
				A_0 = Oo0OO_oo.Oo0_o_.0_o.(A_1, -1073741824, 3, 0, 3, 128, 0);
				if (A_0 == -1)
				{
					return -92;
				}
			}
			return 0;
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x0011C7E8 File Offset: 0x0011A9E8
		private static int <<EMPTY_NAME>>(ref byte A_0, ref byte A_1, ref byte A_2, ref byte A_3, string A_4)
		{
			byte[] array = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else if (!Oo0OO_oo.o__o.o.(a_, ref array, 5))
			{
				Oo0OO_oo.CloseHandle(a_);
				result = -93;
			}
			else
			{
				Oo0OO_oo.CloseHandle(a_);
				A_0 = array[0];
				A_1 = array[1];
				A_2 = array[2];
				A_3 = array[3];
				result = 0;
			}
			return result;
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x0011C844 File Offset: 0x0011AA44
		private static int <<EMPTY_NAME>>(byte A_0, byte A_1, byte A_2, byte A_3, string A_4)
		{
			byte[] array = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 3;
				array[2] = A_0;
				array[3] = A_1;
				array[4] = A_2;
				array[5] = A_3;
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 5))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x0011C8A0 File Offset: 0x0011AAA0
		private static int <<EMPTY_NAME>>(byte A_0, byte A_1, byte A_2, byte A_3, string A_4)
		{
			byte[] array = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 4;
				array[2] = A_0;
				array[3] = A_1;
				array[4] = A_2;
				array[5] = A_3;
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 5))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x0011C8FC File Offset: 0x0011AAFC
		private static int <<EMPTY_NAME>>(byte A_0, byte A_1, byte A_2, byte A_3, string A_4)
		{
			byte[] array = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 10;
				array[2] = A_0;
				array[3] = A_1;
				array[4] = A_2;
				array[5] = A_3;
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 5))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x0011C958 File Offset: 0x0011AB58
		private static int <<EMPTY_NAME>>(byte A_0, byte A_1, byte A_2, byte A_3, string A_4)
		{
			byte[] array = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_4) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 11;
				array[2] = A_0;
				array[3] = A_1;
				array[4] = A_2;
				array[5] = A_3;
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 5))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x0011C9B4 File Offset: 0x0011ABB4
		private static int <<EMPTY_NAME>>(ref short A_0, string A_1)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_1) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 1;
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 1))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else if (!Oo0OO_oo.o__o.o.(a_, ref array2, 1))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					A_0 = (short)array2[0];
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x0011CA24 File Offset: 0x0011AC24
		private static int <<EMPTY_NAME>>(ref short A_0, string A_1)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_1) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 5;
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 1))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else if (!Oo0OO_oo.o__o.o.(a_, ref array2, 1))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					A_0 = (short)array2[0];
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x0011CA94 File Offset: 0x0011AC94
		private static int <<EMPTY_NAME>>(ref int A_0, ref int A_1, string A_2)
		{
			int[] array = new int[9];
			byte[] array2 = new byte[26];
			byte[] array3 = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array2[1] = 2;
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array2, 1))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else if (!Oo0OO_oo.o__o.o.(a_, ref array3, 8))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					array[0] = (int)array3[0];
					array[1] = (int)array3[1];
					array[2] = (int)array3[2];
					array[3] = (int)array3[3];
					array[4] = (int)array3[4];
					array[5] = (int)array3[5];
					array[6] = (int)array3[6];
					array[7] = (int)array3[7];
					A_0 = (array[3] | array[2] << 8 | array[1] << 16 | array[0] << 24);
					A_1 = (array[7] | array[6] << 8 | array[5] << 16 | array[4] << 24);
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x0011CB74 File Offset: 0x0011AD74
		private static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, ref byte[] A_3, string A_4, short A_5)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int result;
			if (A_1 > 2031 | A_1 < 0)
			{
				result = -81;
			}
			else if (A_2 > 16)
			{
				result = -87;
			}
			else if (A_2 + A_1 > 2031)
			{
				result = -88;
			}
			else
			{
				short num = (short)(A_1 >> 8) * 2;
				short num2 = A_1 & 255;
				int a_;
				if (Oo0OO_oo.o0_oo.o.(ref a_, A_4) != 0)
				{
					result = -92;
				}
				else
				{
					array[1] = 16;
					array[2] = (byte)num;
					array[3] = (byte)num2;
					array[4] = (byte)A_2;
					short num3 = 0;
					do
					{
						array[(int)(5 + num3)] = A_3[(int)num3];
						num3 += 1;
					}
					while (num3 <= 7);
					if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 13))
					{
						Oo0OO_oo.CloseHandle(a_);
						result = -93;
					}
					else if (!Oo0OO_oo.o__o.o.(a_, ref array2, A_2 + 1))
					{
						Oo0OO_oo.CloseHandle(a_);
						result = -94;
					}
					else
					{
						Oo0OO_oo.CloseHandle(a_);
						if (array2[0] != 0)
						{
							result = -83;
						}
						else
						{
							short num4 = A_2 - 1;
							for (num3 = 0; num3 <= num4; num3 += 1)
							{
								A_0[(int)(num3 + A_5)] = array2[(int)(num3 + 1)];
							}
							result = 0;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x0011CC8C File Offset: 0x0011AE8C
		private static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, ref byte[] A_3, string A_4, short A_5)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int result;
			if (A_2 > 8)
			{
				result = -87;
			}
			else if (A_1 + A_2 - 1 > 2048 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				short num = (short)(A_1 >> 8) * 2;
				short num2 = A_1 & 255;
				int a_;
				if (Oo0OO_oo.o0_oo.o.(ref a_, A_4) != 0)
				{
					result = -92;
				}
				else
				{
					array[1] = 17;
					array[2] = (byte)num;
					array[3] = (byte)num2;
					array[4] = (byte)A_2;
					short num3 = 0;
					do
					{
						array[(int)(5 + num3)] = A_3[(int)num3];
						num3 += 1;
					}
					while (num3 <= 7);
					short num4 = A_2 - 1;
					for (num3 = 0; num3 <= num4; num3 += 1)
					{
						array[(int)(13 + num3)] = A_0[(int)(num3 + A_5)];
					}
					if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 13 + A_2))
					{
						Oo0OO_oo.CloseHandle(a_);
						result = -93;
					}
					else if (!Oo0OO_oo.o__o.o.(a_, ref array2, 2))
					{
						Oo0OO_oo.CloseHandle(a_);
						result = -94;
					}
					else
					{
						Oo0OO_oo.CloseHandle(a_);
						if (array2[0] != 0)
						{
							result = -82;
						}
						else
						{
							result = 0;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x0011CD94 File Offset: 0x0011AF94
		private static int <<EMPTY_NAME>>(ref byte[] A_0, ref byte[] A_1, string A_2, short A_3)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 8;
				short num = 2;
				do
				{
					array[(int)num] = A_0[(int)(num - 2 + A_3)];
					num += 1;
				}
				while (num <= 9);
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 9))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else if (!Oo0OO_oo.o__o.o.(a_, ref array2, 9))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					num = 0;
					do
					{
						A_1[(int)(num + A_3)] = array2[(int)num];
						num += 1;
					}
					while (num <= 7);
					if (array2[8] != 85)
					{
						result = -20;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x06002738 RID: 10040 RVA: 0x0011CE3C File Offset: 0x0011B03C
		private static int <<EMPTY_NAME>>(ref byte[] A_0, byte A_1, string A_2, short A_3)
		{
			byte[] array = new byte[31];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 9;
				array[2] = A_1;
				short num = 0;
				do
				{
					array[(int)(3 + num)] = A_0[(int)(num + A_3)];
					num += 1;
				}
				while (num <= 7);
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 11))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else if (!Oo0OO_oo.o__o.o.(a_, ref array2, 2))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -94;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					if (array2[0] != 0)
					{
						result = -82;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x0011CED0 File Offset: 0x0011B0D0
		private static int <<EMPTY_NAME>>(ref byte[] A_0, ref byte[] A_1, string A_2, short A_3)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 12;
				short num = 2;
				do
				{
					array[(int)num] = A_0[(int)(num - 2 + A_3)];
					num += 1;
				}
				while (num <= 9);
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 9))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else if (!Oo0OO_oo.o__o.o.(a_, ref array2, 9))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					num = 0;
					do
					{
						A_1[(int)(num + A_3)] = array2[(int)num];
						num += 1;
					}
					while (num <= 7);
					if (array2[8] != 85)
					{
						result = -20;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x0011CF78 File Offset: 0x0011B178
		private static int <<EMPTY_NAME>>(ref byte[] A_0, byte A_1, string A_2, short A_3)
		{
			byte[] array = new byte[31];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_2) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 13;
				array[2] = A_1;
				short num = 0;
				do
				{
					array[(int)(3 + num)] = A_0[(int)(num + A_3)];
					num += 1;
				}
				while (num <= 7);
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 11))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else if (!Oo0OO_oo.o__o.o.(a_, ref array2, 2))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -94;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					if (array2[0] != 0)
					{
						result = -82;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x0011D00C File Offset: 0x0011B20C
		private static int <<EMPTY_NAME>>(ref int A_0, string A_1)
		{
			byte b;
			byte b2;
			byte b3;
			byte b4;
			int result = Oo0OO_oo.ooO.o_0OO_o.(ref b, ref b2, ref b3, ref b4, A_1);
			int num = (int)b;
			int num2 = (int)b2;
			int num3 = (int)b3;
			int num4 = (int)b4;
			A_0 = (num | num2 << 8 | num3 << 16 | num4 << 24);
			return result;
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x0011D048 File Offset: 0x0011B248
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return Oo0OO_oo.oo.oo000.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x0011D08C File Offset: 0x0011B28C
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return Oo0OO_oo.O__._o0.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x0600273E RID: 10046 RVA: 0x0011D0D0 File Offset: 0x0011B2D0
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return Oo0OO_oo.o_OoO._oO0O0.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x0011D114 File Offset: 0x0011B314
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return Oo0OO_oo.ooO.o_0OO_o.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x06002740 RID: 10048 RVA: 0x0011D158 File Offset: 0x0011B358
		internal static int <<EMPTY_NAME>>(ref short A_0, string A_1)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.oO.oO0.(ref A_0, A_1);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x0011D198 File Offset: 0x0011B398
		internal static int <<EMPTY_NAME>>(ref short A_0, string A_1)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.O0O.___00_00.(ref A_0, A_1);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002742 RID: 10050 RVA: 0x0011D1D8 File Offset: 0x0011B3D8
		internal static int <<EMPTY_NAME>>(ref int A_0, ref int A_1, string A_2)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.O_0oO.O__o.(ref A_0, ref A_1, A_2);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x0011D218 File Offset: 0x0011B418
		internal static int <<EMPTY_NAME>>(ref int A_0, string A_1)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.O0oOo0o._O_O.(ref A_0, A_1);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x0011D258 File Offset: 0x0011B458
		internal static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.O0o.___0Ooooo0.(A_0, A_1);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002745 RID: 10053 RVA: 0x0011D298 File Offset: 0x0011B498
		internal static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, string A_3, string A_4, string A_5)
		{
			byte[] array = new byte[9];
			int result;
			if (A_1 + A_2 - 1 > 2031 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				Oo0OO_oo.O_._o0.(A_3, A_4, ref array);
				int num = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
				Oo0OO_oo.WaitForSingleObject(num, -1);
				short num2 = A_1 % 16;
				short num3 = 16 - num2;
				if (num3 > A_2)
				{
					num3 = A_2;
				}
				int num6;
				int num7;
				if (num3 > 0)
				{
					short num4 = num3 / 8 - 1;
					short num5;
					for (num5 = 0; num5 <= num4; num5 += 1)
					{
						num6 = Oo0OO_oo.oO00OOo_O_.0.(ref A_0, A_1 + num5 * 8, 8, ref array, A_5, 8 * num5);
						if (num6 != 0)
						{
							int a_ = num;
							int a_2 = 1;
							num7 = 0;
							Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num7);
							Oo0OO_oo.CloseHandle(num);
							return num6;
						}
					}
					if (num3 - 8 * num5 > 0)
					{
						num6 = Oo0OO_oo.oO00OOo_O_.0.(ref A_0, A_1 + num5 * 8, num3 - num5 * 8, ref array, A_5, 8 * num5);
						if (num6 != 0)
						{
							int a_3 = num;
							int a_4 = 1;
							num7 = 0;
							Oo0OO_oo.ReleaseSemaphore(a_3, a_4, ref num7);
							Oo0OO_oo.CloseHandle(num);
							return num6;
						}
					}
				}
				A_2 -= num3;
				A_1 += num3;
				if (A_2 > 0)
				{
					short num8 = A_2 / 8 - 1;
					short num5;
					for (num5 = 0; num5 <= num8; num5 += 1)
					{
						num6 = Oo0OO_oo.oO00OOo_O_.0.(ref A_0, A_1 + num5 * 8, 8, ref array, A_5, num3 + 8 * num5);
						if (num6 != 0)
						{
							int a_5 = num;
							int a_6 = 1;
							num7 = 0;
							Oo0OO_oo.ReleaseSemaphore(a_5, a_6, ref num7);
							Oo0OO_oo.CloseHandle(num);
							return num6;
						}
					}
					if (A_2 - 8 * num5 > 0)
					{
						num6 = Oo0OO_oo.oO00OOo_O_.0.(ref A_0, A_1 + num5 * 8, A_2 - num5 * 8, ref array, A_5, num3 + 8 * num5);
						if (num6 != 0)
						{
							int a_7 = num;
							int a_8 = 1;
							num7 = 0;
							Oo0OO_oo.ReleaseSemaphore(a_7, a_8, ref num7);
							Oo0OO_oo.CloseHandle(num);
							return num6;
						}
					}
				}
				int a_9 = num;
				int a_10 = 1;
				num7 = 0;
				Oo0OO_oo.ReleaseSemaphore(a_9, a_10, ref num7);
				Oo0OO_oo.CloseHandle(num);
				result = num6;
			}
			return result;
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x0011D464 File Offset: 0x0011B664
		internal static int <<EMPTY_NAME>>(ref byte[] A_0, short A_1, short A_2, string A_3, string A_4, string A_5)
		{
			byte[] array = new byte[9];
			int result;
			if (A_1 + A_2 - 1 > 2031 | A_1 < 0)
			{
				result = -81;
			}
			else
			{
				Oo0OO_oo.O_._o0.(A_3, A_4, ref array);
				int num = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
				Oo0OO_oo.WaitForSingleObject(num, -1);
				short num2 = A_2 / 16 - 1;
				short num3;
				int num4;
				int num5;
				for (num3 = 0; num3 <= num2; num3 += 1)
				{
					num4 = Oo0OO_oo.O.O_0_00O0_0_o.(ref A_0, A_1 + num3 * 16, 16, ref array, A_5, num3 * 16);
					if (num4 != 0)
					{
						int a_ = num;
						int a_2 = 1;
						num5 = 0;
						Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num5);
						Oo0OO_oo.CloseHandle(num);
						return num4;
					}
				}
				if (A_2 - 16 * num3 > 0)
				{
					num4 = Oo0OO_oo.O.O_0_00O0_0_o.(ref A_0, A_1 + num3 * 16, A_2 - 16 * num3, ref array, A_5, 16 * num3);
					if (num4 != 0)
					{
						int a_3 = num;
						int a_4 = 1;
						num5 = 0;
						Oo0OO_oo.ReleaseSemaphore(a_3, a_4, ref num5);
						Oo0OO_oo.CloseHandle(num);
						return num4;
					}
				}
				int a_5 = num;
				int a_6 = 1;
				num5 = 0;
				Oo0OO_oo.ReleaseSemaphore(a_5, a_6, ref num5);
				Oo0OO_oo.CloseHandle(num);
				result = num4;
			}
			return result;
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x0011D564 File Offset: 0x0011B764
		internal static int <<EMPTY_NAME>>(short A_0, int A_1, int A_2, ref string A_3)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.OooO_O0_0oO.o.(A_0, A_1, A_2, ref A_3);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x0011D5A4 File Offset: 0x0011B7A4
		internal static int <<EMPTY_NAME>>(short A_0, int A_1, int A_2, ref string A_3)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.oo_0oOO0_O.oo_.(A_0, A_1, A_2, ref A_3);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0011D5E4 File Offset: 0x0011B7E4
		internal static int <<EMPTY_NAME>>(short A_0, ref string A_1)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.O_0oO.O__o.(A_0, ref A_1);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x0011D624 File Offset: 0x0011B824
		internal static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.O0oo__.oOO.(A_0, A_1);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0011D664 File Offset: 0x0011B864
		private static string <<EMPTY_NAME>>(string A_0)
		{
			for (short num = (short)Strings.Len(A_0); num <= 7; num += 1)
			{
				A_0 = "0" + A_0;
			}
			return A_0;
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x0011D694 File Offset: 0x0011B894
		private static void <<EMPTY_NAME>>(string A_0, string A_1, ref byte[] A_2)
		{
			A_0 = Oo0OO_oo.o_oO0O_.0o__o_.(A_0);
			A_1 = Oo0OO_oo.o_oO0O_.0o__o_.(A_1);
			short num = 0;
			do
			{
				A_2[(int)num] = (byte)Oo0OO_oo.O0o0.o0OoO_0.(Strings.Mid(A_0, (int)(1 + num * 2), 2));
				num += 1;
			}
			while (num <= 3);
			num = 0;
			do
			{
				A_2[(int)(num + 4)] = (byte)Oo0OO_oo.O0o0.o0OoO_0.(Strings.Mid(A_1, (int)(1 + num * 2), 2));
				num += 1;
			}
			while (num <= 3);
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x0011D6F8 File Offset: 0x0011B8F8
		internal static int <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			Oo0OO_oo.O_._o0.(A_0, A_1, ref array);
			Oo0OO_oo.O_._o0.(A_2, A_3, ref array2);
			short a_ = 2032;
			int a_2 = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_2, -1);
			int result = Oo0OO_oo.oO00OOo_O_.0.(ref array2, a_, 8, ref array, A_4, 0);
			int a_3 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_2, a_3, ref num);
			Oo0OO_oo.CloseHandle(a_2);
			return result;
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x0011D768 File Offset: 0x0011B968
		internal static int <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			byte[] array2 = new byte[9];
			Oo0OO_oo.O_._o0.(A_0, A_1, ref array);
			Oo0OO_oo.O_._o0.(A_2, A_3, ref array2);
			short a_ = 2040;
			int a_2 = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_2, -1);
			int result = Oo0OO_oo.oO00OOo_O_.0.(ref array2, a_, 8, ref array, A_4, 0);
			int a_3 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_2, a_3, ref num);
			Oo0OO_oo.CloseHandle(a_2);
			return result;
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x0011D7D8 File Offset: 0x0011B9D8
		internal static int <<EMPTY_NAME>>(string A_0, short A_1, string A_2, string A_3, string A_4)
		{
			byte[] array = new byte[9];
			int result;
			if (A_1 < 0)
			{
				result = -81;
			}
			else
			{
				Oo0OO_oo.O_._o0.(A_2, A_3, ref array);
				short num = (short)Oo0OO_oo.lstrlenA(A_0);
				byte[] a_ = new byte[(int)(num + 1)];
				Oo0OO_oo.o_oO0O_.0o__o_.(a_, A_0, (int)num);
				if (A_1 + num > 2031)
				{
					result = -47;
				}
				else
				{
					int num2 = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
					Oo0OO_oo.WaitForSingleObject(num2, -1);
					short num3 = A_1 % 16;
					short num4 = 16 - num3;
					if (num4 > num)
					{
						num4 = num;
					}
					int num7;
					int num8;
					if (num4 > 0)
					{
						short num5 = num4 / 8 - 1;
						short num6;
						for (num6 = 0; num6 <= num5; num6 += 1)
						{
							num7 = Oo0OO_oo.oO00OOo_O_.0.(ref a_, A_1 + num6 * 8, 8, ref array, A_4, num6 * 8);
							if (num7 != 0)
							{
								int a_2 = num2;
								int a_3 = 1;
								num8 = 0;
								Oo0OO_oo.ReleaseSemaphore(a_2, a_3, ref num8);
								Oo0OO_oo.CloseHandle(num2);
								return num7;
							}
						}
						if (num4 - 8 * num6 > 0)
						{
							num7 = Oo0OO_oo.oO00OOo_O_.0.(ref a_, A_1 + num6 * 8, num4 - num6 * 8, ref array, A_4, 8 * num6);
							if (num7 != 0)
							{
								int a_4 = num2;
								int a_5 = 1;
								num8 = 0;
								Oo0OO_oo.ReleaseSemaphore(a_4, a_5, ref num8);
								Oo0OO_oo.CloseHandle(num2);
								return num7;
							}
						}
					}
					num -= num4;
					A_1 += num4;
					if (num > 0)
					{
						short num9 = num / 8 - 1;
						short num6;
						for (num6 = 0; num6 <= num9; num6 += 1)
						{
							num7 = Oo0OO_oo.oO00OOo_O_.0.(ref a_, A_1 + num6 * 8, 8, ref array, A_4, num4 + num6 * 8);
							if (num7 != 0)
							{
								int a_6 = num2;
								int a_7 = 1;
								num8 = 0;
								Oo0OO_oo.ReleaseSemaphore(a_6, a_7, ref num8);
								Oo0OO_oo.CloseHandle(num2);
								return num7;
							}
						}
						if (num - 8 * num6 > 0)
						{
							num7 = Oo0OO_oo.oO00OOo_O_.0.(ref a_, A_1 + num6 * 8, num - num6 * 8, ref array, A_4, num4 + 8 * num6);
							if (num7 != 0)
							{
								int a_8 = num2;
								int a_9 = 1;
								num8 = 0;
								Oo0OO_oo.ReleaseSemaphore(a_8, a_9, ref num8);
								Oo0OO_oo.CloseHandle(num2);
								return num7;
							}
						}
					}
					int a_10 = num2;
					int a_11 = 1;
					num8 = 0;
					Oo0OO_oo.ReleaseSemaphore(a_10, a_11, ref num8);
					Oo0OO_oo.CloseHandle(num2);
					result = num7;
				}
			}
			return result;
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x0011D9D0 File Offset: 0x0011BBD0
		internal static short <<EMPTY_NAME>>(ref string A_0, short A_1, int A_2, string A_3, string A_4, string A_5)
		{
			byte[] array = new byte[9];
			byte[] a_ = new byte[A_2 + 1];
			Oo0OO_oo.O_._o0.(A_3, A_4, ref array);
			short result;
			if (A_1 < 0)
			{
				result = -81;
			}
			else if ((short)((int)A_1 + A_2) > 2031)
			{
				result = -47;
			}
			else
			{
				int num = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
				Oo0OO_oo.WaitForSingleObject(num, -1);
				short num2 = (short)(A_2 / 16 - 1);
				short num3;
				int num4;
				int num5;
				for (num3 = 0; num3 <= num2; num3 += 1)
				{
					num4 = Oo0OO_oo.O.O_0_00O0_0_o.(ref a_, A_1 + num3 * 16, 16, ref array, A_5, num3 * 16);
					if (num4 != 0)
					{
						int a_2 = num;
						int a_3 = 1;
						num5 = 0;
						Oo0OO_oo.ReleaseSemaphore(a_2, a_3, ref num5);
						Oo0OO_oo.CloseHandle(num);
						return (short)num4;
					}
				}
				if (A_2 - (int)(16 * num3) > 0)
				{
					num4 = Oo0OO_oo.O.O_0_00O0_0_o.(ref a_, A_1 + num3 * 16, (short)(A_2 - (int)(16 * num3)), ref array, A_5, 16 * num3);
					if (num4 != 0)
					{
						int a_4 = num;
						int a_5 = 1;
						num5 = 0;
						Oo0OO_oo.ReleaseSemaphore(a_4, a_5, ref num5);
						Oo0OO_oo.CloseHandle(num);
						return (short)num4;
					}
				}
				int a_6 = num;
				int a_7 = 1;
				num5 = 0;
				Oo0OO_oo.ReleaseSemaphore(a_6, a_7, ref num5);
				Oo0OO_oo.CloseHandle(num);
				StringBuilder stringBuilder = new StringBuilder("", A_2);
				short num6 = (short)A_2;
				for (num3 = 1; num3 <= num6; num3 += 1)
				{
					stringBuilder.Append(0);
				}
				Oo0OO_oo.o_oO0O_.0o__o_.(stringBuilder, a_, A_2);
				A_0 = stringBuilder.ToString();
				result = (short)num4;
			}
			return result;
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x0011DB24 File Offset: 0x0011BD24
		internal static int <<EMPTY_NAME>>(string A_0, string A_1)
		{
			new byte[9];
			byte[] array;
			Oo0OO_oo.O_00oOoo_O.o.(A_0, ref array);
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int num = Oo0OO_oo.o_OoO._oO0O0.(ref array, 0, A_1, 8);
			if (num == 0)
			{
				num = Oo0OO_oo.o_OoO._oO0O0.(ref array, 1, A_1, 0);
			}
			int a_2 = 1;
			int num2 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num2);
			Oo0OO_oo.CloseHandle(a_);
			return num;
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x0011DB84 File Offset: 0x0011BD84
		internal static int <<EMPTY_NAME>>(ref byte[] A_0, ref byte[] A_1, string A_2)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.O_0oO.O__o.(ref A_0, ref A_1, A_2, 0);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x0011DBC4 File Offset: 0x0011BDC4
		internal static int <<EMPTY_NAME>>(string A_0, ref string A_1, string A_2)
		{
			int num = Oo0OO_oo.lstrlenA(A_0) + 1;
			int a_ = num;
			if (num < 8)
			{
				num = 8;
			}
			else
			{
				num = num;
			}
			byte[] array = new byte[num + 1];
			byte[] array2 = new byte[num + 1];
			Oo0OO_oo.o_oO0O_.0o__o_.(array, A_0, a_);
			array.CopyTo(array2, 0);
			int num2 = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(num2, -1);
			int num3 = num - 8;
			int num4;
			for (int i = 0; i <= num3; i += 8)
			{
				num4 = Oo0OO_oo.O_0oO.O__o.(ref array, ref array2, A_2, (short)i);
				if (num4 != 0)
				{
					break;
				}
			}
			int a_2 = num2;
			int a_3 = 1;
			int num5 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_2, a_3, ref num5);
			Oo0OO_oo.CloseHandle(num2);
			A_1 = "";
			num5 = num - 1;
			for (int i = 0; i <= num5; i++)
			{
				A_1 += array2[i].ToString("X2");
			}
			return num4;
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x0011DC98 File Offset: 0x0011BE98
		internal static int <<EMPTY_NAME>>(int A_0, ref int A_1, string A_2)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int num = Oo0OO_oo.O0o.___0Ooooo0.(A_0, A_2);
			if (num == 0)
			{
				num = Oo0OO_oo.O0oOo0o._O_O.(ref A_1, A_2);
			}
			int a_2 = 1;
			int num2 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num2);
			Oo0OO_oo.CloseHandle(a_);
			return num;
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x0011DCE0 File Offset: 0x0011BEE0
		internal static int <<EMPTY_NAME>>(int A_0, ref int A_1, string A_2)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int num = Oo0OO_oo.O0oo__.oOO.(A_0, A_2);
			if (num == 0)
			{
				num = Oo0OO_oo.O0oOo0o._O_O.(ref A_1, A_2);
			}
			int a_2 = 1;
			int num2 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num2);
			Oo0OO_oo.CloseHandle(a_);
			return num;
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x0011DD28 File Offset: 0x0011BF28
		internal static int <<EMPTY_NAME>>(string A_0, string A_1)
		{
			new byte[9];
			byte[] array;
			Oo0OO_oo.O_00oOoo_O.o.(A_0, ref array);
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int num = Oo0OO_oo.ooO.o_0OO_o.(ref array, 0, A_1, 8);
			if (num == 0)
			{
				num = Oo0OO_oo.ooO.o_0OO_o.(ref array, 1, A_1, 0);
			}
			int a_2 = 1;
			int num2 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num2);
			Oo0OO_oo.CloseHandle(a_);
			return num;
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x0011DD88 File Offset: 0x0011BF88
		internal static int <<EMPTY_NAME>>(ref byte[] A_0, ref byte[] A_1, string A_2)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.O_._o0.(ref A_0, ref A_1, A_2, 0);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x0011DDC8 File Offset: 0x0011BFC8
		internal static int <<EMPTY_NAME>>(string A_0, ref string A_1, string A_2)
		{
			int num = Oo0OO_oo.lstrlenA(A_0) + 1;
			int a_ = num;
			if (num < 8)
			{
				num = 8;
			}
			else
			{
				num = num;
			}
			byte[] array = new byte[num + 1];
			byte[] array2 = new byte[num + 1];
			Oo0OO_oo.o_oO0O_.0o__o_.(array, A_0, a_);
			array.CopyTo(array2, 0);
			int num2 = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(num2, -1);
			int num3 = num - 8;
			int num4;
			for (int i = 0; i <= num3; i += 8)
			{
				num4 = Oo0OO_oo.O_._o0.(ref array, ref array2, A_2, (short)i);
				if (num4 != 0)
				{
					break;
				}
			}
			int a_2 = num2;
			int a_3 = 1;
			int num5 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_2, a_3, ref num5);
			Oo0OO_oo.CloseHandle(num2);
			A_1 = "";
			num5 = num - 1;
			for (int i = 0; i <= num5; i++)
			{
				A_1 += array2[i].ToString("X2");
			}
			return num4;
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x0011DE9C File Offset: 0x0011C09C
		internal static int <<EMPTY_NAME>>(int A_0, ref int A_1, string A_2)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int num = Oo0OO_oo.O_O.ooo0_Oo.(A_0, A_2);
			if (num == 0)
			{
				num = Oo0OO_oo.O0oOo0o._O_O.(ref A_1, A_2);
			}
			int a_2 = 1;
			int num2 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num2);
			Oo0OO_oo.CloseHandle(a_);
			return num;
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x0011DEE4 File Offset: 0x0011C0E4
		internal static int <<EMPTY_NAME>>(int A_0, ref int A_1, string A_2)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int num = Oo0OO_oo.O_O0O0__o0_.0_.(A_0, A_2);
			if (num == 0)
			{
				num = Oo0OO_oo.O0oOo0o._O_O.(ref A_1, A_2);
			}
			int a_2 = 1;
			int num2 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num2);
			Oo0OO_oo.CloseHandle(a_);
			return num;
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x0011DF2C File Offset: 0x0011C12C
		internal static int <<EMPTY_NAME>>(string A_0)
		{
			long num = (long)Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject((int)num, -1);
			int num3;
			short num2 = (short)num3;
			int num4 = Oo0OO_oo.oO.oO0.(ref num2, A_0);
			num3 = (int)num2;
			int num5 = num4;
			if (num5 == 0)
			{
				num5 = Oo0OO_oo.ooO.o_0OO_o.(A_0);
				if (num5 == 0)
				{
					num5 = Oo0OO_oo.ooO.o_0OO_o.(A_0);
					if (num5 == 0)
					{
						num5 = Oo0OO_oo.ooO.o_0OO_o.(A_0);
						if (num5 == 0)
						{
							num5 = Oo0OO_oo.ooO.o_0OO_o.(A_0);
						}
					}
				}
			}
			int a_ = (int)num;
			int a_2 = 1;
			int num6 = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num6);
			Oo0OO_oo.CloseHandle((int)num);
			return num5;
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x0011DFA0 File Offset: 0x0011C1A0
		private static int <<EMPTY_NAME>>(string A_0)
		{
			byte[] array = new byte[26];
			byte[] array2 = new byte[26];
			int a_;
			int result;
			if (Oo0OO_oo.o0_oo.o.(ref a_, A_0) != 0)
			{
				result = -92;
			}
			else
			{
				array[1] = 32;
				if (!Oo0OO_oo.o0oo_.oOoO.(a_, ref array, 2))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else if (!Oo0OO_oo.o__o.o.(a_, ref array2, 2))
				{
					Oo0OO_oo.CloseHandle(a_);
					result = -93;
				}
				else
				{
					Oo0OO_oo.CloseHandle(a_);
					if (array2[0] != 0)
					{
						result = -82;
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x0011E014 File Offset: 0x0011C214
		internal static int a8(short start, int in_data, int verf_data, ref string OutPath)
		{
			int a_ = Oo0OO_oo.Oo0_o_.0_o.(0, 1, 1, Oo0OO_oo.O_._o0.());
			Oo0OO_oo.WaitForSingleObject(a_, -1);
			int result = Oo0OO_oo.OooO_O0_0oO.o.(start, in_data, verf_data, ref OutPath);
			int a_2 = 1;
			int num = 0;
			Oo0OO_oo.ReleaseSemaphore(a_, a_2, ref num);
			Oo0OO_oo.CloseHandle(a_);
			return result;
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x0011E054 File Offset: 0x0011C254
		private static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[11];
			array[0] = 121;
			array[1] = 116;
			array[2] = 100;
			array[3] = 103;
			array[4] = 121;
			array[5] = 122;
			array[6] = 116;
			array[7] = 95;
			array[8] = 54;
			array[9] = 100;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x04001002 RID: 4098
		private const short <<EMPTY_NAME>> = 13961;

		// Token: 0x04001003 RID: 4099
		private const short <<EMPTY_NAME>> = 13961;

		// Token: 0x04001004 RID: 4100
		private const short <<EMPTY_NAME>> = 2;

		// Token: 0x04001005 RID: 4101
		private const short <<EMPTY_NAME>> = 16;

		// Token: 0x04001006 RID: 4102
		private const short <<EMPTY_NAME>> = -1;

		// Token: 0x04001007 RID: 4103
		private const short <<EMPTY_NAME>> = 259;

		// Token: 0x04001008 RID: 4104
		private const int <<EMPTY_NAME>> = -2147483648;

		// Token: 0x04001009 RID: 4105
		private const int <<EMPTY_NAME>> = 1073741824;

		// Token: 0x0400100A RID: 4106
		private const short <<EMPTY_NAME>> = 1;

		// Token: 0x0400100B RID: 4107
		private const short <<EMPTY_NAME>> = 2;

		// Token: 0x0400100C RID: 4108
		private const short <<EMPTY_NAME>> = 3;

		// Token: 0x0400100D RID: 4109
		private const short <<EMPTY_NAME>> = 128;

		// Token: 0x0400100E RID: 4110
		private const short <<EMPTY_NAME>> = -1;

		// Token: 0x0400100F RID: 4111
		private const short <<EMPTY_NAME>> = 2031;

		// Token: 0x04001010 RID: 4112
		private const long <<EMPTY_NAME>> = 4294967296L;

		// Token: 0x04001011 RID: 4113
		private const long <<EMPTY_NAME>> = 2147483647L;

		// Token: 0x04001012 RID: 4114
		private const long <<EMPTY_NAME>> = 2147483648L;

		// Token: 0x04001013 RID: 4115
		private const long <<EMPTY_NAME>> = -1640531527L;

		// Token: 0x04001014 RID: 4116
		private static long <<EMPTY_NAME>>;

		// Token: 0x020002C7 RID: 711
		private struct OO0_oo__0OOO_
		{
			// Token: 0x04001015 RID: 4117
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
			public byte[] <<EMPTY_NAME>>;

			// Token: 0x04001016 RID: 4118
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] <<EMPTY_NAME>>;

			// Token: 0x04001017 RID: 4119
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] <<EMPTY_NAME>>;

			// Token: 0x04001018 RID: 4120
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
			public byte[] <<EMPTY_NAME>>;
		}

		// Token: 0x020002C8 RID: 712
		private struct oo00_O
		{
			// Token: 0x04001019 RID: 4121
			public int <<EMPTY_NAME>>;

			// Token: 0x0400101A RID: 4122
			public Oo0OO_oo.OO0_oo__0OOO_ <<EMPTY_NAME>>;

			// Token: 0x0400101B RID: 4123
			public int <<EMPTY_NAME>>;

			// Token: 0x0400101C RID: 4124
			public int <<EMPTY_NAME>>;
		}

		// Token: 0x020002C9 RID: 713
		private struct o0o0
		{
			// Token: 0x0400101D RID: 4125
			public long <<EMPTY_NAME>>;

			// Token: 0x0400101E RID: 4126
			public Oo0OO_oo.OO0_oo__0OOO_ <<EMPTY_NAME>>;

			// Token: 0x0400101F RID: 4127
			public int <<EMPTY_NAME>>;

			// Token: 0x04001020 RID: 4128
			public int <<EMPTY_NAME>>;
		}

		// Token: 0x020002CA RID: 714
		private struct O_O0_o0o0oo_0
		{
			// Token: 0x04001021 RID: 4129
			public int <<EMPTY_NAME>>;

			// Token: 0x04001022 RID: 4130
			public Oo0OO_oo.OO0_oo__0OOO_ <<EMPTY_NAME>>;

			// Token: 0x04001023 RID: 4131
			public int <<EMPTY_NAME>>;

			// Token: 0x04001024 RID: 4132
			public int <<EMPTY_NAME>>;
		}

		// Token: 0x020002CB RID: 715
		private struct oOo_o_0o_0OO_
		{
			// Token: 0x04001025 RID: 4133
			public int <<EMPTY_NAME>>;

			// Token: 0x04001026 RID: 4134
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] <<EMPTY_NAME>>;
		}

		// Token: 0x020002CC RID: 716
		private struct O0O0
		{
			// Token: 0x04001027 RID: 4135
			public int <<EMPTY_NAME>>;

			// Token: 0x04001028 RID: 4136
			public short <<EMPTY_NAME>>;

			// Token: 0x04001029 RID: 4137
			public short <<EMPTY_NAME>>;

			// Token: 0x0400102A RID: 4138
			public short <<EMPTY_NAME>>;
		}

		// Token: 0x020002CD RID: 717
		private struct oO0o
		{
			// Token: 0x0400102B RID: 4139
			public short <<EMPTY_NAME>>;

			// Token: 0x0400102C RID: 4140
			public short <<EMPTY_NAME>>;

			// Token: 0x0400102D RID: 4141
			public short <<EMPTY_NAME>>;

			// Token: 0x0400102E RID: 4142
			public short <<EMPTY_NAME>>;

			// Token: 0x0400102F RID: 4143
			public short <<EMPTY_NAME>>;

			// Token: 0x04001030 RID: 4144
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public short[] <<EMPTY_NAME>>;

			// Token: 0x04001031 RID: 4145
			public short <<EMPTY_NAME>>;

			// Token: 0x04001032 RID: 4146
			public short <<EMPTY_NAME>>;

			// Token: 0x04001033 RID: 4147
			public short <<EMPTY_NAME>>;

			// Token: 0x04001034 RID: 4148
			public short <<EMPTY_NAME>>;

			// Token: 0x04001035 RID: 4149
			public short <<EMPTY_NAME>>;

			// Token: 0x04001036 RID: 4150
			public short <<EMPTY_NAME>>;

			// Token: 0x04001037 RID: 4151
			public short <<EMPTY_NAME>>;

			// Token: 0x04001038 RID: 4152
			public short <<EMPTY_NAME>>;

			// Token: 0x04001039 RID: 4153
			public short <<EMPTY_NAME>>;

			// Token: 0x0400103A RID: 4154
			public short <<EMPTY_NAME>>;
		}
	}
}
