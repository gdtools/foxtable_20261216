using System;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Web;
using C1.C1Excel;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x02000209 RID: 521
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOO___
	{
		// Token: 0x060019B7 RID: 6583 RVA: 0x000B7DAC File Offset: 0x000B5FAC
		internal oOO___(HttpListenerResponse A_0, Book A_1, string A_2, bool A_3)
		{
			this.o.O00OO_. = A_0;
			this.o.O00OO_. = A_1;
			this.o.O00OO_. = A_2;
			this.o.O00OO_. = A_3;
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x000B7DD4 File Offset: 0x000B5FD4
		internal void <<EMPTY_NAME>>(object A_0)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				if (this.o.O00OO_..PreBuild)
				{
					this.o.O00OO_..Build(new int[0]);
				}
				if (this.o.O00OO_..o_o_o_._o..CompatibilityMode == CompatibilityMode.Excel2007)
				{
					this.o.O00OO_..o_o_o_._o..Save(memoryStream, FileFormat.OpenXml);
				}
				else
				{
					this.o.O00OO_..o_o_o_._o..Save(memoryStream, FileFormat.Biff8);
				}
				memoryStream.Position = 0L;
				if (this.o.O00OO_.)
				{
					this.o.O00OO_..ContentType = "application/vnd.ms-excel";
					this.o.O00OO_..AddHeader("Content-Disposition", "inline;FileName=" + HttpUtility.UrlEncode(OO_00oOO.FileSys.GetName(this.o.O00OO_.), this.o.O00OO_..ContentEncoding));
				}
				else
				{
					this.o.O00OO_..ContentType = "application/octet-stream";
					this.o.O00OO_..AddHeader("Content-Disposition", "attachment;FileName=" + HttpUtility.UrlEncode(OO_00oOO.FileSys.GetName(this.o.O00OO_.), this.o.O00OO_..ContentEncoding));
				}
				this.o.O00OO_..ContentLength64 = memoryStream.Length;
				byte[] array = new byte[51201];
				int num = memoryStream.Read(array, 0, array.Length);
				while (num > 0 && this.o.O00OO_..OutputStream.CanWrite)
				{
					this.o.O00OO_..OutputStream.Write(array, 0, num);
					num = memoryStream.Read(array, 0, array.Length);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.o.O00OO_..OutputStream.Close();
				this.o.O00OO_..Close();
				this.o.O00OO_..Abort();
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
			}
		}

		// Token: 0x04000AB5 RID: 2741
		private Book <<EMPTY_NAME>>;

		// Token: 0x04000AB6 RID: 2742
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AB7 RID: 2743
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AB8 RID: 2744
		private HttpListenerResponse <<EMPTY_NAME>>;
	}
}
