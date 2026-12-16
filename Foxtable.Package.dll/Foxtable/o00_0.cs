using System;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Web;

namespace Foxtable
{
	// Token: 0x020001F5 RID: 501
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o00_0
	{
		// Token: 0x06001856 RID: 6230 RVA: 0x0009EF0F File Offset: 0x0009D10F
		internal o00_0(HttpListenerResponse A_0, PDFCreator A_1, string A_2, bool A_3)
		{
			this.oO0o0_oo.O0oo0. = A_0;
			this.o_0Oo0_oo.o0. = A_1;
			this.o_0Oo0_oo.o0. = A_2;
			this.o_0Oo0_oo.o0. = A_3;
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x0009EF34 File Offset: 0x0009D134
		internal void <<EMPTY_NAME>>(object A_0)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				this.o_0Oo0_oo.o0..Save(memoryStream);
				memoryStream.Position = 0L;
				if (this.o_0Oo0_oo.o0.)
				{
					this.oO0o0_oo.O0oo0..ContentType = "Application/pdf";
					this.oO0o0_oo.O0oo0..AddHeader("Content-Disposition", "inline;FileName=" + HttpUtility.UrlEncode(OO_00oOO.FileSys.GetName(this.o_0Oo0_oo.o0.), this.oO0o0_oo.O0oo0..ContentEncoding));
				}
				else
				{
					this.oO0o0_oo.O0oo0..ContentType = "application/octet-stream";
					this.oO0o0_oo.O0oo0..AddHeader("Content-Disposition", "attachment;FileName=" + HttpUtility.UrlEncode(OO_00oOO.FileSys.GetName(this.o_0Oo0_oo.o0.), this.oO0o0_oo.O0oo0..ContentEncoding));
				}
				this.oO0o0_oo.O0oo0..ContentLength64 = memoryStream.Length;
				byte[] array = new byte[51201];
				int num = memoryStream.Read(array, 0, array.Length);
				while (num > 0 && this.oO0o0_oo.O0oo0..OutputStream.CanWrite)
				{
					this.oO0o0_oo.O0oo0..OutputStream.Write(array, 0, num);
					num = memoryStream.Read(array, 0, array.Length);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.oO0o0_oo.O0oo0..OutputStream.Close();
				this.oO0o0_oo.O0oo0..Close();
				this.oO0o0_oo.O0oo0..Abort();
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
			}
		}

		// Token: 0x04000A12 RID: 2578
		private PDFCreator <<EMPTY_NAME>>;

		// Token: 0x04000A13 RID: 2579
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A14 RID: 2580
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A15 RID: 2581
		private HttpListenerResponse <<EMPTY_NAME>>;
	}
}
