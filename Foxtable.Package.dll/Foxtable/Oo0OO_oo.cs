using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002B6 RID: 694
	[StandardModule]
	internal sealed class Oo0OO_oo
	{
		// Token: 0x060024D3 RID: 9427
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		internal static extern void <<EMPTY_NAME>>(byte[] A_0, ref int A_1, int A_2);

		// Token: 0x060024D4 RID: 9428
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		internal static extern void <<EMPTY_NAME>>(ref int A_0, byte[] A_1, int A_2);

		// Token: 0x060024D5 RID: 9429
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(byte[] A_0, byte[] A_1, int A_2);

		// Token: 0x060024D6 RID: 9430
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(byte[] A_0, string A_1, int A_2);

		// Token: 0x060024D7 RID: 9431
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory")]
		private static extern void <<EMPTY_NAME>>(StringBuilder A_0, byte[] A_1, int A_2);

		// Token: 0x060024D8 RID: 9432
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetAttributes(int A_0, ref Oo0OO_oo.O0O0 A_1);

		// Token: 0x060024D9 RID: 9433
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern int HidD_GetHidGuid(ref Oo0OO_oo.OO0_oo__0OOO_ A_0);

		// Token: 0x060024DA RID: 9434
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetPreparsedData(int A_0, ref int A_1);

		// Token: 0x060024DB RID: 9435
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern int HidP_GetCaps(int A_0, ref Oo0OO_oo.oO0o A_1);

		// Token: 0x060024DC RID: 9436
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_FreePreparsedData(int A_0);

		// Token: 0x060024DD RID: 9437
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_SetFeature(int A_0, byte[] A_1, int A_2);

		// Token: 0x060024DE RID: 9438
		[DllImport("HID.dll", CharSet = CharSet.Ansi)]
		private static extern bool HidD_GetFeature(int A_0, byte[] A_1, int A_2);

		// Token: 0x060024DF RID: 9439
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern int SetupDiGetClassDevsA(ref Oo0OO_oo.OO0_oo__0OOO_ A_0, int A_1, int A_2, int A_3);

		// Token: 0x060024E0 RID: 9440
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiDestroyDeviceInfoList(int A_0);

		// Token: 0x060024E1 RID: 9441
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi, EntryPoint = "SetupDiGetDeviceInterfaceDetailA")]
		private static extern bool <<EMPTY_NAME>>(int A_0, ref Oo0OO_oo.o0o0 A_1, ref Oo0OO_oo.oOo_o_0o_0OO_ A_2, int A_3, ref int A_4, int A_5);

		// Token: 0x060024E2 RID: 9442
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi, EntryPoint = "SetupDiEnumDeviceInterfaces")]
		private static extern bool <<EMPTY_NAME>>(int A_0, int A_1, ref Oo0OO_oo.OO0_oo__0OOO_ A_2, int A_3, ref Oo0OO_oo.o0o0 A_4);

		// Token: 0x060024E3 RID: 9443
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiGetDeviceInterfaceDetailA(int A_0, ref Oo0OO_oo.oo00_O A_1, ref Oo0OO_oo.oOo_o_0o_0OO_ A_2, int A_3, ref int A_4, int A_5);

		// Token: 0x060024E4 RID: 9444
		[DllImport("SetupApi.dll", CharSet = CharSet.Ansi)]
		private static extern bool SetupDiEnumDeviceInterfaces(int A_0, int A_1, ref Oo0OO_oo.OO0_oo__0OOO_ A_2, int A_3, ref Oo0OO_oo.oo00_O A_4);

		// Token: 0x060024E5 RID: 9445
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "CreateFileA")]
		private static extern int <<EMPTY_NAME>>(string A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x060024E6 RID: 9446
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int CloseHandle(int A_0);

		// Token: 0x060024E7 RID: 9447
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int GetLastError();

		// Token: 0x060024E8 RID: 9448
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "lstrcpyA")]
		private static extern int <<EMPTY_NAME>>(string A_0, ref byte A_1);

		// Token: 0x060024E9 RID: 9449
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "CreateSemaphoreA")]
		private static extern int <<EMPTY_NAME>>(int A_0, int A_1, int A_2, string A_3);

		// Token: 0x060024EA RID: 9450
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int WaitForSingleObject(int A_0, int A_1);

		// Token: 0x060024EB RID: 9451
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern int ReleaseSemaphore(int A_0, int A_1, ref int A_2);

		// Token: 0x060024EC RID: 9452
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		internal static extern int lstrlenA(string A_0);

		// Token: 0x060024ED RID: 9453 RVA: 0x000FBD74 File Offset: 0x000F9F74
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

		// Token: 0x060024EE RID: 9454 RVA: 0x000FBDF0 File Offset: 0x000F9FF0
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

		// Token: 0x060024EF RID: 9455 RVA: 0x000FBE9C File Offset: 0x000FA09C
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

		// Token: 0x060024F0 RID: 9456 RVA: 0x000FBF78 File Offset: 0x000FA178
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

		// Token: 0x060024F1 RID: 9457 RVA: 0x000FBFD0 File Offset: 0x000FA1D0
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

		// Token: 0x060024F2 RID: 9458 RVA: 0x000FC020 File Offset: 0x000FA220
		private static byte <<EMPTY_NAME>>(byte A_0)
		{
			byte b = (byte)(Oo0OO_oo.o0OO.oOO_00_. & 1L);
			byte b2 = (A_0 & 128) / 128;
			byte result = (A_0 & 127) * 2 | b;
			Oo0OO_oo.o0OO.oOO_00_. = (long)((ulong)b2);
			return result;
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000FC05C File Offset: 0x000FA25C
		private static byte <<EMPTY_NAME>>(byte A_0)
		{
			byte b = (byte)(Oo0OO_oo.o0OO.oOO_00_. & 128L);
			byte b2 = (A_0 & 1) * 128;
			byte result = A_0 / 2 | b;
			Oo0OO_oo.o0OO.oOO_00_. = (long)((ulong)b2);
			return result;
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x000FC094 File Offset: 0x000FA294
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

		// Token: 0x060024F5 RID: 9461 RVA: 0x000FC0FC File Offset: 0x000FA2FC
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

		// Token: 0x060024F6 RID: 9462 RVA: 0x000FC164 File Offset: 0x000FA364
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

		// Token: 0x060024F7 RID: 9463 RVA: 0x000FC240 File Offset: 0x000FA440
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

		// Token: 0x060024F8 RID: 9464 RVA: 0x000FC328 File Offset: 0x000FA528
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

		// Token: 0x060024F9 RID: 9465 RVA: 0x000FC374 File Offset: 0x000FA574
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

		// Token: 0x060024FA RID: 9466 RVA: 0x000FC3BC File Offset: 0x000FA5BC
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

		// Token: 0x060024FB RID: 9467 RVA: 0x000FC474 File Offset: 0x000FA674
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

		// Token: 0x060024FC RID: 9468 RVA: 0x000FC4B4 File Offset: 0x000FA6B4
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

		// Token: 0x060024FD RID: 9469 RVA: 0x000FC4F4 File Offset: 0x000FA6F4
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

		// Token: 0x060024FE RID: 9470 RVA: 0x000FC5E0 File Offset: 0x000FA7E0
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

		// Token: 0x060024FF RID: 9471 RVA: 0x000FC6DC File Offset: 0x000FA8DC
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

		// Token: 0x06002500 RID: 9472 RVA: 0x000FC740 File Offset: 0x000FA940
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

		// Token: 0x06002501 RID: 9473 RVA: 0x000FC7C0 File Offset: 0x000FA9C0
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

		// Token: 0x06002502 RID: 9474 RVA: 0x000FC840 File Offset: 0x000FAA40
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

		// Token: 0x06002503 RID: 9475 RVA: 0x000FC86C File Offset: 0x000FAA6C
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

		// Token: 0x06002504 RID: 9476 RVA: 0x000FC984 File Offset: 0x000FAB84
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

		// Token: 0x06002505 RID: 9477 RVA: 0x000FCA9C File Offset: 0x000FAC9C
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

		// Token: 0x06002506 RID: 9478 RVA: 0x000FCAD8 File Offset: 0x000FACD8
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

		// Token: 0x06002507 RID: 9479 RVA: 0x000FCB58 File Offset: 0x000FAD58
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

		// Token: 0x06002508 RID: 9480 RVA: 0x000FCBD8 File Offset: 0x000FADD8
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

		// Token: 0x06002509 RID: 9481 RVA: 0x000FCC58 File Offset: 0x000FAE58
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

		// Token: 0x0600250A RID: 9482 RVA: 0x000FCCB4 File Offset: 0x000FAEB4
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

		// Token: 0x0600250B RID: 9483 RVA: 0x000FCD10 File Offset: 0x000FAF10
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

		// Token: 0x0600250C RID: 9484 RVA: 0x000FCD6C File Offset: 0x000FAF6C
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

		// Token: 0x0600250D RID: 9485 RVA: 0x000FCDC8 File Offset: 0x000FAFC8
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

		// Token: 0x0600250E RID: 9486 RVA: 0x000FCE24 File Offset: 0x000FB024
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

		// Token: 0x0600250F RID: 9487 RVA: 0x000FCE94 File Offset: 0x000FB094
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

		// Token: 0x06002510 RID: 9488 RVA: 0x000FCF04 File Offset: 0x000FB104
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

		// Token: 0x06002511 RID: 9489 RVA: 0x000FCFE4 File Offset: 0x000FB1E4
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

		// Token: 0x06002512 RID: 9490 RVA: 0x000FD0FC File Offset: 0x000FB2FC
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

		// Token: 0x06002513 RID: 9491 RVA: 0x000FD204 File Offset: 0x000FB404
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

		// Token: 0x06002514 RID: 9492 RVA: 0x000FD2AC File Offset: 0x000FB4AC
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

		// Token: 0x06002515 RID: 9493 RVA: 0x000FD340 File Offset: 0x000FB540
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

		// Token: 0x06002516 RID: 9494 RVA: 0x000FD3E8 File Offset: 0x000FB5E8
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

		// Token: 0x06002517 RID: 9495 RVA: 0x000FD47C File Offset: 0x000FB67C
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

		// Token: 0x06002518 RID: 9496 RVA: 0x000FD4B8 File Offset: 0x000FB6B8
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return Oo0OO_oo.oo.oo000.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x000FD4FC File Offset: 0x000FB6FC
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return Oo0OO_oo.O__._o0.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000FD540 File Offset: 0x000FB740
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return Oo0OO_oo.o_OoO._oO0O0.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x000FD584 File Offset: 0x000FB784
		private static int <<EMPTY_NAME>>(int A_0, string A_1)
		{
			byte a_ = (byte)(A_0 & 255);
			byte a_2 = (byte)(A_0 >> 8 & 255);
			byte a_3 = (byte)(A_0 >> 16 & 255);
			byte a_4 = (byte)(A_0 >> 24 & 255);
			return Oo0OO_oo.ooO.o_0OO_o.(a_, a_2, a_3, a_4, A_1);
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x000FD5C8 File Offset: 0x000FB7C8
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

		// Token: 0x0600251D RID: 9501 RVA: 0x000FD608 File Offset: 0x000FB808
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

		// Token: 0x0600251E RID: 9502 RVA: 0x000FD648 File Offset: 0x000FB848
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

		// Token: 0x0600251F RID: 9503 RVA: 0x000FD688 File Offset: 0x000FB888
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

		// Token: 0x06002520 RID: 9504 RVA: 0x000FD6C8 File Offset: 0x000FB8C8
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

		// Token: 0x06002521 RID: 9505 RVA: 0x000FD708 File Offset: 0x000FB908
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

		// Token: 0x06002522 RID: 9506 RVA: 0x000FD8D4 File Offset: 0x000FBAD4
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

		// Token: 0x06002523 RID: 9507 RVA: 0x000FD9D4 File Offset: 0x000FBBD4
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

		// Token: 0x06002524 RID: 9508 RVA: 0x000FDA14 File Offset: 0x000FBC14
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

		// Token: 0x06002525 RID: 9509 RVA: 0x000FDA54 File Offset: 0x000FBC54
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

		// Token: 0x06002526 RID: 9510 RVA: 0x000FDA94 File Offset: 0x000FBC94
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

		// Token: 0x06002527 RID: 9511 RVA: 0x000FDAD4 File Offset: 0x000FBCD4
		private static string <<EMPTY_NAME>>(string A_0)
		{
			for (short num = (short)Strings.Len(A_0); num <= 7; num += 1)
			{
				A_0 = "0" + A_0;
			}
			return A_0;
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x000FDB04 File Offset: 0x000FBD04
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

		// Token: 0x06002529 RID: 9513 RVA: 0x000FDB68 File Offset: 0x000FBD68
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

		// Token: 0x0600252A RID: 9514 RVA: 0x000FDBD8 File Offset: 0x000FBDD8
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

		// Token: 0x0600252B RID: 9515 RVA: 0x000FDC48 File Offset: 0x000FBE48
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

		// Token: 0x0600252C RID: 9516 RVA: 0x000FDE40 File Offset: 0x000FC040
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

		// Token: 0x0600252D RID: 9517 RVA: 0x000FDF94 File Offset: 0x000FC194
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

		// Token: 0x0600252E RID: 9518 RVA: 0x000FDFF4 File Offset: 0x000FC1F4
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

		// Token: 0x0600252F RID: 9519 RVA: 0x000FE034 File Offset: 0x000FC234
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

		// Token: 0x06002530 RID: 9520 RVA: 0x000FE108 File Offset: 0x000FC308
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

		// Token: 0x06002531 RID: 9521 RVA: 0x000FE150 File Offset: 0x000FC350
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

		// Token: 0x06002532 RID: 9522 RVA: 0x000FE198 File Offset: 0x000FC398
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

		// Token: 0x06002533 RID: 9523 RVA: 0x000FE1F8 File Offset: 0x000FC3F8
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

		// Token: 0x06002534 RID: 9524 RVA: 0x000FE238 File Offset: 0x000FC438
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

		// Token: 0x06002535 RID: 9525 RVA: 0x000FE30C File Offset: 0x000FC50C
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

		// Token: 0x06002536 RID: 9526 RVA: 0x000FE354 File Offset: 0x000FC554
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

		// Token: 0x06002537 RID: 9527 RVA: 0x000FE39C File Offset: 0x000FC59C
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

		// Token: 0x06002538 RID: 9528 RVA: 0x000FE410 File Offset: 0x000FC610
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

		// Token: 0x06002539 RID: 9529 RVA: 0x000FE484 File Offset: 0x000FC684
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

		// Token: 0x0600253A RID: 9530 RVA: 0x000FE4C4 File Offset: 0x000FC6C4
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

		// Token: 0x04000F1D RID: 3869
		private const short <<EMPTY_NAME>> = 13961;

		// Token: 0x04000F1E RID: 3870
		private const short <<EMPTY_NAME>> = 13961;

		// Token: 0x04000F1F RID: 3871
		private const short <<EMPTY_NAME>> = 2;

		// Token: 0x04000F20 RID: 3872
		private const short <<EMPTY_NAME>> = 16;

		// Token: 0x04000F21 RID: 3873
		private const short <<EMPTY_NAME>> = -1;

		// Token: 0x04000F22 RID: 3874
		private const short <<EMPTY_NAME>> = 259;

		// Token: 0x04000F23 RID: 3875
		private const int <<EMPTY_NAME>> = -2147483648;

		// Token: 0x04000F24 RID: 3876
		private const int <<EMPTY_NAME>> = 1073741824;

		// Token: 0x04000F25 RID: 3877
		private const short <<EMPTY_NAME>> = 1;

		// Token: 0x04000F26 RID: 3878
		private const short <<EMPTY_NAME>> = 2;

		// Token: 0x04000F27 RID: 3879
		private const short <<EMPTY_NAME>> = 3;

		// Token: 0x04000F28 RID: 3880
		private const short <<EMPTY_NAME>> = 128;

		// Token: 0x04000F29 RID: 3881
		private const short <<EMPTY_NAME>> = -1;

		// Token: 0x04000F2A RID: 3882
		private const short <<EMPTY_NAME>> = 2031;

		// Token: 0x04000F2B RID: 3883
		private const long <<EMPTY_NAME>> = 4294967296L;

		// Token: 0x04000F2C RID: 3884
		private const long <<EMPTY_NAME>> = 2147483647L;

		// Token: 0x04000F2D RID: 3885
		private const long <<EMPTY_NAME>> = 2147483648L;

		// Token: 0x04000F2E RID: 3886
		private const long <<EMPTY_NAME>> = -1640531527L;

		// Token: 0x04000F2F RID: 3887
		private static long <<EMPTY_NAME>>;

		// Token: 0x020002B7 RID: 695
		private struct OO0_oo__0OOO_
		{
			// Token: 0x04000F30 RID: 3888
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
			public byte[] <<EMPTY_NAME>>;

			// Token: 0x04000F31 RID: 3889
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] <<EMPTY_NAME>>;

			// Token: 0x04000F32 RID: 3890
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
			public byte[] <<EMPTY_NAME>>;

			// Token: 0x04000F33 RID: 3891
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
			public byte[] <<EMPTY_NAME>>;
		}

		// Token: 0x020002B8 RID: 696
		private struct oo00_O
		{
			// Token: 0x04000F34 RID: 3892
			public int <<EMPTY_NAME>>;

			// Token: 0x04000F35 RID: 3893
			public Oo0OO_oo.OO0_oo__0OOO_ <<EMPTY_NAME>>;

			// Token: 0x04000F36 RID: 3894
			public int <<EMPTY_NAME>>;

			// Token: 0x04000F37 RID: 3895
			public int <<EMPTY_NAME>>;
		}

		// Token: 0x020002B9 RID: 697
		private struct o0o0
		{
			// Token: 0x04000F38 RID: 3896
			public long <<EMPTY_NAME>>;

			// Token: 0x04000F39 RID: 3897
			public Oo0OO_oo.OO0_oo__0OOO_ <<EMPTY_NAME>>;

			// Token: 0x04000F3A RID: 3898
			public int <<EMPTY_NAME>>;

			// Token: 0x04000F3B RID: 3899
			public int <<EMPTY_NAME>>;
		}

		// Token: 0x020002BA RID: 698
		private struct O_O0_o0o0oo_0
		{
			// Token: 0x04000F3C RID: 3900
			public int <<EMPTY_NAME>>;

			// Token: 0x04000F3D RID: 3901
			public Oo0OO_oo.OO0_oo__0OOO_ <<EMPTY_NAME>>;

			// Token: 0x04000F3E RID: 3902
			public int <<EMPTY_NAME>>;

			// Token: 0x04000F3F RID: 3903
			public int <<EMPTY_NAME>>;
		}

		// Token: 0x020002BB RID: 699
		private struct oOo_o_0o_0OO_
		{
			// Token: 0x04000F40 RID: 3904
			public int <<EMPTY_NAME>>;

			// Token: 0x04000F41 RID: 3905
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
			public char[] <<EMPTY_NAME>>;
		}

		// Token: 0x020002BC RID: 700
		private struct O0O0
		{
			// Token: 0x04000F42 RID: 3906
			public int <<EMPTY_NAME>>;

			// Token: 0x04000F43 RID: 3907
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F44 RID: 3908
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F45 RID: 3909
			public short <<EMPTY_NAME>>;
		}

		// Token: 0x020002BD RID: 701
		private struct oO0o
		{
			// Token: 0x04000F46 RID: 3910
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F47 RID: 3911
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F48 RID: 3912
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F49 RID: 3913
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F4A RID: 3914
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F4B RID: 3915
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			public short[] <<EMPTY_NAME>>;

			// Token: 0x04000F4C RID: 3916
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F4D RID: 3917
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F4E RID: 3918
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F4F RID: 3919
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F50 RID: 3920
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F51 RID: 3921
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F52 RID: 3922
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F53 RID: 3923
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F54 RID: 3924
			public short <<EMPTY_NAME>>;

			// Token: 0x04000F55 RID: 3925
			public short <<EMPTY_NAME>>;
		}
	}
}
