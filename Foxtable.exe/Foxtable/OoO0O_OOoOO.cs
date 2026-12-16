using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200044E RID: 1102
	internal sealed class OoO0O_OOoOO
	{
		// Token: 0x06004A57 RID: 19031 RVA: 0x0020E188 File Offset: 0x0020C388
		private byte[] <<EMPTY_NAME>>(string A_0, int A_1)
		{
			HashAlgorithm hashAlgorithm = new SHA1CryptoServiceProvider();
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			return (byte[])Utils.CopyArray(hashAlgorithm.ComputeHash(bytes), new byte[A_1 - 1 + 1]);
		}

		// Token: 0x06004A58 RID: 19032 RVA: 0x0020E1C0 File Offset: 0x0020C3C0
		public OoO0O_OOoOO(string A_0, string A_1)
		{
			this.Oo0o.0o_O. = new TripleDESCryptoServiceProvider();
			this.Oo0o.0o_O..Key = this.Oo0o.0o_O.(A_0, this.Oo0o.0o_O..KeySize / 8);
			this.Oo0o.0o_O..IV = this.Oo0o.0o_O.(A_1, this.Oo0o.0o_O..BlockSize / 8);
		}

		// Token: 0x06004A59 RID: 19033 RVA: 0x0020E21C File Offset: 0x0020C41C
		internal string <<EMPTY_NAME>>(string A_0)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, this.Oo0o.0o_O..CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		// Token: 0x06004A5A RID: 19034 RVA: 0x0020E268 File Offset: 0x0020C468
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

		// Token: 0x04001E2E RID: 7726
		private TripleDESCryptoServiceProvider <<EMPTY_NAME>>;
	}
}
