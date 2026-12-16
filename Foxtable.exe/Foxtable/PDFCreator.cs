using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.C1Pdf;
using C1.Win.C1Document;
using C1.Win.C1Document.Export;
using C1.Win.FlexViewer;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200046A RID: 1130
	[ComVisible(true)]
	public class PDFCreator : C1PdfDocument
	{
		// Token: 0x06004D3C RID: 19772 RVA: 0x0022D3CA File Offset: 0x0022B5CA
		public PDFCreator()
		{
			base.Security.AllowPrint = true;
		}

		// Token: 0x06004D3D RID: 19773 RVA: 0x0022D3E0 File Offset: 0x0022B5E0
		public void Show()
		{
			C1PdfDocumentSource c1PdfDocumentSource = new C1PdfDocumentSource();
			MemoryStream memoryStream = new MemoryStream();
			base.Save(memoryStream);
			c1PdfDocumentSource.LoadFromStream(memoryStream);
			memoryStream.Close();
			memoryStream.Dispose();
			C1FlexViewerDialog c1FlexViewerDialog = new C1FlexViewerDialog();
			c1FlexViewerDialog.DocumentSource = c1PdfDocumentSource;
			if (Operators.CompareString(this.PrintJobName, "", true) > 0)
			{
				c1FlexViewerDialog.PrintJobName = this.PrintJobName;
			}
			c1FlexViewerDialog.ShowDialog();
		}

		// Token: 0x06004D3E RID: 19774 RVA: 0x0022D448 File Offset: 0x0022B648
		public void Print()
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				C1PdfDocumentSource c1PdfDocumentSource = new C1PdfDocumentSource();
				IL_0F:
				num2 = 3;
				MemoryStream memoryStream = new MemoryStream();
				IL_18:
				num2 = 4;
				base.Save(memoryStream);
				IL_22:
				num2 = 5;
				c1PdfDocumentSource.LoadFromStream(memoryStream);
				IL_2C:
				num2 = 6;
				memoryStream.Close();
				IL_35:
				num2 = 7;
				memoryStream.Dispose();
				IL_3E:
				num2 = 8;
				C1FlexViewerDialog c1FlexViewerDialog = new C1FlexViewerDialog();
				IL_47:
				num2 = 9;
				c1FlexViewerDialog.DocumentSource = c1PdfDocumentSource;
				IL_52:
				num2 = 10;
				c1FlexViewerDialog.WindowState = FormWindowState.Minimized;
				IL_5D:
				num2 = 11;
				c1FlexViewerDialog.ShowInTaskbar = false;
				IL_68:
				num2 = 12;
				if (Operators.CompareString(this.PrintJobName, "", true) <= 0)
				{
					goto IL_8F;
				}
				IL_7F:
				num2 = 13;
				c1FlexViewerDialog.PrintJobName = this.PrintJobName;
				IL_8F:
				num2 = 14;
				c1FlexViewerDialog.Show();
				IL_99:
				num2 = 15;
				c1FlexViewerDialog.Hide();
				IL_A3:
				num2 = 16;
				c1FlexViewerDialog.Print();
				IL_AE:
				num2 = 17;
				c1FlexViewerDialog.Close();
				IL_B8:
				num2 = 18;
				c1FlexViewerDialog.Dispose();
				IL_C2:
				goto IL_160;
				IL_C7:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_121:
				goto IL_155;
				IL_123:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_133:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_123;
			}
			IL_155:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_160:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06004D3F RID: 19775 RVA: 0x0022D5DC File Offset: 0x0022B7DC
		// (set) Token: 0x06004D40 RID: 19776 RVA: 0x0022D5E4 File Offset: 0x0022B7E4
		public string PrintJobName
		{
			get
			{
				return this.O0.o0o.;
			}
			set
			{
				this.O0.o0o. = value;
			}
		}

		// Token: 0x06004D41 RID: 19777 RVA: 0x0022D5F0 File Offset: 0x0022B7F0
		public new void Save(string fileName)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(fileName);
			if (OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			base.Save(fileName);
		}

		// Token: 0x06004D42 RID: 19778 RVA: 0x0022D628 File Offset: 0x0022B828
		public void SaveToHtmL(string fileName)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(fileName);
			if (OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			this.HtmlFilter.FileName = fileName;
			C1PdfDocumentSource c1PdfDocumentSource = new C1PdfDocumentSource();
			MemoryStream stream = new MemoryStream();
			base.Save(stream);
			c1PdfDocumentSource.LoadFromStream(stream);
			c1PdfDocumentSource.Export(this.HtmlFilter);
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06004D43 RID: 19779 RVA: 0x0022D689 File Offset: 0x0022B889
		public HtmlFilter HtmlFilter
		{
			get
			{
				if (this.O0.o0o. == null)
				{
					this.O0.o0o. = new HtmlFilter();
					this.O0.o0o..DocumentInfo = new DocumentInfo();
				}
				return this.O0.o0o.;
			}
		}

		// Token: 0x04001F82 RID: 8066
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F83 RID: 8067
		private HtmlFilter <<EMPTY_NAME>>;
	}
}
