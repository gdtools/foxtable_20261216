using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200043D RID: 1085
	internal sealed class OoO0O_OOoOO
	{
		// Token: 0x060047A1 RID: 18337 RVA: 0x001D94C4 File Offset: 0x001D76C4
		private byte[] <<EMPTY_NAME>>(string A_0, int A_1)
		{
			HashAlgorithm hashAlgorithm = new SHA1CryptoServiceProvider();
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			return (byte[])Utils.CopyArray(hashAlgorithm.ComputeHash(bytes), new byte[A_1 - 1 + 1]);
		}

		// Token: 0x060047A2 RID: 18338 RVA: 0x001D94FC File Offset: 0x001D76FC
		public OoO0O_OOoOO(string A_0, string A_1)
		{
			this.Oo0o.0o_O. = new TripleDESCryptoServiceProvider();
			this.Oo0o.0o_O..Key = this.Oo0o.0o_O.(A_0, this.Oo0o.0o_O..KeySize / 8);
			this.Oo0o.0o_O..IV = this.Oo0o.0o_O.(A_1, this.Oo0o.0o_O..BlockSize / 8);
		}

		// Token: 0x060047A3 RID: 18339 RVA: 0x001D9558 File Offset: 0x001D7758
		internal string <<EMPTY_NAME>>(string A_0)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, this.Oo0o.0o_O..CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		// Token: 0x060047A4 RID: 18340 RVA: 0x001D95A4 File Offset: 0x001D77A4
		internal string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0.Length % 4 != 0)
			{
				result = "";
			}
			else
			{
				byte[] array = Convert.FromBase64String(A_0);
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, this.Oo0o.0o_O..CreateDecryptor(), CryptoStreamMode.Write);
				cryptoStream.Write(array, 0, array.Length);
				cryptoStream.FlushFinalBlock();
				result = Encoding.Unicode.GetString(memoryStream.ToArray());
			}
			return result;
		}

		// Token: 0x04001D4B RID: 7499
		private TripleDESCryptoServiceProvider <<EMPTY_NAME>>;
	}
}
