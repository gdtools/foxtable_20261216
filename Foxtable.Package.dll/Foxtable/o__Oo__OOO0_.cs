using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200043A RID: 1082
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class o__Oo__OOO0_
	{
		// Token: 0x06004764 RID: 18276
		[DllImport("Foxtable.IO.dll")]
		private static extern int FileEncrypt(string A_0, string A_1, string A_2);

		// Token: 0x06004765 RID: 18277
		[DllImport("Foxtable.IO.dll")]
		private static extern int FileDecrypt(string A_0, string A_1, string A_2);

		// Token: 0x06004766 RID: 18278
		[DllImport("Foxtable.IO.dll")]
		private static extern int CRCFileCheck(string A_0, StringBuilder A_1);

		// Token: 0x06004767 RID: 18279
		[DllImport("Foxtable.IO.dll")]
		private static extern int CRC32(string A_0, int A_1, StringBuilder A_2);

		// Token: 0x06004768 RID: 18280 RVA: 0x001D80DC File Offset: 0x001D62DC
		[o_00__("0352")]
		public static string MD5Encrypt(string strToHash)
		{
			new MD5CryptoServiceProvider();
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] bytes = Encoding.Unicode.GetBytes(strToHash);
			byte[] inArray = md5CryptoServiceProvider.ComputeHash(bytes);
			md5CryptoServiceProvider.Clear();
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x06004769 RID: 18281 RVA: 0x001D8114 File Offset: 0x001D6314
		public static string MD5(string strToHash)
		{
			new MD5CryptoServiceProvider();
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] bytes = Encoding.ASCII.GetBytes(strToHash);
			byte[] value = md5CryptoServiceProvider.ComputeHash(bytes);
			md5CryptoServiceProvider.Clear();
			return BitConverter.ToString(value).Replace("-", "");
		}

		// Token: 0x0600476A RID: 18282 RVA: 0x001D815A File Offset: 0x001D635A
		[o_00__("0350")]
		public static string EncryptText(string Text, string Key, string IV)
		{
			return new OoO0O_OOoOO(Key, IV).Oo0o.0o_O.(Text);
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x001D816C File Offset: 0x001D636C
		[o_00__("0351")]
		public static string DecryptText(string Text, string Key, string IV)
		{
			OoO0O_OOoOO ooO0O_OOoOO = new OoO0O_OOoOO(Key, IV);
			string result;
			if (Text == null || Text.Length == 0)
			{
				result = "";
			}
			else
			{
				result = ooO0O_OOoOO.oo.O_00Oo0.(Text);
			}
			return result;
		}

		// Token: 0x0600476C RID: 18284 RVA: 0x001D81A0 File Offset: 0x001D63A0
		[o_00__("1489")]
		public static string CRCCheckFile(string FileName)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			string result;
			if (o__Oo__OOO0_.CRCFileCheck(FileName, stringBuilder) == 1)
			{
				result = stringBuilder.ToString().Trim();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600476D RID: 18285 RVA: 0x001D81D0 File Offset: 0x001D63D0
		[o_00__("1490")]
		public static string CRCCheckString(string strValue)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			string result;
			if (o__Oo__OOO0_.CRC32(strValue, strValue.Length, stringBuilder) == 1)
			{
				result = stringBuilder.ToString().Trim();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600476E RID: 18286 RVA: 0x001D8208 File Offset: 0x001D6408
		[o_00__("1491")]
		public static bool EncryptFile(string InFile, string OutFile, string PassWord)
		{
			return Operators.CompareString(InFile, OutFile, true) != 0 && o__Oo__OOO0_.FileEncrypt(InFile, OutFile, PassWord) == 1;
		}

		// Token: 0x0600476F RID: 18287 RVA: 0x001D8238 File Offset: 0x001D6438
		[o_00__("1492")]
		public static bool DecryptFile(string InFile, string OutFile, string PassWord)
		{
			return Operators.CompareString(InFile, OutFile, true) != 0 && o__Oo__OOO0_.FileDecrypt(InFile, OutFile, PassWord) == 1;
		}

		// Token: 0x06004770 RID: 18288 RVA: 0x001D8265 File Offset: 0x001D6465
		internal static string <<EMPTY_NAME>>(string A_0, string A_1, string A_2)
		{
			return new oo000(A_1, A_2).o_oOo0o.O00oO.(A_0);
		}

		// Token: 0x06004771 RID: 18289 RVA: 0x001D8274 File Offset: 0x001D6474
		internal static string <<EMPTY_NAME>>(string A_0, string A_1, string A_2)
		{
			oo000 oo = new oo000(A_1, A_2);
			string result;
			if (A_0 == null || A_0.Length == 0)
			{
				result = "";
			}
			else
			{
				result = oo.o_.ooo.(A_0);
			}
			return result;
		}

		// Token: 0x06004772 RID: 18290 RVA: 0x001D82A8 File Offset: 0x001D64A8
		internal static string <<EMPTY_NAME>>(string A_0, string A_1, string A_2)
		{
			OoO0O_OOoOO ooO0O_OOoOO = new OoO0O_OOoOO(A_1, A_2);
			string result;
			if (A_0 == null || A_0.Length == 0)
			{
				result = "";
			}
			else
			{
				result = ooO0O_OOoOO.oo.O_00Oo0.(A_0);
			}
			return result;
		}

		// Token: 0x06004773 RID: 18291 RVA: 0x001D82DC File Offset: 0x001D64DC
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			string result;
			if (o__Oo__OOO0_.CRCFileCheck(A_0, stringBuilder) == 1)
			{
				result = stringBuilder.ToString().Trim();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06004774 RID: 18292 RVA: 0x001D830C File Offset: 0x001D650C
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			new MD5CryptoServiceProvider();
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			byte[] inArray = md5CryptoServiceProvider.ComputeHash(bytes);
			md5CryptoServiceProvider.Clear();
			return Convert.ToBase64String(inArray);
		}
	}
}
